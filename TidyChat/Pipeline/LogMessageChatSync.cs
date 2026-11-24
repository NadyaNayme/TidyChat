using System.Threading;
namespace TidyChat.Pipeline;

public enum LogMessageChatEffect
{
    None,
    PreserveVisible,
    PreserveHidden
}

public readonly record struct LogMessageChatSyncResult(LogMessageChatEffect Effect, string? DecidingRuleName);

// carries each hook verdict to the chat line it prints; the clock is injectable so replays can run on capture time
internal sealed class LogMessageChatSync(Func<long>? now = null)
{
    private const int MaxSetSize = 1000;

    private readonly HashSet<string> _allowed = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _blocked = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _blockRuleByText = new(StringComparer.OrdinalIgnoreCase);
    private readonly PendingLogMessageIds _pendingAllowed = new(now: now);
    private readonly PendingLogMessageIds _pendingBlocked = new(now: now);
    private readonly PendingLogMessageIds _pendingCustomFilter = new(now: now);
    private readonly Lock _lock = new();

    public void RememberAllowText(string text, Configuration config) => RememberChatMatchTexts(_allowed, text, config);

    public void RememberBlockText(string text, string? ruleName, Configuration config) =>
        RememberChatMatchTexts(_blocked, text, config, _blockRuleByText, ruleName);

    public void RememberAllow(uint logMessageId)
    {
        lock (_lock)
        {
            _pendingAllowed.Add(logMessageId);
        }
    }

    public void RememberBlock(uint logMessageId)
    {
        lock (_lock)
        {
            _pendingBlocked.Add(logMessageId);
        }
    }

    public void RememberCustomFilterAllow(uint logMessageId)
    {
        lock (_lock)
        {
            _pendingCustomFilter.Add(logMessageId);
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _pendingAllowed.Clear();
            _pendingBlocked.Clear();
            _pendingCustomFilter.Clear();
            _allowed.Clear();
            _blocked.Clear();
            _blockRuleByText.Clear();
        }
    }

    public LogMessageChatSyncResult Resolve(ChatType chatType, string rawTextValue, string extractedTextValue,
        string normalizedText, Configuration config)
    {
        string[] textCandidates = [rawTextValue, extractedTextValue, normalizedText];

        bool wasAllowedByLog;
        lock (_lock)
        {
            wasAllowedByLog = _allowed.Count > 0 && TryRemoveFromSet(_allowed, textCandidates, null, out _);
            if (wasAllowedByLog)
            {
                // the exact text already claimed this line; drop its pending id so it can't claim a later one
                TryConsumePendingAllowFrom(_pendingAllowed, chatType, normalizedText, false, config);
            }
        }
        if (wasAllowedByLog)
        {
            return new(LogMessageChatEffect.PreserveVisible, "LogMessage");
        }

        bool wasBlockedByLog;
        string? blockedByRuleName = null;
        lock (_lock)
        {
            wasBlockedByLog = _blocked.Count > 0 &&
                              TryRemoveFromSet(_blocked, textCandidates, _blockRuleByText, out blockedByRuleName);
            if (wasBlockedByLog)
            {
                TryConsumePendingBlockFrom(_pendingBlocked, chatType, normalizedText, false, config, out _);
            }
        }
        if (wasBlockedByLog)
        {
            if (config.ShowObtainedItems && ObtainCurrencyHelper.IsGenericItemObtainLine(normalizedText))
            {
                return new(LogMessageChatEffect.None, null);
            }

            return new(LogMessageChatEffect.PreserveHidden, blockedByRuleName ?? "LogMessage");
        }

        if (TryConsumeInventoryAddedBlock(normalizedText, config, out var inventoryRuleName))
        {
            return new(LogMessageChatEffect.PreserveHidden, inventoryRuleName);
        }

        if (TryConsumePendingAllow(chatType, normalizedText, config))
        {
            return new(LogMessageChatEffect.PreserveVisible, "LogMessage");
        }

        if (TryConsumePendingBlock(chatType, normalizedText, config, out var pendingBlockRuleName))
        {
            return new(LogMessageChatEffect.PreserveHidden, pendingBlockRuleName);
        }

        return new(LogMessageChatEffect.None, null);
    }

    private void RememberTexts(HashSet<string> target, string text,
        Dictionary<string, string>? ruleNameByText = null, string? ruleName = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        lock (_lock)
        {
            if (target.Count >= MaxSetSize)
            {
                target.Clear();
                if (ReferenceEquals(target, _blocked))
                {
                    _blockRuleByText.Clear();
                }
            }

            RememberTextVariant(target, text, ruleNameByText, ruleName);
            var trimmed = text.Trim();
            if (trimmed.Length > 0)
            {
                RememberTextVariant(target, trimmed, ruleNameByText, ruleName);
            }

            var lower = trimmed.ToLower(CultureInfo.CurrentCulture);
            if (lower.Length > 0)
            {
                RememberTextVariant(target, lower, ruleNameByText, ruleName);
            }
        }
    }

    private static void RememberTextVariant(HashSet<string> target, string text,
        Dictionary<string, string>? ruleNameByText, string? ruleName)
    {
        target.Add(text);
        if (ruleNameByText is not null && !string.IsNullOrEmpty(ruleName))
        {
            ruleNameByText[text] = ruleName;
        }
    }

