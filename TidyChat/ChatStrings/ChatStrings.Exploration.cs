using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    /// <see href="https://xivapi.com/LogMessage/88?pretty=true">Location discovered.</see>
    public static readonly LocalizedStrings LocationDiscovered = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["been", "discovered"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    /// <see href="https://xivapi.com/LogMessage/2600?pretty=true">You sense something foul …</see>
    public static readonly LocalizedStrings SpideySenses = new()
    {
        Jpn = ["感じ"],
        Eng = ["you", "sense", "foul"],
        Deu = ["spürst"],
        Fra = ["percevez"]
    };
    /// <see href="https://xivapi.com/LogMessage/3240?pretty=true">You sense a hostile presence!</see>
    public static readonly LocalizedStrings HostilePresence = new()
    {
        Jpn = ["敵の気配を感じた"],
        Eng = ["hostile", "presence"],
        Deu = ["spürst", "feindliche", "präsenz"],
        Fra = ["ressentez", "présence", "hostile"]
    };
    /// <see href="https://xivapi.com/LogMessage/3712?pretty=true">The compass detects a current …</see>
    public static readonly LocalizedStrings AetherCompass = new()
    {
        Jpn = ["コンパス"],
        Eng = ["compass"],
        Deu = ["eine quelle", "yalme in richtung"],
        Fra = ["boussole"]
    };

    /// <see href="https://xivapi.com/LogMessage/4415?pretty=true">Mark details can viewed at any time… (second line).</see>
    public static readonly LocalizedStrings MarkBillDetails = new()
    {
        Jpn = ["を受注しました", "イベントアイテム", "手配書を使用することで内容を確認することができます"],
        Eng = ["mark", "details", "key items"],
        Deu = ["jagdlizenz", "schlüsselgegenständen", "informationen"],
        Fra = ["obtenu", "pouvez", "consulter"]
    };

    /// <see href="https://xivapi.com/LogMessage/4415?pretty=true">You obtain a stack of mark bills.</see>
    public static readonly LocalizedStrings MarkBillObtain = new()
    {
        Jpn = ["受注"],
        Eng = ["obtain", "mark bills"],
        Deu = ["angenommen", "jagdlizenz"],
        Fra = ["obtenu"]
    };

    /// <see href="https://xivapi.com/LogMessage/4412?pretty=true">Stack of … mark bills objectives complete!</see>
    public static readonly LocalizedStrings MarkBillComplete = new()
    {
        Jpn = ["コンプリート", "モブハント"],
        Eng = ["objectives", "complete"],
        Deu = ["abgeschlossen"],
        Fra = ["objectifs", "réussis"]
    };

    /// <see href="https://xivapi.com/LogMessage/4416?pretty=true">You destroy the stack of mark bills and abandon the hunt.</see>
    public static readonly LocalizedStrings MarkBillAbandon = new()
    {
        Jpn = ["破棄"],
        Eng = ["destroy", "abandon", "hunt"],
        Deu = ["entfernt"],
        Fra = ["jeté"]
    };
}
