using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings MarketItemSold = new()
    {
        Jpn = ["マーケットに", "ギルで出品した", "ギルを入手しました"],
        Eng = ["put", "up", "for", "sale", "markets", "sold", "after", "fees"],
        Deu = ["gehilfe", "verkauft", "erhalten"],
        Fra = ["servant", "vendu"]
    };
    public static readonly LocalizedStrings MarketAllItemsSold = new()
    {
        Jpn = ["マーケットへ出品したアイテムが完売しました"],
        Eng = ["all", "items", "sale", "markets", "sold"],
        Deu = ["waren", "markt", "verkauft"],
        Fra = ["objets", "vente", "vendus"]
    };

}
