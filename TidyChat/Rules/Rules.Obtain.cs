namespace TidyChat;

public static partial class Rules
{
    private static void AddObtainRules(List<LocalizedFilterRule> rules)
    {
        rules.AddRange(ObtainCurrenciesItemRules);
        rules.AddRange(ObtainProgressHideRules);
        rules.AddRange(ObtainCurrenciesGilHideRules);
        rules.AddRange(AlliedSocietiesTribalHideRules);
        rules.AddRange(ObtainSystemClusterHideRules);
        rules.AddRange(ObtainCurrenciesMarkerHideRules);
        rules.AddRange(AlliedSocietiesMaterialsHideRules);
        rules.AddRange(ObtainCurrenciesTomestoneHideRules);
    }

    private static readonly LocalizedFilterRule[] ObtainCurrenciesItemRules =
    [
        new()
        {
            Name = "ShowObtainedQuestItems",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedQuestItems,
            LogMessageIds = [1232],
            StringChecks = [ChatStrings.QuestItemObtain],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            SoftHideLogMessage = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [1606],
            StringChecks = [ChatStrings.ObtainedSingleItem],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [743],
            StringChecks = [ChatStrings.ItemBoundToYou],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [1607],
            StringChecks = [ChatStrings.ObtainedItemQuantity],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [3617],
            StringChecks = [ChatStrings.ObtainedGearPiece],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [750, 3208],
            StringChecks = [ChatStrings.ObtainedSingleItem],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [3208],
            StringChecks = [ChatStrings.ObtainedSingleItem],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [751],
            StringChecks = [ChatStrings.ObtainedItemQuantity],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInventoryItemAdded",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => !c.HideInventoryItemAdded,
            LogMessageIds = [789],
            StringChecks = [ChatStrings.InventoryItemAdded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "HideInventoryItemAdded",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.HideInventoryItemAdded,
            Kind = RuleKind.Hide,
            LogMessageIds = [789],
            StringChecks = [ChatStrings.InventoryItemAdded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedItems",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [720],
            StringChecks = [ChatStrings.DiscardedItem],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesGilHideRules =
    [
        new()
        {
            Name = "HideObtainedGil",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = [1605, 1258, 1417],
            StringChecks = [ChatStrings.ObtainedGilMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Gil
        },
        new()
        {
            Name = "HideObtainedGil",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainedGilMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Gil
        },
        new()
        {
            Name = "HideObtainedGil",
            SettingsTab = "Currencies",
            Channel = ChatType.System,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = [1798, 10923],
            StringChecks = [ChatStrings.ReceivedGilMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "HideObtainedWolfMarks",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedWolfMarks,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainWolfMarks],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = ItemMarkerCatalog.Items.WolfMarks
        },
        new()
        {
            Name = "HideObtainedSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [1300],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Seal
        },
        new()
        {
            Name = "HideObtainedSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Seal
        },
        new()
        {
            Name = "HideObtainedVenture",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedVenture,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainVentureMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = ItemMarkerCatalog.Items.Venture
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesMarkerHideRules =
    [
        new()
        {
            Name = "HideObtainedAlliedSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedAlliedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainAlliedSealsMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = ItemMarkerCatalog.Items.AlliedSeals
        },
        new()
        {
            Name = "HideObtainedAlliedSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedAlliedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [4413],
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "HideObtainedCenturioSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedCenturioSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainCenturioSealsMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = ItemMarkerCatalog.Items.CenturioSeals
        },
        new()
        {
            Name = "HideObtainedCenturioSeals",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedCenturioSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [5200],
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "HideObtainedNuts",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedNuts,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainNutsMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = ItemMarkerCatalog.Items.Nuts
        },
        new()
        {
            Name = "HideObtainedNuts",
            SettingsTab = "Currencies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedNuts,
            Kind = RuleKind.Hide,
            LogMessageIds = [5202],
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesTomestoneHideRules =
    [
        new()
        {
            Name = "HideTomestoneWeeklyCap",
            SettingsTab = "Currencies",
            Channel = ChatType.Error,
            Setting = c => c.HideTomestoneWeeklyCap,
            Kind = RuleKind.Hide,
            LogMessageIds = [2174],
            RegexChecks = [ChatStrings.TomestoneWeeklyCap],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] AlliedSocietiesTribalHideRules =
    [
        new()
        {
            Name = "HideObtainedTribalCurrency",
            SettingsTab = "Allied Societies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedTribalCurrency,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Tribal
        }
    ];

    private static readonly LocalizedFilterRule[] AlliedSocietiesMaterialsHideRules =
    [
        new()
        {
            Name = "HideObtainedMaterials",
            SettingsTab = "Allied Societies",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedMaterials,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainMaterialsMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Materials
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainSystemClusterHideRules =
    [
        new()
        {
            Name = "HideObtainedClusters",
            SettingsTab = "System",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedClusters,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainClusterMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Clusters
        }
    ];
}
