namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] EmotesRules =
    [
        new()
        {
            Name = "FilterEmoteChannel",
            Channel = ChatType.StandardEmote,
            Setting = c => c.FilterEmoteChannel,
            Numbers = [],
            RegexChecks = [ChatStrings.ContainsPlayerName],
            Pattern = PatternKind.RegexMatch
        },
        new()
        {
            Name = "ShowOtherCustomEmotes",
            Channel = ChatType.CustomEmote,
            Setting = c => c.ShowOtherCustomEmotes,
            RegexChecks = [ChatStrings.PlayerTargetedEmote],
            Pattern = PatternKind.RegexMatch
        }
    ];
}
