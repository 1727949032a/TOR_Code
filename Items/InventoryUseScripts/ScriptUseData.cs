using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E7 RID: 231
	public class ScriptUseData
	{
		// Token: 0x04000292 RID: 658
		[SaveableField(1)]
		public string heroId;

		// Token: 0x04000293 RID: 659
		[SaveableField(2)]
		public string itemId;

		// Token: 0x04000294 RID: 660
		[SaveableField(3)]
		public CampaignTime timeLastUsed;

		// Token: 0x04000295 RID: 661
		[SaveableField(4)]
		public int usages;
	}
}
