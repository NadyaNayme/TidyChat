namespace TidyChat.Utility;

// the corpus replay swaps this for capture time so pauses and expiry windows behave as recorded
internal static class Clock
{
    internal static Func<long> NowMs { get; set; } = static () => Environment.TickCount64;
}
