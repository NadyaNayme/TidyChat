using ChatTwo.Code;
using Dalamud.Game.Text;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class CommendationSummaryTests
{
    private static bool Hidden(uint id, Configuration configuration) =>
        NumberDecider.Decide(new GameMessage(id, [], XivChatRelationKind.None, XivChatRelationKind.None), ChatType.System, configuration)
            is { Action: VerdictAction.Block, Rule: nameof(Configuration.BetterCommendationMessage) };

    [Test]
    public void Improved_commendations_hide_the_per_commendation_line_even_when_shown()
    {
        // otherwise the summary prints next to every original line
        var configuration = new Configuration { BetterCommendationMessage = true, ShowCommendations = true };

        Assert.That(Hidden(926, configuration), Is.True);
    }

    [Test]
    public void Commendation_line_is_left_to_rules_when_summary_is_off()
    {
        var configuration = new Configuration { BetterCommendationMessage = false, ShowCommendations = true };

        Assert.That(Hidden(926, configuration), Is.False);
    }

    [Test]
    public void Other_log_messages_are_unaffected()
    {
        var configuration = new Configuration { BetterCommendationMessage = true };

        Assert.That(Hidden(925, configuration), Is.False);
    }
}
