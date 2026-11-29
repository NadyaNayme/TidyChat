using NUnit.Framework;
using System.Globalization;
using System.Reflection;
using TidyChat.Data;
using TidyChat.Localization.Resources;
using TidyChat.Settings;
using TidyChat.Settings.UI;
namespace TidyChat.Tests;

[TestFixture]
public class SettingsPagesTests
{
    // no UI on purpose: always-on rules, legacy migration sources, the master switch's own commands, tool pages' own controls
    private static readonly HashSet<string> BoolsWithoutToggle = new(StringComparer.Ordinal)
    {
        nameof(Configuration.ShowGlamourDresserOutfit),
        nameof(Configuration.ShowLureAttemptMessages),
        nameof(Configuration.ShowPartyDissolved),
        nameof(Configuration.ShowPartyCountdown),
        nameof(Configuration.ShowReadyCheckMessages),
        nameof(Configuration.ShowInvalidCommandError),
        nameof(Configuration.ShowFriendListMessages),
        nameof(Configuration.ShowMgpSpending),
        nameof(Configuration.ShowPlaytime),
        nameof(Configuration.ChatHistoryFilter),
        nameof(Configuration.DisableSelfChatHistory),
        nameof(Configuration.EnableChatHighlights),
        nameof(Configuration.SentByWhitelistPlayer),
        nameof(Configuration.TargetingWhitelistPlayer)
    };

    private static string? Neutral(string key) => Languages.ResourceManager.GetString(key, CultureInfo.InvariantCulture);

    private static IEnumerable<string> TableProperties() =>
        SettingsPages.AllToggles().Select(t => t.Toggle.Property)
            .Concat(SettingsPages.All.SelectMany(page => page.Switches));

    [Test]
    public void Every_label_key_exists()
    {
        var missing = SettingsPages.Groups.Select(group => "Group_" + group)
            .Concat(SettingsPages.All.Select(page => "Page_" + page.Key))
            .Concat(SettingsPages.All.Select(page => "PageInfo_" + page.Key))
            .Concat(TableProperties().Select(property => "Setting_" + property))
            .Where(key => Neutral(key) is null)
            .ToList();
        Assert.That(missing, Is.Empty);
    }

    [TestCase("de")]
    [TestCase("fr")]
    [TestCase("ja")]
    public void Every_string_is_translated(string culture)
    {
        var neutral = Languages.ResourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false)!
            .Cast<System.Collections.DictionaryEntry>().Select(entry => (string)entry.Key);
        var translated = Languages.ResourceManager.GetResourceSet(new CultureInfo(culture), true, false)!
            .Cast<System.Collections.DictionaryEntry>().Select(entry => (string)entry.Key).ToHashSet(StringComparer.Ordinal);
        Assert.That(neutral.Where(key => !translated.Contains(key)), Is.Empty);
    }

    [Test]
    public void Every_config_bool_has_exactly_one_toggle()
    {
        var bools = typeof(Configuration).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.PropertyType == typeof(bool) && p.CanWrite).Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        var used = TableProperties().ToList();

        Assert.That(used.Where(p => !bools.Contains(p)), Is.Empty, "not a config bool");
        Assert.That(used.GroupBy(p => p, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key), Is.Empty, "listed twice");
        Assert.That(bools.Except(used).Except(BoolsWithoutToggle), Is.Empty, "config bool with no toggle");
    }

    [Test]
    public void Ticked_means_the_rules_with_that_name_let_the_line_show()
    {
        var config = new Configuration();
        var toggles = SettingsPages.AllToggles().Select(t => t.Toggle).ToList();
        foreach (var toggle in toggles)
        {
            SettingsPages.SetTicked(config, toggle, true);
        }

        var wrong = new List<string>();
        foreach (var toggle in toggles.Where(t => !t.Property.StartsWith("Better", StringComparison.Ordinal)))
        {
            var rules = SettingsPages.RulesFor(toggle.Property);
            if (rules.Length == 0)
            {
                continue;
            }

            if (rules.Any(rule => rule.ShouldBlock(config)))
            {
                wrong.Add(toggle.Property + " blocks while ticked");
            }
            SettingsPages.SetTicked(config, toggle, false);
            if (rules.Any(rule => !rule.ShouldBlock(config)))
            {
                wrong.Add(toggle.Property + " shows while unticked");
            }
            SettingsPages.SetTicked(config, toggle, true);
        }
        Assert.That(wrong, Is.Empty);
    }

    [Test]
    public void Party_disband_toggle_also_sets_dissolved()
    {
        var config = new Configuration();
        var toggle = SettingsPages.AllToggles().Single(t => t.Toggle.Property == nameof(Configuration.ShowPartyDisband)).Toggle;
        SettingsPages.SetTicked(config, toggle, false);
        Assert.That(config.ShowPartyDissolved, Is.False);
        SettingsPages.SetTicked(config, toggle, true);
        Assert.That(config.ShowPartyDissolved, Is.True);
    }

    [TestCase(nameof(Configuration.HideObtainedVenture), 657u, true)]
    [TestCase(nameof(Configuration.ShowEarnAchievement), 952u, true)]
    [TestCase(nameof(Configuration.ShowAetheryteTicket), 4591u, true)]
    [TestCase(nameof(Configuration.HideObtainedGil), 1605u, false)]
    [TestCase(nameof(Configuration.HideInventoryItemAdded), 789u, false)]
    public void Numbers_that_also_print_other_lines_are_marked_shared(string property, uint id, bool shared) =>
        Assert.That(SettingsPages.IsSharedNumber(property, id), Is.EqualTo(shared));

    [Test]
    public void Example_line_shows_parameters_as_gaps()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [657] = "You obtain \u0001 point\u0001\u0001." });
        Assert.That(LogMessageCatalog.ExampleLine(657), Is.EqualTo("You obtain ... point...."));
        Assert.That(LogMessageCatalog.ExampleLine(1), Is.Null);
    }
}
