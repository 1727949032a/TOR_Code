using System;
using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000227 RID: 551
	public class TorItemDuplicationData
	{
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000AB533 File Offset: 0x000A9733
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x000AB53B File Offset: 0x000A973B
		[SaveableProperty(1)]
		public string OriginalItemStringId { get; set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x000AB544 File Offset: 0x000A9744
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x000AB54C File Offset: 0x000A974C
		[SaveableProperty(2)]
		public string NewItemName { get; set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000AB555 File Offset: 0x000A9755
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x000AB55D File Offset: 0x000A975D
		[SaveableProperty(3)]
		public List<string> ItemTraits { get; set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000AB566 File Offset: 0x000A9766
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x000AB56E File Offset: 0x000A976E
		[SaveableProperty(4)]
		public bool IsPlayerCrafted { get; set; }
	}
}
