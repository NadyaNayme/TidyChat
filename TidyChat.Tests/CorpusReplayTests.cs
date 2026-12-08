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
        GameItems.Load(gameData.GetExcelSheet<LogMessage>()!, gameData.GetExcelSheet<Item>()!);
        s_messages = gameData.GetExcelSheet<LogMessage>();
        TidyChatPlugin.LoadTomestones(gameData.GetExcelSheet<TomestonesItem>()!);
        _clock = Clock.NowMs;
        _clipboard = BetterStrings.SetClipboard;
        BetterStrings.SetClipboard = static _ => { };
    }

    [OneTimeTearDown]
    public void RestoreGlobals()
    {
        LogMessageCatalog.LoadForTests(new Dictionary<uint, string>());
        TidyChatPlugin.Tomestones = [];
        TidyChatPlugin.TribalCurrencies = [];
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
            Assert.That(NumberDecider.Decide(new GameMessage(1232, [18812, 0], XivChatRelationKind.LocalPlayer, XivChatRelationKind.None),
                    ChatType.LootNotice, new Configuration { ShowObtainedQuestItems = false, ShowObtainedItems = true }).Action,
                Is.EqualTo(VerdictAction.Allow), "boss loot with quest items hidden");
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
            Configuration = new Configuration { ShowChatOnlyMessages = option }
        };
        var message = new FakeChatMessage { LogKind = XivChatType.SystemMessage, Message = new SeString(new TextPayload("Erin Foo is now the party leader.")) };
        pipeline.HandleChat(message, message.Message.TextValue, message.Message.TextValue,
            new GameMessage(id, [], XivChatRelationKind.OtherPlayer, XivChatRelationKind.None));

        Assert.That(message.IsHandled, Is.EqualTo(hidden));
    }

    // TIDYCHAT_WRITE_BASELINE=1 records it once; otherwise it is only compared, never rewritten
    [Test]
    public void Outcomes_match_the_baseline()
    {
        var file = Path.Combine(Path.GetDirectoryName(SourceFile())!, "Corpus", "baseline.txt");
        var write = Environment.GetEnvironmentVariable("TIDYCHAT_WRITE_BASELINE") == "1";
        if (!write && !File.Exists(file))
        {
            Assert.Ignore("No Corpus/baseline.txt; record one with TIDYCHAT_WRITE_BASELINE=1.");
        }

        var lines = new List<string>();
        foreach (var (name, seed, debug) in new[] { ("recorded", 0, false), ("debug", 0, true), ("seed1", 1, false), ("seed2", 2, false), ("seed3", 3, false) })
        {
            foreach (var path in CorpusFiles())
            {
                var corpus = Path.GetFileName(path);
                ReplayChat(path, config => { Shuffle(config, seed); config.EnableDebugMode = debug; },
                    (_, line, message) => lines.Add(
                        $"{name} {corpus}:{line} hidden={message.IsHandled} out={message.Message.TextValue.ReplaceLineEndings(" ")}"));
            }
        }

        if (write)
        {
            File.WriteAllLines(file, lines);
            return;
        }
        var expected = File.ReadAllLines(file);
        if (!lines.SequenceEqual(expected))
        {
            File.WriteAllLines(Path.ChangeExtension(file, ".new.txt"), lines);
        }
        var diffs = lines.Zip(expected).Where(pair => pair.First != pair.Second)
            .Select(pair => $"was: {pair.Second}\nnow: {pair.First}").ToList();
        Assert.That(lines, Has.Count.EqualTo(expected.Length));
        Assert.That(diffs, Is.Empty, $"{diffs.Count} lines differ:\n{string.Join("\n", diffs.Take(30))}");
    }

    // each option flips by its own name, so adding or removing one leaves the others as they were
    private static void Shuffle(Configuration config, int seed)
    {
        config.EnableDebugMode = false;
        if (seed == 0)
        {
            return;
        }
        foreach (var option in typeof(Configuration).GetProperties().Where(p => p.PropertyType == typeof(bool) && p.CanWrite &&
                     (p.Name.StartsWith("Show", StringComparison.Ordinal) || p.Name.StartsWith("Hide", StringComparison.Ordinal))))
        {
            option.SetValue(config, new Random(option.Name.Aggregate(seed, (hash, c) => unchecked((hash * 31) + c))).Next(2) == 0);
        }
    }

    // with silencing on, a line stopped at the hook never reaches chat, so chat must hide it too
    [Test]
    public void Silenced_lines_are_hidden_in_chat()
    {
        var wrong = new List<string>();
        foreach (var seed in new[] { 0, 1, 2, 3 })
        {
            foreach (var path in CorpusFiles())
            {
                ChatPipeline? silencer = null;
                ReplayChat(path, config =>
                {
                    Shuffle(config, seed);
                    config.SilenceHiddenLines = true;
                    silencer = new ChatPipeline { Configuration = config };
                }, (row, _, message) =>
                {
                    if (s_lastMessage is { } game && !message.IsHandled &&
                        LogMessageCatalog.GetChatTypeForId(game.Id) is { } channel &&
                        silencer!.SilencesAtSource(game, channel, NumberDecider.Decide(game, channel, silencer.Configuration)))
                    {
                        wrong.Add($"seed={seed} #{game.Id} {(string)row["text"]!}");
                    }
                });
            }
        }
        Assert.That(wrong, Is.Empty, string.Join("\n", wrong.Distinct().Take(30)));
    }

    private static void ReplayChat(string path, Action<Configuration>? tweak, Action<JsonObject, int, FakeChatMessage> onChat)
    {
        var queue = new List<(uint Id, string? Text, int[] Values)>();
        long frameMs = 0;
        Clock.NowMs = () => frameMs;
        TreasureDungeonHelper.Reset();
        EnemyCastLogHelper.Clear();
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
                    RewriteInstanceMessage = static (message, _) => message,
                    CurrentDutyName = static () => "the duty",
                    KeyItemName = static id => $"key item {id}"
                };
                var config = row["config"].Deserialize<Configuration>(CaptureJson)!;
                tweak?.Invoke(config);
                plugin.Configuration = config;
                continue;
            }
            if (row["f"] is { } frame)
            {
                frameMs = (long)frame / TimeSpan.TicksPerMillisecond;
            }
            if (kind is not ("lm" or "chat") || plugin is null || (bool)row["handledBefore"]!)
            {
                continue;
            }

            if (kind == "lm")
            {
                var id = (uint)row["id"]!;
                // older recordings stopped this line early, so no chat line follows
                if (!(bool)row["prevented"]! && PrintsToChat(id))
                {
                    queue.Add((id, (string?)row["text"],
                        [.. row["p"]!.AsArray().Select(p => p is JsonValue v && v.TryGetValue<int>(out var n) ? n : 0)]));
                }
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
             !LogMessageCatalog.HasTokens(next.Id)));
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
