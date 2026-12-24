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
    CustomFilterId,
    Rule
}

public readonly record struct LogMessageVerdict(VerdictAction Action, VerdictSource Source, string? Rule = null);

internal static class NumberDecider
{
    private static readonly LocalizedFilterRule[] ItemRules =
        [.. Rules.AllRules.Where(rule => rule.ObtainMarker is not ObtainMarker.None)];

    private static readonly ILookup<uint, LocalizedFilterRule> RulesByNumber = Rules.AllRules
        .Where(rule => rule.ObtainMarker is ObtainMarker.None)
        .SelectMany(rule => (rule.LogMessageIds ?? []).Select(id => (Id: id, Rule: rule)))
        .ToLookup(pair => pair.Id, pair => pair.Rule);

    private static readonly LocalizedFilterRule[] WordRules =
    [
        .. Rules.AllRules.Where(rule => rule.ObtainMarker is ObtainMarker.None && rule.LogMessageIds is not { Length: > 0 })
    ];

    public static LogMessageVerdict Decide(GameMessage message, ChatType channel, Configuration config)
    {
        foreach (var entry in config.Whitelist)
        {
            if (entry.IsLogMessageId && entry.GetLogMessageIds().Contains(message.Id))
            {
                return new(entry.AllowMessage ? VerdictAction.Allow : VerdictAction.Block, VerdictSource.CustomFilterId,
                    entry.FirstName);
            }
        }

        if (config.BetterCommendationMessage && message.Id == 926)
        {
            return Block(nameof(Configuration.BetterCommendationMessage));
        }

        if (TomestoneIn(message, channel) is { } tomestone)
        {
            return config.HideTomestoneById.TryGetValue(tomestone.RowId, out var hide) && hide
                ? Block("HideTomestone")
                : Allow("Tomestone (hide off)");
        }
        if (TribalCurrencyIn(message, channel) is { } tribal)
        {
            return config.HideObtainedTribalCurrency ||
                   (config.HideTribalCurrencyById.TryGetValue(tribal.RowId, out var hide) && hide)
                ? Block("HideTribalCurrency")
                : Allow("HideTribalCurrency (hide off)");
        }

        var ladder = new RuleLadder();
        LocalizedFilterRule? shownCurrency = null;
        foreach (var rule in ItemRules)
        {
            if (rule.Channel != channel || FilterMasterAccessors.IsDisabledByMasterToggle(rule, config) ||
                !MatchesItem(rule, message))
            {
                continue;
            }
            ladder.Add(rule, rule.Setting(config));
            if (!rule.Setting(config) && HasOwnSwitch(rule))
            {
                shownCurrency = rule;
            }
        }
        var numberRules = RulesByNumber[message.Id].Where(rule => rule.When is null || rule.When(message)).ToList();
        foreach (var rule in numberRules.Where(rule => !FilterMasterAccessors.IsDisabledByMasterToggle(rule, config)))
        {
            ladder.Add(rule, rule.Setting(config));
        }

        var (step, decidingRule, _) = ladder.Resolve();
        return step switch
        {
            LadderResult.HideOn => Block(decidingRule),
            _ when shownCurrency is not null => Allow($"{shownCurrency.Name} (hide off)"),
            _ when channel is ChatType.LootNotice && message.ByOther => Allow("HideOthersObtain (hide off)"),
            LadderResult.ShowOn => Allow(decidingRule),
            LadderResult.ShowOff when config.ShowObtainedItems && message.Item != 0 &&
                                      decidingRule is "ShowGatheringCollectableObtains" => Allow("ShowObtainedItems"),
            LadderResult.ShowOff => Block(decidingRule),
            _ when AllShowOptionsOff(numberRules, config) => Block(numberRules[0].Name),
            _ when channel is ChatType.LootNotice && message.Item != 0 && numberRules.TrueForAll(rule => rule.IsHide) =>
                config.ShowObtainedItems ? Allow("ShowObtainedItems") : Block("ShowObtainedItems"),
            _ => default
        };
    }

    public static TomestoneInfo? TomestoneIn(GameMessage message, ChatType channel) =>
        channel is ChatType.LootNotice && message.Item != 0
            ? TidyChatPlugin.Tomestones.FirstOrDefault(t => t.ItemId == message.Item)
            : null;

    public static TomestoneInfo? TribalCurrencyIn(GameMessage message, ChatType channel) =>
        channel is ChatType.LootNotice && message.Item != 0
            ? TidyChatPlugin.TribalCurrencies.FirstOrDefault(t => t.ItemId == message.Item)
            : null;

