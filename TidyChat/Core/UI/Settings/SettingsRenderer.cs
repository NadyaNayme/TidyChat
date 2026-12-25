using Dalamud.Interface.Utility;
using Genesis;
using System.Numerics;
using System.Reflection;
using TidyChat.Pipeline;
namespace TidyChat.Settings.UI;

internal sealed record SettingToggle(string Property, SettingToggle[]? Children = null, string? Mirror = null,
    Action<Configuration, bool>? OnChanged = null);

internal sealed record SettingSection(string Key, SettingToggle[] Toggles, Action<Configuration>? Custom = null, Func<int>? CustomRows = null);

internal sealed record SettingExample(uint Id, string Text);

internal sealed record SettingsPage(string Group, string Key, string[] Switches, SettingSection[] Sections);

internal sealed record PageOptions(SettingToggle[] Toggles, string[] Properties);

internal static partial class SettingsPages
{
    private static readonly string[] ExampleOptions =
    [
        nameof(Configuration.ShowLevelUps), nameof(Configuration.ShowEarnAchievement), nameof(Configuration.ShowQuestComplete),
        nameof(Configuration.ShowOnlineStatus), nameof(Configuration.ShowCompletedVenture), nameof(Configuration.ShowLocationDiscovered),
        nameof(Configuration.ShowVolumeControlMessages), nameof(Configuration.ShowGainPvpRank), nameof(Configuration.ShowJoinParty),
        nameof(Configuration.ShowTrialMessages)
    ];

    private static readonly Dictionary<string, List<PageOptions>> OptionsByKind = new(StringComparer.Ordinal);
    private static RecentLine[] s_exampleLines = [];

    public static readonly string[] Groups = ["Channels", "Content", "Tools"];

    private const int MaxExamples = 6;
    private const double HighlightSeconds = 2.0;
    private const float TickBoxSpace = 26f;
    private const float MinColumnWidth = 250f;

