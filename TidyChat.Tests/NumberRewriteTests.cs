using Dalamud.Game;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
using TidyChat.Utility;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class NumberRewriteTests
{
    private static GameMessage Cast(uint id, XivChatRelationKind source) =>
        new(id, [0], source, XivChatRelationKind.None, "Kefka", "Future's End");

    private static bool HiddenEmote(XivChatRelationKind source, XivChatRelationKind target)
    {
        var message = new FakeChatMessage { LogKind = XivChatType.StandardEmote, Message = new SeString(new TextPayload("Erin Foo waves.")) };
        new ChatPipeline { ByNumber = true, Configuration = new Configuration { FilterEmoteChannel = true }, PartyNames = static () => [] }
            .HandleChat(message, "Erin Foo waves.", "Erin Foo waves.", new GameMessage(8269, [], source, target));
        return message.IsHandled;
    }

    [TestCase(ClientLanguage.German, "Armband für 1.000 Gil verkauft.")]
    [TestCase(ClientLanguage.English, "Armband sold for 1,000 gil.")]
    public void Market_sales_shorten_in_every_language(ClientLanguage language, string expected)
    {
        var previous = (L10N.Language, System.Globalization.CultureInfo.CurrentCulture);
        try
        {
            L10N.Language = language;
            System.Globalization.CultureInfo.CurrentCulture = new(language is ClientLanguage.German ? "de-DE" : "en-US");
            var sale = new SeString(new TextPayload("Dein Gehilfe hat "), new ItemPayload(4110, false, "Armband"), new TextPayload("Armband"),
                RawPayload.LinkTerminator, new TextPayload(" verkauft."));

            Assert.That(MarketBoardSaleHelper.RewriteSale(sale, new Configuration { IncludeChatTag = false }, 1000)?.TextValue, Is.EqualTo(expected));
        }
        finally
        {
            (L10N.Language, System.Globalization.CultureInfo.CurrentCulture) = previous;
        }
    }

    [Test]
    public void Only_enemies_have_their_casts_condensed()
    {
        EnemyCastLogHelper.Clear();
        EnemyCastLogHelper.Handle(Cast(501, XivChatRelationKind.EngagedEnemy), false);

        Assert.That(EnemyCastLogHelper.Handle(Cast(533, XivChatRelationKind.EngagedEnemy), false), Is.EqualTo(EnemyCastLogAction.SuppressUses));
        Assert.That(EnemyCastLogHelper.Handle(Cast(533, XivChatRelationKind.PartyMember), true), Is.EqualTo(EnemyCastLogAction.None));
        EnemyCastLogHelper.Clear();
    }

    [Test]
    public void Emotes_show_when_you_do_them_or_they_are_aimed_at_you()
    {
        Assert.That(HiddenEmote(XivChatRelationKind.OtherPlayer, XivChatRelationKind.LocalPlayer), Is.False);
        Assert.That(HiddenEmote(XivChatRelationKind.LocalPlayer, XivChatRelationKind.None), Is.False);
        Assert.That(HiddenEmote(XivChatRelationKind.OtherPlayer, XivChatRelationKind.OtherPlayer), Is.True);
    }
}
