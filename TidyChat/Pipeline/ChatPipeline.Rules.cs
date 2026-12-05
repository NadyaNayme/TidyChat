using ChatTwo.Code;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using System.Text;
using System.Threading;
using TidyChat.Data;
using static TidyChat.TidyChatPlugin;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private static void TrackMatchedRule(List<string> matchedRules, string ruleName)
    {
        if (!matchedRules.Contains(ruleName))
        {
            matchedRules.Add(ruleName);
        }
    }

    private static List<string> LogMessageDebugRules(string? ruleName) =>
        string.IsNullOrEmpty(ruleName) ? ["LogMessage"] : [ruleName];

    private void FinishChatHandling(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, ref bool isHandled, List<string> rulesMatched,
        GameMessage? game = null)
    {
        if (!ChannelFilterOff(chatType))
        {
            ApplyFilterOverrides(message, chatType, normalizedText, ref isHandled, rulesMatched, game);
        }
        CheckChatHistory(message, chatType, ref isHandled, rulesMatched);
        var handledBeforeWhitelist = isHandled;
        ApplyWhitelist(message, chatType, rawTextValue, extractedTextValue, normalizedText, ref isHandled);
        if (handledBeforeWhitelist != isHandled)
        {
            TrackMatchedRule(rulesMatched, isHandled ? "CustomFilter (Block)" : "CustomFilter (Allow)");
        }
        if (chatType is ChatType.Echo)
        {
            isHandled = false;
            TrackMatchedRule(rulesMatched, EchoPassthroughRuleName);
        }

        if (Configuration.EnableDebugMode && !message.Message.TextValue.StartsWith("[TidyChat]", StringComparison.Ordinal))
        {
            var number = _logSync.NumberFor(rawTextValue, extractedTextValue, normalizedText);
            if (Configuration.DebugIncludeChannel || isHandled || number is not null)
            {
                message.Message = BuildDebugString(chatType, message.Message, rulesMatched, Configuration.DebugIncludeChannel, isHandled, number);
            }
            isHandled = false;
        }

        if (!isHandled)
        {
            TryApplyChatHighlight(message, chatType, rawTextValue, extractedTextValue, normalizedText);
        }

        if (isHandled)
        {
            Interlocked.Increment(ref _sessionBlockedMessages);
            LogBlockedChat(rulesMatched, message.Message.TextValue);
            message.PreventOriginal();
        }
    }

    private bool IsProtectedByActiveShowRule(ChatType chatType, string normalizedText, string displayText,
        out List<string> protectingRules)
    {
        protectingRules = [];
        if (CosmicExplorationFilterHelper.GetActiveCosmicRuleName(Configuration, normalizedText) is { } cosmicRule)
        {
            TrackMatchedRule(protectingRules, cosmicRule);
            return true;
        }

        if (MarketBoardSaleHelper.ShouldAllowImprovedMarketSale(Configuration, normalizedText, displayText))
        {
            TrackMatchedRule(protectingRules, nameof(Configuration.BetterMarketBoardSaleMessage));
            return true;
        }

        foreach (var rule in Rules.AllRules)
        {
            if (FilterMasterAccessors.IsDisabledByMasterToggle(rule, Configuration))
            {
                continue;
            }

            if (rule.ShouldBlock(Configuration))
            {
                continue;
            }
            if (!LogMessageCatalog.RuleAppliesOnChannel(rule, chatType, normalizedText))
            {
                continue;
            }
            if (RuleMatcher.MatchesText(rule, normalizedText, out _))
            {
                TrackMatchedRule(protectingRules, rule.Name);
            }
        }

        return protectingRules.Count > 0;
    }
    private bool ChannelFilterOff(ChatType chatType) => ChannelSwitchOff(chatType, SystemFilterActive);

    // the short pause after /? or a party join must not lift hides by number
    private bool ChannelSwitchOff(ChatType chatType, bool systemFilterOn) =>
        (chatType is ChatType.System or ChatType.RetainerSale && !systemFilterOn) ||
        (chatType is ChatType.Progress or ChatType.BattleSystem && !Configuration.FilterProgressSpam) ||
        (chatType is ChatType.LootRoll && !Configuration.FilterLootSpam) ||
        (chatType is ChatType.LootNotice && !Configuration.FilterObtainedSpam) ||
        (chatType is ChatType.Gathering or ChatType.GatheringSystem && !Configuration.FilterGatheringSpam) ||
        (chatType is ChatType.Crafting && !Configuration.FilterCraftingSpam);

    private bool EvaluateChannelRules(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, out List<string> rulesMatched)
    {
        var matchedRules = new List<string>();
        var rules = Rules.AllRules;

        var errorChannelOnlyHideRules = chatType is ChatType.Error;

        if (ChannelFilterOff(chatType))
        {
            rulesMatched = matchedRules;
            return false;
        }

        if (RuleLadder.ForcedShow(Configuration, chatType, null, normalizedText, message.Message.TextValue) is
            { } forced)
        {
            TrackMatchedRule(matchedRules, forced.Rule);
            rulesMatched = matchedRules;
            return false;
        }

        var ladder = new RuleLadder();
        List<string>? rulesSkipped = Configuration.EnableDebugMode ? [] : null;
        List<string>? rulesFailed = Configuration.EnableDebugMode ? [] : null;
        foreach (var rule in rules)
        {
            if (FilterMasterAccessors.IsDisabledByMasterToggle(rule, Configuration))
            {
                rulesSkipped?.Add(rule.Name);
                continue;
            }

            if (!rule.Setting(Configuration) && !rule.IsHide && rule.LogMessageIds is { Length: > 0 } &&
                LogMessageCatalog.IsLoaded &&
                LogMessageCatalog.RuleAppliesOnChannel(rule, chatType, normalizedText) &&
                RuleMatcher.MatchesText(rule, normalizedText, out _) &&
                !ObtainCurrencyHelper.ShouldDeferObtainRuleToGeneral(Configuration, rule, normalizedText) &&
                !LootFilterHelper.ShouldDeferSelfLootRollOrCastLotRule(normalizedText, rule) &&
                !LootFilterHelper.ShouldDeferGenericObtainShowRule(normalizedText, rule))
            {
                if (errorChannelOnlyHideRules)
                {
                    continue;
                }

                TrackMatchedRule(matchedRules, rule.Name);
                ladder.Add(rule, false);
                if (Configuration.EnableDebugMode)
                {
                    Log.Verbose($"BLOCKING CHECK: {rule.Name} is off for this LogMessage line");
                }
                continue;
            }

            if (!rule.Setting(Configuration) && !(chatType is ChatType.LootNotice && !rule.IsHide))
            {
                if (Configuration.EnableDebugMode)
                {
                    Log.Verbose($"SKIPPING CHECK: {rule.Name} is inactive");
                }
                rulesSkipped?.Add(rule.Name);
                continue;
            }
            if (!LogMessageCatalog.RuleAppliesOnChannel(rule, chatType, normalizedText))
            {
                if (Configuration.EnableDebugMode)
                {
                    Log.Verbose($"SKIPPING CHECK: Message was sent to {chatType} but the rule's filter is for {rule.Channel}");
                }
                rulesSkipped?.Add(rule.Name);
                continue;
            }

            if (RuleMatcher.MatchesText(rule, normalizedText, out _))
            {
                if (ObtainCurrencyHelper.ShouldDeferObtainRuleToGeneral(Configuration, rule, normalizedText))
                {
                    rulesFailed?.Add(rule.Name);
                    continue;
                }

                if (LootFilterHelper.ShouldDeferSelfLootRollOrCastLotRule(normalizedText, rule) ||
                    LootFilterHelper.ShouldDeferGenericObtainShowRule(normalizedText, rule))
                {
                    rulesFailed?.Add(rule.Name);
                    continue;
                }

                TrackMatchedRule(matchedRules, rule.Name);
                // errors are only hidden by a hide option that is on
                if (!errorChannelOnlyHideRules || rule.IsHide)
                {
                    ladder.Add(rule, rule.Setting(Configuration));
                }
            }
            else if (!matchedRules.Contains(rule.Name))
            {
                rulesFailed?.Add(rule.Name);
            }
        }

        var step = ladder.Resolve().Result;
        var hidden = step switch
        {
            LadderResult.HideOn or LadderResult.ShowOff => true,
            LadderResult.ShowOn => false,
            _ => RuleLadder.HiddenByDefault(chatType)
        };

        if (step is not LadderResult.HideOn && chatType is ChatType.LootNotice &&
            ObtainCurrencyHelper.ShouldAllowLootNoticeObtain(Configuration, normalizedText, Tomestones,
                Configuration.HideTomestoneById, TribalCurrencies, Configuration.HideTribalCurrencyById))
        {
            hidden = false;
            if (Configuration.EnableDebugMode)
            {
                var allowRule = ObtainCurrencyHelper.GetAllowBecauseHideOffRuleName(Configuration, normalizedText) ??
                                "ObtainCurrency";
                TrackMatchedRule(matchedRules, $"{allowRule} (hide off)");
            }
        }

        if (hidden &&
            PluginChatPassthroughHelper.ShouldAllow(chatType, message.SourceKind, message.TargetKind,
                message.Sender.TextValue, normalizedText, Configuration.PlayerName, PartyNames(),
                _logSync.PrintedByGame(rawTextValue, extractedTextValue, normalizedText) ||
                // quest hints and lottery lines have no game message either, but their options must still hide them
                rules.Any(rule => rule.LogMessageIds is not { Length: > 0 } && rule.Channel == chatType &&
                                  rule.ShouldBlock(Configuration) && RuleMatcher.MatchesText(rule, normalizedText, out _))))
        {
            hidden = false;
            TrackMatchedRule(matchedRules, PluginChatPassthroughHelper.PassthroughRuleName);
        }

        var isHandled = hidden;

        if (Configuration.EnableDebugMode && matchedRules.Count > 0)
        {
            Log.Debug($"{matchedRules.Count} Rules Matched: {string.Join(", ", matchedRules)}");
            if (rulesSkipped!.Count > 0)
            {
                Log.Debug($"{rulesSkipped.Count} Rules Skipped: {string.Join(", ", rulesSkipped)}");
            }
            if (rulesFailed!.Count > 0)
            {
                Log.Debug($"{rulesFailed.Count} Rules Failed: {string.Join(", ", rulesFailed)}");
            }
        }

        if (Configuration.EnableDebugMode && !isHandled)
        {
            Log.Debug($"ALLOWED: {message.Message}");
        }

        rulesMatched = matchedRules;
        return isHandled;
    }

    private void ApplyFilterOverrides(IHandleableChatMessage message, ChatType chatType, string normalizedText,
        ref bool isHandled, List<string> rulesMatched, GameMessage? game)
    {
        if (ByNumber)
        {
            // custom emotes have no message behind them, only the name
            var isMine = game is { } emote
                ? emote.Source is XivChatRelationKind.LocalPlayer
                : Configuration.PlayerName.Length > 0 &&
                  string.Equals(message.Sender.TextValue, Configuration.PlayerName, StringComparison.Ordinal);
            if (chatType is ChatType.StandardEmote or ChatType.CustomEmote && isMine)
            {
                isHandled = !Configuration.ShowSelfUsedEmotes;
            }
            if (chatType is ChatType.LootRoll && Configuration.ShowOnlyPartyMemberRolls &&
                game?.Source is XivChatRelationKind.AllianceMember or XivChatRelationKind.OtherPlayer)
            {
                isHandled = true;
            }
            return;
        }

        if (chatType is ChatType.System or ChatType.RetainerSale &&
            MarketBoardSaleHelper.ShouldBlockGilEntrusted(Configuration, normalizedText))
        {
            TrackMatchedRule(rulesMatched, "MarketGilEntrusted");
            isHandled = true;
        }

        if (chatType is ChatType.CustomEmote &&
            string.Equals(message.Sender.TextValue, Configuration.PlayerName, StringComparison.Ordinal))
        {
            if (Configuration.EnableDebugMode)
            {
                Log.Information("Allowing custom emote used by player");
            }
            isHandled = false;
        }

        if (!Configuration.ShowSelfUsedEmotes &&
            chatType is ChatType.StandardEmote or ChatType.CustomEmote &&
            string.Equals(message.Sender.TextValue, Configuration.PlayerName, StringComparison.Ordinal))
        {
            TrackMatchedRule(rulesMatched, "HideSelfUsedEmotes");
            isHandled = true;
        }

        if (chatType is ChatType.LootRoll && !isHandled &&
            Configuration.ShowOthersLootRoll && Configuration.ShowOnlyPartyMemberRolls &&
            PartyNames() is { Count: > 0 } party)
        {
            if (!LogMessageCatalog.IsOwnLine(normalizedText) &&
                !LootFilterHelper.StartsWithPartyMember(normalizedText, party))
            {
                TrackMatchedRule(rulesMatched, "OnlyPartyMemberLootRolls");
                isHandled = true;
            }
        }

        if (chatType is ChatType.Gathering && isHandled && Configuration.ShowFishingFlavorText &&
            FishingFlavorMessages.Count > 0 && FishingFlavorMessages.Contains(normalizedText))
        {
            if (Configuration.EnableDebugMode)
            {
                Log.Debug($"ALLOWED (fishing flavor): {message.Message}");
            }
            isHandled = false;
        }

        if (ObtainCurrencyHelper.ShouldHideTomestone(normalizedText, Tomestones, Configuration.HideTomestoneById))
        {
            TrackMatchedRule(rulesMatched, "HideTomestone");
            isHandled = true;
        }

        if (chatType is ChatType.LootNotice &&
            ObtainCurrencyHelper.ShouldHideTribalCurrency(Configuration, normalizedText, TribalCurrencies,
                Configuration.HideTribalCurrencyById))
        {
            TrackMatchedRule(rulesMatched, "HideTribalCurrency");
            isHandled = true;
        }
    }
    private static bool ChannelCanBeFiltered(ChatType chatType)
    {
        if (RuleLadder.IsSpammyChannel(chatType))
        {
            return true;
        }
        return chatType switch
        {
            ChatType.Item or
                ChatType.Action or
                ChatType.Damage or
                ChatType.Miss or
                ChatType.Healing or
                ChatType.GainBuff or
                ChatType.GainDebuff or
                ChatType.LoseBuff or
                ChatType.LoseDebuff or
                ChatType.FreeCompanyAnnouncement or
                ChatType.MessageBook or
                ChatType.Error or
                ChatType.Say or
                ChatType.Shout or
                ChatType.Yell or
                ChatType.TellIncoming or
                ChatType.PvpTeam or
                ChatType.NoviceNetwork or
                ChatType.NoviceNetworkSystem or
                ChatType.FreeCompany or
                ChatType.PeriodicRecruitmentNotification or
                ChatType.Party or
                ChatType.CrossParty or
                ChatType.Alliance or
                ChatType.Linkshell1 or
                ChatType.Linkshell2 or
                ChatType.Linkshell3 or
                ChatType.Linkshell4 or
                ChatType.Linkshell5 or
                ChatType.Linkshell6 or
                ChatType.Linkshell7 or
                ChatType.Linkshell8 or
                ChatType.CrossLinkshell1 or
                ChatType.CrossLinkshell2 or
                ChatType.CrossLinkshell3 or
                ChatType.CrossLinkshell4 or
                ChatType.CrossLinkshell5 or
                ChatType.CrossLinkshell6 or
                ChatType.CrossLinkshell7 or
                ChatType.CrossLinkshell8 or
                ChatType.Orchestrion => true,
            _ => false
        };
    }

    private static SeString SmolMessage(SeString msg) =>
        MapText(msg, static i => i is >= 65 and <= 90 ? i + 32 : i);

    private static SeString DeblockMessage(SeString msg) =>
        MapText(msg, static i => i switch
        {
            >= 57457 and <= 57483 => i - 57392, // A-Z Blocks
            >= 57487 and <= 57496 => i - 57439, // Number Blocks
            >= 57521 and <= 57529 => i - 57472, // Hexagonal Numbers
            >= 57440 and <= 57449 => i - 57392, // Monospace Numbers
            _ => i
        });

    private static SeString MapText(SeString msg, Func<int, int> map)
    {
        SeStringBuilder stringBuilder = new();
        foreach (var payload in msg.Payloads)
        {
            if (payload.Type is not PayloadType.RawText)
            {
                stringBuilder.Add(payload);
            }
            else if (payload is TextPayload { Text: not null } textPayload)
            {
                var sb = new StringBuilder(textPayload.Text.Length);
                foreach (int i in textPayload.Text)
                {
                    sb.Append((char)map(i));
                }
                stringBuilder.AddText(sb.ToString());
            }
        }
        msg = stringBuilder.Build();
        msg.EncodeWithNullTerminator();
        return msg;
    }

    private static SeString BuildDebugString(ChatType chatType, SeString message, List<string> rulesMatched, bool debugIncludeChannel, bool isBlocked,
        uint? number = null)
    {
        SeStringBuilder stringBuilder = new();
        Better.AddTidyChatTag(stringBuilder);
        if (debugIncludeChannel)
        {
            Better.AddChannelTag(stringBuilder, chatType);
        }
        if (isBlocked)
        {
            Better.AddBlockedTag(stringBuilder);
        }
        else
        {
            Better.AddAllowedTag(stringBuilder);
        }

        List<string> tags = number is { } id ? [.. rulesMatched, $"#{id}"] : rulesMatched;
        if (tags.Count > 0)
        {
            Better.AddRuleTag(stringBuilder, tags);
        }
        stringBuilder.AddText(message.TextValue);
        return stringBuilder.BuiltString;
    }

    internal static void MigrateLegacyHighlightColors(IList<ChatHighlight> highlights)
    {
        foreach (var highlight in highlights)
        {
            if (highlight.UiForegroundColor != 0)
            {
                highlight.RgbaColor = ChatHighlightPresets.FromLegacyUiForeground(highlight.UiForegroundColor);
                highlight.UiForegroundColor = 0;
                continue;
            }

            if (highlight.RgbaColor == 0)
            {
                highlight.RgbaColor = ChatHighlightPresets.DefaultRgba;
            }
        }
    }

    private void TryApplyChatHighlight(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        if (!Configuration.EnableChatHighlights || Configuration.ChatHighlights.Count == 0)
        {
            return;
        }

        if (!ChatHighlightHelper.TryGetMatchingHighlight(Configuration.ChatHighlights, chatType, rawTextValue,
                extractedTextValue, normalizedText, out var highlight) ||
            highlight is null)
        {
            return;
        }

        message.Message = ChatHighlightHelper.ApplyForeground(message.Message, highlight.RgbaColor);
    }
}

internal static class PluginChatPassthroughHelper
{
    internal const string PassthroughRuleName = "Plugin passthrough";

    internal static bool ShouldAllow(
        ChatType chatType,
        XivChatRelationKind sourceKind,
        XivChatRelationKind targetKind,
        string senderText,
        string normalizedText,
        string? playerName,
        IEnumerable<string> partyMemberNames,
        bool printedByGame = true)
    {
        if (chatType is ChatType.StandardEmote or ChatType.CustomEmote)
        {
            return false;
        }

        if (sourceKind is not XivChatRelationKind.None || targetKind is not XivChatRelationKind.None)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(senderText))
        {
            if (!string.IsNullOrEmpty(playerName) &&
                string.Equals(senderText, playerName, StringComparison.Ordinal))
            {
                return false;
            }

            if (partyMemberNames.Any(name =>
                    string.Equals(senderText, name, StringComparison.Ordinal)))
            {
                return false;
            }

            return true;
        }

        return LogMessageCatalog.IsLoaded &&
               (!printedByGame || !LogMessageCatalog.MatchesAnySystemTemplate(normalizedText));
    }
}
