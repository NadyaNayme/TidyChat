namespace TidyChat.Pipeline;

public enum VerdictAction
{
    None,
    Allow,
    Block
}

public enum VerdictSource
{
    None,
    NoRules,
    CustomFilterId,
    CustomFilterText,
    Rule,
    DefaultBlock,
    HiddenTomestone,
    HiddenTribalCurrency
}

public readonly record struct LogMessageVerdict(
    VerdictAction Action,
    VerdictSource Source,
    string? Rule = null,
    string? Detail = null,
    bool Soft = false);

internal static class LogMessageDecider
{
    // text is LogMessageHelper.TryExtractText's result, or null when the line could not be formatted
    public static LogMessageVerdict Decide(uint logMessageId, int parameterCount, string? text,
        Configuration config)
    {
        foreach (var entry in config.Whitelist)
        {
            if (entry.IsLogMessageId && entry.GetLogMessageIds().Contains(logMessageId))
            {
                return new(entry.AllowMessage ? VerdictAction.Allow : VerdictAction.Block,
                    VerdictSource.CustomFilterId, entry.FirstName);
            }
        }

        if (MatchTextCustomFilter(logMessageId, text, config) is { } custom)
        {
            return custom;
        }

        if (ShouldHideCommendationForSummary(logMessageId, config))
        {
            return Block(logMessageId, parameterCount, config, nameof(Configuration.BetterCommendationMessage));
        }

        var normalized = text?.ToLower(CultureInfo.CurrentCulture) is { Length: > 0 } lowered ? lowered : null;
        if (normalized is not null &&
            ObtainCurrencyHelper.TryResolveTomestoneLogMessage(normalized, TidyChatPlugin.Tomestones,
                config.HideTomestoneById, out var tomestoneAllow, out var tomestoneRule))
        {
            return tomestoneAllow
                ? Allow(tomestoneRule)
                : Block(logMessageId, parameterCount, config, tomestoneRule);
        }

        if (!Rules.LogMessageIdToRules.TryGetValue(logMessageId, out var matchingRules))
        {
            return HiddenCurrency(normalized, config) ?? new(VerdictAction.None, VerdictSource.NoRules);
        }

        if (normalized is null)
        {
            if (TryResolveLogMessageAllow(logMessageId, string.Empty, matchingRules, config,
                    out var idOnlyAllow, out var idOnlyRule, out var idOnlyDetail) && !idOnlyAllow)
            {
                return Block(logMessageId, parameterCount, config, idOnlyRule, idOnlyDetail);
            }

            return ShouldDefaultBlockDedicatedShowLogMessage(logMessageId, matchingRules, config)
                ? Block(logMessageId, parameterCount, config, "Show rule off (ID-only)", source: VerdictSource.DefaultBlock)
                : default;
        }

        if (!TryResolveLogMessageAllow(logMessageId, normalized, matchingRules, config,
                out var shouldAllow, out var decidingRule, out var decidingDetail))
        {
            return ShouldDefaultBlockDedicatedShowLogMessage(logMessageId, matchingRules, config)
                ? Block(logMessageId, parameterCount, config, matchingRules[0].Name, source: VerdictSource.DefaultBlock)
                : default;
        }

        return shouldAllow
            ? HiddenCurrency(normalized, config) ?? Allow(decidingRule, decidingDetail)
            : Block(logMessageId, parameterCount, config, decidingRule, decidingDetail);
    }

    private static LogMessageVerdict Allow(string? rule, string? detail = null) =>
        new(VerdictAction.Allow, VerdictSource.Rule, rule, detail);

    private static LogMessageVerdict Block(uint logMessageId, int parameterCount, Configuration config,
        string? rule, string? detail = null, VerdictSource source = VerdictSource.Rule) =>
        new(VerdictAction.Block, source, rule, detail,
            RuleUsesSoftLogMessageHide(rule) || DefersBlockToChatAllowFilter(logMessageId, parameterCount, config));

