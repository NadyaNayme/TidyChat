namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] ProgressRules =
    [
        new()
        {
            Name = "ShowCompletionTime",
            Channel = ChatType.Progress,
            Setting = c => c.ShowCompletionTime,
            LogMessageIds = [4679],
        },
        new()
        {
            Name = "ShowGainExperience",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainExperience,
            LogMessageIds = [588, 589, 4466, 7300, 10953],
        },
        new()
        {
            Name = "ShowGainMettle",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainMettle,
            LogMessageIds = [9635],
        },
        new()
        {
            Name = "ShowGainExperience",
            Channel = ChatType.BattleSystem,
            Setting = c => c.ShowGainExperience,
            LogMessageIds = [549],
        },
        new()
        {
            Name = "ShowGainPvpExp",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainPvpExp,
            LogMessageIds = [659],
        },
        new()
        {
            Name = "ShowGainPvpRank",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainPvpRank,
            LogMessageIds = [660],
        },
        new()
        {
            Name = "ShowGainSeriesExp",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainSeriesExp,
            LogMessageIds = [7556],
        },
        new()
        {
            Name = "ShowGainSeriesExp",
            Channel = ChatType.Progress,
            Setting = c => c.ShowGainSeriesExp,
            LogMessageIds = [7557],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            LogMessageIds = [11308, 11307, 11309, 11369],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            LogMessageIds = [11311],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            LogMessageIds = [11312],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            LogMessageIds = [11313],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            LogMessageIds = [11368],
        },
        new()
        {
            Name = "ShowPvpZoneAnnouncements",
            Channel = ChatType.System,
            Setting = c => c.ShowPvpZoneAnnouncements,
            RegexChecks = [ChatStrings.FrontlineObjectiveAnnouncementRegex],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowPvpCombatMessages",
            Channel = ChatType.BattleSystem,
            Setting = c => c.ShowPvpCombatMessages,
            LogMessageIds = [557, 558, 559, 560],
        },
        new()
        {
            Name = "ShowEarnAchievement",
            Channel = ChatType.Progress,
            Setting = c => c.ShowEarnAchievement,
            LogMessageIds = [952],
            When = m => !m.ByOther,
        },
        new()
        {
            Name = "ShowOtherEarnedAchievement",
            Channel = ChatType.Progress,
            Setting = c => c.ShowOtherEarnedAchievement,
            LogMessageIds = [952],
            When = m => m.ByOther,
        },
        new()
        {
            Name = "ShowLevelUps",
            Channel = ChatType.Progress,
            Setting = c => c.ShowLevelUps,
            LogMessageIds = [590],
            When = m => !m.ByOther,
        },
        new()
        {
            Name = "ShowOtherLevelUps",
            Channel = ChatType.Progress,
            Setting = c => c.ShowOtherLevelUps,
            LogMessageIds = [590],
            When = m => m.ByOther,
        },
        new()
        {
            Name = "ShowLevelUps",
            Channel = ChatType.Progress,
            Setting = c => c.ShowLevelUps,
            LogMessageIds = [591],
        },
        new()
        {
            Name = "ShowAbilityUnlock",
            Channel = ChatType.Progress,
            Setting = c => c.ShowAbilityUnlock,
            LogMessageIds = [552, 446, 5211, 5222, 5223, 3992, 553],
        },
        new()
        {
            Name = "ShowOtherLevelUps",
            Channel = ChatType.System,
            Setting = c => c.ShowOtherLevelUps,
            LogMessageIds = [3921, 9454],
        },
        new()
        {
            Name = "ShowDesynthesisLevel",
            Channel = ChatType.Progress,
            Setting = c => c.ShowDesynthesisLevel,
            LogMessageIds = [4325],
        }
    ];
    private static readonly LocalizedFilterRule[] ProgressAwardRules =
    [
        new()
        {
            Name = "ShowFirstClearAward",
            Channel = ChatType.System,
            Setting = c => c.ShowFirstClearAward,
            LogMessageIds = [4225],
        },
        new()
        {
            Name = "ShowSecondChanceAward",
            Channel = ChatType.System,
            Setting = c => c.ShowSecondChanceAward,
            LogMessageIds = [7975, 7978],
        }
    ];

    private static readonly LocalizedFilterRule[] ObtainProgressHideRules =
    [
        new()
        {
            Name = "HideRouletteBonus",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideRouletteBonus,
            Kind = RuleKind.Hide,
            LogMessageIds = [2246]
        },
        new()
        {
            Name = "HideAdventurerInNeedBonus",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideAdventurerInNeedBonus,
            Kind = RuleKind.Hide,
            LogMessageIds = [2244]
        }
    ];
}
