using NUnit.Framework;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using TidyChat.Localization.Resources;
namespace TidyChat.Tests;

internal static class EnglishStrings
{
    // the other tests compare English text; without this they follow the machine's UI language
    [ModuleInitializer]
    internal static void Init() => Languages.Culture = CultureInfo.GetCultureInfo("en");
}

[TestFixture]
public partial class LocalizationTests
{
    private static IEnumerable<string> Translated() => UiLanguage.Supported.Select(language => language.Code).Where(code => code != "en");

    [TestCaseSource(nameof(Translated))]
    public void Every_language_has_every_text_with_the_same_placeholders(string code)
    {
        var english = Table(CultureInfo.InvariantCulture, true);
        var translated = Table(UiLanguage.CultureFor(code), false);

        Assert.Multiple(() =>
        {
            Assert.That(english.Keys.Except(translated.Keys), Is.Empty, "missing");
            Assert.That(translated.Keys.Except(english.Keys), Is.Empty, "unknown");
            foreach (var (key, text) in translated)
            {
                Assert.That(text, Is.Not.Empty.And.Not.Contains("NeedsLocalization"), key);
                Assert.That(Placeholders(text), Is.EquivalentTo(Placeholders(english[key])), $"{code} {key}: {text}");
            }
        });
    }

    private static Dictionary<string, string> Table(CultureInfo culture, bool parents)
    {
        var set = Languages.ResourceManager.GetResourceSet(culture, true, parents);
        Assert.That(set, Is.Not.Null, culture.Name);
        return set!.Cast<DictionaryEntry>().ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);
    }

    private static List<string> Placeholders(string text) => [.. Placeholder().Matches(text).Select(match => match.Value).Order()];

    [GeneratedRegex(@"\{\d+(?::[^}]*)?\}")]
    private static partial Regex Placeholder();
}
