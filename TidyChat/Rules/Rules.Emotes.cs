namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] EmotesRules =
    [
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
