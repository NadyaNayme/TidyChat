namespace TidyChat.Utility;

// replaced in tests, to replay recorded chat at its own pace
internal static class Clock
{
    internal static Func<long> NowMs { get; set; } = static () => Environment.TickCount64;
}
