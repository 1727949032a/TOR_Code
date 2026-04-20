using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.BattleMechanics.TriggeredEffect.Scripts;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x0200013B RID: 315
	public static class CareerHelper
	{
		// Token: 0x0600080F RID: 2063 RVA: 0x000432C4 File Offset: 0x000414C4
		public static void RefreshCareerChoicesCache()
		{
			CareerHelper._careerChoicesCache = new Dictionary<PassiveEffectType, List<CareerChoiceObject>>();
			bool flag = Hero.MainHero == null;
			if (!flag)
			{
				List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
				foreach (string text in allCareerChoices)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice(text);
					bool flag2 = ((choice != null) ? choice.Passive : null) == null;
					if (!flag2)
					{
						PassiveEffectType passiveEffectType = choice.Passive.PassiveEffectType;
						bool flag3 = !CareerHelper._careerChoicesCache.ContainsKey(passiveEffectType);
						if (flag3)
						{
							CareerHelper._careerChoicesCache[passiveEffectType] = new List<CareerChoiceObject>();
						}
						CareerHelper._careerChoicesCache[passiveEffectType].Add(choice);
					}
				}
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x000433A4 File Offset: 0x000415A4
		public static List<CareerChoiceObject> GetCachedChoicesByType(PassiveEffectType type)
		{
			bool flag = CareerHelper._careerChoicesCache == null;
			if (flag)
			{
				CareerHelper.RefreshCareerChoicesCache();
			}
			List<CareerChoiceObject> list;
			return CareerHelper._careerChoicesCache.TryGetValue(type, out list) ? list : new List<CareerChoiceObject>();
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x000433E1 File Offset: 0x000415E1
		[Obsolete("Use RefreshCareerChoicesCache instead")]
		public static void InitializeMissionChoicesCache()
		{
			CareerHelper.RefreshCareerChoicesCache();
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000433E9 File Offset: 0x000415E9
		[Obsolete("Cache is now session-scoped, no need to clear on mission end")]
		public static void ClearMissionChoicesCache()
		{
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000433EC File Offset: 0x000415EC
		[Obsolete("Use GetCachedChoicesByType instead")]
		public static List<CareerChoiceObject> GetMissionRelevantChoices(PassiveEffectType type)
		{
			return CareerHelper.GetCachedChoicesByType(type);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000433F4 File Offset: 0x000415F4
		public static float AddSkillEffectToValue(CareerChoiceObject careerChoice, Agent agent, List<SkillObject> relevantSkills, float scalingFactor, bool highestOnly = false, bool onlyWielded = false)
		{
			float num = 0f;
			bool flag = agent != null && agent.IsHero && relevantSkills != null && relevantSkills.Count > 0;
			if (flag)
			{
				if (onlyWielded)
				{
					List<ItemObject> characterEquipment = agent.Character.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3);
					int num2 = 0;
					bool flag2 = !characterEquipment.IsEmpty<ItemObject>();
					if (flag2)
					{
						int num3 = 0;
						foreach (ItemObject itemObject in characterEquipment)
						{
							SkillObject relevantSkill = itemObject.PrimaryWeapon.RelevantSkill;
							bool flag3 = relevantSkills.Contains(relevantSkill) && num3 < agent.GetHero().GetSkillValue(relevantSkill);
							if (flag3)
							{
								num3 = agent.GetHero().GetSkillValue(relevantSkill);
							}
						}
						num2 = num3;
					}
					num = (float)num2;
				}
				else if (highestOnly)
				{
					num = (float)relevantSkills.Max((SkillObject x) => agent.GetHero().GetSkillValue(x));
				}
				else
				{
					foreach (SkillObject skillObject in relevantSkills)
					{
						num += (float)agent.GetHero().GetSkillValue(skillObject);
					}
				}
				bool flag4 = careerChoice == TORCareerChoices.GetChoice("ProtectorOfTheWeakKeyStone");
				if (flag4)
				{
					ItemObject item = agent.WieldedWeapon.Item;
					bool flag5;
					if (item == null)
					{
						flag5 = true;
					}
					else
					{
						WeaponComponentData primaryWeapon = item.PrimaryWeapon;
						flag5 = ((primaryWeapon != null) ? new DamageTypes?(primaryWeapon.SwingDamageType) : null).GetValueOrDefault() != DamageTypes.Blunt;
					}
					bool flag6 = flag5;
					if (flag6)
					{
						return 0f;
					}
				}
			}
			return num * scalingFactor;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000435FC File Offset: 0x000417FC
		public static bool ShruggedOffDamage(Hero hero, int damage)
		{
			List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(PassiveEffectType.ShruggedOff);
			return cachedChoicesByType.AnyQ((CareerChoiceObject choice) => (float)damage < choice.GetPassiveValue());
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00043638 File Offset: 0x00041838
		public static void ApplyBasicCareerPassives(Hero hero, ref ExplainedNumber number, PassiveEffectType passiveEffectType, AttackTypeMask mask, bool asFactor = false)
		{
			List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(passiveEffectType);
			foreach (CareerChoiceObject careerChoiceObject in cachedChoicesByType)
			{
				AttackTypeMask attackTypeMask = careerChoiceObject.Passive.AttackTypeMask;
				bool flag = (mask & attackTypeMask) == (AttackTypeMask)0;
				if (!flag)
				{
					float num = careerChoiceObject.Passive.EffectMagnitude;
					bool interpretAsPercentage = careerChoiceObject.Passive.InterpretAsPercentage;
					if (interpretAsPercentage)
					{
						num /= 100f;
					}
					if (asFactor)
					{
						number.AddFactor(num, new TextObject(careerChoiceObject.BelongsToGroup.Name.ToString(), null));
						break;
					}
					number.Add(num, new TextObject(careerChoiceObject.BelongsToGroup.Name.ToString(), null), null);
				}
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00043720 File Offset: 0x00041920
		public static bool IsValidCareerMissionInteractionBetweenAgents(Agent affectorAgent, Agent affectedAgent)
		{
			bool flag = Campaign.Current == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = affectorAgent == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = Agent.Main == null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = !Hero.MainHero.HasAnyCareer();
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							bool flag6 = affectorAgent.IsMount || affectedAgent.IsMount;
							if (flag6)
							{
								flag2 = false;
							}
							else
							{
								bool flag7 = Hero.MainHero.HasCareer(TORCareers.Necromancer) && affectorAgent.HasAttribute("NecromancerChampion");
								flag2 = flag7 || affectorAgent.BelongsToMainParty() || affectedAgent.BelongsToMainParty();
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000437D0 File Offset: 0x000419D0
		public static void ApplyCareerAbilityCharge(int amount, ChargeType chargeType, AttackTypeMask attackTypeMask, Agent affector = null, Agent affected = null, AttackCollisionData collisionData = default(AttackCollisionData))
		{
			bool flag = Agent.Main == null;
			if (!flag)
			{
				AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
				bool flag2 = component != null;
				if (flag2)
				{
					float num = CareerHelper.CalculateChargeForCareer(chargeType, amount, affector, affected, attackTypeMask, collisionData);
					bool flag3 = num > 0f;
					if (flag3)
					{
						component.CareerAbility.AddCharge(num);
					}
				}
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0004382C File Offset: 0x00041A2C
		public static float CalculateChargeForCareer(ChargeType chargeType, int chargeValue, Agent agent, Agent affected, AttackTypeMask mask, AttackCollisionData collisionData)
		{
			CareerHelper.ChargeCollisionFlag chargeCollisionFlag = CareerHelper.ChargeCollisionFlag.None;
			bool attackBlockedWithShield = collisionData.AttackBlockedWithShield;
			if (attackBlockedWithShield)
			{
				chargeCollisionFlag |= CareerHelper.ChargeCollisionFlag.HitShield;
			}
			bool flag = collisionData.VictimHitBodyPart == BoneBodyPartType.Head || collisionData.VictimHitBodyPart == BoneBodyPartType.Neck;
			if (flag)
			{
				chargeCollisionFlag |= CareerHelper.ChargeCollisionFlag.HeadShot;
			}
			bool flag2 = Hero.MainHero == null || Hero.MainHero.GetCareer() == null;
			float num;
			if (flag2)
			{
				num = 0f;
			}
			else
			{
				CareerObject career = Hero.MainHero.GetCareer();
				float calculatedCareerAbilityCharge = career.GetCalculatedCareerAbilityCharge(agent, affected, chargeType, chargeValue, mask, chargeCollisionFlag);
				bool flag3 = !calculatedCareerAbilityCharge.ApproximatelyEqualsTo(0f, 1E-05f);
				if (flag3)
				{
					num = calculatedCareerAbilityCharge;
				}
				else
				{
					num = 0f;
				}
			}
			return num;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000438D8 File Offset: 0x00041AD8
		public static void ApplyBasicCareerPassives(Hero hero, ref ExplainedNumber number, PassiveEffectType passiveEffectType, bool asFactor = true, CharacterObject characterObject = null)
		{
			List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(passiveEffectType);
			bool flag = cachedChoicesByType.Count <= 0;
			if (!flag)
			{
				if (characterObject == null)
				{
					characterObject = hero.CharacterObject;
				}
				foreach (CareerChoiceObject careerChoiceObject in cachedChoicesByType)
				{
					CareerChoiceObject.PassiveEffect passive = careerChoiceObject.Passive;
					bool flag2 = !passive.IsValidCharacterObject(characterObject);
					if (!flag2)
					{
						bool withFactorFlatSwitch = passive.WithFactorFlatSwitch;
						if (withFactorFlatSwitch)
						{
							asFactor = !asFactor;
						}
						float num = passive.EffectMagnitude;
						TextObject name = careerChoiceObject.BelongsToGroup.Name;
						bool interpretAsPercentage = passive.InterpretAsPercentage;
						if (interpretAsPercentage)
						{
							num /= 100f;
						}
						bool flag3 = asFactor;
						if (flag3)
						{
							number.AddFactor(num, name);
						}
						else
						{
							number.Add(num, name, null);
						}
					}
				}
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000439D4 File Offset: 0x00041BD4
		public static void ApplyCombatCareerPassives(Hero hero, ref ExplainedNumber number, PassiveEffectType passiveEffectType, Agent attacker, Agent victim, bool asFactor = true)
		{
			List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(passiveEffectType);
			foreach (CareerChoiceObject careerChoiceObject in cachedChoicesByType)
			{
				CareerChoiceObject.PassiveEffect passive = careerChoiceObject.Passive;
				bool flag = !passive.IsValidCombatInteraction(attacker, victim, AttackTypeMask.All);
				if (!flag)
				{
					float num = ((passive.DamageProportionTuple != null) ? (passive.DamageProportionTuple.Percent / 100f) : (passive.InterpretAsPercentage ? (passive.EffectMagnitude / 100f) : passive.EffectMagnitude));
					CareerChoiceGroupObject belongsToGroup = careerChoiceObject.BelongsToGroup;
					TextObject textObject = ((belongsToGroup != null) ? belongsToGroup.Name : null) ?? new TextObject(careerChoiceObject.StringId, null);
					if (asFactor)
					{
						number.AddFactor(num, textObject);
					}
					else
					{
						number.Add(num, textObject, null);
					}
				}
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00043AD4 File Offset: 0x00041CD4
		public static void ApplySkillBonusForTroops(ref ExplainedNumber resultNumber, SkillObject skillObject, BasicCharacterObject troopCharacterObject)
		{
			bool flag = troopCharacterObject == null;
			if (!flag)
			{
				List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(PassiveEffectType.TroopSkill);
				foreach (CareerChoiceObject careerChoiceObject in cachedChoicesByType)
				{
					bool flag2 = !careerChoiceObject.Passive.IsValidCharacterObject(troopCharacterObject as CharacterObject);
					if (!flag2)
					{
						string targetEffect = careerChoiceObject.Passive.TargetEffect;
						bool flag3 = !targetEffect.Contains(skillObject.StringId);
						if (!flag3)
						{
							float effectMagnitude = careerChoiceObject.Passive.EffectMagnitude;
							resultNumber.Add(effectMagnitude, careerChoiceObject.BelongsToGroup.Name, null);
						}
					}
				}
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00043B9C File Offset: 0x00041D9C
		public static float[] AddCareerPassivesForDamageValues(Agent attacker, Agent victim, AttackTypeMask attackTypeMask, PropertyMask mask)
		{
			float[] array = new float[8];
			float[] array2;
			if (mask != PropertyMask.Attack)
			{
				if (mask != PropertyMask.Defense)
				{
					array2 = null;
				}
				else
				{
					bool flag = victim.IsHero && victim.IsMainAgent;
					if (flag)
					{
						CareerHelper.ApplyCareerPassivesForDamageValues(attacker, victim, ref array, attackTypeMask, PassiveEffectType.Resistance);
					}
					else
					{
						CareerHelper.ApplyCareerPassivesForDamageValues(attacker, victim, ref array, attackTypeMask, PassiveEffectType.TroopResistance);
					}
					array2 = array;
				}
			}
			else
			{
				bool flag2 = attacker.IsHero && attacker.IsMainAgent;
				if (flag2)
				{
					CareerHelper.ApplyCareerPassivesForDamageValues(attacker, victim, ref array, attackTypeMask, PassiveEffectType.Damage);
				}
				else
				{
					CareerHelper.ApplyCareerPassivesForDamageValues(attacker, victim, ref array, attackTypeMask, PassiveEffectType.TroopDamage);
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00043C3C File Offset: 0x00041E3C
		private static void ApplyCareerPassivesForDamageValues(Agent agent, Agent victim, ref float[] values, AttackTypeMask attackMask, PassiveEffectType type)
		{
			bool flag = type != PassiveEffectType.Damage && type != PassiveEffectType.TroopDamage && type != PassiveEffectType.Resistance && type != PassiveEffectType.TroopResistance;
			if (!flag)
			{
				List<CareerChoiceObject> cachedChoicesByType = CareerHelper.GetCachedChoicesByType(type);
				foreach (CareerChoiceObject careerChoiceObject in cachedChoicesByType)
				{
					bool flag2 = !careerChoiceObject.Passive.IsValidCombatInteraction(agent, victim, attackMask);
					if (!flag2)
					{
						CareerChoiceObject.PassiveEffect passive = careerChoiceObject.Passive;
						AttackTypeMask attackTypeMask = passive.AttackTypeMask;
						bool flag3 = (attackTypeMask & attackMask) == (AttackTypeMask)0;
						if (!flag3)
						{
							DamageType damageType = passive.DamageProportionTuple.DamageType;
							values[(int)damageType] += passive.DamageProportionTuple.Percent / 100f;
						}
					}
				}
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00043D1C File Offset: 0x00041F1C
		public static float CalculateTroopWageCareerPerkEffect(TroopRosterElement troop, CareerChoiceObject careerPerk, out TextObject description)
		{
			description = new TextObject("", null);
			bool flag = careerPerk == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float passiveValue = careerPerk.GetPassiveValue();
				float num2 = (float)(troop.Character.TroopWage * troop.Number) * passiveValue;
				description = careerPerk.BelongsToGroup.Name;
				num = num2;
			}
			return num;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00043D80 File Offset: 0x00041F80
		public static bool IsMagicCapableCareer(CareerObject career)
		{
			bool flag = career == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = career == TORCareers.Mercenary || career == TORCareers.MinorVampire || career == TORCareers.GrailDamsel || career == TORCareers.Necromancer || career == TORCareers.Necrarch;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00043DD4 File Offset: 0x00041FD4
		[return: TupleElementNames(new string[] { "PrayerID", "Rank" })]
		public static List<ValueTuple<string, int>> GetPriestPrayerList(Hero priestHero)
		{
			List<ValueTuple<string, int>> list = new List<ValueTuple<string, int>>();
			HeroExtendedInfo heroExtendedInfo = ((priestHero != null) ? priestHero.GetExtendedInfo() : null);
			bool flag = heroExtendedInfo == null;
			List<ValueTuple<string, int>> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				string text = heroExtendedInfo.AllAttributes.Where((string x) => x.StartsWith("Priest") && !x.Equals("Priest")).FirstOrDefault<string>();
				bool flag2 = text == null;
				if (flag2)
				{
					list2 = list;
				}
				else
				{
					bool flag3 = text == "PriestSigmar";
					if (flag3)
					{
						list.Add(new ValueTuple<string, int>("HealingHand", 2));
						list.Add(new ValueTuple<string, int>("ArmourOfRighteousness", 3));
						list.Add(new ValueTuple<string, int>("Vanquish", 3));
						list.Add(new ValueTuple<string, int>("CometOfSigmar", 4));
						list2 = list;
					}
					else
					{
						bool flag4 = text == "PriestLady";
						if (flag4)
						{
							list.Add(new ValueTuple<string, int>("AuraOfTheLady", 2));
							list.Add(new ValueTuple<string, int>("ShieldOfCombat", 3));
							list.Add(new ValueTuple<string, int>("LadysFavour", 3));
							list.Add(new ValueTuple<string, int>("AerialShield", 4));
							list2 = list;
						}
						else
						{
							bool flag5 = text == "PriestUlric";
							if (flag5)
							{
								list.Add(new ValueTuple<string, int>("UlricsGift", 2));
								list.Add(new ValueTuple<string, int>("HeartOfTheWolf", 3));
								list.Add(new ValueTuple<string, int>("IceStorm", 3));
								list.Add(new ValueTuple<string, int>("SnowKingDecree", 4));
								list2 = list;
							}
							else
							{
								bool flag6 = text == "PriestShallya";
								if (flag6)
								{
									list.Add(new ValueTuple<string, int>("BlessingOfShallya", 2));
									list2 = list;
								}
								else
								{
									list2 = list;
								}
							}
						}
					}
				}
			}
			return list2;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00043F9C File Offset: 0x0004219C
		public static bool PrayerCooldownIsNotShared(this Agent agent)
		{
			Hero hero = agent.GetHero();
			bool flag = hero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = hero.HasCareerChoice("RelentlessFanaticPassive4");
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00043FD8 File Offset: 0x000421D8
		public static CareerButtonBehaviorBase GetCareerButton()
		{
			CareerObject career = Hero.MainHero.GetCareer();
			bool flag = career != null;
			CareerButtonBehaviorBase careerButtonBehaviorBase;
			if (flag)
			{
				careerButtonBehaviorBase = CareerButtons.Instance.GetCareerButton(career);
			}
			else
			{
				careerButtonBehaviorBase = null;
			}
			return careerButtonBehaviorBase;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00044010 File Offset: 0x00042210
		public static string GetButtonSprite()
		{
			CareerObject career = Hero.MainHero.GetCareer();
			bool flag = career == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				CareerButtonBehaviorBase careerButton = CareerHelper.GetCareerButton();
				bool flag2 = careerButton != null;
				if (flag2)
				{
					text = CareerButtons.Instance.GetCareerButton(career).CareerButtonIcon;
				}
				else
				{
					text = "";
				}
			}
			return text;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00044068 File Offset: 0x00042268
		public static void PowerstoneEffectAssignment(Agent agent)
		{
			StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
			ImperialMagisterCareerButtonBehavior imperialMagisterCareerButtonBehavior;
			bool flag;
			if (component != null)
			{
				imperialMagisterCareerButtonBehavior = CareerHelper.GetCareerButton() as ImperialMagisterCareerButtonBehavior;
				flag = imperialMagisterCareerButtonBehavior != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				PowerStone powerstone = imperialMagisterCareerButtonBehavior.GetPowerstone(agent.Character as CharacterObject);
				bool flag3 = powerstone != null;
				if (flag3)
				{
					CareerHelper.AddMissionPermanentEffect(agent, powerstone.EffectId);
				}
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000440C4 File Offset: 0x000422C4
		public static void AddDefaultPermanentMissionEffect(Agent agent, string effectID)
		{
			StatusEffectComponent statusEffectComponent = ((agent != null) ? agent.GetComponent<StatusEffectComponent>() : null);
			bool flag = statusEffectComponent != null;
			if (flag)
			{
				CareerHelper.AddMissionPermanentEffect(agent, effectID);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000440F4 File Offset: 0x000422F4
		private static void AddMissionPermanentEffect(Agent agent, string effectID)
		{
			TriggeredEffectTemplate templateWithId = TriggeredEffectManager.GetTemplateWithId(effectID);
			bool flag = templateWithId == null;
			if (!flag)
			{
				foreach (string text in templateWithId.ImbuedStatusEffects)
				{
					agent.ApplyStatusEffect(text, Agent.Main, 99999f, true, false, false, -1);
				}
				bool flag2 = templateWithId != null && templateWithId.ScriptNameToTrigger != "none";
				if (flag2)
				{
					try
					{
						object obj = Activator.CreateInstance(Type.GetType(templateWithId.ScriptNameToTrigger));
						bool flag3 = obj is ITriggeredScript;
						if (flag3)
						{
							ITriggeredScript triggeredScript = obj as ITriggeredScript;
							triggeredScript.OnTrigger(agent.Position, Agent.Main, new <>z__ReadOnlySingleElementList<Agent>(agent), 9999f);
						}
					}
					catch (Exception)
					{
						TORCommon.Log("Tried to spawn TriggeredScript: " + templateWithId.ScriptNameToTrigger + ", but failed.", LogLevel.Error);
					}
				}
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00044210 File Offset: 0x00042410
		public static bool IsPriestCareer(CareerObject career)
		{
			return career == TORCareers.WarriorPriest || career == TORCareers.WarriorPriestUlric || career == TORCareers.GrailDamsel;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00044240 File Offset: 0x00042440
		public static void RemovePriestAttributes(Hero hero)
		{
			string[] array = new string[] { "Priest", "PriestLady", "PriestSigmar", "PriestUlric", "PriestShallya" };
			foreach (string text in array)
			{
				hero.RemoveAttribute(text);
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0004429C File Offset: 0x0004249C
		public static string GetGodCareerIsDevotedTo(CareerObject careerObject)
		{
			bool flag = careerObject == TORCareers.GrailDamsel;
			string text;
			if (flag)
			{
				text = "cult_of_lady";
			}
			else
			{
				bool flag2 = careerObject == TORCareers.WarriorPriest;
				if (flag2)
				{
					text = "cult_of_sigmar";
				}
				else
				{
					bool flag3 = careerObject == TORCareers.WarriorPriestUlric;
					if (flag3)
					{
						text = "cult_of_ulric";
					}
					else
					{
						text = "-";
					}
				}
			}
			return text;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000442F0 File Offset: 0x000424F0
		public static void RemovePowerstone(List<string> attributes)
		{
			ImperialMagisterCareerButtonBehavior imperialMagisterCareerButtonBehavior = CareerHelper.GetCareerButton() as ImperialMagisterCareerButtonBehavior;
			bool flag = imperialMagisterCareerButtonBehavior != null;
			if (flag)
			{
				List<PowerStone> availablePowerStones = imperialMagisterCareerButtonBehavior.AvailablePowerStones;
				using (List<string>.Enumerator enumerator = attributes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string attribute = enumerator.Current;
						PowerStone powerStone = availablePowerStones.FirstOrDefault((PowerStone x) => x.Id == attribute);
						bool flag2 = powerStone != null;
						if (flag2)
						{
							Hero.MainHero.AddCustomResource("Prestige", powerStone.ScrapPrestigeGain);
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000443A0 File Offset: 0x000425A0
		public static ItemTrait GetTraitForReligion(Hero hero, ReligionObject religionObject)
		{
			ItemTrait itemTrait = ItemTrait.Invalid;
			ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
			bool flag = dominantReligion == null || Hero.MainHero.GetDevotionLevelForReligion(dominantReligion) < DevotionLevel.Fanatic;
			ItemTrait itemTrait2;
			if (flag)
			{
				itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_default");
				itemTrait2 = itemTrait ?? ItemTrait.Invalid;
			}
			else
			{
				string stringId = dominantReligion.StringId;
				string text = stringId;
				if (!(text == "cult_of_sigmar"))
				{
					if (!(text == "cult_of_ulric"))
					{
						if (!(text == "cult_of_taal"))
						{
							if (!(text == "cult_of_manaan"))
							{
								if (text == "cult_of_shallya")
								{
									itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_shallya");
								}
							}
							else
							{
								itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_manaan");
							}
						}
						else
						{
							itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_taal");
						}
					}
					else
					{
						itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_ulric");
					}
				}
				else
				{
					itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == "ca_knight_religion_sigmar");
				}
				itemTrait2 = itemTrait ?? ItemTrait.Invalid;
			}
			return itemTrait2;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00044564 File Offset: 0x00042764
		public static void RemoveCareerRelatedTroopAttributes(MobileParty mobileParty, string troopId, MobilePartyExtendedInfo mobilePartyinfo)
		{
			bool flag = !mobileParty.IsMainParty;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.HasCareer(TORCareers.ImperialMagister);
				if (flag2)
				{
					CareerHelper.RemovePowerstone(mobilePartyinfo.TroopAttributes[troopId]);
				}
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x000445A8 File Offset: 0x000427A8
		public static void PuritySealAssignment(Agent agent)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			KnightOldWorldCareerButtonBehavior knightOldWorldCareerButtonBehavior = CareerHelper.GetCareerButton() as KnightOldWorldCareerButtonBehavior;
			List<KnightPuritySeal> allPuritySeals = knightOldWorldCareerButtonBehavior.GetAllPuritySeals();
			List<string> list;
			partyInfoFor.TroopAttributes.TryGetValue(agent.Character.StringId, out list);
			bool flag = list == null;
			if (!flag)
			{
				foreach (KnightPuritySeal knightPuritySeal in allPuritySeals)
				{
					foreach (string text in list)
					{
						bool flag2 = text == knightPuritySeal.SealId;
						if (flag2)
						{
							bool flag3 = knightPuritySeal.triggeredEffectId != null;
							if (flag3)
							{
								CareerHelper.AddMissionPermanentEffect(agent, knightPuritySeal.triggeredEffectId);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x000446C0 File Offset: 0x000428C0
		public static void UnitRuneAssignment(Agent agent)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			List<string> list;
			partyInfoFor.TroopAttributes.TryGetValue(agent.Character.StringId, out list);
			bool flag = list == null;
			if (!flag)
			{
				List<string> getRuneIds = RunelordCareerButtonBehavior.GetRuneIds;
				foreach (string text in list)
				{
					bool flag2 = getRuneIds.Contains(text);
					if (flag2)
					{
						CareerHelper.AddMissionPermanentEffect(agent, text);
					}
				}
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0004476C File Offset: 0x0004296C
		public static void ExtorsionAssignment(Agent agent)
		{
			MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			List<string> list;
			partyInfoFor.TroopAttributes.TryGetValue(agent.Character.StringId, out list);
			bool flag = list == null;
			if (!flag)
			{
				foreach (string text in list)
				{
					bool flag2 = text == "Extorsion";
					if (flag2)
					{
						string text2 = "greenskin_extorsion_debuff";
						CareerHelper.AddMissionPermanentEffect(agent, text2);
					}
				}
			}
		}

		// Token: 0x04000453 RID: 1107
		private static Dictionary<PassiveEffectType, List<CareerChoiceObject>> _careerChoicesCache;

		// Token: 0x02000403 RID: 1027
		public enum ChargeCollisionFlag
		{
			// Token: 0x04001179 RID: 4473
			None,
			// Token: 0x0400117A RID: 4474
			HitShield,
			// Token: 0x0400117B RID: 4475
			HeadShot
		}
	}
}
