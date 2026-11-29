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
    public void Custom_allow_beats_chat_history()
    {
        const string line = "Looking for roulette help";
        bool Hidden(Configuration config, ChatPipeline pipeline)
        {
            var message = new FakeChatMessage { LogKind = XivChatType.Say, Sender = new SeString(new TextPayload("Some Player")), Message = new SeString(new TextPayload(line)) };
            pipeline.HandleChat(message, line, line);
            return message.IsHandled;
        }

        var history = new Configuration { ChatHistoryFilter = true, ChatHistoryChannels = (int)TidyChat.Utility.ChatFlags.Channels.PlayerChannels, ChatHistoryTimer = 60 };
        var plain = new ChatPipeline { Configuration = history, PartyNames = static () => [] };
        Assert.That(Hidden(history, plain), Is.False);
        Assert.That(Hidden(history, plain), Is.True);

        history.Whitelist = [new() { FirstName = "roulette", AllowMessage = true, WhitelistedChannels = (int)TidyChat.Utility.ChatFlags.Channels.PlayerChannels }];
        var allowed = new ChatPipeline { Configuration = history, PartyNames = static () => [] };
        Assert.That(Hidden(history, allowed), Is.False);
        Assert.That(Hidden(history, allowed), Is.False);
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
