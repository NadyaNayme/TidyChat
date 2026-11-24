using Dalamud.Game;
using Dalamud.Plugin.Services;
using Lumina;
using Lumina.Excel.Sheets;
using NUnit.Framework;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

// replays the local, git-excluded capture corpus against the real game data; skips on machines without either
[TestFixture]
[NonParallelizable]
public class CorpusReplayTests
{
    private const string DefaultSqpack =
        @"C:\Program Files (x86)\SquareEnix\FINAL FANTASY XIV - A Realm Reborn\game\sqpack";

    private static readonly JsonSerializerOptions CaptureJson = new() { IncludeFields = true };

    private ClientLanguage _language;
    private IPluginLog _log = null!;

    [OneTimeSetUp]
    public void LoadGameData()
    {
        var sqpack = Environment.GetEnvironmentVariable("TIDYCHAT_SQPACK") ?? DefaultSqpack;
        if (CorpusFiles().Length == 0)
        {
            Assert.Ignore("No local replay corpus in TidyChat.Tests/Corpus.");
        }
        if (!Directory.Exists(sqpack))
        {
            Assert.Ignore($"No game data at {sqpack}; set TIDYCHAT_SQPACK.");
        }

        _language = L10N.Language;
        _log = TidyChatPlugin.Log;
        L10N.Language = ClientLanguage.English;
        var log = NoopLog.Create();
        TidyChatPlugin.Log = log;

        var gameData = new GameData(sqpack, new LuminaOptions { DefaultExcelLanguage = Lumina.Data.Language.English });
        LogMessageCatalog.Load(gameData.GetExcelSheet<LogMessage>()!, log);
        ItemMarkerCatalog.Load(gameData.GetExcelSheet<Item>()!, log);
        TidyChatPlugin.LoadTomestones(gameData.GetExcelSheet<TomestonesItem>()!);
        TidyChatPlugin.LoadTribalCurrencies(gameData.GetExcelSheet<Item>()!);
    }

    [OneTimeTearDown]
    public void RestoreGlobals()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string>());
        ItemMarkerCatalog.ResetForTests();
        TidyChatPlugin.Tomestones = [];
        TidyChatPlugin.TribalCurrencies = [];
        TidyChatPlugin.Log = _log;
        L10N.Language = _language;
    }

    [Test]
    public void Hook_decisions_match_recorded_prevention()
    {
        var diffs = new List<string>();
        var checkedRows = 0;
        foreach (var path in CorpusFiles())
        {
            Configuration? config = null;
            foreach (var line in File.ReadLines(path))
            {
                var row = JsonNode.Parse(line)!.AsObject();
                var kind = (string)row["k"]!;
                if (kind == "cfg")
                {
                    config = row["config"].Deserialize<Configuration>(CaptureJson);
                    continue;
                }
                if (kind != "lm" || config is null || (bool)row["handledBefore"]!)
                {
                    continue;
                }

                var id = (uint)row["id"]!;
                var text = (string?)row["text"];
                var verdict = LogMessageDecider.Decide(id, row["p"]!.AsArray().Count, text, config);
                var prevented = verdict is { Action: VerdictAction.Block, Soft: false };
                checkedRows++;
                if (prevented != (bool)row["prevented"]!)
                {
                    diffs.Add($"{Path.GetFileName(path)} id={id} recorded={(bool)row["prevented"]!} new={verdict} text={text}");
                }
                // v2 captures also record the verdict, which tells Allow, no verdict and soft hides apart
                else if (row["verdict"] is JsonObject recorded &&
                         ((string)recorded["action"]! != verdict.Action.ToString() ||
                          (string)recorded["source"]! != verdict.Source.ToString() ||
                          (string?)recorded["rule"] != verdict.Rule ||
                          (bool)recorded["soft"]! != verdict.Soft))
                {
                    diffs.Add($"{Path.GetFileName(path)} id={id} recorded={recorded.ToJsonString()} new={verdict} text={text}");
                }
            }
        }

        TestContext.Out.WriteLine($"{checkedRows} LogMessage rows replayed, {diffs.Count} differ");
        Assert.That(checkedRows, Is.GreaterThan(0));
        Assert.That(diffs, Is.Empty,
            $"{diffs.Count} of {checkedRows} LogMessage rows differ:\n{string.Join("\n", diffs.Take(40))}");
    }

    private static string[] CorpusFiles()
    {
        var dir = Path.Combine(Path.GetDirectoryName(SourceFile())!, "Corpus");
        return Directory.Exists(dir) ? Directory.GetFiles(dir, "*.jsonl") : [];
    }

    private static string SourceFile([CallerFilePath] string path = "") => path;

    public class NoopLog : DispatchProxy
    {
        public static IPluginLog Create() => Create<IPluginLog, NoopLog>();

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            targetMethod is { ReturnType.IsValueType: true } && targetMethod.ReturnType != typeof(void)
                ? Activator.CreateInstance(targetMethod.ReturnType)
                : null;
    }
}
