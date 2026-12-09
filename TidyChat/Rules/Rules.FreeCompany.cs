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
        },
        new()
        {
            Name = "ShowPartyMemberOffline",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyMemberOffline,
            LogMessageIds = [84],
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
        },
        new()
        {
            Name = "ShowSubaquaticVoyageFinalized",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubaquaticVoyageFinalized,
            LogMessageIds = [6059],
        },
        new()
        {
            Name = "ShowSubaquaticVoyageOtherFinalized",
            Channel = ChatType.FreeCompanyAnnouncement,
            Setting = FilterMasterAccessors.SubaquaticVoyageOtherFinalized,
            LogMessageIds = [6060],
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
            LogMessageIds = [4168],
            When = m => GameItems.SubmarineParts.Contains(m.Item),
        },
        new()
        {
            Name = "ShowSubmarineAttainsRank",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubmarineAttainsRank,
            LogMessageIds = [6062, 4164],
        },
        new()
        {
            Name = "ShowSubmarineRetrievalLevelsIncreased",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.SubmarineRetrievalLevelsIncreased,
            LogMessageIds = [6092],
            When = m => m.Values.Count > 1 && m.Values[1] == 1,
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
