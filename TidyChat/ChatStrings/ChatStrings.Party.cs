using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings JoinParty = new()
    {
        Jpn = ["のパーティに参加しました"],
        Eng = ["you", "join"],
        Deu = ["der gruppe von", "beigetreten"],
        Fra = ["vous", "rejoignez", "l'équipe"]
    };
}
