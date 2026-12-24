using Dalamud.Interface.Utility;
using Genesis;
using System.Diagnostics;
using TidyChat.Pipeline;
using TidyChat.Settings.Tabs;
namespace TidyChat.Settings.UI;

internal static class SettingsCustomControls
{
    public static void Footer(Configuration configuration)
    {
        var button = Languages.SettingsTabFooter_WikiPageButtonText;
        var right = ImGui.GetCursorPosX() + Widgets.Available;
        ImGui.AlignTextToFramePadding();
        ImGui.TextDisabled(string.Format(CultureInfo.CurrentCulture, Languages.GeneralTab_BlockedMessages,
            configuration.TtlMessagesBlocked));
        Widgets.HelpMarker(Languages.GeneralTab_BlockCountHelpMarker);

        var buttonX = right - ImGui.CalcTextSize(button).X - ImGui.GetStyle().FramePadding.X * 2f;
        ImGui.SameLine();
        if (ImGui.GetCursorPosX() > buttonX)
        {
            ImGui.NewLine();
        }
        else
        {
            ImGui.SetCursorPosX(buttonX);
        }

        if (ImGui.Button(button))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/NadyaNayme/TidyChat/wiki",
                UseShellExecute = true
            });
        }
    }

    public static void Language(Configuration configuration)
    {
        var languages = UiLanguage.Supported;
        var current = Array.FindIndex(languages, language => string.Equals(language.Code, configuration.Language, StringComparison.Ordinal));
        var automatic = SettingsPages.Text("Settings_LanguageAutomatic");
        Widgets.ComboRow(SettingsPages.Text("Settings_Language"), current < 0 ? automatic : LanguageLabel(languages[current]), () =>
        {
            if (ImGui.Selectable(automatic, current < 0))
            {
                SetLanguage(configuration, string.Empty);
            }

            foreach (var language in languages)
            {
                // Dalamud loads Korean and Chinese glyphs only when it uses that language itself
                if (CanDrawLanguage(language.Code, language.Name) && ImGui.Selectable(language.Name, string.Equals(language.Code, configuration.Language, StringComparison.Ordinal)))
                {
                    SetLanguage(configuration, language.Code);
                }
            }
        }, SettingsPages.Text("Settings_LanguageHelp"));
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
        CanDraw(name) && new[] { "Settings_Language", "Settings_LanguageAutomatic", "Page_Look", "Settings_LanguageHelp" }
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

        Widgets.ComboRow(Languages.SystemTab_ServerAnnouncementsLabel, modes[current], () =>
        {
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
        }, Languages.SystemTab_ServerAnnouncementsHelpMarker);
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

    public static bool IsCurrency(RecentLine line) =>
        NumberDecider.TomestoneIn(line.Game, line.Channel) is not null || NumberDecider.TribalCurrencyIn(line.Game, line.Channel) is not null;

    public static void Currency(Configuration configuration, RecentLine line)
    {
        if (NumberDecider.TomestoneIn(line.Game, line.Channel) is { } tomestone)
        {
            DrawShownById(configuration, configuration.HideTomestoneById, tomestone.RowId, tomestone.Name);
        }
        else if (NumberDecider.TribalCurrencyIn(line.Game, line.Channel) is { } tribal)
        {
            DrawShownById(configuration, configuration.HideTribalCurrencyById, tribal.RowId, tribal.Name);
        }
    }

    private static void DrawShownById(Configuration configuration, IDictionary<uint, bool> hiddenById, uint id, string name)
    {
        hiddenById.TryGetValue(id, out var hidden);
        var shown = !hidden;
        using var pushedId = ImRaii.PushId((int)id);
        if (Widgets.SwitchRow(name, ref shown))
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
