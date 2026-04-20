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
	// Token: 0x02000094 RID: 148
	public class TORSettlementFoodModel : DefaultSettlementFoodModel
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x000212AC File Offset: 0x0001F4AC
		public override ExplainedNumber CalculateTownFoodStocksChange(Town town, bool includeMarketStocks = true, bool includeDescriptions = false)
		{
			base.CalculateTownFoodStocksChange(town, includeMarketStocks, includeDescriptions);
			ExplainedNumber explainedNumber = base.CalculateTownFoodStocksChange(town, includeMarketStocks, includeDescriptions);
			bool flag = town.StringId == "town_comp_LL1";
			if (flag)
			{
				explainedNumber.Add(40f, new TextObject("Elven Metropolis", null), null);
			}
			bool flag2 = town.OwnerClan.IsCastleFaction() && town.IsCastle && !town.IsUnderSiege;
			if (flag2)
			{
				bool flag3 = explainedNumber.ResultNumber < 100f;
				if (flag3)
				{
					explainedNumber.LimitMin(0f);
					explainedNumber.Add(100f, null, null);
				}
			}
			bool flag4 = town.Settlement.IsDwarfKarak();
			if (flag4)
			{
				explainedNumber.Add(75f, new TextObject("Dwarf Karak", null), null);
				bool flag5 = Hero.MainHero.Culture.StringId == "sturgia";
				if (flag5)
				{
					bool flag6 = Hero.MainHero.HasAttribute("DwarfBrewersIII");
					if (flag6)
					{
						explainedNumber.Add(25f, new TextObject("Brewers Guild", null), null);
					}
					else
					{
						bool flag7 = Hero.MainHero.HasAttribute("DwarfBrewersII");
						if (flag7)
						{
							explainedNumber.Add(15f, new TextObject("Brewers Guild", null), null);
						}
						else
						{
							bool flag8 = Hero.MainHero.HasAttribute("DwarfBrewersI");
							if (flag8)
							{
								explainedNumber.Add(10f, new TextObject("Brewers Guild", null), null);
							}
						}
					}
				}
			}
			bool flag9 = town.Settlement.Owner == Hero.MainHero && town.Settlement.IsGreenskinCamp();
			if (flag9)
			{
				int amount = town.Settlement.Stash.FirstOrDefaultQ((ItemRosterElement x) => x.EquipmentElement.Item.StringId == "tor_gs_gold_pile").Amount;
				explainedNumber.Add((float)(amount / 20), new TextObject("Shiny Pile", null), null);
			}
			Clan ownerClan = town.Settlement.OwnerClan;
			string text;
			if (ownerClan == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = ownerClan.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			bool flag10 = text == "aserai" && town.Settlement.IsGreenskinCamp();
			if (flag10)
			{
				explainedNumber.Add(60f, new TextObject("Squigherds", null), null);
			}
			return explainedNumber;
		}
	}
}
