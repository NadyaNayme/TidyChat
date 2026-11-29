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
            StringChecks = [ChatStrings.MateriaAttach],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowOvermeldFailure",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowOvermeldFailure,
            LogMessageIds = [1202],
            StringChecks = [ChatStrings.MateriaOvermeldFailure],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMateriaExtract",
            Channel = ChatType.Crafting,
            Setting = c => c.ShowMateriaExtract,
            LogMessageIds = [1200],
            StringChecks = [ChatStrings.MateriaExtract],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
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
            StringChecks = [ChatStrings.MateriaAttemptRemove],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMateriaRetrieved",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaRetrieved,
            LogMessageIds = [1954],
            RegexChecks = [ChatStrings.MateriaRetrievedRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowMateriaShatters",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaShatters,
            LogMessageIds = [1955]
        },
        new()
        {
            Name = "ShowMateriaShatters",
            Channel = ChatType.System,
            Setting = c => c.ShowMateriaShatters,
            LogMessageIds = [1955],
            StringChecks = [ChatStrings.MateriaShatters],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
