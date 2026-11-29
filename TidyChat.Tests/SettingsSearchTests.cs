using Dalamud.Game;
using NUnit.Framework;
using TidyChat.Data;
using TidyChat.Localization.Data;
using TidyChat.Settings.Search;

namespace TidyChat.Tests;

[TestFixture]
public class SettingsSearchTests
{
    [Test]
    public void Numeric_query_matches_exact_log_message_id()
    {
        var matches = SettingsSearchIndex.FindMatchingIds("1119");

        Assert.That(matches, Does.Contain("ShowLoseBait"));
        Assert.That(matches, Does.Not.Contain("ShowStellarMissionMessages"));
    }

    [Test]
    public void Hash_prefixed_numeric_query_matches_exact_log_message_id()
    {
        var matches = SettingsSearchIndex.FindMatchingIds("#1117");

        Assert.That(matches, Does.Contain("ShowLoseBait"));
        Assert.That(matches, Does.Not.Contain("ShowStellarMissionMessages"));
    }

    [Test]
    public void Numeric_query_does_not_substring_match_longer_ids()
    {
        var matches = SettingsSearchIndex.FindMatchingIds("1119");

        Assert.That(matches, Does.Not.Contain("ShowStellarMissionMessages"));
        Assert.That(matches.Count, Is.EqualTo(1));
    }

    [Test]
    public void Label_words_find_the_toggle()
    {
        Assert.That(SettingsSearchIndex.FindMatchingIds("mooching"), Does.Contain("ShowMooching"));
    }

    [Test]
    public void Pasted_chat_line_finds_the_toggle_that_decides_it()
    {
        L10N.Language = ClientLanguage.English;
        var matches = SettingsSearchIndex.FindMatchingIds(
            "With the chat mode set to Say, use the keyboard or the software keyboard to enter \"the chair is uncomfortable\" to get Huy's attention.");
        Assert.That(matches, Does.Contain("ShowQuestReminder"));
    }

    [Test]
    public void Exact_label_match_comes_first()
    {
        Assert.That(SettingsSearchIndex.FindMatchingIds("gil")[0], Is.EqualTo("HideObtainedGil"));
    }

    [Test]
    public void Pasted_line_does_not_list_the_emote_toggles()
    {
        L10N.Language = ClientLanguage.English;
        var matches = SettingsSearchIndex.FindMatchingIds("You obtain 2 pots of general-purpose pastel blue dye.");
        Assert.That(matches, Does.Not.Contain("FilterEmoteChannel"));
        Assert.That(matches, Does.Not.Contain("ShowOtherCustomEmotes"));
    }

    [Test]
    public void Pasted_line_with_a_short_template_still_finds_its_toggle()
    {
        L10N.Language = ClientLanguage.English;
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string> { [1110] = "\u0001 \u0001 line \u0001\u0001." });
        Assert.That(SettingsSearchIndex.FindMatchingIds("You cast your line in the Cieldalaes Margin."),
            Does.Contain("ShowCurrentFishingHole"));
    }
}
