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
        Jpn = new(@"(?:(?:クエスト「.+」|新たなクエスト)を(?:受注|進行|開始)(?:することが)?できません|装備(?:中のみ|している場合)、)", RegexOptions, RegexTimeout),
        Eng = new(@"^in order to (?:receive|advance) the quest .+$", RegexOptions, RegexTimeout),
        Deu = new(@"(?:auftrag .*nur mit angelegter|^um den auftrag (?:anzunehmen|fortzusetzen)|^du musst .+ (?:angelegt haben|anlegen oder in besitz haben), um den auftrag)", RegexOptions, RegexTimeout),
        Fra = new(@"^vous devez (?:vous équiper|être équipée?) .+ pour (?:lancer|progresser dans|recevoir|commencer) (?:cette|la) quête", RegexOptions, RegexTimeout)
    };

    // the game has two wordings for this hint: "set to Say" and the older "in Say"
    public static readonly LocalizedRegex SayQuestReminderRegex = new()
    {
        Jpn = new(@"チャットの(?:会話モードを|「say」モードで)", RegexOptions, RegexTimeout),
        Eng = new(@"^with the chat mode (?:in|set to) .+$", RegexOptions, RegexTimeout),
        Deu = new(@"(?:virtuelle(?:n)? tastatur|\bgib\b.+\bim\b|„sagen“-chatmodus|chat-modus „sagen“|chat-?modus auf „sagen“|^die auto-übersetzung ist|\bdie parole „.+“ sagen)", RegexOptions, RegexTimeout),
        Fra = new(@"mode de discussion", RegexOptions, RegexTimeout)
    };

    public static readonly LocalizedRegex QuestionMarkCommandResponse = new()
    {
        Jpn = new(@"^/[^\s(]+(?:\(|\s|$)", RegexOptions, RegexTimeout),
        Eng = new(@"^(usage:|aliases:)", RegexOptions, RegexTimeout),
        Deu = new(@"^/[^\s,]+(?:,|\s|$)", RegexOptions, RegexTimeout),
        Fra = new(@"^'?/[^\s,]+(?:,|\s|$)", RegexOptions, RegexTimeout)
    };

    #region Housing

    public static readonly LocalizedRegex HousingLotteryMessageRegex = new()
    {
        Jpn = new(@"(?:番地の抽選に参加|抽選に参加中|応募番号|「ハウジング」タブ)", RegexOptions, RegexTimeout),
        Eng = new(
            @"(?:you have submitted a lottery entry|the status of your lottery entry can be confirmed|pending entry:)",
            RegexOptions, RegexTimeout),
        Deu = new(
            @"(?:nimmst an der verlosung|losnummer und grundstücksart|verlosung teil)",
            RegexOptions, RegexTimeout),
        Fra = new(@"tirage au sort", RegexOptions, RegexTimeout)
    };

    #endregion Housing

    #region Party

    #endregion Party

    #region System

    #endregion System

}
