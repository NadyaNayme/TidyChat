using System.Threading;
using static TidyChat.TidyChatPlugin;
namespace TidyChat.Pipeline;

internal sealed partial class ChatPipeline
{
    private const int SystemFilterPauseMs = 1000;

    private long _systemFilterPausedUntil;

    private bool SystemFilterActive =>
        Configuration.FilterSystemMessages && Clock.NowMs() >= _systemFilterPausedUntil;

    private bool HandleTemporaryFilterDisables(ChatType chatType, string normalizedText)
    {
        if (chatType is not ChatType.System || !SystemFilterActive)
        {
            return false;
        }

        if (L10N.Get(ChatStrings.QuestionMarkCommandResponse).IsMatch(normalizedText) ||
            (TextMatchHelper.MatchesAllTokens(normalizedText, ChatStrings.JoinParty) &&
             Configuration is { ShowJoinParty: true, ShowPartyInformation: true }))
        {
            _systemFilterPausedUntil = Clock.NowMs() + SystemFilterPauseMs;
            return true;
        }

        return false;
    }

    private void TryRewriteMarketBoardSaleMessage(IHandleableChatMessage message, ChatType chatType, string normalizedText,
        GameMessage? game)
    {
        if (!Configuration.BetterMarketBoardSaleMessage)
        {
            return;
        }
        if (ByNumber)
        {
            if (game is { Id: 748, Values.Count: > 4 } sale)
            {
                message.Message = MarketBoardSaleHelper.RewriteSale(message.Message, Configuration, sale.Values[4]) ?? message.Message;
            }
            return;
        }
        if (chatType is not ChatType.System and not ChatType.RetainerSale)
        {
            return;
        }
        if (!MarketBoardSaleHelper.IsMarketItemSoldText(normalizedText))
        {
            return;
        }

        if (MarketBoardSaleHelper.TryRewriteSaleMessage(message.Message, Configuration, normalizedText) is SeString rewritten)
        {
            message.Message = rewritten;
        }
    }

    private bool HandleBetterMessages(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, GameMessage? game)
    {
        // a custom Allow filter beats every hide below
        var customAllowed = Configuration.Whitelist.Count > 0 &&
                            IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue,
                                extractedTextValue, normalizedText);
        if (chatType is ChatType.Action && !customAllowed && TryCondenseEnemyCastLog(message, normalizedText, game))
        {
            return true;
        }

        if (Configuration.BetterDutyCommenceMessage && chatType is ChatType.System &&
            (ByNumber ? game?.Id == 1531 : L10N.Get(ChatStrings.DutyHasBegunRegex).IsMatch(normalizedText)))
        {
            message.Message = Better.DutyCommence(message.Message, Configuration, normalizedText);
            return false;
        }

        if (Configuration.BetterInstanceMessage && chatType is ChatType.System &&
            (ByNumber ? game?.Id == 1350 : LogMessageCatalog.MatchesWithFallback(1350, normalizedText, ChatStrings.InstancedArea)))
        {
            message.Message = RewriteInstanceMessage(message.Message, Configuration);
            return false;
        }

        if (Configuration.BetterMarkBillMessage && chatType is ChatType.System)
        {
            if (!customAllowed && TextMatchHelper.MatchesAllTokens(normalizedText, ChatStrings.MarkBillDetails))
            {
                LogBlockedChat(["BetterMarkBillMessage"], message.Message.TextValue);
                message.PreventOriginal();
                Interlocked.Increment(ref _sessionBlockedMessages);
                return true;
            }

            if (ByNumber
                    ? game?.Id == 4415
                    : LogMessageCatalog.MatchesWithFallback(4415, normalizedText, ChatStrings.MarkBillObtain) ||
                      L10N.Get(ChatStrings.MarkBillObtainRegex).IsMatch(normalizedText))
            {
                message.Message = Better.MarkBillObtain(message.Message, Configuration, normalizedText);
                return false;
            }
        }

        if (Configuration.BetterCommendationMessage && chatType is ChatType.System && !customAllowed &&
            (ByNumber ? game?.Id == 926 : LogMessageCatalog.MatchesWithFallback(926, normalizedText, ChatStrings.PlayerCommendation)))
        {
            LogBlockedChat(["BetterCommendationMessage"], message.Message.TextValue);
            message.PreventOriginal();
            Interlocked.Increment(ref _sessionBlockedMessages);
            return true;
        }

        if (Configuration.BetterSayReminder &&
            chatType is ChatType.System &&
            Better.IsQuestSayReminder(normalizedText))
        {
            message.Message = Better.SayReminder(message.Message, Configuration);
            return false;
        }

        if (Configuration.BetterTreasureDungeonMessage && chatType is ChatType.System)
        {
            if (ByNumber && game is { Id: 6998, Values.Count: > 0 } gate)
            {
                // the value counts from the gate to the 2nd chamber
                TreasureDungeonHelper.RecordGateOpened(gate.Values[0] + 1);
                return false;
            }
            if (!ByNumber && L10N.Get(ChatStrings.ChamberOpens).IsMatch(normalizedText))
            {
                var match = L10N.Get(ChatStrings.ChamberOpens).Match(normalizedText);
                if (match.Groups["chamber"].Success &&
                    TreasureDungeonHelper.TryParseChamber(match.Groups["chamber"].Value, out var floor))
                {
                    TreasureDungeonHelper.RecordGateOpened(floor);
                }

                return false;
            }

            if (ByNumber ? game?.Id == 6999 : L10N.Get(ChatStrings.TrapTriggered).IsMatch(normalizedText))
            {
                if (TreasureDungeonHelper.TryGetExpulsionChamber(out var chamber))
                {
                    message.Message = Better.TreasureDungeon(Configuration, chamber);
                }

                return false;
            }

            TreasureDungeonHelper.ClearGateAdvance();
        }

        if (Configuration.NormalizeBlocks &&
            (Configuration.AlwaysNormalizeBlocks || chatType is not ChatType.Party and not ChatType.Alliance))
        {
            message.Message = DeblockMessage(message.Message);
        }

        if (Configuration.EnableSmolMode)
        {
            message.Message = SmolMessage(message.Message);
        }

        return false;
    }

    private bool TryCondenseEnemyCastLog(IHandleableChatMessage message, string normalizedText, GameMessage? game)
    {
        if (!Configuration.BetterEnemyCastLog)
        {
            return false;
        }

        switch (!ByNumber
                    ? EnemyCastLogHelper.Handle(normalizedText, Configuration.HideEnemyInstantCasts)
                    : game is { } cast
                        ? EnemyCastLogHelper.Handle(cast, Configuration.HideEnemyInstantCasts)
                        : EnemyCastLogAction.None)
        {
            case EnemyCastLogAction.RecordReadies:
                return false;
            case EnemyCastLogAction.SuppressUses:
                message.PreventOriginal();
                Interlocked.Increment(ref _sessionBlockedMessages);
                return true;
            default:
                return false;
        }
    }
}
