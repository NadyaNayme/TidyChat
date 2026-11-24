using TidyStrings = TidyChat.Utility.InternalStrings;

namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private static void DelayedInstanceDtrBarUpdate(Configuration configuration) =>
        _ = Framework.RunOnTick(() => InstanceDtrBarUpdate(configuration), TimeSpan.FromSeconds(1));

    public static void InstanceDtrBarUpdate(Configuration configuration)
    {
        DtrEntry ??= DtrBar.Get(TidyStrings.PluginName);
        DtrEntry.Tooltip = "TidyChat";

        if (!configuration.InstanceInDtrBar)
        {
            DtrEntry.Shown = false;
            DtrEntry.Text = string.Empty;
            return;
        }
        try
        {
            var instance = ClientState.Instance;
            DtrEntry.Text = instance >= 1
                ? $"{L10N.GetTidy(TidyStrings.InstanceWord)} {Better.InstanceIcon(instance)}"
                : string.Empty;
            DtrEntry.Shown = instance >= 1;
        }
        catch (Exception ex)
        {
            Log.Error("Error: Failed to update Instance for DtrBarEntry - " + ex);
        }
    }
}
