using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{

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

}
