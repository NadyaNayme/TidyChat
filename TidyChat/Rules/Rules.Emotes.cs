namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] EmotesRules =
    [
        new()
        {
            Name = "FilterEmoteChannel",
            SettingsTab = "Emotes",
            Channel = ChatType.StandardEmote,
            Setting = c => c.FilterEmoteChannel,
            RegexChecks = [ChatStrings.ContainsPlayerName],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowOtherCustomEmotes",
            SettingsTab = "Emotes",
            Channel = ChatType.CustomEmote,
            Setting = c => c.ShowOtherCustomEmotes,
            RegexChecks = [ChatStrings.PlayerTargetedEmote],
            Pattern = PatternKind.RegexMatch
        }
    ];
}
