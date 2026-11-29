namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] GatheringCoreRules =
    [
        new()
        {
            Name = "ShowGatheringYield",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringYield,
            LogMessageIds = [3537, 1099],
            StringChecks = [ChatStrings.GatheringYield],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringAttempts",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringAttempts,
            LogMessageIds = [1098],
            StringChecks = [ChatStrings.GatheringAttempts],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringAttempts",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringAttempts,
            LogMessageIds = [1102, 1103, 1105],
            StringChecks = [ChatStrings.GatheringAttemptGranted],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatherersBoon",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatherersBoon,
            LogMessageIds = [1097],
            StringChecks = [ChatStrings.GatherersBoon],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatherersBoon",
            Channel = ChatType.System,
            Setting = c => c.ShowGatherersBoon,
            LogMessageIds = [11172, 11173],
            StringChecks = [ChatStrings.GatherersBoonScore],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringStartEnd",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringStartEnd,
            LogMessageIds = [1063, 1064, 1065, 1066],
            StringChecks = [ChatStrings.GatheringBegin],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringStartEnd",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringStartEnd,
            LogMessageIds = [1067, 1068, 1069, 1070],
            StringChecks = [ChatStrings.GatheringFinish],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [1086, 3501, 3502, 3518, 3519]
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [1086, 3501],
            StringChecks = [ChatStrings.GatheringSenses],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [3502],
            StringChecks = [ChatStrings.GatheringNoLongerSense],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [1086, 3501],
            RegexChecks = [ChatStrings.GatheringSensesRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationAffects",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowLocationAffects,
            LogMessageIds = [1096],
            StringChecks = [ChatStrings.LocationAffects],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationAffects",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowLocationAffects,
            LogMessageIds = [5550],
            StringChecks = [ChatStrings.LocationCollectabilityIncrease],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationAffects",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowLocationAffects,
            LogMessageIds = [5551],
            StringChecks = [ChatStrings.LocationMeticulousIntegrity],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringCollectableObtains",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowGatheringCollectableObtains,
            LogMessageIds = [3538, 1049, 1050, 1053, 1054],
            StringChecks = [ChatStrings.ObtainedSingleItem],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringCollectableObtains",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringCollectableObtains,
            LogMessageIds = [1051, 1052, 1055, 1056]
        },
        new()
        {
            Name = "ShowGatheringCollectableObtains",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringCollectableObtains,
            LogMessageIds = [1051, 1052, 1055, 1056],
            RegexChecks = [ChatStrings.GatheringObtainNothingRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGatheringCollectableObtains",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowGatheringCollectableObtains,
            LogMessageIds = [3538, 1049, 1050, 1053, 1054],
            RegexChecks = [ChatStrings.GatheringObtainNothingRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3549],
            StringChecks = [ChatStrings.CollectabilityIncreases],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3569],
            StringChecks = [ChatStrings.CollectabilityMeticulousIntuition],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3549, 3569],
            RegexChecks = [ChatStrings.GatheringUsesCollectabilityActionRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] GatheringMiscRules =
    [
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [1111, 3549, 3569]
        },
        new()
        {
            Name = "ShowGatheringBuffEffectGain",
            Channel = ChatType.GainBuff,
            Setting = FilterMasterAccessors.GatheringBuffEffectGain,
            LogMessageIds = [603],
            StringChecks = [ChatStrings.BuffEffectGain],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [1111],
            StringChecks = [ChatStrings.PutAwayRod],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static void AddGatheringRules(List<LocalizedFilterRule> rules)
    {
        rules.AddRange(GatheringCoreRules);
        rules.AddRange(FishingRulesEarly);
        rules.AddRange(GatheringMiscRules);
        rules.AddRange(FishingRulesLate);
    }

    private static readonly LocalizedFilterRule[] GatheringAetherialReductionRules =
    [
        new()
        {
            Name = "ShowAetherialReductionSands",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherialReductionSands,
            LogMessageIds = [3555],
            StringChecks = [ChatStrings.AetherialReductionSands],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionSuccess",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherialReductionSuccess,
            LogMessageIds = [3553],
            StringChecks = [ChatStrings.AetherialReductionSuccess],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [5514, 5516, 5573, 5574, 5550, 3549, 3569]
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [5514, 5516, 5573, 5574, 5550, 3549, 3569],
            StringChecks = [ChatStrings.AetherialReductionIntegrity],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [5550],
            StringChecks = [ChatStrings.CollectabilityLocationBonus],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3549],
            StringChecks = [ChatStrings.BrazenWoodsman],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3569],
            StringChecks = [ChatStrings.MeticulousWoodsman],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3549, 3569],
            RegexChecks = [ChatStrings.GatheringUsesCollectabilityActionRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3563],
            StringChecks = [ChatStrings.AetherialReductionDoubleBonus],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
