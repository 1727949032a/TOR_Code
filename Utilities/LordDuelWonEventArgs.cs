using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003D RID: 61
	public class LordDuelWonEventArgs : EventArgs
	{
		// Token: 0x06000127 RID: 295 RVA: 0x0000447C File Offset: 0x0000267C
		public LordDuelWonEventArgs(Hero hero, Hero opponent)
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00004493 File Offset: 0x00002693
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000449B File Offset: 0x0000269B
		public Hero Hero { get; set; } = hero;

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000044A4 File Offset: 0x000026A4
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000044AC File Offset: 0x000026AC
		public Hero Opponent { get; set; } = opponent;
	}
}
