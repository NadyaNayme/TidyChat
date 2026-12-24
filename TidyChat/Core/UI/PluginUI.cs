using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Genesis;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using TidyChat.Settings.Search;
using TidyChat.Settings.Tabs;
namespace TidyChat.Settings.UI;

internal class PluginUI : ThemedWindow, IDisposable
{
    private const float MinWindowHeight = 400f;
    private const float MinContentWidth = 380f;
    private const float BarWidth = 90f;
    private const float TopicGap = 8f;
    private const float MinTopicsHeight = 120f;

    private const string WindowId = "TidyChat";

    private static float ChevronWidth => ImGui.GetFontSize() * 1.4f;

    private static readonly Dictionary<string, FontAwesomeIcon> PageIcons = new(StringComparer.Ordinal)
    {
        ["Look"] = FontAwesomeIcon.PaintBrush,
        ["System"] = FontAwesomeIcon.Cog,
        ["Progress"] = FontAwesomeIcon.ChartLine,
        ["Loot"] = FontAwesomeIcon.Coins,
        ["Crafting"] = FontAwesomeIcon.Hammer,
        ["Gathering"] = FontAwesomeIcon.Leaf,
        ["Emotes"] = FontAwesomeIcon.Smile,
        ["Party"] = FontAwesomeIcon.Users,
        ["DeepDungeons"] = FontAwesomeIcon.Dungeon,
        ["Exploration"] = FontAwesomeIcon.Compass,
        ["Retainers"] = FontAwesomeIcon.Store,
        ["FreeCompany"] = FontAwesomeIcon.Flag,
        ["Gear"] = FontAwesomeIcon.Tshirt,
        ["GoldSaucer"] = FontAwesomeIcon.Dice,
        ["Cosmic"] = FontAwesomeIcon.Rocket,
        ["CustomFilters"] = FontAwesomeIcon.Filter,
        ["Highlights"] = FontAwesomeIcon.Highlighter,
        ["ChatHistory"] = FontAwesomeIcon.History,
        ["Troubleshooting"] = FontAwesomeIcon.Bug
    };

    private readonly Configuration configuration;
    private readonly ChatPreview preview;
    private string? cachedCultureName;

