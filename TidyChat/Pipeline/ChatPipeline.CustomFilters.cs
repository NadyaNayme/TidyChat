using System.Text.RegularExpressions;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using static TidyChat.TidyChatPlugin;
using Flags = TidyChat.Utility.ChatFlags;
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
                    CustomFilterCheck(message.Sender, rawTextValue, extractedTextValue,
                        normalizedText, ref isHandled, p, chatType);
                }
            }
            foreach (var p in Configuration.Whitelist)
            {
                if (p.AllowMessage)
                {
                    CustomFilterCheck(message.Sender, rawTextValue, extractedTextValue,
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
            Log.Error(ex, "Failed to evaluate custom filters");
        }
    }

    internal PlayerName? DecidingFilter(RecentLine line)
    {
        if (Configuration.Whitelist.Count == 0)
        {
            return null;
        }

        var sender = new SeString(new TextPayload(line.Sender));
        var message = new SeString(new TextPayload(line.Text));
        var matches = Configuration.Whitelist.Where(entry =>
            CustomFilterMatches(sender, entry, line.Channel, line.Text, line.Text, line.Text.ToLower(CultureInfo.CurrentCulture)) ||
            AllowsPlayer(entry, sender, message)).ToList();
        return matches.Find(entry => entry.AllowMessage) ??
               Configuration.Whitelist.FirstOrDefault(entry => entry.IsLogMessageId && entry.GetLogMessageIds().Contains(line.Game.Id)) ??
               matches.FirstOrDefault();
    }

    private bool IsAboutAllowedPlayer(SeString sender, SeString message) =>
        Configuration.Whitelist.Any(entry => AllowsPlayer(entry, sender, message));

    private bool AllowsPlayer(PlayerName entry, SeString sender, SeString message) =>
        entry.IsGlobalWhitelistPlayerEntry &&
        ((Configuration.SentByWhitelistPlayer &&
          string.Equals(sender.TextValue, entry.FirstName, StringComparison.Ordinal)) ||
         (Configuration.TargetingWhitelistPlayer &&
          message.TextValue.Contains(entry.FirstName, StringComparison.Ordinal)));

    internal static bool CustomFilterMatches(SeString sender, PlayerName entry, ChatType chatType,
        string rawTextValue, string extractedTextValue, string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(entry.FirstName))
        {
            return false; // an empty name is part of every line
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
            if (CustomFilterMatches(sender, p, chatType, rawTextValue, extractedTextValue, normalizedText))
            {
                return true;
            }
        }
        return IsAboutAllowedPlayer(sender, message);
    }

    private bool IsWhitelistedBlocked(SeString sender, ChatType chatType, string rawTextValue,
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
            if (CustomFilterMatches(sender, p, chatType, rawTextValue, extractedTextValue, normalizedText))
            {
                return true;
            }
        }
        return false;
    }

    private void CustomFilterCheck(SeString sender, string rawTextValue, string extractedTextValue,
        string normalizedText, ref bool isHandled, PlayerName playerOrMessage, ChatType chatType)
    {
        if (string.IsNullOrWhiteSpace(playerOrMessage.FirstName))
        {
            return;
        }
        if (!CustomFilterMatches(sender, playerOrMessage, chatType, rawTextValue, extractedTextValue,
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
}
