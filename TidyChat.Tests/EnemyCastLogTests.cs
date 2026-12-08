using Dalamud.Game;
using Dalamud.Game.Text;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Utility;
namespace TidyChat.Tests;

[TestFixture]
public class EnemyCastLogTests
{
    [SetUp]
    public void SetUp()
    {
        L10N.Language = ClientLanguage.English;
        EnemyCastLogHelper.Clear();
    }

    [TearDown]
    public void TearDown() => EnemyCastLogHelper.Clear();

    private static GameMessage Cast(uint id, string actor, string ability, XivChatRelationKind source) =>
        new(id, [0], source, XivChatRelationKind.None, actor, ability);

    [Test]
    public void Readies_then_matching_uses_is_suppressed()
    {
        var readies = EnemyCastLogHelper.Handle(Cast(501, "kefka", "future's end", XivChatRelationKind.EngagedEnemy), false);
        Assert.That(readies, Is.EqualTo(EnemyCastLogAction.RecordReadies));

        var uses = EnemyCastLogHelper.Handle(Cast(533, "kefka", "future's end", XivChatRelationKind.EngagedEnemy), false);
        Assert.That(uses, Is.EqualTo(EnemyCastLogAction.SuppressUses));
    }

    [Test]
    public void Instant_uses_without_readies_is_not_suppressed_by_default()
    {
        var uses = EnemyCastLogHelper.Handle(Cast(533, "kefka", "spellwave", XivChatRelationKind.EngagedEnemy), false);
        Assert.That(uses, Is.EqualTo(EnemyCastLogAction.None));
    }

    [Test]
    public void Instant_uses_without_readies_is_suppressed_when_enabled()
    {
        var uses = EnemyCastLogHelper.Handle(Cast(533, "kefka", "spellwave", XivChatRelationKind.EngagedEnemy), true);
        Assert.That(uses, Is.EqualTo(EnemyCastLogAction.SuppressUses));
    }

    [Test]
    public void Player_readies_and_uses_are_ignored()
    {
        Assert.That(EnemyCastLogHelper.Handle(Cast(501, "you", "cure", XivChatRelationKind.LocalPlayer), false), Is.EqualTo(EnemyCastLogAction.None));
        Assert.That(EnemyCastLogHelper.Handle(Cast(533, "you", "cure", XivChatRelationKind.LocalPlayer), false), Is.EqualTo(EnemyCastLogAction.None));
    }

    [Test]
    public void New_readies_updates_pending_cast_for_actor()
    {
        EnemyCastLogHelper.Handle(Cast(501, "kefka", "future's end", XivChatRelationKind.EngagedEnemy), false);

        EnemyCastLogHelper.Handle(Cast(501, "kefka", "all things ending", XivChatRelationKind.EngagedEnemy), false);

        Assert.That(EnemyCastLogHelper.Handle(Cast(533, "kefka", "future's end", XivChatRelationKind.EngagedEnemy), false), Is.EqualTo(EnemyCastLogAction.None));
        Assert.That(EnemyCastLogHelper.Handle(Cast(533, "kefka", "all things ending", XivChatRelationKind.EngagedEnemy), false),
            Is.EqualTo(EnemyCastLogAction.SuppressUses));
    }

    [TestCase("Future's End.", "future's end")]
    [TestCase("Spellwave. (2x)", "spellwave")]
    public void NormalizeAbility_strips_trailing_noise(string input, string expected) => Assert.That(EnemyCastLogHelper.NormalizeAbility(input), Is.EqualTo(expected));
}
