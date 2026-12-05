namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] DeepDungeonRules =
    [
        new()
        {
            Name = "ShowObtainedPomander",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedPomander,
            LogMessageIds = [7220, 7221],
            StringChecks = [ChatStrings.ObtainedPomander],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowObtainedPomander",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedPomander,
            LogMessageIds = [7222],
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowCairnGlows",
            Channel = ChatType.System,
            Setting = c => c.ShowCairnGlows,
            LogMessageIds = [7242],
            StringChecks = [ChatStrings.CairnGlows],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowRestoresLifeToFallen",
            Channel = ChatType.System,
            Setting = c => c.ShowRestoresLifeToFallen,
            LogMessageIds = [7243],
            StringChecks = [ChatStrings.CairnRestoresLife],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowCairnActivates",
            Channel = ChatType.System,
            Setting = c => c.ShowCairnActivates,
            LogMessageIds = [7245],
            StringChecks = [ChatStrings.CairnActivates],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTransference",
            Channel = ChatType.System,
            Setting = c => c.ShowTransference,
            LogMessageIds = [7246, 7247, 7248],
            StringChecks = [ChatStrings.Transference],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherpoolIncrease",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherpoolIncrease,
            LogMessageIds = [7250],
            StringChecks = [ChatStrings.AetherpoolIncrease],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetherpoolUnchanged",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherpoolUnchanged,
            LogMessageIds = [7251],
            StringChecks = [ChatStrings.AetherpoolUnchanged],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPomanderEffects",
            Channel = ChatType.System,
            Setting = c => c.ShowPomanderEffects,
            LogMessageIds = [7254],
            StringChecks = [ChatStrings.PomanderEffect],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPomanderEffects",
            Channel = ChatType.System,
            Setting = c => c.ShowPomanderEffects,
            LogMessageIds = [7255, 7256, 7257, 7258, 7259, 7260, 7261, 7263, 7264],
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTrapTriggered",
            Channel = ChatType.System,
            Setting = c => c.ShowTrapTriggered,
            LogMessageIds = [7224, 7225, 7226, 7227, 7228, 7229, 9210, 10278, 11247],
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTrapTriggered",
            Channel = ChatType.System,
            Setting = c => c.ShowTrapTriggered,
            Numbers = [],
            StringChecks = [ChatStrings.DeepDungeonLandmineTriggered],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowTrapTriggered",
            Channel = ChatType.System,
            Setting = c => c.ShowTrapTriggered,
            Numbers = [],
            StringChecks = [ChatStrings.DeepDungeonTrapTriggered],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowTrapTriggered",
            Channel = ChatType.System,
            Setting = c => c.ShowTrapTriggered,
            Numbers = [],
            StringChecks = [ChatStrings.DeepDungeonDetonatorTriggered],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7249],
            StringChecks = [ChatStrings.DeepDungeonIndependentLeveling],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7270, 9218],
            StringChecks = [ChatStrings.FloorNumber],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7265],
            StringChecks = [ChatStrings.FloorNumber],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSenseAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowSenseAccursedHoard,
            LogMessageIds = [7272],
            StringChecks = [ChatStrings.SenseAccursedHoard],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowDoNotSenseAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowDoNotSenseAccursedHoard,
            LogMessageIds = [7273],
            StringChecks = [ChatStrings.NoAccursedHoard],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowDiscoverAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowDiscoverAccursedHoard,
            LogMessageIds = [7274],
            StringChecks = [ChatStrings.DiscoverAccursedHoard],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
