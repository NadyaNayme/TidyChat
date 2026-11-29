using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
namespace TidyChat.Settings.Tabs;

internal static class ChatHighlightsTab
{
    public static void DrawContent(Configuration configuration)
    {
        Panel.Begin("highlightOptions");
        var enableChatHighlights = configuration.EnableChatHighlights;
        if (ImGui.Checkbox(Languages.ChatHighlightsTab_EnableChatHighlights, ref enableChatHighlights))
        {
            configuration.EnableChatHighlights = enableChatHighlights;
            configuration.OnSettingChanged();
        }
        ImGuiComponents.HelpMarker(Languages.ChatHighlightsTab_EnableChatHighlightsHelpMarker);
        ImGui.PushTextWrapPos();
        ImGui.TextDisabled(Languages.ChatHighlightsTab_ExplanationMessage);
        ImGui.PopTextWrapPos();
        Panel.End();

        if (ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Plus, SettingsPages.Text("Settings_AddHighlight")))
        {
            configuration.ChatHighlights.Insert(0, new ChatHighlight());
            configuration.OnSettingChanged();
        }
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(Languages.ChatHighlightsTab_PatternHelpMarker);
        ImGuiHelpers.ScaledDummy(0f, 4f);

        if (configuration.ChatHighlights.Count == 0)
        {
            ImGui.TextDisabled(SettingsPages.Text("Settings_NoHighlights"));
        }

        var list = configuration.ChatHighlights.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            DrawHighlight(configuration, list[i], i);
        }
    }

    private static void DrawHighlight(Configuration configuration, ChatHighlight entry, int index)
    {
        Panel.Begin($"highlight{index}");
        var style = ImGui.GetStyle();

        var color = ColourUtil.RgbaToVector3(entry.RgbaColor);
        if (ImGui.ColorEdit3($"##highlightColor{index}", ref color,
                ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.NoLabel | ImGuiColorEditFlags.NoAlpha))
        {
            entry.RgbaColor = ColourUtil.Vector3ToRgba(color);
            configuration.OnSettingChanged();
        }

        ImGui.SameLine();
        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - ImGui.GetFrameHeight() - style.ItemSpacing.X);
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
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(Languages.ChatHighlightsTab_ChannelsHelpMarker);
        UiHelp.DrawChannelChips(configuration, ref entry.Channels, $"highlight{index}");
        Panel.End();
    }
}
