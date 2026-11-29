using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings LocationDiscovered = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["been", "discovered"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings SpideySenses = new()
    {
        Jpn = ["感じ"],
        Eng = ["you", "sense", "foul"],
        Deu = ["spürst"],
        Fra = ["percevez"]
    };
    public static readonly LocalizedStrings HostilePresence = new()
    {
        Jpn = ["敵の気配を感じた"],
        Eng = ["hostile", "presence"],
        Deu = ["spürst", "feindliche", "präsenz"],
        Fra = ["ressentez", "présence", "hostile"]
    };
    public static readonly LocalizedStrings AetherCompass = new()
    {
        Jpn = ["コンパス"],
        Eng = ["compass"],
        Deu = ["eine quelle", "yalme in richtung"],
        Fra = ["boussole"]
    };

    public static readonly LocalizedStrings MarkBillDetails = new()
    {
        Jpn = ["を受注しました", "イベントアイテム", "手配書を使用することで内容を確認することができます"],
        Eng = ["mark", "details", "key items"],
        Deu = ["jagdlizenz", "schlüsselgegenständen", "informationen"],
        Fra = ["obtenu", "pouvez", "consulter"]
    };

    public static readonly LocalizedStrings MarkBillObtain = new()
    {
        Jpn = ["受注"],
        Eng = ["obtain", "mark bills"],
        Deu = ["angenommen", "jagdlizenz"],
        Fra = ["obtenu"]
    };

    public static readonly LocalizedStrings MarkBillComplete = new()
    {
        Jpn = ["コンプリート", "モブハント"],
        Eng = ["objectives", "complete"],
        Deu = ["abgeschlossen"],
        Fra = ["objectifs", "réussis"]
    };

    public static readonly LocalizedStrings MarkBillAbandon = new()
    {
        Jpn = ["破棄"],
        Eng = ["destroy", "abandon", "hunt"],
        Deu = ["entfernt"],
        Fra = ["jeté"]
    };
}
