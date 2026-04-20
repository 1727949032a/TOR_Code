using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Encyclopedia;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D4 RID: 468
	public interface IPublicEncyclopediaPage
	{
		// Token: 0x06000EE5 RID: 3813
		IEnumerable<EncyclopediaFilterGroup> PublicInitializeFilterItems();

		// Token: 0x06000EE6 RID: 3814
		IEnumerable<EncyclopediaListItem> PublicInitializeListItems();

		// Token: 0x06000EE7 RID: 3815
		IEnumerable<EncyclopediaSortController> PublicInitializeSortControllers();
	}
}
