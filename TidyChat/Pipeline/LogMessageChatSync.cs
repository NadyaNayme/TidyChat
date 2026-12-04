using System.Text.RegularExpressions;
using System.Threading;
namespace TidyChat.Pipeline;

public enum LogMessageChatEffect
{
    None,
    PreserveVisible,
    PreserveHidden
}

public readonly record struct LogMessageChatSyncResult(LogMessageChatEffect Effect, string? DecidingRuleName,
    bool CustomFilter = false);

// carries each hook verdict to the chat line it prints; entries expire so a leftover can't claim a later line (#132)
internal sealed class LogMessageChatSync(Func<long>? now = null)
{
    internal const long LifetimeMs = 2000;
    // a loading screen can hold the chat line back for seconds after its game message
    internal const long SeenLifetimeMs = 10_000;

    private enum Kind
    {
        Allow,
        CustomFilterAllow,
        CustomFilterBlock,
        Block,
        // a currency hide, not the id's rules, decided it; rechecking those rules on chat would undo it
        NonRuleBlock
    }

    private sealed record Entry(uint? Id, Kind Kind, string? Text, HashSet<string>? Texts, string? Rule, long ExpiresAt);

    private readonly List<Entry> _entries = [];
    private readonly List<(uint Id, HashSet<string> Texts, long ExpiresAt)> _seen = [];
    private readonly Func<long> _now = now ?? (static () => Environment.TickCount64);
    private readonly Lock _lock = new();

    internal Action<uint?, bool, string?>? Expired { get; set; }

    public void RememberAllow(uint? logMessageId, string? text, bool customFilter, Configuration config) =>
        Add(logMessageId, customFilter ? Kind.CustomFilterAllow : Kind.Allow, text, null, config);

    public void RememberBlock(uint? logMessageId, string? text, string? ruleName, Configuration config,
        bool fromRules = true, bool customFilter = false) =>
        Add(logMessageId, customFilter ? Kind.CustomFilterBlock : fromRules ? Kind.Block : Kind.NonRuleBlock, text,
            ruleName, config);

    public void Clear()
    {
        lock (_lock)
        {
            _entries.Clear();
        }
    }

    public LogMessageChatSyncResult Resolve(ChatType chatType, string rawTextValue, string extractedTextValue,
        string normalizedText, Configuration config)
    {
        string[] candidates =
        [
            .. new[] { rawTextValue, extractedTextValue, normalizedText }
                .Where(text => !string.IsNullOrWhiteSpace(text)).Select(Comparable)
        ];
        lock (_lock)
        {
            Prune();
            // custom filters are the final say; otherwise the oldest verdict for this text wins (silent duplicates come later)
            if ((Take(e => IsCustomFilter(e) && TextMatches(e, candidates)) ??
                 Take(e => TextMatches(e, candidates))) is { } claimed)
            {
                return IsBlock(claimed)
                    ? new(LogMessageChatEffect.PreserveHidden, claimed.Rule ?? "LogMessage", IsCustomFilter(claimed))
                    : new(LogMessageChatEffect.PreserveVisible, "LogMessage");
            }

            if (config.HideInventoryItemAdded && LogMessageHelper.MatchesInventoryAddedLine(normalizedText) &&
                Take(e => IsBlock(e) && e.Id == LogMessageHelper.InventoryItemAddedLogMessageId) is not null)
            {
                return new(LogMessageChatEffect.PreserveHidden, nameof(Configuration.HideInventoryItemAdded));
            }

            if (string.IsNullOrWhiteSpace(normalizedText))
            {
                return new(LogMessageChatEffect.None, null);
            }

            if (Take(e => IsCustomFilter(e) && TemplateMatches(e, chatType, normalizedText)) is { } custom)
            {
                return IsBlock(custom)
                    ? new(LogMessageChatEffect.PreserveHidden, custom.Rule ?? "LogMessage", CustomFilter: true)
                    : new(LogMessageChatEffect.PreserveVisible, "LogMessage");
            }

            if (Take(e => e.Kind is Kind.Allow && TemplateMatches(e, chatType, normalizedText) &&
                          RulesStillDecide(e.Id!.Value, normalizedText, config, allow: true)) is not null)
            {
                return new(LogMessageChatEffect.PreserveVisible, "LogMessage");
            }

            if (Take(e => e.Kind is Kind.NonRuleBlock && TemplateMatches(e, chatType, normalizedText)) is { } nonRule)
            {
                return new(LogMessageChatEffect.PreserveHidden, nonRule.Rule ?? "LogMessage");
            }

            if (Take(e => e.Kind is Kind.Block && TemplateMatches(e, chatType, normalizedText) &&
                          RulesStillDecide(e.Id!.Value, normalizedText, config, allow: false)) is { Id: { } id })
            {
                return new(LogMessageChatEffect.PreserveHidden, PendingBlockRule(id, normalizedText, config));
            }

            return new(LogMessageChatEffect.None, null);
        }
    }

