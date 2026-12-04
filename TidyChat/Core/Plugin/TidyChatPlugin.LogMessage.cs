using Lumina.Text.ReadOnly;
using System.Threading;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private void OnLogMessage(ILogMessage message)
    {
        try
        {
            OnLogMessageInner(message);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "TidyChat failed to handle LogMessage {LogMessageId}", message.LogMessageId);
        }
    }

    private void OnLogMessageInner(ILogMessage message)
    {
        if (message.IsHandled)
        {
            return;
        }

        var text = LogMessageHelper.TryExtractText(message, out var extracted) ? extracted : null;
        var verdict = LogMessageDecider.Decide(message.LogMessageId, message.ParameterCount, text, Configuration);
        var id = message.LogMessageId;
        if (_chat.SilencesAtSource(id, message.ParameterCount, text, verdict))
        {
            message.PreventOriginal();
            Interlocked.Increment(ref _chat._sessionBlockedMessages);
        }
        else
        {
            // otherwise the chat side hides the line, so sounds and flytext survive and custom Allow filters get the last word
            _chat.RememberLogMessageVerdict(id, text ?? LogMessageHelper.StringParameterText(
                Enumerable.Range(0, message.ParameterCount).Select(i =>
                    message.TryGetStringParameter(i, out var value) ? value.ExtractText() : null)), verdict);
        }

        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                EmitBlockedXllog($"[LogMessage] BLOCKED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                EmitDebugXllog($"[LogMessage] ALLOWED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                if (verdict.Source is VerdictSource.HiddenTribalCurrency)
                {
                    EmitBlockedXllog($"[LogMessage] BLOCKED by allied society currency hide (ID: {id})");
                }
                break;
            case { Action: VerdictAction.Block }:
                EmitBlockedXllog(FormatLogMessageDecision("BLOCKED", verdict.Rule, id, verdict.Detail));
                if (verdict.Source is VerdictSource.Rule && !string.IsNullOrEmpty(text))
                {
                    PrintBetterNoviceNetworkMessage(id);
                }
                break;
            case { Action: VerdictAction.Allow }:
                EmitDebugXllog(FormatLogMessageDecision("ALLOWED", verdict.Rule, id, verdict.Detail));
                break;
            case { Source: VerdictSource.NoRules } when Configuration.EnableDebugMode &&
                                                       _loggedUnmatchedLogMessageIds.Add(id):
                Log.Debug(text is null
                    ? $"[LogMessage] Unmatched ID: {id} | Params: {message.ParameterCount}"
                    : $"[LogMessage] Unmatched ID: {id} | Params: {message.ParameterCount} | Text: {text}");
                break;
        }
    }

    private void PrintBetterNoviceNetworkMessage(uint logMessageId)
    {
        if (!Configuration.BetterNoviceNetworkMessage || Configuration.EnableDebugMode)
        {
            return;
        }

        if (logMessageId is 7027 or 7011)
        {
            ChatGui.Print(Better.NoviceNetworkJoinMessage(Configuration));
        }
        else if (logMessageId == 7030)
        {
            ChatGui.Print(Better.NoviceNetworkLeaveMessage(Configuration));
        }
    }

    private static string FormatLogMessageDecision(string verb, string? ruleName, uint logMessageId,
        string? matchDetail)
    {
        var line = $"[LogMessage] {verb} by {ruleName} (ID: {logMessageId})";
        return string.IsNullOrEmpty(matchDetail) ? line : $"{line} | {matchDetail}";
    }

    public static void ClearPendingLogMessageAllows() => Instance?._chat._logSync.Clear();

    private void OnChat(IHandleableChatMessage message)
    {
        if (message.IsHandled)
        {
            return;
        }

        var rawTextValue = message.Message.TextValue;
        string extractedTextValue;
        try { extractedTextValue = new ReadOnlySeString(message.Message.Encode()).ExtractText(); }
        catch { extractedTextValue = rawTextValue; }
        _chat.HandleChat(message, rawTextValue, extractedTextValue);
    }
}
