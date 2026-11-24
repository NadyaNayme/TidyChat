using System.Threading;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private void OnLogMessage(ILogMessage message)
    {
        CaptureLogMessageStart(message);
        try
        {
            OnLogMessageInner(message);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "TidyChat failed to handle LogMessage {LogMessageId}", message.LogMessageId);
        }
        CaptureLogMessageEnd(message);
    }

    private void OnLogMessageInner(ILogMessage message)
    {
        if (!Configuration.Enabled || message.IsHandled)
        {
            return;
        }

        var text = LogMessageHelper.TryExtractText(message, out var extracted) ? extracted : null;
        var verdict = LogMessageDecider.Decide(message.LogMessageId, message.ParameterCount, text, Configuration);
        CaptureLogMessageVerdict(verdict);
        var id = message.LogMessageId;
        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                if (text is not null)
                {
                    _logSync.RememberBlockText(text, $"CustomFilter ({verdict.Rule})", Configuration);
                }
                _logSync.RememberBlock(id);
                EmitBlockedXllog($"[LogMessage] BLOCKED by custom filter \"{verdict.Rule}\" (ID: {id})");
                PreventLogMessage(message);
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                if (text is not null)
                {
                    _logSync.RememberAllowText(text, Configuration);
                }
                _logSync.RememberCustomFilterAllow(id);
                EmitDebugXllog($"[LogMessage] ALLOWED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                if (text is not null)
                {
                    _logSync.RememberBlockText(text, verdict.Rule, Configuration);
                }
                if (verdict.Source is VerdictSource.HiddenTribalCurrency)
                {
                    EmitBlockedXllog($"[LogMessage] BLOCKED by allied society currency hide (ID: {id})");
                }
                PreventLogMessage(message);
                break;
            case { Action: VerdictAction.Block }:
                ApplyLogMessageBlock(message, text, verdict);
                if (verdict.Source is VerdictSource.Rule && !string.IsNullOrEmpty(text))
                {
                    PrintBetterNoviceNetworkMessage(id);
                }
                break;
            case { Action: VerdictAction.Allow }:
                if (text is not null)
                {
                    _logSync.RememberAllowText(text, Configuration);
                }
                _logSync.RememberAllow(id);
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

    private void ApplyLogMessageBlock(ILogMessage message, string? text, LogMessageVerdict verdict)
    {
        if (text is not null)
        {
            _logSync.RememberBlockText(text, verdict.Rule, Configuration);
        }

        _logSync.RememberBlock(message.LogMessageId);
        EmitBlockedXllog(FormatLogMessageDecision("BLOCKED", verdict.Rule, message.LogMessageId, verdict.Detail));
        if (!verdict.Soft)
        {
            PreventLogMessage(message);
        }
    }

    private void PreventLogMessage(ILogMessage message)
    {
        if (Configuration.EnableDebugMode)
        {
            return;
        }

        message.PreventOriginal();
        Interlocked.Increment(ref _sessionBlockedMessages);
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

    public static void ClearPendingLogMessageAllows() => Instance?._logSync.Clear();
}
