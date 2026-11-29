using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Data;
namespace TidyChat.Tests;

// sample lines are built from the LogMessage templates (1231, 5180, 94, 743) in each client language
[TestFixture]
[NonParallelizable]
public class LocalizedGameTextTests
{
    private ClientLanguage _language;

    [SetUp]
    public void SetUp() => _language = L10N.Language;

    [TearDown]
    public void TearDown() => L10N.Language = _language;

    [TestCase(ClientLanguage.German, "kage okeya würfelt mit „gier“ eine 59 auf einen hut.", true)]
    [TestCase(ClientLanguage.German, "kage okeya würfelt mit „bedarf“ eine 7 auf einen hut.", true)]
    [TestCase(ClientLanguage.German, "du würfelst mit „gier“ eine 59 auf einen hut.", false)]
    [TestCase(ClientLanguage.French, "kage okeya jette les dés (cupidité) pour le chapeau. 59 !", true)]
    [TestCase(ClientLanguage.French, "kage okeya jette les dés (besoin) pour le chapeau. 7 !", true)]
    [TestCase(ClientLanguage.French, "vous jetez les dés (besoin) pour le chapeau. 7 !", false)]
    public void Others_need_or_greed_roll(ClientLanguage language, string line, bool matches)
    {
        L10N.Language = language;
        Assert.That(L10N.Get(ChatStrings.OthersRollNeedOrGreed).IsMatch(line), Is.EqualTo(matches));
    }

    [TestCase(ClientLanguage.German, "kage okeya würfelt um einen hut.", true)]
    [TestCase(ClientLanguage.German, "du würfelst um einen hut.", false)]
    [TestCase(ClientLanguage.French, "kage okeya lance ses dés pour l'anneau.", true)]
    [TestCase(ClientLanguage.French, "vous lancez vos dés pour l'anneau.", false)]
    public void Others_cast_lot(ClientLanguage language, string line, bool matches)
    {
        L10N.Language = language;
        Assert.That(L10N.Get(ChatStrings.OthersCastLot).IsMatch(line), Is.EqualTo(matches));
    }

    [TestCase(ClientLanguage.German, "derzeit suchen 12 gruppen nach mitspielern (davon passen 3 zu den von dir eingestellten suchkriterien).")]
    [TestCase(ClientLanguage.French, "12 équipes recrutent actuellement, dont 3 correspondant à vos critères de recherche.")]
    [TestCase(ClientLanguage.Japanese, "現在パーティ募集は12件、うち詳細検索の条件に見合った募集が3件あります。")]
    public void Recruitment_search_results(ClientLanguage language, string line)
    {
        L10N.Language = language;
        Assert.That(TextMatchHelper.MatchesAllTokens(line, ChatStrings.DutyFinderRecruitment), Is.True);
    }

    [TestCase(ClientLanguage.German, "der hut ist nun an dich gebunden und kann nicht mehr weitergegeben werden.")]
    [TestCase(ClientLanguage.French, "le chapeau est maintenant lié à vous.")]
    [TestCase(ClientLanguage.Japanese, "帽子がbind属性になった。")]
    public void Item_bound_to_you(ClientLanguage language, string line)
    {
        L10N.Language = language;
        Assert.That(TextMatchHelper.MatchesAllTokens(line, ChatStrings.ItemBoundToYou), Is.True);
    }

    [TestCase(ClientLanguage.English, "you roll greed on the hat. 59!", true)]
    [TestCase(ClientLanguage.German, "du würfelst mit „gier“ eine 59 auf einen hut.", true)]
    [TestCase(ClientLanguage.French, "vous jetez les dés (cupidité) pour le chapeau. 59 !", true)]
    [TestCase(ClientLanguage.German, "kage okeya würfelt mit „gier“ eine 59 auf einen hut.", false)]
    public void Own_line_is_recognised_per_client_language(ClientLanguage language, string line, bool own)
    {
        L10N.Language = language;
        Assert.That(LogMessageCatalog.IsOwnLine(line), Is.EqualTo(own));
        var selfRollRule = Rules.AllRules.First(r => r.Name == "ShowLootRoll");
        Assert.That(LootFilterHelper.ShouldDeferSelfLootRollOrCastLotRule(line, selfRollRule), Is.EqualTo(!own));
    }
}
