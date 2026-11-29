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
    // update both when rule evaluation order intentionally changes
    public const int ExpectedRuleCount = 399;

    public const string ExpectedOrderHash = "F6F08B04645585029F1E46826FDAD2F7542A77C005287329DC15B5104E0A32AC";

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
