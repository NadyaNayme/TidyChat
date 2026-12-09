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
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4380, 4534],
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4381],
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4383],
        },
        new()
        {
            Name = "ShowGlamourDresserProjection",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourDresserProjection,
            LogMessageIds = [4380],
        },
        new()
        {
            Name = "ShowGlamourArmoireMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourArmoireMessages,
            LogMessageIds = [624],
        },
        new()
        {
            Name = "ShowGlamourArmoireMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourArmoireMessages,
            LogMessageIds = [625],
        },
        new()
        {
            Name = "ShowTryOnGlamourPreview",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.TryOnGlamourPreview,
            LogMessageIds = [3911, 5787],
        },
        new()
        {
            Name = "ShowGearDyeApplied",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GearDyeApplied,
            LogMessageIds = [10508],
        },
        new()
        {
            Name = "ShowTryOnGlamourCast",
            Channel = ChatType.GlamourNotifications,
            Setting = FilterMasterAccessors.TryOnGlamourCast,
            LogMessageIds = [4309],
        },
        new()
        {
            Name = "ShowGlamourPlateProjected",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GlamourPlateProjected,
            LogMessageIds = [4364],
        },
        new()
        {
            Name = "ShowGlamourPlatePartialApply",
            Channel = ChatType.Error,
            Setting = FilterMasterAccessors.GlamourPlatePartialApply,
            LogMessageIds = [4378],
        },
        new()
        {
            Name = "ShowGearsetGlamourRestoreFailed",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.GearsetGlamourRestoreFailed,
            LogMessageIds = [1900, 1910],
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
            LogMessageIds = [700, 755, 10569, 7980],
        },
        new()
        {
            Name = "ShowGearItemsRepaired",
            Channel = ChatType.System,
            Setting = c => c.ShowGearItemsRepaired,
            LogMessageIds = [1385, 1388, 10109],
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [561],
        },
        new()
        {
            Name = "ShowPortraitMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowPortraitMessages,
            LogMessageIds = [5865, 5876],
        },
        new()
        {
            Name = "ShowGearsetEquipped",
            Channel = ChatType.System,
            Setting = c => c.ShowGearsetEquipped,
            LogMessageIds = [788],
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [756],
        },
        new()
        {
            Name = "ShowJobChange",
            Channel = ChatType.System,
            Setting = c => c.ShowJobChange,
            LogMessageIds = [1281],
        }
    ];
}
