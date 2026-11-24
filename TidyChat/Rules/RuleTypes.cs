using TidyChat.Localization.Data;
namespace TidyChat;

public enum PatternKind
{
    None,
    StringMatch,
    RegexMatch
}

public enum RuleKind
{
    Show,
    Hide
}

public enum ObtainMarker
{
    None,
    Item,
    Gil,
    Mgp,
    Seal,
    Tribal,
    Materials,
    Elemental,
    Clusters,
    OtherPlayer
}

public class LocalizedFilterRule
{
    public required string Name { get; set; }
    public required string SettingsTab { get; set; }
    public ChatType Channel { get; set; }
    public IList<LocalizedRegex>? RegexChecks { get; set; }
    public IList<LocalizedStrings>? StringChecks { get; set; }
    public PatternKind Pattern { get; set; } = PatternKind.None;
    public required Func<Configuration, bool> Setting { get; init; }
    public RuleKind Kind { get; init; }
    public uint[]? LogMessageIds { get; set; }

    public bool PreferLogMessageCatalog { get; set; }

    // hide in chat only, no PreventOriginal, so other plugins (and SFX) still see the event
    public bool SoftHideLogMessage { get; set; }

    public ObtainMarker ObtainMarker { get; init; }

    public uint? ObtainMarkerItemId { get; set; }

    public bool ExcludePlayerObtain { get; set; }

    public bool ObtainMarkerRequireSharedTemplate { get; set; } = true;

    public bool IsHide => Kind is RuleKind.Hide;

    public bool ShouldBlock(Configuration config) => IsHide ? Setting(config) : !Setting(config);
}
