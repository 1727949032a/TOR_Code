using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.RaidingParties
{
	// Token: 0x020001E4 RID: 484
	public class RaidingPartyCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F59 RID: 3929 RVA: 0x0008DB20 File Offset: 0x0008BD20
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.HourlyPartyTick));
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0008DB54 File Offset: 0x0008BD54
		private void HourlyPartyTick(MobileParty party, PartyThinkParams thinkParams)
		{
			bool flag = party.IsRaidingParty();
			if (flag)
			{
				IRaidingParty raidingParty = (IRaidingParty)party.PartyComponent;
				raidingParty.HourlyTickAI(thinkParams);
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0008DB84 File Offset: 0x0008BD84
		private void DailyTickSettlement(Settlement settlement)
		{
			BaseRaiderSpawnerComponent baseRaiderSpawnerComponent = settlement.SettlementComponent as BaseRaiderSpawnerComponent;
			bool flag = baseRaiderSpawnerComponent != null;
			if (flag)
			{
				bool flag2 = baseRaiderSpawnerComponent.RaidingPartyCount >= 5 || !baseRaiderSpawnerComponent.IsActive;
				if (!flag2)
				{
					bool flag3 = baseRaiderSpawnerComponent is TrollCaveComponent && MBRandom.RandomFloat >= 0.1f;
					if (!flag3)
					{
						MobileParty mobileParty;
						baseRaiderSpawnerComponent.SpawnNewParty(out mobileParty, null);
					}
				}
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0008DBED File Offset: 0x0008BDED
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
