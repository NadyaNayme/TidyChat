using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using TidyChat.Localization.Data;
namespace TidyChat.Data;

public static class ItemMarkerCatalog
{
    private static readonly Dictionary<uint, string[]> MarkersByItemId = [];

    public static bool IsLoaded { get; private set; }

    internal static void ResetForTests()
    {
        MarkersByItemId.Clear();
        IsLoaded = false;
    }

    public static void Load(IDataManager dataManager, IPluginLog log) => Load(dataManager.GetExcelSheet<Item>(), log);

    internal static void Load(Lumina.Excel.ExcelSheet<Item> sheet, IPluginLog log)
    {
        MarkersByItemId.Clear();
        IsLoaded = false;

        try
        {
            var tracked = new HashSet<uint>([.. Items.AllTracked, .. Items.TribalCurrency]);
            foreach (var row in sheet)
            {
                if (!tracked.Contains(row.RowId))
                {
                    continue;
                }

                var name = $"{row.Name}".Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                var tokens = LogMessageTokenExtractor.Extract(name);
                if (tokens.Length > 0)
                {
                    MarkersByItemId[row.RowId] = tokens;
                }
            }

            IsLoaded = true;
            log.Information($"ItemMarkerCatalog: loaded markers for {MarkersByItemId.Count} obtain items.");
        }
        catch (Exception ex)
        {
            log.Error("ItemMarkerCatalog: failed to load Item sheet: " + ex);
        }
    }

    public static bool Matches(uint itemId, string normalizedText, LocalizedStrings? fallback = null)
    {
        if (itemId == Items.Venture)
        {
            return L10N.Get(ChatStrings.ObtainedVenture).IsMatch(normalizedText);
        }

        if (MarkersByItemId.TryGetValue(itemId, out var tokens) && tokens.All(normalizedText.Contains))
        {
            return true;
        }

        if (fallback is { } fb)
        {
            return TextMatchHelper.MatchesAllTokens(normalizedText, fb);
        }
        return false;
    }

    public static bool MatchesAny(IEnumerable<uint> itemIds, string normalizedText, LocalizedStrings? fallback = null)
    {
        foreach (var itemId in itemIds)
        {
            if (Matches(itemId, normalizedText))
            {
                return true;
            }
        }

        if (fallback is { } fb)
        {
            return TextMatchHelper.MatchesAllTokens(normalizedText, fb);
        }
        return false;
    }

    public static bool MatchesAnyGrandCompanySeal(string normalizedText)
    {
        if (Matches(Items.AlliedSeals, normalizedText) ||
            Matches(Items.CenturioSeals, normalizedText) ||
            Matches(Items.WolfMarks, normalizedText))
        {
            return false;
        }

        if (Matches(Items.StormSeal, normalizedText) ||
            Matches(Items.SerpentSeal, normalizedText) ||
            Matches(Items.FlameSeal, normalizedText))
        {
            return true;
        }

        return L10N.Get(ChatStrings.ObtainedSeals).IsMatch(normalizedText);
    }

    public static class Items
    {
        public const uint WolfMarks = 25;
        public const uint StormSeal = 20;
        public const uint SerpentSeal = 21;
        public const uint FlameSeal = 22;
        public const uint AlliedSeals = 27;
        public const uint CenturioSeals = 10307;
        public const uint Venture = 21072;
        public const uint Nuts = 26533;

        public static readonly uint[] ElementalAll =
        [
            2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19
        ];

        public static readonly uint[] ElementalClusters = [14, 15, 16, 17, 18, 19];

        public static uint[] TribalCurrency { get; internal set; } = [];

        public static readonly uint[] AllTracked =
        [
            WolfMarks, StormSeal, SerpentSeal, FlameSeal, AlliedSeals, CenturioSeals, Venture, Nuts,
            ..ElementalAll
        ];
    }
}

public sealed record TomestoneInfo(uint RowId, string Name, uint ItemId = 0);
