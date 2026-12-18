using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using Genesis;
namespace TidyChat.Settings.Tabs;

internal static class ChatHighlightsTab
{
    public static void DrawContent(Configuration configuration)
    {
        var enableChatHighlights = configuration.EnableChatHighlights;
        if (Widgets.SwitchRow(Languages.ChatHighlightsTab_EnableChatHighlights, ref enableChatHighlights,
                Languages.ChatHighlightsTab_EnableChatHighlightsHelpMarker))
        {
            configuration.EnableChatHighlights = enableChatHighlights;
            configuration.OnSettingChanged();
        }
        ImGui.TextDisabled(Languages.ChatHighlightsTab_ExplanationMessage);
        UiHelp.DrawDivider();

        if (ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Plus, SettingsPages.Text("Settings_AddHighlight")))
        {
            configuration.ChatHighlights.Insert(0, new ChatHighlight());
            configuration.OnSettingChanged();
        }
        Widgets.HelpMarker(Languages.ChatHighlightsTab_PatternHelpMarker);
        ImGuiHelpers.ScaledDummy(0f, 4f);

        if (configuration.ChatHighlights.Count == 0)
        {
            ImGui.TextDisabled(SettingsPages.Text("Settings_NoHighlights"));
        }

        var list = configuration.ChatHighlights.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            UiHelp.DrawDivider();
            DrawHighlight(configuration, list[i], i);
        }
    }

    private static void DrawHighlight(Configuration configuration, ChatHighlight entry, int index)
    {
        var style = ImGui.GetStyle();

        var color = ColourUtil.RgbaToVector3(entry.RgbaColor);
        if (ImGui.ColorEdit3($"##highlightColor{index}", ref color,
                ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.NoAlpha))
        {
            entry.RgbaColor = ColourUtil.Vector3ToRgba(color);
            configuration.OnSettingChanged();
        }

        ImGui.SameLine();
        ImGui.SetNextItemWidth(Widgets.Available - ImGui.GetFrameHeight() - style.ItemSpacing.X);
        if (ImGui.InputTextWithHint($"##highlight{index}", SettingsPages.Text("Settings_HighlightHint"), ref entry.Pattern, 120))
        {
            configuration.OnSettingChanged();
        }

        ImGui.SameLine();
        using (ImRaii.PushId($"deleteHighlight{index}"))
        {
            if (ImGuiComponents.IconButton(FontAwesomeIcon.Trash))
            {
                configuration.ChatHighlights.Remove(entry);
                configuration.OnSettingChanged();
            }
        }

        ImGui.TextDisabled(Languages.ChatHighlightsTab_SelectChannelsHeader);
        Widgets.HelpMarker(Languages.ChatHighlightsTab_ChannelsHelpMarker);
        UiHelp.DrawChannelChips(configuration, ref entry.Channels, $"highlight{index}");
    }
}
