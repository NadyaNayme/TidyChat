using Dalamud.Game.Text.SeStringHandling.Payloads;
namespace TidyChat;

internal static class MarketBoardSaleHelper
{
    public static SeString? RewriteSale(SeString message, Configuration configuration, int gil)
    {
        var link = message.Payloads.SkipWhile(payload => payload is not ItemPayload).ToList();
        var end = link.IndexOf(RawPayload.LinkTerminator);
        if (end < 0)
        {
            return null;
        }

        var builder = new SeStringBuilder();
        if (configuration.IncludeChatTag)
        {
            BetterStrings.AddTidyChatTag(builder);
        }
        foreach (var payload in link.Take(end + 1))
        {
            builder.Add(payload);
        }
        return builder.AddText(string.Format(CultureInfo.CurrentCulture, L10N.GetTidy(InternalStrings.SoldForFormat),
            gil.ToString("N0", CultureInfo.CurrentCulture))).BuiltString;
    }
}