    private float cachedLayoutScale = -1f;
    private float? cachedTopicWidth;
    private SettingsPage? openPage;
    private bool scrollToOpenPage;
    public PluginUI(Configuration configuration) : base($"Tidy Chat###{WindowId}")
    {
        this.configuration = configuration;
        preview = new(configuration);
        Theme.SetPunishLook(null);
        Size = new Vector2(720f, 800f);
        SizeCondition = ImGuiCond.FirstUseEver;

        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Heart,
            ShowTooltip = () => ImGui.SetTooltip(Languages.ConfigWindow_KofiTitleBarTooltip),
            Click = _ => Process.Start(new ProcessStartInfo
            {
                FileName = "https://ko-fi.com/kagekazu",
                UseShellExecute = true
            })
        });
    }

    public void Dispose() { }

    public void InvalidateLayoutCache()
    {
        cachedLayoutScale = -1f;
        cachedCultureName = null;
        cachedTopicWidth = null;
    }

    public override void OnClose()
    {
        WhitelistTab.CommitPending(configuration);
        configuration.PersistIfDirty();
        base.OnClose();
    }

    public override void PreDraw()
    {
        var theme = configuration.SelectedTheme ?? (configuration.UseDalamudTheme ? ThemeChoice.Dalamud : ThemeChoice.Kage);
        if (Theme.Choice != theme)
        {
            Theme.Choice = theme;
            InvalidateLayoutCache();
        }

        base.PreDraw();
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new(GetMinimumWindowWidth(), MinWindowHeight),
            MaximumSize = new(10000f, 10000f)
        };
    }

    protected override void DrawContent()
    {
        DrawTitleBarVersion(TitleBarButtons.Count, AllowPinning || AllowClickthrough);

        DrawThemeDots();
        SettingsSearch.DrawSearchBar(Widgets.Available - Widgets.ThemeDotsWidth - (ImGui.GetStyle().ItemSpacing.X * 2f));
        ImGui.Spacing();

        if (SettingsSearch.IsActive || !string.Equals(openPage?.Key, "CustomFilters", StringComparison.Ordinal))
        {
            WhitelistTab.CommitPending(configuration);
        }

        if (SettingsPages.RequestedPage is { } requested)
        {
            openPage = SettingsPages.All.FirstOrDefault(page => string.Equals(page.Key, requested, StringComparison.Ordinal)) ?? openPage;
            scrollToOpenPage = true;
            SettingsPages.RequestedPage = null;
        }

        preview.Draw(TidyChatPlugin.Instance!._chat, SettingsSearch.IsActive, openPage?.Key);

        if (SettingsSearch.IsActive)
        {
            SettingsSearchIndex.DrawResults();
            return;
        }

        using var topics = ImRaii.Child("##tidychatTopics", new Vector2(0f, Math.Max(ImGui.GetContentRegionAvail().Y, MinTopicsHeight * ImGuiHelpers.GlobalScale)));
        using (ImRaii.PushColor(ImGuiCol.Text, Theme.Colors.Muted))
        {
            ImGui.TextWrapped(SettingsPages.Text("Settings_TickMeansShows"));
        }
        foreach (var group in SettingsPages.Groups)
        {
            DrawGroup(group);
        }
        SettingsCustomControls.Footer(configuration);
    }

    private void DrawThemeDots()
    {
        var start = ImGui.GetCursorPos();
        ImGui.SetCursorPos(new(start.X + Widgets.Available - Widgets.ThemeDotsWidth, start.Y + (5f * ImGuiHelpers.GlobalScale)));
        if (Widgets.ThemeDots(choice => choice == ThemeChoice.Dalamud
                ? SettingsPages.Text("DalamudThemeTooltip")
                : string.Format(CultureInfo.CurrentCulture, SettingsPages.Text("ThemeTooltip"), choice)))
        {
            configuration.SelectedTheme = Theme.Choice;
            configuration.OnSettingChanged();
            InvalidateLayoutCache();
        }

        ImGui.SetCursorPos(start);
    }

    private void DrawGroup(string group)
    {
        using var card = Widgets.Card(SettingsPages.Text("Group_" + group));
        foreach (var page in SettingsPages.All.Where(page => string.Equals(page.Group, group, StringComparison.Ordinal)))
        {
            var isOpen = page == openPage;
            DrawTopic(page);
            if (isOpen)
            {
                using var indent = ImRaii.PushIndent(12f * ImGuiHelpers.GlobalScale, false);
                ImGuiHelpers.ScaledDummy(0f, 2f);
                SettingsPages.DrawPage(page, configuration);
                ImGuiHelpers.ScaledDummy(0f, 8f);
            }
        }
    }

    private void DrawTopic(SettingsPage page)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var isOpen = page == openPage;
        var tile = ImGui.GetFrameHeight();
        var height = tile + 4f * scale;
        var start = ImGui.GetCursorPos();
        var screen = ImGui.GetCursorScreenPos();
        var width = Widgets.Available;

        if (Widgets.ListRow(page.Key, height, false))
        {
            if (isOpen)
            {
                openPage = null;
            }
            else
            {
                SettingsPages.Focus(page.Key, null);
            }
        }
        if (isOpen && scrollToOpenPage)
        {
            ImGui.SetScrollHereY(0f);
            scrollToOpenPage = false;
        }
        if (!isOpen && ImGui.IsItemHovered() && SettingsPages.OptionalText("PageInfo_" + page.Key) is { } info)
        {
            using var tooltip = ImRaii.Tooltip();
            ImGui.PushTextWrapPos(ImGui.GetFontSize() * 26f);
            ImGui.TextUnformatted(info);
            ImGui.PopTextWrapPos();
        }
        var next = ImGui.GetCursorPos();

        var textY = start.Y + (height - ImGui.GetTextLineHeight()) / 2f;
        var left = TopicGap * scale / 2f;
        ImGui.SetCursorPos(new(start.X + left, textY));
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            ImGui.TextColored(isOpen ? Theme.Colors.Accent.Main : Theme.Colors.Muted,
                (isOpen ? FontAwesomeIcon.AngleDown : FontAwesomeIcon.AngleRight).ToIconString());
        }
        left += ChevronWidth;
        Widgets.DrawIconTile(PageIcons[page.Key], screen + new Vector2(left, (height - tile) / 2f), tile, isOpen ? 1f : 0f);
        left += tile + TopicGap * scale;
        ImGui.SetCursorPos(new(start.X + left, textY));
        ImGui.TextColored(isOpen ? Theme.Colors.Accent.Main : Theme.Colors.Text, SettingsPages.Text("Page_" + page.Key));

        if (!string.Equals(page.Group, "Tools", StringComparison.Ordinal))
        {
            DrawSummary(page, start.X + width, textY, width);
        }
        ImGui.SetCursorPos(next);
    }

    private void DrawSummary(SettingsPage page, float right, float textY, float width)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var filtered = SettingsPages.IsFiltered(configuration, page);
        var (shown, total) = SettingsPages.CountLines(configuration, page);
        right -= TopicGap * scale / 2f;
        if (width >= GetTopicWidth() + (BarWidth + TopicGap) * scale)
        {
            right -= BarWidth * scale;
            ImGui.SetCursorPos(new(right, textY + ImGui.GetTextLineHeight() / 2f - 2f * scale));
            Widgets.Bar(filtered ? shown / (float)total : 0f, BarWidth * scale, page == openPage ? Theme.Colors.Accent.Main : Theme.Colors.Muted);
            right -= TopicGap * scale;
        }

        var summary = filtered ? CountText(shown, total) : SettingsPages.Text("Settings_NotFiltered");
        ImGui.SetCursorPos(new(right - ImGui.CalcTextSize(summary).X, textY));
        ImGui.TextColored(Theme.Colors.Muted, summary);
    }

    private static string CountText(int shown, int total) =>
        string.Format(CultureInfo.CurrentCulture, SettingsPages.Text("Settings_LinesShown"), shown, total);

    private float GetTopicWidth()
    {
        InvalidateLayoutCacheIfNeeded();
        return cachedTopicWidth ??= ChevronWidth + ImGui.GetFrameHeight() + TopicGap * ImGuiHelpers.GlobalScale * 4f
                                    + SettingsPages.All.Max(page => ImGui.CalcTextSize(SettingsPages.Text("Page_" + page.Key)).X)
                                    + Math.Max(ImGui.CalcTextSize(CountText(88, 88)).X, ImGui.CalcTextSize(SettingsPages.Text("Settings_NotFiltered")).X);
    }

    // Dalamud scales SizeConstraints itself
    private float GetMinimumWindowWidth()
    {
        var style = ImGui.GetStyle();
        var search = ImGui.CalcTextSize(Languages.ConfigWindow_SearchPlaceholder).X + style.FramePadding.X * 2f + Widgets.ThemeDotsWidth + style.ItemSpacing.X * 2f;
        var topics = GetTopicWidth() + Widgets.CardPadding * 2f + style.ScrollbarSize;
        return Math.Max(MinContentWidth, (Math.Max(search, topics) + style.WindowPadding.X * 2f) / ImGuiHelpers.GlobalScale);
    }

    private void InvalidateLayoutCacheIfNeeded()
    {
        var layoutScale = ImGuiHelpers.GlobalScale * ImGui.GetIO().FontGlobalScale;
        var cultureName = Languages.Culture?.Name ?? string.Empty;

        if (Math.Abs(cachedLayoutScale - layoutScale) < 0.001f &&
            string.Equals(cachedCultureName, cultureName, StringComparison.Ordinal))
        {
            return;
        }

        cachedLayoutScale = layoutScale;
        cachedCultureName = cultureName;
        cachedTopicWidth = null;
    }

    private static void DrawTitleBarVersion(int customTitleBarButtonCount, bool showAdditionalOptionsButton)
    {
        var windowPos = ImGui.GetWindowPos();
        var windowSize = ImGui.GetWindowSize();
        if (windowSize.X <= 0f || windowSize.Y <= 0f)
        {
            return;
        }

        var text = GetVersionLabel();
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var textSize = ImGui.CalcTextSize(text);
        var style = ImGui.GetStyle();
        var buttonSize = ImGui.GetFontSize();
        var padRight = style.FramePadding.X + buttonSize + style.ItemInnerSpacing.X;

        if (style.WindowMenuButtonPosition == ImGuiDir.Right)
        {
            padRight += buttonSize + style.ItemInnerSpacing.X;
        }

        var extraButtons = customTitleBarButtonCount + (showAdditionalOptionsButton ? 1 : 0);
        padRight += extraButtons * (buttonSize + style.ItemInnerSpacing.X);
        padRight += style.ItemInnerSpacing.X;

        var position = new Vector2(
            windowPos.X + windowSize.X - padRight - textSize.X,
            windowPos.Y + style.FramePadding.Y);

        var drawList = ImGui.GetWindowDrawList();
        drawList.PushClipRect(windowPos, windowPos + windowSize, false);
        drawList.AddText(
            ImGui.GetFont(),
            ImGui.GetFontSize(),
            position,
            ImGui.ColorConvertFloat4ToU32(Theme.Colors.Muted),
            text);
        drawList.PopClipRect();
    }

    private static string GetVersionLabel()
    {
        var manifestVersion = TidyChatPlugin.PluginInterface.Manifest.AssemblyVersion;
        if (manifestVersion is not null)
        {
            return "v" + FormatVersion(manifestVersion);
        }

        var assemblyVersion = Assembly.GetExecutingAssembly().GetName().Version;
        return assemblyVersion is not null ? "v" + FormatVersion(assemblyVersion) : "v?.?.?.?";
    }

    private static string FormatVersion(Version version) =>
        version.Revision >= 0 ? version.ToString(4) : version.ToString(3);
}
