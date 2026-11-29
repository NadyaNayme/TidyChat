using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Lumina.Text.ReadOnly;
namespace TidyChat.Tests;

internal sealed class FakeChatMessage : IHandleableChatMessage
{
    public XivChatType LogKind { get; init; }
    public XivChatRelationKind SourceKind { get; init; }
    public XivChatRelationKind TargetKind { get; init; }
    public ReadOnlySeString OriginalSender { get; init; }
    public ReadOnlySeString OriginalMessage { get; init; }
    public bool SenderModified { get; init; }
    public bool MessageModified { get; init; }
    public SeString Sender { get; set; } = new();
    public SeString Message { get; set; } = new();
    public int Timestamp { get; init; }
    public bool IsHandled { get; private set; }
    public void PreventOriginal() => IsHandled = true;
}
