namespace TidyChat;

public static partial class Rules
{
    // AddSystemRules preserves evaluation order (see CreateRules).

    private static readonly LocalizedFilterRule[] SystemDutyStatusRules =
    [
        new()
        {
            Name = "ShowDutyEndedMessage",
            SettingsTab = "Duty",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.DutyEndedMessage,
            LogMessageIds = [1534],
            StringChecks = [ChatStrings.DutyEnded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGuildhestEndedMessage",
            SettingsTab = "Duty",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GuildhestEndedMessage,
            LogMessageIds = [1530],
            StringChecks = [ChatStrings.GuildhestEnded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLevelNoLongerSynced",
            SettingsTab = "Duty",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LevelNoLongerSynced,
            LogMessageIds = [619],
            StringChecks = [ChatStrings.LevelNoLongerSynced],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] SystemRelicAndStatusRules =
    [
        new()
        {
            Name = "ShowRelicBookStep",
            SettingsTab = "Progress",
            Channel = ChatType.System,
            Setting = c => c.ShowRelicBookStep,
            LogMessageIds = [4402],
            StringChecks = [ChatStrings.RelicBookStep],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowRelicBookComplete",
            SettingsTab = "Progress",
            Channel = ChatType.System,
            Setting = c => c.ShowRelicBookComplete,
            LogMessageIds = [4400],
            StringChecks = [ChatStrings.RelicBookComplete],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowQuestEquipmentRequirement",
            SettingsTab = "Progress",
            Channel = ChatType.System,
            Setting = _ => true,
            RegexChecks = [ChatStrings.QuestEquipmentRequirementRegex],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowOnlineStatus",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowOnlineStatus,
            LogMessageIds = [97]
        },
        new()
        {
            Name = "ShowAttachToMail",
            SettingsTab = "System",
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
            SettingsTab = "System",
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
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowVolumeControlMessages,
            LogMessageIds =
            [
                3850, 3851, 3852, 3853, 3854, 3855, 3856, 3857, 3858, 3859,
                3860, 3861, 3862, 3863, 3864, 3865, 3866, 3869, 3870, 3871
            ],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowVolumeControlMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowVolumeControlMessages,
            LogMessageIds =
            [
                3850, 3851, 3852, 3853, 3854, 3855, 3856, 3857, 3858, 3859,
                3860, 3861, 3862, 3863, 3864, 3865, 3866, 3869, 3870, 3871
            ],
            RegexChecks = [ChatStrings.VolumeControlRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] SystemConfigChangeRules =
    [
        new()
        {
            Name = "ShowConfigChangeMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowConfigChangeMessages,
            LogMessageIds = [801, 802, 4242],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowConfigChangeMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowConfigChangeMessages,
            LogMessageIds = [801],
            StringChecks = [ChatStrings.ChangesSaved],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowConfigChangeMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowConfigChangeMessages,
            LogMessageIds = [802],
            StringChecks = [ChatStrings.ChangesLost],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowConfigChangeMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowConfigChangeMessages,
            LogMessageIds = [4242],
            StringChecks = [ChatStrings.ChangesDiscarded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] SystemFriendListRules =
    [
        new()
        {
            Name = "ShowFriendListMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [10, 78, 81, 7487],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFriendListMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [10, 7487],
            RegexChecks = [ChatStrings.FriendRequestSentRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFriendListMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [78],
            RegexChecks = [ChatStrings.FriendListAddedRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFriendListMessages",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowFriendListMessages,
            LogMessageIds = [81],
            StringChecks = [ChatStrings.FriendListUpdated],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] SystemUtilityRules =
    [
        new()
        {
            Name = "ShowItemSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1629, 1630, 1631]
        },
        new()
        {
            Name = "ShowItemSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1629, 1630],
            StringChecks = [ChatStrings.ItemSearchResults],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowItemSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.ItemSearchResults,
            LogMessageIds = [1631],
            StringChecks = [ChatStrings.ItemSearchResultLine],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationSearchResults",
            SettingsTab = "System",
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
            Name = "ShowLocationSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LocationSearchResults,
            LogMessageIds =
            [
                1438, 1439, 1440, 1441, 1442, 1443, 1444, 1445, 1446, 1447, 1448, 1449,
                1450, 1451, 1452, 1453
            ],
            StringChecks = [ChatStrings.LocationSearchStowage],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LocationSearchResults,
            LogMessageIds =
            [
                1438, 1439, 1440, 1441, 1442, 1443, 1444, 1445, 1446, 1447, 1448, 1449,
                1450, 1451, 1452, 1453
            ],
            StringChecks = [ChatStrings.LocationSearchEquipped],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLocationSearchResults",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.LocationSearchResults,
            LogMessageIds =
            [
                1438, 1439, 1440, 1441, 1442, 1443, 1444, 1445, 1446, 1447, 1448, 1449,
                1450, 1451, 1452, 1453
            ],
            StringChecks = [ChatStrings.LocationSearchTotal],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPlaytime",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowPlaytime,
            LogMessageIds = [859],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPlaytime",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowPlaytime,
            LogMessageIds = [859],
            StringChecks = [ChatStrings.TotalPlayTime],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            SettingsTab = "System",
            Channel = ChatType.Item,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [503],
            StringChecks = [ChatStrings.AetheryteTicketReady],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            SettingsTab = "System",
            Channel = ChatType.Item,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [535],
            StringChecks = [ChatStrings.AetheryteTicketUsed],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAetheryteTicket",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowAetheryteTicket,
            LogMessageIds = [4591],
            StringChecks = [ChatStrings.AetheryteTicketUsed],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            SettingsTab = "System",
            Channel = ChatType.NoviceNetworkSystem,
            Setting = c => c.BetterNoviceNetworkMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [7025]
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            SettingsTab = "System",
            Channel = ChatType.NoviceNetworkSystem,
            Setting = c => c.BetterNoviceNetworkMessage,
            Kind = RuleKind.Hide,
            LogMessageIds = [7011, 7027]
        },
        new()
        {
            Name = "BetterNoviceNetworkMessage",
            SettingsTab = "System",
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
            SettingsTab = "System",
            Channel = ChatType.Error,
            Setting = c => c.HideFateLevelSync,
            Kind = RuleKind.Hide,
            LogMessageIds = [2070, 2166],
            RegexChecks = [ChatStrings.FateLevelSyncOrTooHighRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowActiveHelpEntry",
            SettingsTab = "System",
            Channel = ChatType.System,
            Setting = c => c.ShowActiveHelpEntry,
            LogMessageIds = [1286],
            StringChecks = [ChatStrings.ActiveHelpEntryAdded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInvalidCommandError",
            SettingsTab = "System",
            Channel = ChatType.Error,
            Setting = c => c.ShowInvalidCommandError,
            LogMessageIds = [725],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] OrchestrionRules =
    [
        new()
        {
            Name = "HideOrchestrionPlaying",
            SettingsTab = "System",
            Channel = ChatType.Orchestrion,
            Setting = c => c.HideOrchestrionPlaying,
            Kind = RuleKind.Hide,
            LogMessageIds = [3433]
        }
    ];
}
