namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] FishingRulesEarly =
    [
        new()
        {
            Name = "ShowCaughtFish",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowCaughtFish,
            LogMessageIds = [1116],
        },
        new()
        {
            Name = "ShowReelInLine",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowReelInLine,
            LogMessageIds = [5584, 3511],
        },
        new()
        {
            Name = "ShowLoseBait",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowLoseBait,
            LogMessageIds = [1117, 3515, 3582, 3592],
        },
        new()
        {
            Name = "ShowLoseBait",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowLoseBait,
            LogMessageIds = [1119],
        },
        new()
        {
            Name = "ShowCaughtFish",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowCaughtFish,
            LogMessageIds = [11333],
        }
    ];

    private static readonly LocalizedFilterRule[] FishingRulesLate =
    [
        new()
        {
            Name = "ShowMooching",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMooching,
            LogMessageIds = [1121],
        },
        new()
        {
            Name = "ShowMooching",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMooching,
            LogMessageIds = [3510, 3593, 3594],
        },
        new()
        {
            Name = "ShowMooching",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMooching,
            LogMessageIds = [3510],
        },
        new()
        {
            Name = "ShowMooching",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMooching,
            LogMessageIds = [3593],
        },
        new()
        {
            Name = "ShowMooching",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMooching,
            LogMessageIds = [3594],
        },
        new()
        {
            Name = "ShowSwimbaitMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowSwimbaitMessages,
            LogMessageIds = [5556, 5557, 5559],
        },
        new()
        {
            Name = "ShowSwimbaitMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowSwimbaitMessages,
            LogMessageIds = [5556],
        },
        new()
        {
            Name = "ShowSwimbaitMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowSwimbaitMessages,
            LogMessageIds = [5557],
        },
        new()
        {
            Name = "ShowSwimbaitMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowSwimbaitMessages,
            LogMessageIds = [5559],
        },
        new()
        {
            Name = "ShowCurrentFishingHole",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowCurrentFishingHole,
            LogMessageIds = [1110],
        },
        new()
        {
            Name = "ShowDiscoveredFishingHole",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowDiscoveredFishingHole,
            LogMessageIds = [1130, 3513, 3579, 1115],
        },
        new()
        {
            Name = "ShowMeasuringIlms",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowMeasuringIlms,
            LogMessageIds = [3512, 3559, 3576, 3577],
        },
        new()
        {
            Name = "ShowLureBiteFeelingMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowLureBiteFeelingMessages,
            LogMessageIds = [5565, 5569],
        },
        new()
        {
            Name = "ShowLureAttemptMessages",
            Channel = ChatType.Gathering,
            Setting = c => c.ShowLureAttemptMessages,
            LogMessageIds = [5566, 5567, 5568, 5570, 5571, 5572],
        }
    ];
}
