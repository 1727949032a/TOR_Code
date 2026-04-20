using System;
using TaleWorlds.CampaignSystem.Settlements;

namespace TOR_Core.Utilities
{
	// Token: 0x02000037 RID: 55
	public class ChaosUprisingStartedEventArgs : EventArgs
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00004350 File Offset: 0x00002550
		public ChaosUprisingStartedEventArgs(Settlement settlement)
		{
			this.Settlement = settlement;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00004362 File Offset: 0x00002562
		// (set) Token: 0x0600010F RID: 271 RVA: 0x0000436A File Offset: 0x0000256A
		public Settlement Settlement { get; set; }
	}
}
