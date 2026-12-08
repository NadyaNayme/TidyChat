namespace TidyChat;

internal static class RuleMatcher
{
    public static bool MatchesText(LocalizedFilterRule rule, string normalizedText) => rule.Pattern switch
    {
        PatternKind.RegexMatch => rule.RegexChecks is { } checks && checks.All(check => L10N.Get(check).IsMatch(normalizedText)),
        PatternKind.StringMatch => rule.StringChecks is { } checks && checks.All(check => TextMatchHelper.MatchesAllTokens(normalizedText, check)),
        _ => false
    };
}
