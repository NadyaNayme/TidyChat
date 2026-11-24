using Dalamud.Game.Text.SeStringHandling.Payloads;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace TidyChat;

// shortcut: dev-only replay-corpus capture for the pipeline rework (step 2), delete once the step-4 replay harness reads the corpus without needing a re-capture
public sealed partial class TidyChatPlugin
{
    private const string CaptureSelfName = "Self Player";

    private static readonly JsonSerializerOptions CaptureJson = new() { IncludeFields = true };

    private readonly Dictionary<string, string> _captureNames = new(StringComparer.Ordinal);
    private StreamWriter? _captureWriter;
    private string? _capturePath;
    private SeString? _captureChatInput;
    private SeString? _captureChatSender;
    private bool _captureChatHandledBefore;
    private bool _captureLogMessageHandledBefore;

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
        RememberCaptureName(Configuration.PlayerName, CaptureSelfName);

        var config = JsonNode.Parse(JsonSerializer.Serialize(Configuration, CaptureJson))!.AsObject();
        config["PlayerName"] = CaptureSelfName;
        config.Remove("TtlMessagesBlocked");
        WriteCapture(new
        {
            k = "cfg",
            v = 1,
            client = ClientState.ClientLanguage.ToString(),
            version = typeof(TidyChatPlugin).Assembly.GetName().Version?.ToString(),
            config
        });
        PrintCommandFeedback($"Capture started: {_capturePath}");
    }

    [Conditional("DEBUG")]
    private void StopCapture()
    {
        if (_captureWriter is null || _capturePath is null)
        {
            return;
        }

        _captureWriter.Dispose();
        _captureWriter = null;
        // names learned later in the session still need scrubbing from earlier lines
        File.WriteAllLines(_capturePath, File.ReadAllLines(_capturePath).Select(ScrubCaptureText));
    }

    [Conditional("DEBUG")]
    private void CaptureLogMessageStart(ILogMessage message) =>
        _captureLogMessageHandledBefore = message.IsHandled;

    [Conditional("DEBUG")]
    private void CaptureLogMessageEnd(ILogMessage message)
    {
        if (_captureWriter is null)
        {
            return;
        }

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

        WriteCapture(new
        {
            k = "lm",
            f = Framework.LastUpdateUTC.Ticks,
            id = message.LogMessageId,
            p = parameters,
            text = LogMessageHelper.TryExtractText(message, out var text) ? ScrubCaptureText(text) : null,
            handledBefore = _captureLogMessageHandledBefore,
            prevented = message.IsHandled
        });
    }

    [Conditional("DEBUG")]
    private void CaptureChatStart(IHandleableChatMessage message)
    {
        _captureChatInput = message.Message;
        _captureChatSender = message.Sender;
        _captureChatHandledBefore = message.IsHandled;
    }

    [Conditional("DEBUG")]
    private void CaptureChatEnd(IHandleableChatMessage message)
    {
        var chatType = FromDalamud(message.LogKind);
        if (_captureWriter is null || _captureChatInput is null ||
            LogMessageHelper.IsPlayerAuthoredChannel(chatType) || chatType is ChatType.Echo)
        {
            return;
        }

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

        WriteCapture(new
        {
            k = "chat",
            f = Framework.LastUpdateUTC.Ticks,
            ch = (int)chatType,
            src = (int)message.SourceKind,
            tgt = (int)message.TargetKind,
            sender = ScrubCaptureText(_captureChatSender?.TextValue ?? string.Empty),
            text = ScrubCaptureText(_captureChatInput.TextValue),
            output = ScrubCaptureText(message.Message.TextValue),
            handledBefore = _captureChatHandledBefore,
            hidden = message.IsHandled
        });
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
