using Dalamud.Bindings.ImGui;
using Dalamud.Game;
using System.Text.RegularExpressions;
using TidyStrings = TidyChat.Utility.InternalStrings;

namespace TidyChat.Utility;

internal static class BetterStrings
{
    // replaced in tests, where ImGui isn't running
    internal static Action<string> SetClipboard { get; set; } = static text => ImGui.SetClipboardText(text);

    public static bool IsQuestSayReminder(string normalizedText) =>
        L10N.Get(ChatStrings.SayQuestReminderRegex).IsMatch(normalizedText);

    public static SeString SayReminder(SeString message, Configuration configuration)
    {
        if (!TryExtractQuotedPhrase(message.TextValue, out var containingPhrase))
        {
            return message;
        }

        if (configuration.CopyBetterSayReminder)
        {
            var stringBuilder = new SeStringBuilder();
            if (configuration.IncludeChatTag)
            {
                AddTidyChatTag(stringBuilder);
            }
            stringBuilder.AddText($"\"/say {containingPhrase}\" {L10N.GetTidy(TidyStrings.CopiedToClipboard)}");
            SetClipboard($"/say {containingPhrase}");
            return stringBuilder.BuiltString;
        }

        return $"/say {containingPhrase}";
    }

    private static bool TryExtractQuotedPhrase(string text, out string phrase)
    {
        phrase = string.Empty;
        if (TryExtractBetween(text, L10N.GetTidy(TidyStrings.StartQuotation), L10N.GetTidy(TidyStrings.EndQuotation),
                out phrase))
        {
            return true;
        }

        return TryExtractBetween(text, "\"", "\"", out phrase);
    }

    private static bool TryExtractBetween(string text, string start, string end, out string phrase)
    {
        phrase = string.Empty;
        if (string.IsNullOrEmpty(start) || string.IsNullOrEmpty(end))
        {
            return false;
        }

        var endIndex = text.LastIndexOf(end, StringComparison.Ordinal);
        if (endIndex <= 0)
        {
            return false;
        }

        var startIndex = text.LastIndexOf(start, endIndex - 1, StringComparison.Ordinal);
        if (startIndex < 0 || startIndex + start.Length >= endIndex)
        {
            return false;
        }

        phrase = text[(startIndex + start.Length)..endIndex];
        return phrase.Length > 0;
    }

    public static SeString MarkBillObtain(Configuration configuration, string billName)
    {
        var stringBuilder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            AddTidyChatTag(stringBuilder);
        }

