using ChatTwo.Code;
using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class PartyLootFilterTests
{
    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [Test]
    public void Other_player_obtain_allowed_when_show_toggle_is_on()
    {
        var config = new Configuration { HideOthersObtain = false };
        var text = "tiziana obtains a grand champion's foil.";

        Assert.That(LootFilterHelper.ShouldShowOtherPlayerObtain(config, ChatType.LootNotice, text), Is.True);
    }

    [Test]
    public void Other_player_obtain_hidden_when_hide_toggle_is_on()
    {
        var config = new Configuration { HideOthersObtain = true };
        var text = "tiziana obtains a grand champion's foil.";

        Assert.That(LootFilterHelper.ShouldShowOtherPlayerObtain(config, ChatType.LootNotice, text), Is.False);
    }

    [Test]
    public void Gathering_obtain_is_not_treated_as_other_player_obtain()
    {
        var config = new Configuration { HideOthersObtain = false };
        var text = "ren s. obtains 21 wind crystals.";

        Assert.That(LootFilterHelper.ShouldShowOtherPlayerObtain(config, ChatType.Gathering, text), Is.False);
        Assert.That(LootFilterHelper.ShouldShowOtherPlayerObtain(config, ChatType.LootNotice, text), Is.True);
    }

    [Test]
    public void Self_loot_roll_rule_does_not_apply_to_other_player_lines()
    {
        var rule = Rules.AllRules.First(r =>
            string.Equals(r.Name, "ShowLootRoll", StringComparison.Ordinal) &&
            r.StringChecks?.Contains(ChatStrings.LootRoll) == true);
        var text = "tiziana rolls need on the arcadion orchestrion roll. 42";

        Assert.That(LootFilterHelper.ShouldDeferSelfLootRollOrCastLotRule(text, rule), Is.True);
        Assert.That(RuleMatcher.MatchesText(rule, text, out _), Is.False);
    }

    [Test]
    public void Other_player_loot_roll_allowed_when_show_others_roll_is_on()
    {
        var config = new Configuration { ShowOthersLootRoll = true };
        var text = "tiziana rolls need on the arcadion orchestrion roll. 42";

        Assert.That(LootFilterHelper.ShouldShowOtherPlayerLootRoll(config, 1231, text), Is.True);
    }

    [Test]
    public void Generic_obtain_show_rule_defers_for_other_player_obtain()
    {
        var rule = Rules.AllRules.First(r =>
            string.Equals(r.Name, "ShowObtainedItems", StringComparison.Ordinal) &&
            r.StringChecks?.Contains(ChatStrings.ObtainedSingleItem) == true);
        var text = "tiziana obtains a grand champion's foil.";

        Assert.That(LootFilterHelper.ShouldDeferGenericObtainShowRule(text, rule), Is.True);
    }

    [TestCase("erin foo rolls greed on the cuirass. 59!")]
    [TestCase("erin f. rolls greed on the cuirass. 59!")]
    [TestCase("e. foo rolls greed on the cuirass. 59!")]
    [TestCase("e. f. casts her lot for the cuirass.")]
    [TestCase("e. f.jenova casts her lot for the cuirass.")]
    public void Party_member_matches_in_every_name_display_style(string text) =>
        Assert.That(LootFilterHelper.StartsWithPartyMember(text, ["Erin Foo"]), Is.True);

    [Test]
    public void Non_member_with_other_initials_is_not_a_party_member() =>
        Assert.That(LootFilterHelper.StartsWithPartyMember("y. w.leviathan casts his lot for the cuirass.", ["Erin Foo"]),
            Is.False);
}
