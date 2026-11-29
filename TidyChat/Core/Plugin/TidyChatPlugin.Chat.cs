using Lumina.Text.ReadOnly;
namespace TidyChat;

public sealed partial class TidyChatPlugin
{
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
