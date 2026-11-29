using Dalamud.Interface.Utility;
using System.Numerics;
namespace TidyChat.Settings.UI;

internal static class Panel
{
    private const float PadX = 10f;
    private const float PadY = 7f;
    private const float Gap = 8f;
    private static readonly Stack<float> Widths = [];

    public static void Begin(string id)
    {
        ImGui.PushID(id);
        var width = ImGui.GetContentRegionAvail().X;
        Widths.Push(width);

        var drawList = ImGui.GetWindowDrawList();
        drawList.ChannelsSplit(2);
        drawList.ChannelsSetCurrent(1);

        ImGui.BeginGroup();
        ImGui.Dummy(new Vector2(width, PadY * ImGuiHelpers.GlobalScale));
        ImGui.Indent(PadX * ImGuiHelpers.GlobalScale);
    }

    public static void End()
    {
        var width = Widths.Pop();
        ImGui.Unindent(PadX * ImGuiHelpers.GlobalScale);
        ImGui.Dummy(new Vector2(width, PadY * ImGuiHelpers.GlobalScale));
        ImGui.EndGroup();

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax() with { X = min.X + width };
        var drawList = ImGui.GetWindowDrawList();
        drawList.ChannelsSetCurrent(0);
        drawList.AddRectFilled(min, max, ImGui.ColorConvertFloat4ToU32(RelicTheme.PanelBg), 5f);
        drawList.AddRect(min, max, ImGui.ColorConvertFloat4ToU32(RelicTheme.PanelBorder), 5f);
        drawList.ChannelsMerge();

        ImGui.PopID();
        ImGuiHelpers.ScaledDummy(0f, Gap);
    }
}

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
