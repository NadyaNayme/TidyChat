#if DEBUG
using Lumina.Text.ReadOnly;
using System.IO;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private readonly ChatPipeline _numberChat = new() { ByNumber = true, RewriteInstanceMessage = static (message, _) => message };
    private readonly Dictionary<string, int> _differences = new(StringComparer.Ordinal);
    private readonly string _differencesFile = $"decisions-{DateTime.Now:yyyyMMdd-HHmmss}.log";
    private int _comparedLines;

    private void HandleAndCompare(IHandleableChatMessage message, string rawText, string extractedText)
    {
        var game = ReadGameMessage(message);
        var copy = new CopiedMessage(message);
        _chat.HandleChat(message, rawText, extractedText);

        var chatType = ChatPipeline.FromDalamud(message.LogKind);
        // these change shared state when handled, so a second run would change what you see
        if (chatType is ChatType.Action || game?.Id is 6998 or 6999 || LogMessageHelper.IsPlayerAuthoredChannel(chatType) ||
            Better.IsQuestSayReminder(extractedText.ToLower(CultureInfo.CurrentCulture)))
        {
            return;
        }

        try
        {
            _numberChat.Configuration = Configuration;
            _numberChat._serverAnnouncementLoginGraceEnd = _chat._serverAnnouncementLoginGraceEnd;
            _numberChat.HandleChat(copy, rawText, extractedText, game);
            if (IsHidden(message) != IsHidden(copy))
            {
                var verdict = game is { } found ? NumberDecider.Decide(found, chatType, Configuration) : default;
                var line = $"{(IsHidden(copy) ? "NOW HIDDEN" : "now shown ")} #{game?.Id} {chatType} by={game?.Source} item={game?.Item} " +
                           $"new={verdict.Action}:{verdict.Rule} | {extractedText.ReplaceLineEndings(" ")}";
                _differences[line] = _differences.GetValueOrDefault(line) + 1;
            }
            if (++_comparedLines % 25 == 0)
            {
                File.WriteAllLines(Path.Combine(PluginInterface.ConfigDirectory.FullName, _differencesFile),
                    [$"{_comparedLines} lines compared, {_differences.Values.Sum()} differ", "", .. _differences.Take(1000).Select(d => $"{d.Value}x {d.Key}")]);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Decision comparison failed");
        }
    }

    // debug mode labels a line instead of hiding it
    private static bool IsHidden(IHandleableChatMessage message) =>
        message.IsHandled || message.Message.TextValue.Contains("[Blocked] ", StringComparison.Ordinal);

    private sealed class CopiedMessage(IHandleableChatMessage source) : IHandleableChatMessage
    {
        public XivChatType LogKind { get; } = source.LogKind;
        public XivChatRelationKind SourceKind { get; } = source.SourceKind;
        public XivChatRelationKind TargetKind { get; } = source.TargetKind;
        public ReadOnlySeString OriginalSender { get; } = source.OriginalSender;
        public ReadOnlySeString OriginalMessage { get; } = source.OriginalMessage;
        public bool SenderModified => false;
        public bool MessageModified => false;
        public SeString Sender { get; set; } = source.Sender;
        public SeString Message { get; set; } = source.Message;
        public int Timestamp { get; } = source.Timestamp;
        public bool IsHandled { get; private set; }
        public void PreventOriginal() => IsHandled = true;
    }
}
#endif
