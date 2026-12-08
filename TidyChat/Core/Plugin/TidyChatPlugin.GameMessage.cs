using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.Text;
using Lumina.Excel.Sheets;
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

        return FromQueue(ref module->LogMessageQueue[0]);
    }

    private static GameMessage FromQueue(ref LogMessageQueueItem item)
    {
        var values = new int[item.Parameters.Count];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = item.Parameters[i].Type is TextParameterType.Integer ? item.Parameters[i].IntValue : 0;
        }
        return new GameMessage(item.LogMessageId, values, (XivChatRelationKind)item.SourceKind, (XivChatRelationKind)item.TargetKind,
            $"{item.SourceObjStrId}{item.SourceNameString}", values.Length > 0 ? ReadText(item.Parameters[0]) : "");
    }

    internal static unsafe string CurrentDutyName()
    {
        var game = GameMain.Instance();
        return game == null || game->CurrentContentFinderConditionId == 0
            ? ""
            : DataManager.GetExcelSheet<ContentFinderCondition>().GetRowOrDefault(game->CurrentContentFinderConditionId)?.Name.ExtractText() ?? "";
    }

    internal static string KeyItemName(uint id) =>
        DataManager.GetExcelSheet<EventItem>().GetRowOrDefault(id)?.Name.ExtractText() ?? "";

    private static unsafe string ReadText(TextParameter parameter) => parameter.Type switch
    {
        TextParameterType.String => parameter.StringValue.ToString(),
        TextParameterType.ReferencedUtf8String => parameter.ReferencedUtf8StringValue->Utf8String.ToString(),
        _ => ""
    };
}
