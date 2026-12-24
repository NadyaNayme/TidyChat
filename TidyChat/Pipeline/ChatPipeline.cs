using System.Threading;
using static TidyChat.TidyChatPlugin;
using Flags = TidyChat.Utility.ChatFlags;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private const string EchoPassthroughRuleName = "Echo passthrough";

    private readonly Queue<(string Message, long ExpiresAtTicks)> _chatHistory = new();
    private readonly Lock _chatHistoryLock = new();

    internal DateTime _serverAnnouncementLoginGraceEnd = DateTime.MinValue;

    internal long _sessionBlockedMessages;

    internal Configuration Configuration { get; set; } = null!;

    internal RecentLines Recent { get; } = new();

    internal Action<string> EmitBlockedXllog { get; set; } = static _ => { };

    internal Func<string> CurrentDutyName { get; set; } = TidyChatPlugin.CurrentDutyName;

    internal Func<uint, string> KeyItemName { get; set; } = TidyChatPlugin.KeyItemName;

    internal Func<SeString, Configuration, SeString> RewriteInstanceMessage { get; set; } =
        static (_, configuration) =>
        {
            var rewritten = Better.Instances(configuration);
            if (configuration.InstanceInDtrBar)
            {
                InstanceDtrBarUpdate(configuration);
            }
            return rewritten;
        };

    // a silenced line never reaches chat, so nothing there can bring it back
    internal bool SilencesAtSource(GameMessage game, ChatType chatType, LogMessageVerdict verdict) =>
        Configuration is { SilenceHiddenLines: true, EnableDebugMode: false } && verdict.Action is VerdictAction.Block &&
        chatType is not ChatType.Echo && LogMessageHelper.ParticipatesInLogMessageChatSync(chatType) &&
        LogMessageCatalog.PrintsToChat(game.Id) &&
        (verdict.Source is VerdictSource.CustomFilterId || !ChannelSwitchOff(chatType, Configuration.FilterSystemMessages)) &&
        // the printed line can still match a text Allow filter (#133)
        !Configuration.Whitelist.Any(entry =>
            entry.AllowMessage && !entry.IsLogMessageId && !string.IsNullOrWhiteSpace(entry.FirstName) &&
            (Flags.CheckFlags(entry.WhitelistedChannels, chatType) ||
             (Configuration.TargetingWhitelistPlayer && entry.IsGlobalWhitelistPlayerEntry)));

    private void LogBlockedChat(IReadOnlyList<string> rules, string messageText)
    {
        if (!Configuration.EnableDebugMode)
        {
            return;
        }

        var rulePart = rules.Count > 0 ? string.Join(", ", rules) : "filter";
        EmitBlockedXllog($"BLOCKED ({rulePart}): {messageText}");
    }

    internal void HandleChat(IHandleableChatMessage message, string rawTextValue, string extractedTextValue,
        GameMessage? game = null)
    {
        var chatType = FromDalamud(message.LogKind);
        var normalizedText = extractedTextValue.ToLower(CultureInfo.CurrentCulture);
        if (Configuration.PlayerName != "")
        {
            normalizedText = NormalizeInput.ReplaceName(normalizedText, Configuration);
        }

        if (game is { } printed)
        {
            Recent.Add(printed, chatType, message.Sender.TextValue, rawTextValue);
        }

        TryRewriteMarketBoardSaleMessage(message, game);

        var verdict = game is { } found ? NumberDecider.Decide(found, chatType, Configuration) : default;
        if (verdict is { Action: VerdictAction.Block, Source: not VerdictSource.CustomFilterId } &&
            ChannelSwitchOff(chatType, Configuration.FilterSystemMessages))
        {
            verdict = default;
        }
        if (verdict.Action is VerdictAction.Block)
        {
            // combat channels are not exempt: buff 603 and tickets 503/535 are hidden by number
            if (chatType is ChatType.Echo ||
                IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
                    normalizedText))
            {
                verdict = default;
            }
            else
            {
                var logMessageRules = LogMessageDebugRules(verdict.Rule);
                LogBlockedChat(logMessageRules, message.Message.TextValue);
                if (Configuration.EnableDebugMode && !message.Message.TextValue.StartsWith("[TidyChat]", StringComparison.Ordinal))
                {
                    message.Message = BuildDebugString(chatType, message.Message, logMessageRules,
                        Configuration.DebugIncludeChannel, true, game?.Id);
                }
                else
                {
                    Interlocked.Increment(ref _sessionBlockedMessages);
                    message.PreventOriginal();
                }
                return;
            }
        }

        var announcementAction = ServerAnnouncementChatAction.None;
        if (verdict.Action is not VerdictAction.Allow)
        {
            // server notices come straight from the server, without a message number
            if (game is null)
            {
                announcementAction = HandleServerAnnouncements(message, chatType, normalizedText);
            }
            if (announcementAction is ServerAnnouncementChatAction.None)
            {
                if (!ChannelCanBeFiltered(chatType))
                {
                    return;
                }
                if (HandleEmoteFilters(message, chatType, rawTextValue, extractedTextValue, normalizedText))
                {
                    return;
                }
                if (HandleTemporaryFilterDisables(chatType, normalizedText))
                {
                    return;
                }
                if (HandleBetterMessages(message, chatType, rawTextValue, extractedTextValue, normalizedText, game))
                {
                    return;
                }
            }
        }
        // lines that stay visible still get their shorter wording
        else if (HandleBetterMessages(message, chatType, rawTextValue, extractedTextValue, normalizedText, game))
        {
            return;
        }

        List<string> rulesMatched;
        bool isHandled;
        if (announcementAction is not ServerAnnouncementChatAction.None)
        {
            isHandled = announcementAction is ServerAnnouncementChatAction.Hide;
            rulesMatched = ["ServerAnnouncement"];
        }
        else if (verdict.Action is VerdictAction.Allow)
        {
            rulesMatched = LogMessageDebugRules(verdict.Rule);
            isHandled = false;
        }
        else if (ChannelFilterPolicy.IsCombatLogChannel(chatType) || chatType is ChatType.Echo)
        {
            rulesMatched = [];
            isHandled = false;
        }
        else
        {
            isHandled = HidesWithoutVerdict(game, chatType, normalizedText, out rulesMatched);
        }

        FinishChatHandling(message, chatType, rawTextValue, extractedTextValue, normalizedText, ref isHandled,
            rulesMatched, game);
    }

    private bool HidesWithoutVerdict(GameMessage? game, ChatType chatType, string normalizedText,
        out List<string> rulesMatched)
    {
        rulesMatched = [];
        if (ChannelFilterOff(chatType) ||
            (Configuration.BetterSayReminder && chatType is ChatType.System && Better.IsQuestSayReminder(normalizedText)))
        {
            return false;
        }

        if (chatType is ChatType.StandardEmote && game is { } emote)
        {
            return emote.Source is not XivChatRelationKind.LocalPlayer && emote.Target is not XivChatRelationKind.LocalPlayer;
        }

        var step = NumberDecider.DecideByWords(chatType, normalizedText, Configuration, out var decidingRule);
        if (decidingRule is not null)
        {
            rulesMatched.Add(decidingRule);
        }
        return step switch
        {
            LadderResult.HideOn or LadderResult.ShowOff => true,
            LadderResult.ShowOn => false,
            // no number means a plugin or a quest script printed it
            _ => (game is not null || chatType is ChatType.StandardEmote or ChatType.CustomEmote) &&
                 RuleLadder.HiddenByDefault(chatType) && !ShowsNowhereElse(game, chatType)
        };
    }

    internal bool HidesNow(RecentLine line)
    {
        var (game, chatType, text) = (line.Game, line.Channel, line.Text);
        var filter = DecidingFilter(line);
        if (filter is { AllowMessage: true, IsLogMessageId: false } || chatType is ChatType.Echo)
        {
            return false;
        }

        var verdict = NumberDecider.Decide(game, chatType, Configuration);
        var switchOff = ChannelSwitchOff(chatType, Configuration.FilterSystemMessages);
        if (verdict.Action is VerdictAction.Block)
        {
            if (verdict.Source is VerdictSource.CustomFilterId || !switchOff)
            {
                return true;
            }
            verdict = default;
        }
        if (verdict.Action is not VerdictAction.Allow && !ChannelCanBeFiltered(chatType))
        {
            return false;
        }
        if (filter is { AllowMessage: false })
        {
            return true;
        }
        if (switchOff || (verdict.Action is not VerdictAction.Allow && chatType is ChatType.StandardEmote && !Configuration.FilterEmoteChannel))
        {
            return false;
        }

        var hidden = verdict.Action is not VerdictAction.Allow && !ChannelFilterPolicy.IsCombatLogChannel(chatType) &&
                     HidesWithoutVerdict(game, chatType, text.ToLower(CultureInfo.CurrentCulture), out _);
        ApplyFilterOverrides(line.Sender, chatType, ref hidden, game);
        return hidden;
    }

    // 1425 repeats with every levequest step, 4742 and 4749 with every Triple Triad match, 640 with every pet or chocobo leaving
    private bool ShowsNowhereElse(GameMessage? game, ChatType chatType) =>
        Configuration.ShowChatOnlyMessages && game is { Id: not (640 or 1425 or 4742 or 4749) } message &&
        chatType is ChatType.System or ChatType.Progress or ChatType.GlamourNotifications &&
        LogMessageCatalog.PrintsOnlyToChat(message.Id);

    private const ushort Clear7 = ~(~0 << 7);

    private static ChatType FromCode(ushort code) => (ChatType)(code & Clear7);

    internal static ChatType FromDalamud(XivChatType type) => FromCode((ushort)type);

    private bool HandleEmoteFilters(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        if ((chatType is ChatType.StandardEmote && !Configuration.FilterEmoteChannel) ||
            (chatType is ChatType.CustomEmote && !Configuration.FilterCustomEmoteChannel))
        {
            if (IsWhitelistedBlocked(message.Sender, chatType, rawTextValue, extractedTextValue,
                    normalizedText) &&
                !IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
                    normalizedText))
            {
                LogBlockedChat(["CustomFilter (Block)"], message.Message.TextValue);
                message.PreventOriginal();
                Interlocked.Increment(ref _sessionBlockedMessages);
            }
            return true;
        }

        if (!Configuration.ShowOtherCustomEmotes &&
            !string.Equals(message.Sender.TextValue, Configuration.PlayerName, StringComparison.Ordinal) &&
            chatType is ChatType.CustomEmote)
        {
            if (!IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
                    normalizedText))
            {
                LogBlockedChat(["HideOtherCustomEmotes"], message.Message.TextValue);
                message.PreventOriginal();
                Interlocked.Increment(ref _sessionBlockedMessages);
            }
            return true;
        }

        return false;
    }
}

internal static class ChannelFilterPolicy
{
    public static bool IsCombatLogChannel(ChatType chatType) => chatType switch
    {
        ChatType.Damage or
            ChatType.Miss or
            ChatType.Action or
            ChatType.Healing or
            ChatType.Item or
            ChatType.GainBuff or
            ChatType.GainDebuff or
            ChatType.LoseBuff or
            ChatType.LoseDebuff => true,
        _ => false
    };
}
