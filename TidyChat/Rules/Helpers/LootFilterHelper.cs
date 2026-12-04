using TidyChat.Data;
namespace TidyChat;

internal static class LootFilterHelper
{
    public static bool ShouldShowOtherPlayerObtain(Configuration configuration, ChatType? chatType,
        string normalizedText) =>
        chatType is ChatType.LootRoll or ChatType.LootNotice &&
        !configuration.HideOthersObtain &&
        !ObtainCurrencyHelper.IsGatheringObtainFailureLine(normalizedText) &&
        !IsHiddenByElementalObtainRule(configuration, normalizedText) &&
        LogMessageCatalog.MatchesOtherPlayerObtain(normalizedText);

    // showing other players' loot must not bring back hidden shards
    private static bool IsHiddenByElementalObtainRule(Configuration configuration, string normalizedText) =>
        configuration.HideObtainedShards &&
        ItemMarkerCatalog.MatchesAny(ItemMarkerCatalog.Items.ElementalAll, normalizedText);

    public static bool ShouldShowOtherPlayerLootRoll(Configuration configuration, uint logMessageId,
        string normalizedText) =>
        configuration.ShowOthersLootRoll && logMessageId == 1231 &&
        L10N.Get(ChatStrings.OthersRollNeedOrGreed).IsMatch(normalizedText);

    public static bool ShouldShowOtherPlayerCastLot(Configuration configuration, uint logMessageId,
        string normalizedText) =>
        configuration.ShowOthersCastLot && logMessageId == 5180 &&
        L10N.Get(ChatStrings.OthersCastLot).IsMatch(normalizedText);

    // chat can shorten names ("Erin F.", "E. Foo") and adds the home world without a space
    public static bool StartsWithPartyMember(string normalizedText, IEnumerable<string> partyNames) =>
        partyNames.Any(name => NameForms(name.ToLower(CultureInfo.InvariantCulture))
            .Any(form => normalizedText.StartsWith(form, StringComparison.Ordinal)));

    private static IEnumerable<string> NameForms(string name)
    {
        yield return name;
        if (name.Split(' ') is [{ Length: > 0 } first, { Length: > 0 } last])
        {
            yield return $"{first} {last[0]}.";
            yield return $"{first[0]}. {last}";
            yield return $"{first[0]}. {last[0]}.";
        }
    }

    public static bool ShouldDeferSelfLootRollOrCastLotRule(string normalizedText, LocalizedFilterRule rule) =>
        rule.Name is "ShowLootRoll" or "ShowCastLot" &&
        normalizedText.Length > 0 &&
        !LogMessageCatalog.IsOwnLine(normalizedText);

    public static bool ShouldDeferGenericObtainShowRule(string normalizedText, LocalizedFilterRule rule) =>
        ObtainCurrencyHelper.IsGenericObtainShowRule(rule) &&
        LogMessageCatalog.MatchesOtherPlayerObtain(normalizedText);
}
