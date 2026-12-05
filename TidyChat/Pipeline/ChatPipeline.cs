using System.Threading;
using Flags = TidyChat.Utility.ChatFlags;
using static TidyChat.TidyChatPlugin;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private const string EchoPassthroughRuleName = "Echo passthrough";

    internal readonly LogMessageChatSync _logSync = new(() => Clock.NowMs());

    private readonly Queue<(string Message, long ExpiresAtTicks)> _chatHistory = new();
    private readonly Lock _chatHistoryLock = new();

    internal DateTime _serverAnnouncementLoginGraceEnd = DateTime.MinValue;

    internal long _sessionBlockedMessages;

    internal Configuration Configuration { get; set; } = null!;

    internal bool ByNumber { get; init; }

    internal Action<string> EmitBlockedXllog { get; set; } = static _ => { };

    // replaced in tests, where the game isn't running
    internal Func<IReadOnlyList<string>> PartyNames { get; set; } =
        static () => [.. PartyList.Select(member => member.Name.TextValue)];

    internal Func<SeString, Configuration, SeString> RewriteInstanceMessage { get; set; } =
        static (message, configuration) =>
        {
            var rewritten = Better.Instances(message, configuration);
            if (configuration.InstanceInDtrBar)
            {
                InstanceDtrBarUpdate(configuration);
            }
            return rewritten;
        };

    // tests call this without the game, so it must not touch game state
    internal void RememberLogMessageVerdict(uint id, string? text, LogMessageVerdict verdict)
    {
        _logSync.RememberSeen(id, text, Configuration);

        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                _logSync.RememberBlock(id, text, $"CustomFilter ({verdict.Rule})", Configuration, customFilter: true);
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                _logSync.RememberAllow(id, text, customFilter: true, Configuration);
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                _logSync.RememberBlock(id, text, verdict.Rule, Configuration, fromRules: false);
                break;
            case { Action: VerdictAction.Block }:
                _logSync.RememberBlock(id, text, verdict.Rule, Configuration);
                break;
            case { Action: VerdictAction.Allow }:
                _logSync.RememberAllow(id, text, customFilter: false, Configuration);
                break;
        }
    }

    // a silenced line never reaches chat, so nothing there can bring it back
    internal bool SilencesAtSource(uint id, int parameterCount, string? text, LogMessageVerdict verdict)
    {
        if (!Configuration.SilenceHiddenLines || Configuration.EnableDebugMode || verdict.Action is not VerdictAction.Block ||
            LogMessageCatalog.GetChatTypeForId(id) is not { } chatType ||
            !LogMessageHelper.ParticipatesInLogMessageChatSync(chatType) || chatType is ChatType.Echo ||
            !LogMessageCatalog.PrintsToChat(id))
        {
            return false;
        }
        if (verdict.Source is not (VerdictSource.CustomFilterId or VerdictSource.CustomFilterText) &&
            (ChannelSwitchOff(chatType, Configuration.FilterSystemMessages) ||
             (text is null && LogMessageDecider.NeedsText(id))))
        {
            return false;
        }
        // with a name filled in, the printed line can match an Allow filter that this text missed (#133)
        return parameterCount == 0 || !Configuration.Whitelist.Any(entry =>
            entry.AllowMessage && !entry.IsLogMessageId && !string.IsNullOrWhiteSpace(entry.FirstName) &&
            (Flags.CheckFlags(entry.WhitelistedChannels, chatType) ||
             (Configuration.TargetingWhitelistPlayer && entry.IsGlobalWhitelistPlayerEntry)));
    }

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

        TryRewriteMarketBoardSaleMessage(message, chatType, normalizedText, game);

        var logSync = ByNumber
            ? ByNumberResult(game, chatType)
            : LogMessageHelper.ParticipatesInLogMessageChatSync(chatType)
            ? _logSync.Resolve(chatType, rawTextValue, extractedTextValue, normalizedText, Configuration)
            : new LogMessageChatSyncResult(LogMessageChatEffect.None, null);
        if (logSync is { Effect: LogMessageChatEffect.PreserveHidden, CustomFilter: false } &&
            ChannelSwitchOff(chatType, Configuration.FilterSystemMessages))
        {
            logSync = new LogMessageChatSyncResult(LogMessageChatEffect.None, null);
        }
        if (logSync.Effect == LogMessageChatEffect.PreserveHidden)
        {
            // combat channels are not exempt: buff 603 and tickets 503/535 are hidden by number
            if (chatType is ChatType.Echo ||
                IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
                    normalizedText))
            {
                logSync = new LogMessageChatSyncResult(LogMessageChatEffect.None, null);
            }
            else
            {
                var logMessageRules = LogMessageDebugRules(logSync.DecidingRuleName);
                LogBlockedChat(logMessageRules, message.Message.TextValue);
                if (Configuration.EnableDebugMode && !message.Message.TextValue.StartsWith("[TidyChat]", StringComparison.Ordinal))
                {
                    message.Message = BuildDebugString(chatType, message.Message, logMessageRules,
                        Configuration.DebugIncludeChannel, true,
                        _logSync.NumberFor(rawTextValue, extractedTextValue, normalizedText));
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
        if (logSync.Effect != LogMessageChatEffect.PreserveVisible)
        {
            announcementAction = HandleServerAnnouncements(message, chatType, normalizedText);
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
        else if (logSync.Effect == LogMessageChatEffect.PreserveVisible)
        {
            rulesMatched = LogMessageDebugRules(logSync.DecidingRuleName);
            isHandled = false;
        }
        else if (ChannelFilterPolicy.IsCombatLogChannel(chatType) || chatType is ChatType.Echo)
        {
            rulesMatched = [];
            isHandled = false;
        }
        else
        {
            isHandled = ByNumber
                ? HidesWithoutVerdict(game, chatType, normalizedText, out rulesMatched)
                : EvaluateChannelRules(message, chatType, rawTextValue, extractedTextValue, normalizedText,
                    out rulesMatched);
        }

        FinishChatHandling(message, chatType, rawTextValue, extractedTextValue, normalizedText, ref isHandled,
            rulesMatched, game);
    }

    private LogMessageChatSyncResult ByNumberResult(GameMessage? game, ChatType chatType)
    {
        var verdict = game is { } message ? NumberDecider.Decide(message, chatType, Configuration) : default;
        return verdict.Action switch
        {
            VerdictAction.Block => new(LogMessageChatEffect.PreserveHidden, verdict.Rule,
                verdict.Source is VerdictSource.CustomFilterId),
            VerdictAction.Allow => new(LogMessageChatEffect.PreserveVisible, verdict.Rule),
            _ => new(LogMessageChatEffect.None, null)
        };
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

    // 1425 repeats with every levequest step
    private bool ShowsNowhereElse(GameMessage? game, ChatType chatType) =>
        Configuration.ShowChatOnlyMessages && game is { Id: not 1425 } message &&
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
            if (IsWhitelistedBlocked(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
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
