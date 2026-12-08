using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings GearDyeApplied = new()
    {
        Jpn = ["に染色しました"],
        Eng = ["use", "dye", "change"],
        Deu = ["farbe", "benutzt"],
        Fra = ["teignez", "teinture"]
    };
    public static readonly LocalizedStrings TryOnGlamourPreview = new()
    {
        Jpn = ["を試着した"],
        Eng = ["try on"],
        Deu = ["probeweise", "angelegt"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings TryOnGlamourCast = new()
    {
        Jpn = ["武具投影した"],
        Eng = [" a glamour"],
        Deu = ["projizierst"],
        Fra = ["un mirage"]
    };
    public static readonly LocalizedStrings GlamourOutfitStored = new()
    {
        Jpn = ["として幻影化しました"],
        Eng = ["stored as", "outfit glamour"],
        Deu = ["entfernt", "projiziert"],
        Fra = ["retiré", "transformé", "mirage"]
    };
    public static readonly LocalizedStrings GlamourDresserProjection = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["projection", "glamour dresser"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings GlamourPlateProjected = new()
    {
        Jpn = ["ミラージュプレート"],
        Eng = ["glamours", "projected", "plate"],
        Deu = ["projektionsplatte"],
        Fra = ["planche", "mirage", "projetée"]
    };
    public static readonly LocalizedStrings GearsetGlamourRestoreFailed = new()
    {
        Jpn = ["ギアセット", "に装備変更しましたが", "武具投影の異なる装備品が適用されました"],
        Eng = ["equipped", "glamours", "could", "not", "restored"],
        Deu = ["ausrüstungsset", "projektion", "ursprünglich"],
        Fra = ["équipée", "plusieurs", "différents"]
    };

}
