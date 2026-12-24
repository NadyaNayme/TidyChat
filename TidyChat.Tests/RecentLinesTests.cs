using ChatTwo.Code;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
using TidyChat.Settings.UI;
using TidyChat.Utility;
namespace TidyChat.Tests;

[TestFixture]
public class RecentLinesTests
{
    private static GameMessage Message(uint id) => new(id, [], XivChatRelationKind.None, XivChatRelationKind.None);

    private static void Print(ChatPipeline pipeline, XivChatType channel, string text, GameMessage? game)
    {
        var message = new FakeChatMessage { LogKind = channel, Message = new SeString(new TextPayload(text)) };
        pipeline.HandleChat(message, text, text, game);
    }

    [Test]
    public void Player_chat_and_lines_without_a_number_are_never_kept()
    {
        var pipeline = new ChatPipeline { Configuration = new Configuration() };
        foreach (var channel in Enum.GetValues<XivChatType>())
        {
            Print(pipeline, channel, "a private line", null);
            if (LogMessageHelper.IsPlayerAuthoredChannel(ChatPipeline.FromDalamud(channel)))
            {
                Print(pipeline, channel, "a private line", Message(97));
            }
        }

        Assert.That(pipeline.Recent.Newest, Is.Empty);
    }

    [Test]
    public void Repeats_share_a_row_and_old_kinds_drop_off()
    {
        var recent = new RecentLines();
        recent.Add(Message(1), ChatType.System, "", "first");
        recent.Add(Message(2), ChatType.System, "", "second");
        recent.Add(Message(1), ChatType.System, "", "first again");
        Assert.That(recent.Newest.Select(line => (line.Text, line.Count)), Is.EqualTo(new[] { ("first again", 2), ("second", 1) }));

        for (uint id = 100; id < 200; id++)
        {
            recent.Add(Message(id), ChatType.System, "", "line");
        }
        Assert.That(recent.Newest, Has.Count.EqualTo(50));
        Assert.That(recent.Newest[0].Game.Id, Is.EqualTo(199));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void The_filter_button_shows_or_hides_the_line_and_undoes_itself(bool show)
    {
        var pipeline = new ChatPipeline { Configuration = new Configuration { ShowChatOnlyMessages = false } };
        Print(pipeline, XivChatType.SystemMessage, "Some line", Message(4_000_000));
        var line = pipeline.Recent.Newest.Single();
        var before = pipeline.HidesNow(line);
        Assert.That(SettingsPages.OptionsFor(line), Is.Empty);

        ChatPreview.ToggleOwnFilter(pipeline.Configuration, line.Game.Id, show);
        Assert.That(pipeline.HidesNow(line), Is.EqualTo(!show));

        ChatPreview.ToggleOwnFilter(pipeline.Configuration, line.Game.Id, show);
        Assert.That(pipeline.HidesNow(line), Is.EqualTo(before));
        Assert.That(pipeline.Configuration.Whitelist, Is.Empty);
    }
}
