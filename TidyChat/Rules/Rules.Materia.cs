namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] MateriaCraftChannelRules =
    [
        new()
        {
            Name = "ShowAttachedMateria",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowAttachedMateria,
            LogMessageIds = [1201],
        },
        new()
        {
            Name = "ShowOvermeldFailure",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowOvermeldFailure,
            LogMessageIds = [1202],
        },
        new()
        {
            Name = "ShowMateriaExtract",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowMateriaExtract,
            LogMessageIds = [1200],
        }
    ];

    private static readonly LocalizedFilterRule[] MateriaSystemChannelRules =
    [
        new()
        {
            Name = "ShowMateriaRetrieved",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaRetrieved,
            LogMessageIds = [1953, 1954]
        },
        new()
        {
            Name = "ShowMateriaRetrieved",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaRetrieved,
            LogMessageIds = [1953],
        },
        new()
        {
            Name = "ShowMateriaRetrieved",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaRetrieved,
            LogMessageIds = [1954],
        },
        new()
        {
            Name = "ShowMateriaShatters",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaShatters,
            LogMessageIds = [1955]
        },
    ];
}
