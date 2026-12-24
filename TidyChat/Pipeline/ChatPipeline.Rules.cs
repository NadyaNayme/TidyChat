using Dalamud.Game.Text.SeStringHandling.Payloads;
using System.Text;
using System.Threading;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private static void TrackMatchedRule(List<string> matchedRules, string ruleName)
    {
        if (!matchedRules.Contains(ruleName))
        {
            matchedRules.Add(ruleName);
        }
    }

    private static List<string> LogMessageDebugRules(string? ruleName) =>
        string.IsNullOrEmpty(ruleName) ? ["LogMessage"] : [ruleName];

    private void FinishChatHandling(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, ref bool isHandled, List<string> rulesMatched,
        GameMessage? game = null)
    {
        if (!ChannelFilterOff(chatType))
        {
            ApplyFilterOverrides(message.Sender.TextValue, chatType, ref isHandled, game);
        }
        CheckChatHistory(message, chatType, ref isHandled, rulesMatched);
        if (game is not null && rulesMatched.Contains("ChatHistory", StringComparer.Ordinal) && Recent.Newest is [var newest, ..])
        {
            newest.HiddenAsRepeat = true;
        }
        var handledBeforeWhitelist = isHandled;
        ApplyWhitelist(message, chatType, rawTextValue, extractedTextValue, normalizedText, ref isHandled);
        if (handledBeforeWhitelist != isHandled)
        {
            TrackMatchedRule(rulesMatched, isHandled ? "CustomFilter (Block)" : "CustomFilter (Allow)");
        }
        if (chatType is ChatType.Echo)
        {
            isHandled = false;
            TrackMatchedRule(rulesMatched, EchoPassthroughRuleName);
        }

        if (Configuration.EnableDebugMode && !message.Message.TextValue.StartsWith("[TidyChat]", StringComparison.Ordinal))
        {
            if (Configuration.DebugIncludeChannel || isHandled || game is not null)
            {
                message.Message = BuildDebugString(chatType, message.Message, rulesMatched, Configuration.DebugIncludeChannel, isHandled, game?.Id);
            }
            isHandled = false;
        }

        if (!isHandled)
        {
            TryApplyChatHighlight(message, chatType, rawTextValue, extractedTextValue, normalizedText);
        }

        if (isHandled)
        {
            Interlocked.Increment(ref _sessionBlockedMessages);
            LogBlockedChat(rulesMatched, message.Message.TextValue);
            message.PreventOriginal();
        }
    }

    private bool ChannelFilterOff(ChatType chatType) => ChannelSwitchOff(chatType, SystemFilterActive);

    // the short pause after /? or a party join must not lift hides by number
    private bool ChannelSwitchOff(ChatType chatType, bool systemFilterOn) =>
        (chatType is ChatType.System or ChatType.RetainerSale && !systemFilterOn) ||
        (chatType is ChatType.Progress or ChatType.BattleSystem && !Configuration.FilterProgressSpam) ||
        (chatType is ChatType.LootRoll && !Configuration.FilterLootSpam) ||
        (chatType is ChatType.LootNotice && !Configuration.FilterObtainedSpam) ||
        (chatType is ChatType.Gathering or ChatType.GatheringSystem && !Configuration.FilterGatheringSpam) ||
        (chatType is ChatType.Crafting && !Configuration.FilterCraftingSpam);

    private void ApplyFilterOverrides(string sender, ChatType chatType, ref bool isHandled, GameMessage? game)
    {
        // custom emotes have no message behind them, only the name
        var isMine = game is { } emote
            ? emote.Source is XivChatRelationKind.LocalPlayer
            : Configuration.PlayerName.Length > 0 &&
              string.Equals(sender, Configuration.PlayerName, StringComparison.Ordinal);
        if (chatType is ChatType.StandardEmote or ChatType.CustomEmote && isMine)
        {
            isHandled = !Configuration.ShowSelfUsedEmotes;
        }
        if (chatType is ChatType.LootRoll && Configuration.ShowOnlyPartyMemberRolls &&
            game?.Source is XivChatRelationKind.AllianceMember or XivChatRelationKind.OtherPlayer)
        {
            isHandled = true;
        }
    }

    private static bool ChannelCanBeFiltered(ChatType chatType)
    {
        if (RuleLadder.IsSpammyChannel(chatType))
        {
            return true;
        }
        return chatType switch
        {
            ChatType.Item or
                ChatType.Action or
                ChatType.Damage or
                ChatType.Miss or
                ChatType.Healing or
                ChatType.GainBuff or
                ChatType.GainDebuff or
                ChatType.LoseBuff or
                ChatType.LoseDebuff or
                ChatType.FreeCompanyAnnouncement or
                ChatType.MessageBook or
                ChatType.Error or
                ChatType.Say or
                ChatType.Shout or
                ChatType.Yell or
                ChatType.TellIncoming or
                ChatType.PvpTeam or
                ChatType.NoviceNetwork or
                ChatType.NoviceNetworkSystem or
                ChatType.FreeCompany or
                ChatType.PeriodicRecruitmentNotification or
                ChatType.Party or
                ChatType.CrossParty or
                ChatType.Alliance or
                ChatType.Linkshell1 or
                ChatType.Linkshell2 or
                ChatType.Linkshell3 or
                ChatType.Linkshell4 or
                ChatType.Linkshell5 or
                ChatType.Linkshell6 or
                ChatType.Linkshell7 or
                ChatType.Linkshell8 or
                ChatType.CrossLinkshell1 or
                ChatType.CrossLinkshell2 or
                ChatType.CrossLinkshell3 or
                ChatType.CrossLinkshell4 or
                ChatType.CrossLinkshell5 or
                ChatType.CrossLinkshell6 or
                ChatType.CrossLinkshell7 or
                ChatType.CrossLinkshell8 or
                ChatType.Orchestrion => true,
            _ => false
        };
    }

    private static SeString SmolMessage(SeString msg) =>
        MapText(msg, static i => i is >= 65 and <= 90 ? i + 32 : i);

    private static SeString DeblockMessage(SeString msg) =>
        MapText(msg, static i => i switch
        {
            >= 57457 and <= 57483 => i - 57392, // A-Z Blocks
            >= 57487 and <= 57496 => i - 57439, // Number Blocks
            >= 57521 and <= 57529 => i - 57472, // Hexagonal Numbers
            >= 57440 and <= 57449 => i - 57392, // Monospace Numbers
            _ => i
        });

    private static SeString MapText(SeString msg, Func<int, int> map)
    {
        SeStringBuilder stringBuilder = new();
        foreach (var payload in msg.Payloads)
        {
            if (payload.Type is not PayloadType.RawText)
            {
                stringBuilder.Add(payload);
            }
            else if (payload is TextPayload { Text: not null } textPayload)
            {
                var sb = new StringBuilder(textPayload.Text.Length);
                foreach (int i in textPayload.Text)
                {
                    sb.Append((char)map(i));
                }
                stringBuilder.AddText(sb.ToString());
            }
        }
        msg = stringBuilder.Build();
        msg.EncodeWithNullTerminator();
        return msg;
    }

    private static SeString BuildDebugString(ChatType chatType, SeString message, List<string> rulesMatched, bool debugIncludeChannel, bool isBlocked,
        uint? number = null)
    {
        SeStringBuilder stringBuilder = new();
        Better.AddTidyChatTag(stringBuilder);
        if (debugIncludeChannel)
        {
            Better.AddChannelTag(stringBuilder, chatType);
        }
        if (isBlocked)
        {
            Better.AddBlockedTag(stringBuilder);
        }
        else
        {
            Better.AddAllowedTag(stringBuilder);
        }

        List<string> tags = number is { } id ? [.. rulesMatched, $"#{id}"] : rulesMatched;
        if (tags.Count > 0)
        {
            Better.AddRuleTag(stringBuilder, tags);
        }
        stringBuilder.AddText(message.TextValue);
        return stringBuilder.BuiltString;
    }

    internal static void MigrateLegacyHighlightColors(IList<ChatHighlight> highlights)
    {
        foreach (var highlight in highlights)
        {
            if (highlight.UiForegroundColor != 0)
            {
                highlight.RgbaColor = ChatHighlightPresets.FromLegacyUiForeground(highlight.UiForegroundColor);
                highlight.UiForegroundColor = 0;
                continue;
            }

            if (highlight.RgbaColor == 0)
            {
                highlight.RgbaColor = ChatHighlightPresets.DefaultRgba;
            }
        }
    }

    private void TryApplyChatHighlight(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText)
    {
        if (!Configuration.EnableChatHighlights || Configuration.ChatHighlights.Count == 0)
        {
            return;
        }

        if (!ChatHighlightHelper.TryGetMatchingHighlight(Configuration.ChatHighlights, chatType, rawTextValue,
                extractedTextValue, normalizedText, out var highlight) ||
            highlight is null)
        {
            return;
        }

        message.Message = ChatHighlightHelper.ApplyForeground(message.Message, highlight.RgbaColor);
    }
}
