using System.Threading;
namespace TidyChat.Utility;

internal enum EnemyCastLogAction
{
    None,
    RecordReadies,
    SuppressUses
}

internal static class EnemyCastLogHelper
{
    private const int PendingCastWindowMs = 20_000;

    private static readonly Lock Sync = new();
    private static readonly Dictionary<string, PendingCast> PendingByActor = new(StringComparer.OrdinalIgnoreCase);

    internal static void Clear()
    {
        lock (Sync)
        {
            PendingByActor.Clear();
        }
    }

    internal static EnemyCastLogAction Handle(GameMessage message, bool hideInstantUses)
    {
        if (!message.ByEnemy)
        {
            return EnemyCastLogAction.None;
        }
        if (message.Id == 501)
        {
            RememberReadies(message.Actor, message.Action);
            return EnemyCastLogAction.RecordReadies;
        }
        if (message.Id == 533 && (ShouldSuppressUses(message.Actor, message.Action) || hideInstantUses))
        {
            return EnemyCastLogAction.SuppressUses;
        }
        PruneExpired();
        return EnemyCastLogAction.None;
    }

    private static bool ShouldSuppressUses(string actor, string ability)
    {
        var actorKey = NormalizeActor(actor);
        var abilityKey = NormalizeAbility(ability);
        if (actorKey.Length == 0 || abilityKey.Length == 0)
        {
            return false;
        }

        lock (Sync)
        {
            if (!PendingByActor.TryGetValue(actorKey, out var pending))
            {
                return false;
            }

            if (!string.Equals(pending.NormalizedAbility, abilityKey, StringComparison.Ordinal))
            {
                return false;
            }

            return Clock.NowMs() - pending.RecordedAtMs <= PendingCastWindowMs;
        }
    }

    private static void RememberReadies(string actor, string ability)
    {
        var actorKey = NormalizeActor(actor);
        var abilityKey = NormalizeAbility(ability);
        if (actorKey.Length == 0 || abilityKey.Length == 0)
        {
            return;
        }

        lock (Sync)
        {
            PendingByActor[actorKey] = new(abilityKey, Clock.NowMs());
        }
    }

    private static void PruneExpired()
    {
        var now = Clock.NowMs();
        lock (Sync)
        {
            foreach (var actor in PendingByActor.Keys.ToArray())
            {
                if (now - PendingByActor[actor].RecordedAtMs > PendingCastWindowMs)
                {
                    PendingByActor.Remove(actor);
                }
            }
        }
    }

    private static string NormalizeActor(string actor) => actor.Trim().ToLower(CultureInfo.CurrentCulture);

    internal static string NormalizeAbility(string ability)
    {
        var trimmed = ability.Trim();
        var multiplierIndex = trimmed.LastIndexOf(" (", StringComparison.Ordinal);
        if (multiplierIndex > 0 && trimmed.EndsWith(')'))
        {
            trimmed = trimmed[..multiplierIndex];
        }

        return trimmed.Trim().TrimEnd('.').ToLower(CultureInfo.CurrentCulture);
    }

    private readonly record struct PendingCast(string NormalizedAbility, long RecordedAtMs);
}
