using Lumina.Excel.Sheets;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{

    private void ReloadGameDataCaches(bool validateRuleIds)
    {
        LoadTomestones(DataManager.GetExcelSheet<TomestonesItem>());
        LoadTribalCurrencies(DataManager.GetExcelSheet<BeastTribe>());
        LogMessageCatalog.Load(DataManager, Log);
        GameItems.Load(DataManager.GetExcelSheet<LogMessage>(Dalamud.Game.ClientLanguage.English),
            DataManager.GetExcelSheet<Item>(Dalamud.Game.ClientLanguage.English));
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
        Log.Information(
            $"Loaded {TribalCurrencies.Count} allied society currencies: {string.Join(", ", TribalCurrencies.Select(c => c.Name))}");
    }
}
