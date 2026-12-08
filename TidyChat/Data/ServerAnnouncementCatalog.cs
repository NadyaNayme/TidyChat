using Dalamud.Game;
using System.Text.RegularExpressions;
namespace TidyChat.Data;

public static class ServerAnnouncementCatalog
{
    private const RegexOptions CompiledRegexOptions =
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture;

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    private static readonly Regex EnglishWorldGreeting =
        new(@"^welcome to .+!$", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex GermanWorldGreeting =
        new(@"^(willkommen (auf|in|bei|zur) .+|welcome to .+)!$", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex FrenchWorldGreeting =
        new(@"^(bienvenue (sur|à|au|a|dans) .+|welcome to .+)!$", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex JapaneseWorldGreeting =
        new(@"^(.+へようこそ！?|welcome to .+!)$", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex FormatNoiseRegex =
        new(@"[^\p{L}\p{N}\s']+", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex EnglishPhishingHeader =
        new(@"\bbe\s+wary\s+of\s+phishing\b", CompiledRegexOptions, RegexTimeout);

    private static readonly Regex EnglishPhishingBody =
        new(@"\breceive\s+a\s+tell\s+containing\s+a\s+url\b", CompiledRegexOptions, RegexTimeout);

    private static readonly string[] HardcodedPhishingTokens =
    [
        "phishing",
        "phishingversuchen",
        "hameçonnage",
        "フィッシング"
    ];

    public static bool IsWorldGreeting(string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
        {
            return false;
        }

        var pattern = L10N.Language switch
        {
            ClientLanguage.German => GermanWorldGreeting,
            ClientLanguage.French => FrenchWorldGreeting,
            ClientLanguage.Japanese => JapaneseWorldGreeting,
            _ => EnglishWorldGreeting
        };

        if (pattern.IsMatch(normalizedText))
        {
            return true;
        }

        return L10N.Language is not ClientLanguage.English && EnglishWorldGreeting.IsMatch(normalizedText);
    }

    public static bool IsGenericGameWelcome(string normalizedText)
    {
        if (!IsWorldGreeting(normalizedText))
        {
            return false;
        }
        return ContainsAnyMarker(normalizedText, L10N.Get(ChatStrings.GenericGameWelcomeMarkers));
    }

    public static bool IsAnnouncement(string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
        {
            return false;
        }
        if (IsWorldGreeting(normalizedText))
        {
            return true;
        }
        if (IsPhishingWarning(normalizedText))
        {
            return true;
        }
        if (normalizedText.Contains("sqex.to", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return ContainsAnyMarker(normalizedText, L10N.Get(ChatStrings.ServerAnnouncementMarkers));
    }

    public static bool IsPhishingWarning(string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
        {
            return false;
        }

        var stripped = StripFormatNoise(normalizedText);
        if (MatchesPhishingPatterns(stripped))
        {
            return true;
        }
        return ContainsAnyMarker(stripped, L10N.Get(ChatStrings.ServerPhishingMarkers)) ||
               ContainsAnyMarker(stripped, HardcodedPhishingTokens);
    }

    private static bool MatchesPhishingPatterns(string normalizedText) =>
        EnglishPhishingHeader.IsMatch(normalizedText) || EnglishPhishingBody.IsMatch(normalizedText);

    private static string StripFormatNoise(string normalizedText) =>
        FormatNoiseRegex.Replace(normalizedText, " ");

    private static bool ContainsAnyMarker(string normalizedText, string[] markers)
    {
        foreach (var marker in markers)
        {
            if (marker.Contains(' ', StringComparison.Ordinal))
            {
                if (normalizedText.Contains(marker, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            else if (ContainsTokenAsWord(normalizedText, marker))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ContainsTokenAsWord(string normalizedText, string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        var index = 0;
        while ((index = normalizedText.IndexOf(token, index, StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            var startOk = index == 0 || !IsWordChar(normalizedText[index - 1]);
            var endIndex = index + token.Length;
            var endOk = endIndex >= normalizedText.Length || !IsWordChar(normalizedText[endIndex]);
            if (startOk && endOk)
            {
                return true;
            }
            index++;
        }

        return false;
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c is '_' or '\'';

}
