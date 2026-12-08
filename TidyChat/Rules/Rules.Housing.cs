namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] HousingRules =
    [
        new()
        {
            Name = "ShowSanctuaryMessage",
            Channel = ChatType.System,
            Setting = c => c.ShowSanctuaryMessage,
            LogMessageIds = [732, 733],
        },
        new()
        {
            Name = "ShowHousingWardMessage",
            Channel = ChatType.System,
            Setting = c => c.ShowHousingWardMessage,
            LogMessageIds = [3379],
        },
        new()
        {
            Name = "ShowHousingLotteryMessage",
            Channel = ChatType.System,
            Setting = c => c.ShowHousingLotteryMessage,
            RegexChecks = [ChatStrings.HousingLotteryMessageRegex],
            Pattern = PatternKind.RegexMatch
        }
    ];
}
