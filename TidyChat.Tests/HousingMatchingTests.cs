using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Localization.Data;
namespace TidyChat.Tests;

[TestFixture]
public class HousingMatchingTests
{
    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [Test]
    public void Housing_lottery_rule_matches_entry_and_estate_reminder()
    {
        var lottery = FindRuleByRegex("ShowHousingLotteryMessage", ChatStrings.HousingLotteryMessageRegex);

        Assert.That(
            RuleMatcher.MatchesText(lottery,
                "you have submitted a lottery entry for plot 1, ward 8, the lavender beds. your lottery number is 29."),
            Is.True);
        Assert.That(
            RuleMatcher.MatchesText(lottery,
                "the status of your lottery entry can be confirmed at any time via the estate tab of the timers interface located under duty in the main menu."),
            Is.True);
    }

    [Test]
    public void Housing_lottery_rule_does_not_match_ward_entry_line()
    {
        var lottery = FindRuleByRegex("ShowHousingLotteryMessage", ChatStrings.HousingLotteryMessageRegex);

        Assert.That(
            RuleMatcher.MatchesText(lottery, "the lavender beds, ward 8"),
            Is.False);
    }

    private static LocalizedFilterRule FindRuleByRegex(string name, LocalizedRegex regexCheck) =>
        Rules.AllRules.First(rule =>
            string.Equals(rule.Name, name, StringComparison.Ordinal) &&
            rule.RegexChecks?.Contains(regexCheck) == true);
}
