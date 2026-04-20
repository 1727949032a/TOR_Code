using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000074 RID: 116
	internal class TORClanTierModel : DefaultClanTierModel
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000327 RID: 807 RVA: 0x000160B3 File Offset: 0x000142B3
		public override int MercenaryEligibleTier
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000160B8 File Offset: 0x000142B8
		public override int GetPartyLimitForTier(Clan clan, int clanTierToCheck)
		{
			return Clan.PlayerClan.Equals(clan) ? base.GetPartyLimitForTier(clan, clanTierToCheck) : 9999;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000160E8 File Offset: 0x000142E8
		public override int GetCompanionLimit(Clan clan)
		{
			int num = base.GetCompanionLimit(clan);
			bool flag = clan != Clan.PlayerClan;
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				bool flag2 = Hero.MainHero.HasAnyCareer();
				if (flag2)
				{
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.CompanionLimit, false, null);
					num += (int)explainedNumber.ResultNumber;
				}
				num2 = num;
			}
			return num2;
		}
	}
}
