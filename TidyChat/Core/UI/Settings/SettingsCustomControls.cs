using Dalamud.Interface.Components;
using System.Diagnostics;
using TidyChat.Settings.Tabs;
namespace TidyChat.Settings.UI;

internal static class SettingsCustomControls
{
    public static void Overview(Configuration configuration)
    {
        Panel.Begin("channels");

        var style = ImGui.GetStyle();
        var buttonColumn = ImGui.GetCursorPosX() + ImGui.GetFrameHeight() + style.ItemInnerSpacing.X +
                           style.ItemSpacing.X * 3f + SettingsPages.All.SelectMany(page => page.Switches)
                               .Max(property => ImGui.CalcTextSize(SettingsPages.Label(property)).X);
        foreach (var page in SettingsPages.All.Where(page => page.Switches.Length > 0))
        {
            SettingsPages.DrawSwitch(configuration, page.Switches[0]);
            ImGui.SameLine(buttonColumn);
            if (ImGui.SmallButton($"{SettingsPages.Text("Settings_OpenPage")} {SettingsPages.Text("Page_" + page.Key)}##open{page.Key}"))
            {
                SettingsPages.Focus(page.Key, null);
            }

            foreach (var property in page.Switches.Skip(1))
            {
                SettingsPages.DrawSwitch(configuration, property);
            }
        }

        Panel.End();

        Panel.Begin("stats");
        ImGui.TextUnformatted(string.Format(CultureInfo.CurrentCulture, Languages.GeneralTab_BlockedMessages,
            configuration.TtlMessagesBlocked));
        ImGuiComponents.HelpMarker(Languages.GeneralTab_BlockCountHelpMarker);
        ImGui.SameLine(0f, style.ItemSpacing.X * 4f);

        if (ImGui.Button(Languages.SettingsTabFooter_WikiPageButtonText))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/NadyaNayme/TidyChat/wiki",
                UseShellExecute = true
            });
        }
        Panel.End();
    }

    public static void ServerAnnouncements(Configuration configuration)
    {
        string[] modes =
        [
            Languages.SystemTab_ServerAnnouncementMode_ShowAll,
            Languages.SystemTab_ServerAnnouncementMode_HideAll,
            Languages.SystemTab_ServerAnnouncementMode_Condensed,
            Languages.SystemTab_ServerAnnouncementMode_LoginOnly,
            Languages.SystemTab_ServerAnnouncementMode_LoginThenCondensed,
            Languages.SystemTab_ServerAnnouncementMode_HidePhishing
        ];
        var current = Math.Clamp((int)configuration.ServerAnnouncementMode, 0, modes.Length - 1);

        ImGui.TextUnformatted(Languages.SystemTab_ServerAnnouncementsLabel);
        ImGui.SameLine();
        ImGuiComponents.HelpMarker(Languages.SystemTab_ServerAnnouncementsHelpMarker);

        ImGui.SetNextItemWidth(modes.Max(mode => ImGui.CalcTextSize(mode).X) +
                               ImGui.GetStyle().FramePadding.X * 2f + ImGui.GetFrameHeight());
        using var combo = ImRaii.Combo("##serverAnnouncementMode", modes[current]);
        if (!combo)
        {
            return;
        }

        for (var i = 0; i < modes.Length; i++)
        {
            if (ImGui.Selectable(modes[i], current == i))
            {
                configuration.ServerAnnouncementMode = (ServerAnnouncementMode)i;
                configuration.OnSettingChanged();
            }

            if (current == i)
            {
                ImGui.SetItemDefaultFocus();
            }
        }
    }

    public static void TomestoneList(Configuration configuration)
    {
        if (TidyChatPlugin.Tomestones.Count == 0)
        {
            ImGui.TextDisabled(Languages.CurrenciesTab_TomestoneDataUnavailable);
            return;
        }

        foreach (var tomestone in TidyChatPlugin.Tomestones)
        {
            DrawShownById(configuration, configuration.HideTomestoneById, tomestone.RowId, tomestone.Name);
        }
    }

    public static void TribalCurrencyList(Configuration configuration)
    {
        if (TidyChatPlugin.TribalCurrencies.Count == 0)
        {
            ImGui.TextDisabled(Languages.AlliedSocietiesTab_CurrencyDataUnavailable);
            return;
        }

        using (ImRaii.PushStyle(ImGuiStyleVar.Alpha, ImGui.GetStyle().Alpha * 0.5f, configuration.HideObtainedTribalCurrency))
        {
            ImGui.Indent();
            foreach (var currency in TidyChatPlugin.TribalCurrencies)
            {
                DrawShownById(configuration, configuration.HideTribalCurrencyById, currency.RowId, currency.Name);
            }
            ImGui.Unindent();
        }
    }

    private static void DrawShownById(Configuration configuration, IDictionary<uint, bool> hiddenById, uint id, string name)
    {
        hiddenById.TryGetValue(id, out var hidden);
        var shown = !hidden;
        if (ImGui.Checkbox($"{name}##shown{id}", ref shown))
        {
            hiddenById[id] = !shown;
            configuration.OnSettingChanged();
        }
    }

    public static void DebugModeChanged(Configuration configuration, bool enabled)
    {
        if (!enabled)
        {
            TidyChatPlugin.Instance?.FlushLogMessageDebugDedup();
        }
    }

    public static void CustomFilters(Configuration configuration) => WhitelistTab.DrawContent(configuration);

    public static void Highlights(Configuration configuration) => ChatHighlightsTab.DrawContent(configuration);

    public static void ChatHistory(Configuration configuration) => ChatHistoryTab.DrawContent(configuration);
}
