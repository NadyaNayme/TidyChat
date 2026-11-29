using NUnit.Framework;
using System.Reflection;
using System.Text.RegularExpressions;
using TidyChat.Localization.Data;
using TidyChat.Localization.Resources;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class WiringAuditTests
{
    // rule accessors that are always active and do not read their config property.
    private static readonly HashSet<string> AlwaysOnAccessorRules = new(StringComparer.Ordinal)
    {
        "ShowDungeonMechanicMessages",
        "ShowQuestEquipmentRequirement",
    };

    // rule names that intentionally have no same-named Configuration property.
    private static readonly HashSet<string> RulesWithoutConfigProperty = new(StringComparer.Ordinal)
    {
        "ShowDungeonMechanicMessages",
        "ShowQuestEquipmentRequirement",
    };

    private static readonly Dictionary<string, string> RuleNameAliases = new(StringComparer.Ordinal)
    {
        ["ShowDutyCommenceMessage"] = nameof(Configuration.BetterDutyCommenceMessage),
        ["HideDutyCommenceBriefing"] = nameof(Configuration.BetterDutyCommenceMessage),
        ["ShowInventoryItemAdded"] = nameof(Configuration.HideInventoryItemAdded),
    };

    // master toggles that gate child rules; enabled so child accessors can respond.
    private static readonly string[] MasterToggleProperties =
    [
        nameof(Configuration.ShowInstanceMessage),
        nameof(Configuration.ShowGlamourDresserMessages),
        nameof(Configuration.ShowTryOnGlamour),
        nameof(Configuration.ShowSearchForItemResults),
        nameof(Configuration.ShowMarketBoardMessages),
        nameof(Configuration.ShowSubaquaticVoyage),
        nameof(Configuration.ShowAllOtherCrafting),
        nameof(Configuration.ShowAllOtherGathering),
        nameof(Configuration.ShowStellarMissionMessages),
        nameof(Configuration.ShowOthersLootRoll)
    ];

    private static bool HasObtainMarkerConstraint(LocalizedFilterRule rule) =>
        rule.ObtainMarker is not ObtainMarker.None;

    private static IEnumerable<(string FieldName, LocalizedStrings Strings)> AllChatStringFields() =>
        typeof(ChatStrings)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(LocalizedStrings))
            .Select(f => (f.Name, (LocalizedStrings)f.GetValue(null)!));

    private static IEnumerable<(string FieldName, LocalizedRegex Regex)> AllChatRegexFields() =>
        typeof(ChatStrings)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(LocalizedRegex))
            .Select(f => (f.Name, (LocalizedRegex)f.GetValue(null)!));

    [Test]
    public void Rule_names_match_config_properties_or_known_aliases()
    {
        var unknown = Rules.AllRules
            .Select(r => r.Name)
            .Distinct(StringComparer.Ordinal)
            .Where(name => typeof(Configuration).GetProperty(name) is null &&
                           !RuleNameAliases.ContainsKey(name) &&
                           !RulesWithoutConfigProperty.Contains(name))
            .ToList();
        Assert.That(unknown, Is.Empty,
            "Rule names with neither a same-named Configuration property nor a documented alias " +
            $"(checkbox probably toggles nothing): {string.Join(", ", unknown)}");
    }

    [Test]
    public void Accessors_track_their_same_named_config_property()
    {
        var failures = new List<string>();

        foreach (var rule in Rules.AllRules)
        {
            var name = rule.Name;
            var property = typeof(Configuration).GetProperty(name);
            if (property is null || property.PropertyType != typeof(bool))
            {
                continue; // covered by Rule_names_match_config_properties_or_known_aliases
            }

            if (AlwaysOnAccessorRules.Contains(name))
            {
                continue;
            }

            var config = new Configuration();
            foreach (var master in MasterToggleProperties)
            {
                typeof(Configuration).GetProperty(master)!.SetValue(config, true);
            }

            var accessor = rule.Setting;
            property.SetValue(config, true);
            var whenTrue = accessor(config);
            property.SetValue(config, false);
            var whenFalse = accessor(config);

            if (whenTrue == whenFalse)
            {
                failures.Add(name);
            }

            if (property.PropertyType == typeof(bool) && !whenTrue && whenFalse)
            {
                failures.Add($"{name} (inverted)");
            }
        }

        Assert.That(failures, Is.Empty,
            "Accessors that do not respond to (or invert) their own config property even with all master " +
            $"toggles enabled: {string.Join(", ", failures)}");
    }

    [Test]
    public void Every_rule_declares_a_valid_channel()
    {
        var invalid = Rules.AllRules
            .Where(r => !Enum.IsDefined(r.Channel))
            .Select(r => $"{r.Name} ({(int)r.Channel})")
            .Distinct()
            .ToList();
        Assert.That(invalid, Is.Empty,
            $"Rules with an unset/unknown Channel (never match their channel): {string.Join(", ", invalid)}");
    }

    [Test]
    public void Pattern_kind_is_consistent_with_declared_checks()
    {
        var failures = new List<string>();
        var index = 0;
        foreach (var rule in Rules.AllRules)
        {
            index++;
            var id = $"{rule.Name}[#{index} {rule.Channel}]";
            var hasMarker = HasObtainMarkerConstraint(rule);

            switch (rule.Pattern)
            {
                case PatternKind.RegexMatch when rule.RegexChecks is not { Count: > 0 }:
                    failures.Add($"{id}: RegexMatch without RegexChecks");
                    break;
                case PatternKind.StringMatch when rule.StringChecks is not { Count: > 0 } && !hasMarker:
                    failures.Add($"{id}: StringMatch without StringChecks or marker constraint");
                    break;
                case PatternKind.None when rule.LogMessageIds is not { Length: > 0 } && !hasMarker:
                    failures.Add($"{id}: no pattern, no LogMessageIds, no marker constraint (cannot match)");
                    break;
            }

            if (rule.RegexChecks is { Count: > 0 } && rule.Pattern != PatternKind.RegexMatch)
            {
                failures.Add($"{id}: RegexChecks declared but Pattern is {rule.Pattern} (checks are dead)");
            }

            if (rule.StringChecks is { Count: > 0 } && rule.Pattern != PatternKind.StringMatch && !hasMarker)
            {
                failures.Add($"{id}: StringChecks declared but Pattern is {rule.Pattern} (checks are dead)");
            }

            if (hasMarker && !rule.PreferLogMessageCatalog)
            {
                failures.Add($"{id}: obtain-marker constraint without PreferLogMessageCatalog (marker is ignored)");
            }
        }

        Assert.That(failures, Is.Empty, string.Join("\n", failures));
    }

    [Test]
    public void String_check_tokens_are_lowercase_in_all_languages()
    {
        var failures = new List<string>();
        foreach ((var fieldName, var strings) in AllChatStringFields())
        {
            foreach ((var lang, var tokens) in new[]
                     {
                         ("Jpn", strings.Jpn), ("Eng", strings.Eng), ("Deu", strings.Deu), ("Fra", strings.Fra)
                     })
            {
                if (tokens is null)
                {
                    continue;
                }

                foreach (var token in tokens)
                {
                    if (string.Equals(token, "NeedsLocalization", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    if (!string.Equals(token, token.ToLowerInvariant(), StringComparison.Ordinal))
                    {
                        failures.Add($"ChatStrings.{fieldName}.{lang}: \"{token}\"");
                    }
                }
            }
        }

        Assert.That(failures, Is.Empty,
            "String checks run ordinal Contains against lowercased text; these tokens can never match:\n" +
            string.Join("\n", failures));
    }

    [Test]
    public void English_string_checks_are_never_placeholders()
    {
        var failures = AllChatStringFields()
            .Where(f => f.Strings.Eng is null ||
                        f.Strings.Eng.Length == 0 ||
                        f.Strings.Eng.Any(t => t.Contains("needslocalization", StringComparison.OrdinalIgnoreCase) ||
                                               t.Contains("needstranslation", StringComparison.OrdinalIgnoreCase)))
            .Select(f => f.FieldName)
            .ToList();
        Assert.That(failures, Is.Empty,
            $"English is the fallback language; it must never be empty or a placeholder: {string.Join(", ", failures)}");
    }

    [Test]
    public void Regex_checks_are_case_insensitive_and_use_recognized_placeholders()
    {
        var failures = new List<string>();
        foreach ((var fieldName, var localized) in AllChatRegexFields())
        {
            foreach ((var lang, var regex) in new[]
                     {
                         ("Jpn", localized.Jpn), ("Eng", localized.Eng), ("Deu", localized.Deu), ("Fra", localized.Fra)
                     })
            {
                if (regex is null)
                {
                    failures.Add($"ChatStrings.{fieldName}.{lang}: regex is null");
                    continue;
                }

                var pattern = regex.ToString();
                var isPlaceholder = string.Equals(pattern, "NeedsLocalization", StringComparison.Ordinal);

                if (!isPlaceholder &&
                    pattern.Contains("needs", StringComparison.OrdinalIgnoreCase) &&
                    (pattern.Contains("localization", StringComparison.OrdinalIgnoreCase) ||
                     pattern.Contains("translation", StringComparison.OrdinalIgnoreCase)))
                {
                    failures.Add($"ChatStrings.{fieldName}.{lang}: placeholder \"{pattern}\" is not exactly " +
                                 "\"NeedsLocalization\" so the English fallback never kicks in");
                }

                if (lang is "Eng" && isPlaceholder)
                {
                    failures.Add($"ChatStrings.{fieldName}.Eng: English pattern must not be a placeholder");
                }

                if (!isPlaceholder && !regex.Options.HasFlag(RegexOptions.IgnoreCase))
                {
                    failures.Add($"ChatStrings.{fieldName}.{lang}: missing IgnoreCase (input text is lowercased)");
                }
            }
        }

        Assert.That(failures, Is.Empty, string.Join("\n", failures));
    }
}
