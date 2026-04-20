using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x0200009A RID: 154
	public class TORStrikeMagnitudeModel : SandboxStrikeMagnitudeModel
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x00022430 File Offset: 0x00020630
		public override float CalculateAdjustedArmorForBlow(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseArmor, BasicCharacterObject attackerCharacter, BasicCharacterObject attackerCaptainCharacter, BasicCharacterObject victimCharacter, BasicCharacterObject victimCaptainCharacter, WeaponComponentData weaponComponent)
		{
			float num = base.CalculateAdjustedArmorForBlow(ref attackInformation, ref collisionData, baseArmor, attackerCharacter, attackerCaptainCharacter, victimCharacter, victimCaptainCharacter, weaponComponent);
			ExplainedNumber explainedNumber = new ExplainedNumber(num, false, null);
			CharacterObject characterObject = attackerCharacter as CharacterObject;
			CharacterObject characterObject2 = attackerCharacter as CharacterObject;
			Agent attackerAgent = attackInformation.AttackerAgent;
			bool flag = weaponComponent != null && characterObject != null;
			if (flag)
			{
				bool flag2 = characterObject.GetPerkValue(TORPerks.GunPowder.PiercingShots) && weaponComponent.IsGunPowderWeapon();
				if (flag2)
				{
					PerkHelper.AddPerkBonusForCharacter(TORPerks.GunPowder.PiercingShots, characterObject, true, ref explainedNumber, false);
				}
				bool flag3 = characterObject.IsPlayerCharacter && characterObject.HeroObject == Hero.MainHero;
				if (flag3)
				{
					AttackTypeMask attackTypeMask = AttackTypeMask.Melee;
					bool isRangedWeapon = weaponComponent.IsRangedWeapon;
					if (isRangedWeapon)
					{
						attackTypeMask = AttackTypeMask.Ranged;
					}
					CareerHelper.ApplyBasicCareerPassives(characterObject.HeroObject, ref explainedNumber, PassiveEffectType.ArmorPenetration, attackTypeMask, true);
					bool flag4 = attackTypeMask == AttackTypeMask.Ranged && Hero.MainHero.HasCareerChoice("EyeOfTheHunterPassive4");
					if (flag4)
					{
						int skillValue = characterObject.HeroObject.GetSkillValue(DefaultSkills.Roguery);
						float num2 = 300f;
						float num3 = (float)skillValue / num2 * 0.6f;
						explainedNumber.AddFactor(-num3, null);
					}
				}
				bool flag5 = characterObject.IsHero && attackerAgent != null;
				if (flag5)
				{
					bool flag6 = weaponComponent.IsAmmo || weaponComponent.IsRangedWeapon;
					if (flag6)
					{
						Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.ShooterAgent == attackerAgent && x.Weapon.CurrentUsageItem.GetItemUsageIndex() == weaponComponent.GetItemUsageIndex());
						bool flag7 = missile != null;
						if (flag7)
						{
							List<ItemTrait> traits = missile.Weapon.Item.GetTraits();
							foreach (ItemTrait itemTrait in traits)
							{
								bool flag8;
								if (itemTrait == null)
								{
									flag8 = false;
								}
								else
								{
									StatsTuple statsTuple = itemTrait.StatsTuple;
									flag8 = ((statsTuple != null) ? new ItemTraitStatType?(statsTuple.StatType) : null).GetValueOrDefault() == ItemTraitStatType.ArmorPenetration;
								}
								bool flag9 = flag8;
								if (flag9)
								{
									explainedNumber.AddFactor(-itemTrait.StatsTuple.Value / 100f, null);
								}
							}
						}
					}
					bool flag10 = attackerAgent.WieldedWeapon.CurrentUsageItem != null && attackerAgent.WieldedWeapon.CurrentUsageItem.GetItemUsageIndex() == weaponComponent.GetItemUsageIndex();
					if (flag10)
					{
						bool flag11 = !attackerAgent.WieldedWeapon.IsEmpty;
						if (flag11)
						{
							List<ItemTrait> traits2 = attackerAgent.WieldedWeapon.Item.GetTraits();
							foreach (ItemTrait itemTrait2 in traits2)
							{
								bool flag12;
								if (itemTrait2 == null)
								{
									flag12 = false;
								}
								else
								{
									StatsTuple statsTuple2 = itemTrait2.StatsTuple;
									flag12 = ((statsTuple2 != null) ? new ItemTraitStatType?(statsTuple2.StatType) : null).GetValueOrDefault() == ItemTraitStatType.ArmorPenetration;
								}
								bool flag13 = flag12;
								if (flag13)
								{
									explainedNumber.AddFactor(-itemTrait2.StatsTuple.Value / 100f, null);
								}
							}
						}
					}
				}
				bool flag14 = attackerCharacter.IsUndead() && characterObject2.IsPlayerCharacter && characterObject2.HeroObject == Hero.MainHero;
				if (flag14)
				{
					bool flag15 = Hero.MainHero.HasCareer(TORCareers.Necromancer);
					if (flag15)
					{
						bool flag16 = Hero.MainHero.HasCareerChoice("LiberMortisPassive2");
						if (flag16)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("LiberMortisPassive2");
							explainedNumber.AddFactor(choice.GetPassiveValue(), null);
						}
					}
					bool flag17 = characterObject.IsTreeSpirit();
					if (flag17)
					{
						explainedNumber.AddFactor(-0.8f, null);
					}
				}
				bool flag18 = attackerCharacter.HasAttribute("Piercing");
				if (flag18)
				{
					explainedNumber.AddFactor(-0.4f, null);
				}
			}
			return explainedNumber.ResultNumber;
		}
	}
}
