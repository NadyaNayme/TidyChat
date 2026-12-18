using Genesis;
using System.Numerics;

namespace TidyChat.Settings.UI;

internal static class TidyChatLook
{
    public static readonly Look Look = Make();

    private static Look Make()
    {
        var accent = new Accent(Rgb(0xF8, 0x38, 0x38), Rgb(0xFF, 0x85, 0x80), Rgb(0x88, 0x38, 0x38), Rgb(0xF0, 0x9A, 0x96));
        var darkest = Rgb(0x16, 0x16, 0x16);
        var window = Rgb(0x1F, 0x1F, 0x1F);
        var panel = Rgb(0x28, 0x28, 0x28);
        var control = Rgb(0x3A, 0x3A, 0x3A);
        var controlHover = Rgb(0x48, 0x48, 0x48);
        var controlActive = Rgb(0x56, 0x56, 0x56);
        var text = Rgb(0xF8, 0xE8, 0xE8);
        var muted = Rgb(0xA8, 0x9E, 0x9E);
        var clear = Vector4.Zero;
        return new(
            new(accent, darkest, text, muted, panel, accent.Dark with { W = 0.65f }, control, controlHover, controlActive, darkest),
            [
                (ImGuiCol.Text, accent.Bright),
                (ImGuiCol.TextDisabled, muted),
                (ImGuiCol.TextSelectedBg, accent.Main with { W = 0.35f }),
                (ImGuiCol.WindowBg, window with { W = 0.97f }),
                (ImGuiCol.ChildBg, clear),
                (ImGuiCol.PopupBg, window with { W = 0.98f }),
                (ImGuiCol.Border, accent.Dark with { W = 0.55f }),
                (ImGuiCol.BorderShadow, clear),
                (ImGuiCol.FrameBg, control),
                (ImGuiCol.FrameBgHovered, controlHover),
                (ImGuiCol.FrameBgActive, controlActive),
                (ImGuiCol.TitleBg, darkest),
                (ImGuiCol.TitleBgActive, darkest),
                (ImGuiCol.TitleBgCollapsed, darkest),
                (ImGuiCol.MenuBarBg, panel),
                (ImGuiCol.ScrollbarBg, clear),
                (ImGuiCol.ScrollbarGrab, controlHover),
                (ImGuiCol.ScrollbarGrabHovered, controlActive),
                (ImGuiCol.ScrollbarGrabActive, accent.Main),
                (ImGuiCol.CheckMark, accent.Bright),
                (ImGuiCol.SliderGrab, accent.Main),
                (ImGuiCol.SliderGrabActive, accent.Bright),
                (ImGuiCol.Button, control),
                (ImGuiCol.ButtonHovered, controlHover),
                (ImGuiCol.ButtonActive, accent.Dark),
                (ImGuiCol.Header, accent.Dark with { W = 0.45f }),
                (ImGuiCol.HeaderHovered, controlHover),
                (ImGuiCol.HeaderActive, accent.Dark),
                (ImGuiCol.Tab, clear),
                (ImGuiCol.TabHovered, control),
                (ImGuiCol.TabActive, accent.Main with { W = 0.20f }),
                (ImGuiCol.TabUnfocused, clear),
                (ImGuiCol.TabUnfocusedActive, accent.Main with { W = 0.20f }),
                (ImGuiCol.Separator, accent.Dark with { W = 0.50f }),
                (ImGuiCol.SeparatorHovered, accent.Main),
                (ImGuiCol.SeparatorActive, accent.Bright),
                (ImGuiCol.ResizeGrip, controlHover),
                (ImGuiCol.ResizeGripHovered, accent.Main with { W = 0.65f }),
                (ImGuiCol.ResizeGripActive, accent.Bright),
                (ImGuiCol.PlotLines, accent.Main),
                (ImGuiCol.PlotLinesHovered, accent.Bright),
                (ImGuiCol.PlotHistogram, accent.Dark),
                (ImGuiCol.PlotHistogramHovered, accent.Main),
                (ImGuiCol.TableHeaderBg, panel),
                (ImGuiCol.TableBorderStrong, controlHover),
                (ImGuiCol.TableBorderLight, control),
                (ImGuiCol.TableRowBg, clear),
                (ImGuiCol.TableRowBgAlt, panel with { W = 0.45f }),
                (ImGuiCol.DragDropTarget, accent.Bright),
                (ImGuiCol.ModalWindowDimBg, darkest with { W = 0.60f }),
            ]);
    }

    private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);
}
