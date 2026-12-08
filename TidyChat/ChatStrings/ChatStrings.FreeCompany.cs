using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{

    public static readonly LocalizedStrings CompanyActionExpired = new()
    {
        Jpn = ["カンパニーアクション", "終了"],
        Eng = ["company", "action", "no", "longer", "active"],
        Deu = ["gesellschaftskommandos", "geendet"],
        Fra = ["bienfait", "dissipés"]
    };
    public static readonly LocalizedStrings SubaquaticVoyageEmbarked = new()
    {
        Jpn = ["潜水艦", "が出港しました"],
        Eng = ["embarked", "subaquatic", "voyage"],
        Deu = ["tauchboot", "aufgebrochen"],
        Fra = ["marin", "expédition", "exploration"]
    };
    public static readonly LocalizedStrings SubaquaticVoyageFinalized = new()
    {
        Jpn = ["潜水艦", "の探索完了を確認しました"],
        Eng = ["subaquatic", "voyage", "finaliz"],
        Deu = ["abschluss", "erkundungsreise", "tauchboot"],
        Fra = ["finalisé", "expédition", "exploration"]
    };
    public static readonly LocalizedStrings SubmarinePartRepaired = new()
    {
        Jpn = ["潜水艦", "修理"],
        Eng = ["submarine", "part", "repaired"],
        Deu = ["tauchboot", "repariert"],
        Fra = ["sous-marin", "réparé"]
    };
    public static readonly LocalizedStrings SubmarineAttainsRank = new()
    {
        Jpn = ["ランク", "潜水艦"],
        Eng = ["attains", "rank"],
        Deu = ["rang", "tauchboot"],
        Fra = ["sous-marin", "rang"]
    };
    public static readonly LocalizedStrings SubmarineRetrievalLevelsIncreased = new()
    {
        Jpn = ["潜水艦", "上昇"],
        Eng = ["retrieval", "levels"],
        Deu = ["tauchboot", "gestiegen"],
        Fra = ["sous-marin", "augmenté"]
    };
}
