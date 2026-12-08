using Dalamud.Game;
namespace TidyChat;

internal static class UiLanguage
{
    internal static readonly (string Code, string Name, string EnglishName)[] Supported =
    [
        ("en", "English", "English"),
        ("de", "Deutsch", "German"),
        ("fr", "Français", "French"),
        ("ja", "日本語", "Japanese"),
        ("zh", "简体中文", "Chinese (Simplified)"),
        ("tw", "繁體中文", "Chinese (Traditional)"),
        ("ko", "한국어", "Korean")
    ];

    internal static CultureInfo CultureFor(string code) => CultureInfo.GetCultureInfo(code switch
    {
        "zh" => "zh-Hans",
        "tw" => "zh-Hant",
        _ => code
    });

    internal static CultureInfo Resolve(string? chosen, string dalamudLanguage)
    {
        var code = string.IsNullOrEmpty(chosen) ? dalamudLanguage : chosen;
        foreach (var (supported, _, _) in Supported)
        {
            if (string.Equals(supported, code, StringComparison.OrdinalIgnoreCase))
            {
                return CultureFor(supported);
            }
        }

        return CultureInfo.GetCultureInfo("en");
    }

    // TidyChat's own chat lines sit between game lines, so they use the game's language
    internal static CultureInfo Game => CultureInfo.GetCultureInfo(L10N.Language switch
    {
        ClientLanguage.Japanese => "ja",
        ClientLanguage.German => "de",
        ClientLanguage.French => "fr",
        _ => "en"
    });

    internal static string GameText(string key) => Languages.ResourceManager.GetString(key, Game) ?? key;
}
