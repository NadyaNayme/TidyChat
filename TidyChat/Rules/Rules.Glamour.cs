namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] GlamourSpiritboundRules =
    [
        new()
        {
            Name = "ShowSpiritboundGear",
            Channel = ChatType.System,
            Setting = c => c.ShowSpiritboundGear,
            LogMessageIds = [744],
            StringChecks = [ChatStrings.SpiritboundGear],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] GlamourDresserRules =
    [
        new()
        {
            Name = "ShowGlamourDresserOutfit",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserOutfit,
            LogMessageIds = [4529],
            Numbers = [4529],
            StringChecks = [ChatStrings.GlamourOutfitStored],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourDresserOutfit",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserOutfit,
            StringChecks = [ChatStrings.GlamourOutfitStored],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowGlamourDresserOutfit",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserOutfit,
            Numbers = [],
            StringChecks = [ChatStrings.GlamourOutfitInto],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4380, 4534],
            StringChecks = [ChatStrings.GlamourDresserProjectionAdded],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4381],
            StringChecks = [ChatStrings.GlamourDresserProjectionRemoved],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4383],
            StringChecks = [ChatStrings.GlamourDresserProjectionRestored],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            Numbers = [4380],
            StringChecks = [ChatStrings.GlamourDresserProjection],
            Pattern = PatternKind.StringMatch
        },
        new()
        {
            Name = "ShowGlamourArmoireMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourArmoireMessages,
            LogMessageIds = [624],
            StringChecks = [ChatStrings.GlamourArmoireStore],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourArmoireMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourArmoireMessages,
            LogMessageIds = [625],
            StringChecks = [ChatStrings.GlamourArmoireWithdraw],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTryOnGlamourPreview",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.TryOnGlamourPreview,
            LogMessageIds = [3911],
            StringChecks = [ChatStrings.TryOnGlamourPreview],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGearDyeApplied",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GearDyeApplied,
            LogMessageIds = [10508],
            StringChecks = [ChatStrings.GearDyeApplied],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTryOnGlamourCast",
            Channel = ChatType.GlamourNotifications,
            Setting = FilterMasterAccessors.TryOnGlamourCast,
            LogMessageIds = [4309],
            StringChecks = [ChatStrings.TryOnGlamourCast],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourPlateProjected",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourPlateProjected,
            LogMessageIds = [4364],
            Numbers = [4364],
            StringChecks = [ChatStrings.GlamourPlateProjected],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourPlatePartialApply",
            Channel = ChatType.Error,
            Setting = FilterMasterAccessors.GlamourPlatePartialApply,
            LogMessageIds = [4378],
            StringChecks = [ChatStrings.TryOnGlamourPartialApply],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGearsetGlamourRestoreFailed",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GearsetGlamourRestoreFailed,
            LogMessageIds = [1900],
            StringChecks = [ChatStrings.GearsetGlamourRestoreFailed],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGlamourPlateProjected",
            Channel = ChatType.GlamourNotifications,
            Setting = FilterMasterAccessors.GlamourPlateProjected,
            StringChecks = [ChatStrings.GlamourPlateProjected],
            Pattern = PatternKind.StringMatch
        }
    ];

    private static readonly LocalizedFilterRule[] GlamourGearsetAndJobRules =
    [
        new()
        {
            Name = "ShowGearsetEquipped",
            Channel = ChatType.System,
            Setting = c => c.ShowGearsetEquipped,
            LogMessageIds = [700, 755],
            RegexChecks = [ChatStrings.GearsetEquippedRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGearItemsRepaired",
            Channel = ChatType.System,
            Setting = c => c.ShowGearItemsRepaired,
            LogMessageIds = [1385, 1388],
            StringChecks = [ChatStrings.GearItemsRepairedBulk],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [561],
            RegexChecks = [ChatStrings.JobChangeRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPortraitMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowPortraitMessages,
            LogMessageIds = [5865],
            StringChecks = [ChatStrings.PortraitSetInstant],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGearsetEquipped",
            Channel = ChatType.System,
            Setting = c => c.ShowGearsetEquipped,
            LogMessageIds = [788],
            StringChecks = [ChatStrings.ArmouryChestPlacement],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [756],
            RegexChecks = [ChatStrings.JobRegisteredRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [1281],
            RegexChecks = [ChatStrings.JobSpecialistChangeRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
