using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003A RID: 58
	public class BrawlWonEventArgs : EventArgs
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00004401 File Offset: 0x00002601
		public BrawlWonEventArgs(Hero hero)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00004411 File Offset: 0x00002611
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00004419 File Offset: 0x00002619
		public Hero Hero { get; set; } = hero;
	}
}
