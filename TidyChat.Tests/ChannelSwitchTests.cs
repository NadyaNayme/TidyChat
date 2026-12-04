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
    private const uint ChangesSaved = 801;
    private const string Line = "Changes saved.";

    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [ChangesSaved] = Line });
    }

    private static bool Hidden(Configuration config, string? before = null)
    {
        var pipeline = new ChatPipeline { Configuration = config, PartyNames = static () => [] };
        if (before is not null)
        {
            pipeline.HandleChat(new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(before)) }, before, before);
        }
        pipeline.RememberLogMessageVerdict(ChangesSaved, Line, LogMessageDecider.Decide(ChangesSaved, 0, Line, config));
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(Line)) };
        pipeline.HandleChat(message, Line, Line);
        return message.IsHandled;
    }

    [Test]
    public void Id_rule_hides_only_while_the_channel_switch_is_on()
    {
        Assert.That(Hidden(new Configuration { FilterSystemMessages = true, ShowConfigChangeMessages = false }), Is.True);
        Assert.That(Hidden(new Configuration { FilterSystemMessages = false, ShowConfigChangeMessages = false }), Is.False);
    }

    [Test]
    public void Custom_id_block_still_hides_with_the_channel_switch_off()
    {
        Assert.That(Hidden(new Configuration
        {
            FilterSystemMessages = false,
            Whitelist = [new() { FirstName = "#801", AllowMessage = false }]
        }), Is.True);
    }

    [Test]
    public void Id_rule_still_hides_during_the_short_system_pause()
    {
        Assert.That(Hidden(new Configuration { FilterSystemMessages = true, ShowConfigChangeMessages = false },
            before: "Usage: /tidychat"), Is.True);
    }

    private static bool Silenced(Configuration config, int parameterCount = 0) =>
        new ChatPipeline { Configuration = config }.SilencesAtSource(ChangesSaved, parameterCount, Line,
            LogMessageDecider.Decide(ChangesSaved, 0, Line, config));

    [Test]
    public void Unreadable_loot_lines_are_never_silenced()
    {
        const uint youObtain = 657;
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [youObtain] = "You obtain ." }, logKind: 62);
        var config = new Configuration { SilenceHiddenLines = true, FilterObtainedSpam = true };
        var verdict = new LogMessageVerdict(VerdictAction.Block, VerdictSource.Rule);
        var pipeline = new ChatPipeline { Configuration = config };
        Assert.That(pipeline.SilencesAtSource(youObtain, 1, "You obtain a potion.", verdict), Is.True);
        Assert.That(pipeline.SilencesAtSource(youObtain, 1, null, verdict), Is.False);
    }

    [Test]
    public void Hidden_lines_are_silenced_at_the_source_only_when_asked()
    {
        var hide = new Configuration { FilterSystemMessages = true, ShowConfigChangeMessages = false };
        Assert.That(Silenced(hide), Is.False);
        hide.SilenceHiddenLines = true;
        Assert.That(Silenced(hide), Is.True);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, FilterSystemMessages = true, ShowConfigChangeMessages = true }), Is.False);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, FilterSystemMessages = false, ShowConfigChangeMessages = false }), Is.False);
        Assert.That(Silenced(new Configuration { SilenceHiddenLines = true, FilterSystemMessages = true, ShowConfigChangeMessages = false, EnableDebugMode = true }), Is.False);
    }

    [Test]
    public void Silencing_leaves_filled_in_lines_to_a_text_allow_filter()
    {
        var config = new Configuration
        {
            SilenceHiddenLines = true, FilterSystemMessages = true, ShowConfigChangeMessages = false,
            Whitelist = [new() { FirstName = "Alphinaud", AllowMessage = true }]
        };
        Assert.That(Silenced(config, parameterCount: 1), Is.False);
        Assert.That(Silenced(config), Is.True);
        config.Whitelist[0].WhitelistedChannels = (int)TidyChat.Utility.ChatFlags.Channels.PlayerChannels;
        Assert.That(Silenced(config, parameterCount: 1), Is.True);
    }

    private static bool HiddenOnChat(Configuration config, string line)
    {
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(line)) };
        new ChatPipeline { Configuration = config, PartyNames = static () => [] }.HandleChat(message, line, line);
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
            FilterSystemMessages = true, ShowConfigChangeMessages = false, TargetingWhitelistPlayer = true,
            Whitelist = [new() { FirstName = "Changes", MatchMode = PlayerNameMatchMode.ExactSender }]
        };
        Assert.That(Hidden(config), Is.False);
        config.TargetingWhitelistPlayer = false;
        Assert.That(Hidden(config), Is.True);
    }
}
