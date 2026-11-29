using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    /// <see href="https://xivapi.com/LogMessage/7242?pretty=true">The Cairn of Passage begins to glow!</see>
    public static readonly LocalizedStrings CairnGlows = new()
    {
        Jpn = ["輝き"],
        Eng = ["begins", "glow"],
        Deu = ["leuchten"],
        Fra = ["briller"]
    };
    /// <see href="https://xivapi.com/LogMessage/7243?pretty=true">The Cairn of Return restores life …</see>
    public static readonly LocalizedStrings CairnRestoresLife = new()
    {
        Jpn = ["生気"],
        Eng = ["restores", "life", "fallen"],
        Deu = ["wiederbelebt"],
        Fra = ["remettant", "pied"]
    };
    /// <see href="https://xivapi.com/LogMessage/7245?pretty=true">The Cairn of Passage is activated!</see>
    public static readonly LocalizedStrings CairnActivates = new()
    {
        Jpn = ["起動"],
        Eng = ["activated"],
        Deu = ["aktiviert"],
        Fra = ["activé"]
    };
    /// <see href="https://xivapi.com/LogMessage/7246?pretty=true">Transference message.</see>
    public static readonly LocalizedStrings Transference = new()
    {
        Jpn = ["転移"],
        Eng = ["transference"],
        Deu = ["transport"],
        Fra = ["téléportation"]
    };
    /// <see href="https://xivapi.com/LogMessage/7250?pretty=true">Aetherpool arm/armor strength increase.</see>
    public static readonly LocalizedStrings AetherpoolIncrease = new()
    {
        Jpn = ["強化値"],
        Eng = ["flickers", "strength is now"],
        Deu = ["verstärkung"],
        Fra = ["amélioration"]
    };
    /// <see href="https://xivapi.com/LogMessage/7251?pretty=true">Aetherpool strength unchanged.</see>
    public static readonly LocalizedStrings AetherpoolUnchanged = new()
    {
        Jpn = ["の強化に失敗した"],
        Eng = ["unchanged"],
        Deu = ["nicht verstärkt"],
        Fra = ["n'a pas pu être amélioré"]
    };
    /// <see href="https://xivapi.com/LogMessage/7220?pretty=true">You obtain a pomander of …</see>
    public static readonly LocalizedStrings ObtainedPomander = new()
    {
        Jpn = ["器:"],
        Eng = ["obtain", "pomander"],
        Deu = ["gefäß"],
        Fra = ["obtenu"]
    };
    /// <see href="https://xivapi.com/LogMessage/7254?pretty=true">Pomander effect message.</see>
    public static readonly LocalizedStrings PomanderEffect = new()
    {
        Jpn = ["器:"],
        Eng = ["pomander"],
        Deu = ["gefäß"],
        Fra = ["poterie"]
    };
    /// <see href="https://xivapi.com/LogMessage/7224?pretty=true">The landmine is triggered...</see>
    public static readonly LocalizedStrings DeepDungeonLandmineTriggered = new()
    {
        Jpn = ["地雷が発動した"],
        Eng = ["landmine", "triggered"],
        Deu = ["mine", "explodiert"],
        Fra = ["mine", "déclenchée", "explosé"]
    };
    /// <see href="https://xivapi.com/LogMessage/7225?pretty=true">The luring trap is triggered...</see>
    public static readonly LocalizedStrings DeepDungeonTrapTriggered = new()
    {
        Jpn = ["誘引トラップが発動した"],
        Eng = ["trap", "triggered"],
        Deu = ["ziehfalle", "ausgelöst"],
        Fra = ["piège", "attracteur", "déclenché"]
    };
    /// <see href="https://xivapi.com/LogMessage/7229?pretty=true">
    ///     The detonator is triggered! The treasure coffer is no
    ///     more...
    /// </see>
    public static readonly LocalizedStrings DeepDungeonDetonatorTriggered = new()
    {
        Jpn = ["トラップが起動し", "宝箱が爆発した"],
        Eng = ["detonator", "triggered"],
        Deu = ["ausgelöst", "schatztruhe", "explodiert"],
        Fra = ["déclenché", "faisant", "exploser"]
    };
    /// <see href="https://xivapi.com/LogMessage/9218?pretty=true">Floor N</see>
    public static readonly LocalizedStrings FloorNumber = new()
    {
        Jpn = ["層"],
        Eng = ["floor"],
        Deu = ["ebene"],
        Fra = ["étage"]
    };
    /// <see href="https://xivapi.com/LogMessage/7249?pretty=true">The current duty uses an independent leveling system.</see>
    public static readonly LocalizedStrings DeepDungeonIndependentLeveling = new()
    {
        Jpn = ["このコンテンツ内では", "専用のレベルが適用されます"],
        Eng = ["independent", "leveling", "system"],
        Deu = ["diesem", "eigenes", "charakterstufen"],
        Fra = ["spécifique", "appliqué", "personnages"]
    };
    /// <see href="https://xivapi.com/LogMessage/7272?pretty=true">You sense the Accursed Hoard calling you…</see>
    public static readonly LocalizedStrings SenseAccursedHoard = new()
    {
        Jpn = ["財宝"],
        Eng = ["accursed", "hoard"],
        Deu = ["schatz"],
        Fra = ["trésor", "caché"]
    };
    /// <see href="https://xivapi.com/LogMessage/7273?pretty=true">You do not sense the call of the Accursed Hoard …</see>
    public static readonly LocalizedStrings NoAccursedHoard = new()
    {
        Jpn = ["財宝", "なさ"],
        Eng = ["do", "not", "sense", "accursed", "hoard"],
        Deu = ["kein", "schatz"],
        Fra = ["pas", "trésor"]
    };
    /// <see href="https://xivapi.com/LogMessage/7274?pretty=true">You discover a piece of the Accursed Hoard!</see>
    public static readonly LocalizedStrings DiscoverAccursedHoard = new()
    {
        Jpn = ["財宝", "発見"],
        Eng = ["discover", "accursed", "hoard"],
        Deu = ["verborgener", "schatz"],
        Fra = ["découvert", "trésor"]
    };
}
