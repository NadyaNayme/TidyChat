namespace TidyChat.Pipeline;

internal sealed record RecentLine(GameMessage Game, ChatType Channel, string Sender, string Text, string Kind)
{
    public int Count { get; init; } = 1;
    public bool HiddenAsRepeat { get; set; }
}

internal sealed class RecentLines
{
    private const int MaxKinds = 50;

    private readonly List<RecentLine> _lines = [];

    public IReadOnlyList<RecentLine> Newest { get; private set; } = [];

    public void Add(GameMessage game, ChatType channel, string sender, string text)
    {
        if (LogMessageHelper.IsPlayerAuthoredChannel(channel) || string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        var options = NumberDecider.OptionNames(game, channel, text);
        if (options.Length == 0 && ChannelFilterPolicy.IsCombatLogChannel(channel))
        {
            return;
        }

        var kind = KindOf(game, channel, options);
        var previous = _lines.FindIndex(line => string.Equals(line.Kind, kind, StringComparison.Ordinal));
        var count = 1;
        if (previous >= 0)
        {
            count += _lines[previous].Count;
            _lines.RemoveAt(previous);
        }
        else if (_lines.Count == MaxKinds)
        {
            _lines.RemoveAt(MaxKinds - 1);
        }
        _lines.Insert(0, new(game, channel, sender, text.ReplaceLineEndings(" "), kind) { Count = count });
        Newest = [.. _lines];
    }

    public static string KindOf(GameMessage game, ChatType channel, string[] options)
    {
        var currency = NumberDecider.TomestoneIn(game, channel) ?? NumberDecider.TribalCurrencyIn(game, channel);
        return $"{game.Id}|{channel}|{currency?.ItemId}|{string.Join(',', options)}";
    }
}
