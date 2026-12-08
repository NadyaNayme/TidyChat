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

    private void TryRewriteMarketBoardSaleMessage(IHandleableChatMessage message, GameMessage? game)
    {
        if (Configuration.BetterMarketBoardSaleMessage && game is { Id: 748, Values.Count: > 4 } sale)
        {
            message.Message = MarketBoardSaleHelper.RewriteSale(message.Message, Configuration, sale.Values[4]) ?? message.Message;
        }
    }

    private bool HandleBetterMessages(IHandleableChatMessage message, ChatType chatType, string rawTextValue,
        string extractedTextValue, string normalizedText, GameMessage? game)
    {
        // a custom Allow filter beats every hide below
        var customAllowed = Configuration.Whitelist.Count > 0 &&
                            IsWhitelistedAllowed(message.Sender, message.Message, chatType, rawTextValue,
                                extractedTextValue, normalizedText);
        if (chatType is ChatType.Action && !customAllowed && TryCondenseEnemyCastLog(message, game))
        {
            return true;
        }

        if (Configuration.BetterDutyCommenceMessage && chatType is ChatType.System &&
            game?.Id == 1531)
        {
            message.Message = Better.DutyCommence(Configuration, CurrentDutyName());
            return false;
        }

        if (Configuration.BetterInstanceMessage && chatType is ChatType.System &&
            game?.Id == 1350)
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

            if (game is { Id: 4415, Values.Count: > 0 } bill && KeyItemName((uint)bill.Values[0]) is { Length: > 0 } billName)
            {
                message.Message = Better.MarkBillObtain(Configuration, billName);
                return false;
            }
        }

        if (Configuration.BetterCommendationMessage && chatType is ChatType.System && !customAllowed &&
            game?.Id == 926)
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
            if (game is { Id: 6998, Values.Count: > 0 } gate)
            {
                // the value counts from the gate to the 2nd chamber
                TreasureDungeonHelper.RecordGateOpened(gate.Values[0] + 1);
                return false;
            }
            if (game?.Id == 6999)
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

    private bool TryCondenseEnemyCastLog(IHandleableChatMessage message, GameMessage? game)
    {
        if (!Configuration.BetterEnemyCastLog)
        {
            return false;
        }

        switch (game is { } cast ? EnemyCastLogHelper.Handle(cast, Configuration.HideEnemyInstantCasts) : EnemyCastLogAction.None)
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
