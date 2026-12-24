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
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedQuestItems,
            LogMessageIds = [1259],
        },
        new()
        {
            Name = "ShowObtainedQuestItems",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedQuestItems,
            LogMessageIds = [2031],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [1606],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [743],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [1607],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [3617],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [750, 3208],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [3208],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [751],
        },
        new()
        {
            Name = "ShowInventoryItemAdded",
            Channel = ChatType.System,
            Setting = c => !c.HideInventoryItemAdded,
            LogMessageIds = [789],
        },
        new()
        {
            Name = "HideInventoryItemAdded",
            Channel = ChatType.System,
            Setting = c => c.HideInventoryItemAdded,
            Kind = RuleKind.Hide,
            LogMessageIds = [789],
        },
        new()
        {
            Name = "ShowObtainedItems",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedItems,
            LogMessageIds = [720],
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesGilHideRules =
    [
        new()
        {
            Name = "HideObtainedGil",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = [1605, 1258, 1417],
            ObtainMarker = ObtainMarker.Gil
        },
        new()
        {
            Name = "HideObtainedGil",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Gil
        },
        new()
        {
            Name = "HideObtainedGil",
            Channel = ChatType.System,
            Setting = c => c.HideObtainedGil,
            Kind = RuleKind.Hide,
            LogMessageIds = [1798, 10923],
        },
        new()
        {
            Name = "HideObtainedWolfMarks",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedWolfMarks,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = GameItems.WolfMarks
        },
        new()
        {
            Name = "HideObtainedSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [1300],
            ObtainMarker = ObtainMarker.Seal
        },
        new()
        {
            Name = "HideObtainedSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Seal
        },
        new()
        {
            Name = "HideObtainedVenture",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedVenture,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = GameItems.Venture
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesMarkerHideRules =
    [
        new()
        {
            Name = "HideObtainedAlliedSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedAlliedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = GameItems.AlliedSeals
        },
        new()
        {
            Name = "HideObtainedAlliedSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedAlliedSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [4413],
        },
        new()
        {
            Name = "HideObtainedCenturioSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedCenturioSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = GameItems.CenturioSeals
        },
        new()
        {
            Name = "HideObtainedCenturioSeals",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedCenturioSeals,
            Kind = RuleKind.Hide,
            LogMessageIds = [5200],
        },
        new()
        {
            Name = "HideObtainedNuts",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedNuts,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Item,
            ObtainMarkerItemId = GameItems.Nuts
        },
        new()
        {
            Name = "HideObtainedNuts",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedNuts,
            Kind = RuleKind.Hide,
            LogMessageIds = [5202],
        },
        new()
        {
            Name = "HideObtainedOccultCurrency",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedOccultCurrency,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.OccultCrescent
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainCurrenciesTomestoneHideRules =
    [
        new()
        {
            Name = "HideTomestoneWeeklyCap",
            Channel = ChatType.Error,
            Setting = c => c.HideTomestoneWeeklyCap,
            Kind = RuleKind.Hide,
            LogMessageIds = [2174],
            When = m => TidyChatPlugin.Tomestones.Any(t => t.ItemId == m.Item),
        }
    ];

    private static readonly LocalizedFilterRule[] AlliedSocietiesTribalHideRules =
    [
        new()
        {
            Name = "HideObtainedTribalCurrency",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedTribalCurrency,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Tribal
        }
    ];

    private static readonly LocalizedFilterRule[] AlliedSocietiesMaterialsHideRules =
    [
        new()
        {
            Name = "HideObtainedMaterials",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedMaterials,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Materials
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainSystemClusterHideRules =
    [
        new()
        {
            Name = "HideObtainedClusters",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedClusters,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Clusters
        }
    ];
}
