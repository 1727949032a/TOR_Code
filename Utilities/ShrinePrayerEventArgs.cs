using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.Utilities
{
	// Token: 0x0200003E RID: 62
	public class ShrinePrayerEventArgs : EventArgs
	{
		// Token: 0x0600012C RID: 300 RVA: 0x000044B5 File Offset: 0x000026B5
		public ShrinePrayerEventArgs(Hero hero, ReligionObject religion, Settlement shrine)
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000044D3 File Offset: 0x000026D3
		// (set) Token: 0x0600012E RID: 302 RVA: 0x000044DB File Offset: 0x000026DB
		public Hero Hero { get; set; } = hero;

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000044E4 File Offset: 0x000026E4
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000044EC File Offset: 0x000026EC
		public ReligionObject Religion { get; set; } = religion;

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000044F5 File Offset: 0x000026F5
		// (set) Token: 0x06000132 RID: 306 RVA: 0x000044FD File Offset: 0x000026FD
		public Settlement Shrine { get; set; } = shrine;
	}
}