        stringBuilder.AddText(string.Format(CultureInfo.CurrentCulture, L10N.GetTidy(TidyStrings.MarkBillObtainFormat),
            billName));
        return stringBuilder.BuiltString;
    }

    public static SeString DutyCommence(Configuration configuration, string dutyName)
    {
        if (dutyName.Length > 0)
        {
            TidyStrings.LastDuty = dutyName;
            dutyName = char.ToUpper(dutyName[0], CultureInfo.CurrentCulture) + dutyName[1..];
        }
        else
        {
            dutyName = TidyStrings.LastDuty.Length > 0 ? TidyStrings.LastDuty : L10N.GetTidy(TidyStrings.InstanceWord);
        }

        var stringBuilder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            AddTidyChatTag(stringBuilder);
        }
        stringBuilder.AddText(string.Format(CultureInfo.CurrentCulture, L10N.GetTidy(TidyStrings.DutyHasBegunFormat), dutyName));
        return stringBuilder.BuiltString;
    }

    public static string InstanceIcon(uint instance) =>
        ((SeIconChar)((int)SeIconChar.Instance1 + (int)instance - 1)).ToIconString();

    public static SeString Instances(SeString message, Configuration configuration)
    {
        try
        {
            var instanceCharacter = InstanceIcon(TidyChatPlugin.ClientState.Instance);
            var stringBuilder = new SeStringBuilder();
            if (configuration.IncludeChatTag)
            {
                AddTidyChatTag(stringBuilder);
            }
            stringBuilder.AddText($"{L10N.GetTidy(TidyStrings.InstanceText)} {instanceCharacter}");
            return stringBuilder.BuiltString;
        }
        catch
        { }
        return "";
    }

    public static SeString NoviceNetworkJoinMessage(Configuration configuration)
    {
        var newMessage = ResolveNoviceNetworkCompactText(7025, 7027, 7011,
            "You've joined the Novice Network.",
            "Du bist dem Neulings-Chat beigetreten.",
            "Vous avez rejoint le réseau des novices.",
            "ビギナーチャンネルに参加しました。");
        var stringBuilder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            AddTidyChatTag(stringBuilder);
        }
        stringBuilder.AddText(newMessage);
        return stringBuilder.BuiltString;
    }

    public static SeString NoviceNetworkLeaveMessage(Configuration configuration)
    {
        var newMessage = ResolveNoviceNetworkCompactText(7030, 0, 0,
            "You've left the Novice Network.",
            "Du hast den Neulings-Chat verlassen.",
            "Vous avez quitté le réseau des novices.",
            "ビギナーチャンネルから退出しました。");
        var stringBuilder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            AddTidyChatTag(stringBuilder);
        }
        stringBuilder.AddText(newMessage);
        return stringBuilder.BuiltString;
    }

    private static string ResolveNoviceNetworkCompactText(
        uint primaryId, uint secondaryId, uint tertiaryId,
        string engFallback, string deuFallback, string fraFallback, string jpnFallback)
    {
        if (LogMessageCatalog.TryGetCompactLine(primaryId, out var line))
        {
            return line;
        }
        if (secondaryId != 0 && LogMessageCatalog.TryGetCompactLine(secondaryId, out line))
        {
            return line;
        }
        if (tertiaryId != 0 && LogMessageCatalog.TryGetCompactLine(tertiaryId, out line))
        {
            return line;
        }

        return L10N.Language switch
        {
            ClientLanguage.Japanese => jpnFallback,
            ClientLanguage.German => deuFallback,
            ClientLanguage.French => fraFallback,
            _ => engFallback
        };
    }

    public static SeString TreasureDungeon(Configuration configuration, string chamber)
    {
        var stringBuilder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            AddTidyChatTag(stringBuilder);
        }
        stringBuilder.AddText(string.Format(CultureInfo.CurrentCulture, L10N.GetTidy(TidyStrings.KickedOutMessage), chamber));
        return stringBuilder.BuiltString;
    }

    public static SeStringBuilder AddTidyChatTag(SeStringBuilder sestring)
    {
        sestring.AddUiForeground(14);
        sestring.AddText(TidyStrings.Tag);
        sestring.AddUiForegroundOff();
        return sestring;
    }

    public static SeStringBuilder AddChannelTag(SeStringBuilder sestring, ChatType channel)
    {
        sestring.AddUiForeground(8);
        sestring.AddText($"[{channel}] ");
        sestring.AddUiForegroundOff();
        return sestring;
    }

    public static SeStringBuilder AddRuleTag(SeStringBuilder sestring, List<string> rulesMatched)
    {
        sestring.AddUiForeground(9);
        sestring.AddText($"[{string.Join(", ", rulesMatched)}] ");
        sestring.AddUiForegroundOff();
        return sestring;
    }

    public static SeStringBuilder AddBlockedTag(SeStringBuilder sestring)
    {
        sestring.AddUiForeground(8);
        sestring.AddText("[Blocked] ");
        sestring.AddUiForegroundOff();
        return sestring;
    }

    public static SeStringBuilder AddAllowedTag(SeStringBuilder sestring)
    {
        sestring.AddUiForeground(9);
        sestring.AddText("[Allowed] ");
        sestring.AddUiForegroundOff();
        return sestring;
    }
}
