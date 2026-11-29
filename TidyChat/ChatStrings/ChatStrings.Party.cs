using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings InstancedArea = new()
    {
        Jpn = ["で現在のインスタンスを再確認できます。"],
        Eng = ["you", "are", "now", "in", "the", "instanced", "area"],
        Deu = ["instanziierten", "areal"],
        Fra = ["dans", "quelle", "instance", "vous", "trouvez"]
    };
    public static readonly LocalizedStrings PlayerCommendation = new()
    {
        Jpn = ["mip", "推薦を獲得しました"],
        Eng = ["you", "received", "a", "player", "commendation"],
        Deu = ["hast", "die", "auszeichnung"],
        Fra = ["équipiers", "vous", "honoré"]
    };
    public static readonly LocalizedStrings JoinParty = new()
    {
        Jpn = ["のパーティに参加しました"],
        Eng = ["you", "join"],
        Deu = ["der gruppe von", "beigetreten"],
        Fra = ["vous", "rejoignez", "l'équipe"]
    };
    public static readonly LocalizedStrings CrossWorldPartyFormed = new()
    {
        Jpn = ["クロスワールドパーティを作成しました", "クロスワールドパーティは通常パーティと異なるため", "パーティに対して影響するアクションの効果が得られなくなります"],
        Eng = ["cross-world", "party", "formed"],
        Deu = ["weltenübergreifende", "statuseffekte", "normalerweise"],
        Fra = ["certaines", "appliqueront", "équipiers"]
    };
    public static readonly LocalizedStrings InviteSent = new()
    {
        Jpn = ["誘い"],
        Eng = ["invite"],
        Deu = ["eingeladen"],
        Fra = ["invitez"]
    };
    public static readonly LocalizedStrings InvitedBy = new()
    {
        Jpn = ["誘われ"],
        Eng = ["invites", "party"],
        Deu = ["eingeladen"],
        Fra = ["invite"]
    };
    public static readonly LocalizedStrings InviteeJoins = new()
    {
        Jpn = ["参加"],
        Eng = ["join", "party"],
        Deu = ["beigetreten"],
        Fra = ["rejoint", "équipe"]
    };
    public static readonly LocalizedStrings PartyDisband = new()
    {
        Jpn = ["解散"],
        Eng = ["disbanded"],
        Deu = ["aufgelöst"],
        Fra = ["dissoute"]
    };
    public static readonly LocalizedStrings PartyDissolved = new()
    {
        Jpn = ["解散"],
        Eng = ["dissolve", "party"],
        Deu = ["aufgelöst"],
        Fra = ["dissoute"]
    };
    public static readonly LocalizedStrings OfferedTeleport = new()
    {
        Jpn = ["テレポ"],
        Eng = ["teleport"],
        Deu = ["teleport"],
        Fra = ["téléporter"]
    };
}