    // hook text can differ from the printed line ("you have gone offline"), so let a text Allow filter decide on chat (#133)
    private static bool DefersBlockToChatAllowFilter(uint logMessageId, int parameterCount, Configuration config) =>
        parameterCount != 0 && config.Whitelist.Count != 0 &&
        TidyChatPlugin.HasTextAllowCustomFilterFor(config.Whitelist,
            LogMessageCatalog.GetChatTypeForId(logMessageId) ?? ChatType.System);

    private static LogMessageVerdict? HiddenCurrency(string? normalized, Configuration config)
    {
        if (normalized is null)
        {
            return null;
        }
        if (ObtainCurrencyHelper.ShouldHideTomestone(normalized, TidyChatPlugin.Tomestones, config.HideTomestoneById))
        {
            return new(VerdictAction.Block, VerdictSource.HiddenTomestone, "HideTomestone");
        }
        if (ObtainCurrencyHelper.ShouldHideTribalCurrency(config, normalized, TidyChatPlugin.TribalCurrencies,
                config.HideTribalCurrencyById))
        {
            return new(VerdictAction.Block, VerdictSource.HiddenTribalCurrency, "HideTribalCurrency");
        }
        return null;
    }

    private static LogMessageVerdict? MatchTextCustomFilter(uint logMessageId, string? text, Configuration config)
    {
        if (config.Whitelist.Count == 0 || string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var normalized = text.ToLower(CultureInfo.CurrentCulture);
        if (config.PlayerName != "")
        {
            normalized = NormalizeInput.ReplaceName(normalized, config);
        }
        var chatType = LogMessageCatalog.GetChatTypeForId(logMessageId) ?? ChatType.System;

        // Allow before Block, matching ApplyWhitelist on the chat path
        foreach (var allow in new[] { true, false })
        {
            foreach (var entry in config.Whitelist)
            {
                if (!entry.IsLogMessageId && entry.AllowMessage == allow &&
                    TidyChatPlugin.CustomFilterMatchesLogMessageText(entry, chatType, text, text, normalized))
                {
                    return new(allow ? VerdictAction.Allow : VerdictAction.Block, VerdictSource.CustomFilterText,
                        entry.FirstName);
                }
            }
        }
        return null;
    }

    internal static bool TryResolveLogMessageAllow(
        uint logMessageId,
        string normalizedText,
        IReadOnlyList<LocalizedFilterRule> matchingRules,
        Configuration configuration,
        out bool shouldAllow,
        out string? decidingRuleName,
        out string? decidingMatchDetail)
    {
        shouldAllow = false;
        decidingRuleName = null;
        decidingMatchDetail = null;

        if (CosmicExplorationFilterHelper.GetActiveCosmicRuleName(configuration, normalizedText) is { } cosmicRule)
        {
            shouldAllow = true;
            decidingRuleName = cosmicRule;
            return true;
        }

        if (CosmicExplorationFilterHelper.IsGpRecoveryLogMessageAllowed(configuration, logMessageId, normalizedText))
        {
            shouldAllow = true;
            decidingRuleName = "ShowStellarGpRecovery";
            return true;
        }

        if (LootFilterHelper.ShouldShowOtherPlayerObtain(configuration,
                LogMessageCatalog.GetChatTypeForId(logMessageId), normalizedText))
        {
            shouldAllow = true;
            decidingRuleName = "HideOthersObtain";
            decidingMatchDetail = "other-player obtain (show on)";
            return true;
        }

        if (LootFilterHelper.ShouldShowOtherPlayerLootRoll(configuration, logMessageId, normalizedText))
        {
            shouldAllow = true;
            decidingRuleName = "ShowOthersLootRoll";
            return true;
        }

        if (LootFilterHelper.ShouldShowOtherPlayerCastLot(configuration, logMessageId, normalizedText))
        {
            shouldAllow = true;
            decidingRuleName = "ShowOthersCastLot";
            return true;
        }

        var activeHideMatch = false;
        string? activeHideRule = null;
        string? activeHideMatchDetail = null;
        var activeShowMatch = false;
        string? activeShowRule = null;
        string? activeShowMatchDetail = null;
        var inactiveShowMatch = false;
        string? inactiveShowRule = null;
        string? inactiveShowMatchDetail = null;

        foreach (var rule in matchingRules)
        {
            if (FilterMasterAccessors.IsDisabledByMasterToggle(rule, configuration))
            {
                continue;
            }

            if (!LogMessageRuleApplies(logMessageId, normalizedText, rule, configuration, out var ruleMatchDetail))
            {
                continue;
            }

            if (rule.IsHide)
            {
                if (!rule.Setting(configuration))
                {
                    continue;
                }
                activeHideMatch = true;
                if (activeHideRule is null)
                {
                    activeHideRule = rule.Name;
                    activeHideMatchDetail = ruleMatchDetail;
                }
            }
            else if (rule.Setting(configuration))
            {
                activeShowMatch = true;
                if (activeShowRule is null)
                {
                    activeShowRule = rule.Name;
                    activeShowMatchDetail = ruleMatchDetail;
                }
            }
            else
            {
                inactiveShowMatch = true;
                if (inactiveShowRule is null)
                {
                    inactiveShowRule = rule.Name;
                    inactiveShowMatchDetail = ruleMatchDetail;
                }
            }
        }

        if (activeHideMatch)
        {
            shouldAllow = false;
            decidingRuleName = activeHideRule;
            decidingMatchDetail = activeHideMatchDetail;
            return true;
        }

        if (activeShowMatch)
        {
            shouldAllow = true;
            decidingRuleName = activeShowRule;
            decidingMatchDetail = activeShowMatchDetail;
            return true;
        }

        if (inactiveShowMatch)
        {
            // Generic error lines stay visible; dedicated show toggles still block when off.
            if (LogMessageCatalog.GetChatTypeForId(logMessageId) is ChatType.Error &&
                !HasDedicatedShowRuleForLogMessageId(logMessageId, matchingRules))
            {
                shouldAllow = true;
                decidingRuleName = inactiveShowRule;
                decidingMatchDetail = inactiveShowMatchDetail;
                return true;
            }

            if (LogMessageCatalog.GetChatTypeForId(logMessageId) is ChatType.LootNotice &&
                ObtainCurrencyHelper.ShouldAllowLootNoticeObtain(configuration, normalizedText,
                    TidyChatPlugin.Tomestones, configuration.HideTomestoneById, TidyChatPlugin.TribalCurrencies,
                    configuration.HideTribalCurrencyById))
            {
                shouldAllow = true;
                decidingRuleName = "ObtainCurrency (hide off)";
                return true;
            }

            if (configuration.ShowObtainedItems &&
                ObtainCurrencyHelper.IsGenericItemObtainLine(normalizedText) &&
                inactiveShowRule is not null &&
                ObtainCurrencyHelper.DefersObtainRuleToGeneral(inactiveShowRule))
            {
                shouldAllow = true;
                decidingRuleName = "ShowObtainedItems";
                return true;
            }

            shouldAllow = false;
            decidingRuleName = inactiveShowRule;
            decidingMatchDetail = inactiveShowMatchDetail;
            return true;
        }

        if (ShouldDefaultBlockDedicatedShowLogMessage(logMessageId, matchingRules, configuration))
        {
            shouldAllow = false;
            decidingRuleName = matchingRules.FirstOrDefault(r => r.ShouldBlock(configuration) && !r.IsHide)?.Name ??
                               matchingRules[0].Name;
            return true;
        }

        if (ObtainCurrencyHelper.ShouldAllowLootNoticeObtain(configuration, normalizedText,
                TidyChatPlugin.Tomestones, configuration.HideTomestoneById, TidyChatPlugin.TribalCurrencies,
                configuration.HideTribalCurrencyById))
        {
            shouldAllow = true;
            decidingRuleName = "ObtainCurrency (hide off)";
            return true;
        }

        return false;
    }

    internal static bool ShouldHideCommendationForSummary(uint logMessageId, Configuration configuration) =>
        configuration.BetterCommendationMessage &&
        logMessageId == LogMessageHelper.PlayerCommendationLogMessageId;

    internal static readonly HashSet<string> SoftHideRuleNames =
        Rules.AllRules.Where(rule => rule.SoftHideLogMessage).Select(rule => rule.Name).ToHashSet(StringComparer.Ordinal);

    internal static bool RuleUsesSoftLogMessageHide(string? decidingRuleName) =>
        !string.IsNullOrEmpty(decidingRuleName) && SoftHideRuleNames.Contains(decidingRuleName);

    internal static bool HasDedicatedShowRuleForLogMessageId(uint logMessageId,
        IReadOnlyList<LocalizedFilterRule> matchingRules)
    {
        foreach (var rule in matchingRules)
        {
            if (rule.IsHide)
            {
                continue;
            }
            if (rule.LogMessageIds?.Contains(logMessageId) == true)
            {
                return true;
            }
        }

        return false;
    }

    internal static bool ShouldDefaultBlockDedicatedShowLogMessage(uint logMessageId,
        IReadOnlyList<LocalizedFilterRule> matchingRules, Configuration configuration)
    {
        var hasDedicatedShowRule = false;
        foreach (var rule in matchingRules)
        {
            if (rule.IsHide)
            {
                continue;
            }
            if (rule.LogMessageIds?.Contains(logMessageId) != true)
            {
                continue;
            }
            hasDedicatedShowRule = true;
            if (!rule.ShouldBlock(configuration))
            {
                return false;
            }
        }

        return hasDedicatedShowRule;
    }

    internal static bool LogMessageRuleApplies(uint logMessageId, string normalizedText, LocalizedFilterRule rule,
        Configuration configuration, out string? matchDetail)
    {
        matchDetail = null;

        if (LootFilterHelper.ShouldDeferSelfLootRollOrCastLotRule(normalizedText, rule) ||
            LootFilterHelper.ShouldDeferGenericObtainShowRule(normalizedText, rule))
        {
            return false;
        }

        if (rule.Pattern == PatternKind.None)
        {
            if (rule.LogMessageIds?.Contains(logMessageId) == true)
            {
                matchDetail = "ID match";
                return true;
            }

            return false;
        }

        var idMatches = rule.LogMessageIds?.Contains(logMessageId) == true;
        var obtainMarkerRule = ObtainCurrencyHelper.HasObtainMarkerConstraint(rule);

        if (idMatches && rule.ShouldBlock(configuration) && !obtainMarkerRule && !RuleUsesTextChecks(rule))
        {
            if (LogMessageCatalog.IsLoaded && LogMessageCatalog.HasTemplate(logMessageId))
            {
                matchDetail = "LUMINA template";
                return true;
            }
            if (normalizedText.Length == 0)
            {
                return true;
            }
        }

        if (normalizedText.Length == 0)
        {
            return rule.ShouldBlock(configuration) && idMatches &&
                   LogMessageCatalog.IsLoaded && LogMessageCatalog.HasTemplate(logMessageId);
        }

        if (LogMessageCatalog.IsLoaded && idMatches && !obtainMarkerRule &&
            LogMessageCatalog.Matches(logMessageId, normalizedText) &&
            !RuleUsesTextChecks(rule))
        {
            matchDetail = "LUMINA catalog";
            return true;
        }

        return RuleMatcher.MatchesText(rule, normalizedText, out matchDetail);
    }

    internal static bool RuleUsesTextChecks(LocalizedFilterRule rule) =>
        rule.Pattern switch
        {
            PatternKind.StringMatch => rule.StringChecks is { Count: > 0 },
            PatternKind.RegexMatch => rule.RegexChecks is { Count: > 0 },
            _ => false
        };
}
