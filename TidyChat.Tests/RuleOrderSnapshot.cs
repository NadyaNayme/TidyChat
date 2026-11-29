using System.Security.Cryptography;
using System.Text;
namespace TidyChat.Tests;

internal static class RuleOrderSnapshot
{
    // update both when rule evaluation order intentionally changes
    public const int ExpectedRuleCount = 397;

    public const string ExpectedOrderHash = "9B36BAC2B0B1EE23A9DCB1607E0CBF6D1667B08CF3D47E3710EFC56555BA7CD7";

    public static string ComputeOrderHash(IReadOnlyList<LocalizedFilterRule> rules)
    {
        var text = string.Join('\n', rules.Select(Format));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static string Format(LocalizedFilterRule rule)
    {
        var id = rule.LogMessageIds is { Length: > 0 } ids ? ids[0] : 0u;
        return $"{rule.Name}|{rule.SettingsTab}|{(int)rule.Channel}|{id}|{rule.IsHide}|{(int)rule.Pattern}";
    }
}
