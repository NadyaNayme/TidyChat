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
public class DebugLabelTests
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

    private static string Label(bool shown)
    {
        var config = new Configuration { EnableDebugMode = true, ShowConfigChangeMessages = shown };
        var pipeline = new ChatPipeline { Configuration = config, PartyNames = static () => [] };
        pipeline.RememberLogMessageVerdict(ChangesSaved, Line, LogMessageDecider.Decide(ChangesSaved, 0, Line, config));
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(Line)) };
        pipeline.HandleChat(message, Line, Line);
        return message.Message.TextValue;
    }

    [Test]
    public void Debug_label_shows_the_message_number_on_shown_and_hidden_lines()
    {
        Assert.That(Label(shown: true), Does.Contain("#801").And.EndWith(Line));
        Assert.That(Label(shown: false), Does.Contain("#801").And.EndWith(Line));
    }
}
