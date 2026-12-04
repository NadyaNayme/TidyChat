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

    internal Action<string> EmitBlockedXllog { get; set; } = static _ => { };

    // the corpus replay swaps these for recorded party rows and to skip the unsafe UIState read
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

    // the corpus replay calls this for recorded hook rows, so it must stay free of game side effects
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
            !LogMessageHelper.ParticipatesInLogMessageChatSync(chatType) || chatType is ChatType.Echo)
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

    internal void HandleChat(IHandleableChatMessage message, string rawTextValue, string extractedTextValue)
    {
        var chatType = FromDalamud(message.LogKind);
        var normalizedText = extractedTextValue.ToLower(CultureInfo.CurrentCulture);
        if (Configuration.PlayerName != "")
        {
            normalizedText = NormalizeInput.ReplaceName(normalizedText, Configuration);
        }

        TryRewriteMarketBoardSaleMessage(message, chatType, normalizedText);

        var logSync = LogMessageHelper.ParticipatesInLogMessageChatSync(chatType)
            ? _logSync.Resolve(chatType, rawTextValue, extractedTextValue, normalizedText, Configuration)
            : new LogMessageChatSyncResult(LogMessageChatEffect.None, null);
        if (logSync is { Effect: LogMessageChatEffect.PreserveHidden, CustomFilter: false } &&
            ChannelSwitchOff(chatType, Configuration.FilterSystemMessages))
        {
            logSync = new LogMessageChatSyncResult(LogMessageChatEffect.None, null);
        }
        if (logSync.Effect == LogMessageChatEffect.PreserveHidden)
        {
            // hook decisions apply on combat channels too (buff gain 603, aetheryte ticket 503/535); only chat-side rules skip them
            if (chatType is ChatType.Echo ||
                IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue, extractedTextValue,
                    normalizedText))
            {
                // custom Allow filters outrank built-in rules, so let normal evaluation + the whitelist decide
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
                if (HandleBetterMessages(message, chatType, rawTextValue, extractedTextValue, normalizedText))
                {
                    return;
                }
            }
        }
        // lines a show rule allowed on the hook still need their improved rewrite (instances, mark bills)
        else if (HandleBetterMessages(message, chatType, rawTextValue, extractedTextValue, normalizedText))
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
            isHandled = EvaluateChannelRules(message, chatType, rawTextValue, extractedTextValue, normalizedText,
                out rulesMatched);
        }

        FinishChatHandling(message, chatType, rawTextValue, extractedTextValue, normalizedText, ref isHandled,
            rulesMatched);
    }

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