    private void RememberChatMatchTexts(HashSet<string> target, string text, Configuration config,
        Dictionary<string, string>? ruleNameByText = null, string? ruleName = null)
    {
        RememberTexts(target, text, ruleNameByText, ruleName);
        if (string.IsNullOrWhiteSpace(config.PlayerName))
        {
            return;
        }

        var lower = text.Trim().ToLower(CultureInfo.CurrentCulture);
        if (lower.Length == 0)
        {
            return;
        }

        RememberTexts(target, NormalizeInput.ReplaceName(lower, config), ruleNameByText, ruleName);
    }

    private bool TryConsumePendingAllow(ChatType chatType, string normalizedText, Configuration config)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
        {
            return false;
        }

        lock (_lock)
        {
            if (TryConsumePendingAllowFrom(_pendingCustomFilter, chatType, normalizedText, false, config))
            {
                return true;
            }

            return TryConsumePendingAllowFrom(_pendingAllowed, chatType, normalizedText, true, config);
        }
    }

    private bool TryConsumePendingBlock(ChatType chatType, string normalizedText, Configuration config,
        out string? decidingRuleName)
    {
        decidingRuleName = null;
        if (string.IsNullOrWhiteSpace(normalizedText))
        {
            return false;
        }

        lock (_lock)
        {
            if (!TryConsumePendingBlockFrom(_pendingBlocked, chatType, normalizedText, true, config,
                    out var logMessageId))
            {
                return false;
            }

            decidingRuleName = ResolvePendingBlockRule(logMessageId, normalizedText, config);
            return true;
        }
    }

    private static string? ResolvePendingBlockRule(uint logMessageId, string normalizedText, Configuration config)
    {
        if (logMessageId == LogMessageHelper.InventoryItemAddedLogMessageId)
        {
            return nameof(Configuration.HideInventoryItemAdded);
        }

        if (Rules.LogMessageIdToRules.TryGetValue(logMessageId, out var pendingRules) &&
            LogMessageDecider.TryResolveLogMessageAllow(logMessageId, normalizedText, pendingRules, config,
                out var shouldAllow, out var ruleName, out _) &&
            !shouldAllow)
        {
            return ruleName;
        }

        return "LogMessage";
    }

    private static bool TryConsumePendingBlockFrom(PendingLogMessageIds pendingById, ChatType chatType,
        string normalizedText, bool requireShowRuleStillBlock, Configuration config, out uint matchedLogMessageId)
    {
        matchedLogMessageId = 0;
        if (pendingById.Count == 0)
        {
            return false;
        }

        foreach (var id in pendingById.ActiveIds())
        {
            if (!LogMessageHelper.PendingTextMatchesOnChannel(id, chatType, normalizedText))
            {
                continue;
            }
            if (requireShowRuleStillBlock &&
                (!Rules.LogMessageIdToRules.TryGetValue(id, out var pendingRules) ||
                 !LogMessageDecider.TryResolveLogMessageAllow(id, normalizedText, pendingRules, config,
                     out var shouldAllow, out _, out _) ||
                 shouldAllow))
            {
                continue;
            }

            pendingById.TryConsume(id);
            matchedLogMessageId = id;
            return true;
        }

        return false;
    }

    private static bool TryConsumePendingAllowFrom(PendingLogMessageIds pendingById, ChatType chatType,
        string normalizedText, bool requireShowRuleAllow, Configuration config)
    {
        if (pendingById.Count == 0)
        {
            return false;
        }

        foreach (var id in pendingById.ActiveIds())
        {
            if (!LogMessageHelper.PendingTextMatchesOnChannel(id, chatType, normalizedText))
            {
                continue;
            }
            if (requireShowRuleAllow &&
                (!Rules.LogMessageIdToRules.TryGetValue(id, out var pendingRules) ||
                 !LogMessageDecider.TryResolveLogMessageAllow(id, normalizedText, pendingRules, config,
                     out var stillAllow, out _, out _) ||
                 !stillAllow))
            {
                continue;
            }

            pendingById.TryConsume(id);
            return true;
        }

        return false;
    }

    private bool TryConsumeInventoryAddedBlock(string normalizedText, Configuration config,
        out string? decidingRuleName)
    {
        decidingRuleName = null;
        if (!config.HideInventoryItemAdded || !LogMessageHelper.MatchesInventoryAddedLine(normalizedText))
        {
            return false;
        }

        lock (_lock)
        {
            if (!_pendingBlocked.TryConsume(LogMessageHelper.InventoryItemAddedLogMessageId))
            {
                return false;
            }
        }

        decidingRuleName = nameof(Configuration.HideInventoryItemAdded);
        return true;
    }

    private static bool TryRemoveFromSet(HashSet<string> target, IReadOnlyList<string> candidates,
        Dictionary<string, string>? ruleNameByText, out string? decidingRuleName)
    {
        decidingRuleName = null;
        foreach (var candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                continue;
            }

            if (TryRemoveKey(target, ruleNameByText, candidate, out decidingRuleName))
            {
                return true;
            }

            var trimmed = candidate.Trim();
            if (trimmed.Length > 0 && TryRemoveKey(target, ruleNameByText, trimmed, out decidingRuleName))
            {
                return true;
            }

            var lower = trimmed.ToLower(CultureInfo.CurrentCulture);
            if (lower.Length > 0 && TryRemoveKey(target, ruleNameByText, lower, out decidingRuleName))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryRemoveKey(HashSet<string> target, Dictionary<string, string>? ruleNameByText,
        string key, out string? decidingRuleName)
    {
        decidingRuleName = null;
        if (!target.Remove(key))
        {
            return false;
        }

        if (ruleNameByText is not null && ruleNameByText.Remove(key, out var ruleName))
        {
            decidingRuleName = ruleName;
        }

        return true;
    }
}