    private static readonly Dictionary<string, PropertyInfo> BoolProperties =
        typeof(Configuration).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.PropertyType == typeof(bool) && p.CanRead && p.CanWrite)
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static readonly Dictionary<string, (SettingExample[] Lines, uint[] OtherIds)> ExampleCache = new(StringComparer.Ordinal);
    private static Dictionary<string, LocalizedFilterRule[]>? s_rulesByName;
    private static readonly Dictionary<string, (string[] Switches, bool AllGated)> GatingCache = new(StringComparer.Ordinal);
    private static double s_highlightStart = -1;

    public static string? Highlight { get; private set; }
    public static string? RequestedPage { get; set; }

    public static string Text(string key) => Languages.ResourceManager.GetString(key, Languages.Culture) ?? key;

    public static string? OptionalText(string key) => Languages.ResourceManager.GetString(key, Languages.Culture);

    public static string Label(string property) => Text("Setting_" + property);

    public static bool IsInverted(string property) => property.StartsWith("Hide", StringComparison.Ordinal);

    public static bool IsTicked(Configuration configuration, string property) =>
        (bool)BoolProperties[property].GetValue(configuration)! != IsInverted(property);

    public static void SetTicked(Configuration configuration, SettingToggle toggle, bool ticked)
    {
        var value = ticked != IsInverted(toggle.Property);
        BoolProperties[toggle.Property].SetValue(configuration, value);
        if (toggle.Mirror is { } mirror)
        {
            BoolProperties[mirror].SetValue(configuration, value);
        }
    }

    public static IEnumerable<(SettingsPage Page, SettingSection Section, SettingToggle Toggle)> AllToggles()
    {
        foreach (var page in All)
        {
            foreach (var section in page.Sections)
            {
                foreach (var toggle in section.Toggles.SelectMany(Flatten))
                {
                    yield return (page, section, toggle);
                }
            }
        }
    }

    public static IEnumerable<SettingToggle> Flatten(SettingToggle toggle) =>
        new[] { toggle }.Concat((toggle.Children ?? []).SelectMany(Flatten));

    public static void Focus(string pageKey, string? property)
    {
        RequestedPage = pageKey;
        Highlight = property;
        s_highlightStart = -1;
    }

    public static string? ChannelSwitch(ChatType channel) => channel switch
    {
        ChatType.System or ChatType.RetainerSale => nameof(Configuration.FilterSystemMessages),
        ChatType.Progress or ChatType.BattleSystem => nameof(Configuration.FilterProgressSpam),
        ChatType.LootRoll => nameof(Configuration.FilterLootSpam),
        ChatType.LootNotice => nameof(Configuration.FilterObtainedSpam),
        ChatType.Gathering or ChatType.GatheringSystem => nameof(Configuration.FilterGatheringSpam),
        ChatType.Crafting => nameof(Configuration.FilterCraftingSpam),
        ChatType.StandardEmote => nameof(Configuration.FilterEmoteChannel),
        ChatType.CustomEmote => nameof(Configuration.FilterCustomEmoteChannel),
        _ => null
    };

    public static LocalizedFilterRule[] RulesFor(string property)
    {
        s_rulesByName ??= Rules.AllRules.GroupBy(rule => rule.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);
        if (s_rulesByName.TryGetValue(property, out var own))
        {
            return own;
        }
        return IsInverted(property) && s_rulesByName.TryGetValue("Show" + property[4..], out var shown) ? shown : [];
    }

    private static ChatType[] Channels(SettingToggle toggle)
    {
        var own = RulesFor(toggle.Property);
        return own.Length > 0
            ? [.. own.Select(rule => rule.Channel).Distinct()]
            : [.. (toggle.Children ?? []).SelectMany(Channels).Distinct()];
    }

    private static (string[] Switches, bool AllGated) Gating(SettingToggle toggle)
    {
        if (!GatingCache.TryGetValue(toggle.Property, out var gating))
        {
            var channels = Channels(toggle);
            gating = ([.. channels.Select(ChannelSwitch).OfType<string>().Distinct(StringComparer.Ordinal)],
                channels.Length > 0 && channels.All(channel => ChannelSwitch(channel) is not null));
            GatingCache[toggle.Property] = gating;
        }
        return gating;
    }

    public static (SettingExample[] Lines, uint[] OtherIds) Examples(string property)
    {
        if (ExampleCache.TryGetValue(property, out var cached))
        {
            return cached;
        }

        uint[] ids = [.. RulesFor(property).SelectMany(rule => rule.LogMessageIds ?? []).Distinct()];
        SettingExample[] lines = [.. ids
            .Where(LogMessageCatalog.IsDistinctive)
            .Select(id => LogMessageCatalog.ExampleLine(id) is { } text ? new SettingExample(id, text) : null)
            .OfType<SettingExample>()
            .DistinctBy(line => line.Text, StringComparer.Ordinal)
            .Take(MaxExamples)];
        var examples = (lines, ids.Except(lines.Select(line => line.Id)).ToArray());
        if (LogMessageCatalog.IsLoaded)
        {
            ExampleCache[property] = examples;
        }
        return examples;
    }

    public static IReadOnlyList<RecentLine> ExampleLines()
    {
        if (s_exampleLines.Length == 0 && LogMessageCatalog.IsLoaded)
        {
            s_exampleLines = [.. ExampleOptions.Select(ExampleLineOf).OfType<RecentLine>()];
        }
        return s_exampleLines;
    }

    private static RecentLine? ExampleLineOf(string property)
    {
        foreach (var rule in RulesFor(property).Where(rule => rule.When is null && rule.ObtainMarker is ObtainMarker.None))
        {
            foreach (var id in rule.LogMessageIds ?? [])
            {
                var game = new GameMessage(id, [], XivChatRelationKind.LocalPlayer, XivChatRelationKind.None);
                if (LogMessageCatalog.IsDistinctive(id) && LogMessageCatalog.ExampleLine(id) is { } text &&
                    NumberDecider.OptionNames(game, rule.Channel, text) is [var only] && string.Equals(only, rule.Name, StringComparison.Ordinal))
                {
                    return new(game, rule.Channel, string.Empty, text, RecentLines.KindOf(game, rule.Channel, [only]));
                }
            }
        }
        return null;
    }

    public static List<PageOptions> OptionsFor(RecentLine line)
    {
        if (OptionsByKind.TryGetValue(line.Kind, out var known))
        {
            return known;
        }

        var names = NumberDecider.OptionNames(line.Game, line.Channel, line.Text)
            .SelectMany(name => new[] { name, name.StartsWith("Show", StringComparison.Ordinal) ? "Hide" + name[4..] : name })
            .ToHashSet(StringComparer.Ordinal);
        List<PageOptions> options = [];
        foreach (var page in All)
        {
            SettingToggle[] toggles = [.. page.Sections.SelectMany(section => section.Toggles).Select(toggle => Only(toggle, names)).OfType<SettingToggle>()];
            if (toggles.Length > 0)
            {
                options.Add(new(toggles, [.. toggles.SelectMany(Flatten).Select(toggle => toggle.Property).Where(names.Contains)]));
            }
        }
        OptionsByKind[line.Kind] = options;
        return options;
    }

    private static SettingToggle? Only(SettingToggle toggle, HashSet<string> names)
    {
        SettingToggle[] children = [.. (toggle.Children ?? []).Select(child => Only(child, names)).OfType<SettingToggle>()];
        return children.Length > 0 ? toggle with { Children = children }
            : names.Contains(toggle.Property) ? toggle with { Children = null }
            : null;
    }

    public static bool IsFiltered(Configuration configuration, SettingsPage page) =>
        page.Switches.Length == 0 || page.Switches.Any(property => IsTicked(configuration, property));

    public static (int Shown, int Total) CountLines(Configuration configuration, SettingsPage page)
    {
        var shown = 0;
        var total = 0;
        foreach (var toggle in page.Sections.SelectMany(section => section.Toggles))
        {
            Count(toggle, true);
        }
        return (shown, total);

        void Count(SettingToggle toggle, bool parentTicked)
        {
            var ticked = parentTicked && IsTicked(configuration, toggle.Property);
            if (DecidesLines(toggle))
            {
                total++;
                var (switches, allGated) = Gating(toggle);
                if (ticked || (allGated && switches.All(property => !IsTicked(configuration, property))))
                {
                    shown++;
                }
            }

            foreach (var child in toggle.Children ?? [])
            {
                Count(child, ticked);
            }
        }
    }

    private static bool DecidesLines(SettingToggle toggle) =>
        (toggle.Property.StartsWith("Show", StringComparison.Ordinal) || IsInverted(toggle.Property)) &&
        !string.Equals(toggle.Property, nameof(Configuration.ShowOnlyPartyMemberRolls), StringComparison.Ordinal) &&
        (toggle.Children is null || RulesFor(toggle.Property).Length > 0);

    public static void DrawPage(SettingsPage page, Configuration configuration)
    {
        if (page.Switches.Length > 0)
        {
            Widgets.Columns(MinColumnWidth, [.. page.Switches.Select(property => (Action)(() => DrawChannelSwitch(configuration, property)))]);
            if (page.Sections.Length == 1)
            {
                UiHelp.DrawDivider();
            }
        }

        if (page.Sections is [{ Toggles.Length: 0, Custom: { } tool }])
        {
            tool(configuration);
            return;
        }

        (int Rows, Action Draw)[] blocks = page.Sections is [var single]
            ? [.. single.Toggles.Select(toggle => (Rows(toggle), (Action)(() => DrawToggle(configuration, toggle, true))))]
            : [.. page.Sections.Select(section => (Rows(section), (Action)(() => DrawSection(page, section, configuration))))];
        var split = SplitAt([.. blocks.Select(block => block.Rows)]);
        Widgets.Columns(MinColumnWidth, () => DrawBlocks(blocks[..split]), () => DrawBlocks(blocks[split..]));
    }

    public static int SplitAt(int[] rows) =>
        Enumerable.Range(1, rows.Length).MinBy(split => Math.Max(rows[..split].Sum(), rows[split..].Sum()));

    private static int Rows(SettingToggle toggle) => Flatten(toggle).Count() * 2;

    private static int Rows(SettingSection section) =>
        section.Toggles.Sum(Rows) + (section.CustomRows?.Invoke() ?? (section.Custom is null ? 0 : 1)) + 1;

    private static void DrawBlocks((int Rows, Action Draw)[] blocks)
    {
        foreach (var (_, draw) in blocks)
        {
            draw();
        }
    }

    private static string? SectionTitle(SettingsPage page, SettingSection section) =>
        OptionalText($"Section_{page.Key}_{section.Key}");

    private static void DrawSection(SettingsPage page, SettingSection section, Configuration configuration)
    {
        if (SectionTitle(page, section) is { } title)
        {
            Widgets.Section(title);
        }
        foreach (var toggle in section.Toggles)
        {
            DrawToggle(configuration, toggle, true);
        }
        section.Custom?.Invoke(configuration);
        ImGuiHelpers.ScaledDummy(0f, 4f);
    }

    public static void DrawChannelSwitch(Configuration configuration, string property)
    {
        DrawSwitch(configuration, property);
        if (!IsTicked(configuration, property))
        {
            ImGui.TextColored(Theme.Warning, Text("Settings_SwitchOffNote"));
        }
    }

    private static void DrawSwitch(Configuration configuration, string property)
    {
        var ticked = IsTicked(configuration, property);
        using (ImRaii.PushId(property))
        using (ImRaii.Group())
        {
            if (Widgets.CheckRow(Label(property), ref ticked, OptionalText($"Setting_{property}_Help")))
            {
                SetTicked(configuration, new SettingToggle(property), ticked);
                configuration.OnSettingChanged();
            }
        }
        DrawHighlight(property);
    }

    public static void DrawToggle(Configuration configuration, SettingToggle toggle, bool parentTicked)
    {
        var ticked = IsTicked(configuration, toggle.Property);
        var (switches, allGated) = Gating(toggle);
        string[] offSwitches = [.. switches.Where(property => !IsTicked(configuration, property))];
        var dim = !parentTicked || (allGated && offSwitches.Length == switches.Length);

        using (ImRaii.PushStyle(ImGuiStyleVar.Alpha, ImGui.GetStyle().Alpha * 0.5f, dim))
        using (ImRaii.PushId(toggle.Property))
        using (ImRaii.Group())
        {
            var line = InlineLine(toggle.Property) is { } text ? Fit(text, Widgets.Available - TickBoxSpace * ImGuiHelpers.GlobalScale) : null;
            if (Widgets.CheckRow(Label(toggle.Property), ref ticked, warning: line))
            {
                SetTicked(configuration, toggle, ticked);
                configuration.OnSettingChanged();
                toggle.OnChanged?.Invoke(configuration, ticked);
            }
        }

        if (ImGui.IsItemHovered())
        {
            DrawTooltip(toggle.Property, offSwitches, !parentTicked);
        }
        DrawHighlight(toggle.Property);

        if (toggle.Children is not { Length: > 0 } children)
        {
            return;
        }

        ImGui.Indent();
        foreach (var child in children)
        {
            DrawToggle(configuration, child, parentTicked && ticked);
        }
        ImGui.Unindent();
    }

    private static readonly HashSet<uint> SharedNumbers =
    [
        .. Rules.AllRules
            .SelectMany(rule => (rule.LogMessageIds ?? []).Select(id => (Id: id, Option: rule.Name.StartsWith("Show", StringComparison.Ordinal) || rule.Name.StartsWith("Hide", StringComparison.Ordinal) ? rule.Name[4..] : rule.Name)))
            .Distinct()
            .GroupBy(pair => pair.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
    ];

    public static bool IsSharedNumber(string property, uint id) =>
        SharedNumbers.Contains(id) || RulesFor(property).Any(rule => rule.When is not null && rule.LogMessageIds!.Contains(id));

    public static string? InlineLine(string property) =>
        OptionalText($"Setting_{property}_Help") ??
        Examples(property).Lines.FirstOrDefault(line => !IsSharedNumber(property, line.Id))?.Text;

    public static string Fit(string text, float width)
    {
        text = text.ReplaceLineEndings(" ");
        if (ImGui.CalcTextSize(text).X <= width)
        {
            return text;
        }

        int low = 0, high = text.Length;
        while (low < high)
        {
            var mid = (low + high + 1) / 2;
            if (ImGui.CalcTextSize(text[..mid] + "...").X <= width)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }
        return text[..low].TrimEnd() + "...";
    }

    private static void DrawTooltip(string property, string[] offSwitches, bool parentOff)
    {
        var (examples, otherIds) = Examples(property);
        var help = OptionalText($"Setting_{property}_Help");
        if (examples.Length == 0 && otherIds.Length == 0 && offSwitches.Length == 0 && !parentOff && help is null)
        {
            return;
        }

        using var tooltip = ImRaii.Tooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 32f);
        if (help is not null)
        {
            ImGui.TextWrapped(help);
        }
        if (parentOff)
        {
            ImGui.TextDisabled(Text("Settings_ParentOffNote"));
        }
        foreach (var off in offSwitches)
        {
            ImGui.TextColored(Theme.Warning, string.Format(CultureInfo.CurrentCulture, Text("Settings_ChannelOffNote"), Label(off)));
        }
        if (examples.Length > 0)
        {
            if (help is not null)
            {
                ImGui.Spacing();
            }
            ImGui.TextColored(Theme.Colors.Accent.Heading, Text("Settings_ExamplesHeader"));
            foreach (var example in examples)
            {
                ImGui.TextDisabled($"#{example.Id}");
                ImGui.SameLine();
                ImGui.TextWrapped(IsSharedNumber(property, example.Id) ? $"{example.Text} {Text("Settings_SharedTag")}" : example.Text);
            }
        }
        if (otherIds.Length > 0)
        {
            ImGui.TextDisabled($"{Text("Settings_MoreNumbers")} {string.Join(", ", otherIds.Select(id =>
                IsSharedNumber(property, id) ? $"#{id} {Text("Settings_SharedTag")}" : $"#{id}"))}");
        }
        if (examples.Length > 0 || otherIds.Length > 0)
        {
            ImGui.Spacing();
            ImGui.TextDisabled(Text("Settings_NumbersHint"));
            if (examples.Select(example => example.Id).Concat(otherIds).Any(id => IsSharedNumber(property, id)))
            {
                ImGui.TextColored(Theme.Warning, Text("Settings_SharedNumbersHint"));
            }
        }
        ImGui.PopTextWrapPos();
    }

    private static void DrawHighlight(string property)
    {
        if (!string.Equals(Highlight, property, StringComparison.Ordinal))
        {
            return;
        }

        var now = ImGui.GetTime();
        if (s_highlightStart < 0)
        {
            s_highlightStart = now;
            ImGui.SetScrollHereY(0.3f);
        }

        var elapsed = now - s_highlightStart;
        if (elapsed > HighlightSeconds)
        {
            Highlight = null;
            return;
        }

        var color = Theme.Colors.Accent.Bright with { W = (float)(1 - elapsed / HighlightSeconds) };
        var pad = new Vector2(3f, 1f);
        ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin() - pad, ImGui.GetItemRectMax() + pad,
            ImGui.ColorConvertFloat4ToU32(color), 2f, ImDrawFlags.None, 2f);
    }
}
