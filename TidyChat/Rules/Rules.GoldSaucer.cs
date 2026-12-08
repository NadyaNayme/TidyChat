namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] GoldSaucerRules =
    [
        new()
        {
            Name = "ShowMgpSpending",
            Channel = ChatType.System,
            Setting = c => c.ShowMgpSpending,
            LogMessageIds = [4735],
        },
        new()
        {
            Name = "HideObtainedMGP",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedMGP,
            Kind = RuleKind.Hide,
            LogMessageIds = [4765],
        },
        new()
        {
            Name = "HideObtainedMGP",
            Channel = ChatType.LootNotice,
            Setting = c => c.HideObtainedMGP,
            Kind = RuleKind.Hide,
            LogMessageIds = LogMessageCatalog.SharedObtainTemplateIds,
            ObtainMarker = ObtainMarker.Mgp
        },
        new()
        {
            Name = "ShowGoldSaucerSwingMinigames",
            Channel = ChatType.System,
            Setting = c => c.ShowGoldSaucerSwingMinigames,
            LogMessageIds = [4784, 4789],
        },
        new()
        {
            Name = "ShowGoldSaucerSwingMinigames",
            Channel = ChatType.System,
            Setting = c => c.ShowGoldSaucerSwingMinigames,
            LogMessageIds = [4785, 4790],
        },
        new()
        {
            Name = "ShowGoldSaucerSwingMinigames",
            Channel = ChatType.System,
            Setting = c => c.ShowGoldSaucerSwingMinigames,
            LogMessageIds = [4786, 4791],
        },
        new()
        {
            Name = "ShowGoldSaucerSwingMinigames",
            Channel = ChatType.System,
            Setting = c => c.ShowGoldSaucerSwingMinigames,
            LogMessageIds = [4787, 4792],
        },
        new()
        {
            Name = "ShowGoldSaucerSwingMinigames",
            Channel = ChatType.System,
            Setting = c => c.ShowGoldSaucerSwingMinigames,
            LogMessageIds = [4788, 4793],
        },
        new()
        {
            Name = "ShowTripleTriadAllowed",
            Channel = ChatType.System,
            Setting = c => c.ShowTripleTriadAllowed,
            LogMessageIds = [4763],
        },
        new()
        {
            Name = "ShowTripleTriadNotAllowed",
            Channel = ChatType.System,
            Setting = c => c.ShowTripleTriadNotAllowed,
            LogMessageIds = [4764],
        }
    ];
}
