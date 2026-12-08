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
public class ChannelSwitchTests
{
    private const uint GilEntrusted = 4578;
    private const string Line = "Gil earned from market sales has been entrusted to your retainer.";
    private static readonly GameMessage Game = new(GilEntrusted, [], XivChatRelationKind.None, XivChatRelationKind.None);

    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [GilEntrusted] = Line });
    }

    private static bool Hidden(Configuration config, string? before = null)
    {
        var pipeline = new ChatPipeline { Configuration = config };
        if (before is not null)
        {
            pipeline.HandleChat(new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(before)) }, before, before);
        }
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(Line)) };
        pipeline.HandleChat(message, Line, Line, Game);
        return message.IsHandled;
    }

    [Test]
    public void Id_rule_hides_only_while_the_channel_switch_is_on()
    {
        Assert.That(Hidden(new Configuration { FilterSystemMessages = true }), Is.True);
        Assert.That(Hidden(new Configuration { FilterSystemMessages = false }), Is.False);
    }

    [Test]
    public void Custom_id_block_still_hides_with_the_channel_switch_off()
    {
        Assert.That(Hidden(new Configuration
        {
            FilterSystemMessages = false,
            ShowMarketGilEntrustedToRetainer = true,
            Whitelist = [new() { FirstName = "#4578", AllowMessage = false }]
        }), Is.True);
    }

    [Test]
    public void Id_rule_still_hides_during_the_short_system_pause()
    {
        Assert.That(Hidden(new Configuration { FilterSystemMessages = true }, before: "Usage: /tidychat"), Is.True);
    }

    private static bool Silenced(Configuration config) =>
        new ChatPipeline { Configuration = config }.SilencesAtSource(Game, ChatType.System,
            NumberDecider.Decide(Game, ChatType.System, config));

    [Test]
    public void Hidden_lines_are_silenced_at_the_source_only_when_asked()
    {
        var hide = new Configuration { FilterSystemMessages = true };
        Assert.That(Silenced(hide), Is.False);
        hide.SilenceHiddenLines = true;
        Assert.That(Silenced(hide), Is.True);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, ShowMarketGilEntrustedToRetainer = true }), Is.False);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, FilterSystemMessages = false }), Is.False);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, EnableDebugMode = true }), Is.False);
    }

    [Test]
    public void Silencing_leaves_lines_to_a_text_allow_filter_on_their_channel()
    {
        var config = new Configuration
        {
            SilenceHiddenLines = true,
            Whitelist = [new() { FirstName = "Alphinaud", AllowMessage = true }]
        };
        Assert.That(Silenced(config), Is.False);
        config.Whitelist[0].WhitelistedChannels = (int)TidyChat.Utility.ChatFlags.Channels.PlayerChannels;
        Assert.That(Silenced(config), Is.True);
    }

    private static bool HiddenOnChat(Configuration config, string line)
    {
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(line)) };
        new ChatPipeline { Configuration = config }.HandleChat(message, line, line, Game);
        return message.IsHandled;
    }

    [Test]
    public void A_channel_that_is_off_keeps_lines_that_have_their_own_hide()
    {
        const string sale = "Gil earned from market sales has been entrusted to your retainer.";
        Assert.That(HiddenOnChat(new Configuration { FilterSystemMessages = true, ShowMarketGilEntrustedToRetainer = false }, sale), Is.True);
        Assert.That(HiddenOnChat(new Configuration { FilterSystemMessages = false, ShowMarketGilEntrustedToRetainer = false }, sale), Is.False);
    }

    [Test]
    public void Lines_about_an_allowed_player_beat_a_hide_by_number()
    {
        var config = new Configuration
        {
            FilterSystemMessages = true, TargetingWhitelistPlayer = true,
            Whitelist = [new() { FirstName = "Gil", MatchMode = PlayerNameMatchMode.ExactSender }]
        };
        Assert.That(Hidden(config), Is.False);
        config.TargetingWhitelistPlayer = false;
        Assert.That(Hidden(config), Is.True);
    }
}
