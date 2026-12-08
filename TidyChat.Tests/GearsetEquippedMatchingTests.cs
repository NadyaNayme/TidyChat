using Dalamud.Game;
using NUnit.Framework;

namespace TidyChat.Tests;

[TestFixture]
public class GearsetEquippedMatchingTests
{
    private const string RelicQuestReceive =
        "in order to receive the quest \"celestial radiance,\" you must be equipped with a relic weapon animus. paladins must be equipped with both curtana and the holy shield.";

    private const string RelicQuestAdvance =
        "in order to advance the quest \"star light, star bright,\" you must be equipped with a relic weapon animus. paladins must be equipped with both curtana and the holy shield.";

    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [Test]
    public void Quest_equipment_requirement_rule_matches_relic_quest_lines()
    {
        var rule = Rules.AllRules.First(rule =>
            string.Equals(rule.Name, "ShowQuestEquipmentRequirement", StringComparison.Ordinal));

        Assert.That(RuleMatcher.MatchesText(rule, RelicQuestReceive), Is.True);
        Assert.That(RuleMatcher.MatchesText(rule, RelicQuestAdvance), Is.True);
        Assert.That(
            RuleMatcher.MatchesText(rule, "\"red mage\" equipped."),
            Is.False);
    }
}
