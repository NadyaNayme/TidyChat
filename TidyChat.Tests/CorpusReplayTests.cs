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

    // numbers added to a rule after recording, so their outcome changes to that rule
    private static readonly Dictionary<uint, string> IdsAddedToRules = new()
    {
        [2031] = "ShowObtainedQuestItems",
        [2374] = "ShowDungeonMechanicMessages",
        [2824] = "ShowDungeonMechanicMessages",
        [2012] = "ShowArenaSealing",
        [2013] = "ShowArenaSealing",
        [2014] = "ShowArenaSealing",
        [1532] = "ShowDutyTimeRemaining",
        [7101] = "ShowDutyTimeRemaining",
        [3780] = "ShowChallengeLogComplete",
        [3781] = "ShowChallengeLogProgress",
        [3782] = "ShowChallengeLogProgress",
        [3783] = "ShowChallengeLogProgress",
        [1602] = "ShowQuestComplete",
        [1601] = "ShowQuestProgress",
        [1603] = "ShowQuestProgress",
        [1604] = "ShowQuestProgress",
        [1358] = "ShowLevequestObjectives",
        [1421] = "ShowLevequestObjectives",
        [1521] = "ShowLevequestObjectives",
        [1788] = "ShowCustomDeliveries",
        [1793] = "ShowCustomDeliveries",
        [1796] = "ShowCustomDeliveries",
        [5392] = "ShowCustomDeliveries",
        [5502] = "ShowCustomDeliveries",
        [5509] = "ShowCustomDeliveries",
        [5511] = "ShowCustomDeliveries",
        [5524] = "ShowCustomDeliveries",
        [5540] = "ShowCustomDeliveries",
        [5547] = "ShowCustomDeliveries",
        [5554] = "ShowCustomDeliveries",
        [5587] = "ShowCustomDeliveries",
        [5590] = "ShowCustomDeliveries",
        [1114] = "ShowFishGuideEntries",
        [3522] = "ShowBaitApplied",
        [5558] = "ShowBaitApplied",
        [2825] = "ShowDungeonMechanicMessages"
    };

    // decided by number now, with the same outcome in chat
    private static readonly Dictionary<uint, string> NumberNowDecides = new()
    {
        [60] = "ShowInviteeJoins",
        [1531] = "ShowDutyCommenceMessage",
        [3512] = "ShowMeasuringIlms"
    };

    // changed on purpose after recording, with the new outcome
    private static readonly (Regex Text, bool Hidden)[] AcceptedChatChanges =
    [
        // these only showed because "line" matched the fishing hole message
        (new Regex(@"^You apply .+ to your line\.$", RegexOptions.None, TimeSpan.FromSeconds(1)), true),
        // printed without a game message, just like plugin lines
        (new Regex("^There is something in the water|wounds indicate that it was felled|^You have unlocked the Parley",
            RegexOptions.None, TimeSpan.FromSeconds(1)), false)
    ];

    private static Lumina.Excel.ExcelSheet<LogMessage>? s_messages;
    private static GameMessage? s_lastMessage;
    private static Configuration s_config = new();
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
        GameItems.Load(gameData.GetExcelSheet<LogMessage>()!, gameData.GetExcelSheet<Item>()!);
        s_messages = gameData.GetExcelSheet<LogMessage>();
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
                // older recordings stopped lines early, and those must still be blocked
                if ((bool)row["prevented"]! && verdict.Action is not VerdictAction.Block)
                {
                    diffs.Add($"{Path.GetFileName(path)} id={id} recorded={(bool)row["prevented"]!} new={verdict} text={text}");
                }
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
                var accepted = (s_lastMessage is { } game && IdsAddedToRules.ContainsKey(game.Id)) ||
                    AcceptedChatChanges.Any(change =>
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
                // older recordings miss some fields, so only newer ones can fail the test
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

    [Test]
    public void Items_and_players_decide_without_words()
    {
        var tomestone = TidyChatPlugin.Tomestones[0];
        var config = new Configuration
        {
            HideObtainedVenture = true, HideObtainedAlliedSeals = true, HideObtainedNuts = true,
            ShowLootRoll = true, ShowOthersLootRoll = false
        };
        config.HideTomestoneById[tomestone.RowId] = true;

        Assert.Multiple(() =>
        {
            Assert.That(Decide(2164, [50, (int)tomestone.ItemId]), Is.EqualTo(VerdictAction.Block), "tomestone");
            Assert.That(Decide(751, [21072, 2]), Is.EqualTo(VerdictAction.Block), "venture");
            Assert.That(Decide(1232, [18812, 0]), Is.EqualTo(VerdictAction.Allow), "boss loot with allied seals hidden");
            Assert.That(Decide(3599, [40, 41784, 0]), Is.EqualTo(VerdictAction.Allow), "scrips with Sack of Nuts hidden");
            Assert.That(Decide(1231, [31450, 0, 29, 1], ChatType.LootRoll), Is.EqualTo(VerdictAction.Allow), "own roll");
            Assert.That(Decide(1231, [31450, 0, 29, 1], ChatType.LootRoll, XivChatRelationKind.PartyMember),
                Is.EqualTo(VerdictAction.Block), "party roll");
        });

        VerdictAction Decide(uint id, int[] values, ChatType channel = ChatType.LootNotice,
            XivChatRelationKind source = XivChatRelationKind.LocalPlayer) =>
            NumberDecider.Decide(new GameMessage(id, values, source, XivChatRelationKind.None), channel, config).Action;
    }

    [TestCase(64u, true, false)]
    [TestCase(64u, false, true)]
    [TestCase(1355u, true, true)]
    public void Messages_without_an_option_show_only_when_they_appear_nowhere_else(uint id, bool option, bool hidden)
    {
        var pipeline = new ChatPipeline
        {
            ByNumber = true, Configuration = new Configuration { ShowChatOnlyMessages = option }, PartyNames = static () => []
        };
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload("Erin Foo is now the party leader.")) };
        pipeline.HandleChat(message, message.Message.TextValue, message.Message.TextValue,
            new GameMessage(id, [], XivChatRelationKind.OtherPlayer, XivChatRelationKind.None));

        Assert.That(message.IsHandled, Is.EqualTo(hidden));
    }

    [Test]
    [Explicit]
    public void Number_decisions_match_the_old_ones()
    {
        var totals = new Dictionary<string, int>(StringComparer.Ordinal);
        var samples = new Dictionary<string, string>(StringComparer.Ordinal);
        var lines = 0;
        foreach (var seed in Enumerable.Range(0, int.Parse(Environment.GetEnvironmentVariable("TIDYCHAT_SEEDS") ?? "1", System.Globalization.CultureInfo.InvariantCulture)))
        {
            foreach (var path in CorpusFiles())
            {
                var old = new List<bool>();
                ReplayChat(path, config => Shuffle(config, seed), (_, _, message) => old.Add(message.IsHandled));
                var index = 0;
                ReplayChat(path, config => { Shuffle(config, seed); s_config = config; }, (row, _, message) =>
                {
                    lines++;
                    if (old[index++] == message.IsHandled)
                    {
                        return;
                    }
                    var text = (string)row["text"]!;
                    var verdict = s_lastMessage is { } m ? NumberDecider.Decide(m, ChatPipeline.FromDalamud(message.LogKind), s_config) : default;

                    var words = string.Join('/', Rules.AllRules.Where(rule => rule.Channel == ChatPipeline.FromDalamud(message.LogKind) &&
                        RuleMatcher.MatchesText(rule, text.ToLowerInvariant(), out var ignored)).Select(rule => $"{rule.Name}={rule.Setting(s_config)}").Distinct().Take(5));
                    var key = $"{(message.IsHandled ? "NOW HIDDEN" : "now shown ")} #{s_lastMessage?.Id} seed={Math.Min(seed, 1)} new={verdict.Action}:{verdict.Rule} old words [{words}]";
                    totals[key] = totals.GetValueOrDefault(key) + 1;
                    samples.TryAdd(key, text.ReplaceLineEndings(" "));
                }, byNumber: true);
            }
        }
        TestContext.Out.WriteLine($"DIFF {totals.Values.Sum()} of {lines} lines");
        foreach (var (key, count) in totals.OrderBy(pair => pair.Key, StringComparer.Ordinal).ThenByDescending(pair => pair.Value))
        {
            TestContext.Out.WriteLine($"DIFF {count}x {key} :: {samples[key]}");
        }
    }

    // seed 0 keeps the recorded settings, every other seed flips the show and hide options at random
    private static void Shuffle(Configuration config, int seed)
    {
        config.EnableDebugMode = false;
        if (seed == 0)
        {
            return;
        }
        var random = new Random(seed);
        foreach (var option in typeof(Configuration).GetProperties().Where(p => p.PropertyType == typeof(bool) && p.CanWrite &&
                     (p.Name.StartsWith("Show", StringComparison.Ordinal) || p.Name.StartsWith("Hide", StringComparison.Ordinal))))
        {
            option.SetValue(config, random.Next(2) == 0);
        }
    }

    // saves every outcome: compare two runs to prove a refactor changed nothing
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
        Action<uint?, bool, string?>? onUnclaimed = null, bool byNumber = false)
    {
        var queue = new List<(uint Id, string? Text, int[] Values)>();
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
                    RewriteInstanceMessage = static (message, _) => message,
                    ByNumber = byNumber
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
                // older recordings stopped this line early, so no chat line follows
                if (!(bool)row["prevented"]!)
                {
                    plugin.RememberLogMessageVerdict(id, lmText ?? LogMessageHelper.StringParameterText(
                        row["p"]!.AsArray().Select(p => p is JsonValue v && v.TryGetValue<string>(out var s) ? s : null)), verdict);
                }
                onLogMessage?.Invoke(row, lineNumber, verdict);
                if (!(bool)row["prevented"]! && PrintsToChat(id))
                {
                    queue.Add((id, lmText,
                        [.. row["p"]!.AsArray().Select(p => p is JsonValue v && v.TryGetValue<int>(out var n) ? n : 0)]));
                }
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
            s_lastMessage = NextMessage(queue, message, text);
            plugin.HandleChat(message, text, extracted, s_lastMessage);
            onChat(row, lineNumber, message);
        }
    }

    private static bool PrintsToChat(uint id) =>
        (s_messages?.GetRowOrDefault(id)?.DisplayFlags ?? 1) % 2 == 1;

    // the game prints its queue in order, so the first match is the message behind the line
    private static GameMessage? NextMessage(List<(uint Id, string? Text, int[] Values)> queue, FakeChatMessage message, string text)
    {
        var channel = ChatPipeline.FromDalamud(message.LogKind);
        if (LogMessageHelper.IsPlayerAuthoredChannel(channel))
        {
            return null;
        }
        var lower = text.ToLowerInvariant();
        var index = queue.FindIndex(next => LogMessageCatalog.GetChatTypeForId(next.Id) == channel &&
            (Letters(next.Text ?? string.Empty) == Letters(text) || LogMessageCatalog.Matches(next.Id, lower) ||
             !LogMessageCatalog.HasTokens(next.Id) || LogMessageCatalog.IsRuntimeOnly(next.Id)));
        if (index < 0)
        {
            return null;
        }
        var (id, _, values) = queue[index];
        queue.RemoveRange(0, index + 1);
        return new GameMessage(id, values, message.SourceKind, message.TargetKind);
    }

    private static string Letters(string text) =>
        new([.. text.ToLowerInvariant().Where(c => char.IsLetterOrDigit(c) && c is < '\uE000' or > '\uF8FF')]);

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
