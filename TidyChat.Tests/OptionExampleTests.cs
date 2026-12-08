using Dalamud.Game;
using Lumina;
using Lumina.Excel.Sheets;
using NUnit.Framework;
using TidyChat.Data;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class OptionExampleTests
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
        TidyChatPlugin.Log ??= CorpusReplayTests.NoopLog.Create();
    }

    [OneTimeTearDown]
    public void Restore() => L10N.Language = ClientLanguage.English;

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
}
