namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] DesynthesisRules =
    [
        new()
        {
            Name = "ShowDesynthedItem",
            Channel = ChatType.System,
            Setting = c => c.ShowDesynthedItem,
            LogMessageIds = [4321],
        },
        new()
        {
            Name = "ShowDesynthesisObtains",
            Channel = ChatType.System,
            Setting = c => c.ShowDesynthesisObtains,
            LogMessageIds = [4322, 4323],
        }
    ];
}
