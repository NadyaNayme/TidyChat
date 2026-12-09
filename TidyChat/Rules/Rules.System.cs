namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] SystemDutyStatusRules =
    [
        new()
        {
            Name = "ShowDutyEndedMessage",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.DutyEndedMessage,
            LogMessageIds = [1534, 1533, 9799],
        },
        new()
        {
            Name = "ShowGuildhestEndedMessage",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GuildhestEndedMessage,
            LogMessageIds = [1530],
        },
        new()
        {
            Name = "ShowLevelNoLongerSynced",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LevelNoLongerSynced,
            LogMessageIds = [619],
        }
    ];

    private static readonly LocalizedFilterRule[] SystemRelicAndStatusRules =
    [
        new()
        {
            Name = "ShowRelicBookStep",
            Channel = ChatType.System,
            Setting = c => c.ShowRelicBookStep,
            LogMessageIds = [4402],
        },
        new()
        {
            Name = "ShowRelicBookComplete",
            Channel = ChatType.System,
            Setting = c => c.ShowRelicBookComplete,
            LogMessageIds = [4400],
        },
        new()
        {
            Name = "ShowQuestEquipmentRequirement",
            Channel = ChatType.System,
            Setting = _ => true,
            RegexChecks = [ChatStrings.QuestEquipmentRequirementRegex],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowOnlineStatus",
            Channel = ChatType.System,
            Setting = c => c.ShowOnlineStatus,
            LogMessageIds = [97, 98]
        },
        new()
        {
            Name = "ShowAttachToMail",
            Channel = ChatType.System,
            Setting = c => c.ShowAttachToMail,
            LogMessageIds = [672, 673]
        }
    ];

    private static readonly LocalizedFilterRule[] SystemMessageBookRules =
    [
        new()
        {
            Name = "ShowPersonalMessageBook",
            Channel = ChatType.MessageBook,
            Setting = c => c.ShowPersonalMessageBook,
            LogMessageIds = [6066]
        }
    ];

    private static readonly LocalizedFilterRule[] SystemVolumeControlRules =
    [
        new()
        {
            Name = "ShowVolumeControlMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowVolumeControlMessages,
            LogMessageIds =
            [
                3850, 3851, 3852, 3853, 3854, 3855, 3856, 3857, 3858, 3859,
                3860, 3861, 3862, 3863, 3864, 3865, 3866, 3869, 3870, 3871
            ],
        },
    ];

    private static readonly LocalizedFilterRule[] SystemConfigChangeRules =
    [
    ];

    private static readonly LocalizedFilterRule[] SystemFriendListRules =
    [
        new()
        {
            Name = "ShowFriendListMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [10, 78, 81, 7487],
        },
        new()
        {
            Name = "ShowFriendListMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [10, 7487],
        },
        new()
        {
            Name = "ShowFriendListMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [78],
        },
        new()
        {
            Name = "ShowFriendListMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [81],
        }
    ];

    private static readonly LocalizedFilterRule[] SystemUtilityRules =
    [
        new()
        {
            Name = "ShowItemSearchResults",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1629, 1630, 1631]
        },
        new()
        {
            Name = "ShowItemSearchResults",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1629, 1630],
        },
        new()
        {
            Name = "ShowItemSearchResults",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1631],
        },
        new()
        {
            Name = "ShowLocationSearchResults",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LocationSearchResults,
            LogMessageIds =
            [
                1438, 1439, 1440, 1441, 1442, 1443, 1444, 1445, 1446, 1447, 1448, 1449,
                1450, 1451, 1452, 1453
            ]
        },
        new()
        {
            Name = "ShowPlaytime",
            Channel = ChatType.System,
            Setting = c => c.ShowPlaytime,
            LogMessageIds = [859],
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            Channel = ChatType.Item,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [503],
            When = m => GameItems.AetheryteTickets.Contains(m.Item),
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            Channel = ChatType.Item,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [535],
            When = m => GameItems.AetheryteTickets.Contains(m.Item),
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            Channel = ChatType.System,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [4591],
            When = m => GameItems.AetheryteTickets.Contains(m.Item),
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            Channel = ChatType.NoviceNetworkSystem,
            Setting = c => c.BetterNoviceNetworkMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [7025]
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            Channel = ChatType.NoviceNetworkSystem,
            Setting = c => c.BetterNoviceNetworkMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [7011, 7027]
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            Channel = ChatType.NoviceNetworkSystem,
            Setting = c => c.BetterNoviceNetworkMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [7030]
        }
    ];

    private static void AddSystemRules(List<LocalizedFilterRule> rules)
    {
        rules.AddRange(ExplorationHuntRankRules);
        rules.AddRange(PartyRulesIntro);
        rules.AddRange(SystemDutyStatusRules);
        rules.AddRange(DungeonMechanicRules);
        rules.AddRange(HousingRules);
        rules.AddRange(ExplorationQuestReminderRules);
        rules.AddRange(PartySocialRules);
        rules.AddRange(PartyCountdownRules);
        rules.AddRange(PartyReadyCheckRules);
        rules.AddRange(ExplorationHuntSlainRules);
        rules.AddRange(ExplorationHuntMarkBillRules);
        rules.AddRange(SystemRelicAndStatusRules);
        rules.AddRange(DesynthesisRules);
        rules.AddRange(DutyFinderRules);
        rules.AddRange(DeepDungeonRules);
        rules.AddRange(ExplorationDiscoveryRules);
        rules.AddRange(ExplorationFieldOpsRules);
        rules.AddRange(GlamourSpiritboundRules);
        rules.AddRange(ExplorationVistaRules);
        rules.AddRange(GlamourDresserRules);
        rules.AddRange(SystemMessageBookRules);
        rules.AddRange(EconomyTradeStatusRules);
        rules.AddRange(ProgressAwardRules);
        rules.AddRange(EconomyTradeCompleteRules);
        rules.AddRange(PartyTeleportRules);
        rules.AddRange(EconomyMarketBoardRules);
        rules.AddRange(EconomyRetainerRules);
        rules.AddRange(GlamourGearsetAndJobRules);
        rules.AddRange(SystemVolumeControlRules);
        rules.AddRange(SystemConfigChangeRules);
        rules.AddRange(SystemFriendListRules);
        rules.AddRange(SystemUtilityRules);
    }

    private static readonly LocalizedFilterRule[] ErrorMessageRules =
    [
        new()
        {
            Name = "HideFateLevelSync",
            Channel = ChatType.Error,
            Setting = c => c.HideFateLevelSync,
            Kind = RuleKind.Hide,
            LogMessageIds = [2070, 2166],
        },
        new()
        {
            Name = "ShowActiveHelpEntry",
            Channel = ChatType.System,
            Setting = c => c.ShowActiveHelpEntry,
            LogMessageIds = [1286, 1287],
        },
        new()
        {
            Name = "ShowInvalidCommandError",
            Channel = ChatType.Error,
            Setting = c => c.ShowInvalidCommandError,
            LogMessageIds = [725],
        }
    ];

    private static readonly LocalizedFilterRule[] OrchestrionRules =
    [
        new()
        {
            Name = "HideOrchestrionPlaying",
            Channel = ChatType.Orchestrion,
            Setting = c => c.HideOrchestrionPlaying,
            Kind = RuleKind.Hide,
            LogMessageIds = [3433]
        }
    ];
}