    public static string[] OptionNames(GameMessage message, ChatType channel, string text)
    {
        if (TomestoneIn(message, channel) is not null)
        {
            return [];
        }
        if (TribalCurrencyIn(message, channel) is not null)
        {
            return [nameof(Configuration.HideObtainedTribalCurrency)];
        }

        var itemRules = ItemRules.Where(rule => rule.Channel == channel && MatchesItem(rule, message)).ToList();
        var numberRules = RulesByNumber[message.Id].Where(rule => rule.When is null || rule.When(message)).ToList();
        var alwaysShown = itemRules.Exists(HasOwnSwitch) || (channel is ChatType.LootNotice && message.ByOther);
        List<string> names = [.. itemRules.Concat(numberRules).Where(rule => rule.IsHide || !alwaysShown).Select(rule => rule.Name)];
        if (message.Id == 926)
        {
            names.Add(nameof(Configuration.BetterCommendationMessage));
        }
        if (message.Item != 0 && !alwaysShown &&
            (numberRules.Exists(rule => rule.Name is "ShowGatheringCollectableObtains") ||
             (channel is ChatType.LootNotice && numberRules.TrueForAll(rule => rule.IsHide))))
        {
            names.Add(nameof(Configuration.ShowObtainedItems));
        }
        if (channel is ChatType.LootRoll && message.Source is XivChatRelationKind.AllianceMember or XivChatRelationKind.OtherPlayer)
        {
            names.Add(nameof(Configuration.ShowOnlyPartyMemberRolls));
        }
        if (channel is ChatType.StandardEmote && message.Source is XivChatRelationKind.LocalPlayer)
        {
            names.Add(nameof(Configuration.ShowSelfUsedEmotes));
        }
        if (names.Count == 0 && !ChannelFilterPolicy.IsCombatLogChannel(channel))
        {
            var normalizedText = text.ToLower(CultureInfo.CurrentCulture);
            names.AddRange(WordRules.Where(rule => rule.Channel == channel && RuleMatcher.MatchesText(rule, normalizedText)).Select(rule => rule.Name));
        }
        return [.. names.Distinct(StringComparer.Ordinal)];
    }

    private static bool HasOwnSwitch(LocalizedFilterRule rule) =>
        rule.ObtainMarker is ObtainMarker.Gil or ObtainMarker.Mgp or ObtainMarker.Seal or ObtainMarker.Item or ObtainMarker.OccultCrescent;

    // an option under an unticked parent is skipped above, but its own untick still hides
    private static bool AllShowOptionsOff(List<LocalizedFilterRule> rules, Configuration config) =>
        rules.Exists(rule => !rule.IsHide) && rules.TrueForAll(rule => rule.IsHide || !rule.Setting(config));

    public static LadderResult DecideByWords(ChatType channel, string normalizedText, Configuration config, out string? decidingRule)
    {
        var ladder = new RuleLadder();
        foreach (var rule in WordRules)
        {
            if (rule.Channel == channel && !FilterMasterAccessors.IsDisabledByMasterToggle(rule, config) &&
                RuleMatcher.MatchesText(rule, normalizedText))
            {
                ladder.Add(rule, rule.Setting(config));
            }
        }
        (var step, decidingRule, _) = ladder.Resolve();
        return step;
    }

    private static bool MatchesItem(LocalizedFilterRule rule, GameMessage message)
    {
        if (rule.ExcludePlayerObtain && !message.ByOther)
        {
            return false;
        }

        var ownNumber = rule.LogMessageIds?.Contains(message.Id) == true &&
                        !LogMessageCatalog.SharedObtainTemplateIds.Contains(message.Id);
        return rule.ObtainMarker switch
        {
            ObtainMarker.Gil => ownNumber || message.Item == 1,
            ObtainMarker.Mgp => ownNumber || message.Item == 29,
            ObtainMarker.Seal => ownNumber || message.Item is 20 or 21 or 22,
            ObtainMarker.Item => message.Item == rule.ObtainMarkerItemId,
            ObtainMarker.Elemental => message.Item is >= 2 and <= 19,
            ObtainMarker.Clusters => message.Item is >= 14 and <= 19,
            ObtainMarker.OccultCrescent => GameItems.OccultCrescentCurrencies.Contains(message.Item),
            ObtainMarker.Materials => GameItems.Materials.Contains(message.Item),
            ObtainMarker.OtherPlayer => message is { ByOther: true, Item: not 0, Id: not (1231 or 5180) },
            _ => false
        };
    }

    private static LogMessageVerdict Allow(string? rule) => new(VerdictAction.Allow, VerdictSource.Rule, rule);

    private static LogMessageVerdict Block(string? rule) => new(VerdictAction.Block, VerdictSource.Rule, rule);
}
