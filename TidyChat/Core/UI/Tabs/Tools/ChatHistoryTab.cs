using Genesis;
using System.Numerics;
namespace TidyChat.Settings.Tabs;

internal static class ChatHistoryTab
{
    public static void DrawContent(Configuration configuration)
    {
        var chatHistoryFilter = configuration.ChatHistoryFilter;
        if (Widgets.SwitchRow(Languages.ChatHistoryTab_EnableChatHistoryFilter, ref chatHistoryFilter,
                string.Format(CultureInfo.CurrentCulture, Languages.ChatHistoryTab_EnableChatHistoryFilterHelpMarker,
                    configuration.ChatHistoryLength.ToString(CultureInfo.CurrentCulture))))
        {
            configuration.ChatHistoryFilter = chatHistoryFilter;
            configuration.OnSettingChanged();
        }

        var disableSelfChatHistory = configuration.DisableSelfChatHistory;
        if (Widgets.SwitchRow(Languages.ChatHistoryTab_IgnoreMessagesSentByPlayer, ref disableSelfChatHistory,
                Languages.ChatHistoryTab_IgnoreMessagesSentByPlayerHelpMarker))
        {
            configuration.DisableSelfChatHistory = disableSelfChatHistory;
            configuration.OnSettingChanged();
        }
        UiHelp.DrawDivider();

        var chatHistoryLength = configuration.ChatHistoryLength;
        if (Widgets.NumberRow(Languages.ChatHistoryTab_LengthOfChatHistory, ref chatHistoryLength, 1, 1000))
        {
            configuration.ChatHistoryLength = chatHistoryLength;
            configuration.OnSettingChanged();
        }

        if (configuration.ChatHistoryLength > 50)
        {
            ImGui.TextColored(new Vector4(1f, 0.78f, 0.25f, 1f), Languages.ChatHistoryTab_LengthOfChatHistoryWarningMessage);
        }

        var chatHistoryTimer = configuration.ChatHistoryTimer;
        if (Widgets.NumberRow(Languages.ChatHistoryTab_ChatHistoryTimer, ref chatHistoryTimer, 0, 3600,
                help: Languages.ChatHistoryTab_ChatHistoryTimerHelpMarker))
        {
            configuration.ChatHistoryTimer = chatHistoryTimer;
            configuration.OnSettingChanged();
        }
        UiHelp.DrawDivider();

        ImGui.TextColored(Theme.Colors.Accent.Heading, Languages.ChatHistoryTab_SelectChannels);
        var chatHistoryChannels = configuration.ChatHistoryChannels;
        UiHelp.DrawChannelChips(configuration, ref chatHistoryChannels, "chatHistory");
        if (chatHistoryChannels != configuration.ChatHistoryChannels)
        {
            configuration.ChatHistoryChannels = chatHistoryChannels;
            configuration.OnSettingChanged();
        }
    }
}
