using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003F RID: 63
	public class ShrineLootedEventArgs : EventArgs
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00004506 File Offset: 0x00002706
		public ShrineLootedEventArgs(Hero hero, ReligionObject religion, Settlement shrine)
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004524 File Offset: 0x00002724
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000452C File Offset: 0x0000272C
		public Hero Hero { get; set; } = hero;

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00004535 File Offset: 0x00002735
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000453D File Offset: 0x0000273D
		public ReligionObject Religion { get; set; } = religion;

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00004546 File Offset: 0x00002746
		// (set) Token: 0x06000139 RID: 313 RVA: 0x0000454E File Offset: 0x0000274E
		public Settlement Shrine { get; set; } = shrine;
	}
}
