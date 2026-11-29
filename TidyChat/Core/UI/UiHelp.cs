namespace TidyChat.Settings;

internal static class UiHelp
{
    private static readonly (ChatFlags.Channels Flag, Func<string> Label)[] ChannelOptions =
    [
        (ChatFlags.Channels.System, () => Languages.ChatHistoryTab_SystemChannel),
        (ChatFlags.Channels.PlayerChannels, () => Languages.ChatHistoryTab_TalkingChannel),
        (ChatFlags.Channels.Emotes, () => Languages.ChatHistoryTab_EmotesChannel),
        (ChatFlags.Channels.Loot, () => Languages.ChatHistoryTab_LootChannel),
        (ChatFlags.Channels.Obtain, () => Languages.ChatHistoryTab_LootRollsChannel),
        (ChatFlags.Channels.Crafting, () => Languages.ChatHistoryTab_CraftingChannel),
        (ChatFlags.Channels.Gathering, () => Languages.ChatHistoryTab_GatheringChannel),
        (ChatFlags.Channels.FreeCompany, () => Languages.ChatHistoryTab_LoginLogoutChannel),
        (ChatFlags.Channels.Progress, () => Languages.ChatHistoryTab_ProgressChannel)
    ];

    internal static void DrawChannelChips(Configuration configuration, ref int flags, string idPrefix)
    {
        var style = ImGui.GetStyle();
        var right = ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X;
        var first = true;
        foreach ((var flag, var label) in ChannelOptions)
        {
            var text = label();
            if (!first)
            {
                ImGui.SameLine();
                if (ImGui.GetCursorPosX() + ImGui.CalcTextSize(text).X + style.FramePadding.X * 2f > right)
                {
                    ImGui.NewLine();
                }
            }
            first = false;

            var on = (flags & (int)flag) != 0;
            using (ImRaii.PushColor(ImGuiCol.Button, on ? RelicTheme.GoldDark : RelicTheme.Control)
                       .Push(ImGuiCol.ButtonHovered, on ? RelicTheme.Gold : RelicTheme.ControlHover)
                       .Push(ImGuiCol.Text, on ? RelicTheme.Ivory : RelicTheme.Slate))
            {
                if (ImGui.SmallButton($"{text}##{idPrefix}{flag}"))
                {
                    flags ^= (int)flag;
                    configuration.OnSettingChanged();
                }
            }
        }
    }
}
