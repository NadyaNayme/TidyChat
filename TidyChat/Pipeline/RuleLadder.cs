namespace TidyChat.Pipeline;

internal enum LadderResult
{
    None,
    HideOn,
    ShowOn,
    ShowOff
}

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
