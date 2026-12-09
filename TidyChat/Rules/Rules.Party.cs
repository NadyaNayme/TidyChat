namespace TidyChat;

public static partial class Rules
{
    private static readonly LocalizedFilterRule[] PartyRulesIntro =
    [
        new()
        {
            Name = "ShowCommendations",
            Channel = ChatType.System,
            Setting = c => c.ShowCommendations,
            LogMessageIds = [926],
        },
        new()
        {
            Name = "ShowInstancedAreaMessages",
            Channel = ChatType.System,
            Setting = FilterMasterAccessors.InstancedAreaMessages,
            LogMessageIds = [1350],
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
        },
        new()
        {
            Name = "ShowInviteeJoins",
            Channel = ChatType.System,
            Setting = c => c.ShowInviteeJoins,
            LogMessageIds = [60, 7446, 7455, 7456, 7465],
        },
        new()
        {
            Name = "ShowLeftParty",
            Channel = ChatType.System,
            Setting = c => c.ShowLeftParty,
            LogMessageIds = [4, 69],
        },
        new()
        {
            Name = "ShowPartyDisband",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDisband,
            LogMessageIds = [73, 7448, 7469],
        },
        new()
        {
            Name = "ShowPartyDissolved",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDissolved,
            LogMessageIds = [72, 7468],
        },
        new()
        {
            Name = "ShowPartyDissolved",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyDissolved,
            LogMessageIds = [7447],
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [3],
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [1885],
        },
        new()
        {
            Name = "ShowInvitedBy",
            Channel = ChatType.System,
            Setting = c => c.ShowInvitedBy,
            LogMessageIds = [1895],
        },
        new()
        {
            Name = "ShowJoinParty",
            Channel = ChatType.System,
            Setting = c => c.ShowJoinParty,
            LogMessageIds = [61],
        },
        new()
        {
            Name = "ShowJoinParty",
            Channel = ChatType.System,
            Setting = c => c.ShowJoinParty,
            LogMessageIds = [7444],
        }
    ];

    private static readonly LocalizedFilterRule[] PartyCountdownRules =
    [
        new()
        {
            Name = "ShowPartyCountdown",
            Channel = ChatType.System,
            Setting = c => c.ShowPartyCountdown,
            LogMessageIds = [5255, 5256, 5260, 5261, 5264, 5262, 5263],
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
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3790],
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3791],
        },
        new()
        {
            Name = "ShowReadyCheckMessages",
            Channel = ChatType.System,
            Setting = c => c.ShowReadyCheckMessages,
            LogMessageIds = [3794],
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
        }
    ];
}
