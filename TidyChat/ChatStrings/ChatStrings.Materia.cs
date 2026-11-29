using TidyChat.Localization.Data;
namespace TidyChat;

public static partial class ChatStrings
{
    public static readonly LocalizedStrings MateriaExtract = new()
    {
        Jpn = ["マテリア精製"],
        Eng = ["successfully", "extract"],
        Deu = ["extrahiert"],
        Fra = ["matérialisez"]
    };

    public static readonly LocalizedStrings MateriaAttach = new()
    {
        Jpn = ["装着"],
        Eng = ["successfully", "attach"],
        Deu = ["eingesetzt"],
        Fra = ["serti"]
    };

    public static readonly LocalizedStrings MateriaOvermeldFailure = new()
    {
        Jpn = ["装着", "失敗"],
        Eng = ["unable", "attach"],
        Deu = ["fehlgeschlagen"],
        Fra = ["échoué"]
    };

    public static readonly LocalizedStrings MateriaAttemptRemove = new()
    {
        Jpn = ["マテリア", "取り外し"],
        Eng = ["remove", "materia"],
        Deu = ["materia", "entfernt"],
        Fra = ["desserti", "matéria"]
    };

    public static readonly LocalizedStrings MateriaShatters = new()
    {
        Jpn = ["粉々"],
        Eng = ["shatters"],
        Deu = ["zerfällt"],
        Fra = ["désintégré"]
    };
}
