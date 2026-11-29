using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using TidyChat.Settings.Search;
using TidyChat.Settings.Tabs;
namespace TidyChat.Settings.UI;

internal class PluginUI : Window, IDisposable
{
    private const float MinWindowHeight = 400f;
    private const float MinContentWidth = 380f;
    private const float WindowChromePadding = 28f;
    private const float SidebarExtraPadding = 12f;

    private const string WindowId = "TidyChat";

    private static float IconColumnWidth => ImGui.GetFontSize() * 1.5f;

    private static readonly Dictionary<string, FontAwesomeIcon> PageIcons = new(StringComparer.Ordinal)
    {
        ["Overview"] = FontAwesomeIcon.Home,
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
    private bool appliedDefaultWidth;
    private string? cachedCultureName;

    private float cachedLayoutScale = -1f;
    private float? cachedMinWindowWidth;
    private SettingsPage selectedPage = SettingsPages.All[0];
    public PluginUI(Configuration configuration) : base($"Tidy Chat###{WindowId}")
    {
        this.configuration = configuration;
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
        cachedMinWindowWidth = null;
    }

    public override void OnClose()
    {
        WhitelistTab.CommitPending(configuration);
        configuration.PersistIfDirty();
        base.OnClose();
    }

    public override void PostDraw() => RelicTheme.Pop();

    public override void PreDraw()
    {
        RelicTheme.Push();
        var minWidth = GetMinimumWindowWidth();

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new(minWidth, MinWindowHeight),
            MaximumSize = new(10000f, 10000f)
        };

        ImGui.SetNextWindowSizeConstraints(
            new(minWidth, MinWindowHeight),
            new(10000f, 10000f));

        if (!appliedDefaultWidth && SizeCondition == ImGuiCond.FirstUseEver)
        {
            Size = new Vector2(minWidth, MinWindowHeight);
            appliedDefaultWidth = true;
        }

        var size = Size ?? new Vector2(minWidth, MinWindowHeight);
        if (size.X < minWidth)
        {
            Size = new Vector2(minWidth, Math.Max(size.Y, MinWindowHeight));
        }
    }

    public override void Draw()
    {
        DrawTitleBarVersion(TitleBarButtons.Count, AllowPinning || AllowClickthrough);

        SettingsSearch.DrawSearchBar();
        ImGui.Spacing();

        if (SettingsSearch.IsActive || !string.Equals(selectedPage.Key, "CustomFilters", StringComparison.Ordinal))
        {
            WhitelistTab.CommitPending(configuration);
        }

        if (SettingsSearch.IsActive)
        {
            SettingsSearchIndex.DrawResults(configuration);
            return;
        }

        if (SettingsPages.RequestedPage is { } requested)
        {
            selectedPage = SettingsPages.All.FirstOrDefault(page => string.Equals(page.Key, requested, StringComparison.Ordinal)) ?? selectedPage;
            SettingsPages.RequestedPage = null;
        }

        var sidebarWidth = GetSidebarWidth();
        var avail = ImGui.GetContentRegionAvail();

        using (ImRaii.Child("##tidychatConfigSidebar", new(sidebarWidth, avail.Y), true))
        {
            using (ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(0f, 2f)))
            {
                foreach (var group in SettingsPages.Groups)
                {
                    if (!string.Equals(group, SettingsPages.Groups[0], StringComparison.Ordinal))
                    {
                        ImGuiHelpers.ScaledDummy(0f, 10f);
                    }
                    ImGui.TextDisabled(SettingsPages.Text("Group_" + group));
                    foreach (var page in SettingsPages.All.Where(page => string.Equals(page.Group, group, StringComparison.Ordinal)))
                    {
                        var startX = ImGui.GetCursorPosX();
                        if (ImGui.Selectable($"##page{page.Key}", selectedPage == page,
                                ImGuiSelectableFlags.None, new(sidebarWidth - ImGui.GetStyle().WindowPadding.X * 2f, 0f)))
                        {
                            selectedPage = page;
                        }
                        if (PageIcons.TryGetValue(page.Key, out var icon))
                        {
                            ImGui.SameLine(startX);
                            using (ImRaii.PushFont(UiBuilder.IconFont))
                            {
                                ImGui.TextColored(RelicTheme.Gold, icon.ToIconString());
                            }
                        }
                        ImGui.SameLine(startX + IconColumnWidth);
                        ImGui.TextUnformatted(SettingsPages.Text("Page_" + page.Key));
                    }
                }
            }
        }

        ImGui.SameLine(0f, ImGui.GetStyle().ItemInnerSpacing.X);

        using (ImRaii.Child("##tidychatConfigContent", new(0f, avail.Y)))
        {
            SettingsPages.DrawPage(selectedPage, configuration);
        }
    }

    private float GetSidebarWidth()
    {
        InvalidateLayoutCacheIfNeeded();

        var style = ImGui.GetStyle();
        var maxLabelWidth = SettingsPages.All.Select(page => SettingsPages.Text("Page_" + page.Key))
            .Concat(SettingsPages.Groups.Select(group => SettingsPages.Text("Group_" + group)))
            .Max(label => ImGui.CalcTextSize(label).X);

        return maxLabelWidth + IconColumnWidth + style.FramePadding.X * 2f + style.WindowPadding.X * 2f + SidebarExtraPadding;
    }

    private float GetMinimumWindowWidth()
    {
        InvalidateLayoutCacheIfNeeded();

        if (cachedMinWindowWidth is float width)
        {
            return width;
        }

        var style = ImGui.GetStyle();
        var scale = ImGuiHelpers.GlobalScale;

        var searchWidth = ImGui.CalcTextSize(Languages.ConfigWindow_SearchPlaceholder).X
                          + style.FramePadding.X * 2f
                          + style.WindowPadding.X * 2f;

        width = GetSidebarWidth()
                + style.ItemInnerSpacing.X
                + Math.Max(MinContentWidth, searchWidth)
                + style.WindowPadding.X * 2f
                + WindowChromePadding * scale;

        cachedMinWindowWidth = width;
        return width;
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
        cachedMinWindowWidth = null;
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
            ImGui.ColorConvertFloat4ToU32(new(0.75f, 0.75f, 0.75f, 1f)),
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
