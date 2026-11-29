using Dalamud.Game;
using NUnit.Framework;
using ChatTwo.Code;
using TidyChat.Settings;

namespace TidyChat.Tests;

[TestFixture]
public class PartyMessageMatchingTests
{
    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [TestCase("you leave the party.")]
    [TestCase("you have left the party.")]
    [TestCase("raven reaver has left the party.")]
    public void Left_party_rule_matches_leave_and_left_variants(string text)
    {
        var rule = Rules.AllRules.First(r =>
            string.Equals(r.Name, "ShowLeftParty", StringComparison.Ordinal) &&
            r.RegexChecks?.Contains(ChatStrings.LeftPartyRegex) == true);

        Assert.That(RuleMatcher.MatchesText(rule, text, out _), Is.True);
    }
}

[TestFixture]
public class PartyMemberOfflineTests
{
    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [Test]
    public void Gone_offline_rule_is_its_own_party_setting_not_fc_logouts()
    {
        // #133: hiding FC logouts must not hide "x has gone offline." from party members
        var rule = Rules.AllRules.Single(r => r.LogMessageIds?.Contains(84u) == true);

        Assert.That(rule.Name, Is.EqualTo("ShowPartyMemberOffline"));
        Assert.That(rule.Channel, Is.EqualTo(ChatType.System));
        Assert.That(RuleMatcher.MatchesText(rule, "raven reaver has gone offline.", out _), Is.True);
    }

    [Test]
    public void Fc_logout_rule_only_covers_the_fc_channel()
    {
        var rules = Rules.AllRules.Where(r => r.Name == "ShowUserLogouts").ToArray();

        Assert.That(rules, Is.Not.Empty);
        Assert.That(rules.All(r => r.Channel == ChatType.FreeCompanyLoginLogout), Is.True);
    }
}
