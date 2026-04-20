using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace TOR_Core.Models
{
	// Token: 0x02000088 RID: 136
	public class TORMarriageModel : DefaultMarriageModel
	{
		// Token: 0x060003CE RID: 974 RVA: 0x0001DC08 File Offset: 0x0001BE08
		public override bool IsCoupleSuitableForMarriage(Hero firstHero, Hero secondHero)
		{
			return false;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001DC1C File Offset: 0x0001BE1C
		public override bool IsSuitableForMarriage(Hero maidenOrSuitor)
		{
			return false;
		}
	}
}
