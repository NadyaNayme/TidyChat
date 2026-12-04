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
            StringChecks = [ChatStrings.LootRoll],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowCastLot",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowCastLot,
            LogMessageIds = [5180],
            When = m => !m.ByOther,
            StringChecks = [ChatStrings.CastLot],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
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
            RegexChecks = [ChatStrings.NotStartWithYou, ChatStrings.OthersRollNeedOrGreed],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowOthersCastLot",
            Channel = ChatType.LootRoll,
            Setting = c => c.ShowOthersCastLot,
            LogMessageIds = [5180],
            When = m => m.ByOther,
            RegexChecks = [ChatStrings.OthersCastLot],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootRoll,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.OtherPlayer,
            ExcludePlayerObtain = true,
            StringChecks = [ChatStrings.OtherObtainMarker]
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.OtherPlayer,
            ExcludePlayerObtain = true,
            StringChecks = [ChatStrings.OtherObtainMarker]
        },
        new()
        {
            Name = "HideOthersObtain",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideOthersObtain,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            StringChecks = [ChatStrings.ObtainMaterialsMarker],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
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
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental,
            ObtainMarkerRequireSharedTemplate = false
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootRoll,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [1233],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental,
            ObtainMarkerRequireSharedTemplate = false
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [1606, 1607, 750, 751],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental,
            ObtainMarkerRequireSharedTemplate = false
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [3538, 1049, 1050, 1053, 1054],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental,
            ObtainMarkerRequireSharedTemplate = false
        },
        new()
        {
            Name = "HideObtainedShards",
            Channel = ChatType.System,
            Setting = c => c.HideObtainedShards,
            Kind = RuleKind.Hide,
            LogMessageIds = [4322, 4323],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true,
            ObtainMarker = ObtainMarker.Elemental,
            ObtainMarkerRequireSharedTemplate = false
        }
    ];
}
