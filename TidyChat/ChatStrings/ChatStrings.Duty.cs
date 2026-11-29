using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings DutyEnded = new()
    {
        Jpn = ["の攻略を終了した"],
        Eng = ["has", "ended"],
        Deu = ["wurde", "beendet"],
        Fra = ["prend", "fin"]
    };

    public static readonly LocalizedStrings DungeonFiresandSet = new()
    {
        Jpn = ["爆薬をセットした"],
        Eng = ["firesand", "set"],
        Deu = ["sprengstoff", "eingefüllt"],
        Fra = ["poudre", "mise", "place"]
    };

    public static readonly LocalizedStrings DungeonShaftClear = new()
    {
        Jpn = ["の落石を崩した"],
        Eng = ["shaft", "clear"],
        Deu = ["stollen", "geröll"],
        Fra = ["puits", "dégagé"]
    };
    public static readonly LocalizedStrings DutyLevelSyncedBriefing = new()
    {
        Jpn = ["特殊なレベルシンクが適用されました", "このコンテンツの攻略中は"],
        Eng = ["duty", "level", "synced", "participants", "adjusted"],
        Deu = ["besonderen stufenanpassung"],
        Fra = ["synchronisation de niveau spéciale"]
    };
    public static readonly LocalizedStrings DutyPlayerLevelSynced = new()
    {
        Jpn = ["シンク"],
        Eng = ["level", "synced"],
        Deu = ["stufe", "herabgesetzt"],
        Fra = ["niveau", "synchronisé"]
    };
    public static readonly LocalizedStrings DutyItemLevelSynced = new()
    {
        Jpn = ["アイテムレベルシンク中は", "すべての装備品の性能が", "アイテムレベルシンク以下になるように調整されます"],
        Eng = ["item", "level", "synced", "stats", "adjusted"],
        Deu = ["gegenstandsstufe"],
        Fra = ["niveau", "objets", "synchronisé"]
    };
    public static readonly LocalizedStrings DutyAllianceReformNotice = new()
    {
        Jpn = ["このコンテンツでは", "パーティを編成し直すことが可能です", "アライアンスは一時的に解除されます"],
        Eng = ["reform", "parties", "alliance", "temporarily"],
        Deu = ["gruppen", "allianz", "vorübergehend"],
        Fra = ["alliance a été dissoute"]
    };
    public static readonly LocalizedStrings LevelNoLongerSynced = new()
    {
        Jpn = ["レベルシンクが解除されました"],
        Eng = ["no", "longer", "synced"],
        Deu = ["stufenanpassung", "wieder", "aufgehoben"],
        Fra = ["synchronisation", "niveau", "pris"]
    };
    public static readonly LocalizedStrings GuildhestEnded = new()
    {
        Jpn = ["全員が特務隊長から報酬を受け取る"],
        Eng = ["the", "guildhest", "will", "end", "soon"],
        Deu = ["das", "gildengeheiß", "endet", "alle", "teilnehmer"],
        Fra = ["opération de guilde va prendre fin"]
    };
    public static readonly LocalizedStrings FirstClearBonus = new()
    {
        Jpn = ["未制覇", "ボーナス"],
        Eng = ["party", "members", "complete", "duty"],
        Deu = ["inhalt", "noch", "nicht", "beendet"],
        Fra = ["participants", "accompli", "mission"]
    };
    public static readonly LocalizedStrings RelicBookStep = new()
    {
        Jpn = ["黄道"],
        Eng = ["record", "kill"],
        Deu = ["beseitigt"],
        Fra = ["notez", "livre"]
    };
    public static readonly LocalizedStrings RelicBookComplete = new()
    {
        Jpn = ["コンプリート"],
        Eng = ["objectives", "complete"],
        Deu = ["erfüllt"],
        Fra = ["accompli", "épreuves"]
    };
    public static readonly LocalizedStrings DutyFinderRecruitment = new()
    {
        Jpn = ["パーティ募集", "詳細検索"],
        Eng = ["currently", "recruiting"],
        Deu = ["mitspielern", "suchkriterien"],
        Fra = ["équipe", "critères de recherche"]
    };
    public static readonly LocalizedStrings PartyRecruitmentCommenced = new()
    {
        Jpn = ["パーティ募集を開始しました"],
        Eng = ["party", "recruitment", "commenced"],
        Deu = ["gruppensuche", "begonnen"],
        Fra = ["recrutement", "équipiers", "commencé"]
    };
    public static readonly LocalizedStrings PartyRecruitmentEnded = new()
    {
        Jpn = ["パーティ募集を終了しました"],
        Eng = ["party", "recruitment", "ended"],
        Deu = ["gruppensuche", "beendet"],
        Fra = ["recrutement", "équipiers", "terminé"]
    };
    public static readonly LocalizedStrings DutyFinderParticipation = new()
    {
        Jpn = ["参加条件を下記の内容に設定しました"],
        Eng = ["participation", "requirements"],
        Deu = ["teilnahmebedingungen", "folgt", "festgelegt"],
        Fra = ["conditions", "participation", "suivantes"]
    };
    public static readonly LocalizedStrings DutyFinderPartyType = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["party", "progress", "unrestricted"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings DutyFinderMinimumIlActive = new()
    {
        Jpn = ["下限アイテムレベルでの参加"],
        Eng = ["minimum", "il", "active"],
        Deu = ["anpassung", "mindest", "gegenstandsstufe"],
        Fra = ["niveau", "minimum", "appliqué"]
    };
    public static readonly LocalizedStrings DutyFinderRegistrationLanguage = new()
    {
        Jpn = ["参加申請時の言語設定"],
        Eng = ["registration", "language"],
        Deu = ["sprache", "registrierung"],
        Fra = ["langue", "choisie"]
    };
    public static readonly LocalizedStrings DutyFinderLanguageSet = new()
    {
        Jpn = ["言語設定を下記の内容に設定しました"],
        Eng = ["language", "set", "following"],
        Deu = ["gewählte", "spracheinstellungen"],
        Fra = ["paramètres", "langue", "modifiés"]
    };
    public static readonly LocalizedStrings DutyRegistrationWithdrawn = new()
    {
        Jpn = ["参加申請", "取り消し"],
        Eng = ["registration", "withdrawn"],
        Deu = ["registrierung", "zurückgezogen"],
        Fra = ["enregistrement", "annulé"]
    };
    public static readonly LocalizedStrings PartyMemberDutyWithdrawn = new()
    {
        Jpn = ["辞退者が出たので"],
        Eng = ["party", "member", "withdrawn", "duty"],
        Deu = ["teilnahme", "zurückgezogen", "durchgeführt"],
        Fra = ["participants", "effectuer", "recherche"]
    };
    public static readonly LocalizedStrings DutyRegistrationComplete = new()
    {
        Jpn = ["コンテンツ参加申請を行いました"],
        Eng = ["duty", "registration", "complete"],
        Deu = ["registrierung", "durchgeführt"],
        Fra = ["enregistrement", "participer", "effectué"]
    };
    public static readonly LocalizedStrings DutyUnrestrictedCommence = new()
    {
        Jpn = ["でコンテンツに参加しました", "モンスターからの報酬や経験値", "錬精度はレベルシンク状態でのみ得られるようになります"],
        Eng = ["commencing", "unrestricted", "party"],
        Deu = ["beschränkung", "stufenanpassung", "gegenstände"],
        Fra = ["participer", "restriction", "synchronisation"]
    };
    public static readonly LocalizedStrings EchoStrength = new()
    {
        Jpn = ["このコンテンツは", "全滅する度に徐々にキャラクターを強化する", "バフステータスが付与される状態になっています"],
        Eng = ["echo", "strength"],
        Deu = ["kampfunfähig", "stärkender", "angewendet"],
        Fra = ["mission", "confère", "puissant"]
    };
    public static readonly LocalizedStrings EnteredUnrestrictedDuty = new()
    {
        Jpn = ["による突入によってバフステータスが付与されました", "および最大ｈｐが", "上昇しています"],
        Eng = ["entered", "unrestricted", "party"],
        Deu = ["beschränkungen", "ausgeteilter", "regenerationseffekte"],
        Fra = ["participer", "restriction", "bénéfique"]
    };
}
