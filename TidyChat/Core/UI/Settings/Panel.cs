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
