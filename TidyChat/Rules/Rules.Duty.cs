namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] DutyFinderRules =
    [
        new()
        {
            Name = "ShowRecruitmentSearchResults",
            Channel = ChatType.PeriodicRecruitmentNotification,
            Setting = c => c.ShowRecruitmentSearchResults,
            LogMessageIds = [94],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4670, 883, 980, 982],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4671],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.Progress,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4680],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4681],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4682],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [897],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.Error,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [890],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.Error,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [902],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4676],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4218],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [4248],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [979],
        },
        new()
        {
            Name = "ShowDutyFinder",
            Channel = ChatType.System,
            Setting = c => c.ShowDutyFinder,
            LogMessageIds = [981],
        }
    ];

    private static readonly LocalizedFilterRule[] DutyCommenceRules =
    [
        new()
        {
            Name = "ShowDutyCommenceMessage",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            LogMessageIds = [1531],
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [618, 4224, 9602, 9606, 9795, 4217, 11374]
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [9602],
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [618],
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [4224, 9606],
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [9795],
        },
        new()
        {
            Name = "HideDutyCommenceBriefing",
            Channel = ChatType.System,
            Setting = c => c.BetterDutyCommenceMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [4217],
        }
    ];

    private static readonly LocalizedFilterRule[] DungeonMechanicRules =
    [
        new()
        {
            Name = "ShowDungeonMechanicMessages",
            Channel = ChatType.System,
            Setting = _ => true,
            LogMessageIds =
            [
                2051, 2052, 2053, 2054, 2055, 2056, 2057, 2058, 2059, 2060, 2061, 2062, 2063, 2064, 2065, 2066,
                2067, 2068, 2069,
                2374, // The door to Silence opens.
                2824, 2825 // Castrum Abania: the strength of Inferno's arm grows
            ]
        },
        new()
        {
            Name = "ShowDungeonMechanicMessages",
            Channel = ChatType.System,
            Setting = _ => true,
            LogMessageIds = [2060],
        },
        new()
        {
            Name = "ShowDungeonMechanicMessages",
            Channel = ChatType.System,
            Setting = _ => true,
            LogMessageIds = [2061, 2062, 2065],
        },
        new()
        {
            Name = "ShowDungeonMechanicMessages",
            Channel = ChatType.System,
            Setting = _ => true,
            LogMessageIds = [2069],
        }
    ];
}
