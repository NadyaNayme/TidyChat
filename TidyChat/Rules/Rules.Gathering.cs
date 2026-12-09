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
        },
        new()
        {
            Name = "ShowGatheringAttempts",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringAttempts,
            LogMessageIds = [1098, 3587],
        },
        new()
        {
            Name = "ShowGatheringAttempts",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringAttempts,
            LogMessageIds = [1102, 1103, 1105],
        },
        new()
        {
            Name = "ShowGatherersBoon",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatherersBoon,
            LogMessageIds = [1097],
        },
        new()
        {
            Name = "ShowGatherersBoon",
            Channel = ChatType.System,
            Setting = c => c.ShowGatherersBoon,
            LogMessageIds = [11172, 11173],
        },
        new()
        {
            Name = "ShowGatheringStartEnd",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringStartEnd,
            LogMessageIds = [1063, 1064, 1065, 1066, 3571, 3598],
        },
        new()
        {
            Name = "ShowGatheringStartEnd",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowGatheringStartEnd,
            LogMessageIds = [1067, 1068, 1069, 1070],
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [1086, 3501, 3502, 3518, 3519, 3561, 9540]
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [1086, 3501],
        },
        new()
        {
            Name = "ShowGatheringSenses",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowGatheringSenses,
            LogMessageIds = [3502],
        },
        new()
        {
            Name = "ShowGatheringCollectableObtains",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowGatheringCollectableObtains,
            LogMessageIds = [3538, 1049, 1050, 1053, 1054],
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
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3549],
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3569],
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [3549, 3569],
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
        },
        new()
        {
            Name = "ShowAllOtherGathering",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAllOtherGathering,
            LogMessageIds = [1111],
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
            LogMessageIds = [3555, 3554],
        },
        new()
        {
            Name = "ShowAetherialReductionSuccess",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherialReductionSuccess,
            LogMessageIds = [3553],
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
            LogMessageIds = [5550],
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3549],
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3569],
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3549, 3569],
        },
        new()
        {
            Name = "ShowAetherialReductionMinigame",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherialReductionMinigame,
            LogMessageIds = [3563],
        }
    ];
}
