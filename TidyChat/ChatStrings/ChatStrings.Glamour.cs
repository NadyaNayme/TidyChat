using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings GlamourOutfitStored = new()
    {
        Jpn = ["として幻影化しました"],
        Eng = ["stored as", "outfit glamour"],
        Deu = ["entfernt", "projiziert"],
        Fra = ["retiré", "transformé", "mirage"]
    };
    public static readonly LocalizedStrings GlamourPlateProjected = new()
    {
        Jpn = ["ミラージュプレート"],
        Eng = ["glamours", "projected", "plate"],
        Deu = ["projektionsplatte"],
        Fra = ["planche", "mirage", "projetée"]
    };

}
