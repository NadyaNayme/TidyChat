using TidyChat.Localization.Data;
namespace TidyChat;

internal static class RuleMatcher
{
    public static bool MatchesText(LocalizedFilterRule rule, string normalizedText, out string? matchDetail)
    {
        matchDetail = null;

        if (TryMatchObtainMarkerRule(rule, normalizedText, out var obtainMatched, out var obtainDetail))
        {
            if (obtainMatched)
            {
                matchDetail = obtainDetail;
            }
            return obtainMatched;
        }

        if (ObtainCurrencyHelper.ShouldExcludeGenericObtainShowRule(rule, normalizedText))
        {
            return false;
        }

        var requiresCatalog = RequiresLogMessageCatalog(rule);
        var catalogMatched = LogMessageCatalogMatches(rule, normalizedText);
        var allowTextFallback = requiresCatalog && !catalogMatched &&
                                ShouldFallbackToTextChecksWhenCatalogMisses(rule);

        if (requiresCatalog && catalogMatched && !ObtainCurrencyHelper.HasObtainMarkerConstraint(rule) &&
            !RuleHasTextChecks(rule))
        {
            matchDetail = "LUMINA LogMessage catalog";
            return true;
        }

        switch (rule.Pattern)
        {
            case PatternKind.RegexMatch:
                if (rule.RegexChecks is null)
                {
                    return false;
                }

                if (requiresCatalog && !catalogMatched && !allowTextFallback)
                {
                    return false;
                }

                foreach (var check in rule.RegexChecks)
                {
                    // an English-only check can't fit a German/French/Japanese line; the ID's own template already matched it
                    if (catalogMatched && L10N.IsFallback(check))
                    {
                        matchDetail ??= "LUMINA LogMessage catalog";
                        continue;
                    }
                    if (L10N.Get(check).IsMatch(normalizedText))
                    {
                        matchDetail = $"REGEX: {L10N.Get(check)}";
                    }
                    else
                    {
                        return false;
                    }
                }

                return true;
            case PatternKind.StringMatch:
                if (rule.StringChecks is null)
                {
                    return false;
                }

                if (requiresCatalog && !catalogMatched && !allowTextFallback)
                {
                    return false;
                }

                foreach (var check in rule.StringChecks)
                {
                    if (catalogMatched && L10N.IsFallback(check))
                    {
                        matchDetail ??= "LUMINA LogMessage catalog";
                        continue;
                    }
                    if (TextMatchHelper.MatchesAllTokens(normalizedText, check))
                    {
                        var via = catalogMatched ? "catalog+string" : "string";
                        matchDetail = $"{via.ToUpperInvariant()}: {string.Join(", ", L10N.Get(check))}";
                    }
                    else
                    {
                        return false;
                    }
                }

                return true;
            case PatternKind.None:
                if (rule.LogMessageIds is not { Length: > 0 })
                {
                    return false;
                }
                if (LogMessageCatalog.IsLoaded && LogMessageCatalog.MatchesAnyDistinctive(rule.LogMessageIds, normalizedText))
                {
                    matchDetail = "LUMINA LogMessage catalog";
                    return true;
                }
                return false;
            default:
                return false;
        }
    }

    private static bool RequiresLogMessageCatalog(LocalizedFilterRule rule) =>
        rule.PreferLogMessageCatalog && rule.LogMessageIds is { Length: > 0 };

    private static bool LogMessageCatalogMatches(LocalizedFilterRule rule, string normalizedText) =>
        RequiresLogMessageCatalog(rule) &&
        LogMessageCatalog.IsLoaded &&
        LogMessageCatalog.MatchesAnyDistinctive(rule.LogMessageIds!, normalizedText);

    private static bool RuleHasTextChecks(LocalizedFilterRule rule) =>
        rule.Pattern switch
        {
            PatternKind.StringMatch => rule.StringChecks is not null,
            PatternKind.RegexMatch => rule.RegexChecks is not null,
            _ => false
        };

