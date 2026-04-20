using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200009D RID: 157
	public class TORVillageProductionCalculatorModel : DefaultVillageProductionCalculatorModel
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x000231C0 File Offset: 0x000213C0
		public override ExplainedNumber CalculateDailyProductionAmount(Village village, ItemObject item)
		{
			ExplainedNumber explainedNumber = base.CalculateDailyProductionAmount(village, item);
			bool flag = village.Settlement.Culture.StringId == "sturgia";
			if (flag)
			{
				bool flag2 = item.ItemCategory == DefaultItemCategories.Iron || item.ItemCategory == DefaultItemCategories.Silver || item.ItemCategory == DefaultItemCategories.Salt;
				if (flag2)
				{
					float num = 1f;
					bool flag3 = Hero.MainHero.HasAttribute("DwarfMinersIII");
					if (flag3)
					{
						num = 1.25f;
					}
					else
					{
						bool flag4 = Hero.MainHero.HasAttribute("DwarfMinersII");
						if (flag4)
						{
							num = 1.1f;
						}
					}
					explainedNumber.AddFactor(num, new TextObject("Dwarf Mining Bonus", null));
				}
			}
			return explainedNumber;
		}
	}
}
