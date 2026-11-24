using Dalamud.Game.Text.SeStringHandling.Payloads;
using Lumina.Text.ReadOnly;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace TidyChat;

// shortcut: dev-only replay-corpus capture for the pipeline rework, delete once step 5 passes both replays and no new content needs recording
public sealed partial class TidyChatPlugin
{
    private const string CaptureSelfName = "Self Player";

    private static readonly JsonSerializerOptions CaptureJson = new() { IncludeFields = true };

    private readonly Dictionary<string, string> _captureNames = new(StringComparer.Ordinal);
    private StreamWriter? _captureWriter;
    private string? _capturePath;
    private SeString? _captureChatInput;
    private SeString? _captureChatSender;
    private string _captureChatExtracted = string.Empty;
    private bool _captureChatHandledBefore;
    private bool _captureLogMessageHandledBefore;
    private LogMessageVerdict? _captureVerdict;
    private string _captureParty = string.Empty;
    private string _captureConfig = string.Empty;

    [Conditional("DEBUG")]
    private void ToggleCapture()
    {
        if (_captureWriter is not null)
        {
            StopCapture();
            PrintCommandFeedback($"Capture stopped: {_capturePath}");
            return;
        }

        if (Configuration.EnableDebugMode)
        {
            PrintCommandFeedback("Turn debug mode off before capturing; debug mode shows every line.");
            return;
        }

        var dir = Path.Combine(PluginInterface.GetPluginConfigDirectory(), "capture");
        Directory.CreateDirectory(dir);
        _capturePath = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd-HHmmss}.jsonl");
        _captureWriter = new StreamWriter(_capturePath) { AutoFlush = true };
        _captureNames.Clear();
        _captureParty = string.Empty;
        RememberCaptureName(Configuration.PlayerName, CaptureSelfName);
        // NPCs address the player by first name alone, which no payload marks
        if (Configuration.PlayerName.Split(' ') is [{ Length: >= 3 } firstName, _])
        {
            _captureNames.TryAdd(firstName, "Self");
        }

