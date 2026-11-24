namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] HousingRules =
    [
        new()
        {
            Name = "ShowSanctuaryMessage",
            SettingsTab = "Housing",
            Channel = ChatType.System,
            Setting = c => c.ShowSanctuaryMessage,
            LogMessageIds = [732, 733],
            StringChecks = [ChatStrings.SanctuaryMessage],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowHousingWardMessage",
            SettingsTab = "Housing",
            Channel = ChatType.System,
            Setting = c => c.ShowHousingWardMessage,
            LogMessageIds = [3379],
            RegexChecks = [ChatStrings.HousingWardEntryRegex],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowHousingLotteryMessage",
            SettingsTab = "Housing",
            Channel = ChatType.System,
            Setting = c => c.ShowHousingLotteryMessage,
            RegexChecks = [ChatStrings.HousingLotteryMessageRegex],
            Pattern = PatternKind.RegexMatch
        }
    ];
}
