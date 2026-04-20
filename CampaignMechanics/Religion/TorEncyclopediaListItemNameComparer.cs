using System;
using TaleWorlds.CampaignSystem.Encyclopedia;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D5 RID: 469
	public class TorEncyclopediaListItemNameComparer : EncyclopediaListItemComparerBase
	{
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0008B294 File Offset: 0x00089494
		public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
		{
			return base.ResolveEquality(x, y);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0008B2B0 File Offset: 0x000894B0
		public override string GetComparedValueText(EncyclopediaListItem item)
		{
			return "";
		}
	}
}
