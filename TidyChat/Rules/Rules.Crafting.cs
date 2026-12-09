namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] CraftingMessageRules =
    [
        new()
        {
            Name = "ShowTrialMessages",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowTrialMessages,
            LogMessageIds = [5902, 5904, 5906, 5907, 5908, 5900, 5901, 5903, 5909, 5916, 5917],
        },
        new()
        {
            Name = "ShowOtherSynthesis",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowOtherSynthesis,
            LogMessageIds = [1156],
            When = m => m.ByOther,
        },
        new()
        {
            Name = "ShowCraftingSynthesisComplete",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowCraftingSynthesisComplete,
            LogMessageIds = [1156, 1157, 1158],
            When = m => !m.ByOther,
        },
        new()
        {
            Name = "ShowCraftingSynthesisComplete",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowCraftingSynthesisComplete,
            LogMessageIds = [1178, 1159],
        },

        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1150, 1151],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1154, 5912],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1155, 5913],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1162],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1164],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1167],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1168, 1169]
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1168],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [1169],
        },
        new()
        {
            Name = "ShowAllOtherCrafting",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAllOtherCrafting,
            LogMessageIds = [5918],
        },
        new()
        {
            Name = "ShowCraftingBuffEffectGain",
            Channel = ChatType.GainBuff,
            Setting = FilterMasterAccessors.CraftingBuffEffectGain,
            LogMessageIds = [603],
        },
        new()
        {
            Name = "ShowCraftingAbleToExecute",
            Channel = ChatType.Gathering,
            Setting = FilterMasterAccessors.CraftingAbleToExecute,
            LogMessageIds = [5533],
        }
    ];
}
