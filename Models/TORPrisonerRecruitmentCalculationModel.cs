using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace TOR_Core.Models
{
	// Token: 0x02000092 RID: 146
	public class TORPrisonerRecruitmentCalculationModel : DefaultPrisonerRecruitmentCalculationModel
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x0002105C File Offset: 0x0001F25C
		public override bool IsPrisonerRecruitable(PartyBase party, CharacterObject prisoner, out int conformityNeeded)
		{
			bool flag = party.Culture != prisoner.Culture;
			bool flag2;
			if (flag)
			{
				conformityNeeded = 0;
				flag2 = false;
			}
			else
			{
				bool flag3 = !party.MobileParty.IsMainParty;
				if (flag3)
				{
					PartyWageModel partyWageModel = Campaign.Current.Models.PartyWageModel;
					bool flag4 = partyWageModel.GetCharacterWage(prisoner) == 0;
					if (flag4)
					{
						conformityNeeded = 0;
						return false;
					}
				}
				flag2 = base.IsPrisonerRecruitable(party, prisoner, out conformityNeeded);
			}
			return flag2;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000210D0 File Offset: 0x0001F2D0
		public override ExplainedNumber GetConformityChangePerHour(PartyBase party, CharacterObject prisoner)
		{
			bool flag = party.Culture != prisoner.Culture;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = default(ExplainedNumber);
			}
			else
			{
				bool flag2 = !party.MobileParty.IsMainParty;
				if (flag2)
				{
					PartyWageModel partyWageModel = Campaign.Current.Models.PartyWageModel;
					bool flag3 = partyWageModel.GetCharacterWage(prisoner) == 0;
					if (flag3)
					{
						return default(ExplainedNumber);
					}
				}
				explainedNumber = base.GetConformityChangePerHour(party, prisoner);
			}
			return explainedNumber;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00021150 File Offset: 0x0001F350
		public override int GetPrisonerRecruitmentMoraleEffect(PartyBase party, CharacterObject character, int num)
		{
			int num2 = 0;
			Hero leaderHero = party.LeaderHero;
			bool flag = ((leaderHero != null) ? leaderHero.Culture.StringId : null) == "aserai";
			int num3;
			if (flag)
			{
				num3 = num2;
			}
			else
			{
				num2 = base.GetPrisonerRecruitmentMoraleEffect(party, character, num);
				num3 = num2;
			}
			return num3;
		}
	}
}
