namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] EconomyTradeStatusRules =
    [
        new()
        {
            Name = "ShowTradeSent",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeSent,
            LogMessageIds = [33],
        },
        new()
        {
            Name = "ShowTradeCanceled",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeCanceled,
            LogMessageIds = [36],
        },
        new()
        {
            Name = "ShowAwaitingTradeConfirmation",
            Channel = ChatType.System,
            Setting = c => c.ShowAwaitingTradeConfirmation,
            LogMessageIds = [32],
        },
        new()
        {
            Name = "ShowTradeRequestReceived",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeRequestReceived,
            LogMessageIds = [34],
        },
        new()
        {
            Name = "ShowTradeReceiveItems",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeReceiveItems,
            LogMessageIds = [10922],
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyTradeCompleteRules =
    [
        new()
        {
            Name = "ShowTradeComplete",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeComplete,
            LogMessageIds = [38],
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyMarketBoardRules =
    [
        new()
        {
            Name = "ShowMarketBoardSellingStatus",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.MarketBoardSellingStatus,
            LogMessageIds = [398, 498, 499, 740],
        },
        new()
        {
            Name = "ShowMarketBoardSellingStatus",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.MarketBoardSellingStatus,
            LogMessageIds = [399],
        },
        new()
        {
            Name = "ShowMarketItemSold",
            Channel = ChatType.RetainerSale,
            Setting = FilterMasterAccessors.MarketItemSold,
            LogMessageIds = [748, 745],
        },
        new()
        {
            Name = "ShowMarketAllItemsSold",
            Channel = ChatType.RetainerSale,
            Setting = FilterMasterAccessors.MarketAllItemsSold,
            LogMessageIds = [384],
        },
        new()
        {
            Name = "ShowMarketGilEntrustedToRetainer",
            Channel = ChatType.System,
            Setting = c => c.ShowMarketGilEntrustedToRetainer,
            LogMessageIds = [4578],
        },
        new()
        {
            Name = "ShowVendorSellMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorSellMessages,
            LogMessageIds = [1688],
        },
        new()
        {
            Name = "ShowVendorPurchaseMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorPurchaseMessages,
            LogMessageIds = [734, 735, 6043, 6079],
        },
        new()
        {
            Name = "ShowVendorPurchaseMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorPurchaseMessages,
            LogMessageIds = [1687],
        },
        new()
        {
            Name = "ShowGilSpentMessage",
            Channel = ChatType.System,
            Setting = c => c.ShowGilSpentMessage,
            LogMessageIds = [4590],
        },
        new()
        {
            Name = "ShowGilWithdrawnMessage",
            Channel = ChatType.System,
            Setting = c => c.ShowGilWithdrawnMessage,
            LogMessageIds = [736],
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyRetainerRules =
    [
        new()
        {
            Name = "ShowCompletedVenture",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4341, 4333, 4459],
        },
        new()
        {
            Name = "ShowRetainerGearMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerGearMessages,
            LogMessageIds = [4343, 4419],
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4331],
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4330],
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4334],
        },
        new()
        {
            Name = "ShowCompletedVenture",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4332],
        },
        new()
        {
            Name = "ShowCompletedVenture",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4335],
        }
    ];
}
