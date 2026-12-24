using Lumina.Excel.Sheets;
using System.Text.RegularExpressions;
namespace TidyChat.Data;

public sealed record TomestoneInfo(uint RowId, string Name, uint ItemId = 0);

internal static partial class GameItems
{
    public const uint WolfMarks = 25;
    public const uint AlliedSeals = 27;
    public const uint CenturioSeals = 10307;
    public const uint Venture = 21072;
    public const uint Nuts = 26533;

    public static readonly uint[] OccultCrescentCurrencies =
    [
        45043, // Enlightenment Silver Piece
        45044, // Enlightenment Gold Piece
        51975, // Enlightenment Silver Obol
        51976 // Enlightenment Gold Obol
    ];

    private static Dictionary<uint, int> s_itemPosition = [];

    public static IReadOnlySet<uint> AetheryteTickets { get; private set; } = new HashSet<uint>();
    public static IReadOnlySet<uint> Materials { get; private set; } = new HashSet<uint>();
    public static IReadOnlySet<uint> SubmarineParts { get; private set; } = new HashSet<uint>();

    // English sheets: the values sit at the same position in every language
    public static void Load(IEnumerable<LogMessage> englishMessages, IEnumerable<Item> englishItems)
    {
        s_itemPosition = englishMessages
            .Select(row => (row.RowId, Match: ItemMacro().Match(row.Text.ToMacroString())))
            .Where(row => row.Match.Success)
            .ToDictionary(row => row.RowId, row => int.Parse(row.Match.Groups["position"].Value, CultureInfo.InvariantCulture) - 1);

        HashSet<uint> tickets = [], materials = [], parts = [];
        foreach (var item in englishItems)
        {
            var name = item.Name.ExtractText();
            if (name.EndsWith("Aetheryte Ticket", StringComparison.Ordinal))
            {
                tickets.Add(item.RowId);
            }
            else if (name.EndsWith("Materials", StringComparison.Ordinal))
            {
                materials.Add(item.RowId);
            }
            if (item.ItemUICategory.RowId is >= 101 and <= 104)
            {
                parts.Add(item.RowId);
            }
        }
        (AetheryteTickets, Materials, SubmarineParts) = (tickets, materials, parts);
    }

    public static uint ItemIn(uint logMessageId, IReadOnlyList<int> values) =>
        s_itemPosition.TryGetValue(logMessageId, out var position) && position < values.Count && values[position] > 0
            ? BaseItem((uint)values[position])
            : 0;

    // high quality adds 1,000,000 and collectables add 500,000; key items start at 2,000,000
    private static uint BaseItem(uint value) => value switch
    {
        >= 2_000_000 => value,
        >= 1_000_000 => value - 1_000_000,
        >= 500_000 => value - 500_000,
        _ => value
    };

    [GeneratedRegex(@"\(Item,(?:\d+,)?lnum(?<position>\d+)", RegexOptions.None, 1000)]
    private static partial Regex ItemMacro();
}
