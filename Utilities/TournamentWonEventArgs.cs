using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003B RID: 59
	public class TournamentWonEventArgs : EventArgs
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00004422 File Offset: 0x00002622
		public TournamentWonEventArgs(Hero hero)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00004432 File Offset: 0x00002632
		// (set) Token: 0x06000121 RID: 289 RVA: 0x0000443A File Offset: 0x0000263A
		public Hero Hero { get; set; } = hero;
	}
}
