namespace TidyChat.Pipeline;

internal readonly record struct GameMessage(
    uint Id,
    IReadOnlyList<int> Values,
    XivChatRelationKind Source,
    XivChatRelationKind Target,
    string Actor = "",
    string Action = "")
{
    public uint Item { get; } = GameItems.ItemIn(Id, Values);

    public bool ByEnemy => Source is XivChatRelationKind.EngagedEnemy or XivChatRelationKind.UnengagedEnemy;

    // your own lines sometimes carry no source at all
    public bool ByOther => Source is XivChatRelationKind.PartyMember or XivChatRelationKind.AllianceMember
        or XivChatRelationKind.OtherPlayer;
}
