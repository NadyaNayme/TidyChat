using Dalamud.Interface;
using Dalamud.Interface.Components;
namespace TidyChat.Settings.Search;

internal static class SettingsSearchIndex
{
    private const int MinChatLineLength = 12;
    private const int MaxResults = 60;

    private sealed record Entry(SettingsPage Page, string? Property, string Title, string Location, string Haystack, uint[] Ids);

    private static List<Entry>? s_entries;
    private static string? s_entriesCulture;
    private static List<Entry> s_results = [];
    private static string? s_resultsKey;

    public static IReadOnlyList<string> FindMatchingIds(string query) =>
        [.. Find(query).Select(entry => entry.Property).OfType<string>().Distinct(StringComparer.Ordinal)];

    public static void DrawResults(Configuration configuration)
    {
        var key = SettingsSearch.Query + "\n" + Languages.Culture?.Name;
        if (!string.Equals(key, s_resultsKey, StringComparison.Ordinal))
        {
            s_results = [.. Find(SettingsSearch.Query).Take(MaxResults)];
            s_resultsKey = key;
        }
        var results = s_results;
        if (results.Count == 0)
        {
            ImGui.TextDisabled(SettingsPages.Text("Settings_SearchNoResults"));
            return;
        }

        using var child = ImRaii.Child("##tidychatSearchResults");
        for (var i = 0; i < results.Count; i++)
        {
            var entry = results[i];
            if (ImGui.Selectable($"{entry.Title}##result{i}"))
            {
                SettingsPages.Focus(entry.Page.Key, entry.Property);
                SettingsSearch.Clear();
            }
            ImGui.SameLine();
            ImGui.TextDisabled(entry.Location);
        }
    }

    private static IEnumerable<Entry> Find(string query)
    {
        query = query.Trim();
        if (query.Length == 0)
        {
            return [];
        }

        var entries = Entries();
        if (uint.TryParse(query.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out var id))
        {
            return entries.Where(entry => entry.Ids.Contains(id));
        }

        var normalized = query.ToLower(CultureInfo.CurrentCulture);
        var words = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var textHits = entries.Where(entry => words.All(word => entry.Haystack.Contains(word, StringComparison.Ordinal)))
            .OrderBy(entry => LabelScore(entry, normalized));
        if (normalized.Length < MinChatLineLength)
        {
            return textHits;
        }

        var lineHits = entries.Where(entry => entry.Property is { } property &&
                                              SettingsPages.RulesFor(property).Any(rule => !IsEmoteRule(rule) &&
                                                  RuleMatcher.MatchesText(rule, normalized, out _))).ToList();
        if (lineHits.Count == 0)
        {
            lineHits = [.. entries.Where(entry => entry.Property is { } property &&
                                                  SettingsPages.RulesFor(property).Any(rule =>
                                                      rule.LogMessageIds?.Any(id => LogMessageCatalog.Matches(id, normalized)) == true))];
        }
        return textHits.Concat(lineHits).Distinct();
    }

    private static int LabelScore(Entry entry, string normalized)
    {
        var title = entry.Title.ToLower(CultureInfo.CurrentCulture);
        return string.Equals(title, normalized, StringComparison.Ordinal) ? 0
            : title.Contains(normalized, StringComparison.Ordinal) ? 1
            : 2;
    }

    // the emote rules match any line with "you" in it, so a pasted chat line would always list them
    private static bool IsEmoteRule(LocalizedFilterRule rule) =>
        rule.Channel is ChatType.StandardEmote or ChatType.CustomEmote;

    private static List<Entry> Entries()
    {
        var culture = Languages.Culture?.Name ?? string.Empty;
        if (s_entries is not null && string.Equals(s_entriesCulture, culture, StringComparison.Ordinal))
        {
            return s_entries;
        }

        var entries = new List<Entry>();
        foreach (var page in SettingsPages.All)
        {
            var pageTitle = SettingsPages.Text("Page_" + page.Key);
            var sectionTitles = page.Sections.Select(section => SectionTitle(page, section)).OfType<string>();
            entries.Add(new(page, null, pageTitle, SettingsPages.Text("Group_" + page.Group),
                Haystack([pageTitle, .. sectionTitles]), []));

            foreach (var property in page.Switches)
            {
                entries.Add(ToggleEntry(page, pageTitle, property));
            }
        }

        foreach (var (page, section, toggle) in SettingsPages.AllToggles())
        {
            var pageTitle = SettingsPages.Text("Page_" + page.Key);
            var location = SectionTitle(page, section) is { } sectionTitle ? $"{pageTitle} › {sectionTitle}" : pageTitle;
            entries.Add(ToggleEntry(page, location, toggle.Property));
        }

        s_entriesCulture = culture;
        if (LogMessageCatalog.IsLoaded)
        {
            s_entries = entries;
        }
        return entries;
    }

    private static Entry ToggleEntry(SettingsPage page, string location, string property)
    {
        var label = SettingsPages.Label(property);
        uint[] ids = [.. SettingsPages.RulesFor(property).SelectMany(rule => rule.LogMessageIds ?? []).Distinct()];
        return new(page, property, label, location,
            Haystack([label, location, property, SettingsPages.OptionalText($"Setting_{property}_Help"), .. SettingsPages.Examples(property).Lines.Select(line => line.Text)]),
            ids);
    }

    private static string? SectionTitle(SettingsPage page, SettingSection section) =>
        SettingsPages.OptionalText($"Section_{page.Key}_{section.Key}");

    private static string Haystack(IEnumerable<string?> parts) =>
        string.Join('\n', parts.OfType<string>()).ToLower(CultureInfo.CurrentCulture);
}

internal static class SettingsSearch
{
    private static string s_query = string.Empty;
    private static bool s_clearNextFrame;

    public static string Query => s_query;

    public static bool IsActive => !string.IsNullOrWhiteSpace(s_query);

    public static void Clear() => s_clearNextFrame = true;

    public static void DrawSearchBar()
    {
        if (s_clearNextFrame)
        {
            s_query = string.Empty;
            s_clearNextFrame = false;
        }

        var showClear = s_query.Length > 0;

        ImGui.SetNextItemWidth(-1f);
        ImGui.InputTextWithHint("##settingsSearch", Languages.ConfigWindow_SearchPlaceholder, ref s_query, 256);

        if (!showClear)
        {
            return;
        }

        ImGui.SetItemAllowOverlap();

        var buttonSize = ImGui.GetFrameHeight();
        ImGui.SameLine(0f, 0f);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() - buttonSize);
        using (ImRaii.PushId("settingsSearchClear"))
        {
            if (ImGuiComponents.IconButton(FontAwesomeIcon.Times, new(buttonSize, buttonSize)))
            {
                s_clearNextFrame = true;
            }

            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(Languages.ConfigWindow_SearchClear);
            }
        }
    }
}
