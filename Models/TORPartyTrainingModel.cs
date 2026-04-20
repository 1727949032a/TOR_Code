using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200008E RID: 142
	public class TORPartyTrainingModel : DefaultPartyTrainingModel
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0001FF60 File Offset: 0x0001E160
		public override ExplainedNumber GetEffectiveDailyExperience(MobileParty mobileParty, TroopRosterElement troop)
		{
			ExplainedNumber explainedNumber = default(ExplainedNumber);
			bool isHero = troop.Character.IsHero;
			ExplainedNumber explainedNumber2;
			if (isHero)
			{
				explainedNumber2 = explainedNumber;
			}
			else
			{
				explainedNumber = base.GetEffectiveDailyExperience(mobileParty, troop);
				bool flag = !mobileParty.IsLordParty;
				if (flag)
				{
					explainedNumber2 = explainedNumber;
				}
				else
				{
					bool flag2 = mobileParty != MobileParty.MainParty;
					if (flag2)
					{
						explainedNumber.Add((float)troop.Character.Tier * 10f, null, null);
					}
					bool flag3 = mobileParty.HasPerk(TORPerks.GunPowder.FiringDrills, true) && troop.Character.Equipment.HasWeaponOfClass(WeaponClass.Cartridge);
					if (flag3)
					{
						explainedNumber.Add(TORPerks.GunPowder.FiringDrills.SecondaryBonus, null, null);
					}
					bool flag4 = mobileParty.HasPerk(TORPerks.Faith.Blessed, true) && troop.Character.IsReligiousUnit() && mobileParty.HasAnyActiveBlessing();
					if (flag4)
					{
						explainedNumber.Add(TORPerks.Faith.Blessed.SecondaryBonus, null, null);
					}
					explainedNumber2 = explainedNumber;
				}
			}
			return explainedNumber2;
		}
	}
}
