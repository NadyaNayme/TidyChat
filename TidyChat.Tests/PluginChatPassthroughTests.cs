using ChatTwo.Code;
using Dalamud.Game;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using NUnit.Framework;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class PluginChatPassthroughTests
{
    [SetUp]
    public void SetUp() =>
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string>
        {
            [401] = "Asking price updated.",
            [402] = "You entrusted {IntegerParameter(1)} type of item to your retainer.",
            [646] = "You mount .",
            [720] = "You obtain a {item}.",
            [1603] = " objective fulfilled!",
            [4578] = "Gil earned from market sales has been entrusted to your retainer.",
            [9331] = "You sense the presence of a powerful mark..."
        }, logKind: (byte)ChatType.System);

    [Test]
    public void Allows_which_mount_style_lines_with_empty_sender()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "no mount is currently active.",
            "Player Name",
            []), Is.True);
    }

    [Test]
    public void Allows_which_mount_header_after_replace_name_despite_action_template()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string>
        {
            [646] = "You mount .",
            [1603] = " objective fulfilled!",
        }, logKind: (byte)ChatType.Action);

        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "you's mount: construct vi-s core",
            "Player Name",
            []), Is.True);
    }

    [Test]
    public void Allows_which_mount_detail_lines_with_empty_sender()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "has actions: no",
            "Player Name",
            []), Is.True);
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "number of seats: 1",
            "Player Name",
            []), Is.True);
    }

    [Test]
    public void Allows_sonar_style_lines_with_plugin_sender_name()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            "Sonar",
            "rank s: odin outer la noscea ( 20 , 20 ) balmung",
            "Player Name",
            []), Is.True);
    }

    [Test]
    public void Blocks_catalog_system_lines_with_empty_sender()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "\"gulal generosity\" objective fulfilled!",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Blocks_market_board_system_lines_with_empty_sender()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "asking price updated.",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Blocks_retainer_entrust_lines_with_empty_sender()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            string.Empty,
            "you entrusted 1 type of item to your retainer.",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Blocks_game_chat_with_packed_relation_kinds()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.LocalPlayer,
            XivChatRelationKind.None,
            string.Empty,
            "no mount is currently active.",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Blocks_party_member_sourced_game_chat()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.PartyMember,
            XivChatRelationKind.LocalPlayer,
            string.Empty,
            "no mount is currently active.",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Does_not_treat_player_sender_as_plugin_output()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.System,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            "Player Name",
            "no mount is currently active.",
            "Player Name",
            []), Is.False);
    }

    [Test]
    public void Does_not_passthrough_emote_channels()
    {
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.StandardEmote,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            "Other Player",
            "other player waves at you.",
            "Player Name",
            []), Is.False);
        Assert.That(PluginChatPassthroughHelper.ShouldAllow(
            ChatType.CustomEmote,
            XivChatRelationKind.None,
            XivChatRelationKind.None,
            "Other Player",
            "other player does a thing.",
            "Player Name",
            []), Is.False);
    }

    [TestCase("Dalamud 15.0.4.2 loaded. 34 plugin(s) loaded.", XivChatType.SystemMessage)]
    [TestCase("    》 Tidy Chat v3.2.0.0 loaded.", XivChatType.RetainerSale)]
    [TestCase("The following plugins were updated:", XivChatType.SystemMessage)]
    public void Only_a_game_message_behind_the_line_hides_it(string line, XivChatType channel)
    {
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [52] = "Following .", [7922] = "“” loaded." },
            logKind: (byte)ChatType.System);

        Assert.That(Hidden(null), Is.False);
        Assert.That(Hidden(52), Is.EqualTo(line.StartsWith("The following", StringComparison.Ordinal)));
        Assert.That(Hidden(7922), Is.EqualTo(line.EndsWith("loaded.", StringComparison.Ordinal)));

        bool Hidden(uint? gameMessage)
        {
            var pipeline = new ChatPipeline { Configuration = new Configuration(), PartyNames = static () => [] };
            if (gameMessage is { } id)
            {
                pipeline.RememberLogMessageVerdict(id, null, default);
            }
            var message = new FakeChatMessage { LogKind = channel, Message = new SeString(new TextPayload(line)) };
            pipeline.HandleChat(message, line, line);
            return message.IsHandled;
        }
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Options_for_lines_without_a_game_message_still_hide_them(bool show)
    {
        const string line = "You have submitted a lottery entry for plot 12, ward 3, Mist.";
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [52] = " for ." }, logKind: (byte)ChatType.System);
        var pipeline = new ChatPipeline
        {
            Configuration = new Configuration { ShowHousingLotteryMessage = show }, PartyNames = static () => []
        };
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(line)) };
        pipeline.HandleChat(message, line, line);

        Assert.That(message.IsHandled, Is.EqualTo(!show));
    }
}
