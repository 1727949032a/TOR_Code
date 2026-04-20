using System;
using TaleWorlds.CampaignSystem;
using TOR_Core.CampaignMechanics.Religion;

namespace TOR_Core.Utilities
{
	// Token: 0x02000036 RID: 54
	public class DevotionLevelChangedEventArgs : EventArgs
	{
		// Token: 0x06000104 RID: 260 RVA: 0x000042E1 File Offset: 0x000024E1
		public DevotionLevelChangedEventArgs(Hero hero, ReligionObject religion, DevotionLevel oldDevotionLevel, DevotionLevel newDevotionLevel)
		{
			this.Hero = hero;
			this.Religion = religion;
			this.OldDevotionLevel = oldDevotionLevel;
			this.NewDevotionLevel = newDevotionLevel;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000430C File Offset: 0x0000250C
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00004314 File Offset: 0x00002514
		public Hero Hero { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000431D File Offset: 0x0000251D
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00004325 File Offset: 0x00002525
		public ReligionObject Religion { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000432E File Offset: 0x0000252E
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00004336 File Offset: 0x00002536
		public DevotionLevel OldDevotionLevel { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000433F File Offset: 0x0000253F
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00004347 File Offset: 0x00002547
		public DevotionLevel NewDevotionLevel { get; set; }
	}
}
