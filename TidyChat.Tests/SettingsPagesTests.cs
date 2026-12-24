using ChatTwo.Code;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using NUnit.Framework;
using System.Globalization;
using System.Reflection;
using TidyChat.Data;
using TidyChat.Localization.Resources;
using TidyChat.Pipeline;
using TidyChat.Settings;
using TidyChat.Settings.UI;
namespace TidyChat.Tests;

[TestFixture]
public class SettingsPagesTests
{
    // no toggle on purpose: always on, old settings, or set on a tool page
    private static readonly HashSet<string> BoolsWithoutToggle = new(StringComparer.Ordinal)
    {
        "ShowGlamourAltered",
        "ShowLureMessages",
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
        nameof(Configuration.TargetingWhitelistPlayer),
        nameof(Configuration.UseDalamudTheme)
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

    // two options own the same number, so unticking one alone leaves the line to the other
    private static readonly HashSet<string> KnownOverlaps = new(StringComparer.Ordinal)
    {
        "ShowCraftingBuffEffectGain #603", "ShowGatheringBuffEffectGain #603",
        "ShowCraftingAbleToExecute #5533", "ShowStellarAbleToExecute #5533"
    };

    [Test]
    public void Every_option_shows_its_numbered_lines_when_ticked_and_hides_them_when_unticked()
    {
        var toggles = SettingsPages.AllToggles().Select(t => t.Toggle)
            .Where(t => !t.Property.StartsWith("Better", StringComparison.Ordinal)).ToList();
        // a party member, so "only party members' rolls" keeps other players' rolls
        XivChatRelationKind[] sources = [XivChatRelationKind.LocalPlayer, XivChatRelationKind.PartyMember, XivChatRelationKind.None];
        var wrong = new List<string>();
        var skipped = new List<string>();
        foreach (var toggle in toggles)
        {
            foreach (var rule in SettingsPages.RulesFor(toggle.Property).Where(rule => rule.LogMessageIds is not null))
            {
                foreach (var id in rule.LogMessageIds!)
                {
                    GameMessage? game = sources.Select(source => new GameMessage(id, [], source, XivChatRelationKind.None))
                        .Where(message => rule.When is null || rule.When(message)).Cast<GameMessage?>().FirstOrDefault();
                    if (game is null || rule.ObtainMarker is not ObtainMarker.None || KnownOverlaps.Contains($"{toggle.Property} #{id}"))
                    {
                        skipped.Add($"{toggle.Property} #{id}");
                        continue;
                    }
                    foreach (var ticked in new[] { true, false })
                    {
                        var config = AllTicked(toggles);
                        SettingsPages.SetTicked(config, toggle, ticked);
                        var message = new FakeChatMessage
                        {
                            LogKind = (XivChatType)(int)rule.Channel,
                            SourceKind = game.Value.Source,
                            Message = new SeString(new TextPayload("a line from the game"))
                        };
                        new ChatPipeline { Configuration = config }.HandleChat(message, "a line from the game", "a line from the game", game);
                        if (message.IsHandled == ticked)
                        {
                            wrong.Add($"{toggle.Property} #{id} ({rule.Channel}) {(ticked ? "hidden while ticked" : "shown while unticked")}");
                        }
                    }
                }
            }
        }
        TestContext.Out.WriteLine("Not covered (item rules or no matching sender): " + string.Join(", ", skipped));
        Assert.That(wrong.Distinct().ToList(), Is.Empty, string.Join("\n", wrong.Distinct()));
    }

    private static SettingsPage Page(string key) => SettingsPages.All.Single(page => string.Equals(page.Key, key, StringComparison.Ordinal));

    [Test]
    public void Counts_only_options_that_show_or_hide_a_line()
    {
        var config = new Configuration();
        // 21 options, without "only from party members"
        Assert.That(SettingsPages.CountLines(config, Page("Loot")), Is.EqualTo((13, 20)));

        config.HideObtainedGil = true;
        Assert.That(SettingsPages.CountLines(config, Page("Loot")), Is.EqualTo((12, 20)));

        config.BetterMarketBoardSaleMessage = !config.BetterMarketBoardSaleMessage;
        Assert.That(SettingsPages.CountLines(config, Page("Retainers")), Is.EqualTo(SettingsPages.CountLines(new Configuration(), Page("Retainers"))));
    }

    [Test]
    public void Suboptions_count_as_hidden_while_the_option_above_is_off()
    {
        var config = new Configuration { ShowSubaquaticVoyage = true };
        var (before, total) = SettingsPages.CountLines(config, Page("FreeCompany"));
        config.ShowSubaquaticVoyage = false;
        var (after, _) = SettingsPages.CountLines(config, Page("FreeCompany"));
        Assert.That(before, Is.EqualTo(total));
        Assert.That(before - after, Is.GreaterThanOrEqualTo(7));
    }

    [Test]
    public void Lines_of_an_unfiltered_channel_count_as_shown()
    {
        var config = new Configuration { FilterCraftingSpam = false };
        // the two buff options print on other channels, so they stay hidden
        Assert.That(SettingsPages.CountLines(config, Page("Crafting")), Is.EqualTo((4, 6)));
        Assert.That(SettingsPages.IsFiltered(config, Page("Crafting")), Is.False);

        config = new Configuration { FilterLootSpam = false };
        Assert.That(SettingsPages.IsFiltered(config, Page("Loot")), Is.True);
    }

    [TestCase(new[] { 5, 4, 9, 4, 2 }, 2)]
    [TestCase(new[] { 10, 4, 14 }, 2)]
    [TestCase(new[] { 3 }, 1)]
    public void Columns_split_at_the_most_even_point(int[] rows, int split) =>
        Assert.That(SettingsPages.SplitAt(rows), Is.EqualTo(split));

    private static Configuration AllTicked(List<SettingToggle> toggles)
    {
        var config = new Configuration();
        foreach (var toggle in toggles)
        {
            SettingsPages.SetTicked(config, toggle, true);
        }
        foreach (var property in SettingsPages.All.SelectMany(page => page.Switches))
        {
            typeof(Configuration).GetProperty(property)!.SetValue(config, true);
        }
        foreach (var rewrite in typeof(Configuration).GetProperties().Where(p => p.PropertyType == typeof(bool) && p.Name.StartsWith("Better", StringComparison.Ordinal)))
        {
            rewrite.SetValue(config, false);
        }
        config.EnableDebugMode = false;
        return config;
    }
}
