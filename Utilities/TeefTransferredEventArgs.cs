using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003C RID: 60
	public class TeefTransferredEventArgs : EventArgs
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00004443 File Offset: 0x00002643
		public TeefTransferredEventArgs(Hero hero, int amount)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000445A File Offset: 0x0000265A
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00004462 File Offset: 0x00002662
		public Hero Hero { get; set; } = hero;

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000446B File Offset: 0x0000266B
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00004473 File Offset: 0x00002673
		public int Amount { get; set; } = amount;
	}
}
