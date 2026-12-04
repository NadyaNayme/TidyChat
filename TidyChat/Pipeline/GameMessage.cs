namespace TidyChat.Pipeline;

internal readonly record struct GameMessage(
    uint Id,
    IReadOnlyList<int> Values,
    XivChatRelationKind Source,
    XivChatRelationKind Target)
{
    public uint Item { get; } = GameItems.ItemIn(Id, Values);

    // your own lines sometimes carry no source at all
    public bool ByOther => Source is XivChatRelationKind.PartyMember or XivChatRelationKind.AllianceMember
        or XivChatRelationKind.OtherPlayer;
}
