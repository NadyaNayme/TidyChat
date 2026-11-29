using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings SynthesisComplete = new()
    {
        Jpn = ["完成"],
        Eng = ["you", "synthesize"],
        Deu = ["hergestellt"],
        Fra = ["fabriquez"]
    };

    public static readonly LocalizedStrings CraftingBeginSynthesizing = new()
    {
        Jpn = ["の製作を開始した"],
        Eng = ["begin", "synthesiz"],
        Deu = ["begonnen", "synthese", "herzustellen"],
        Fra = ["commencez", "fabriquer"]
    };

    public static readonly LocalizedStrings CraftingAbilitySuccess = new()
    {
        Jpn = ["成功"],
        Eng = ["you", "use", "success"],
        Deu = ["setzt", "erfolg"],
        Fra = ["utilisez", "succès"]
    };

    public static readonly LocalizedStrings CraftingAbilityFailure = new()
    {
        Jpn = ["失敗"],
        Eng = ["you", "use", "failure"],
        Deu = ["setzt", "fehlschlag"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings CraftingProgressIncrease = new()
    {
        Jpn = ["作業が", "進んだ"],
        Eng = ["progress", "increas"],
        Deu = ["fortschritt", "gestiegen"],
        Fra = ["progression", "augmente"]
    };

    public static readonly LocalizedStrings CraftingQualityIncrease = new()
    {
        Jpn = ["品質が", "上昇した"],
        Eng = ["quality", "increas"],
        Deu = ["qualität", "gestiegen"],
        Fra = ["qualité", "augmente"]
    };

    public static readonly LocalizedStrings CraftingDurabilityDecrease = new()
    {
        Jpn = ["耐久が", "減少した"],
        Eng = ["durability", "decreas"],
        Deu = ["belastbarkeit", "gesunken"],
        Fra = ["solidité", "diminue"]
    };

    public static readonly LocalizedStrings CraftingMaterialRemoved = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["removed", "bag"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings CraftingRemoveFromBagHeader = new()
    {
        Jpn = ["は所持品から材料を取り出した"],
        Eng = ["remove", "following", "bag"],
        Deu = ["folgendes", "material", "inventar"],
        Fra = ["matériaux", "suivants", "inventaire"]
    };

    public static readonly LocalizedStrings CraftingDurabilityRestored = new()
    {
        Jpn = ["耐久が全回復した"],
        Eng = ["all", "durability", "restored"],
        Deu = ["belastbarkeit", "vollständig", "wiederhergestellt"],
        Fra = ["solidité", "entièrement", "restaurée"]
    };

    public static readonly LocalizedStrings CraftingLogProof = new()
    {
        Jpn = ["は製作手帳に", "を作った記録を残した"],
        Eng = ["proof", "completion", "crafting", "log"],
        Deu = ["hergestellt", "handwerker", "notizbuch"],
        Fra = ["fabrication", "carnet", "artisanat"]
    };

    public static readonly LocalizedStrings OtherSynthesis = new()
    {
        Jpn = ["完成"],
        Eng = ["synthesizes"],
        Deu = ["hat", "hergestellt"],
        Fra = ["fabrique"]
    };

    public static readonly LocalizedStrings TrialSynthesis = new()
    {
        Jpn = ["製作練習"],
        Eng = ["trial", "synthesis"],
        Deu = ["testsynthese"],
        Fra = ["synthèse", "essai"]
    };

    public static readonly LocalizedStrings AbleToExecute = new()
    {
        Jpn = ["実行可能"],
        Eng = ["able", "to", "execute"],
        Deu = ["kann", "nun", "ausgeführt", "werden"],
        Fra = ["pouvez", "utiliser", "l'action"]
    };

    public static readonly LocalizedStrings BuffEffectGain = new()
    {
        Jpn = ["」の効果"],
        Eng = ["gain", "effect"],
        Deu = ["NeedsLocalization"],
        Fra = ["de l'effet"]
    };

    public static readonly LocalizedStrings DesynthedItem = new()
    {
        Jpn = ["分解"],
        Eng = ["you", "desynthesize"],
        Deu = ["verwertet"],
        Fra = ["recyclez"]
    };

    public static readonly LocalizedStrings DesynthesisObtain = new()
    {
        Jpn = ["手に入れ"],
        Eng = ["you", "obtain"],
        Deu = ["erhalten"],
        Fra = ["obtenez"]
    };
}
