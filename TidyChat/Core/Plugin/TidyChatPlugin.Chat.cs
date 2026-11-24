using Lumina.Text.ReadOnly;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private void OnChat(IHandleableChatMessage message)
    {
        CaptureChatStart(message);
        OnChatInner(message);
        CaptureChatEnd(message);
    }

    private void OnChatInner(IHandleableChatMessage message)
    {
        if (!Configuration.Enabled)
        {
            Log.Verbose("Tidy Chat is not enabled");
            return;
        }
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
