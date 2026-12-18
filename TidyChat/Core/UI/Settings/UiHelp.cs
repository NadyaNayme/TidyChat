using Dalamud.Interface.Utility;
using Genesis;
using System.Numerics;
namespace TidyChat.Settings.UI;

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

    // ImGui.Separator runs past the edge of a card
    internal static void DrawDivider()
    {
        ImGuiHelpers.ScaledDummy(0f, 2f);
        var start = ImGui.GetCursorScreenPos();
        ImGui.GetWindowDrawList().AddLine(start, start + new Vector2(Widgets.Available, 0f), ImGui.GetColorU32(ImGuiCol.Separator));
        ImGuiHelpers.ScaledDummy(0f, 4f);
    }

    internal static void DrawChannelChips(Configuration configuration, ref int flags, string idPrefix)
    {
        var style = ImGui.GetStyle();
        var right = ImGui.GetCursorPosX() + Widgets.Available;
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
            if (Widgets.ChoiceButton($"{text}##{idPrefix}{flag}", on, on ? Theme.Colors.Text : Theme.Colors.Muted))
            {
                flags ^= (int)flag;
                configuration.OnSettingChanged();
            }
        }
    }
}
