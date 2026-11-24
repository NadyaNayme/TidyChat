namespace TidyChat.Pipeline;

internal enum LadderResult
{
    None,
    HideOn,
    ShowOn,
    ShowOff
}

// one precedence for the hook and the chat path: an active hide beats an active show, which beats a show that is off
internal struct RuleLadder
{
    private (string Rule, string? Detail)? _hideOn;
    private (string Rule, string? Detail)? _showOn;
    private (string Rule, string? Detail)? _showOff;

    public void Add(LocalizedFilterRule rule, bool settingOn, string? detail = null)
    {
        if (rule.IsHide)
        {
            if (settingOn)
            {
                _hideOn ??= (rule.Name, detail);
            }
        }
        else if (settingOn)
        {
            _showOn ??= (rule.Name, detail);
        }
        else
        {
            _showOff ??= (rule.Name, detail);
        }
    }

    public readonly (LadderResult Result, string? Rule, string? Detail) Resolve() =>
        _hideOn is { } hide ? (LadderResult.HideOn, hide.Rule, hide.Detail) :
        _showOn is { } show ? (LadderResult.ShowOn, show.Rule, show.Detail) :
        _showOff is { } off ? (LadderResult.ShowOff, off.Rule, off.Detail) :
        (LadderResult.None, null, null);

    // features that keep a line visible whatever the rules say; both paths check these before any rule
    public static (string Rule, string? Detail)? ForcedShow(Configuration config, ChatType? channel,
        uint? logMessageId, string normalizedText, string? displayText = null)
    {
        if (CosmicExplorationFilterHelper.GetActiveCosmicRuleName(config, normalizedText) is { } cosmicRule)
        {
            return (cosmicRule, null);
        }

        if (logMessageId is { } id
                ? CosmicExplorationFilterHelper.IsGpRecoveryLogMessageAllowed(config, id, normalizedText)
                : CosmicExplorationFilterHelper.IsGpRecoveryAllowed(config, normalizedText))
        {
            return ("ShowStellarGpRecovery", null);
        }

        if (LootFilterHelper.ShouldShowOtherPlayerObtain(config, channel, normalizedText))
        {
            return ("HideOthersObtain", "other-player obtain (show on)");
        }

        if (MarketBoardSaleHelper.ShouldAllowImprovedMarketSale(config, normalizedText, displayText ?? normalizedText))
        {
            return (nameof(Configuration.BetterMarketBoardSaleMessage), null);
        }

        if (config.BetterSayReminder && channel is ChatType.System && Better.IsQuestSayReminder(normalizedText))
        {
            return (nameof(Configuration.BetterSayReminder), null);
        }

        // the chat path has no ID, so a loot-roll line stands in for the roll and lot IDs
        if (logMessageId is not null || channel is ChatType.LootRoll)
        {
            if (LootFilterHelper.ShouldShowOtherPlayerLootRoll(config, logMessageId ?? 1231, normalizedText))
            {
                return ("ShowOthersLootRoll", null);
            }

            if (LootFilterHelper.ShouldShowOtherPlayerCastLot(config, logMessageId ?? 5180, normalizedText))
            {
                return ("ShowOthersCastLot", null);
            }
        }

        return null;
    }

    // errors stay visible and obtained items show unless a rule hides them
    public static bool HiddenByDefault(ChatType chatType) =>
        chatType is not (ChatType.Error or ChatType.LootNotice) && IsSpammyChannel(chatType);

    public static bool IsSpammyChannel(ChatType chatType) => chatType switch
    {
        ChatType.System or
            ChatType.RetainerSale or
            ChatType.StandardEmote or
            ChatType.CustomEmote or
            ChatType.Crafting or
            ChatType.Gathering or
            ChatType.GatheringSystem or
            ChatType.LootNotice or
            ChatType.LootRoll or
            ChatType.Progress or
            ChatType.FreeCompanyLoginLogout or
            ChatType.GlamourNotifications or
            ChatType.BattleSystem => true,
        _ => false
    };
}
