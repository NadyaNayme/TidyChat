using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings ItemSearchResults = new()
    {
        Jpn = ["含む", "所持"],
        Eng = ["containing", "found"],
        Deu = ["die suche nach", "treffer"],
        Fra = ["contenant", "inventaire"]
    };

    public static readonly LocalizedStrings ItemSearchResultLine = new()
    {
        Jpn = [">>"],
        Eng = [">>"],
        Deu = [">>"],
        Fra = [">>"]
    };

    public static readonly LocalizedStrings LocationSearchStowage = new()
    {
        Jpn = ["あります"],
        Eng = ["found", "in"],
        Deu = ["gefunden"],
        Fra = ["trouvé"]
    };

    public static readonly LocalizedStrings LocationSearchEquipped = new()
    {
        Jpn = ["装備"],
        Eng = ["equipped"],
        Deu = ["angelegt"],
        Fra = ["équipé"]
    };

    public static readonly LocalizedStrings LocationSearchTotal = new()
    {
        Jpn = ["見つかりました"],
        Eng = ["total", "found"],
        Deu = ["ergab"],
        Fra = ["total"]
    };

    public static readonly LocalizedStrings TotalPlayTime = new()
    {
        Jpn = ["累積プレイ時間"],
        Eng = ["total", "play", "time"],
        Deu = ["gesamtspielzeit"],
        Fra = ["temps", "jeu", "total"]
    };

    public static readonly LocalizedStrings AetheryteTicketReady = new()
    {
        Jpn = ["チケット", "使用"],
        Eng = ["aetheryte", "ticket", "ready"],
        Deu = ["ätheryt", "ticket", "bereit"],
        Fra = ["téléportation", "préparez"]
    };
    public static readonly LocalizedStrings AetheryteTicketUsed = new()
    {
        Jpn = ["チケット", "使用"],
        Eng = ["aetheryte", "ticket", "used"],
        Deu = ["ätheryt", "ticket", "verwendet"],
        Fra = ["téléportation", "utilise"]
    };
    public static readonly LocalizedStrings ChangesSaved = new()
    {
        Jpn = ["設定", "変更"],
        Eng = ["changes", "saved"],
        Deu = ["einstellungen", "geändert"],
        Fra = ["paramètres", "modifiés"]
    };
    public static readonly LocalizedStrings ChangesDiscarded = new()
    {
        Jpn = ["破棄"],
        Eng = ["changes", "discarded"],
        Deu = ["verworfen"],
        Fra = ["annulés"]
    };
    public static readonly LocalizedStrings ChangesLost = new()
    {
        Jpn = ["設定を破棄しました"],
        Eng = ["changes", "lost"],
        Deu = ["einstellungsänderungen wurden verworfen"],
        Fra = ["changements ont été annulés"]
    };
    public static readonly LocalizedStrings TripleTriadAllowed = new()
    {
        Jpn = ["カード対戦エリアに入った"],
        Eng = ["triple", "triad", "allowed"],
        Deu = ["triple triad-areal betreten"],
        Fra = ["zone de duels de triple triade"]
    };
    public static readonly LocalizedStrings TripleTriadNotAllowed = new()
    {
        Jpn = ["カード対戦エリアから離れた"],
        Eng = ["triple", "triad", "not", "allowed"],
        Deu = ["triple triad-areal verlassen"],
        Fra = ["avez quitté la zone de duels"]
    };

    public static readonly LocalizedStrings FriendListUpdated = new()
    {
        Jpn = ["サーチ結果を反映しました"],
        Eng = ["list", "updated"],
        Deu = ["suchergebnisse wurden aktualisiert"],
        Fra = ["résultats de la recherche ont été mis à jour"]
    };

    public static readonly LocalizedStrings ActiveHelpEntryAdded = new()
    {
        Jpn = ["howto"],
        Eng = ["active", "help", "entry", "added"],
        Deu = ["tutorial-hilfstext"],
        Fra = ["tutoriel"]
    };

    public static readonly LocalizedStrings SanctuaryMessage = new()
    {
        Jpn = ["レストエリア"],
        Eng = ["sanctuary"],
        Deu = ["ruhebereich"],
        Fra = ["repos"]
    };
}
