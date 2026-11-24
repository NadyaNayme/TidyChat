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
        // the hook never hides a line itself: the chat side does, so sounds and flytext survive and custom Allow filters get the last word
        RememberLogMessageVerdict(id, text, verdict);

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

    // the corpus replay calls this for recorded hook rows, so it must stay free of game side effects
    internal void RememberLogMessageVerdict(uint id, string? text, LogMessageVerdict verdict)
    {
        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText, Action: VerdictAction.Block }:
                _logSync.RememberBlock(id, text, $"CustomFilter ({verdict.Rule})", Configuration, fromRules: false);
                break;
            case { Source: VerdictSource.CustomFilterId or VerdictSource.CustomFilterText }:
                _logSync.RememberAllow(id, text, customFilter: true, Configuration);
                break;
            case { Source: VerdictSource.HiddenTomestone or VerdictSource.HiddenTribalCurrency }:
                _logSync.RememberBlock(id, text, verdict.Rule, Configuration, fromRules: false);
                break;
            case { Action: VerdictAction.Block }:
                _logSync.RememberBlock(id, text, verdict.Rule, Configuration);
                break;
            case { Action: VerdictAction.Allow }:
                _logSync.RememberAllow(id, text, customFilter: false, Configuration);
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

    public static void ClearPendingLogMessageAllows() => Instance?._logSync.Clear();
}
