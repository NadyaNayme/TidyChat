using ChatTwo.Code;
using Dalamud.Game.Text;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class SharedNumberTests
{
    private static VerdictAction Decide(uint id, XivChatRelationKind source, ChatType channel, Configuration configuration) =>
        NumberDecider.Decide(new GameMessage(id, [18, 26, 0], source, XivChatRelationKind.None), channel, configuration).Action;

    [TestCase(XivChatRelationKind.LocalPlayer, VerdictAction.Allow)]
    [TestCase(XivChatRelationKind.OtherPlayer, VerdictAction.Block)]
    [TestCase(XivChatRelationKind.PartyMember, VerdictAction.Block)]
    public void Level_up_line_follows_who_levelled(XivChatRelationKind source, VerdictAction expected)
    {
        var configuration = new Configuration { ShowLevelUps = true, ShowOtherLevelUps = false };

        Assert.That(Decide(590, source, ChatType.Progress, configuration), Is.EqualTo(expected));
    }

    [Test]
    public void Other_level_ups_show_when_ticked()
    {
        var configuration = new Configuration { ShowLevelUps = false, ShowOtherLevelUps = true };

        Assert.Multiple(() =>
        {
            Assert.That(Decide(590, XivChatRelationKind.OtherPlayer, ChatType.Progress, configuration), Is.EqualTo(VerdictAction.Allow));
            Assert.That(Decide(590, XivChatRelationKind.LocalPlayer, ChatType.Progress, configuration), Is.EqualTo(VerdictAction.Block));
        });
    }

    [TestCase(97u)]
    [TestCase(98u)]
    public void Both_online_status_lines_follow_the_option(uint id)
    {
        Assert.Multiple(() =>
        {
            Assert.That(Decide(id, XivChatRelationKind.None, ChatType.System, new Configuration { ShowOnlineStatus = false }),
                Is.EqualTo(VerdictAction.Block));
            Assert.That(Decide(id, XivChatRelationKind.None, ChatType.System, new Configuration { ShowOnlineStatus = true }),
                Is.EqualTo(VerdictAction.Allow));
        });
    }
}
