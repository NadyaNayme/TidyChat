using Lumina.Excel.Sheets;
using System.Threading;
using TidyStrings = TidyChat.Utility.InternalStrings;

namespace TidyChat;

public sealed partial class TidyChatPlugin
{
    private void OnLogin()
    {
        L10N.Language = ClientState.ClientLanguage;
        ReloadGameDataCaches(validateRuleIds: false);
        _commendationBaselineSynced = false;
        if (Configuration.BetterCommendationMessage)
        {
            _commendationBaselineSynced = TrySyncCommendationBaseline();
        }
        _lastTerritoryExclusiveType = TryGetTerritoryExclusiveType(ClientState.TerritoryType);
        if (Configuration.InstanceInDtrBar)
        {
            InstanceDtrBarUpdate(Configuration);
        }
        _setPlayerNameRetries = 0;
        _chat._serverAnnouncementLoginGraceEnd = DateTime.UtcNow.AddSeconds(ServerAnnouncementLoginGraceSeconds);
        SetPlayerName();
    }

    private void OnLogout(int add, int remove)
    {
        FlushBlockedMessageCount(persist: true);
        ResetCommendationTracking();
        _commendationBaselineSynced = false;
        _lastTerritoryExclusiveType = 0;
    }

    private void OnTerritoryChanged(uint e)
    {
        EnemyCastLogHelper.Clear();
        TreasureDungeonHelper.Reset();
        FlushBlockedMessageCount(persist: false);
        var previousExclusiveType = _lastTerritoryExclusiveType;
        var newExclusiveType = TryGetTerritoryExclusiveType(e);
        _lastTerritoryExclusiveType = newExclusiveType;

        if (Configuration.BetterCommendationMessage)
        {
            var leftDuty = previousExclusiveType == 2 && newExclusiveType != 2;
            BetterCommendationsUpdate(printMessage: leftDuty && _commendationBaselineSynced);
        }
        if (Configuration.InstanceInDtrBar)
        {
            DelayedInstanceDtrBarUpdate(Configuration);
        }
        if (Configuration.IncludeDutyNameInComms)
        {
            try
            {
                var territory =
                    DataManager.GetExcelSheet<TerritoryType>().GetRow(e);
                var exclusiveType = territory.ExclusiveType;
                var isPvp = territory.IsPvpZone;

                var placeName = $"{territory.PlaceName.Value.Name}";
                var dutyName = $"{territory.ContentFinderCondition.Value.Name}";

                TidyStrings.LastDuty = exclusiveType switch
                {
                    2 when dutyName.Length >= 1 => dutyName,
                    2 when dutyName.Length == 0 && placeName.Length > 0 => placeName,
                    2 when dutyName.Length == 0 && isPvp => L10N.GetTidy(TidyStrings.PvPDuty),
                    _ => TidyStrings.LastDuty
                };
            }
            catch (KeyNotFoundException)
            {
                Log.Warning(
                    "Something somehow somewhere went wrong but we don't want to crash on territory change");
            }
        }
    }
    private void SetPlayerName()
    {
        try
        {
            if (PlayerState is { IsLoaded: true, CharacterName: { Length: > 0 } name })
            {
                if (!string.Equals(Configuration.PlayerName, name, StringComparison.Ordinal))
                {
                    Configuration.PlayerName = name;
                    Log.Information($"Player name saved as {name}");
                    Configuration.Save();
                }
                _setPlayerNameRetries = 0;
                return;
            }
        }
        catch (Exception ex)
        {
            Log.Warning("Failed to read the player's name: " + ex);
        }

        if (_setPlayerNameRetries++ >= MaxSetPlayerNameRetries)
        {
            Log.Error($"Failed to capture player's name after {MaxSetPlayerNameRetries} retries. Giving up until next login.");
            return;
        }

        _ = Framework.RunOnTick(SetPlayerName, TimeSpan.FromSeconds(SetPlayerNameRetrySeconds));
    }

    private void FlushBlockedMessageCount(bool persist)
    {
        Configuration.TtlMessagesBlocked += (ulong)Interlocked.Exchange(ref _chat._sessionBlockedMessages, 0);
        if (persist)
        {
            Configuration.FlushToDisk();
        }
    }

    private bool TrySyncCommendationBaseline()
    {
        try
        {
            if (!PlayerState.IsLoaded)
            {
                return false;
            }

            TidyStrings.CommendationsEarned = PlayerState.PlayerCommendations;
            TidyStrings.LastCommendations = TidyStrings.CommendationsEarned;
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to sync commendation baseline");
            return false;
        }
    }

    private static void ResetCommendationTracking()
    {
        TidyStrings.LastDuty = "";
        TidyStrings.CommendationsEarned = 0;
        TidyStrings.LastCommendations = 0;
    }

    private byte TryGetTerritoryExclusiveType(uint territoryTypeId)
    {
        try
        {
            return DataManager.GetExcelSheet<TerritoryType>().GetRow(territoryTypeId).ExclusiveType;
        }
        catch
        {
            return 0;
        }
    }

    private void BetterCommendationsUpdate(bool printMessage = true)
    {
        try
        {
            if (!PlayerState.IsLoaded)
            {
                Log.Error("Player data was not loaded; commendations not updated");
                return;
            }

            TidyStrings.CommendationsEarned = PlayerState.PlayerCommendations;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to improve Commendations message");
        }

        var commendationChange = TidyStrings.CommendationsEarned - TidyStrings.LastCommendations;
        TidyStrings.LastCommendations = TidyStrings.CommendationsEarned;

        if (printMessage && commendationChange is >= 1 and <= 7)
        {
            var commendations = commendationChange == 1
                ? UiLanguage.GameText(nameof(Languages.BetterStrings_CommendationSingular))
                : UiLanguage.GameText(nameof(Languages.BetterStrings_CommendationsPlural));

            var dutyName =
                $"{(Configuration.IncludeDutyNameInComms && TidyStrings.LastDuty.Length > 0 ? " " + UiLanguage.GameText(nameof(Languages.BetterStrings_CommendationsFromCompletingDuty)) + " " + TidyStrings.LastDuty + "." : ".")}";

            var summaryText = string.Format(
                CultureInfo.CurrentCulture,
                UiLanguage.GameText(nameof(Languages.BetterStrings_ReceivedCommendationsMessages)),
                commendationChange.ToString(CultureInfo.CurrentCulture),
                commendations,
                dutyName);

            SeString output;
            if (Configuration.EnableDebugMode)
            {
                SeStringBuilder debugBuilder = new();
                Better.AddTidyChatTag(debugBuilder);
                if (Configuration.DebugIncludeChannel)
                {
                    Better.AddChannelTag(debugBuilder, ChatType.System);
                }
                Better.AddAllowedTag(debugBuilder);
                Better.AddRuleTag(debugBuilder, ["BetterCommendationMessage"]);
                debugBuilder.AddText(summaryText);
                output = debugBuilder.BuiltString;
            }
            else
            {
                SeStringBuilder stringBuilder = new();
                if (Configuration.IncludeChatTag)
                {
                    Better.AddTidyChatTag(stringBuilder);
                }
                stringBuilder.AddText(summaryText);
                output = stringBuilder.BuiltString;
            }

            ChatGui.Print(output);
        }
    }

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
