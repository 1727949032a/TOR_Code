using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000039 RID: 57
	public class EnchantmentLearnedEventArgs : EventArgs
	{
		// Token: 0x06000117 RID: 279 RVA: 0x000043C8 File Offset: 0x000025C8
		public EnchantmentLearnedEventArgs(Hero hero, string enchantmentTraitId)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000043DF File Offset: 0x000025DF
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000043E7 File Offset: 0x000025E7
		public Hero Hero { get; set; } = hero;

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000043F0 File Offset: 0x000025F0
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000043F8 File Offset: 0x000025F8
		public string EnchantmentTrait { get; set; } = enchantmentTraitId;
	}
}
