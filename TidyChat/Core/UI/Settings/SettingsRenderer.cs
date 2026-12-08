using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using System.Numerics;
using System.Reflection;
namespace TidyChat.Settings.UI;

internal sealed record SettingToggle(string Property, SettingToggle[]? Children = null, string? Mirror = null,
    Action<Configuration, bool>? OnChanged = null);

internal sealed record SettingSection(string Key, SettingToggle[] Toggles, Action<Configuration>? Custom = null);

internal sealed record SettingExample(uint Id, string Text);

internal sealed record SettingsPage(string Group, string Key, string[] Switches, SettingSection[] Sections);

internal static partial class SettingsPages
{
    public static readonly string[] Groups = ["Start", "Channels", "Content", "Tools"];

    private const int MaxExamples = 6;
    private const double HighlightSeconds = 2.0;
    private static readonly Vector4 Heading = new(0.85f, 0.72f, 0.35f, 1f);
    private static readonly Vector4 Warning = new(1f, 0.78f, 0.25f, 1f);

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

    private static IEnumerable<SettingToggle> Flatten(SettingToggle toggle) =>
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

    public static void DrawPage(SettingsPage page, Configuration configuration)
    {
        DrawPageHeader(page);

        if (page.Switches.Length > 0)
        {
            Panel.Begin("switches");
            foreach (var property in page.Switches)
            {
                DrawSwitch(configuration, property);
                if (!IsTicked(configuration, property))
                {
                    using (ImRaii.PushColor(ImGuiCol.Text, Warning))
                    {
                        ImGui.TextWrapped(Text("Settings_SwitchOffNote"));
                    }
                }
            }
            Panel.End();
        }

        foreach (var section in page.Sections)
        {
            var panels = section.Toggles.Length > 0 ||
                         (page.Group is not "Tools" && !string.Equals(page.Key, "Overview", StringComparison.Ordinal));
            if (panels)
            {
                Panel.Begin(section.Key);
            }
            if (OptionalText($"Section_{page.Key}_{section.Key}") is { } title)
            {
                ImGui.TextColored(Heading, title);
                ImGuiHelpers.ScaledDummy(0f, 2f);
            }

            foreach (var toggle in section.Toggles)
            {
                DrawToggle(configuration, toggle, true);
            }

            section.Custom?.Invoke(configuration);
            if (panels)
            {
                Panel.End();
            }
        }
    }

    private static void DrawPageHeader(SettingsPage page)
    {
        ImGui.SetWindowFontScale(1.2f);
        ImGui.TextColored(RelicTheme.GoldBright, Text("Page_" + page.Key));
        ImGui.SetWindowFontScale(1f);
        if (OptionalText("PageInfo_" + page.Key) is { } info)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, RelicTheme.Slate))
            {
                ImGui.TextWrapped(info);
            }
        }
        if (page.Group is "Channels" or "Content")
        {
            ImGui.TextDisabled(Text("Settings_TickMeansShows"));
        }
        ImGuiHelpers.ScaledDummy(0f, 6f);
    }

    public static void DrawSwitch(Configuration configuration, string property)
    {
        var ticked = IsTicked(configuration, property);
        if (ImGui.Checkbox($"{Label(property)}##{property}", ref ticked))
        {
            SetTicked(configuration, new SettingToggle(property), ticked);
            configuration.OnSettingChanged();
        }
        DrawHighlight(property);
        DrawHelp(property);
    }

    private static void DrawToggle(Configuration configuration, SettingToggle toggle, bool parentTicked)
    {
        var ticked = IsTicked(configuration, toggle.Property);
        var (switches, allGated) = Gating(toggle);
        string[] offSwitches = [.. switches.Where(property => !IsTicked(configuration, property))];
        var dim = !parentTicked || (allGated && offSwitches.Length == switches.Length);

        using (ImRaii.PushStyle(ImGuiStyleVar.Alpha, ImGui.GetStyle().Alpha * 0.5f, dim))
        {
            ImGui.BeginGroup();
            if (ImGui.Checkbox($"{Label(toggle.Property)}##{toggle.Property}", ref ticked))
            {
                SetTicked(configuration, toggle, ticked);
                configuration.OnSettingChanged();
                toggle.OnChanged?.Invoke(configuration, ticked);
            }
            DrawInlineLine(toggle.Property);
            ImGui.EndGroup();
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

    private static void DrawInlineLine(string property)
    {
        if (InlineLine(property) is not { } line)
        {
            return;
        }

        var style = ImGui.GetStyle();
        var offset = ImGui.GetFrameHeight() + style.ItemInnerSpacing.X;
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - style.ItemSpacing.Y * 0.5f);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + offset);
        ImGui.TextDisabled(Fit(line, ImGui.GetContentRegionAvail().X - offset));
    }

    private static string Fit(string text, float width)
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

    private static void DrawHelp(string property)
    {
        if (OptionalText($"Setting_{property}_Help") is { } help)
        {
            ImGui.SameLine();
            ImGuiComponents.HelpMarker(help);
        }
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
            ImGui.TextColored(Warning, string.Format(CultureInfo.CurrentCulture, Text("Settings_ChannelOffNote"), Label(off)));
        }
        if (examples.Length > 0)
        {
            if (help is not null)
            {
                ImGui.Spacing();
            }
            ImGui.TextColored(Heading, Text("Settings_ExamplesHeader"));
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
                ImGui.TextColored(Warning, Text("Settings_SharedNumbersHint"));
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

        var color = RelicTheme.GoldBright with { W = (float)(1 - elapsed / HighlightSeconds) };
        var pad = new Vector2(3f, 1f);
        ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin() - pad, ImGui.GetItemRectMax() + pad,
            ImGui.ColorConvertFloat4ToU32(color), 3f, ImDrawFlags.None, 2f);
    }
}
