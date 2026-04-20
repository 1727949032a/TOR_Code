using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000096 RID: 150
	public class TORSettlementMilitiaModel : DefaultSettlementMilitiaModel
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x00021710 File Offset: 0x0001F910
		public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber explainedNumber = base.CalculateMilitiaChange(settlement, includeDescriptions);
			bool isCastle = settlement.IsCastle;
			if (isCastle)
			{
				bool flag = settlement.IsBloodKeep() && settlement.Owner.IsVampire() && !settlement.IsUnderSiege;
				if (flag)
				{
					bool flag2 = settlement.Militia < 2000f;
					if (flag2)
					{
						explainedNumber.LimitMin(10f);
					}
					return explainedNumber;
				}
				bool flag3 = settlement.StringId == "castle_BK2";
				if (flag3)
				{
					bool flag4 = settlement.Militia < 2000f;
					if (flag4)
					{
						explainedNumber.LimitMin(10f);
					}
				}
				string stringId = settlement.OwnerClan.Culture.StringId;
				string text = stringId;
				if (!(text == "khuzait"))
				{
					if (!(text == "empire"))
					{
						explainedNumber.Add(1f, new TextObject("Bonus", null), null);
					}
					else
					{
						explainedNumber.Add(1f, new TextObject("Bonus", null), null);
					}
				}
				else
				{
					explainedNumber.Add(2f, new TextObject("Bonus", null), null);
				}
			}
			else
			{
				bool isTown = settlement.IsTown;
				if (isTown)
				{
					string stringId2 = settlement.OwnerClan.Culture.StringId;
					string text2 = stringId2;
					if (!(text2 == "khuzait"))
					{
						if (!(text2 == "empire"))
						{
							explainedNumber.Add(2f, new TextObject("Bonus", null), null);
						}
						else
						{
							explainedNumber.Add(3f, new TextObject("Bonus", null), null);
						}
					}
					else
					{
						explainedNumber.Add(4f, new TextObject("Bonus", null), null);
					}
				}
			}
			bool flag5 = settlement.OwnerClan != null && settlement.OwnerClan.Leader != null;
			if (flag5)
			{
				PerkHelper.AddPerkBonusForCharacter(TORPerks.Faith.DivineMission, settlement.OwnerClan.Leader.CharacterObject, false, ref explainedNumber, false);
			}
			bool flag6 = settlement.Culture.StringId == "sturgia" && settlement.IsDwarfKarak();
			if (flag6)
			{
				bool flag7 = Hero.MainHero.HasAttribute("DwarfWarriorIII");
				if (flag7)
				{
					explainedNumber.Add(4f, new TextObject("Warriors Guild", null), null);
				}
				else
				{
					bool flag8 = Hero.MainHero.HasAttribute("DwarfWarriorII");
					if (flag8)
					{
						explainedNumber.Add(2f, new TextObject("Warriors Guild", null), null);
					}
				}
			}
			return explainedNumber;
		}
	}
}
