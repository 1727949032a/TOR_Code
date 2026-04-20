using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.SpellCasting;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.CharacterDevelopment.CareerSystem.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x02000066 RID: 102
	public class TORAbilityModel : GameModel
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x0000DF2C File Offset: 0x0000C12C
		public SkillObject GetRelevantSkillForAbility(AbilityTemplate ability)
		{
			AbilityType abilityType = ability.AbilityType;
			if (!true)
			{
			}
			SkillObject skillObject;
			switch (abilityType)
			{
			case AbilityType.Spell:
				skillObject = TORSkills.Spellcraft;
				goto IL_003E;
			case AbilityType.Prayer:
				skillObject = TORSkills.Faith;
				goto IL_003E;
			case AbilityType.CareerAbility:
				skillObject = null;
				goto IL_003E;
			}
			skillObject = null;
			IL_003E:
			if (!true)
			{
			}
			return skillObject;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000DF80 File Offset: 0x0000C180
		public SkillEffect GetRelevantSkillEffectForAbilityDamage(AbilityTemplate ability)
		{
			AbilityType abilityType = ability.AbilityType;
			if (!true)
			{
			}
			SkillEffect skillEffect;
			if (abilityType != AbilityType.Spell)
			{
				if (abilityType != AbilityType.Prayer)
				{
					skillEffect = null;
				}
				else
				{
					skillEffect = TORSkillEffects.PrayerEffectiveness;
				}
			}
			else
			{
				skillEffect = TORSkillEffects.SpellEffectiveness;
			}
			if (!true)
			{
			}
			return skillEffect;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		public SkillEffect GetRelevantSkillEffectForAbilityDuration(AbilityTemplate ability)
		{
			AbilityType abilityType = ability.AbilityType;
			if (!true)
			{
			}
			SkillEffect skillEffect;
			if (abilityType != AbilityType.Spell)
			{
				if (abilityType != AbilityType.Prayer)
				{
					skillEffect = null;
				}
				else
				{
					skillEffect = TORSkillEffects.PrayerDuration;
				}
			}
			else
			{
				skillEffect = TORSkillEffects.SpellDuration;
			}
			if (!true)
			{
			}
			return skillEffect;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000E008 File Offset: 0x0000C208
		public int GetSkillXpForCastingAbility(AbilityTemplate ability)
		{
			bool flag = ability.AbilityType == AbilityType.Prayer;
			int num;
			if (flag)
			{
				num = ability.CoolDown * 4;
			}
			else
			{
				num = ability.WindsOfMagicCost * 20;
			}
			return num;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E03C File Offset: 0x0000C23C
		public int GetSkillXpForAbilityDamage(AbilityTemplate ability, int damageAmount)
		{
			return damageAmount / 5;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000E054 File Offset: 0x0000C254
		public int CalculateSpellSessionXp(SpellCastSession session)
		{
			bool flag = session == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int num2 = 0;
				bool flag2 = session.TotalDamageDealt > 0;
				if (flag2)
				{
					num2 += session.TotalDamageDealt / 5;
				}
				bool flag3 = session.TotalHealingDone > 0;
				if (flag3)
				{
					num2 += session.TotalHealingDone / 5;
				}
				bool flag4 = session.AgentsAffectedByStatusEffectsCount > 0;
				if (flag4)
				{
					num2 += session.AgentsAffectedByStatusEffectsCount * 10;
				}
				bool flag5 = session.AbilityTemplate != null && this.IsSingleTargetAbility(session.AbilityTemplate);
				if (flag5)
				{
					num2 *= 5;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		private bool IsSingleTargetAbility(AbilityTemplate ability)
		{
			return ability.AbilityTargetType == AbilityTargetType.SingleEnemy || ability.AbilityTargetType == AbilityTargetType.SingleAlly || ability.AbilityTargetType == AbilityTargetType.Self;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000E11C File Offset: 0x0000C31C
		public void ApplyAbilityDamageXp(Agent attacker, AbilityTemplate abilityTemplate, int damageDealt)
		{
			bool flag = attacker == null || abilityTemplate == null || damageDealt <= 0;
			if (!flag)
			{
				bool flag2 = !attacker.IsHero;
				if (!flag2)
				{
					Hero hero = attacker.GetHero();
					bool flag3 = hero == null;
					if (!flag3)
					{
						SkillObject relevantSkillForAbility = this.GetRelevantSkillForAbility(abilityTemplate);
						int skillXpForAbilityDamage = this.GetSkillXpForAbilityDamage(abilityTemplate, damageDealt);
						bool flag4 = skillXpForAbilityDamage > 0;
						if (flag4)
						{
							hero.AddSkillXp(relevantSkillForAbility, (float)skillXpForAbilityDamage);
							bool flag5 = hero.HasAnyCareer() && hero.HasCareerChoice("DarkVisionPassive3");
							if (flag5)
							{
								hero.AddSkillXp(DefaultSkills.Roguery, (float)skillXpForAbilityDamage);
							}
						}
					}
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E1B8 File Offset: 0x0000C3B8
		public float GetSkillEffectivenessForAbilityDamage(CharacterObject character, AbilityTemplate ability)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			SkillObject relevantSkillForAbility = this.GetRelevantSkillForAbility(ability);
			bool flag = relevantSkillForAbility != null;
			if (flag)
			{
				int skillValue = character.GetSkillValue(relevantSkillForAbility);
				SkillEffect relevantSkillEffectForAbilityDamage = this.GetRelevantSkillEffectForAbilityDamage(ability);
				bool flag2 = relevantSkillEffectForAbilityDamage != null;
				if (flag2)
				{
					SkillHelper.AddSkillBonusForCharacter(relevantSkillEffectForAbilityDamage, character, ref explainedNumber);
				}
			}
			bool flag3 = character.IsHero && character.IsPlayerCharacter;
			if (flag3)
			{
				Hero heroObject = character.HeroObject;
				bool flag4 = heroObject.HasCareer(TORCareers.GreyLord);
				if (flag4)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("UnrestrictedMagicPassive4");
					bool flag5 = choice != null && Hero.MainHero.HasCareerChoice("UnrestrictedMagicPassive4");
					if (flag5)
					{
						bool flag6 = Agent.Main != null;
						if (flag6)
						{
							AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
							bool flag7 = !CareerChoicesHelper.ContainsSpellType(component, new AbilityTargetType[]
							{
								AbilityTargetType.AlliesInAOE,
								AbilityTargetType.EnemiesInAOE,
								AbilityTargetType.GroundAtPosition
							});
							if (flag7)
							{
								explainedNumber.AddFactor(choice.GetPassiveValue(), null);
							}
						}
					}
				}
				bool flag8 = heroObject.HasCareer(TORCareers.Runelord);
				if (flag8)
				{
					bool flag9 = Hero.MainHero.HasCareerChoice("AnvilOfDoomKeystone");
					if (flag9)
					{
						bool flag10 = Agent.Main != null;
						if (flag10)
						{
							AbilityComponent component2 = Agent.Main.GetComponent<AbilityComponent>();
							int skillValue2 = Hero.MainHero.GetSkillValue(TORSkills.Spellcraft);
							explainedNumber.AddFactor(0.005f * (float)skillValue2, null);
						}
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000E338 File Offset: 0x0000C538
		public float CalculateStatusEffectDurationForAbility(CharacterObject character, AbilityTemplate originAbilityTemplate, float statusEffectDuration)
		{
			float skillEffectivenessForAbilityDuration = this.GetSkillEffectivenessForAbilityDuration(character, originAbilityTemplate);
			float num = 1f;
			bool isHero = character.IsHero;
			if (isHero)
			{
				num = this.GetPerkEffectsOnAbilityDuration(character, originAbilityTemplate);
			}
			bool flag = character.IsHero && character.HeroObject == Hero.MainHero;
			if (flag)
			{
				Hero heroObject = character.HeroObject;
				ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
				bool flag2 = originAbilityTemplate.AbilityEffectType == AbilityEffectType.Augment || originAbilityTemplate.AbilityEffectType == AbilityEffectType.Heal;
				if (flag2)
				{
					CareerHelper.ApplyBasicCareerPassives(heroObject, ref explainedNumber, PassiveEffectType.BuffDuration, true, null);
				}
				else
				{
					bool flag3 = originAbilityTemplate.AbilityEffectType == AbilityEffectType.Hex;
					if (flag3)
					{
						CareerHelper.ApplyBasicCareerPassives(heroObject, ref explainedNumber, PassiveEffectType.DebuffDuration, true, null);
					}
				}
				num += explainedNumber.ResultNumber - 1f;
			}
			return statusEffectDuration * skillEffectivenessForAbilityDuration * num;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000E404 File Offset: 0x0000C604
		public float CalculateRadiusForAbility(CharacterObject character, AbilityTemplate originAbilityTemplate, float radius)
		{
			bool flag = character.IsHero && character.HeroObject == Hero.MainHero;
			float num;
			if (flag)
			{
				Hero heroObject = character.HeroObject;
				ExplainedNumber explainedNumber = new ExplainedNumber(radius, false, null);
				bool flag2 = Agent.Main != null;
				if (flag2)
				{
					bool flag3 = heroObject.HasCareer(TORCareers.GreyLord);
					if (flag3)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("LegendsOfMalokPassive4");
						bool flag4 = choice != null && heroObject.HasCareerChoice("LegendsOfMalokPassive4");
						if (flag4)
						{
							int count = Agent.Main.GetAbilities().Count;
							bool flag5 = !CareerChoicesHelper.ContainsSpellType(Agent.Main.GetComponent<AbilityComponent>(), count, AbilityEffectType.Hex);
							if (flag5)
							{
								explainedNumber.AddFactor(choice.GetPassiveValue(), null);
							}
						}
					}
					bool flag6 = heroObject.HasCareer(TORCareers.Runelord);
					if (flag6)
					{
						bool flag7 = heroObject.HasCareerChoice("ChiselAndHammerKeystone");
						if (flag7)
						{
							explainedNumber.AddFactor(0.2f, null);
						}
						bool flag8 = heroObject.HasCareerChoice("ChiselAndHammerKeystone");
						if (flag8)
						{
							AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
							int skillValue = heroObject.GetSkillValue(DefaultSkills.Crafting);
							explainedNumber.AddFactor(0.005f * (float)skillValue, null);
						}
						bool flag9 = heroObject.HasCareerChoice("LegacyOfGrungniPassive4");
						if (flag9)
						{
							int skillValue2 = heroObject.GetSkillValue(DefaultSkills.Crafting);
							explainedNumber.AddFactor(0.005f * (float)skillValue2, null);
						}
					}
				}
				List<ItemObject> characterEquipment = character.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot);
				foreach (ItemTrait itemTrait in characterEquipment.Select((ItemObject item) => item.GetTraits()).SelectMany((List<ItemTrait> traits) => traits.WhereQ(delegate(ItemTrait trait)
				{
					StatsTuple statsTuple = trait.StatsTuple;
					return statsTuple != null && statsTuple.StatType == ItemTraitStatType.SpellRadius;
				})))
				{
					explainedNumber.AddFactor(itemTrait.StatsTuple.Value / 100f, null);
				}
				CareerHelper.ApplyBasicCareerPassives(heroObject, ref explainedNumber, PassiveEffectType.SpellRadius, true, null);
				num = explainedNumber.ResultNumber;
			}
			else
			{
				num = radius;
			}
			return num;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000E640 File Offset: 0x0000C840
		public float GetSkillEffectivenessForAbilityDuration(CharacterObject character, AbilityTemplate ability)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			SkillObject relevantSkillForAbility = this.GetRelevantSkillForAbility(ability);
			bool flag = relevantSkillForAbility != null;
			if (flag)
			{
				int skillValue = character.GetSkillValue(relevantSkillForAbility);
				SkillEffect relevantSkillEffectForAbilityDuration = this.GetRelevantSkillEffectForAbilityDuration(ability);
				bool flag2 = relevantSkillEffectForAbilityDuration != null;
				if (flag2)
				{
					SkillHelper.AddSkillBonusForCharacter(relevantSkillEffectForAbilityDuration, character, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		public float GetPerkEffectsOnAbilityDuration(CharacterObject character, AbilityTemplate template)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			bool flag = character.GetPerkValue(TORPerks.Spellcraft.Selfish) && template.IsSpell;
			if (flag)
			{
				PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.Selfish, character, false, ref explainedNumber, false);
			}
			bool flag2 = character.IsHero && character.HeroObject == Hero.MainHero && Agent.Main != null && Agent.Main.IsActive();
			if (flag2)
			{
				bool flag3 = Hero.MainHero.HasCareer(TORCareers.GreyLord);
				if (flag3)
				{
					bool flag4 = template.AbilityEffectType == AbilityEffectType.Heal;
					if (flag4)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("SoulBindingPassive4");
						bool flag5 = choice != null && Hero.MainHero.HasCareerChoice("SoulBindingPassive4");
						if (flag5)
						{
							AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
							bool flag6 = component != null;
							if (flag6)
							{
								int count = Agent.Main.GetAbilities().Count;
								bool flag7 = !CareerChoicesHelper.ContainsSpellType(component, count, AbilityEffectType.Projectile);
								if (flag7)
								{
									explainedNumber.AddFactor(choice.GetPassiveValue(), null);
								}
							}
						}
					}
					bool flag8 = template.AbilityEffectType == AbilityEffectType.Hex;
					if (flag8)
					{
						CareerChoiceObject choice2 = TORCareerChoices.GetChoice("ForbiddenScrollsOfSapheryPassive4");
						bool flag9 = choice2 != null && Hero.MainHero.HasCareerChoice("ForbiddenScrollsOfSapheryPassive4");
						if (flag9)
						{
							AbilityComponent component2 = Agent.Main.GetComponent<AbilityComponent>();
							bool flag10 = component2 != null;
							if (flag10)
							{
								int count2 = Agent.Main.GetAbilities().Count;
								bool flag11 = !CareerChoicesHelper.ContainsSpellType(component2, count2, AbilityEffectType.Heal);
								if (flag11)
								{
									explainedNumber.AddFactor(choice2.GetPassiveValue(), null);
								}
							}
						}
					}
					bool flag12 = template.AbilityEffectType == AbilityEffectType.Vortex || template.AbilityEffectType == AbilityEffectType.Bombardment;
					if (flag12)
					{
						CareerChoiceObject choice3 = TORCareerChoices.GetChoice("ByAllMeansPassive4");
						bool flag13 = choice3 != null && Hero.MainHero.HasCareerChoice("ByAllMeansPassive4");
						if (flag13)
						{
							AbilityComponent component3 = Agent.Main.GetComponent<AbilityComponent>();
							bool flag14 = component3 != null;
							if (flag14)
							{
								int count3 = Agent.Main.GetAbilities().Count;
								bool flag15 = !CareerChoicesHelper.ContainsSpellType(component3, count3, AbilityEffectType.Augment);
								if (flag15)
								{
									explainedNumber.AddFactor(choice3.GetPassiveValue(), null);
								}
							}
						}
					}
				}
				bool flag16 = Hero.MainHero.HasCareer(TORCareers.Runelord);
				if (flag16)
				{
					bool flag17 = Hero.MainHero.HasCareerChoice("ForHearthAndHomePassive4");
					if (flag17)
					{
						explainedNumber.AddFactor(0.1f, null);
						int skillValue = Hero.MainHero.GetSkillValue(TORSkills.Faith);
						explainedNumber.AddFactor(0.001f * (float)skillValue, null);
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000E950 File Offset: 0x0000CB50
		public float GetPerkEffectsOnAbilityDamage(CharacterObject character, Agent victim, AbilityTemplate abilityTemplate)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			CharacterObject partyLeaderCharacter = victim.GetPartyLeaderCharacter();
			CharacterObject captainCharacter = victim.GetCaptainCharacter();
			bool flag = character != null && abilityTemplate != null;
			if (flag)
			{
				bool flag2 = character.GetPerkValue(TORPerks.Spellcraft.Selfish) && abilityTemplate.IsSpell && abilityTemplate.DoesDamage;
				if (flag2)
				{
					CharacterObject characterObject = victim.Character as CharacterObject;
					bool flag3 = characterObject != null && character == characterObject;
					if (flag3)
					{
						PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.Selfish, character, true, ref explainedNumber, false);
					}
				}
				bool flag4 = character.GetPerkValue(TORPerks.Spellcraft.WellControlled) && abilityTemplate.IsSpell && abilityTemplate.DoesDamage;
				if (flag4)
				{
					bool flag5 = partyLeaderCharacter != null && character == partyLeaderCharacter;
					if (flag5)
					{
						PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.WellControlled, character, true, ref explainedNumber, false);
					}
				}
				bool flag6 = character.IsPlayerCharacter && character.IsHero && character.HeroObject == Hero.MainHero;
				if (flag6)
				{
					CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.SpellEffectiveness, true, null);
				}
				bool flag7 = character.GetPerkValue(TORPerks.Spellcraft.OverCaster) && abilityTemplate.IsSpell && (abilityTemplate.DoesDamage || abilityTemplate.DoesHeal);
				if (flag7)
				{
					PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.OverCaster, character, true, ref explainedNumber, false);
				}
				bool flag8 = character.GetPerkValue(TORPerks.Spellcraft.EfficientSpellCaster) && abilityTemplate.IsSpell && (abilityTemplate.DoesDamage || abilityTemplate.DoesHeal);
				if (flag8)
				{
					PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.EfficientSpellCaster, character, true, ref explainedNumber, false);
				}
				bool flag9 = character.GetPerkValue(TORPerks.Spellcraft.Dampener) && abilityTemplate.IsSpell && abilityTemplate.DoesDamage;
				if (flag9)
				{
					PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.Dampener, character, true, ref explainedNumber, false);
				}
				bool flag10 = captainCharacter != null && captainCharacter.GetPerkValue(TORPerks.Spellcraft.Dampener) && abilityTemplate.IsSpell && abilityTemplate.DoesDamage;
				if (flag10)
				{
					explainedNumber.AddFactor(-0.3f, null);
				}
				bool flag11 = character.HeroObject == Hero.MainHero;
				if (flag11)
				{
					bool flag12 = partyLeaderCharacter != null && partyLeaderCharacter.HeroObject == Hero.MainHero && abilityTemplate.IsSpell && abilityTemplate.DoesDamage;
					if (flag12)
					{
						bool flag13 = Hero.MainHero.HasCareerChoice("ImperialEnchantmentPassive2");
						if (flag13)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("ImperialEnchantmentPassive2");
							explainedNumber.AddFactor(choice.GetPassiveValue(), null);
						}
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public int GetSpellGoldCostForHero(Hero hero, AbilityTemplate spellTemplate)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)spellTemplate.GoldCost, false, null);
			bool perkValue = hero.GetPerkValue(TORPerks.Spellcraft.Librarian);
			if (perkValue)
			{
				PerkHelper.AddPerkBonusForCharacter(TORPerks.Spellcraft.Librarian, hero.CharacterObject, false, ref explainedNumber, false);
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000EC24 File Offset: 0x0000CE24
		public int GetEffectiveWindsCost(CharacterObject character, AbilityTemplate template)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)template.WindsOfMagicCost, false, null);
			bool flag = character != null && template != null;
			if (flag)
			{
				bool flag2 = character.GetPerkValue(TORPerks.Spellcraft.OverCaster) && template.IsSpell && (template.DoesDamage || template.DoesHeal);
				if (flag2)
				{
					explainedNumber.AddFactor(TORPerks.Spellcraft.OverCaster.SecondaryBonus, null);
				}
				bool flag3 = character.GetPerkValue(TORPerks.Spellcraft.EfficientSpellCaster) && template.IsSpell && (template.DoesDamage || template.DoesHeal);
				if (flag3)
				{
					explainedNumber.AddFactor(TORPerks.Spellcraft.EfficientSpellCaster.SecondaryBonus, null);
				}
				bool isPlayerCharacter = character.IsPlayerCharacter;
				if (isPlayerCharacter)
				{
					Hero mainHero = Hero.MainHero;
					bool flag4 = template.StringID == "GazeUvMork" && mainHero.HasAttribute("FreeGazeUvMorkNextCast");
					if (flag4)
					{
						return 0;
					}
					CareerHelper.ApplyBasicCareerPassives(mainHero, ref explainedNumber, PassiveEffectType.WindsCostReduction, true, null);
				}
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000ED38 File Offset: 0x0000CF38
		public float GetWindsRechargeRate(CharacterObject baseCharacter)
		{
			Hero hero = ((baseCharacter != null) ? baseCharacter.HeroObject : null);
			bool flag = hero == null || !hero.IsSpellCaster();
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = baseCharacter.Culture.StringId == "sturgia";
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = hero.PartyBelongedTo != MobileParty.MainParty;
					if (flag3)
					{
						bool isHumanPlayerCharacter = hero.IsHumanPlayerCharacter;
						if (isHumanPlayerCharacter)
						{
							num = 0.1f;
						}
						else
						{
							bool flag4 = baseCharacter.Culture.StringId == "aserai";
							if (flag4)
							{
								num = 1f;
							}
							else
							{
								num = 2f;
							}
						}
					}
					else
					{
						ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
						SkillHelper.AddSkillBonusForCharacter(TORSkillEffects.WindsRechargeRate, baseCharacter, ref explainedNumber);
						bool flag5 = MobileParty.MainParty.HasBlessing("cult_of_isha");
						if (flag5)
						{
							explainedNumber.AddFactor(0.25f, null);
						}
						bool flag6 = hero == Hero.MainHero;
						if (flag6)
						{
							CareerHelper.ApplyBasicCareerPassives(hero, ref explainedNumber, PassiveEffectType.WindsRegeneration, false, null);
							bool flag7 = Hero.MainHero.HasCareerChoice("WellspringOfDharPassive4");
							if (flag7)
							{
								MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
								List<Hero> list = ((partyBelongedTo != null) ? partyBelongedTo.GetMemberHeroes() : null);
								bool flag8 = list != null;
								if (flag8)
								{
									int num2 = 0;
									foreach (Hero hero2 in list)
									{
										bool flag9 = hero2 != Hero.MainHero && hero2.IsSpellCaster();
										if (flag9)
										{
											num2++;
										}
									}
									bool flag10 = num2 > 0;
									if (flag10)
									{
										CareerChoiceObject choice = TORCareerChoices.GetChoice("WellspringOfDharPassive4");
										explainedNumber.Add(choice.GetPassiveValue() * (float)num2, null, null);
									}
								}
							}
						}
						bool flag11 = hero == Hero.MainHero && (Hero.MainHero.HasCareerChoice("ArkaynePassive1") || Hero.MainHero.HasCareerChoice("WardenOfTalsynPassive1"));
						if (!flag11)
						{
							bool flag12 = hero != Hero.MainHero && hero.IsVampire();
							if (!flag12)
							{
								ExplainedNumber explainedNumber2 = new ExplainedNumber(baseCharacter.Equipment.GetTotalWeightOfArmor(true), false, null);
								PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Athletics.FormFittingArmor, baseCharacter, true, ref explainedNumber2, false);
								float num3 = (explainedNumber2.ResultNumber - 5f) / 15f;
								num3 = Mathf.Max(num3, 0f);
								explainedNumber.AddFactor(-num3, null);
							}
						}
						float aggregatedStatEffectFromEquipment = hero.GetAggregatedStatEffectFromEquipment(ItemTraitStatType.WindsOfMagicRegen);
						bool flag13 = aggregatedStatEffectFromEquipment > 0f;
						if (flag13)
						{
							explainedNumber.Add(aggregatedStatEffectFromEquipment, GameTexts.FindText("tor_generic_enchantedEquipment", null), null);
						}
						bool flag14 = Hero.MainHero.Culture.StringId == "battania";
						if (flag14)
						{
							bool flag15 = !Hero.MainHero.HasAttribute("WEWandererSymbol");
							if (flag15)
							{
								switch (Hero.MainHero.GetForestHarmonyLevel())
								{
								case ForestHarmonyLevel.Unbound:
									explainedNumber.AddFactor(ForestHarmonyHelper.WindsDebuffUnbound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Unbound.ToString()));
									break;
								case ForestHarmonyLevel.Bound:
									explainedNumber.AddFactor(ForestHarmonyHelper.WindsDebuffBound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Bound.ToString()));
									break;
								}
							}
							bool flag16 = Hero.MainHero.HasAttribute("WEArielSymbol");
							if (flag16)
							{
								bool flag17 = hero.PartyBelongedTo.InAthelLoren();
								if (flag17)
								{
									explainedNumber.Add(1f, ForestHarmonyHelper.TreeSymbolText("WEArielSymbol"), null);
								}
								else
								{
									explainedNumber.Add(0.5f, ForestHarmonyHelper.TreeSymbolText("WEArielSymbol"), null);
								}
							}
						}
						bool flag18 = baseCharacter.Culture.StringId == "aserai";
						if (flag18)
						{
							bool flag19 = hero != Hero.MainHero;
							if (!flag19)
							{
								return 0f;
							}
							explainedNumber.AddFactor(-0.5f, null);
						}
						num = explainedNumber.ResultNumber;
					}
				}
			}
			return num;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000F178 File Offset: 0x0000D378
		public float GetMaximumWindsOfMagic(CharacterObject baseCharacter)
		{
			Hero hero = ((baseCharacter != null) ? baseCharacter.HeroObject : null);
			bool flag = hero == null || !hero.IsSpellCaster();
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = hero.Culture.StringId == "sturgia";
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					bool flag3 = hero.PartyBelongedTo != MobileParty.MainParty && !hero.IsHumanPlayerCharacter;
					if (flag3)
					{
						num = 100f;
					}
					else
					{
						ExplainedNumber explainedNumber = new ExplainedNumber(10f, false, null);
						SkillHelper.AddSkillBonusForCharacter(TORSkillEffects.MaxWinds, baseCharacter, ref explainedNumber);
						float aggregatedStatEffectFromEquipment = hero.GetAggregatedStatEffectFromEquipment(ItemTraitStatType.WindsOfMagicMax);
						bool flag4 = aggregatedStatEffectFromEquipment > 0f;
						if (flag4)
						{
							explainedNumber.Add(aggregatedStatEffectFromEquipment, GameTexts.FindText("tor_generic_enchantedEquipment", null), null);
						}
						bool flag5 = Hero.MainHero == null;
						if (flag5)
						{
							num = explainedNumber.ResultNumber;
						}
						else
						{
							bool flag6 = Hero.MainHero.HasAnyCareer();
							if (flag6)
							{
								List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
								bool flag7 = hero == Hero.MainHero;
								if (flag7)
								{
									CareerHelper.ApplyBasicCareerPassives(hero, ref explainedNumber, PassiveEffectType.WindsOfMagic, false, null);
									bool flag8 = allCareerChoices.Contains("DarkVisionPassive4");
									if (flag8)
									{
										int count = Hero.MainHero.GetExtendedInfo().AcquiredAbilities.Count;
										CareerChoiceObject choice = TORCareerChoices.GetChoice("DarkVisionPassive4");
										explainedNumber.Add(choice.GetPassiveValue() * (float)count, null, null);
									}
									bool flag9 = allCareerChoices.Contains("DiscipleOfAccursedPassive4");
									if (flag9)
									{
										List<ItemObject> characterEquipment = baseCharacter.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot);
										CareerChoiceObject choice2 = TORCareerChoices.GetChoice("DiscipleOfAccursedPassive4");
										int num2 = 0;
										foreach (ItemObject itemObject in characterEquipment)
										{
											num2 += itemObject.GetTraits().Count;
										}
										bool flag10 = num2 > 0;
										if (flag10)
										{
											explainedNumber.Add(choice2.GetPassiveValue() * (float)num2, null, null);
										}
									}
									bool flag11 = allCareerChoices.Contains("ArcaneKnowledgePassive4");
									if (flag11)
									{
										List<Hero> memberHeroes = hero.PartyBelongedTo.GetMemberHeroes();
										memberHeroes.Remove(Hero.MainHero);
										CareerChoiceObject choice3 = TORCareerChoices.GetChoice("ArcaneKnowledgePassive4");
										foreach (Hero hero2 in memberHeroes)
										{
											bool flag12 = hero2.IsImperialMagister();
											if (flag12)
											{
												explainedNumber.Add(choice3.GetPassiveValue(), null, null);
											}
										}
									}
									bool flag13 = allCareerChoices.Contains("HeartOfTheTreePassive4");
									if (flag13)
									{
										MobileParty partyBelongedTo = hero.PartyBelongedTo;
										bool flag14 = ((partyBelongedTo != null) ? partyBelongedTo.MemberRoster : null) != null;
										if (flag14)
										{
											int num3 = 0;
											foreach (TroopRosterElement troopRosterElement in partyBelongedTo.MemberRoster.GetTroopRoster())
											{
												bool flag15 = troopRosterElement.Character != null && troopRosterElement.Character.IsTreeSpirit();
												if (flag15)
												{
													num3 += troopRosterElement.Number;
												}
											}
											bool flag16 = num3 > 0;
											if (flag16)
											{
												CareerChoiceObject choice4 = TORCareerChoices.GetChoice("HeartOfTheTreePassive4");
												explainedNumber.Add(choice4.GetPassiveValue() * (float)num3, null, null);
											}
										}
									}
								}
								else
								{
									bool flag17 = allCareerChoices.Contains("EnvoyOfTheLadyPassive3") && hero.HasAttribute("PriestLady");
									if (flag17)
									{
										CareerChoiceObject choice5 = TORCareerChoices.GetChoice("EnvoyOfTheLadyPassive3");
										explainedNumber.Add(choice5.GetPassiveValue(), null, null);
									}
									bool flag18 = allCareerChoices.Contains("LieOfLadyPassive2") && hero.IsNecromancer();
									if (flag18)
									{
										CareerChoiceObject choice6 = TORCareerChoices.GetChoice("LieOfLadyPassive2");
										explainedNumber.Add(choice6.GetPassiveValue(), null, null);
									}
									bool flag19 = allCareerChoices.Contains("CollegeOrdersPassive2") && hero.IsImperialMagister();
									if (flag19)
									{
										CareerChoiceObject choice7 = TORCareerChoices.GetChoice("CollegeOrdersPassive2");
										explainedNumber.Add(choice7.GetPassiveValue(), null, null);
									}
									bool flag20 = allCareerChoices.Contains("WellspringOfDharPassive3") && hero.IsNecromancer();
									if (flag20)
									{
										CareerChoiceObject choice8 = TORCareerChoices.GetChoice("WellspringOfDharPassive3");
										explainedNumber.Add(choice8.GetPassiveValue(), null, null);
									}
									bool flag21 = allCareerChoices.Contains("WardenOfArgwylonPassive4") && hero.IsSpellSinger();
									if (flag21)
									{
										CareerChoiceObject choice9 = TORCareerChoices.GetChoice("WardenOfArgwylonPassive4");
										explainedNumber.Add(choice9.GetPassiveValue(), null, null);
									}
									bool flag22 = allCareerChoices.Contains("PowerUvDaWaaaghPassive2") && hero.HasAttribute("ShamanBoss");
									if (flag22)
									{
										CareerChoiceObject choice10 = TORCareerChoices.GetChoice("PowerUvDaWaaaghPassive2");
										explainedNumber.Add(choice10.GetPassiveValue(), null, null);
									}
								}
								bool flag23 = Hero.MainHero.HasCareer(TORCareers.ImperialMagister);
								if (flag23)
								{
									ImperialMagisterCareerButtonBehavior imperialMagisterCareerButtonBehavior = CareerButtons.Instance.GetCareerButton(TORCareers.ImperialMagister) as ImperialMagisterCareerButtonBehavior;
									List<PowerStone> allPowerstones = imperialMagisterCareerButtonBehavior.GetAllPowerstones();
									int num4 = allPowerstones.Sum((PowerStone pair) => pair.Upkeep);
									explainedNumber.Add((float)(-(float)num4), null, null);
								}
							}
							bool flag24 = Hero.MainHero.Culture.StringId == "battania";
							if (flag24)
							{
								bool flag25 = Hero.MainHero.HasAttribute("WEArielSymbol");
								if (flag25)
								{
									bool flag26 = hero.PartyBelongedTo.InAthelLoren();
									if (flag26)
									{
										explainedNumber.Add(15f, ForestHarmonyHelper.TreeSymbolText("WEArielSymbol"), null);
									}
									else
									{
										explainedNumber.Add(5f, ForestHarmonyHelper.TreeSymbolText("WEArielSymbol"), null);
									}
								}
							}
							num = explainedNumber.ResultNumber;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000F784 File Offset: 0x0000D984
		public bool IsValidLoreForCharacter(Hero hero, LoreObject loreObject)
		{
			bool flag = !hero.IsVampire() && loreObject.IsRestrictedToVampires;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = hero.HasCareer(TORCareers.Necrarch);
				if (flag3)
				{
					string[] array = new string[] { "Necromancy", "LoreOfDeath", "LoreOfHeavens", "LoreOfMetal", "LoreOfFire", "LoreOfBeasts", "DarkMagic" };
					bool flag4 = !array.Contains(loreObject.ID);
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = loreObject.ID == "DarkMagic" && !hero.HasUnlockedCareerChoiceTier(2);
						flag2 = !flag5;
					}
				}
				else
				{
					bool flag6 = hero.HasCareer(TORCareers.MinorVampire);
					if (flag6)
					{
						string[] array2 = new string[] { "Necromancy", "DarkMagic", "LoreOfDeath" };
						bool flag7 = !array2.Contains(loreObject.ID);
						if (flag7)
						{
							flag2 = false;
						}
						else
						{
							bool flag8 = (loreObject.ID == "DarkMagic" || loreObject.ID == "LoreOfDeath") && !hero.HasUnlockedCareerChoiceTier(2);
							flag2 = !flag8;
						}
					}
					else
					{
						flag2 = !loreObject.DisabledForCultures.Contains(hero.Culture.StringId);
					}
				}
			}
			return flag2;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		public int CalculateAbilityDamage(Agent attacker, Agent victim, int baseDamage, DamageType damageType, AbilityTemplate abilityTemplate)
		{
			bool flag = attacker == null || victim == null || baseDamage <= 0;
			int num;
			if (flag)
			{
				num = baseDamage;
			}
			else
			{
				MissionGameModels missionGameModels = MissionGameModels.Current;
				TORAgentApplyDamageModel toragentApplyDamageModel = ((missionGameModels != null) ? missionGameModels.AgentApplyDamageModel : null) as TORAgentApplyDamageModel;
				bool flag2 = toragentApplyDamageModel == null;
				if (flag2)
				{
					num = baseDamage;
				}
				else
				{
					AgentPropertyContainer agentPropertyContainer = toragentApplyDamageModel.CreateAgentPropertyContainer(attacker, PropertyMask.Attack, AttackTypeMask.Spell);
					AgentPropertyContainer agentPropertyContainer2 = toragentApplyDamageModel.CreateAgentPropertyContainer(victim, PropertyMask.Defense, AttackTypeMask.Spell);
					float[] damagePercentages = agentPropertyContainer.DamagePercentages;
					float[] additionalDamagePercentages = agentPropertyContainer.AdditionalDamagePercentages;
					float[] resistancePercentages = agentPropertyContainer2.ResistancePercentages;
					bool flag3 = attacker.Team == victim.Team;
					float num2 = (float)baseDamage;
					TORDamageHelper.ApplyCareerPassives(attacker, victim, AttackTypeMask.Spell, additionalDamagePercentages, resistancePercentages);
					num2 = this.ApplyDamageModifiers(num2, attacker, victim, damageType, abilityTemplate, damagePercentages, additionalDamagePercentages, resistancePercentages);
					float num3 = toragentApplyDamageModel.CalculateWardSaveFactor(attacker, victim, resistancePercentages, flag3);
					damagePercentages[(int)damageType] += additionalDamagePercentages[(int)damageType];
					damagePercentages[(int)damageType] -= resistancePercentages[(int)damageType];
					num2 *= 1f + damagePercentages[(int)damageType];
					num2 *= num3;
					num = Math.Max(0, (int)num2);
				}
			}
			return num;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000FA08 File Offset: 0x0000DC08
		public int CalculateAbilityHealing(Agent caster, Agent target, int baseHealing, AbilityTemplate abilityTemplate)
		{
			bool flag = caster == null || target == null || baseHealing <= 0;
			int num;
			if (flag)
			{
				num = baseHealing;
			}
			else
			{
				float num2 = (float)baseHealing;
				num2 = this.ApplyHealingModifiers(num2, caster, target, abilityTemplate);
				num = Math.Max(0, (int)num2);
			}
			return num;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000FA4C File Offset: 0x0000DC4C
		protected virtual float ApplyDamageModifiers(float damage, Agent attacker, Agent victim, DamageType damageType, AbilityTemplate abilityTemplate, float[] damageAmplifications, float[] additionalDamagePercentages, float[] resistancePercentages)
		{
			bool flag = !(Game.Current.GameType is Campaign);
			float num;
			if (flag)
			{
				num = damage;
			}
			else
			{
				bool flag2 = abilityTemplate != null && attacker.IsHero;
				if (flag2)
				{
					Hero hero = attacker.GetHero();
					bool flag3 = hero != null;
					if (flag3)
					{
						damage *= this.GetPerkEffectsOnAbilityDamage(hero.CharacterObject, victim, abilityTemplate);
						damage *= this.GetSkillEffectivenessForAbilityDamage(hero.CharacterObject, abilityTemplate);
						bool flag4 = hero.HasAnyCareer();
						if (flag4)
						{
							bool flag5 = hero.HasCareerChoice("EverlingsSecretPassive4");
							if (flag5)
							{
								for (int i = 2; i < 7; i++)
								{
									bool flag6 = i == (int)damageType;
									if (!flag6)
									{
										damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + additionalDamagePercentages[i];
										damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + damageAmplifications[i];
									}
								}
							}
						}
						bool flag7 = hero.PartyBelongedTo == MobileParty.MainParty;
						if (flag7)
						{
							bool flag8 = MobileParty.MainParty.LeaderHero.HasAnyCareer();
							if (flag8)
							{
								bool flag9 = Hero.MainHero.HasCareerChoice("AncientScrollsPassive4");
								if (flag9)
								{
									damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + 0.2f;
								}
								bool flag10 = Hero.MainHero.HasCareerChoice("ArcaneKnowledgePassive1") && hero != Hero.MainHero;
								if (flag10)
								{
									damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + 0.1f;
								}
							}
						}
						bool flag11 = attacker.HasAttribute("Arcane_Dmg");
						if (flag11)
						{
							damageAmplifications[(int)damageType] = damageAmplifications[(int)damageType] + 0.3f;
						}
					}
				}
				num = damage;
			}
			return num;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000FBF4 File Offset: 0x0000DDF4
		protected virtual float ApplyHealingModifiers(float healing, Agent caster, Agent target, AbilityTemplate abilityTemplate)
		{
			bool flag = !(Game.Current.GameType is Campaign);
			float num;
			if (flag)
			{
				num = healing;
			}
			else
			{
				bool flag2 = abilityTemplate != null && caster.IsHero;
				if (flag2)
				{
					Hero hero = caster.GetHero();
					bool flag3 = hero != null;
					if (flag3)
					{
						healing *= this.GetPerkEffectsOnAbilityDamage(hero.CharacterObject, target, abilityTemplate);
						healing *= this.GetSkillEffectivenessForAbilityDamage(hero.CharacterObject, abilityTemplate);
					}
				}
				num = healing;
			}
			return num;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000FC70 File Offset: 0x0000DE70
		public void ApplySpellDamageToAgents(IEnumerable<Agent> agents, int minDamage, int maxDamage, Agent caster, DamageType damageType, AbilityTemplate abilityTemplate, TriggeredEffectTemplate triggeredEffectTemplate, bool hasShockWave, Vec3 impactPosition, int castId = -1)
		{
			bool flag = agents == null || caster == null;
			if (!flag)
			{
				Mission mission = Mission.Current;
				AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
				foreach (Agent agent in agents)
				{
					bool flag2 = agent == null;
					if (!flag2)
					{
						int num = ((maxDamage < minDamage) ? minDamage : MBRandom.RandomInt(minDamage, maxDamage));
						bool flag3 = num <= 0;
						if (!flag3)
						{
							bool flag4 = impactPosition != default(Vec3) && hasShockWave && triggeredEffectTemplate != null;
							if (flag4)
							{
								float num2 = agent.Position.Distance(impactPosition);
								num = (int)((triggeredEffectTemplate.Radius - num2) / triggeredEffectTemplate.Radius * (float)num);
							}
							bool flag5 = num <= 0;
							if (!flag5)
							{
								int num3 = this.CalculateAbilityDamage(caster, agent, num, damageType, abilityTemplate);
								bool flag6 = num3 > 0;
								if (flag6)
								{
									agent.ApplyDamage(num3, impactPosition, caster, true, hasShockWave, abilityTemplate != null);
									bool flag7 = castId >= 0 && abilityManagerMissionLogic != null;
									if (flag7)
									{
										abilityManagerMissionLogic.BookSpellDamage(castId, agent, num3, 0, damageType);
										bool flag8 = agent.Health <= 0f || agent.State == AgentState.Killed || agent.State == AgentState.Unconscious;
										if (flag8)
										{
											abilityManagerMissionLogic.BookSpellKill(castId, agent);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000FE10 File Offset: 0x0000E010
		public void ApplySpellHealingToAgents(IEnumerable<Agent> agents, int minHeal, int maxHeal, Agent healer, AbilityTemplate abilityTemplate, int castId = -1)
		{
			bool flag = agents == null;
			if (!flag)
			{
				Mission mission = Mission.Current;
				AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
				foreach (Agent agent in agents)
				{
					bool flag2 = agent == null;
					if (!flag2)
					{
						int num = minHeal;
						bool flag3 = maxHeal >= minHeal;
						if (flag3)
						{
							num = MBRandom.RandomInt(minHeal, maxHeal);
						}
						bool flag4 = num <= 0;
						if (!flag4)
						{
							int num2 = this.CalculateAbilityHealing(healer, agent, num, abilityTemplate);
							bool flag5 = num2 > 0;
							if (flag5)
							{
								agent.Heal((float)num2);
								bool flag6 = castId >= 0 && abilityManagerMissionLogic != null;
								if (flag6)
								{
									abilityManagerMissionLogic.BookSpellHealing(castId, agent, num2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400012E RID: 302
		private const string GAZE_UV_MORK_ID = "GazeUvMork";

		// Token: 0x0400012F RID: 303
		private const string FREE_GAZE_UV_MORK_NEXT_CAST_ATTRIBUTE = "FreeGazeUvMorkNextCast";
	}
}