    private static bool ShouldFallbackToTextChecksWhenCatalogMisses(LocalizedFilterRule rule) =>
        RuleHasTextChecks(rule) && !ObtainCurrencyHelper.ShouldRejectCatalogTextFallback(rule);

    private static bool TryMatchObtainMarkerRule(LocalizedFilterRule rule, string normalizedText, out bool matched,
        out string? matchDetail)
    {
        matched = false;
        matchDetail = null;
        if (!rule.PreferLogMessageCatalog)
        {
            return false;
        }

        if (!ObtainCurrencyHelper.HasObtainMarkerConstraint(rule))
        {
            return false;
        }

        if (rule.ExcludePlayerObtain && LogMessageCatalog.IsPlayerObtainMessage(normalizedText))
        {
            matched = false;
            return true;
        }

        LocalizedStrings? markerFallback = rule.StringChecks is { Count: > 0 } ? rule.StringChecks[0] : rule.ObtainMarker switch
        {
            ObtainMarker.Seal => ChatStrings.ObtainSealsMarker,
            ObtainMarker.Clusters => ChatStrings.ObtainClusterMarker,
            ObtainMarker.Materials => ChatStrings.ObtainMaterialsMarker,
            ObtainMarker.OtherPlayer => ChatStrings.OtherObtainMarker,
            _ => null
        };

        switch (rule.ObtainMarker)
        {
            case ObtainMarker.OtherPlayer:
                matched = LogMessageCatalog.MatchesOtherPlayerObtain(normalizedText, markerFallback);
                matchDetail = "LUMINA other-player obtain marker";
                break;
            case ObtainMarker.Materials:
                matched = LogMessageCatalog.MatchesMaterialsObtain(
                    normalizedText, markerFallback, rule.ObtainMarkerRequireSharedTemplate);
                matchDetail = "LUMINA materials obtain marker";
                break;
            case ObtainMarker.Elemental or ObtainMarker.Clusters:
                var clustersOnly = rule.ObtainMarker is ObtainMarker.Clusters;
                matched = LogMessageCatalog.MatchesSharedObtainElemental(
                    normalizedText, clustersOnly, markerFallback, rule.ObtainMarkerRequireSharedTemplate);
                matchDetail = clustersOnly ? "LUMINA cluster obtain marker" : "LUMINA elemental obtain marker";
                break;
            case ObtainMarker.Tribal:
                matched = LogMessageCatalog.MatchesSharedObtainTribal(normalizedText, markerFallback);
                matchDetail = "LUMINA tribal currency obtain marker";
                break;
            case ObtainMarker.Seal:
                matched = LogMessageCatalog.MatchesGrandCompanySealObtain(normalizedText);
                matchDetail = matched && LogMessageCatalog.Matches(1300, normalizedText)
                    ? "LUMINA 1300 + GC seal marker"
                    : "LUMINA shared obtain + GC seal marker";
                break;
            case ObtainMarker.Gil:
                matched = LogMessageCatalog.MatchesSharedObtainGil(normalizedText, markerFallback);
                matchDetail = "LUMINA shared obtain + gil marker";
                break;
            case ObtainMarker.Mgp:
                matched = LogMessageCatalog.MatchesSharedObtainMgp(normalizedText, markerFallback);
                matchDetail = "LUMINA shared obtain + MGP marker";
                break;
            default:
                var itemId = rule.ObtainMarkerItemId!.Value;
                var shared = LogMessageCatalog.MatchesSharedObtain(normalizedText, itemId, markerFallback);
                matched = shared || ItemMarkerCatalog.Matches(itemId, normalizedText, markerFallback);
                matchDetail = shared ? "LUMINA shared obtain + item marker" : "dedicated obtain + item marker";
                break;
        }

        if (!matched)
        {
            matchDetail = null;
        }
        return true;
    }
}
