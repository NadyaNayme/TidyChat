#if DEBUG
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using System.IO;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private readonly SortedDictionary<string, int> _numberTotals = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _numberDetails = new(StringComparer.Ordinal);
    private readonly string _numberCheckFile = $"number-check-{DateTime.Now:yyyyMMdd-HHmmss}.log";
    private int _numberLines;

    // the game removes a message from its queue only after printing it
    private static unsafe uint? ExactMessageNumber(IHandleableChatMessage message)
    {
        var module = RaptureLogModule.Instance();
        return module != null && module->LogMessageQueue.Count > 0 &&
               message.OriginalMessage.Data.Span.SequenceEqual(module->TempParseMessage[0].AsSpan())
            ? module->LogMessageQueue[0].LogMessageId
            : null;
    }

    private void CheckMessageNumber(IHandleableChatMessage message, string rawText, string extractedText)
    {
        try
        {
            var chatType = ChatPipeline.FromDalamud(message.LogKind);
            var exact = ExactMessageNumber(message);
            var isPlayer = LogMessageHelper.IsPlayerAuthoredChannel(chatType);
            var guess = isPlayer ? null : _chat._logSync.NumberFor(rawText, extractedText, string.Empty);
            var fits = exact is { } id && LogMessageCatalog.GetChatTypeForId(id) == chatType &&
                       (!LogMessageCatalog.HasTokens(id) ||
                        LogMessageCatalog.Matches(id, extractedText.ToLower(CultureInfo.CurrentCulture)));
            var result = (exact, guess) switch
            {
                (null, null) => isPlayer ? "player line, no number" : "no number (plugin or direct print)",
                (null, _) => "WRONG: only the guess found a number",
                (_, _) when isPlayer => "WRONG: player line with a number",
                (_, null) => fits ? "exact only, text fits" : "CHECK: exact only, text doesn't fit",
                _ => exact == guess ? "same number" : fits ? "different, exact fits the text" : "CHECK: different, exact doesn't fit"
            };
            _numberTotals[result] = _numberTotals.GetValueOrDefault(result) + 1;
            if (!isPlayer && (exact is null || exact != guess) && _numberDetails.Count < 1000)
            {
                var detail = $"{result} | {chatType} | exact #{exact} guess #{guess} | {extractedText.ReplaceLineEndings(" ")}";
                _numberDetails[detail] = _numberDetails.GetValueOrDefault(detail) + 1;
            }
            if (++_numberLines % 25 == 0)
            {
                File.WriteAllLines(Path.Combine(PluginInterface.ConfigDirectory.FullName, _numberCheckFile),
                    [.. _numberTotals.Select(t => $"{t.Value,6}  {t.Key}"), "", .. _numberDetails.Select(d => $"{d.Value}x {d.Key}")]);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Message number check failed");
        }
    }
}
#endif
