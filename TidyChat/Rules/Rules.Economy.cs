namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] EconomyTradeStatusRules =
    [
        new()
        {
            Name = "ShowTradeSent",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeSent,
            LogMessageIds = [33],
            StringChecks = [ChatStrings.TradeAwaitingConfirmation],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTradeCanceled",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeCanceled,
            LogMessageIds = [36],
            StringChecks = [ChatStrings.TradeCanceled],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowAwaitingTradeConfirmation",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowAwaitingTradeConfirmation,
            LogMessageIds = [32],
            StringChecks = [ChatStrings.TradeRequestSent],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTradeRequestReceived",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeRequestReceived,
            LogMessageIds = [34],
            StringChecks = [ChatStrings.TradeRequestReceived],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowTradeReceiveItems",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeReceiveItems,
            LogMessageIds = [10922],
            RegexChecks = [ChatStrings.TradeReceiveItemsRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyTradeCompleteRules =
    [
        new()
        {
            Name = "ShowTradeComplete",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowTradeComplete,
            LogMessageIds = [38],
            StringChecks = [ChatStrings.TradeComplete],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyMarketBoardRules =
    [
        new()
        {
            Name = "ShowMarketBoardSellingStatus",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.MarketBoardSellingStatus,
            LogMessageIds = [398],
            StringChecks = [ChatStrings.MarketBoardStartSelling],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMarketBoardSellingStatus",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.MarketBoardSellingStatus,
            LogMessageIds = [399],
            StringChecks = [ChatStrings.MarketBoardStopSelling],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMarketItemSold",
            SettingsTab = "Economy",
            Channel = ChatType.RetainerSale,
            Setting = FilterMasterAccessors.MarketItemSold,
            LogMessageIds = [748],
            StringChecks = [ChatStrings.MarketItemSold],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMarketAllItemsSold",
            SettingsTab = "Economy",
            Channel = ChatType.RetainerSale,
            Setting = FilterMasterAccessors.MarketAllItemsSold,
            LogMessageIds = [384],
            StringChecks = [ChatStrings.MarketAllItemsSold],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMarketGilEntrustedToRetainer",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowMarketGilEntrustedToRetainer,
            LogMessageIds = [4578],
            StringChecks = [ChatStrings.MarketGilEntrustedToRetainer],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowVendorSellMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorSellMessages,
            LogMessageIds = [1688],
            StringChecks = [ChatStrings.VendorSellForGil],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowVendorPurchaseMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorPurchaseMessages,
            LogMessageIds = [734],
            StringChecks = [ChatStrings.VendorPurchase],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowVendorPurchaseMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowVendorPurchaseMessages,
            LogMessageIds = [1687],
            StringChecks = [ChatStrings.VendorPurchaseForGil],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGilSpentMessage",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowGilSpentMessage,
            LogMessageIds = [4590],
            StringChecks = [ChatStrings.GilSpent],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowGilWithdrawnMessage",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowGilWithdrawnMessage,
            LogMessageIds = [736],
            StringChecks = [ChatStrings.GilSafelyWithdrawn],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] EconomyRetainerRules =
    [
        new()
        {
            Name = "ShowCompletedVenture",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4341],
            StringChecks = [ChatStrings.RetainerVentureComplete],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4331],
            StringChecks = [ChatStrings.RetainerVentureAssign],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4330],
            StringChecks = [ChatStrings.RetainerVentureAssign],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowRetainerVentureMessages",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowRetainerVentureMessages,
            LogMessageIds = [4334],
            StringChecks = [ChatStrings.RetainerVenturePayment],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowCompletedVenture",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4332],
            StringChecks = [ChatStrings.RetainerVentureItemComplete],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowCompletedVenture",
            SettingsTab = "Economy",
            Channel = ChatType.System,
            Setting = c => c.ShowCompletedVenture,
            LogMessageIds = [4335],
            StringChecks = [ChatStrings.RetainerMaxLevel],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
