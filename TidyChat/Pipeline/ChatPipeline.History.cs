using static TidyChat.TidyChatPlugin;
using Flags = TidyChat.Utility.ChatFlags;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private void CheckChatHistory(IHandleableChatMessage message, ChatType chatType, ref bool isHandled,
        List<string> rulesMatched)
    {
        if (!Configuration.ChatHistoryFilter || isHandled || chatType is ChatType.Echo)
        {
            return;
        }
        try
        {
            if (Configuration.DisableSelfChatHistory &&
                string.Equals(message.Sender.TextValue, Configuration.PlayerName, StringComparison.Ordinal))
            {
                return;
            }

            var historyChannels = (ChatFlags.Channels)Configuration.ChatHistoryChannels;
            if (historyChannels.Equals(ChatFlags.Channels.None) ||
                !Flags.CheckFlags(Configuration.ChatHistoryChannels, chatType))
            {
                return;
            }

            var currentMessage = $"{message.Sender.TextValue}: {message.Message.TextValue}";
            lock (_chatHistoryLock)
            {
                if (Configuration.ChatHistoryTimer > 0)
                {
                    var now = Clock.NowMs();
                    while (_chatHistory.Count > 0 && _chatHistory.Peek().ExpiresAtTicks <= now)
                    {
                        _chatHistory.Dequeue();
                    }
                }

                var isDuplicate = false;
                foreach (var entry in _chatHistory)
                {
                    if (string.Equals(entry.Message, currentMessage, StringComparison.Ordinal))
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (isDuplicate)
                {
                    if (Configuration.EnableDebugMode)
                    {
                        Log.Verbose($"Found message in chat history and blocked: {currentMessage}");
                    }
                    TrackMatchedRule(rulesMatched, "ChatHistory");
                    isHandled = true;
                }
                else
                {
                    while (_chatHistory.Count >= Configuration.ChatHistoryLength)
                    {
                        _chatHistory.Dequeue();
                    }
                    var expiresAt = Configuration.ChatHistoryTimer > 0
                        ? Clock.NowMs() + (Configuration.ChatHistoryTimer * 1000L)
                        : long.MaxValue;
                    _chatHistory.Enqueue((currentMessage, expiresAt));
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to handle chat history");
        }
    }
}
