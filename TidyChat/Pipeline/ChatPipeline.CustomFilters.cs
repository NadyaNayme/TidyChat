using System.Text.RegularExpressions;
using System.Threading;
using Flags = TidyChat.Utility.ChatFlags;

using static TidyChat.TidyChatPlugin;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private void ApplyWhitelist(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, ref bool isHandled)
    {
        if (Configuration.Whitelist.Count == 0)
        {
            return;
        }
        try
        {
            foreach (var p in Configuration.Whitelist)
            {
                if (!p.AllowMessage)
                {
                    CustomFilterCheck(message.Sender, message.Message, rawTextValue, extractedTextValue,
                        normalizedText, ref isHandled, p, chatType);
                }
            }
            foreach (var p in Configuration.Whitelist)
            {
                if (p.AllowMessage)
                {
                    CustomFilterCheck(message.Sender, message.Message, rawTextValue, extractedTextValue,
                        normalizedText, ref isHandled, p, chatType);
                }
            }

            if (IsAboutAllowedPlayer(message.Sender, message.Message))
            {
                isHandled = false;
            }
        }
        catch (Exception ex)
        {
            Log.Error("Error: Failed to evaluate Whitelist - " + ex);
        }
    }

    private bool IsAboutAllowedPlayer(SeString sender, SeString message) =>
        Configuration.Whitelist.Any(entry => entry.IsGlobalWhitelistPlayerEntry &&
            ((Configuration.SentByWhitelistPlayer &&
              string.Equals(sender.TextValue, entry.FirstName, StringComparison.Ordinal)) ||
             (Configuration.TargetingWhitelistPlayer &&
              message.TextValue.Contains(entry.FirstName, StringComparison.Ordinal))));

    internal static bool CustomFilterMatches(SeString sender, SeString message, PlayerName entry, ChatType chatType,
        string rawTextValue, string extractedTextValue, string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(entry.FirstName))
        {
            return false; // empty name would Contains-match everything
        }

        if (entry.IsLogMessageId)
        {
            return false;
        }

        var channels = (ChatFlags.Channels)entry.WhitelistedChannels;
        if (channels == ChatFlags.Channels.None)
        {
            return false;
        }
        if (!Flags.CheckFlags(entry.WhitelistedChannels, chatType))
        {
            return false;
        }

        if (entry.IsRegex)
        {
            var regex = entry.GetCompiledRegex((src, ex) =>
                Log.Warning($"[Whitelist] Invalid regex \"{src}\": {ex.Message}"));
            try
            {
                return regex != null &&
                       (regex.IsMatch(rawTextValue) || regex.IsMatch(extractedTextValue) ||
                        regex.IsMatch(normalizedText));
            }
            catch (RegexMatchTimeoutException)
            {
                Log.Warning($"[Whitelist] Regex match timeout for \"{entry.FirstName}\"");
                return false;
            }
        }

        if (entry.MatchMode == PlayerNameMatchMode.ExactSender)
        {
            return string.Equals(sender.TextValue, entry.FirstName, StringComparison.Ordinal);
        }

        return string.Equals(sender.TextValue, entry.FirstName, StringComparison.OrdinalIgnoreCase) ||
               TextMatchHelper.ContainsIgnoreCase(rawTextValue, entry.FirstName) ||
               TextMatchHelper.ContainsIgnoreCase(extractedTextValue, entry.FirstName) ||
               TextMatchHelper.ContainsIgnoreCase(normalizedText, entry.FirstName);
    }

    private bool IsWhitelistedAllowed(SeString sender, SeString message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        if (Configuration.Whitelist.Count == 0)
        {
            return false;
        }
        foreach (var p in Configuration.Whitelist)
        {
            if (!p.AllowMessage)
            {
                continue;
            }
            if (CustomFilterMatches(sender, message, p, chatType, rawTextValue, extractedTextValue, normalizedText))
            {
                return true;
            }
        }
        return IsAboutAllowedPlayer(sender, message);
    }

    private bool IsWhitelistedBlocked(SeString sender, SeString message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        if (Configuration.Whitelist.Count == 0)
        {
            return false;
        }
        foreach (var p in Configuration.Whitelist)
        {
            if (p.AllowMessage)
            {
                continue;
            }
            if (CustomFilterMatches(sender, message, p, chatType, rawTextValue, extractedTextValue, normalizedText))
            {
                return true;
            }
        }
        return false;
    }

    private void CustomFilterCheck(SeString sender, SeString message, string rawTextValue, string extractedTextValue,
        string normalizedText, ref bool isHandled, PlayerName playerOrMessage, ChatType chatType)
    {
        if (string.IsNullOrWhiteSpace(playerOrMessage.FirstName))
        {
            return;
        }
        if (!CustomFilterMatches(sender, message, playerOrMessage, chatType, rawTextValue, extractedTextValue,
                normalizedText))
        {
            return;
        }

        isHandled = !playerOrMessage.AllowMessage;
        if (Configuration.EnableDebugMode)
        {
            Log.Verbose(playerOrMessage.AllowMessage
                ? $"A message matching \"{playerOrMessage.FirstName}\" has been allowed."
                : $"A message matching \"{playerOrMessage.FirstName}\" has been blocked.");
        }
    }

    internal static bool CustomFilterMatchesLogMessageText(PlayerName entry, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        var empty = new SeString();
        return CustomFilterMatches(empty, empty, entry, chatType, rawTextValue, extractedTextValue, normalizedText);
    }
}
