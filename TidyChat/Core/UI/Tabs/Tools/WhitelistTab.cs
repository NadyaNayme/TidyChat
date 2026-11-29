using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
namespace TidyChat.Settings.Tabs;

internal static class WhitelistTab
{
    // typed text only takes effect when the field is left, so half-typed patterns can't hide or show chat
    private static readonly Dictionary<PlayerName, string> PendingText = [];

    // a field that is no longer drawn never reports leaving, so the window commits for it
    public static void CommitPending(Configuration configuration)
    {
        if (PendingText.Count == 0)
        {
            return;
        }

        foreach (var (filter, text) in PendingText)
        {
            filter.FirstName = text;
        }
        PendingText.Clear();
        configuration.OnSettingChanged();
    }

    public static void DrawContent(Configuration configuration)
    {
        Panel.Begin("whitelistOptions");
        var sentByWhitelistPlayer = configuration.SentByWhitelistPlayer;
        if (ImGui.Checkbox(Languages.WhitelistTab_ShowAllMessagesByWhitelistedPlayer, ref sentByWhitelistPlayer))
        {
            configuration.SentByWhitelistPlayer = sentByWhitelistPlayer;
            configuration.OnSettingChanged();
        }
        ImGuiComponents.HelpMarker(Languages.WhitelistTab_ShowAllMessagesByWhitelistedPlayerHelpMarker);

        var targetingWhitelistPlayer = configuration.TargetingWhitelistPlayer;
        if (ImGui.Checkbox(Languages.WhitelistTab_ShowAllMessagesTargetingWhitelistedPlayer,
                ref targetingWhitelistPlayer))
        {
            configuration.TargetingWhitelistPlayer = targetingWhitelistPlayer;
            configuration.OnSettingChanged();
        }
        ImGuiComponents.HelpMarker(Languages.WhitelistTab_ShowAllMessagesTargetingWhitelistedPlayerHelpMarker);
        Panel.End();

        if (ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Plus, SettingsPages.Text("Settings_AddFilter")))
        {
            configuration.Whitelist.Insert(0, new PlayerName());
            configuration.OnSettingChanged();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(Languages.WhitelistTab_FiltersHelpMarker);
        ImGui.PushTextWrapPos();
        ImGui.TextDisabled(Languages.WhitelistTab_FilteringNote);
        ImGui.PopTextWrapPos();
        ImGuiHelpers.ScaledDummy(0f, 4f);

        if (configuration.Whitelist.Count == 0)
        {
            ImGui.TextDisabled(SettingsPages.Text("Settings_NoFilters"));
        }

        var list = configuration.Whitelist.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            DrawFilter(configuration, list[i], i);
        }

        ImGui.PushTextWrapPos();
        ImGui.TextDisabled(Languages.WhitelistTab_ExactNameMatchWhitelistExplanation);
        ImGui.PopTextWrapPos();
    }

    private static void DrawFilter(Configuration configuration, PlayerName filter, int index)
    {
        Panel.Begin($"filter{index}");
        var style = ImGui.GetStyle();

        var choiceWidth = Math.Max(ImGui.CalcTextSize(Languages.WhitelistTab_Allow).X,
            ImGui.CalcTextSize(Languages.WhitelistTab_Block).X) + style.FramePadding.X * 2f + ImGui.GetFrameHeight();
        ImGui.SetNextItemWidth(choiceWidth);
        using (var combo = ImRaii.Combo($"##allow{index}", filter.AllowMessage ? Languages.WhitelistTab_Allow : Languages.WhitelistTab_Block))
        {
            if (combo)
            {
                if (ImGui.Selectable(Languages.WhitelistTab_Allow, filter.AllowMessage))
                {
                    filter.AllowMessage = true;
                    configuration.OnSettingChanged();
                }
                if (ImGui.Selectable(Languages.WhitelistTab_Block, !filter.AllowMessage))
                {
                    filter.AllowMessage = false;
                    configuration.OnSettingChanged();
                }
            }
        }

        ImGui.SameLine();
        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - ImGui.GetFrameHeight() - style.ItemSpacing.X);
        var text = PendingText.GetValueOrDefault(filter, filter.FirstName);
        if (ImGui.InputTextWithHint($"##filter{index}", SettingsPages.Text("Settings_FilterHint"), ref text, 120))
        {
            PendingText[filter] = text;
        }
        if (ImGui.IsItemDeactivatedAfterEdit() && PendingText.Remove(filter, out var committed))
        {
            filter.FirstName = committed;
            configuration.OnSettingChanged();
        }

        ImGui.SameLine();
        using (ImRaii.PushId($"delete{index}"))
        {
            if (ImGuiComponents.IconButton(FontAwesomeIcon.Trash))
            {
                configuration.Whitelist.Remove(filter);
                configuration.OnSettingChanged();
            }
        }

        if (filter.IsLogMessageId)
        {
            DrawLogMessageIdPreview(filter);
        }
        else if (!filter.IsRegex && !string.IsNullOrWhiteSpace(filter.FirstName))
        {
            var mode = filter.MatchMode == PlayerNameMatchMode.ExactSender
                ? Languages.WhitelistTab_MatchModeExactSender
                : Languages.WhitelistTab_MatchModeMessageContains;
            ImGui.SetNextItemWidth(ImGui.CalcTextSize(Languages.WhitelistTab_MatchModeMessageContains).X +
                                   style.FramePadding.X * 2f + ImGui.GetFrameHeight());
            using var matchModeCombo = ImRaii.Combo($"##matchMode{index}", mode);
            if (matchModeCombo)
            {
                if (ImGui.Selectable(Languages.WhitelistTab_MatchModeMessageContains,
                        filter.MatchMode == PlayerNameMatchMode.MessageContains))
                {
                    filter.MatchMode = PlayerNameMatchMode.MessageContains;
                    configuration.OnSettingChanged();
                }
                if (ImGui.Selectable(Languages.WhitelistTab_MatchModeExactSender,
                        filter.MatchMode == PlayerNameMatchMode.ExactSender))
                {
                    filter.MatchMode = PlayerNameMatchMode.ExactSender;
                    configuration.OnSettingChanged();
                }
            }
        }

        ImGui.TextDisabled(Languages.WhitelistTab_ChannelsHeader);
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(Languages.WhitelistTab_ChannelsHelpMarker);
        UiHelp.DrawChannelChips(configuration, ref filter.WhitelistedChannels, $"filter{index}");
        Panel.End();
    }

    private static void DrawLogMessageIdPreview(PlayerName filter)
    {
        foreach (var id in filter.GetLogMessageIds())
        {
            if (LogMessageCatalog.ExampleLine(id) is { } line)
            {
                ImGui.TextDisabled($"#{id}: {line}");
            }
            else
            {
                ImGui.TextDisabled(string.Format(CultureInfo.CurrentCulture, Languages.WhitelistTab_LogMessagePreviewUnavailable, id));
            }
        }
    }
}
