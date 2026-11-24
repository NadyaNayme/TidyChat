using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class LogMessageDeciderTests
{
    private const uint Commendation = 926;
    private const string CommendationText = "you have been commended.";

    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [Commendation] = CommendationText });
    }

    [Test]
    public void Id_custom_filter_block_beats_everything()
    {
        var config = new Configuration { Whitelist = [new() { FirstName = "#926", AllowMessage = false }] };

        Assert.That(LogMessageDecider.Decide(Commendation, 0, CommendationText, config),
            Is.EqualTo(new LogMessageVerdict(VerdictAction.Block, VerdictSource.CustomFilterId, "#926")));
    }

    [Test]
    public void Id_custom_filter_allow_beats_the_commendation_hide()
    {
        var config = new Configuration
        {
            BetterCommendationMessage = true,
            Whitelist = [new() { FirstName = "#926", AllowMessage = true }]
        };

        Assert.That(LogMessageDecider.Decide(Commendation, 0, CommendationText, config).Action,
            Is.EqualTo(VerdictAction.Allow));
    }

    [Test]
    public void Text_allow_filter_is_checked_before_text_block_filter()
    {
        var config = new Configuration
        {
            BetterCommendationMessage = true,
            Whitelist =
            [
                new() { FirstName = "commended", AllowMessage = false },
                new() { FirstName = "commended", AllowMessage = true }
            ]
        };

        Assert.That(LogMessageDecider.Decide(Commendation, 0, CommendationText, config),
            Is.EqualTo(new LogMessageVerdict(VerdictAction.Allow, VerdictSource.CustomFilterText, "commended")));
    }

    [Test]
    public void Text_block_filter_is_a_hard_block()
    {
        var config = new Configuration { Whitelist = [new() { FirstName = "commended", AllowMessage = false }] };

        var verdict = LogMessageDecider.Decide(Commendation, 1, CommendationText, config);

        Assert.That(verdict, Is.EqualTo(new LogMessageVerdict(VerdictAction.Block, VerdictSource.CustomFilterText,
            "commended")));
    }

    [Test]
    public void Built_in_block_with_parameters_waits_for_a_text_allow_filter_on_chat()
    {
        // #133: the hook text can differ from the printed line, so a text Allow filter gets to decide there
        var config = new Configuration
        {
            BetterCommendationMessage = true,
            Whitelist = [new() { FirstName = "something else", AllowMessage = true }]
        };

        var withParameters = LogMessageDecider.Decide(Commendation, 1, CommendationText, config);
        var withoutParameters = LogMessageDecider.Decide(Commendation, 0, CommendationText, config);

        Assert.That(withParameters, Is.EqualTo(new LogMessageVerdict(VerdictAction.Block, VerdictSource.Rule,
            nameof(Configuration.BetterCommendationMessage), Soft: true)));
        Assert.That(withoutParameters.Soft, Is.False);
    }

    [Test]
    public void Unformatted_line_without_rules_has_no_verdict()
    {
        Assert.That(LogMessageDecider.Decide(999_999, 0, null, new Configuration()),
            Is.EqualTo(new LogMessageVerdict(VerdictAction.None, VerdictSource.NoRules)));
    }
}
