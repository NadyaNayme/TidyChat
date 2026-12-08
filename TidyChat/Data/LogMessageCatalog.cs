using Dalamud.Game;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using Lumina.Text.Payloads;
using Lumina.Text.ReadOnly;
using System.Text;
using System.Text.RegularExpressions;
using TidyChat.Localization.Data;
namespace TidyChat.Data;

public static partial class LogMessageCatalog
{
    [GeneratedRegex("\u0001(?:\\s*\u0001)*", RegexOptions.None, 1000)]
    private static partial Regex MacroRun();

    public static readonly uint[] SharedObtainTemplateIds = [657, 1259];

    private static readonly Dictionary<uint, TemplateToken[]> TemplateTokensById = [];
    private static readonly Dictionary<uint, string> TemplateTextById = [];
    private static readonly Dictionary<uint, byte> LogKindById = [];
    private static readonly Dictionary<uint, ushort> DisplayFlagsById = [];

    private static Lumina.Excel.ExcelSheet<LogMessage>? s_sheet;

    private static readonly string[] CompactLinePrefixes =
    [
        "Novice - ",
        "Beginner - ",
        "(NEULINGE) ",
        "(RdN) "
    ];

    public static bool IsLoaded { get; private set; }

    internal static void LoadForTests(IReadOnlyDictionary<uint, string> templates, byte logKind = 57)
    {
        TemplateTokensById.Clear();
        TemplateTextById.Clear();
        LogKindById.Clear();
        DisplayFlagsById.Clear();
        s_sheet = null;
        IsLoaded = false;

        foreach (var (id, text) in templates)
        {
            LogKindById[id] = logKind;
            TemplateTextById[id] = text;
            AddTokens(id, text);
        }

        IsLoaded = templates.Count > 0;
    }

    public static void Load(IDataManager dataManager, IPluginLog log) => Load(dataManager.GetExcelSheet<LogMessage>(), log);

    internal static void Load(Lumina.Excel.ExcelSheet<LogMessage> sheet, IPluginLog log)
    {
        TemplateTokensById.Clear();
        TemplateTextById.Clear();
        LogKindById.Clear();
        DisplayFlagsById.Clear();
        s_sheet = sheet;
        IsLoaded = false;

        try
        {
            foreach (var row in sheet)
            {
                LogKindById[row.RowId] = (byte)row.LogKind.RowId;
                DisplayFlagsById[row.RowId] = row.DisplayFlags;

                var template = row.Text;
                var text = template.ExtractText().Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                TemplateTextById[row.RowId] = text;

                AddTokens(row.RowId, BuildMarkedText(template));
            }

            IsLoaded = true;
            log.Information(
                $"LogMessageCatalog: loaded {TemplateTextById.Count} LogMessage templates from Lumina.");
        }
        catch (Exception ex)
        {
            log.Error("LogMessageCatalog: failed to load LogMessage sheet: " + ex);
        }
    }

    private static void AddTokens(uint logMessageId, string markedText)
    {
        var tokens = LogMessageTokenExtractor.ExtractTokens(markedText);
        if (tokens.Length == 0)
        {
            return;
        }
        TemplateTokensById[logMessageId] = tokens;
    }

    internal static string BuildMarkedText(ReadOnlySeString template)
    {
        var builder = new StringBuilder();
        foreach (var payload in template)
        {
            if (payload.Type == ReadOnlySePayloadType.Text)
            {
                builder.Append(Encoding.UTF8.GetString(payload.Body.Span));
                continue;
            }

            builder.Append(payload.MacroCode switch
            {
                MacroCode.NewLine or MacroCode.NonBreakingSpace => " ",
                MacroCode.Hyphen => "-",
                MacroCode.SoftHyphen => "",
                _ => LogMessageTokenExtractor.MacroMarker.ToString()
            });
        }
        return builder.ToString().Trim();
    }

    // the first flag is the chat line, every other one is some notice on screen
    public static bool PrintsToChat(uint logMessageId) => (DisplayFlagsById.GetValueOrDefault(logMessageId, (ushort)1) & 1) != 0;

