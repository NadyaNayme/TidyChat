using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings GoldSaucerTakeUpTool = new()
    {
        Jpn = ["かまえ"],
        Eng = ["you", "take", "up"],
        Deu = ["aus"],
        Fra = ["apprêtez"]
    };

    public static readonly LocalizedStrings GoldSaucerSenseNothing = new()
    {
        Jpn = ["感じなかった"],
        Eng = ["sense", "nothing"],
        Deu = ["nichts"],
        Fra = ["raté"]
    };

    public static readonly LocalizedStrings GoldSaucerSenseClose = new()
    {
        Jpn = ["感じた"],
        Eng = ["sense", "something", "close"],
        Deu = ["richtigen", "spur"],
        Fra = ["bon", "coup"]
    };

    public static readonly LocalizedStrings GoldSaucerSenseVeryClose = new()
    {
        Jpn = ["かなり"],
        Eng = ["sense", "something", "very", "close"],
        Deu = ["ganz", "nah"],
        Fra = ["très", "bon"]
    };

    public static readonly LocalizedStrings GoldSaucerRightOnTop = new()
    {
        Jpn = ["確実"],
        Eng = ["right", "top"],
        Deu = ["richtige", "stelle"],
        Fra = ["excellent"]
    };
}
