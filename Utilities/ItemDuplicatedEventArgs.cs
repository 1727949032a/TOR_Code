using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TOR_Core.Utilities
{
	// Token: 0x02000038 RID: 56
	public class ItemDuplicatedEventArgs : EventArgs
	{
		// Token: 0x06000110 RID: 272 RVA: 0x00004373 File Offset: 0x00002573
		public ItemDuplicatedEventArgs(ItemObject newItem, ItemObject oldItem, List<string> traits)
		{
			this.NewItem = newItem;
			this.OldItem = oldItem;
			this.Traits = traits;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00004395 File Offset: 0x00002595
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000439D File Offset: 0x0000259D
		public ItemObject NewItem { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000043A6 File Offset: 0x000025A6
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000043AE File Offset: 0x000025AE
		public ItemObject OldItem { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000043B7 File Offset: 0x000025B7
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000043BF File Offset: 0x000025BF
		public List<string> Traits { get; set; }
	}
}
