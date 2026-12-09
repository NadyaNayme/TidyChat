namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] ExplorationHuntRankRules =
    [
        new()
        {
            Name = "ShowSRankHunt",
            Channel = ChatType.System,
            Setting = c => c.ShowSRankHunt,
            LogMessageIds = [9331]
        },
        new()
        {
            Name = "ShowSSRankHunt",
            Channel = ChatType.System,
            Setting = c => c.ShowSSRankHunt,
            LogMessageIds = [9332]
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationHuntSlainRules =
    [
        new()
        {
            Name = "ShowHuntSlain",
            Channel = ChatType.System,
            Setting = c => c.ShowHuntSlain,
            LogMessageIds = [4411]
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationHuntMarkBillRules =
    [
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [4412],
        },
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [4415],
        },
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [4416],
        },
        // not 9331 and 9332: those are S rank spawns
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [9330, 9333],
        },
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [9330],
        },
        new()
        {
            Name = "ShowMarkBillMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowMarkBillMessages,
            LogMessageIds = [9333],
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationDiscoveryRules =
    [
        new()
        {
            Name = "ShowHostilePresence",
            Channel = ChatType.BattleSystem,
            Setting = c => c.ShowHostilePresence,
            LogMessageIds = [3240, 1553],
        },
        new()
        {
            Name = "ShowSpideySenses",
            Channel = ChatType.System,
            Setting = c => c.ShowSpideySenses,
            LogMessageIds = [2600, 2603, 2604, 2605],
        },
        new()
        {
            Name = "ShowLocationDiscovered",
            Channel = ChatType.System,
            Setting = c => c.ShowLocationDiscovered,
            LogMessageIds = [88],
        },
        new()
        {
            Name = "ShowAetherCompass",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherCompass,
            LogMessageIds = [3712],
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationFieldOpsRules =
    [
        new()
        {
            Name = "ShowTreasureCofferSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasureCofferSenses,
            LogMessageIds = [10965, 10966],
        },
        new()
        {
            Name = "ShowTreasureCofferSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasureCofferSenses,
            LogMessageIds = [10965],
        },
        new()
        {
            Name = "ShowTreasureCofferSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasureCofferSenses,
            LogMessageIds = [10966],
        },
        new()
        {
            Name = "ShowTreasurePotSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasurePotSenses,
            LogMessageIds = [9003, 9004, 9005, 9006, 10986, 10987, 10988, 10989, 10996, 10997],
        },
        new()
        {
            Name = "ShowTreasurePotSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasurePotSenses,
            LogMessageIds = [9003, 9004, 9005, 9006, 10986, 10987, 10988, 10989],
        },
        new()
        {
            Name = "ShowTreasurePotSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasurePotSenses,
            LogMessageIds = [10997],
        },
        new()
        {
            Name = "ShowTreasurePotSenses",
            Channel = ChatType.System,
            Setting = c => c.ShowTreasurePotSenses,
            LogMessageIds = [10996],
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationVistaRules =
    [
        new()
        {
            Name = "ShowVistaMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowVistaMessages,
            LogMessageIds = [1272, 1273]
        }
    ];

    private static readonly LocalizedFilterRule[] ExplorationQuestReminderRules =
    [
        new()
        {
            Name = "ShowQuestReminder",
            Channel = ChatType.System,
            Setting = c => c.ShowQuestReminder,
            RegexChecks = [ChatStrings.SayQuestReminderRegex],
            Pattern = PatternKind.RegexMatch
        }
    ];
}
