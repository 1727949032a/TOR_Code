using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E4 RID: 228
	public interface IInventoryUseScript
	{
		// Token: 0x060005DE RID: 1502
		void OnUse(MobileParty userParty, ItemObject item);

		// Token: 0x060005DF RID: 1503
		void OnHourlyTick(MobileParty party);

		// Token: 0x060005E0 RID: 1504
		void OnDailyTick(MobileParty party);
	}
}
