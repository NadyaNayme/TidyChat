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
        },
        new()
        {
            Name = "ShowObtainedPomander",
            Channel = ChatType.System,
            Setting = c => c.ShowObtainedPomander,
            LogMessageIds = [7222],
        },
        new()
        {
            Name = "ShowCairnGlows",
            Channel = ChatType.System,
            Setting = c => c.ShowCairnGlows,
            LogMessageIds = [7242],
        },
        new()
        {
            Name = "ShowRestoresLifeToFallen",
            Channel = ChatType.System,
            Setting = c => c.ShowRestoresLifeToFallen,
            LogMessageIds = [7243],
        },
        new()
        {
            Name = "ShowCairnActivates",
            Channel = ChatType.System,
            Setting = c => c.ShowCairnActivates,
            LogMessageIds = [7245],
        },
        new()
        {
            Name = "ShowTransference",
            Channel = ChatType.System,
            Setting = c => c.ShowTransference,
            LogMessageIds = [7246, 7247, 7248, 2615, 2751],
        },
        new()
        {
            Name = "ShowAetherpoolIncrease",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherpoolIncrease,
            LogMessageIds = [7250],
        },
        new()
        {
            Name = "ShowAetherpoolUnchanged",
            Channel = ChatType.System,
            Setting = c => c.ShowAetherpoolUnchanged,
            LogMessageIds = [7251],
        },
        new()
        {
            Name = "ShowPomanderEffects",
            Channel = ChatType.System,
            Setting = c => c.ShowPomanderEffects,
            LogMessageIds = [7254, 7230, 7231, 7232, 7233, 7234, 7235, 7236],
        },
        new()
        {
            Name = "ShowPomanderEffects",
            Channel = ChatType.System,
            Setting = c => c.ShowPomanderEffects,
            LogMessageIds = [7255, 7256, 7257, 7258, 7259, 7260, 7261, 7263, 7264],
        },
        new()
        {
            Name = "ShowTrapTriggered",
            Channel = ChatType.System,
            Setting = c => c.ShowTrapTriggered,
            LogMessageIds = [7224, 7225, 7226, 7227, 7228, 7229, 9210, 10278, 11247],
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7249],
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7270, 9218],
        },
        new()
        {
            Name = "ShowFloorNumber",
            Channel = ChatType.System,
            Setting = c => c.ShowFloorNumber,
            LogMessageIds = [7265],
        },
        new()
        {
            Name = "ShowSenseAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowSenseAccursedHoard,
            LogMessageIds = [7272, 7288],
        },
        new()
        {
            Name = "ShowDoNotSenseAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowDoNotSenseAccursedHoard,
            LogMessageIds = [7273],
        },
        new()
        {
            Name = "ShowDiscoverAccursedHoard",
            Channel = ChatType.System,
            Setting = c => c.ShowDiscoverAccursedHoard,
            LogMessageIds = [7274, 7275, 7276],
        }
    ];
}
