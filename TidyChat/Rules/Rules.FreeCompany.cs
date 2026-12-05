namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] FreeCompanyRules =
    [
        new()
        {
            Name = "ShowUserLogins",
            Channel = ChatType.FreeCompanyLoginLogout,
            Setting = c => c.ShowUserLogins,
            LogMessageIds = [3085]
        },
        new()
        {
            Name = "ShowUserLogouts",
            Channel = ChatType.FreeCompanyLoginLogout,
            Setting = c => c.ShowUserLogouts,
            LogMessageIds = [3086],
            StringChecks = [ChatStrings.UserLoggedOut],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPartyMemberOffline",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyMemberOffline,
            LogMessageIds = [84],
            StringChecks = [ChatStrings.UserLogout],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowExploratoryVoyage",
            Channel = ChatType.System,
            Setting = c => c.ShowExploratoryVoyage,
            LogMessageIds = [4163]
        },
        new()
        {
            Name = "ShowSubaquaticVoyageEmbarked",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubaquaticVoyageEmbarked,
            LogMessageIds = [6057],
            StringChecks = [ChatStrings.SubaquaticVoyageEmbarked],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSubaquaticVoyageFinalized",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubaquaticVoyageFinalized,
            LogMessageIds = [6059],
            StringChecks = [ChatStrings.SubaquaticVoyageFinalized],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSubaquaticVoyageOtherFinalized",
            Channel = ChatType.FreeCompanyAnnouncement,
            Setting = FilterMasterAccessors.SubaquaticVoyageOtherFinalized,
            LogMessageIds = [6060],
            StringChecks = [ChatStrings.SubaquaticVoyageFinalized],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSubaquaticVoyageReturned",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubaquaticVoyageReturned,
            LogMessageIds = [6061]
        },
        new()
        {
            Name = "ShowSubmarinePartRepaired",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubmarinePartRepaired,
            NeedsWords = true,
            LogMessageIds = [4168],
            When = m => GameItems.SubmarineParts.Contains(m.Item),
            StringChecks = [ChatStrings.SubmarinePartRepaired],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSubmarineAttainsRank",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubmarineAttainsRank,
            LogMessageIds = [6062],
            StringChecks = [ChatStrings.SubmarineAttainsRank],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowSubmarineRetrievalLevelsIncreased",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubmarineRetrievalLevelsIncreased,
            NeedsWords = true,
            LogMessageIds = [6092],
            When = m => m.Values.Count > 1 && m.Values[1] == 1,
            StringChecks = [ChatStrings.SubmarineRetrievalLevelsIncreased],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFreeCompanyMessageBook",
            Channel = ChatType.System,
            Setting = c => c.ShowFreeCompanyMessageBook,
            LogMessageIds = [3087, 6065, 3127]
        },
        new()
        {
            Name = "ShowFreeCompanyMessageBook",
            Channel = ChatType.FreeCompanyAnnouncement,
            Setting = c => c.ShowFreeCompanyMessageBook,
            LogMessageIds = [3127],
            Numbers = [3127],
            StringChecks = [ChatStrings.CompanyActionExpired],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowFreeCompanyMessageBook",
            Channel = ChatType.System,
            Setting = c => c.ShowFreeCompanyMessageBook,
            StringChecks = [ChatStrings.CompanyActionExpired],
            Pattern = PatternKind.StringMatch
        }
    ];
}
