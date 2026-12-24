using FFXIVClientStructs.FFXIV.Client.UI.Misc;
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

    private unsafe void OnLogMessageInner(ILogMessage message)
    {
        if (message.IsHandled || LogMessageCatalog.GetChatTypeForId(message.LogMessageId) is not { } chatType)
        {
            return;
        }

        var id = message.LogMessageId;
        var item = (LogMessageQueueItem*)message.Address;
        if (item == null || item->LogMessageId != id)
        {
            Log.Warning($"LogMessage {id} is not at its queue item; check the queue item layout");
            return;
        }

        var game = FromQueue(ref *item);

        var verdict = NumberDecider.Decide(game, chatType, Configuration);
        if (_chat.SilencesAtSource(game, chatType, verdict))
        {
            message.PreventOriginal();
            _chat.Recent.Add(game, chatType, "", LogMessageCatalog.ExampleLine(id) ?? $"#{id}");
            Interlocked.Increment(ref _chat._sessionBlockedMessages);
        }

        switch (verdict)
        {
            case { Source: VerdictSource.CustomFilterId, Action: VerdictAction.Block }:
                EmitBlockedXllog($"[LogMessage] BLOCKED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Source: VerdictSource.CustomFilterId }:
                EmitDebugXllog($"[LogMessage] ALLOWED by custom filter \"{verdict.Rule}\" (ID: {id})");
                break;
            case { Action: VerdictAction.Block }:
                EmitBlockedXllog($"[LogMessage] BLOCKED by {verdict.Rule} (ID: {id})");
                PrintBetterNoviceNetworkMessage(id);
                break;
            case { Action: VerdictAction.Allow }:
                EmitDebugXllog($"[LogMessage] ALLOWED by {verdict.Rule} (ID: {id})");
                break;
            case { Source: VerdictSource.None } when Configuration.EnableDebugMode &&
                                                    _loggedUnmatchedLogMessageIds.Add(id):
                Log.Debug($"[LogMessage] Unmatched ID: {id} | Params: {message.ParameterCount}");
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
        _chat.HandleChat(message, rawTextValue, extractedTextValue, ReadGameMessage(message));
    }
}
