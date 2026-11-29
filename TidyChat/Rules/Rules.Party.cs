namespace TidyChat;

public static partial class Rules
{
    // Rule groups below are interleaved into SystemRules (see Rules.System.cs) to preserve evaluation order.

    private static readonly LocalizedFilterRule[] PartyRulesIntro =
    [
        new()
        {
            Name = "ShowCommendations",
            Channel = ChatType.System,
            Setting = c => c.ShowCommendations,
            LogMessageIds = [926],
            StringChecks = [ChatStrings.PlayerCommendation],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInstancedAreaMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.InstancedAreaMessages,
            LogMessageIds = [1350],
            StringChecks = [ChatStrings.InstancedArea],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] PartySocialRules =
    [
        new()
        {
            Name = "ShowInviteSent",
            Channel = ChatType.System,
            Setting = c => c.ShowInviteSent,
            LogMessageIds = [1],
            StringChecks = [ChatStrings.InviteSent],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInviteeJoins",
            Channel = ChatType.System,
            Setting = c => c.ShowInviteeJoins,
            LogMessageIds = [60],
            StringChecks = [ChatStrings.InviteeJoins],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLeftParty",
            Channel = ChatType.System,
            Setting = c => c.ShowLeftParty,
            LogMessageIds = [4, 69],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowLeftParty",
            Channel = ChatType.System,
            Setting = c => c.ShowLeftParty,
            LogMessageIds = [4, 69],
            RegexChecks = [ChatStrings.LeftPartyRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPartyDisband",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDisband,
            LogMessageIds = [73],
            StringChecks = [ChatStrings.PartyDisband],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPartyDissolved",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDissolved,
            LogMessageIds = [72],
            StringChecks = [ChatStrings.PartyDissolved],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowPartyDissolved",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDissolved,
            LogMessageIds = [7447],
            StringChecks = [ChatStrings.PartyDissolved],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [3],
            StringChecks = [ChatStrings.InvitedBy],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [1885],
            StringChecks = [ChatStrings.FreeCompanyInviteReceived],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [1895],
            StringChecks = [ChatStrings.FreeCompanyInviteCanceled],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowJoinParty",
            Channel = ChatType.System,
            Setting = c => c.ShowJoinParty,
            LogMessageIds = [61],
            StringChecks = [ChatStrings.JoinParty],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowJoinParty",
            Channel = ChatType.System,
            Setting = c => c.ShowJoinParty,
            LogMessageIds = [7444],
            StringChecks = [ChatStrings.CrossWorldPartyFormed],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] PartyCountdownRules =
    [
        new()
        {
            Name = "ShowPartyCountdown",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyCountdown,
            LogMessageIds = [5255, 5256, 5260, 5261, 5264],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] PartyReadyCheckRules =
    [
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3790, 3791, 3794],
            Pattern = PatternKind.None,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3790],
            RegexChecks = [ChatStrings.ReadyCheckCommencedRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3791],
            RegexChecks = [ChatStrings.ReadyCheckInitiatedRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3794],
            RegexChecks = [ChatStrings.ReadyCheckCompleteRegex],
            Pattern = PatternKind.RegexMatch,
            PreferLogMessageCatalog = true
        }
    ];

    private static readonly LocalizedFilterRule[] PartyTeleportRules =
    [
        new()
        {
            Name = "ShowOfferedTeleport",
            Channel = ChatType.System,
            Setting = c => c.ShowOfferedTeleport,
            LogMessageIds = [440],
            StringChecks = [ChatStrings.OfferedTeleport],
            Pattern = PatternKind.StringMatch,
            PreferLogMessageCatalog = true
        }
    ];
}
