using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TOR_Core.CampaignMechanics.RegimentsOfRenown
{
	// Token: 0x020001DA RID: 474
	public class RORCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F10 RID: 3856 RVA: 0x0008BE0F File Offset: 0x0008A00F
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0008BE42 File Offset: 0x0008A042
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0008BE45 File Offset: 0x0008A045
		private void SettlementEntered(MobileParty mobileParty, Settlement settlement, Hero leaderHero)
		{
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0008BE48 File Offset: 0x0008A048
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
