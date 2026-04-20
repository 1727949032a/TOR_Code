using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001CB RID: 459
	public abstract class TORBaseSettlementMenuLogic
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x00084E02 File Offset: 0x00083002
		public TORBaseSettlementMenuLogic(CampaignGameStarter campaignGameStarter)
		{
			this.AddSettlementMenu(campaignGameStarter);
		}

		// Token: 0x06000E38 RID: 3640
		protected abstract void AddSettlementMenu(CampaignGameStarter campaignGameStarter);

		// Token: 0x04000909 RID: 2313
		protected CampaignTime _startWaitTime;

		// Token: 0x0400090A RID: 2314
		protected int numberOfTroopsFromInteraction;
	}
}
