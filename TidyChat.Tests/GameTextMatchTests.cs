using Dalamud.Game;
using Lumina;
using Lumina.Excel;
using Lumina.Excel.Sheets;
using NUnit.Framework;
using System.Text.RegularExpressions;
using TidyChat.Data;
using TidyChat.Localization.Data;
namespace TidyChat.Tests;

// a German/French/Japanese match word must appear in the rule's own LogMessage template wherever the English one does,
// otherwise the toggle can't match its line on that client
[TestFixture]
[NonParallelizable]
public class GameTextMatchTests
{
    // checks whose words legitimately come from a parameter or a game variant the template text doesn't show
    private static readonly HashSet<string> Accepted = new(StringComparer.Ordinal)
    {
        // the verb or direction sits in a game macro (hast/hat, au nord/à l'est), so the plain template can't show it
        @"de:ShowReadyCheckMessages:/^.+ (?:hat|hast) eine bereitschaftsanfrage gestellt\.?$/",
        "fr:ShowMarkBillMessages:/^vous ressentez la présence d'un monstre d'élite (?:au |à l)/",
        // generic obtain lines sit on the loot channel, which shows by default; unticked they are hidden by ID
        "fr:ShowObtainedItems:you+obtain",
        "fr:ShowObtainedQuestItems:you+obtain",
        "ja:ShowObtainedItems:you+obtain",
        "ja:ShowObtainedItems:枚手に入れた",
        "ja:ShowObtainedQuestItems:you+obtain",
        // the Japanese client prints your own name, not "you", so own rolls and lots can't be told apart by text
        "ja:ShowCastLot:you+ロット",
        "ja:ShowLootRoll:you+ダイス",
    };

    private GameData? _gameData;

    [OneTimeSetUp]
    public void LoadGameData()
    {
        var sqpack = Environment.GetEnvironmentVariable("TIDYCHAT_SQPACK") ?? CorpusReplayTests.DefaultSqpack;
        if (!Directory.Exists(sqpack))
        {
            Assert.Ignore($"No game data at {sqpack}; set TIDYCHAT_SQPACK.");
        }
        _gameData = new GameData(sqpack, new LuminaOptions { DefaultExcelLanguage = Lumina.Data.Language.English });
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
    }

    [OneTimeTearDown]
    public void Restore() => L10N.Language = ClientLanguage.English;

    [TestCase(ClientLanguage.German, Lumina.Data.Language.German, "de")]
    [TestCase(ClientLanguage.French, Lumina.Data.Language.French, "fr")]
    [TestCase(ClientLanguage.Japanese, Lumina.Data.Language.Japanese, "ja")]
    public void Match_words_appear_in_the_rule_templates(ClientLanguage client, Lumina.Data.Language sheetLanguage, string code)
    {
        var english = _gameData!.GetExcelSheet<LogMessage>(Lumina.Data.Language.English)!;
        var sheet = _gameData.GetExcelSheet<LogMessage>(sheetLanguage)!;
        L10N.Language = client;
        LogMessageCatalog.Load(sheet, TidyChatPlugin.Log);

        var failures = new List<string>();
        foreach (var rule in Rules.AllRules)
        {
            if (rule.LogMessageIds is not { Length: > 0 } ids)
            {
                continue;
            }

            var coveredByTemplate = rule.PreferLogMessageCatalog && ids.Any(LogMessageCatalog.IsDistinctive);
            if (rule.Pattern == PatternKind.StringMatch && rule.StringChecks is { } checks)
            {
                foreach (var check in checks)
                {
                    if (!Fits(english, ids, check.Eng) || (L10N.IsFallback(check) && coveredByTemplate))
                    {
                        continue;
                    }
                    var words = L10N.Get(check);
                    var key = $"{code}:{rule.Name}:{string.Join("+", words)}";
                    if (!Fits(sheet, ids, words) && !Accepted.Contains(key))
                    {
                        failures.Add($"{key}  not in: {Marked(sheet, ids[0])}");
                    }
                }
            }

            if (rule.Pattern == PatternKind.RegexMatch && rule.RegexChecks is { } regexes)
            {
                foreach (var check in regexes)
                {
                    if (!Fits(english, ids, check.Eng) || (L10N.IsFallback(check) && coveredByTemplate))
                    {
                        continue;
                    }
                    var regex = L10N.Get(check);
                    var key = $"{code}:{rule.Name}:/{regex}/";
                    if (!Fits(sheet, ids, regex) && !Accepted.Contains(key))
                    {
                        failures.Add($"{key}  never fits: {Marked(sheet, ids[0])}");
                    }
                }
            }
        }

        Assert.That(failures, Is.Empty, string.Join("\n", failures));
    }

