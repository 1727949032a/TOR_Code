using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000095 RID: 149
	public class TORSettlementLoyaltyModel : DefaultSettlementLoyaltyModel
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x00021528 File Offset: 0x0001F728
		public override ExplainedNumber CalculateLoyaltyChange(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber = base.CalculateLoyaltyChange(town, includeDescriptions);
			TORSettlementLoyaltyModel.GetTORSpecialSettlementLoyaltyChange(ref explainedNumber, town);
			return explainedNumber;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00021550 File Offset: 0x0001F750
		private static void GetTORSpecialSettlementLoyaltyChange(ref ExplainedNumber explainedNumber, Town town)
		{
			bool flag = town.Culture.StringId == "blooddragons";
			if (flag)
			{
				bool flag2 = town.Settlement.Owner.IsVampire();
				if (flag2)
				{
					explainedNumber.Add(5f, new TextObject("vampire effect", null), new TextObject("variable test", null));
				}
				else
				{
					explainedNumber.Add(-10f, new TextObject("not vampire", null), new TextObject("variable test", null));
				}
			}
			bool flag3 = Hero.MainHero.Culture.StringId == "sturgia";
			if (flag3)
			{
				bool flag4 = town.Settlement.IsDwarfKarak();
				if (flag4)
				{
					TextObject textObject = new TextObject("Brewers Guild", null);
					bool flag5 = Hero.MainHero.HasAttribute("DwarfBrewersIII");
					if (flag5)
					{
						explainedNumber.Add(2f, textObject, null);
					}
					else
					{
						bool flag6 = Hero.MainHero.HasAttribute("DwarfBrewersII");
						if (flag6)
						{
							explainedNumber.Add(1f, textObject, null);
						}
					}
				}
			}
			bool flag7 = Hero.MainHero.Culture.StringId == "aserai";
			if (flag7)
			{
				bool flag8 = town.Settlement.Owner == Hero.MainHero && town.Settlement.IsGreenskinCamp();
				if (flag8)
				{
					float num = (float)town.Settlement.Stash.FirstOrDefaultQ((ItemRosterElement x) => x.EquipmentElement.Item.StringId == "tor_gs_gold_pile").Amount;
					explainedNumber.Add(num / 500f, new TextObject("Shiny Pile", null), null);
				}
			}
		}
	}
}
