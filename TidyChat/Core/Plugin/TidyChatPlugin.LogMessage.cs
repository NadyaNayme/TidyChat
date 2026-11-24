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
        RememberLogMessageVerdict(id, text, verdict);
        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                EmitBlockedXllog($"[LogMessage] BLOCKED by custom filter \"{verdict.Rule}\" (ID: {id})");
                PreventLogMessage(message);
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                EmitDebugXllog($"[LogMessage] ALLOWED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                if (verdict.Source is VerdictSource.HiddenTribalCurrency)
                {
                    EmitBlockedXllog($"[LogMessage] BLOCKED by allied society currency hide (ID: {id})");
                }
                PreventLogMessage(message);
                break;
            case { Action: VerdictAction.Block }:
                ApplyLogMessageBlock(message, verdict);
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

    // the corpus replay calls this for recorded hook rows, so it must stay free of game side effects
    internal void RememberLogMessageVerdict(uint id, string? text, LogMessageVerdict verdict)
    {
        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                if (text is not null)
                {
                    _logSync.RememberBlockText(text, $"CustomFilter ({verdict.Rule})", Configuration);
                }
                _logSync.RememberBlock(id);
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                if (text is not null)
                {
                    _logSync.RememberAllowText(text, Configuration);
                }
                _logSync.RememberCustomFilterAllow(id);
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                if (text is not null)
                {
                    _logSync.RememberBlockText(text, verdict.Rule, Configuration);
                }
                break;
            case { Action: VerdictAction.Block }:
                if (text is not null)
                {
                    _logSync.RememberBlockText(text, verdict.Rule, Configuration);
                }
                _logSync.RememberBlock(id);
                break;
            case { Action: VerdictAction.Allow }:
                if (text is not null)
                {
                    _logSync.RememberAllowText(text, Configuration);
                }
                _logSync.RememberAllow(id);
                break;
        }
    }

    private void ApplyLogMessageBlock(ILogMessage message, LogMessageVerdict verdict)
    {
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
