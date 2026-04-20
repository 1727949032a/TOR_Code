using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000032 RID: 50
	public class HeroExtendedInfoCreatedEventArgs : EventArgs
	{
		// Token: 0x060000EE RID: 238 RVA: 0x000041E4 File Offset: 0x000023E4
		public HeroExtendedInfoCreatedEventArgs(Hero hero)
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000041F4 File Offset: 0x000023F4
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000041FC File Offset: 0x000023FC
		public Hero Hero { get; private set; } = hero;
	}
}
