using ChatTwo.Code;
using NUnit.Framework;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class LogMessageChatSyncTests
{
    private const string Line = "Ward 29 is now open.";

    private readonly Configuration _config = new();
    private long _now;

    private LogMessageChatSync Create() => new(() => _now);

    private LogMessageChatSyncResult Resolve(LogMessageChatSync sync) =>
        sync.Resolve(ChatType.System, Line, Line, Line.ToLowerInvariant(), _config);

    [SetUp]
    public void SetUp() => _now = 1000;

    [TearDown]
    public void TearDown() => LogMessageCatalog.LoadForTests(new Dictionary<uint, string>());

    [Test]
    public void Each_remembered_line_claims_one_chat_line()
    {
        var sync = Create();
        sync.RememberBlock(null, Line, "HideWard", _config);

        Assert.That(Resolve(sync), Is.EqualTo(new LogMessageChatSyncResult(LogMessageChatEffect.PreserveHidden, "HideWard")));
        Assert.That(Resolve(sync).Effect, Is.EqualTo(LogMessageChatEffect.None));
    }

    [Test]
    public void Expired_verdict_cannot_claim_a_later_line()
    {
        // #132: a ward-entry verdict left behind blocked a much later line containing "ward"
        var sync = Create();
        sync.RememberBlock(null, Line, "HideWard", _config);

        _now += LogMessageChatSync.LifetimeMs;

        Assert.That(Resolve(sync).Effect, Is.EqualTo(LogMessageChatEffect.None));
    }

    [Test]
    public void Only_expired_verdicts_are_dropped()
    {
        var sync = Create();
        sync.RememberAllow(null, Line, customFilter: false, _config);
        _now += LogMessageChatSync.LifetimeMs / 2 + 1;
        sync.RememberAllow(null, Line, customFilter: false, _config);
        _now += LogMessageChatSync.LifetimeMs / 2;

        Assert.That(Resolve(sync).Effect, Is.EqualTo(LogMessageChatEffect.PreserveVisible));
        Assert.That(Resolve(sync).Effect, Is.EqualTo(LogMessageChatEffect.None));
    }

    [TestCase("You sell a manor counter for 60 gil.", "You sell a \uE0BBmanor counter for 60 gil.")]
    [TestCase("  \uE06F The tome takes 1846\u00A0(+65%) damage.", "\uE06F The tome takes 1846(+65%) damage.")]
    [TestCase("The skatene calls for help!\n  \uE06F One more enemy joins the battle.",
        "The skatene calls for help! \uE06F One more enemy joins the battle.")]
    public void Hook_text_claims_the_chat_line_despite_icons_and_spacing(string hookText, string chatText)
    {
        var sync = Create();
        sync.RememberBlock(null, hookText, "Hide", _config);

        var result = sync.Resolve(ChatType.System, chatText, chatText, chatText.ToLowerInvariant(), _config);
        Assert.That(result.Effect, Is.EqualTo(LogMessageChatEffect.PreserveHidden));
    }

    [Test]
    public void Custom_filter_block_claims_its_line_by_template_when_the_text_differs()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [5194] = Line });
        var sync = Create();
        sync.RememberBlock(5194, "hook text that never prints", "CustomFilter (#5194)", _config, fromRules: false);
        sync.RememberBlock(5194, "hook text that never prints", "Rule", _config);

        Assert.That(Resolve(sync), Is.EqualTo(
            new LogMessageChatSyncResult(LogMessageChatEffect.PreserveHidden, "CustomFilter (#5194)")));
        Assert.That(Resolve(sync).Effect, Is.EqualTo(LogMessageChatEffect.None), "a rule block with no rules left to agree stays unclaimed");
    }
}