    public static bool PrintsOnlyToChat(uint logMessageId) => DisplayFlagsById.GetValueOrDefault(logMessageId) == 1;

    public static bool HasTokens(uint logMessageId) => TemplateTokensById.ContainsKey(logMessageId);

    public static bool IsDistinctive(uint logMessageId) =>
        TemplateTokensById.TryGetValue(logMessageId, out var tokens) &&
        tokens.Sum(token => token.Text.Count(char.IsLetter)) >= 8;

    public static string? ExampleLine(uint logMessageId)
    {
        var marked = s_sheet?.GetRowOrDefault(logMessageId) is { } row
            ? BuildMarkedText(row.Text)
            : TemplateTextById.GetValueOrDefault(logMessageId);
        if (string.IsNullOrWhiteSpace(marked))
        {
            return null;
        }

        var line = MacroRun().Replace(marked.Replace("\u0001.\u0001", "\u0001", StringComparison.Ordinal), "...").Trim();
        return line.Any(char.IsLetter) ? line : null;
    }

    public static bool TryGetCompactLine(uint logMessageId, out string line)
    {
        line = string.Empty;
        if (!TemplateTextById.TryGetValue(logMessageId, out var template))
        {
            return false;
        }

        var firstLine = template.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[0];
        foreach (var prefix in CompactLinePrefixes)
        {
            if (firstLine.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                firstLine = firstLine[prefix.Length..].TrimStart();
                break;
            }
        }

        if (string.IsNullOrWhiteSpace(firstLine))
        {
            return false;
        }
        line = firstLine;
        return true;
    }

    public static bool Matches(uint logMessageId, string normalizedText)
    {
        if (!TemplateTokensById.TryGetValue(logMessageId, out var tokens))
        {
            return false;
        }

        foreach (var token in tokens)
        {
            if (!token.IsIn(normalizedText))
            {
                return false;
            }
        }

        return true;
    }

    public static ChatType? GetChatTypeForId(uint logMessageId)
    {
        if (!LogKindById.TryGetValue(logMessageId, out var logKind))
        {
            return null;
        }
        return (ChatType)logKind;
    }

    public static void ValidateRuleIds(IEnumerable<uint> referencedIds, IPluginLog log)
    {
        if (!IsLoaded)
        {
            return;
        }

        var missing = new List<uint>();
        var seen = new HashSet<uint>();
        foreach (var id in referencedIds)
        {
            if (!seen.Add(id))
            {
                continue;
            }
            if (!LogKindById.ContainsKey(id))
            {
                missing.Add(id);
            }
        }

        if (missing.Count == 0)
        {
            return;
        }

        missing.Sort();
        log.Warning(
            $"LogMessageCatalog: {missing.Count} rule LogMessage ID(s) not found in the Lumina sheet " +
            $"(game patch drift or retired messages): {string.Join(", ", missing)}");
    }

    public static void ValidateRuleChannels(IEnumerable<LocalizedFilterRule> rules, IPluginLog log)
    {
        if (!IsLoaded)
        {
            return;
        }

        foreach (var rule in rules)
        {
            if (rule.LogMessageIds is not { Length: > 0 })
            {
                continue;
            }

            ChatType? sheetChannel = null;
            var mixedKinds = false;
            foreach (var id in rule.LogMessageIds)
            {
                if (!LogKindById.TryGetValue(id, out var logKind))
                {
                    continue;
                }
                var channel = (ChatType)logKind;
                if (sheetChannel is null)
                {
                    sheetChannel = channel;
                }
                else if (sheetChannel != channel)
                {
                    mixedKinds = true;
                    break;
                }
            }

            if (mixedKinds || sheetChannel is null || sheetChannel == rule.Channel)
            {
                continue;
            }

            log.Warning(
                $"Rule '{rule.Name}' uses Channel={rule.Channel} but Lumina LogKind={sheetChannel} " +
                $"for LogMessage ID(s): {string.Join(", ", rule.LogMessageIds)}");
        }
    }

}
