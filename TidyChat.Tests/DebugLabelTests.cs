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
    private const uint GilEntrusted = 4578;
    private const string Line = "Gil earned from market sales has been entrusted to your retainer.";

    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [GilEntrusted] = Line });
    }

    private static string Label(bool shown)
    {
        var pipeline = new ChatPipeline { Configuration = new Configuration { EnableDebugMode = true, ShowMarketGilEntrustedToRetainer = shown } };
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload(Line)) };
        pipeline.HandleChat(message, Line, Line, new GameMessage(GilEntrusted, [], XivChatRelationKind.None, XivChatRelationKind.None));
        return message.Message.TextValue;
    }

    [Test]
    public void Debug_label_shows_the_message_number_on_shown_and_hidden_lines()
    {
        Assert.That(Label(shown: true), Does.Contain("#4578").And.EndWith(Line));
        Assert.That(Label(shown: false), Does.Contain("#4578").And.EndWith(Line));
    }
}