    [TestCase(ClientLanguage.English, Lumina.Data.Language.English)]
    [TestCase(ClientLanguage.German, Lumina.Data.Language.German)]
    [TestCase(ClientLanguage.French, Lumina.Data.Language.French)]
    [TestCase(ClientLanguage.Japanese, Lumina.Data.Language.Japanese)]
    public void Every_option_shows_an_example_or_description(ClientLanguage client, Lumina.Data.Language sheetLanguage)
    {
        L10N.Language = client;
        LogMessageCatalog.Load(_gameData!.GetExcelSheet<LogMessage>(sheetLanguage)!, TidyChatPlugin.Log);
        ((System.Collections.IDictionary)typeof(TidyChat.Settings.UI.SettingsPages)
            .GetField("ExampleCache", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .GetValue(null)!).Clear();
        var missing = TidyChat.Settings.UI.SettingsPages.AllToggles()
            .Select(t => t.Toggle.Property)
            .Where(property => TidyChat.Settings.UI.SettingsPages.InlineLine(property) is null)
            .ToList();
        Assert.That(missing, Is.Empty, string.Join(", ", missing));
    }

    // their words never appeared in their own line, so letting the number decide is the fix, not a loss
    private static readonly HashSet<string> WordsNeverFitTheLine = new(StringComparer.Ordinal)
    {
        "ShowReadyCheckMessages", "ShowMarkBillMessages", "ShowObtainedPomander", "ShowLocationDiscovered",
        "ShowTreasureCofferSenses", "ShowGlamourPlatePartialApply", "ShowTradeCanceled", "ShowTradeReceiveItems",
        "ShowJobChange", "HideDutyCommenceBriefing", "ShowAetherialReductionMinigame", "ShowStellarMissionMessages",
        "ShowStellarBuffEffectGain", "ShowStellarGpRecovery"
    };

    [Test]
    public void Words_that_pick_an_item_are_not_skipped_by_the_number()
    {
        L10N.Language = ClientLanguage.English;
        var sheet = _gameData!.GetExcelSheet<LogMessage>(Lumina.Data.Language.English)!;
        LogMessageCatalog.Load(sheet, TidyChatPlugin.Log);
        var shared = Rules.AllRules.SelectMany(rule => (rule.LogMessageIds ?? []).Select(id => (id, rule.Name))).Distinct()
            .GroupBy(pair => pair.id).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();

        var unflagged = new List<string>();
        foreach (var rule in Rules.AllRules.Where(rule => rule.LogMessageIds is { Length: > 0 } && rule.Pattern != PatternKind.None &&
                                                          !rule.NeedsWords && !ObtainCurrencyHelper.HasObtainMarkerConstraint(rule) &&
                                                          !WordsNeverFitTheLine.Contains(rule.Name)))
        {
            uint[] own = [.. rule.LogMessageIds!.Where(id => !shared.Contains(id) && LogMessageCatalog.IsDistinctive(id))];
            if (own.Length == 0)
            {
                continue;
            }
            var fits = (rule.StringChecks ?? []).All(check => Fits(sheet, own, check.Eng)) &&
                       (rule.RegexChecks ?? []).All(check => Fits(sheet, own, check.Eng));
            if (!fits)
            {
                unflagged.Add($"{rule.Name} #{own[0]}: {Marked(sheet, own[0])}");
            }
        }
        Assert.That(unflagged, Is.Empty, "set NeedsWords when the words pick an item, or list it in WordsNeverFitTheLine");
    }

    private static string Macro(ExcelSheet<LogMessage> sheet, uint id) =>
        sheet.GetRowOrDefault(id) is { } row
            ? row.Text.ToMacroString().Replace("<->", "", StringComparison.Ordinal).ToLowerInvariant()
            : "";

    private static string Marked(ExcelSheet<LogMessage> sheet, uint id) =>
        sheet.GetRowOrDefault(id) is { } row
            ? LogMessageCatalog.BuildMarkedText(row.Text).Replace('\u0001', 'x').ToLowerInvariant()
            : "";

    private static bool Fits(ExcelSheet<LogMessage> sheet, uint[] ids, string[] words) =>
        words.All(word => ids.Any(id => Macro(sheet, id).Contains(word.ToLowerInvariant(), StringComparison.Ordinal)));

    private static bool Fits(ExcelSheet<LogMessage> sheet, uint[] ids, Regex regex) =>
        ids.Any(id => regex.IsMatch(Marked(sheet, id)) || regex.IsMatch(Macro(sheet, id)));
}
