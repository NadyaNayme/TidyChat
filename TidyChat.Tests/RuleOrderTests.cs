using NUnit.Framework;
using System.Security.Cryptography;
using System.Text;
namespace TidyChat.Tests;

[TestFixture]
public class RuleOrderTests
{
    [Test]
    public void AllRules_count_matches_snapshot() => Assert.That(Rules.AllRules.Length, Is.EqualTo(RuleOrderSnapshot.ExpectedRuleCount));

    [Test]
    public void AllRules_order_hash_matches_snapshot()
    {
        var hash = RuleOrderSnapshot.ComputeOrderHash(Rules.AllRules);
        Assert.That(hash, Is.EqualTo(RuleOrderSnapshot.ExpectedOrderHash));
    }

    [Test] [Explicit("Run locally to refresh RuleOrderSnapshot constants after intentional reorder.")]
    public void Print_rule_order_snapshot()
    {
        var rules = Rules.AllRules;
        var hash = RuleOrderSnapshot.ComputeOrderHash(rules);
        Assert.Inconclusive($"ExpectedRuleCount = {rules.Length}; ExpectedOrderHash = \"{hash}\"");
    }
}

internal static class RuleOrderSnapshot
{
    // update both after changing the rule order on purpose
    public const int ExpectedRuleCount = 383;

    public const string ExpectedOrderHash = "25E25AB179D860A9142D27580F3009ADB54D9B4322E7E54CEB1E90FA623C5089";

    public static string ComputeOrderHash(IReadOnlyList<LocalizedFilterRule> rules)
    {
        var text = string.Join('\n', rules.Select(Format));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static string Format(LocalizedFilterRule rule)
    {
        var id = rule.LogMessageIds is { Length: > 0 } ids ? ids[0] : 0u;
        return $"{rule.Name}|{(int)rule.Channel}|{id}|{rule.IsHide}|{(int)rule.Pattern}";
    }
}
