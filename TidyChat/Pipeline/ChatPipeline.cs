using Lumina.Text.ReadOnly;
using System.Threading;
using static TidyChat.TidyChatPlugin;
namespace TidyChat.Pipeline;

// decides and applies everything for one printed chat line; the plugin only forwards the game event
internal sealed partial class ChatPipeline
{
    private const string EchoPassthroughRuleName = "Echo passthrough";

    internal readonly LogMessageChatSync _logSync = new(() => Clock.NowMs());

    private readonly Queue<(string Message, long ExpiresAtTicks)> _chatHistory = new();
    private readonly Lock _chatHistoryLock = new();

    internal DateTime _serverAnnouncementLoginGraceEnd = DateTime.MinValue;

    internal long _sessionBlockedMessages;

    internal Configuration Configuration { get; set; } = null!;

    // the plugin routes this through its debug-log dedup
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
        if (Configuration.EnableDebugMode)
        {
            _logSync.RememberSeen(id, text, Configuration);
        }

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
            var protectedByShowRule = false;
            if ((chatType is ChatType.System or ChatType.Notice or ChatType.Urgent) &&
                Configuration.ServerAnnouncementMode != ServerAnnouncementMode.ShowAll)
            {
                protectedByShowRule =
                    IsProtectedByActiveShowRule(chatType, normalizedText, message.Message.TextValue, out _);
            }
            announcementAction = HandleServerAnnouncements(message, chatType, normalizedText, protectedByShowRule);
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
            // Skip channel rules, but still FinishChatHandling so custom filters can override.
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
            var channelResult = EvaluateChannelRules(message, chatType, rawTextValue, extractedTextValue,
                normalizedText, out rulesMatched);
            isHandled = channelResult ?? false;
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