    private void Add(uint? logMessageId, Kind kind, string? text, string? ruleName, Configuration config)
    {
        var texts = string.IsNullOrWhiteSpace(text) ? null : TextVariants(text, config);
        if (logMessageId is null && texts is null)
        {
            return;
        }

        lock (_lock)
        {
            Prune();
            _entries.Add(new(logMessageId, kind, text, texts, ruleName, _now() + LifetimeMs));
        }
    }

    public void RememberSeen(uint logMessageId, string? text, Configuration config)
    {
        lock (_lock)
        {
            var current = _now();
            _seen.RemoveAll(seen => seen.ExpiresAt <= current);
            _seen.Add((logMessageId, string.IsNullOrWhiteSpace(text) ? [] : TextVariants(text, config), current + SeenLifetimeMs));
        }
    }

    // plugins print without a game message, so a line no recent one explains is theirs
    public bool PrintedByGame(string rawTextValue, string extractedTextValue, string normalizedText)
    {
        if (NumberFor(rawTextValue, extractedTextValue, normalizedText) is not null)
        {
            return true;
        }

        lock (_lock)
        {
            var current = _now();
            return _seen.Any(seen => seen.ExpiresAt > current && LogMessageCatalog.Matches(seen.Id, normalizedText));
        }
    }

    public uint? NumberFor(string rawTextValue, string extractedTextValue, string normalizedText)
    {
        string[] candidates =
        [
            .. new[] { rawTextValue, extractedTextValue, normalizedText }
                .Where(text => !string.IsNullOrWhiteSpace(text)).Select(Comparable)
        ];
        lock (_lock)
        {
            var current = _now();
            foreach (var seen in _seen)
            {
                if (seen.ExpiresAt > current && candidates.Any(seen.Texts.Contains))
                {
                    return seen.Id;
                }
            }
        }
        return null;
    }

    private Entry? Take(Func<Entry, bool> match)
    {
        var index = _entries.FindIndex(e => match(e));
        if (index < 0)
        {
            return null;
        }

        var entry = _entries[index];
        _entries.RemoveAt(index);
        return entry;
    }

    private void Prune()
    {
        var current = _now();
        _entries.RemoveAll(e =>
        {
            if (e.ExpiresAt > current)
            {
                return false;
            }

            Expired?.Invoke(e.Id, IsBlock(e), e.Text);
            return true;
        });
    }

    // chat keeps the game's private-use icons (item links, status icons) and drops no-break spaces; the hook text has neither
    private static readonly Regex Noise = new(@"[- ]", RegexOptions.None, TimeSpan.FromSeconds(1));
    private static readonly Regex Spaces = new(@"\s+", RegexOptions.None, TimeSpan.FromSeconds(1));

    private static string Comparable(string text) =>
        Spaces.Replace(Noise.Replace(text, string.Empty), " ").Trim().ToLower(CultureInfo.CurrentCulture);

    private static HashSet<string> TextVariants(string text, Configuration config)
    {
        HashSet<string> texts = [Comparable(text)];
        if (!string.IsNullOrWhiteSpace(config.PlayerName))
        {
            texts.Add(Comparable(NormalizeInput.ReplaceName(text.Trim().ToLower(CultureInfo.CurrentCulture), config)));
        }
        return texts;
    }

    private static bool TextMatches(Entry entry, string[] candidates) =>
        entry.Texts is { } texts && candidates.Any(texts.Contains);

    private static bool IsBlock(Entry entry) => entry.Kind is Kind.Block or Kind.NonRuleBlock or Kind.CustomFilterBlock;

    private static bool IsCustomFilter(Entry entry) => entry.Kind is Kind.CustomFilterAllow or Kind.CustomFilterBlock;

    private static bool TemplateMatches(Entry entry, ChatType chatType, string normalizedText) =>
        entry.Id is { } id && LogMessageHelper.PendingTextMatchesOnChannel(id, chatType, normalizedText);

    // the chat text can differ from the hook text, so an ID-only claim must still resolve the same way on it
    private static bool RulesStillDecide(uint logMessageId, string normalizedText, Configuration config, bool allow) =>
        Rules.LogMessageIdToRules.TryGetValue(logMessageId, out var rules) &&
        LogMessageDecider.TryResolveLogMessageAllow(logMessageId, normalizedText, rules, config,
            out var shouldAllow, out _, out _) &&
        shouldAllow == allow;

    private static string? PendingBlockRule(uint logMessageId, string normalizedText, Configuration config)
    {
        if (logMessageId == LogMessageHelper.InventoryItemAddedLogMessageId)
        {
            return nameof(Configuration.HideInventoryItemAdded);
        }

        if (Rules.LogMessageIdToRules.TryGetValue(logMessageId, out var rules) &&
            LogMessageDecider.TryResolveLogMessageAllow(logMessageId, normalizedText, rules, config,
                out var shouldAllow, out var ruleName, out _) &&
            !shouldAllow)
        {
            return ruleName;
        }

        return "LogMessage";
    }
}
