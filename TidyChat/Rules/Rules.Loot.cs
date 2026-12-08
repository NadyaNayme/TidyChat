namespace TidyChat;

public static partial class Rules
{
    private static void AddLootRules(List<LocalizedFilterRule> rules)
    {
        rules.AddRange(LootPartyEarlyRules);
        rules.AddRange(LootGatheringShardRules);
        rules.AddRange(LootPartyLateRules);
    }

    private static readonly LocalizedFilterRule[] LootPartyEarlyRules =
    [
        new()
        {
            Name = "ShowLootRoll",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowLootRoll,
            LogMessageIds = [1231],
            When = m => !m.ByOther,
        },
        new()
        {
            Name = "ShowCastLot",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowCastLot,
            LogMessageIds = [5180],
            When = m => !m.ByOther,
        }
    ];

    private static readonly LocalizedFilterRule[] LootPartyLateRules =
    [
        new()
        {
            Name = "ShowOthersLootRoll",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowOthersLootRoll,
            LogMessageIds = [1231],
            When = m => m.ByOther,
        },
        new()
        {
            Name = "ShowOthersCastLot",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowOthersCastLot,
            LogMessageIds = [5180],
            When = m => m.ByOther,
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootRoll,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            ObtainMarker = ObtainMarker.OtherPlayer,
            ExcludePlayerObtain = true,
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.OtherPlayer,
            ExcludePlayerObtain = true,
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Materials,
            ExcludePlayerObtain = true
        }
    ];

    private static readonly LocalizedFilterRule[] LootGatheringShardRules =
    [
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.Gathering,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            ObtainMarker = ObtainMarker.Elemental,
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootRoll,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            ObtainMarker = ObtainMarker.Elemental
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Elemental
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [1233],
            ObtainMarker = ObtainMarker.Elemental,
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [1606, 1607, 750, 751],
            ObtainMarker = ObtainMarker.Elemental,
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [3538, 1049, 1050, 1053, 1054],
            ObtainMarker = ObtainMarker.Elemental,
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.System,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [4322, 4323],
            ObtainMarker = ObtainMarker.Elemental,
        }
    ];
}
