using ChatTwo.Code;
using Dalamud.Game;
using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using Dalamud.Plugin.Services;
using Lumina;
using Lumina.Excel.Sheets;
using Lumina.Text.ReadOnly;
using NUnit.Framework;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Json.Nodes;
using TidyChat.Data;
using TidyChat.Pipeline;
using TidyChat.Settings;
using TidyChat.Utility;
namespace TidyChat.Tests;

[TestFixture]
[NonParallelizable]
public class CorpusReplayTests
{
    internal const string DefaultSqpack =
        @"C:\Program Files (x86)\SquareEnix\FINAL FANTASY XIV - A Realm Reborn\game\sqpack";

    private static readonly JsonSerializerOptions CaptureJson = new() { IncludeFields = true };

    // IDs added to a rule after the captures were recorded: the old "no rules" verdict is expected to change to this rule
    private static readonly Dictionary<uint, string> IdsAddedToRules = new()
    {
        [2031] = "ShowObtainedQuestItems",
        [2374] = "ShowDungeonMechanicMessages",
        [2824] = "ShowDungeonMechanicMessages",
        [2825] = "ShowDungeonMechanicMessages"
    };

    // hook text without its parameters failed the word check; the option's own number now decides (chat outcome unchanged)
    private static readonly Dictionary<uint, string> NumberNowDecides = new()
    {
        [60] = "ShowInviteeJoins",
        [1531] = "ShowDutyCommenceMessage",
        [3512] = "ShowMeasuringIlms"
    };

    // chat lines whose recorded outcome changed on purpose after recording, with the outcome now expected
    private static readonly (Regex Text, bool Hidden)[] AcceptedChatChanges =
    [
        // bait lines only showed through the fishing-hole template's lone word "line"
        (new Regex(@"^You apply .+ to your line\.$", RegexOptions.None, TimeSpan.FromSeconds(1)), true),
        // quest texts the game prints without a LogMessage, so they can't be told from plugin lines
        (new Regex("^There is something in the water|wounds indicate that it was felled|^You have unlocked the Parley",
            RegexOptions.None, TimeSpan.FromSeconds(1)), false)
    ];

