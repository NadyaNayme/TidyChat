using ChatTwo.Code;
using Dalamud.Game.Text;
using NUnit.Framework;
using TidyChat.Pipeline;
using TidyChat.Settings;
namespace TidyChat.Tests;

[TestFixture]
public class SharedNumberTests
{
    private static VerdictAction Decide(uint id, XivChatRelationKind source, ChatType channel, Configuration configuration) =>
        NumberDecider.Decide(new GameMessage(id, [18, 26, 0], source, XivChatRelationKind.None), channel, configuration).Action;

    [TestCase(XivChatRelationKind.LocalPlayer, VerdictAction.Allow)]
    [TestCase(XivChatRelationKind.OtherPlayer, VerdictAction.Block)]
    [TestCase(XivChatRelationKind.PartyMember, VerdictAction.Block)]
    public void Level_up_line_follows_who_levelled(XivChatRelationKind source, VerdictAction expected)
    {
        var configuration = new Configuration { ShowLevelUps = true, ShowOtherLevelUps = false };

        Assert.That(Decide(590, source, ChatType.Progress, configuration), Is.EqualTo(expected));
    }

    [Test]
    public void Other_level_ups_show_when_ticked()
    {
        var configuration = new Configuration { ShowLevelUps = false, ShowOtherLevelUps = true };

        Assert.Multiple(() =>
        {
            Assert.That(Decide(590, XivChatRelationKind.OtherPlayer, ChatType.Progress, configuration), Is.EqualTo(VerdictAction.Allow));
            Assert.That(Decide(590, XivChatRelationKind.LocalPlayer, ChatType.Progress, configuration), Is.EqualTo(VerdictAction.Block));
        });
    }

    [TestCase(97u)]
    [TestCase(98u)]
    public void Both_online_status_lines_follow_the_option(uint id)
    {
        Assert.Multiple(() =>
        {
            Assert.That(Decide(id, XivChatRelationKind.None, ChatType.System, new Configuration { ShowOnlineStatus = false }),
                Is.EqualTo(VerdictAction.Block));
            Assert.That(Decide(id, XivChatRelationKind.None, ChatType.System, new Configuration { ShowOnlineStatus = true }),
                Is.EqualTo(VerdictAction.Allow));
        });
    }

    [TestCase("ShowDutyFinder", 982u, ChatType.System)]
    [TestCase("ShowDutyFinder", 883u, ChatType.Error)]
    [TestCase("ShowVendorPurchaseMessages", 735u, ChatType.System)]
    [TestCase("ShowAllOtherCrafting", 1151u, ChatType.Crafting)]
    [TestCase("ShowCraftingSynthesisComplete", 1159u, ChatType.Crafting)]
    [TestCase("ShowTrialMessages", 5903u, ChatType.Crafting)]
    [TestCase("ShowActiveHelpEntry", 1287u, ChatType.System)]
    [TestCase("ShowDutyEndedMessage", 1533u, ChatType.System)]
    [TestCase("ShowAetherialReductionSands", 3554u, ChatType.System)]
    [TestCase("ShowCompletedVenture", 4459u, ChatType.System)]
    [TestCase("ShowPvpZoneAnnouncements", 11307u, ChatType.System)]
    [TestCase("ShowCosmicExplorationMessages", 10791u, ChatType.System)]
    [TestCase("ShowStellarMissionMessages", 10890u, ChatType.System)]
    [TestCase("ShowPartyCountdown", 5262u, ChatType.System)]
    [TestCase("ShowQuestProgress", 1362u, ChatType.System)]
    [TestCase("ShowLevequestObjectives", 3963u, ChatType.System)]
    [TestCase("ShowSubmarineAttainsRank", 4164u, ChatType.System)]
    [TestCase("ShowTryOnGlamourPreview", 5787u, ChatType.System)]
    [TestCase("ShowGearsetEquipped", 7980u, ChatType.System)]
    [TestCase("ShowGearsetGlamourRestoreFailed", 1910u, ChatType.System)]
    [TestCase("ShowGearItemsRepaired", 10109u, ChatType.System)]
    [TestCase("ShowPortraitMessages", 5876u, ChatType.System)]
    [TestCase("ShowMarketBoardSellingStatus", 498u, ChatType.System)]
    [TestCase("ShowMarketItemSold", 745u, ChatType.RetainerSale)]
    [TestCase("ShowAbilityUnlock", 5211u, ChatType.Progress)]
    [TestCase("ShowSpideySenses", 2603u, ChatType.System)]
    [TestCase("ShowTransference", 2751u, ChatType.System)]
    [TestCase("ShowDiscoverAccursedHoard", 7275u, ChatType.System)]
    [TestCase("ShowSenseAccursedHoard", 7288u, ChatType.System)]
    [TestCase("ShowHostilePresence", 1553u, ChatType.BattleSystem)]
    [TestCase("ShowDiscoveredFishingHole", 1115u, ChatType.Gathering)]
    [TestCase("ShowGatheringSenses", 9540u, ChatType.GatheringSystem)]
    [TestCase("ShowMeasuringIlms", 3576u, ChatType.Gathering)]
    [TestCase("ShowGatheringStartEnd", 3571u, ChatType.Gathering)]
    [TestCase("ShowGatheringAttempts", 3587u, ChatType.GatheringSystem)]
    [TestCase("ShowLoseBait", 3582u, ChatType.Gathering)]
    [TestCase("ShowPartyDisband", 7448u, ChatType.System)]
    [TestCase("ShowPartyDissolved", 7468u, ChatType.System)]
    [TestCase("ShowInviteeJoins", 7455u, ChatType.System)]
    [TestCase("ShowSecondChanceAward", 7978u, ChatType.System)]
    [TestCase("ShowMarketBoardSellingStatus", 740u, ChatType.System)]
    [TestCase("ShowRetainerGearMessages", 4343u, ChatType.System)]
    [TestCase("ShowRetainerGearMessages", 4419u, ChatType.System)]
    [TestCase("ShowLevequestObjectives", 1357u, ChatType.System)]
    [TestCase("ShowAbilityUnlock", 553u, ChatType.Progress)]
    [TestCase("ShowPomanderEffects", 7231u, ChatType.System)]
    public void Other_numbers_of_the_same_message_follow_its_option(string rule, uint id, ChatType channel) =>
        Assert.That(NumberDecider.Decide(new GameMessage(id, [], XivChatRelationKind.None, XivChatRelationKind.None), channel, new Configuration()).Rule,
            Does.StartWith(rule));

    [Test]
    public void Second_level_sync_briefing_hides_like_the_first() =>
        Assert.That(Decide(11374, XivChatRelationKind.None, ChatType.System, new Configuration { BetterDutyCommenceMessage = true }),
            Is.EqualTo(Decide(9602, XivChatRelationKind.None, ChatType.System, new Configuration { BetterDutyCommenceMessage = true }))
                .And.EqualTo(VerdictAction.Block));
}
