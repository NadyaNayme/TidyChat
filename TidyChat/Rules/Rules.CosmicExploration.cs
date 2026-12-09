namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] CosmicExplorationRules =
    [
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.GatheringSystem,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds =
            [
                631, 10764, 10766, 10769, 10770, 10771, 10779, 10781, 10804, 10815, 10822, 10827, 10828,
                10878, 10879, 10946, 11154, 11165, 11197, 11200, 11379, 11383, 10784, 10889, 10890
            ]
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11154],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10764],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10804],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10781],
        },
        new()
        {
            Name = "ShowStellarAbleToExecute",
            Channel = ChatType.Gathering,
            Setting = FilterMasterAccessors.StellarAbleToExecute,
            LogMessageIds = [5533, 11365],
        },
        new()
        {
            Name = "ShowStellarBuffEffectGain",
            Channel = ChatType.GatheringSystem,
            Setting = FilterMasterAccessors.StellarBuffEffectGain,
            LogMessageIds = [11366],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10770],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10771],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10766],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10822],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10769],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10815],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10779],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11197],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10878],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10879],
        },
        new()
        {
            Name = "ShowStellarGpRecovery",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.StellarGpRecovery,
            LogMessageIds = [11174],
        },
        new()
        {
            Name = "ShowStellarGpRecovery",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.StellarGpRecovery,
            LogMessageIds = [11175],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10946],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11379],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11383],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10828],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [10827],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11200],
        },
        new()
        {
            Name = "ShowStellarMissionMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowStellarMissionMessages,
            LogMessageIds = [11165],
        },
        new()
        {
            Name = "ShowCosmicExplorationMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicExplorationMessages,
            LogMessageIds = [10830, 10791],
        },
        new()
        {
            Name = "ShowCosmicExplorationMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicExplorationMessages,
            LogMessageIds = [10884, 10881, 10807, 11334, 11335],
        },
        new()
        {
            Name = "ShowCosmicExplorationMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicExplorationMessages,
            LogMessageIds = [10787, 10788, 10789],
        },
        new()
        {
            Name = "ShowCosmicExplorationMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicExplorationMessages,
            LogMessageIds = [10790],
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [10800],
        },
        new()
        {
            Name = "ShowCosmicContainers",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowCosmicContainers,
            LogMessageIds = [10750],
            When = m => m.Item == 48233,
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [10872],
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [10859],
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [10873],
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [11331],
        },
        new()
        {
            Name = "ShowCosmicRewards",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicRewards,
            LogMessageIds = [10883],
        },
        new()
        {
            Name = "ShowCosmicClassPointsAndDataset",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicClassPointsAndDataset,
            LogMessageIds = [10874],
        },
        new()
        {
            Name = "ShowCosmicClassPointsAndDataset",
            Channel = ChatType.LootNotice,
            Setting = c => c.ShowCosmicClassPointsAndDataset,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            When = m => m.Item is >= 51315 and <= 51325,
        },
        new()
        {
            Name = "ShowCosmicDailyProgress",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicDailyProgress,
            LogMessageIds = [10875],
        },
        new()
        {
            Name = "ShowCosmicDailyProgress",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicDailyProgress,
            LogMessageIds = [11156],
        },
        new()
        {
            Name = "ShowCosmicDailyProgress",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicDailyProgress,
            LogMessageIds = [10877],
        },
        new()
        {
            Name = "ShowCosmicDailyProgress",
            Channel = ChatType.System,
            Setting = c => c.ShowCosmicDailyProgress,
            LogMessageIds = [10876],
        },
        new()
        {
            Name = "ShowCosmicClassPointsAndDataset",
            Channel = ChatType.Progress,
            Setting = c => c.ShowCosmicClassPointsAndDataset,
            LogMessageIds = [10803],
        }
    ];
}
