using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings LocationAffects = new()
    {
        Jpn = ["採集場所", "特質", "獲得率"],
        Eng = ["location", "affects", "gathering", "rate"],
        Deu = ["sammelstelle", "beeinflusst", "sammelrate"],
        Fra = ["propriétés", "lieu", "bonus", "récolte"]
    };

    public static readonly LocalizedStrings LocationCollectabilityIncrease = new()
    {
        Jpn = ["採集場所の特質が", "収集品の収集価値上昇量に影響を及ぼした"],
        Eng = ["location", "grants", "increase", "collectability"],
        Deu = ["sammelstelle", "beeinflusst", "sammlerwerts"],
        Fra = ["propriétés", "augmentation", "collection"]
    };

    public static readonly LocalizedStrings LocationMeticulousIntegrity = new()
    {
        Jpn = ["採集場所の特質が", "慎重純化の追加効果発生率に影響を及ぼした"],
        Eng = ["location", "meticulous", "integrity"],
        Deu = ["sammelstelle", "beeinflusst", "wahrscheinlichkeit"],
        Fra = ["propriétés", "confèrent", "méthodique"]
    };

    public static readonly LocalizedStrings CollectabilityIncreases = new()
    {
        Jpn = ["収集価値が", "上昇した"],
        Eng = ["collectability", "increases"],
        Deu = ["setzt", "sammlerwert", "gestiegen"],
        Fra = ["valeur", "collection", "augmente"]
    };

    public static readonly LocalizedStrings CollectabilityMeticulousIntuition = new()
    {
        Jpn = ["バリューアップ発生", "収集価値が", "上昇した"],
        Eng = ["collector's", "intuition", "collectability", "increases"],
        Deu = ["vertraust", "intuition", "sammlerwert"],
        Fra = ["intuition", "collection", "augmente"]
    };

    public static readonly LocalizedStrings GatheringYield = new()
    {
        Jpn = ["獲得数"],
        Eng = ["gathering", "yield"],
        Deu = ["ertrag"],
        Fra = ["plus", "importantes", "récoltes"]
    };

    public static readonly LocalizedStrings GatherersBoon = new()
    {
        Jpn = ["ボーナス"],
        Eng = ["chance", "of", "receiving", "the", "gatherer's", "boon"],
        Deu = ["chancen", "ertrags"],
        Fra = ["plus", "grandes", "chances"]
    };

    public static readonly LocalizedStrings GatherersBoonScore = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["earn", "score", "gatherer's", "boon"],
        Deu = ["auslösen", "stückzahl", "erhalten"],
        Fra = ["obtenez", "évaluation", "supplémentaire"]
    };

    public static readonly LocalizedStrings GatheringAttempts = new()
    {
        Jpn = ["耐久", "採集回数"],
        Eng = ["increased", "integrity", "number", "of", "gathering", "attempts"],
        Deu = ["belastbarkeit", "sammelversuche"],
        Fra = ["tentatives", "récolte", "supplémentaires"]
    };

    public static readonly LocalizedStrings GatheringBegin = new()
    {
        Jpn = ["開始"],
        Eng = ["you", "begin"],
        Deu = ["beginnst"],
        Fra = ["commencez"]
    };

    public static readonly LocalizedStrings GatheringFinish = new()
    {
        Jpn = ["終え"],
        Eng = ["you", "finish"],
        Deu = ["fertig"],
        Fra = ["arrêtez"]
    };

    public static readonly LocalizedStrings GatheringSenses = new()
    {
        Jpn = ["レベル"],
        Eng = ["you", "sense"],
        Deu = ["güte"],
        Fra = ["grade"]
    };

    public static readonly LocalizedStrings GatheringNoLongerSense = new()
    {
        Jpn = ["感じられなく"],
        Eng = ["no", "longer", "sense"],
        Deu = ["kannst", "mehr", "wahrnehmen"],
        Fra = ["perdu", "la", "trace"]
    };

    public static readonly LocalizedStrings GatheringAttemptGranted = new()
    {
        Jpn = ["採集回数", "復し"],
        Eng = ["granted", "an", "additional", "gathering", "attempt"],
        Deu = ["gibt einen weiteren", "belastbarkeit"],
        Fra = ["une", "fois", "supplémentaire"]
    };

    public static readonly LocalizedStrings StellarMissionUnderway = new()
    {
        Jpn = ["コスモミッション", "を開始した"],
        Eng = ["stellar", "mission", "underway"],
        Deu = ["stellarmission", "gestartet"],
        Fra = ["commencé", "mission"]
    };

    public static readonly LocalizedStrings StellarSpecialActionUnlock = new()
    {
        Jpn = ["特殊アクション", "が使用可能になった"],
        Eng = ["special", "action"],
        Deu = ["spezialkommando", "ausgeführt"],
        Fra = ["désormais", "utiliser", "spéciale"]
    };

    public static readonly LocalizedStrings StellarMissionScore = new()
    {
        Jpn = ["ミッションハイスコア", "を記録した"],
        Eng = ["record", "high", "score"],
        Deu = ["neue", "höchstwertung", "verzeichnet"],
        Fra = ["nouveau", "mission", "enregistré"]
    };

    public static readonly LocalizedStrings StellarMissionComplete = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["complete the", "stellar", "mission"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarSilverStarRating = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["received", "silver", "star", "rating"],
        Deu = ["silberwertung"],
        Fra = ["obtenu", "rang", "argent"]
    };

    public static readonly LocalizedStrings StellarGoldStarRating = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["received", "gold", "star", "rating"],
        Deu = ["goldwertung"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarObjectivesComplete = new()
    {
        Jpn = ["コスモミッションの目標を達成した"],
        Eng = ["stellar", "mission", "objectives", "complete"],
        Deu = ["alle", "missionsziele", "erreicht"],
        Fra = ["accompli", "objectifs", "cosmique"]
    };

    public static readonly LocalizedStrings StellarTimeLimitExpired = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["time", "limit", "expired"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarReportMission = new()
    {
        Jpn = ["進行中ミッション", "ウィンドウから", "ミッションを完了してください"],
        Eng = ["report", "button", "complete", "mission"],
        Deu = ["missionen", "berichten", "stellarmission"],
        Fra = ["cliquez", "valider", "terminer"]
    };

    public static readonly LocalizedStrings StellarSequentialMissions = new()
    {
        Jpn = ["連続ミッション", "が発生しました", "コスモミッションから受注する事が可能です"],
        Eng = ["sequential", "missions", "stellar"],
        Deu = ["fortführende", "stellarmissionen", "bestritten"],
        Fra = ["successives", "disponibles", "cosmiques"]
    };

    public static readonly LocalizedStrings StellarMissionCompleted = new()
    {
        Jpn = ["はコスモミッション", "をゴールドグレードでコンプリートした"],
        Eng = ["completed", "stellar", "mission", "gold", "star"],
        Deu = ["goldwertung", "abgeschlossen"],
        Fra = ["obtenu", "rang", "mission"]
    };

    public static readonly LocalizedStrings StellarGoldCountStreak = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["gold", "count", "streak"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarMissionLogCommittedPlain = new()
    {
        Jpn = ["ミッションログに記録した"],
        Eng = ["committed", "mission", "log"],
        Deu = ["missionslog", "verzeichnet"],
        Fra = ["complétion", "enregistrée", "missions"]
    };

    public static readonly LocalizedStrings StellarMissionLogCommitted = new()
    {
        Jpn = ["の達成状況をゴールドグレードでミッションログに記録した"],
        Eng = ["committed", "mission", "log", "gold", "star"],
        Deu = ["goldwertung", "missionslog", "verzeichnet"],
        Fra = ["complétion", "enregistrée", "missions"]
    };

    public static readonly LocalizedStrings StellarMissionEvaluationComplete = new()
    {
        Jpn = ["コスモミッションの評価が確定しました"],
        Eng = ["mission", "evaluation", "complete"],
        Deu = ["missionswertung", "abgeschlossen"],
        Fra = ["évaluation", "mission", "définitif"]
    };

    public static readonly LocalizedStrings StellarReductionNoItemsLeft = new()
    {
        Jpn = ["精選可能なアイテムを全て精選しました"],
        Eng = ["no", "more", "items", "stellar", "reduction"],
        Deu = ["raffinierbare", "gegenstände", "raffiniert"],
        Fra = ["plus", "objets", "éthérolyser"]
    };

    public static readonly LocalizedStrings StellarMissionGoldCountReset = new()
    {
        Jpn = ["aクラス未満のミッションを開始した為", "ゴールドカウントがリセットされました"],
        Eng = ["mission", "below", "class", "gold", "count", "reset"],
        Deu = ["mission", "goldzähler", "zurückgesetzt"],
        Fra = ["démarré", "mission", "inférieure"]
    };

    public static readonly LocalizedStrings StellarMissionTimeRemaining = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["minute", "remaining", "complete", "mission"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarGpRecoverySelf = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["you", "recover", "gp"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarGpRecoveryOther = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["recovers", "gp"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };

    public static readonly LocalizedStrings StellarGpRecovered = new()
    {
        Jpn = ["コスモミッションで使用したgp", "を回復しました"],
        Eng = ["recovered", "gp", "consumed", "stellar"],
        Deu = ["stellarmission", "verbraucht", "regeneriert"],
        Fra = ["dépensés", "cosmique", "récupérés"]
    };

    public static readonly LocalizedStrings CordialRecastReset = new()
    {
        Jpn = ["コーディアル類のリキャストタイマーをリセットしました"],
        Eng = ["recast", "timer", "cordials", "reset"],
        Deu = ["reaktivierungs", "kräutertränke", "zurückgesetzt"],
        Fra = ["recharge", "breuvages", "réinitialisé"]
    };

    public static readonly LocalizedStrings ReconnaissanceDroneLocatedArtifact = new()
    {
        Jpn = ["探索ドローンが", "惑星の遺物を発見した"],
        Eng = ["reconnaissance", "drone", "located", "artifact"],
        Deu = ["kundschafterdrohne", "artefakt", "entdeckt"],
        Fra = ["drone", "repéré", "vestige"]
    };

    public static readonly LocalizedStrings ArtifactAppraisalComplete = new()
    {
        Jpn = ["惑星の遺物", "の解析が完了した"],
        Eng = ["artifact", "appraisal", "complete"],
        Deu = ["artefaktanalyse", "abgeschlossen"],
        Fra = ["analyse", "vestige", "terminée"]
    };

    public static readonly LocalizedStrings AetherialReductionSands = new()
    {
        Jpn = ["手に入れ"],
        Eng = ["obtained"],
        Deu = ["erhalten"],
        Fra = ["obtenez"]
    };
    public static readonly LocalizedStrings AetherialReductionSuccess = new()
    {
        Jpn = ["精選"],
        Eng = ["successfully", "reduce"],
        Deu = ["raffiniert"],
        Fra = ["éthérolysez"]
    };
    public static readonly LocalizedStrings AetherialReductionDoubleBonus = new()
    {
        Jpn = ["ダブルボーナスが発生した"],
        Eng = ["receive", "double", "bonus"],
        Deu = ["doppelbonus"],
        Fra = ["bénéficiez", "double", "bonus"]
    };

    public static readonly LocalizedStrings CollectabilityLocationBonus = new()
    {
        Jpn = ["採集場所の特質が", "収集品の収集価値上昇量に影響を及ぼした"],
        Eng = ["location", "collectability", "increase"],
        Deu = ["sammelstelle", "beeinflusst", "sammlerwerts"],
        Fra = ["propriétés", "augmentation", "collection"]
    };
    public static readonly LocalizedStrings BrazenWoodsman = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["brazen", "woodsman", "collectability"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings MeticulousWoodsman = new()
    {
        Jpn = ["NeedsLocalization"],
        Eng = ["meticulous", "woodsman", "collectability"],
        Deu = ["NeedsLocalization"],
        Fra = ["NeedsLocalization"]
    };
    public static readonly LocalizedStrings AetherialReductionIntegrity = new()
    {
        Jpn = ["耐久", "減少"],
        Eng = ["integrity", "not", "reduced", "revisit", "gathering point"],
        Deu = ["belastbarkeit"],
        Fra = ["diminué"]
    };
}
