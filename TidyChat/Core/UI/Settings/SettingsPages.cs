namespace TidyChat.Settings.UI;

internal static partial class SettingsPages
{
    public static readonly SettingsPage[] All =
    [
        new("Channels", "System", [nameof(Configuration.FilterSystemMessages)],
        [
            new("Announcements", [], SettingsCustomControls.ServerAnnouncements),
            new("Social",
                [
                    new(nameof(Configuration.ShowPersonalMessageBook)),
                    new(nameof(Configuration.ShowOnlineStatus)),
                    new(nameof(Configuration.BetterNoviceNetworkMessage))
                ]),
            new("Travel",
                [
                    new(nameof(Configuration.ShowAetheryteTicket))
                ]),
            new("Mail",
                [
                    new(nameof(Configuration.ShowAttachToMail))
                ]),
            new("Audio",
                [
                    new(nameof(Configuration.ShowVolumeControlMessages)),
                    new(nameof(Configuration.HideOrchestrionPlaying))
                ]),
            new("Search",
                [
                    new(nameof(Configuration.ShowSearchForItemResults), Children:
                        [
                            new(nameof(Configuration.ShowItemSearchResults)),
                            new(nameof(Configuration.ShowLocationSearchResults))
                        ])
                ]),
            new("Errors",
                [
                    new(nameof(Configuration.HideFateLevelSync)),
                    new(nameof(Configuration.ShowActiveHelpEntry))
                ]),
            new("Other",
                [
                    new(nameof(Configuration.ShowChatOnlyMessages))
                ])
        ]),
        new("Channels", "Progress", [nameof(Configuration.FilterProgressSpam)],
        [
            new("Experience",
                [
                    new(nameof(Configuration.ShowGainExperience)),
                    new(nameof(Configuration.ShowLevelUps)),
                    new(nameof(Configuration.ShowOtherLevelUps)),
                    new(nameof(Configuration.ShowAbilityUnlock))
                ]),
            new("Pvp",
                [
                    new(nameof(Configuration.ShowGainMettle)),
                    new(nameof(Configuration.ShowGainPvpExp)),
                    new(nameof(Configuration.ShowGainPvpRank)),
                    new(nameof(Configuration.ShowGainSeriesExp)),
                    new(nameof(Configuration.ShowPvpZoneAnnouncements)),
                    new(nameof(Configuration.ShowPvpCombatMessages))
                ]),
            new("DutyRewards",
                [
                    new(nameof(Configuration.ShowFirstClearAward)),
                    new(nameof(Configuration.ShowSecondChanceAward)),
                    new(nameof(Configuration.HideRouletteBonus)),
                    new(nameof(Configuration.HideAdventurerInNeedBonus))
                ]),
            new("Achievements",
                [
                    new(nameof(Configuration.ShowEarnAchievement)),
                    new(nameof(Configuration.ShowOtherEarnedAchievement)),
                    new(nameof(Configuration.ShowChallengeLogComplete)),
                    new(nameof(Configuration.ShowChallengeLogProgress))
                ]),
            new("Relics",
                [
                    new(nameof(Configuration.ShowRelicBookStep)),
                    new(nameof(Configuration.ShowRelicBookComplete))
                ])
        ]),
        new("Channels", "Loot", [nameof(Configuration.FilterLootSpam), nameof(Configuration.FilterObtainedSpam)],
        [
            new("YourLoot",
                [
                    new(nameof(Configuration.ShowObtainedItems)),
                    new(nameof(Configuration.ShowObtainedQuestItems)),
                    new(nameof(Configuration.HideInventoryItemAdded)),
                    new(nameof(Configuration.ShowLootRoll)),
                    new(nameof(Configuration.ShowCastLot))
                ]),
            new("OtherPlayers",
                [
                    new(nameof(Configuration.ShowOthersLootRoll), Children:
                        [
                            new(nameof(Configuration.ShowOnlyPartyMemberRolls))
                        ]),
                    new(nameof(Configuration.ShowOthersCastLot)),
                    new(nameof(Configuration.HideOthersObtain))
                ]),
            new("Currencies",
                [
                    new(nameof(Configuration.HideObtainedGil)),
                    new(nameof(Configuration.HideObtainedSeals)),
                    new(nameof(Configuration.HideObtainedVenture)),
                    new(nameof(Configuration.HideObtainedWolfMarks)),
                    new(nameof(Configuration.HideObtainedAlliedSeals)),
                    new(nameof(Configuration.HideObtainedCenturioSeals)),
                    new(nameof(Configuration.HideObtainedNuts)),
                    new(nameof(Configuration.HideObtainedOccultCurrency)),
                    new(nameof(Configuration.HideObtainedClusters)),
                    new(nameof(Configuration.HideTomestoneWeeklyCap))
                ]),
            new("Tomestones", [], SettingsCustomControls.TomestoneList, () => TidyChatPlugin.Tomestones.Count),
            new("AlliedSocieties",
                [
                    new(nameof(Configuration.HideObtainedMaterials)),
                    new(nameof(Configuration.HideObtainedTribalCurrency))
                ], SettingsCustomControls.TribalCurrencyList, () => TidyChatPlugin.TribalCurrencies.Count)
        ]),
        new("Channels", "Crafting", [nameof(Configuration.FilterCraftingSpam)],
        [
            new("Crafting",
                [
                    new(nameof(Configuration.ShowCraftingSynthesisComplete)),
                    new(nameof(Configuration.ShowTrialMessages)),
                    new(nameof(Configuration.ShowOtherSynthesis)),
                    new(nameof(Configuration.ShowAllOtherCrafting), Children:
                        [
                            new(nameof(Configuration.ShowCraftingBuffEffectGain)),
                            new(nameof(Configuration.ShowCraftingAbleToExecute))
                        ])
                ])
        ]),
        new("Channels", "Gathering", [nameof(Configuration.FilterGatheringSpam)],
        [
            new("Gathering",
                [
                    new(nameof(Configuration.ShowGatheringSenses)),
                    new(nameof(Configuration.ShowGatheringStartEnd)),
                    new(nameof(Configuration.ShowGatheringYield)),
                    new(nameof(Configuration.ShowGatheringAttempts)),
                    new(nameof(Configuration.ShowGatherersBoon)),
                    new(nameof(Configuration.ShowGatheringCollectableObtains)),
                    new(nameof(Configuration.HideObtainedShards)),
                    new(nameof(Configuration.ShowAllOtherGathering), Children:
                        [
                            new(nameof(Configuration.ShowGatheringBuffEffectGain))
                        ])
                ]),
            new("Reduction",
                [
                    new(nameof(Configuration.ShowAetherialReductionSands)),
                    new(nameof(Configuration.ShowAetherialReductionSuccess)),
                    new(nameof(Configuration.ShowAetherialReductionMinigame))
                ]),
            new("Fishing",
                [
                    new(nameof(Configuration.ShowCurrentFishingHole)),
                    new(nameof(Configuration.ShowDiscoveredFishingHole)),
                    new(nameof(Configuration.ShowReelInLine)),
                    new(nameof(Configuration.ShowLoseBait)),
                    new(nameof(Configuration.ShowMooching)),
                    new(nameof(Configuration.ShowSwimbaitMessages)),
                    new(nameof(Configuration.ShowMeasuringIlms)),
                    new(nameof(Configuration.ShowCaughtFish)),
                    new(nameof(Configuration.ShowLureBiteFeelingMessages)),
                    new(nameof(Configuration.ShowLureAttemptMessages)),
                    new(nameof(Configuration.ShowFishingFlavorText)),
                    new(nameof(Configuration.ShowFishGuideEntries)),
                    new(nameof(Configuration.ShowBaitApplied))
                ])
        ]),
        new("Channels", "Emotes", [nameof(Configuration.FilterEmoteChannel), nameof(Configuration.FilterCustomEmoteChannel)],
        [
            new("Emotes",
                [
                    new(nameof(Configuration.ShowOtherCustomEmotes)),
                    new(nameof(Configuration.ShowSelfUsedEmotes))
                ])
        ]),
        new("Content", "Party", [],
        [
            new("Party",
                [
                    new(nameof(Configuration.ShowInvitedBy)),
                    new(nameof(Configuration.ShowInviteSent)),
                    new(nameof(Configuration.ShowJoinParty)),
                    new(nameof(Configuration.ShowPartyInformation)),
                    new(nameof(Configuration.ShowInviteeJoins)),
                    new(nameof(Configuration.ShowLeftParty)),
                    new(nameof(Configuration.ShowPartyMemberOffline)),
                    new(nameof(Configuration.ShowPartyDisband), Mirror: nameof(Configuration.ShowPartyDissolved)),
                    new(nameof(Configuration.ShowOfferedTeleport))
                ]),
            new("Commendations",
                [
                    new(nameof(Configuration.ShowCommendations)),
                    new(nameof(Configuration.BetterCommendationMessage), Children:
                        [
                            new(nameof(Configuration.IncludeDutyNameInComms))
                        ])
                ]),
            new("DutyFinder",
                [
                    new(nameof(Configuration.ShowDutyFinder)),
                    new(nameof(Configuration.ShowRecruitmentSearchResults)),
                    new(nameof(Configuration.ShowCompletionTime))
                ]),
            new("Instances",
                [
                    new(nameof(Configuration.ShowInstanceMessage), Children:
                        [
                            new(nameof(Configuration.ShowInstancedAreaMessages)),
                            new(nameof(Configuration.ShowDutyEndedMessage)),
                            new(nameof(Configuration.ShowGuildhestEndedMessage)),
                            new(nameof(Configuration.ShowLevelNoLongerSynced))
                        ]),
                    new(nameof(Configuration.ShowArenaSealing)),
                    new(nameof(Configuration.ShowDutyTimeRemaining))
                ])
        ]),
        new("Content", "DeepDungeons", [],
        [
            new("DeepDungeons",
                [
                    new(nameof(Configuration.ShowFloorNumber)),
                    new(nameof(Configuration.ShowCairnGlows)),
                    new(nameof(Configuration.ShowCairnActivates)),
                    new(nameof(Configuration.ShowRestoresLifeToFallen)),
                    new(nameof(Configuration.ShowTransference)),
                    new(nameof(Configuration.ShowAetherpoolIncrease)),
                    new(nameof(Configuration.ShowAetherpoolUnchanged)),
                    new(nameof(Configuration.ShowObtainedPomander)),
                    new(nameof(Configuration.ShowPomanderEffects)),
                    new(nameof(Configuration.ShowTrapTriggered)),
                    new(nameof(Configuration.ShowSenseAccursedHoard)),
                    new(nameof(Configuration.ShowDoNotSenseAccursedHoard)),
                    new(nameof(Configuration.ShowDiscoverAccursedHoard))
                ])
        ]),
        new("Content", "Exploration", [],
        [
            new("Hunts",
                [
                    new(nameof(Configuration.ShowSRankHunt)),
                    new(nameof(Configuration.ShowSSRankHunt)),
                    new(nameof(Configuration.ShowHuntSlain)),
                    new(nameof(Configuration.ShowMarkBillMessages)),
                    new(nameof(Configuration.BetterMarkBillMessage))
                ]),
            new("Quests",
                [
                    new(nameof(Configuration.ShowQuestReminder)),
                    new(nameof(Configuration.BetterSayReminder), Children:
                        [
                            new(nameof(Configuration.CopyBetterSayReminder))
                        ]),
                    new(nameof(Configuration.ShowQuestComplete)),
                    new(nameof(Configuration.ShowQuestProgress)),
                    new(nameof(Configuration.ShowLevequestObjectives)),
                    new(nameof(Configuration.ShowCustomDeliveries))
                ]),
            new("Exploration",
                [
                    new(nameof(Configuration.ShowLocationDiscovered)),
                    new(nameof(Configuration.ShowVistaMessages)),
                    new(nameof(Configuration.ShowAetherCompass)),
                    new(nameof(Configuration.ShowSpideySenses)),
                    new(nameof(Configuration.ShowHostilePresence)),
                    new(nameof(Configuration.ShowTreasureCofferSenses)),
                    new(nameof(Configuration.ShowTreasurePotSenses)),
                    new(nameof(Configuration.BetterTreasureDungeonMessage))
                ]),
            new("Housing",
                [
                    new(nameof(Configuration.ShowSanctuaryMessage)),
                    new(nameof(Configuration.ShowHousingWardMessage)),
                    new(nameof(Configuration.ShowHousingLotteryMessage))
                ])
        ]),
        new("Content", "Retainers", [],
        [
            new("Retainers",
                [
                    new(nameof(Configuration.ShowCompletedVenture)),
                    new(nameof(Configuration.ShowRetainerGearMessages)),
                    new(nameof(Configuration.ShowRetainerVentureMessages)),
                    new(nameof(Configuration.ShowGilWithdrawnMessage)),
                    new(nameof(Configuration.ShowMarketGilEntrustedToRetainer))
                ]),
            new("Market",
                [
                    new(nameof(Configuration.ShowMarketBoardMessages), Children:
                        [
                            new(nameof(Configuration.ShowMarketItemSold)),
                            new(nameof(Configuration.ShowMarketAllItemsSold)),
                            new(nameof(Configuration.ShowMarketBoardSellingStatus))
                        ]),
                    new(nameof(Configuration.BetterMarketBoardSaleMessage))
                ]),
            new("Vendor",
                [
                    new(nameof(Configuration.ShowVendorSellMessages)),
                    new(nameof(Configuration.ShowVendorPurchaseMessages)),
                    new(nameof(Configuration.ShowGilSpentMessage))
                ]),
            new("Trade",
                [
                    new(nameof(Configuration.ShowTradeRequestReceived)),
                    new(nameof(Configuration.ShowAwaitingTradeConfirmation)),
                    new(nameof(Configuration.ShowTradeSent)),
                    new(nameof(Configuration.ShowTradeReceiveItems)),
                    new(nameof(Configuration.ShowTradeComplete)),
                    new(nameof(Configuration.ShowTradeCanceled))
                ])
        ]),
        new("Content", "FreeCompany", [],
        [
            new("Members",
                [
                    new(nameof(Configuration.ShowUserLogins)),
                    new(nameof(Configuration.ShowUserLogouts)),
                    new(nameof(Configuration.ShowFreeCompanyMessageBook))
                ]),
            new("Workshop",
                [
                    new(nameof(Configuration.ShowExploratoryVoyage)),
                    new(nameof(Configuration.ShowSubaquaticVoyage), Children:
                        [
                            new(nameof(Configuration.ShowSubaquaticVoyageEmbarked)),
                            new(nameof(Configuration.ShowSubaquaticVoyageReturned)),
                            new(nameof(Configuration.ShowSubaquaticVoyageFinalized)),
                            new(nameof(Configuration.ShowSubaquaticVoyageOtherFinalized)),
                            new(nameof(Configuration.ShowSubmarinePartRepaired)),
                            new(nameof(Configuration.ShowSubmarineAttainsRank)),
                            new(nameof(Configuration.ShowSubmarineRetrievalLevelsIncreased))
                        ])
                ])
        ]),
        new("Content", "Gear", [],
        [
            new("Gearsets",
                [
                    new(nameof(Configuration.ShowGearsetEquipped)),
                    new(nameof(Configuration.ShowJobChange)),
                    new(nameof(Configuration.ShowPortraitMessages)),
                    new(nameof(Configuration.ShowGearItemsRepaired)),
                    new(nameof(Configuration.ShowSpiritboundGear))
                ]),
            new("Glamour",
                [
                    new(nameof(Configuration.ShowGlamourDresserMessages), Children:
                        [
                            new(nameof(Configuration.ShowGlamourDresserOutfit)),
                            new(nameof(Configuration.ShowGlamourDresserProjection)),
                            new(nameof(Configuration.ShowGlamourArmoireMessages))
                        ]),
                    new(nameof(Configuration.ShowTryOnGlamour), Children:
                        [
                            new(nameof(Configuration.ShowTryOnGlamourPreview)),
                            new(nameof(Configuration.ShowTryOnGlamourCast)),
                            new(nameof(Configuration.ShowGlamourPlateProjected)),
                            new(nameof(Configuration.ShowGlamourPlatePartialApply)),
                            new(nameof(Configuration.ShowGearDyeApplied)),
                            new(nameof(Configuration.ShowGearsetGlamourRestoreFailed))
                        ])
                ]),
            new("Materia",
                [
                    new(nameof(Configuration.ShowMateriaExtract)),
                    new(nameof(Configuration.ShowAttachedMateria)),
                    new(nameof(Configuration.ShowOvermeldFailure)),
                    new(nameof(Configuration.ShowMateriaRetrieved)),
                    new(nameof(Configuration.ShowMateriaShatters))
                ]),
            new("Desynthesis",
                [
                    new(nameof(Configuration.ShowDesynthedItem)),
                    new(nameof(Configuration.ShowDesynthesisObtains)),
                    new(nameof(Configuration.ShowDesynthesisLevel))
                ])
        ]),
        new("Content", "GoldSaucer", [],
        [
            new("GoldSaucer",
                [
                    new(nameof(Configuration.HideObtainedMGP)),
                    new(nameof(Configuration.ShowTripleTriadAllowed)),
                    new(nameof(Configuration.ShowTripleTriadNotAllowed)),
                    new(nameof(Configuration.ShowGoldSaucerSwingMinigames))
                ])
        ]),
        new("Content", "Cosmic", [],
        [
            new("Stellar",
                [
                    new(nameof(Configuration.ShowStellarMissionMessages), Children:
                        [
                            new(nameof(Configuration.ShowStellarAbleToExecute)),
                            new(nameof(Configuration.ShowStellarBuffEffectGain)),
                            new(nameof(Configuration.ShowStellarGpRecovery))
                        ])
                ]),
            new("BaseCamp",
                [
                    new(nameof(Configuration.ShowCosmicExplorationMessages)),
                    new(nameof(Configuration.ShowCosmicRewards)),
                    new(nameof(Configuration.ShowCosmicContainers)),
                    new(nameof(Configuration.ShowCosmicClassPointsAndDataset)),
                    new(nameof(Configuration.ShowCosmicDailyProgress))
                ])
        ]),
        new("Tools", "Look", [],
        [
            new("Language", [], SettingsCustomControls.Language),
            new("Display",
                [
                    new(nameof(Configuration.IncludeChatTag)),
                    new(nameof(Configuration.SilenceHiddenLines)),
                    new(nameof(Configuration.EnableSmolMode)),
                    new(nameof(Configuration.NormalizeBlocks), Children:
                        [
                            new(nameof(Configuration.AlwaysNormalizeBlocks))
                        ])
                ]),
            new("Rewrites",
                [
                    new(nameof(Configuration.BetterInstanceMessage)),
                    new(nameof(Configuration.InstanceInDtrBar)),
                    new(nameof(Configuration.BetterDutyCommenceMessage)),
                    new(nameof(Configuration.BetterEnemyCastLog), Children:
                        [
                            new(nameof(Configuration.HideEnemyInstantCasts))
                        ])
                ])
        ]),
        new("Tools", "CustomFilters", [],
        [
            new("Main", [], SettingsCustomControls.CustomFilters)
        ]),
        new("Tools", "Highlights", [],
        [
            new("Main", [], SettingsCustomControls.Highlights)
        ]),
        new("Tools", "ChatHistory", [],
        [
            new("Main", [], SettingsCustomControls.ChatHistory)
        ]),
        new("Tools", "Troubleshooting", [],
        [
            new("Main",
                [
                    new(nameof(Configuration.EnableDebugMode), Children:
                        [
                            new(nameof(Configuration.DebugIncludeChannel))
                        ], OnChanged: SettingsCustomControls.DebugModeChanged)
                ])
        ])
    ];
}
