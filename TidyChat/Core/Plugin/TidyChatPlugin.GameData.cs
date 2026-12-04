using Lumina.Excel.Sheets;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    internal static void LoadFishingFlavorMessages(IEnumerable<FishingSpot> spots, IEnumerable<FishParameter> fish)
    {
        var messages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var row in spots)
            {
                var reach = $"{row.BigFishOnReach}".Trim();
                var end = $"{row.BigFishOnEnd}".Trim();
                var refresh = $"{row.BigFishOnRefresh}".Trim();

                if (!string.IsNullOrWhiteSpace(reach))
                {
                    messages.Add(reach);
                }
                if (!string.IsNullOrWhiteSpace(end))
                {
                    messages.Add(end);
                }
                if (!string.IsNullOrWhiteSpace(refresh))
                {
                    messages.Add(refresh);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to load fishing flavor messages from FishingSpot: " + ex);
        }

        try
        {
            foreach (var row in fish)
            {
                var lure1 = $"{row.Unknown_70_1}".Trim();
                var lure2 = $"{row.Unknown_70_2}".Trim();
                var lure3 = $"{row.Unknown_70_3}".Trim();

                if (!string.IsNullOrWhiteSpace(lure1))
                {
                    messages.Add(lure1);
                }
                if (!string.IsNullOrWhiteSpace(lure2))
                {
                    messages.Add(lure2);
                }
                if (!string.IsNullOrWhiteSpace(lure3))
                {
                    messages.Add(lure3);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to load lure flavor messages from FishParameter: " + ex);
        }

        FishingFlavorMessages = messages;
        Log.Information($"Loaded {FishingFlavorMessages.Count} fishing flavor messages.");
    }

    private void ReloadGameDataCaches(bool validateRuleIds)
    {
        LoadTomestones(DataManager.GetExcelSheet<TomestonesItem>());
        LoadTribalCurrencies(DataManager.GetExcelSheet<BeastTribe>());
        LoadFishingFlavorMessages(DataManager.GetExcelSheet<FishingSpot>(), DataManager.GetExcelSheet<FishParameter>());
        LogMessageCatalog.Load(DataManager, Log);
        ItemMarkerCatalog.Load(DataManager, Log);
        GameItems.Load(DataManager.GetExcelSheet<LogMessage>(Dalamud.Game.ClientLanguage.English),
            DataManager.GetExcelSheet<Item>(Dalamud.Game.ClientLanguage.English));
        ServerAnnouncementCatalog.Load(DataManager, Log);
        Rules.RebuildLogMessageIdLookup();
        if (validateRuleIds)
        {
            LogMessageCatalog.ValidateRuleIds(Rules.EnumerateReferencedLogMessageIds(), Log);
            LogMessageCatalog.ValidateRuleChannels(Rules.AllRules, Log);
        }
    }

    internal static void LoadTomestones(Lumina.Excel.ExcelSheet<TomestonesItem> sheet)
    {
        List<TomestoneInfo> tomestones = [];
        try
        {
            Dictionary<uint, (uint RowId, string Name, uint ItemId)> bestPerSlot = [];
            foreach (var row in sheet)
            {
                var slotId = row.Tomestones.RowId;
                if (slotId == 0)
                {
                    continue;
                }
                var name = $"{row.Item.Value.Name}";
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }
                if (!bestPerSlot.TryGetValue(slotId, out var existing) || row.RowId > existing.RowId)
                {
                    bestPerSlot[slotId] = (row.RowId, name, row.Item.RowId);
                }
            }
            foreach (var (rowId, name, itemId) in bestPerSlot.Values)
            {
                tomestones.Add(new(rowId, name, itemId));
            }
        }
        catch (Exception ex)
        {
            Log.Error("Failed to load tomestone data from Lumina: " + ex);
        }
        Tomestones = tomestones.AsReadOnly();
        Log.Information($"Loaded {Tomestones.Count} tomestones: {string.Join(", ", Tomestones.Select(t => t.Name))}");
    }

    // must run before ItemMarkerCatalog.Load, which needs these ids
    internal static void LoadTribalCurrencies(Lumina.Excel.ExcelSheet<BeastTribe> sheet)
    {
        List<TomestoneInfo> currencies = [];
        try
        {
            foreach (var row in sheet)
            {
                if (row.CurrencyItem.ValueNullable is not { } item || $"{item.Name}".Trim() is not { Length: > 0 } name)
                {
                    continue;
                }

                currencies.Add(new(item.RowId, name, item.RowId));
            }

            currencies.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
        }
        catch (Exception ex)
        {
            Log.Error("Failed to load allied society currency data from Lumina: " + ex);
        }

        TribalCurrencies = currencies.AsReadOnly();
        ItemMarkerCatalog.Items.TribalCurrency = [.. currencies.Select(currency => currency.RowId)];
        Log.Information(
            $"Loaded {TribalCurrencies.Count} allied society currencies: {string.Join(", ", TribalCurrencies.Select(c => c.Name))}");
    }
}
