using System.Security.Cryptography;
using System.Text;
namespace TidyChat.Tests;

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
