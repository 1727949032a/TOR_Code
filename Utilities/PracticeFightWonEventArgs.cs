using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000040 RID: 64
	public class PracticeFightWonEventArgs : EventArgs
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00004557 File Offset: 0x00002757
		public PracticeFightWonEventArgs(Hero hero, int opponentsDefeated)
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000456E File Offset: 0x0000276E
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00004576 File Offset: 0x00002776
		public Hero Hero { get; set; } = hero;

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000457F File Offset: 0x0000277F
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00004587 File Offset: 0x00002787
		public int OpponentsDefeated { get; set; } = opponentsDefeated;
	}
}
