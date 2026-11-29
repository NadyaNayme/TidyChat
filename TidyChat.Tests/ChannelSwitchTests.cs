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
}
