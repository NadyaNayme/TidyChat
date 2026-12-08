namespace TidyChat;

public static partial class Rules
{
    private static readonly List<LocalizedFilterRule> _rules;

    static Rules()
    {
        _rules = CreateRules();
        AllRules = [.. _rules];
    }

    public static LocalizedFilterRule[] AllRules { get; }

    private static List<LocalizedFilterRule> CreateRules()
    {
        var rules = new List<LocalizedFilterRule>(400);
        AddSystemRules(rules);
        rules.AddRange(DutyCommenceRules);
        rules.AddRange(ErrorMessageRules);
        rules.AddRange(EmotesRules);
        rules.AddRange(MateriaCraftChannelRules);
        rules.AddRange(CraftingMessageRules);
        rules.AddRange(MateriaSystemChannelRules);
        rules.AddRange(GatheringAetherialReductionRules);
        AddGatheringRules(rules);
        rules.AddRange(CosmicExplorationRules);
        rules.AddRange(FreeCompanyRules);
        rules.AddRange(OrchestrionRules);
        AddLootRules(rules);
        AddObtainRules(rules);
        rules.AddRange(GoldSaucerRules);
        rules.AddRange(ProgressRules);
        rules.AddRange(ExtraNumbers);
        rules.AddRange(NewOptions);
        return rules;
    }

    public static IEnumerable<uint> EnumerateReferencedLogMessageIds()
    {
        var seen = new HashSet<uint>();
        foreach (var rule in _rules)
        {
            if (rule.LogMessageIds is null)
            {
                continue;
            }
            foreach (var id in rule.LogMessageIds)
            {
                seen.Add(id);
            }
        }
        return seen;
    }
}
