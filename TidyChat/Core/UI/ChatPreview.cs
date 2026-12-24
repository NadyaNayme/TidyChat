using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Genesis;
using System.Numerics;
using TidyChat.Pipeline;
namespace TidyChat.Settings.UI;

internal sealed class ChatPreview(Configuration configuration)
{
    private const int MaxRows = 8;
    private const int MaxOtherLines = 3;
    private const float MaxHeightShare = 0.4f;
    private const float Gap = 8f;

    private string? selected;
    private bool folded;
    private bool wasBusy;
    private string? openPageKey;

    public void Draw(ChatPipeline pipeline, bool searching, string? openPage)
    {
        openPageKey = searching ? null : openPage;
        var busy = searching || openPage is not null;
        if (wasBusy != busy)
        {
            wasBusy = busy;
            folded = busy;
        }

        var examples = pipeline.Recent.Newest.Count == 0;
        var lines = examples ? SettingsPages.ExampleLines() : pipeline.Recent.Newest;
        if (lines.Count == 0)
        {
            return;
        }

        DrawTitle(examples);
        if (!folded)
        {
            DrawRows(pipeline, lines);
            ImGui.Spacing();
            if (lines.FirstOrDefault(line => string.Equals(line.Kind, selected, StringComparison.Ordinal)) is { } line)
            {
                DrawDetails(pipeline, line);
            }
            else
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Text("Preview_Hint"));
                ImGui.PopTextWrapPos();
            }
        }
        ImGui.Spacing();
    }

    private void DrawTitle(bool examples)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var height = ImGui.GetFrameHeight();
        var start = ImGui.GetCursorPos();
        var width = Widgets.Available;
        if (Widgets.ListRow("##previewTitle", height, false))
        {
            folded = !folded;
        }
        var next = ImGui.GetCursorPos();

        var textY = start.Y + (height - ImGui.GetTextLineHeight()) / 2f;
        ImGui.SetCursorPos(new(start.X + Gap * scale / 2f, textY));
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            ImGui.TextColored(Theme.Colors.Muted, (folded ? FontAwesomeIcon.AngleRight : FontAwesomeIcon.AngleDown).ToIconString());
        }
        var title = SettingsPages.Text("Preview_Title");
        var titleX = start.X + Gap * scale / 2f + ImGui.GetFontSize() * 1.4f;
        ImGui.SetCursorPos(new(titleX, textY));
        ImGui.TextColored(Theme.Colors.Accent.Heading, title);
        if (examples)
        {
            var left = titleX + ImGui.CalcTextSize(title).X + Gap * scale;
            ImGui.SetCursorPos(new(left, textY));
            ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Fit(SettingsPages.Text("Preview_Examples"), start.X + width - left));
        }
        ImGui.SetCursorPos(next);
    }

    private void DrawRows(ChatPipeline pipeline, IReadOnlyList<RecentLine> lines)
    {
        var rowHeight = ImGui.GetTextLineHeight() + 6f * ImGuiHelpers.GlobalScale;
        var height = Math.Min(rowHeight * Math.Min(lines.Count, MaxRows), Math.Max(rowHeight * 3f, ImGui.GetContentRegionAvail().Y * MaxHeightShare));
        using var background = ImRaii.PushColor(ImGuiCol.ChildBg, Theme.Colors.Panel);
        using var child = ImRaii.Child("##previewRows", new Vector2(0f, height));
        if (!child)
        {
            return;
        }

        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);
        foreach (var line in lines)
        {
            DrawRow(pipeline, line, rowHeight);
        }
    }

    private void DrawRow(ChatPipeline pipeline, RecentLine line, float height)
    {
        using var id = ImRaii.PushId(line.Kind);
        var isSelected = string.Equals(line.Kind, selected, StringComparison.Ordinal);
        var start = ImGui.GetCursorScreenPos();
        var width = Widgets.Available;
        if (Widgets.ListRow("##line", height, isSelected))
        {
            selected = isSelected ? null : line.Kind;
        }
        if (!ImGui.IsItemVisible())
        {
            return;
        }

        var hovered = ImGui.IsItemHovered();
        var hidden = pipeline.HidesNow(line);
        var pad = Gap * ImGuiHelpers.GlobalScale;
        var count = line.Count > 1 ? $"x{line.Count}" : string.Empty;
        var countWidth = ImGui.CalcTextSize(count).X;
        var text = SettingsPages.Fit(line.Text, width - countWidth - pad * 3f);
        var position = start + new Vector2(pad, (height - ImGui.GetTextLineHeight()) / 2f);
        var color = ImGui.GetColorU32(isSelected ? Theme.Colors.Accent.Main : hidden ? Theme.Colors.Muted : Theme.Colors.Text);
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddText(position, color, text);
        if (hidden)
        {
            var middle = position + new Vector2(0f, ImGui.GetTextLineHeight() / 2f);
            drawList.AddLine(middle, middle + new Vector2(ImGui.CalcTextSize(text).X, 0f), color, ImGuiHelpers.GlobalScale);
        }
        drawList.AddText(new(start.X + width - pad - countWidth, position.Y), ImGui.GetColorU32(Theme.Colors.Muted), count);

        if (hovered && text.Length != line.Text.Length)
        {
            using var tooltip = ImRaii.Tooltip();
            ImGui.PushTextWrapPos(ImGui.GetFontSize() * 26f);
            ImGui.TextUnformatted(line.Text);
            ImGui.PopTextWrapPos();
        }
    }

    private void DrawDetails(ChatPipeline pipeline, RecentLine line)
    {
        using var card = Widgets.Card();
        using var wrap = ImRaii.TextWrapPos(ImGui.GetCursorPosX() + Widgets.Available);
        var hidden = pipeline.HidesNow(line);
        ImGui.TextUnformatted(line.Text);
        ImGui.TextColored(Theme.Colors.Muted, $"{SettingsPages.Text(hidden ? "Preview_Hidden" : "Preview_Shown")}  #{line.Game.Id}");
        ImGui.Spacing();

        if (!hidden && line.HiddenAsRepeat && configuration.ChatHistoryFilter)
        {
            ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Text("Preview_ByHistory"));
            DrawOpenButton("ChatHistory");
        }

        var ownFilter = OwnFilter(configuration, line.Game.Id);
        if (ownFilter is null && pipeline.DecidingFilter(line) is not null)
        {
            ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Text("Preview_ByFilter"));
            DrawOpenButton("CustomFilters");
        }

        var options = SettingsPages.OptionsFor(line);
        if (SettingsPages.ChannelSwitch(line.Channel) is { } channelSwitch && !SettingsPages.IsTicked(configuration, channelSwitch))
        {
            SettingsPages.DrawChannelSwitch(configuration, channelSwitch);
        }
        SettingsCustomControls.Currency(configuration, line);
        foreach (var option in options.SelectMany(page => page.Toggles))
        {
            SettingsPages.DrawToggle(configuration, option, true);
        }

        if (options.Count > 0)
        {
            DrawOtherLines(line, options);
        }

        if (ownFilter is not null || (options.Count == 0 && !SettingsCustomControls.IsCurrency(line)))
        {
            DrawFilterButton(line.Game.Id, ownFilter, hidden);
        }
    }

    private static void DrawOtherLines(RecentLine line, List<PageOptions> options)
    {
        var others = options.SelectMany(page => page.Properties)
            .Where(property => SettingsPages.RulesFor(property).All(rule => rule.When is null && rule.ObtainMarker is ObtainMarker.None))
            .SelectMany(property => SettingsPages.Examples(property).Lines)
            .Where(example => example.Id != line.Game.Id)
            .DistinctBy(example => example.Id)
            .Take(MaxOtherLines).ToList();
        if (others.Count == 0)
        {
            return;
        }

        ImGui.Spacing();
        ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Text("Preview_AlsoCovers"));
        foreach (var example in others)
        {
            ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Fit(example.Text, Widgets.Available));
        }
        ImGui.Spacing();
    }

    private void DrawFilterButton(uint id, PlayerName? ownFilter, bool hidden)
    {
        if (ownFilter is null)
        {
            ImGui.TextColored(Theme.Colors.Muted, SettingsPages.Text("Preview_NoOption"));
        }
        var label = SettingsPages.Text(ownFilter is not null ? "Preview_RemoveFilter" : hidden ? "Preview_AlwaysShow" : "Preview_AlwaysHide");
        if (ownFilter is null ? Widgets.PrimaryButton(label) : ImGui.Button(label))
        {
            ToggleOwnFilter(configuration, id, hidden);
            configuration.OnSettingChanged();
        }
    }

    private void DrawOpenButton(string pageKey)
    {
        if (string.Equals(pageKey, openPageKey, StringComparison.Ordinal))
        {
            return;
        }

        if (ImGui.Button($"{string.Format(CultureInfo.CurrentCulture, SettingsPages.Text("Preview_Open"), SettingsPages.Text("Page_" + pageKey))}##open{pageKey}"))
        {
            SettingsPages.Focus(pageKey, null);
        }
    }

    private static PlayerName? OwnFilter(Configuration configuration, uint id) =>
        configuration.Whitelist.FirstOrDefault(entry => string.Equals(entry.FirstName, $"#{id}", StringComparison.Ordinal));

    internal static void ToggleOwnFilter(Configuration configuration, uint id, bool show)
    {
        if (OwnFilter(configuration, id) is { } existing)
        {
            configuration.Whitelist.Remove(existing);
        }
        else
        {
            configuration.Whitelist.Insert(0, new PlayerName { FirstName = $"#{id}", AllowMessage = show });
        }
    }
}
