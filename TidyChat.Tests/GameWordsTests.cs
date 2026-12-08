using Dalamud.Game;
using Lumina;
using Lumina.Excel;
using NUnit.Framework;
using System.Text.RegularExpressions;
using TidyChat.Localization.Data;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public partial class GameWordsTests
{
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
    }

    // every game row the English words find must also be found in the other client languages
    [Test]
    public void Word_rules_match_the_same_game_lines_in_every_language()
    {
        var checks = typeof(ChatStrings).GetFields()
            .Where(field => field.FieldType == typeof(LocalizedRegex))
            .Select(field => (field.Name, Regex: (LocalizedRegex)field.GetValue(null)!))
            .Where(check => check.Name is not nameof(ChatStrings.PlayerTargetedEmote))
            .ToList();
        var languages = new[] { (Lumina.Data.Language.German, ClientLanguage.German), (Lumina.Data.Language.French, ClientLanguage.French),
            (Lumina.Data.Language.Japanese, ClientLanguage.Japanese) };
        var found = checks.ToDictionary(check => check.Name, _ => 0);
        var failures = new List<string>();
        foreach (var name in _gameData!.Excel.SheetNames)
        {
            ExcelSheet<RawRow> english;
            try { english = _gameData.Excel.GetSheet<RawRow>(Lumina.Data.Language.English, name); } catch { continue; }
            var columns = english.Columns.Where(column => column.Type == Lumina.Data.Structs.Excel.ExcelColumnDataType.String).ToList();
            if (columns.Count == 0)
            {
                continue;
            }
            foreach (var row in english)
            {
                // quest journal steps never print to chat
                if (row.ReadString(columns[0].Offset).ExtractText().Contains("_TODO_", StringComparison.Ordinal))
                {
                    continue;
                }
                foreach (var column in columns)
                {
                    var text = Render(row.ReadString(column.Offset).ToMacroString());
                    foreach (var (field, regex) in checks.Where(check => check.Regex.Eng.IsMatch(text)))
                    {
                        found[field]++;
                        foreach (var (sheetLanguage, client) in languages)
                        {
                            var localized = Render(_gameData.Excel.GetSheet<RawRow>(sheetLanguage, name).GetRow(row.RowId).ReadString(column.Offset).ToMacroString());
                            if (localized.Length > 0 && !Pick(regex, client).IsMatch(localized))
                            {
                                failures.Add($"{field} {client} {name}#{row.RowId}: {localized.ReplaceLineEndings(" | ")}");
                            }
                        }
                    }
                }
            }
        }

        TestContext.Out.WriteLine(string.Join(", ", found.Select(pair => $"{pair.Key}={pair.Value}")));
        Assert.That(failures, Is.Empty, string.Join("\n", failures.Take(30)));
    }

    private static Regex Pick(LocalizedRegex regex, ClientLanguage client) => client switch
    {
        ClientLanguage.German => regex.Deu,
        ClientLanguage.French => regex.Fra,
        _ => regex.Jpn
    };

    // numbers and names are filled in by the game, so the test fills them with stand-ins
    private static string Render(string macro)
    {
        var text = Sheet().Replace(Soft().Replace(macro, ""), "Name");
        text = Num().Replace(text, "1").Replace("<br>", "\n", StringComparison.Ordinal);
        return Other().Replace(text, "").ToLowerInvariant();
    }

    [GeneratedRegex(@"<->")] private static partial Regex Soft();
    [GeneratedRegex(@"<num\([^>]*\)>")] private static partial Regex Num();
    [GeneratedRegex(@"<(?:sheet|ennoun|denoun|frnoun|jpnoun)\((?:[^<>]|<[^<>]*>)*\)>")] private static partial Regex Sheet();
    [GeneratedRegex(@"<[^<>]*(?:<[^<>]*>[^<>]*)*>")] private static partial Regex Other();
}
