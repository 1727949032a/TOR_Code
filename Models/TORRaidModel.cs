using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000093 RID: 147
	public class TORRaidModel : DefaultRaidModel
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x000211A4 File Offset: 0x0001F3A4
		public override ExplainedNumber CalculateHitDamage(MapEventSide attackerSide, float settlementHitPoints)
		{
			ExplainedNumber explainedNumber = base.CalculateHitDamage(attackerSide, settlementHitPoints);
			bool flag = attackerSide.IsMainPartyAmongParties();
			if (flag)
			{
				bool flag2 = MobileParty.MainParty.LeaderHero.HasAnyCareer();
				if (flag2)
				{
					List<string> allCareerChoices = MobileParty.MainParty.LeaderHero.GetAllCareerChoices();
					bool isNightTime = CampaignTime.Now.IsNightTime;
					bool flag3 = allCareerChoices.Contains("NightRiderPassive3") && isNightTime;
					if (flag3)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("NightRiderPassive3");
						bool flag4 = choice != null;
						if (flag4)
						{
							explainedNumber.AddFactor(choice.GetPassiveValue(), null);
						}
					}
					bool flag5 = allCareerChoices.Contains("RobberKnightPassive4");
					if (flag5)
					{
						CareerChoiceObject choice2 = TORCareerChoices.GetChoice("RobberKnightPassive4");
						bool flag6 = choice2 != null;
						if (flag6)
						{
							explainedNumber.AddFactor(-choice2.GetPassiveValue(), null);
						}
						Hero.MainHero.AddCustomResource("DarkEnergy", explainedNumber.ResultNumber * 250f);
					}
				}
			}
			return explainedNumber;
		}
	}
}
