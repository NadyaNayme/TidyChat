using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.Text;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    // the game removes a message from its queue only after printing it
    private static unsafe GameMessage? ReadGameMessage(IHandleableChatMessage message)
    {
        var module = RaptureLogModule.Instance();
        if (module == null || module->LogMessageQueue.Count == 0 ||
            !message.OriginalMessage.Data.Span.SequenceEqual(module->TempParseMessage[0].AsSpan()))
        {
            return null;
        }

        ref var item = ref module->LogMessageQueue[0];
        var values = new int[item.Parameters.Count];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = item.Parameters[i].Type is TextParameterType.Integer ? item.Parameters[i].IntValue : 0;
        }
        return new GameMessage(item.LogMessageId, values, (XivChatRelationKind)item.SourceKind, (XivChatRelationKind)item.TargetKind);
    }
}
