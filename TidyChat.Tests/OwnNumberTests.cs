using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class OwnNumberTests
{
    private static LocalizedFilterRule Rule(string name, uint id) =>
        Rules.AllRules.First(rule => rule.Name == name && rule.LogMessageIds?.Contains(id) == true);

    [SetUp]
    public void SetUp() => L10N.Language = ClientLanguage.English;

    [Test]
    public void Own_specific_number_decides_without_the_words()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [4763] = "Triple Triad matches allowed in current area." });
        Assert.That(LogMessageDecider.LogMessageRuleApplies(4763, "text without the words", Rule("ShowTripleTriadAllowed", 4763),
            new Configuration(), out var detail), Is.True);
        Assert.That(detail, Is.EqualTo("own message number"));
    }

    [Test]
    public void Key_items_belong_to_quest_items()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [2031] = "You obtain \u0001." });
        Assert.That(Rules.AllRules.Where(rule => rule.LogMessageIds?.Contains(2031u) == true).Select(rule => rule.Name).Distinct(),
            Is.EqualTo(new[] { "ShowObtainedQuestItems" }));
        Assert.That(LogMessageDecider.LogMessageRuleApplies(2031, "you obtain a letter.", Rule("ShowObtainedQuestItems", 2031),
            new Configuration(), out _), Is.True);

        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [2031] = "\u0001を入手した。" });
        Assert.That(LogMessageDecider.LogMessageRuleApplies(2031, "手紙を入手した。", Rule("ShowObtainedQuestItems", 2031),
            new Configuration { ShowObtainedQuestItems = false }, out _), Is.True);
    }

    [Test]
    public void Short_template_still_needs_the_words()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [4763] = "\u0001 area." });
        Assert.That(LogMessageDecider.LogMessageRuleApplies(4763, "text without the words", Rule("ShowTripleTriadAllowed", 4763),
            new Configuration(), out _), Is.False);
    }

    [Test]
    public void Number_shared_by_several_options_still_needs_the_words()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [603] = "\u0001 \u0001 the effect of \u0001." });
        Assert.That(LogMessageDecider.LogMessageRuleApplies(603, "text without the words", Rule("ShowCraftingBuffEffectGain", 603),
            new Configuration(), out _), Is.False);
    }

    [Test]
    public void Rule_that_picks_one_item_still_needs_the_words()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [4591] = "You used \u0001. (Remaining: \u0001)" });
        Assert.That(LogMessageDecider.LogMessageRuleApplies(4591, "you used a potion. (remaining: 3)", Rule("ShowAetheryteTicket", 4591),
            new Configuration(), out _), Is.False);
    }
}
