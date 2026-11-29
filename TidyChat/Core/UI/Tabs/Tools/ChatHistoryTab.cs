using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using System.Numerics;
namespace TidyChat.Settings.Tabs;

internal static class ChatHistoryTab
{
    public static void DrawContent(Configuration configuration)
    {
        Panel.Begin("historyOptions");
        var chatHistoryFilter = configuration.ChatHistoryFilter;
        if (ImGui.Checkbox(Languages.ChatHistoryTab_EnableChatHistoryFilter, ref chatHistoryFilter))
        {
            configuration.ChatHistoryFilter = chatHistoryFilter;
            configuration.OnSettingChanged();
        }

        ImGuiComponents.HelpMarker(helpText: string.Format(CultureInfo.CurrentCulture,
            Languages.ChatHistoryTab_EnableChatHistoryFilterHelpMarker,
            configuration.ChatHistoryLength.ToString(CultureInfo.CurrentCulture)));

        var disableSelfChatHistory = configuration.DisableSelfChatHistory;
        if (ImGui.Checkbox(Languages.ChatHistoryTab_IgnoreMessagesSentByPlayer, ref disableSelfChatHistory))
        {
            configuration.DisableSelfChatHistory = disableSelfChatHistory;
            configuration.OnSettingChanged();
        }

        ImGuiComponents.HelpMarker(Languages.ChatHistoryTab_IgnoreMessagesSentByPlayerHelpMarker);
        Panel.End();

        Panel.Begin("historyLimits");
        var chatHistoryLength = configuration.ChatHistoryLength;
        ImGui.SetNextItemWidth(120f * ImGuiHelpers.GlobalScale);
        if (ImGui.InputInt(Languages.ChatHistoryTab_LengthOfChatHistory, ref chatHistoryLength))
        {
            configuration.ChatHistoryLength = Math.Clamp(chatHistoryLength, 1, 1000);
            configuration.OnSettingChanged();
        }

        if (configuration.ChatHistoryLength > 50)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, new Vector4(1f, 0.78f, 0.25f, 1f)))
            {
                ImGui.TextWrapped(Languages.ChatHistoryTab_LengthOfChatHistoryWarningMessage);
            }
        }

        var chatHistoryTimer = configuration.ChatHistoryTimer;
        ImGui.SetNextItemWidth(120f * ImGuiHelpers.GlobalScale);
        if (ImGui.InputInt(Languages.ChatHistoryTab_ChatHistoryTimer, ref chatHistoryTimer))
        {
            configuration.ChatHistoryTimer = Math.Clamp(chatHistoryTimer, 0, 3600);
            configuration.OnSettingChanged();
        }

        ImGuiComponents.HelpMarker(Languages.ChatHistoryTab_ChatHistoryTimerHelpMarker);
        Panel.End();

        Panel.Begin("historyChannels");
        ImGui.TextColored(new Vector4(0.85f, 0.72f, 0.35f, 1f), Languages.ChatHistoryTab_SelectChannels);
        var chatHistoryChannels = configuration.ChatHistoryChannels;
        UiHelp.DrawChannelChips(configuration, ref chatHistoryChannels, "chatHistory");
        if (chatHistoryChannels != configuration.ChatHistoryChannels)
        {
            configuration.ChatHistoryChannels = chatHistoryChannels;
            configuration.OnSettingChanged();
        }
        Panel.End();
    }
}
