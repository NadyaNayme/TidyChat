namespace TidyChat;

public static partial class Rules
{
    // numbers the old word matching covered by accident; they join their option's rule when the words go
    private static readonly LocalizedFilterRule[] ExtraNumbers =
    [
        new() { Name = "ShowGatheringAttempts", Channel = ChatType.GatheringSystem, Setting = c => c.ShowGatheringAttempts, LogMessageIds = [1104] },
        new() { Name = "ShowStellarMissionMessages", Channel = ChatType.System, Setting = c => c.ShowStellarMissionMessages, LogMessageIds = [10765, 10777, 10778, 10780, 10782, 10783, 11152, 11544, 11548, 11561, 11587] },
        new() { Name = "ShowStellarGpRecovery", Channel = ChatType.System, Setting = c => c.ShowStellarGpRecovery, LogMessageIds = [11562] },
        new() { Name = "ShowHostilePresence", Channel = ChatType.BattleSystem, Setting = c => c.ShowHostilePresence, LogMessageIds = [5391] },
        new() { Name = "ShowCosmicClassPointsAndDataset", Channel = ChatType.System, Setting = c => c.ShowCosmicClassPointsAndDataset, LogMessageIds = [11549] },
        new() { Name = "ShowFirstClearAward", Channel = ChatType.System, Setting = c => c.ShowFirstClearAward, LogMessageIds = [4226] },
        new() { Name = "ShowFishingFlavorText", Channel = ChatType.Gathering, Setting = c => c.ShowFishingFlavorText, LogMessageIds = [3530, 3531, 5564, 5575, 5582, 5586] },
        new() { Name = "ShowObtainedQuestItems", Channel = ChatType.System, Setting = c => c.ShowObtainedQuestItems, LogMessageIds = [1422] },
        new() { Name = "ShowObtainedItems", Channel = ChatType.System, Setting = c => c.ShowObtainedItems, LogMessageIds = [1422, 1495] },
        new() { Name = "ShowJobChange", Channel = ChatType.System, Setting = c => c.ShowJobChange, LogMessageIds = [10958] }
    ];

    private static readonly LocalizedFilterRule[] NewOptions =
    [
        new() { Name = "ShowArenaSealing", Channel = ChatType.System, Setting = c => c.ShowArenaSealing, LogMessageIds = [2012, 2013, 2014] },
        new() { Name = "ShowDutyTimeRemaining", Channel = ChatType.System, Setting = c => c.ShowDutyTimeRemaining, LogMessageIds = [1532, 7101] },
        new() { Name = "ShowChallengeLogComplete", Channel = ChatType.System, Setting = c => c.ShowChallengeLogComplete, LogMessageIds = [3780] },
        new() { Name = "ShowChallengeLogProgress", Channel = ChatType.System, Setting = c => c.ShowChallengeLogProgress, LogMessageIds = [3781, 3782, 3783] },
        new() { Name = "ShowQuestComplete", Channel = ChatType.System, Setting = c => c.ShowQuestComplete, LogMessageIds = [1602] },
        new() { Name = "ShowQuestProgress", Channel = ChatType.System, Setting = c => c.ShowQuestProgress, LogMessageIds = [1601, 1603, 1604] },
        new() { Name = "ShowLevequestObjectives", Channel = ChatType.System, Setting = c => c.ShowLevequestObjectives, LogMessageIds = [1358, 1421, 1521] },
        new() { Name = "ShowCustomDeliveries", Channel = ChatType.System, Setting = c => c.ShowCustomDeliveries, LogMessageIds = [1788, 1793, 1796, 5392, 5502, 5509, 5511, 5524, 5540, 5547, 5554, 5587, 5590] },
        new() { Name = "ShowFishGuideEntries", Channel = ChatType.Gathering, Setting = c => c.ShowFishGuideEntries, LogMessageIds = [1114] },
        new() { Name = "ShowBaitApplied", Channel = ChatType.System, Setting = c => c.ShowBaitApplied, LogMessageIds = [3522] },
        new() { Name = "ShowBaitApplied", Channel = ChatType.Gathering, Setting = c => c.ShowBaitApplied, LogMessageIds = [5558] }
    ];
}
