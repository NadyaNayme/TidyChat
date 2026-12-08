using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using System.Diagnostics;
using TidyChat.Settings.Tabs;
namespace TidyChat.Settings.UI;

internal static class SettingsCustomControls
{
    public static void Overview(Configuration configuration)
    {
        Panel.Begin("language");
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(SettingsPages.Text("Settings_Language"));
        ImGui.SameLine();
        DrawLanguageCombo(configuration);
        ImGuiComponents.HelpMarker(SettingsPages.Text("Settings_LanguageHelp"));
        Panel.End();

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

    private static void DrawLanguageCombo(Configuration configuration)
    {
        var languages = UiLanguage.Supported;
        var current = Array.FindIndex(languages, language => string.Equals(language.Code, configuration.Language, StringComparison.Ordinal));
        var automatic = SettingsPages.Text("Settings_LanguageAutomatic");
        ImGui.SetNextItemWidth(180 * ImGuiHelpers.GlobalScale);
        using var combo = ImRaii.Combo("##Language", current < 0 ? automatic : LanguageLabel(languages[current]));
        if (!combo)
        {
            return;
        }

        if (ImGui.Selectable(automatic, current < 0))
        {
            SetLanguage(configuration, string.Empty);
        }

        foreach (var language in languages)
        {
            // Dalamud only loads Korean and Chinese glyphs when Dalamud itself uses that language; without them the window is boxes
            if (CanDrawLanguage(language.Code, language.Name) && ImGui.Selectable(language.Name, string.Equals(language.Code, configuration.Language, StringComparison.Ordinal)))
            {
                SetLanguage(configuration, language.Code);
            }
        }
    }

    private static void SetLanguage(Configuration configuration, string code)
    {
        configuration.Language = code;
        configuration.Save();
        TidyChatPlugin.Instance?.ApplyLanguage();
    }

    private static string LanguageLabel((string Code, string Name, string EnglishName) language) =>
        CanDraw(language.Name) ? language.Name : language.EnglishName;

    private static bool CanDrawLanguage(string code, string name) =>
        CanDraw(name) && new[] { "Settings_Language", "Settings_LanguageAutomatic", "Page_Overview", "Settings_LanguageHelp" }
            .All(key => CanDraw(Languages.ResourceManager.GetString(key, UiLanguage.CultureFor(code)) ?? string.Empty));

    private static unsafe bool CanDraw(string text)
    {
        var font = ImGui.GetFont();
        foreach (var character in text)
        {
            if (character > 0x7F && font.FindGlyphNoFallback(character) == null)
            {
                return false;
            }
        }

        return true;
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
