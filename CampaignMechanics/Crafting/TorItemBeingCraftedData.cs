using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TOR_Core.Items;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000228 RID: 552
	public class TorItemBeingCraftedData
	{
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000AB580 File Offset: 0x000A9780
		// (set) Token: 0x060012D8 RID: 4824 RVA: 0x000AB588 File Offset: 0x000A9788
		public EquipmentElement EquipmentElement { get; set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x000AB591 File Offset: 0x000A9791
		// (set) Token: 0x060012DA RID: 4826 RVA: 0x000AB599 File Offset: 0x000A9799
		public List<ItemTrait> ItemTraits { get; set; }
	}
}