    private ClientLanguage _language;
    private Func<long> _clock = null!;
    private Action<string> _clipboard = null!;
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
        TidyChatPlugin.LoadTribalCurrencies(gameData.GetExcelSheet<BeastTribe>()!);
        ItemMarkerCatalog.Load(gameData.GetExcelSheet<Item>()!, log);
        TidyChatPlugin.LoadTomestones(gameData.GetExcelSheet<TomestonesItem>()!);
        TidyChatPlugin.LoadFishingFlavorMessages(gameData.GetExcelSheet<FishingSpot>()!,
            gameData.GetExcelSheet<FishParameter>()!);
        ServerAnnouncementCatalog.Load(gameData.GetExcelSheet<Lobby>(), gameData.GetExcelSheet<Addon>(),
            gameData.GetExcelSheet<LogMessage>(), log);
        _clock = Clock.NowMs;
        _clipboard = BetterStrings.SetClipboard;
        BetterStrings.SetClipboard = static _ => { };
    }

    [OneTimeTearDown]
    public void RestoreGlobals()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string>());
        ItemMarkerCatalog.ResetForTests();
        TidyChatPlugin.Tomestones = [];
        TidyChatPlugin.TribalCurrencies = [];
        TidyChatPlugin.FishingFlavorMessages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        TreasureDungeonHelper.Reset();
        EnemyCastLogHelper.Clear();
        if (_clock is not null)
        {
            Clock.NowMs = _clock;
            BetterStrings.SetClipboard = _clipboard;
        }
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
                checkedRows++;
                // older captures hard-blocked on the hook: every line they prevented must still be a block
                if ((bool)row["prevented"]! && verdict.Action is not VerdictAction.Block)
                {
                    diffs.Add($"{Path.GetFileName(path)} id={id} recorded={(bool)row["prevented"]!} new={verdict} text={text}");
                }
                // v2 captures also record the verdict, which tells Allow, no verdict and soft hides apart
                else if (row["verdict"] is JsonObject recorded &&
                         !((string)recorded["source"]! == nameof(VerdictSource.NoRules) &&
                           IdsAddedToRules.TryGetValue(id, out var addedTo) && verdict.Rule == addedTo) &&
                         !((string)recorded["source"]! == nameof(VerdictSource.None) &&
                           NumberNowDecides.TryGetValue(id, out var decidedBy) && verdict.Rule == decidedBy) &&
                         ((string)recorded["action"]! != verdict.Action.ToString() ||
                          (string)recorded["source"]! != verdict.Source.ToString() ||
                          (string?)recorded["rule"] != verdict.Rule))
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

    [Test]
    public void Chat_handling_matches_recorded_output()
    {
        var gated = new List<string>();
        var report = new List<string>();
        var checkedRows = 0;
        foreach (var path in CorpusFiles())
        {
            var file = Path.GetFileName(path);
            int rows = 0, hiddenDiffs = 0, outputDiffs = 0;
            ReplayChat(path, null, (row, _, message) =>
            {
                rows++;
                checkedRows++;
                string? diff = null;
                var accepted = AcceptedChatChanges.Any(change =>
                    change.Hidden == message.IsHandled && change.Text.IsMatch((string)row["text"]!));
                if (message.IsHandled != (bool)row["hidden"]! && !accepted)
                {
                    hiddenDiffs++;
                    diff = $"hidden recorded={(bool)row["hidden"]!}";
                }
                else if (!message.IsHandled && message.Message.TextValue != (string)row["output"]!)
                {
                    outputDiffs++;
                    diff = $"output recorded=\"{(string)row["output"]!}\" new=\"{message.Message.TextValue}\"";
                }
                if (diff is null)
                {
                    return;
                }

                var entry = $"{file} ch={(int)row["ch"]!} {diff} text={(string)row["text"]!}";
                report.Add(entry);
                // v1 rows lack the login-window flag and extracted text; only v2 files gate the test
                if (row["extracted"] is not null)
                {
                    gated.Add(entry);
                }
            });
            TestContext.Out.WriteLine($"{file}: {rows} chat rows, {hiddenDiffs} hidden diffs, {outputDiffs} output diffs");
        }

        foreach (var entry in report)
        {
            TestContext.Out.WriteLine(entry);
        }
        Assert.That(checkedRows, Is.GreaterThan(0));
        Assert.That(gated, Is.Empty,
            $"{gated.Count} v2 chat rows differ:\n{string.Join("\n", gated.Take(40))}");
    }

    // dev tool for refactors: dumps every outcome under forced settings, diff two runs to prove no behaviour change
    [Test]
    [Explicit]
    public void Dump_outcomes_under_forced_settings()
    {
        var dir = Environment.GetEnvironmentVariable("TIDYCHAT_REPLAY_DUMP");
        if (string.IsNullOrEmpty(dir))
        {
            Assert.Ignore("Set TIDYCHAT_REPLAY_DUMP to a folder.");
        }

        Directory.CreateDirectory(dir);
        var ruleToggles = typeof(Configuration).GetProperties()
            .Where(p => p.PropertyType == typeof(bool) && p.CanWrite &&
                        (p.Name.StartsWith("Show", StringComparison.Ordinal) ||
                         p.Name.StartsWith("Hide", StringComparison.Ordinal)))
            .ToList();
        (string Name, Action<Configuration>? Tweak)[] variants =
        [
            ("recorded", null),
            ("all-off", c => ruleToggles.ForEach(p => p.SetValue(c, false))),
            ("all-on", c => ruleToggles.ForEach(p => p.SetValue(c, true))),
            ("recorded-debug", c => c.EnableDebugMode = true)
        ];
        foreach (var (name, tweak) in variants)
        {
            using var writer = new StreamWriter(Path.Combine(dir, $"{name}.txt"));
            foreach (var path in CorpusFiles())
            {
                var file = Path.GetFileName(path);
                var current = 0;
                ReplayChat(path, tweak,
                    (_, line, message) => writer.WriteLine(
                        $"{file}:{line} chat hidden={message.IsHandled} out={message.Message.TextValue}"),
                    (_, line, verdict) =>
                    {
                        current = line;
                        writer.WriteLine($"{file}:{line} lm {verdict}");
                    },
                    (id, blocked, text) => writer.WriteLine(
                        $"{file}:{current} unclaimed id={id} blocked={blocked} text={text?.ReplaceLineEndings(" ")}"));
            }
        }
    }

    private static void ReplayChat(string path, Action<Configuration>? tweak,
        Action<JsonObject, int, FakeChatMessage> onChat, Action<JsonObject, int, LogMessageVerdict>? onLogMessage = null,
        Action<uint?, bool, string?>? onUnclaimed = null)
    {
        long frameMs = 0;
        Clock.NowMs = () => frameMs;
        TreasureDungeonHelper.Reset();
        EnemyCastLogHelper.Clear();
        IReadOnlyList<string> party = [];
        ChatPipeline? plugin = null;
        var lineNumber = 0;
        foreach (var line in File.ReadLines(path))
        {
            lineNumber++;
            var row = JsonNode.Parse(line)!.AsObject();
            var kind = (string)row["k"]!;
            if (kind == "cfg")
            {
                plugin ??= new ChatPipeline
                {
                    PartyNames = () => party,
                    RewriteInstanceMessage = static (message, _) => message
                };
                plugin._logSync.Expired = onUnclaimed;
                var config = row["config"].Deserialize<Configuration>(CaptureJson)!;
                tweak?.Invoke(config);
                plugin.Configuration = config;
                continue;
            }
            if (row["f"] is { } frame)
            {
                frameMs = (long)frame / TimeSpan.TicksPerMillisecond;
            }
            if (kind == "party")
            {
                party = row["names"].Deserialize<List<string>>()!;
                continue;
            }
            if (kind is not ("lm" or "chat") || plugin is null ||
                (bool)row["handledBefore"]!)
            {
                continue;
            }

            if (kind == "lm")
            {
                var id = (uint)row["id"]!;
                var lmText = (string?)row["text"];
                var verdict = LogMessageDecider.Decide(id, row["p"]!.AsArray().Count, lmText, plugin.Configuration);
                // older captures hard-blocked this line, so no chat line follows to claim the verdict
                if (!(bool)row["prevented"]!)
                {
                    plugin.RememberLogMessageVerdict(id, lmText ?? LogMessageHelper.StringParameterText(
                        row["p"]!.AsArray().Select(p => p is JsonValue v && v.TryGetValue<string>(out var s) ? s : null)), verdict);
                }
                onLogMessage?.Invoke(row, lineNumber, verdict);
                continue;
            }
            if (kind != "chat")
            {
                continue;
            }

            var text = (string)row["text"]!;
            var sender = (string)row["sender"]!;
            var message = new FakeChatMessage
            {
                LogKind = (XivChatType)(int)row["ch"]!,
                SourceKind = (XivChatRelationKind)(int)row["src"]!,
                TargetKind = (XivChatRelationKind)(int)row["tgt"]!,
                Sender = sender.Length > 0 ? new SeString(new TextPayload(sender)) : new SeString(),
                Message = new SeString(new TextPayload(text))
            };
            var extracted = (string?)row["extracted"] ?? text;
            plugin._serverAnnouncementLoginGraceEnd =
                (bool?)row["loginWindow"] == true ? DateTime.MaxValue : DateTime.MinValue;
            plugin.HandleChat(message, text, extracted);
            onChat(row, lineNumber, message);
        }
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
