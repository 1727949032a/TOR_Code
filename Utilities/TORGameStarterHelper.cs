using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.CampaignBehaviors;
using SandBox.Issues;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Issues;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004B RID: 75
	public static class TORGameStarterHelper
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00007C5C File Offset: 0x00005E5C
		public static void CleanCampaignStarter(CampaignGameStarter starter)
		{
			starter.RemoveBehaviors<BackstoryCampaignBehavior>();
			starter.RemoveBehaviors<InitialChildGenerationCampaignBehavior>();
			starter.RemoveBehaviors<PartyUpgraderCampaignBehavior>();
			starter.RemoveBehaviors<RetirementCampaignBehavior>();
			starter.RemoveBehaviors<DynamicBodyCampaignBehavior>();
			starter.RemoveBehaviors<FactionDiscontinuationCampaignBehavior>();
			starter.RemoveBehaviors<KingdomDecisionProposalBehavior>();
			starter.RemoveBehaviors<RebellionsCampaignBehavior>();
			starter.RemoveBehaviors<IncidentsCampaignBehaviour>();
			starter.RemoveBehaviors<SallyOutsCampaignBehavior>();
			starter.RemoveBehaviors<CompanionsCampaignBehavior>();
			List<CampaignBehaviorBase> list = starter.CampaignBehaviors.Where((CampaignBehaviorBase x) => x.GetType().FullName.Contains("Issue")).ToList<CampaignBehaviorBase>();
			foreach (CampaignBehaviorBase campaignBehaviorBase in list)
			{
				starter.RemoveBehavior<CampaignBehaviorBase>(campaignBehaviorBase);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00007D30 File Offset: 0x00005F30
		public static void AddVerifiedIssueBehaviors(CampaignGameStarter starter)
		{
			starter.AddBehavior(new IssuesCampaignBehavior());
			starter.AddBehavior(new ArmyNeedsSuppliesIssueBehavior());
			starter.AddBehavior(new ArtisanCantSellProductsAtAFairPriceIssueBehavior());
			starter.AddBehavior(new ArtisanOverpricedGoodsIssueBehavior());
			starter.AddBehavior(new BettingFraudIssueBehavior());
			starter.AddBehavior(new ExtortionByDesertersIssueBehavior());
			starter.AddBehavior(new FamilyFeudIssueBehavior());
			starter.AddBehavior(new GangLeaderNeedsToOffloadStolenGoodsIssueBehavior());
			starter.AddBehavior(new HeadmanNeedsGrainIssueBehavior());
			starter.AddBehavior(new HeadmanNeedsToDeliverAHerdIssueBehavior());
			starter.AddBehavior(new HeadmanVillageNeedsDraughtAnimalsIssueBehavior());
			starter.AddBehavior(new LandLordTheArtOfTheTradeIssueBehavior());
			starter.AddBehavior(new LordNeedsHorsesIssueBehavior());
			starter.AddBehavior(new LordsNeedsTutorIssueBehavior());
			starter.AddBehavior(new LordWantsRivalCapturedIssueBehavior());
			starter.AddBehavior(new NearbyBanditBaseIssueBehavior());
			starter.AddBehavior(new NotableWantsDaughterFoundIssueBehavior());
			starter.AddBehavior(new ProdigalSonIssueBehavior());
			starter.AddBehavior(new RaidAnEnemyTerritoryIssueBehavior());
			starter.AddBehavior(new RivalGangMovingInIssueBehavior());
			starter.AddBehavior(new ScoutEnemyGarrisonsIssueBehavior());
			starter.AddBehavior(new TheConquestOfSettlementIssueBehavior());
			starter.AddBehavior(new VillageNeedsToolsIssueBehavior());
		}
	}
}
