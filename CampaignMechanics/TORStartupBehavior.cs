using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TOR_Core.CampaignMechanics.Diplomacy;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001AD RID: 429
	public class TORStartupBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x00077F5C File Offset: 0x0007615C
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.SpawnAiHeroParties));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00077FB4 File Offset: 0x000761B4
		private void SpawnAiHeroParties(CampaignGameStarter starter, int i)
		{
			bool flag = i != 90;
			if (!flag)
			{
				object obj = Activator.CreateInstance(typeof(HeroSpawnCampaignBehavior));
				MethodInfo methodInfo = AccessTools.Method(typeof(HeroSpawnCampaignBehavior), "ConsiderSpawningLordParties", null, null);
				foreach (Clan clan in Campaign.Current.Clans)
				{
					methodInfo.Invoke(obj, new object[] { clan, true });
				}
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0007805C File Offset: 0x0007625C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0007805F File Offset: 0x0007625F
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.SetupInitialAlliances();
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0007806C File Offset: 0x0007626C
		private void SetupInitialAlliances()
		{
			Kingdom kingdom = Kingdom.All.Find((Kingdom m) => m.StringId == "moot");
			Kingdom kingdom2 = Kingdom.All.Find((Kingdom s) => s.StringId == "stirland");
			bool flag = kingdom != null && kingdom2 != null;
			if (flag)
			{
				kingdom.SetAlliance(kingdom2);
				TORKingdomDecisionsCampaignBehavior.UpdateWarPeaceForAlliance(kingdom2);
				kingdom2.SetAllyTriggered(false);
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000780F5 File Offset: 0x000762F5
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			TORTradeItemPriceFactorModel.ApplyTradePenaltyReductionDescriptionOverride();
			TORPartySizeModel.RecalculateMainPartySize();
			TORPartyWageModel.ClearCharacterWageCache();
		}
	}
}
