namespace TidyChat.Utility;

internal static class Clock
{
    internal static Func<long> NowMs { get; set; } = static () => Environment.TickCount64;
}
