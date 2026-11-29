using Dalamud.Game;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class CustomFilterFinalTests
{
    private const string Commendation = "You received a player commendation.";

    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
    }

    private static bool Hidden(Configuration config)
    {
        var pipeline = new ChatPipeline { Configuration = config, PartyNames = static () => [] };
        var message = new FakeChatMessage
        {
            LogKind = XivChatType.SystemMessage,
            Message = new SeString(new TextPayload(Commendation))
        };
        pipeline.HandleChat(message, Commendation, Commendation);
        return message.IsHandled;
    }

    [Test]
    public void Custom_allow_beats_the_commendation_summary_hide()
    {
        Assert.That(Hidden(new Configuration { BetterCommendationMessage = true }), Is.True);
        Assert.That(Hidden(new Configuration
        {
            BetterCommendationMessage = true,
            Whitelist = [new() { FirstName = "player commendation", AllowMessage = true }]
        }), Is.False);
    }
}
