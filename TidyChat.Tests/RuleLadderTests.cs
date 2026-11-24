using ChatTwo.Code;
using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class RuleLadderTests
{
    private static readonly LocalizedFilterRule[] HideRules = Rules.AllRules.Where(r => r.IsHide).Take(2).ToArray();
    private static readonly LocalizedFilterRule[] ShowRules = Rules.AllRules.Where(r => !r.IsHide).Take(2).ToArray();

    [Test]
    public void Active_hide_beats_active_show_beats_show_off()
    {
        var ladder = new RuleLadder();
        ladder.Add(ShowRules[0], false, "off");
        Assert.That(ladder.Resolve(), Is.EqualTo((LadderResult.ShowOff, ShowRules[0].Name, "off")));

        ladder.Add(ShowRules[1], true);
        Assert.That(ladder.Resolve().Result, Is.EqualTo(LadderResult.ShowOn));

        ladder.Add(HideRules[0], false);
        Assert.That(ladder.Resolve().Result, Is.EqualTo(LadderResult.ShowOn), "a hide rule that is off has no say");

        ladder.Add(HideRules[0], true, "first");
        ladder.Add(HideRules[1], true, "second");
        Assert.That(ladder.Resolve(), Is.EqualTo((LadderResult.HideOn, HideRules[0].Name, "first")));
    }

    [Test]
    public void Forced_show_reads_a_loot_roll_line_as_the_roll_id_when_there_is_no_id()
    {
        L10N.Language = ClientLanguage.English;
        var config = new Configuration { ShowOthersLootRoll = true };
        const string text = "tiziana rolls need on the arcadion orchestrion roll. 42";

        Assert.That(RuleLadder.ForcedShow(config, ChatType.LootRoll, null, text)?.Rule, Is.EqualTo("ShowOthersLootRoll"));
        Assert.That(RuleLadder.ForcedShow(config, ChatType.LootRoll, 1231, text)?.Rule, Is.EqualTo("ShowOthersLootRoll"));
        Assert.That(RuleLadder.ForcedShow(config, ChatType.LootRoll, 5180, text), Is.Null);
        Assert.That(RuleLadder.ForcedShow(config, ChatType.System, null, text), Is.Null);
    }

    [TestCase(ChatType.System, true)]
    [TestCase(ChatType.Crafting, true)]
    [TestCase(ChatType.LootNotice, false)]
    [TestCase(ChatType.Error, false)]
    [TestCase(ChatType.Say, false)]
    public void Unmatched_lines_follow_the_channel_default(ChatType chatType, bool hidden) =>
        Assert.That(RuleLadder.HiddenByDefault(chatType), Is.EqualTo(hidden));
}
