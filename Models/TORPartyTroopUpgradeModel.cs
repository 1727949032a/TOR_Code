using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200008F RID: 143
	public class TORPartyTroopUpgradeModel : DefaultPartyTroopUpgradeModel
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x00020068 File Offset: 0x0001E268
		public override ExplainedNumber GetGoldCostForUpgrade(PartyBase party, CharacterObject characterObject, CharacterObject upgradeTarget)
		{
			bool flag = characterObject.IsUndead();
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = new ExplainedNumber(0f, false, null);
			}
			else
			{
				ExplainedNumber goldCostForUpgrade = base.GetGoldCostForUpgrade(party, characterObject, upgradeTarget);
				bool flag2 = party.LeaderHero != null && party.LeaderHero == Hero.MainHero;
				if (flag2)
				{
					CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref goldCostForUpgrade, PassiveEffectType.TroopUpgradeCost, true, characterObject);
				}
				bool flag3 = characterObject.Culture.StringId == "sturgia";
				if (flag3)
				{
					bool flag4 = party == PartyBase.MainParty;
					if (flag4)
					{
						bool flag5 = characterObject.HasAttribute("DwarfGun") || upgradeTarget.HasAttribute("DwarfGun");
						if (flag5)
						{
							bool flag6 = Hero.MainHero.HasAttribute("DwarfEngineersII");
							if (flag6)
							{
								goldCostForUpgrade.AddFactor(-0.25f, null);
							}
							else
							{
								bool flag7 = Hero.MainHero.HasAttribute("DwarfEngineersI");
								if (flag7)
								{
									goldCostForUpgrade.AddFactor(-0.15f, null);
								}
							}
						}
						bool flag8 = characterObject.HasAttribute("DwarfWarrior");
						if (flag8)
						{
							bool flag9 = Hero.MainHero.HasAttribute("DwarfWarriorIII");
							if (flag9)
							{
								goldCostForUpgrade.AddFactor(-0.3f, null);
							}
							else
							{
								bool flag10 = Hero.MainHero.HasAttribute("DwarfWarriorII");
								if (flag10)
								{
									goldCostForUpgrade.AddFactor(-0.2f, null);
								}
								else
								{
									bool flag11 = Hero.MainHero.HasAttribute("DwarfWarriorI");
									if (flag11)
									{
										goldCostForUpgrade.AddFactor(-0.1f, null);
									}
								}
							}
						}
						bool flag12 = characterObject.HasAttribute("Ironbreaker");
						if (flag12)
						{
							goldCostForUpgrade.AddFactor(3f, null);
							bool flag13 = Hero.MainHero.HasAttribute("RuneSmithIII");
							if (flag13)
							{
								goldCostForUpgrade.AddFactor(-0.2f, null);
							}
							else
							{
								bool flag14 = Hero.MainHero.HasAttribute("RuneSmithII");
								if (flag14)
								{
									goldCostForUpgrade.AddFactor(-0.1f, null);
								}
							}
						}
					}
				}
				explainedNumber = goldCostForUpgrade;
			}
			return explainedNumber;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00020268 File Offset: 0x0001E468
		public override bool CanPartyUpgradeTroopToTarget(PartyBase upgradingParty, CharacterObject upgradeableCharacter, CharacterObject upgradeTarget)
		{
			bool flag = base.CanPartyUpgradeTroopToTarget(upgradingParty, upgradeableCharacter, upgradeTarget);
			bool flag2 = !flag;
			bool flag3;
			if (flag2)
			{
				flag3 = flag;
			}
			else
			{
				flag3 = flag;
			}
			return flag3;
		}
	}
}
