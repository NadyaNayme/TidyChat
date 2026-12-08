using System.Text.RegularExpressions;
using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    private static readonly RegexOptions RegexOptions =
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture;

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    public static readonly LocalizedRegex PlayerTargetedEmote = new()
    {
        Jpn = new(@"you|your", RegexOptions, RegexTimeout),
        Eng = new(@"you|your|question springs|springs a question", RegexOptions, RegexTimeout),
        Deu = new(@"you|your|du|deiner|dir|dich", RegexOptions, RegexTimeout),
        Fra = new(@"you|your|vous", RegexOptions, RegexTimeout)
    };

    public static readonly LocalizedRegex FrontlineObjectiveAnnouncementRegex = new()
    {
        Jpn = new("NeedsLocalization", RegexOptions, RegexTimeout),
        Eng = new(@"^the (?:icebound tomelith \d+ shatters!|allagan tomelith \d+ is activated!|ovoo \d+ is now active!)$", RegexOptions, RegexTimeout),
        Deu = new("NeedsLocalization", RegexOptions, RegexTimeout),
        Fra = new("NeedsLocalization", RegexOptions, RegexTimeout)
    };

    public static readonly LocalizedRegex QuestEquipmentRequirementRegex = new()
    {
        Jpn = new("NeedsLocalization", RegexOptions, RegexTimeout),
        Eng = new(@"^in order to (?:receive|advance) the quest .+$", RegexOptions, RegexTimeout),
        Deu = new("NeedsLocalization", RegexOptions, RegexTimeout),
        Fra = new("NeedsLocalization", RegexOptions, RegexTimeout)
    };

    // the game has two wordings for this hint: "set to Say" and the older "in Say"
    public static readonly LocalizedRegex SayQuestReminderRegex = new()
    {
        Jpn = new(@"^チャットの会話モードを", RegexOptions, RegexTimeout),
        Eng = new(@"^with the chat mode (?:in|set to) .+$", RegexOptions, RegexTimeout),
        Deu = new(@"(?:virtuelle(?:n)? tastatur|\bgib\b.+\bim\b)", RegexOptions, RegexTimeout),
        Fra = new(@"mode de discussion", RegexOptions, RegexTimeout)
    };

    public static readonly LocalizedRegex QuestionMarkCommandResponse = new()
    {
        Jpn = new(@"NeedsLocalization", RegexOptions, RegexTimeout),
        Eng = new(@"^(usage:|aliases:)", RegexOptions, RegexTimeout),
        Deu = new(@"NeedsLocalization", RegexOptions, RegexTimeout),
        Fra = new(@"NeedsLocalization", RegexOptions, RegexTimeout)
    };

    public static readonly LocalizedRegex MarkBillObtainRegex = new()
    {
        Jpn = new(@"^(?:you obtain(?:ed)?)\s+a stack of\s+(?<bill>.+?\s+bills?)\.?$", RegexOptions, RegexTimeout),
        Eng = new(@"^(?:you obtain(?:ed)?)\s+a stack of\s+(?<bill>.+?\s+bills?)\.?$", RegexOptions, RegexTimeout),
        Deu = new(@"^(?:du hast|ihr habt)\s+eine jagdlizenz für\s+(?<bill>.+?)\s+angenommen\.?$", RegexOptions,
            RegexTimeout),
        Fra = new(@"^(?:vous avez obtenu)\s+une pile de\s+(?<bill>.+?\s+bills?)\.?$", RegexOptions, RegexTimeout)
    };

    // must match the whole line: "has begun" alone also matches FATE lines
    public static readonly LocalizedRegex DutyHasBegunRegex = new()
    {
        Jpn = new(@"^「(?<duty>.+?)」の攻略を開始した。?$", RegexOptions, RegexTimeout),
        Eng = new(@"^(?<duty>.+?)\s+has\s+begun\.?$", RegexOptions, RegexTimeout),
        Deu = new(@"^[„""]?(?<duty>.+?)[“""]?\s+hat\s+begonnen\.?$", RegexOptions, RegexTimeout),
        Fra = new(@"^la mission [«""“]?(?<duty>.+?)[»""”]? commence\.?$", RegexOptions, RegexTimeout)
    };

    #region Treasure Dungeons

    #endregion Treasure Dungeons

    #region Housing

    public static readonly LocalizedRegex HousingLotteryMessageRegex = new()
    {
        Jpn = new(@"^(?:第\d+区 \d+番地の抽選|応募番号|ハウジング」タブ)", RegexOptions, RegexTimeout),
        Eng = new(
            @"(?:you have submitted a lottery entry|the status of your lottery entry can be confirmed|pending entry:)",
            RegexOptions, RegexTimeout),
        Deu = new(
            @"(?:nimmst an der verlosung|losnummer und grundstücksart|verlosung teil)",
            RegexOptions, RegexTimeout),
        Fra = new("NeedsLocalization", RegexOptions, RegexTimeout)
    };

    #endregion Housing

    #region Materia

    #endregion Materia

    #region Friend list

    #endregion Friend list

    #region Party

    #endregion Party

    #region System

    #endregion System

}