        _captureConfig = string.Empty;
        _chat._logSync.Expired = (id, blocked, text) => WriteCapture(new
        {
            k = "unclaimed",
            f = Framework.LastUpdateUTC.Ticks,
            id,
            blocked,
            text = text is null ? null : ScrubCaptureText(text)
        });
        CaptureConfigIfChanged();
        PrintCommandFeedback($"Capture started: {_capturePath}");
    }

    // settings changed mid-capture would make later rows replay against the wrong config
    private void CaptureConfigIfChanged()
    {
        var config = JsonNode.Parse(JsonSerializer.Serialize(Configuration, CaptureJson))!.AsObject();
        config["PlayerName"] = CaptureSelfName;
        config.Remove("TtlMessagesBlocked");
        var json = config.ToJsonString();
        if (string.Equals(json, _captureConfig, StringComparison.Ordinal))
        {
            return;
        }

        _captureConfig = json;
        WriteCapture(new
        {
            k = "cfg",
            v = 2,
            client = ClientState.ClientLanguage.ToString(),
            version = typeof(TidyChatPlugin).Assembly.GetName().Version?.ToString(),
            config
        });
    }

    [Conditional("DEBUG")]
    private void StopCapture()
    {
        if (_captureWriter is null || _capturePath is null)
        {
            return;
        }

        _chat._logSync.Expired = null;
        _captureWriter.Dispose();
        _captureWriter = null;
        // names learned later in the session still need scrubbing from earlier lines
        File.WriteAllLines(_capturePath, File.ReadAllLines(_capturePath).Select(ScrubCaptureText));
    }

    [Conditional("DEBUG")]
    private void CaptureLogMessageStart(ILogMessage message)
    {
        _captureLogMessageHandledBefore = message.IsHandled;
        _captureVerdict = null;
    }

    [Conditional("DEBUG")]
    private void CaptureLogMessageVerdict(LogMessageVerdict verdict) => _captureVerdict = verdict;

    [Conditional("DEBUG")]
    private void CaptureLogMessageEnd(ILogMessage message)
    {
        if (_captureWriter is null)
        {
            return;
        }

        CaptureConfigIfChanged();

        var parameters = new List<object?>(message.ParameterCount);
        for (var i = 0; i < message.ParameterCount; i++)
        {
            if (message.TryGetIntParameter(i, out var number))
            {
                parameters.Add(number);
            }
            else if (message.TryGetStringParameter(i, out var str))
            {
                parameters.Add(ScrubCaptureText(str.ExtractText()));
            }
            else
            {
                parameters.Add(null);
            }
        }

        var source = CaptureEntity(message.SourceEntity);
        var target = CaptureEntity(message.TargetEntity);
        WriteCapture(new
        {
            k = "lm",
            f = Framework.LastUpdateUTC.Ticks,
            id = message.LogMessageId,
            p = parameters,
            source,
            target,
            text = LogMessageHelper.TryExtractText(message, out var text) ? ScrubCaptureText(text) : null,
            handledBefore = _captureLogMessageHandledBefore,
            prevented = message.IsHandled,
            verdict = _captureVerdict is { } v
                ? new
                {
                    action = v.Action.ToString(),
                    source = v.Source.ToString(),
                    rule = v.Rule is null ? null : ScrubCaptureText(v.Rule)
                }
                : null
        });
    }

    [Conditional("DEBUG")]
    private void CaptureChatStart(IHandleableChatMessage message)
    {
        _captureChatInput = message.Message;
        _captureChatSender = message.Sender;
        _captureChatHandledBefore = message.IsHandled;
        try { _captureChatExtracted = new ReadOnlySeString(message.Message.Encode()).ExtractText(); }
        catch { _captureChatExtracted = message.Message.TextValue; }
    }

    [Conditional("DEBUG")]
    private void CaptureChatEnd(IHandleableChatMessage message)
    {
        var chatType = ChatPipeline.FromDalamud(message.LogKind);
        if (_captureWriter is null || _captureChatInput is null ||
            LogMessageHelper.IsPlayerAuthoredChannel(chatType) || chatType is ChatType.Echo)
        {
            return;
        }

        CaptureConfigIfChanged();
        foreach (var payload in _captureChatInput.Payloads.Concat(_captureChatSender?.Payloads ?? []))
        {
            if (payload is PlayerPayload player)
            {
                RememberCaptureName(player.PlayerName, null);
            }
        }
        foreach (var member in PartyList)
        {
            RememberCaptureName(member.Name.TextValue, null);
        }

        // party-only loot rolls and the plugin passthrough read the live roster, so replay needs it
        var party = PartyList.Select(member => ScrubCaptureText(member.Name.TextValue)).ToList();
        var partyKey = string.Join('|', party);
        if (!string.Equals(partyKey, _captureParty, StringComparison.Ordinal))
        {
            _captureParty = partyKey;
            WriteCapture(new { k = "party", f = Framework.LastUpdateUTC.Ticks, names = party });
        }

        WriteCapture(new
        {
            k = "chat",
            f = Framework.LastUpdateUTC.Ticks,
            ch = (int)chatType,
            src = (int)message.SourceKind,
            tgt = (int)message.TargetKind,
            sender = ScrubCaptureText(_captureChatSender?.TextValue ?? string.Empty),
            text = ScrubCaptureText(_captureChatInput.TextValue),
            extracted = ScrubCaptureText(_captureChatExtracted),
            output = ScrubCaptureText(message.Message.TextValue),
            loginWindow = DateTime.UtcNow < _chat._serverAnnouncementLoginGraceEnd,
            handledBefore = _captureChatHandledBefore,
            hidden = message.IsHandled
        });
    }

    private object? CaptureEntity(ILogMessageEntity? entity)
    {
        if (entity is null)
        {
            return null;
        }

        var name = entity.Name.ExtractText();
        if (entity.IsPlayer)
        {
            RememberCaptureName(name, null);
        }
        return new { name = ScrubCaptureText(name), isPlayer = entity.IsPlayer };
    }

    private void RememberCaptureName(string? name, string? placeholder)
    {
        if (string.IsNullOrWhiteSpace(name) || _captureNames.ContainsKey(name))
        {
            return;
        }

        placeholder ??= $"P{_captureNames.Count} Other";
        _captureNames[name] = placeholder;
        var parts = name.Split(' ');
        var fake = placeholder.Split(' ');
        if (parts.Length == 2 && parts[0].Length > 0 && parts[1].Length > 0)
        {
            _captureNames.TryAdd($"{parts[0]} {parts[1][0]}.", $"{fake[0]} {fake[1][0]}.");
            _captureNames.TryAdd($"{parts[0][0]}. {parts[1]}", $"{fake[0][0]}. {fake[1]}");
            _captureNames.TryAdd($"{parts[0][0]}. {parts[1][0]}.", $"{fake[0][0]}. {fake[1][0]}.");
        }
    }

    private string ScrubCaptureText(string text)
    {
        foreach (var (name, placeholder) in _captureNames.OrderByDescending(pair => pair.Key.Length))
        {
            text = text.Replace(name, placeholder, StringComparison.OrdinalIgnoreCase);
        }
        return text;
    }

    private void WriteCapture(object record) =>
        _captureWriter?.WriteLine(JsonSerializer.Serialize(record, CaptureJson));
}
