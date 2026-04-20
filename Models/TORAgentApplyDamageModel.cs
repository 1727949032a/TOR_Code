using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000067 RID: 103
	public class TORAgentApplyDamageModel : SandboxAgentApplyDamageModel
	{
		// Token: 0x060002BD RID: 701 RVA: 0x0000FF04 File Offset: 0x0000E104
		public override void DecideMissileWeaponFlags(Agent attackerAgent, in MissionWeapon missileWeapon, ref WeaponFlags missileWeaponFlags)
		{
			base.DecideMissileWeaponFlags(attackerAgent, ref missileWeapon, ref missileWeaponFlags);
			CharacterObject characterObject = attackerAgent.Character as CharacterObject;
			bool flag;
			if (characterObject != null)
			{
				MissionWeapon missionWeapon = missileWeapon;
				flag = !missionWeapon.IsEmpty;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				CharacterObject partyLeaderCharacter = attackerAgent.GetPartyLeaderCharacter();
				MissionWeapon missionWeapon = missileWeapon;
				bool flag3 = (missionWeapon.CurrentUsageItem.WeaponClass == WeaponClass.Cartridge && characterObject.GetPerkValue(TORPerks.GunPowder.PiercingShots)) || (partyLeaderCharacter != null && partyLeaderCharacter.GetPerkValue(TORPerks.GunPowder.PiercingShots));
				if (flag3)
				{
					missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
				}
				bool flag4 = attackerAgent.IsMainAgent && Hero.MainHero.HasAnyCareer();
				if (flag4)
				{
					List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
					bool flag5 = allCareerChoices.Contains("StarfireEssencePassive4");
					if (flag5)
					{
						missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
					}
					missionWeapon = missileWeapon;
					bool flag6 = missionWeapon.CurrentUsageItem.WeaponClass == WeaponClass.Javelin && allCareerChoices.Contains("WardenOfTalsynPassive4");
					if (flag6)
					{
						missileWeaponFlags |= WeaponFlags.MultiplePenetration;
					}
				}
				bool flag7 = attackerAgent.HasAttribute("ShieldPenetration");
				if (flag7)
				{
					missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
				}
				ItemObject itemObject = null;
				missionWeapon = missileWeapon;
				WeaponClass weaponClass = missionWeapon.CurrentUsageItem.WeaponClass;
				WeaponClass weaponClass2 = weaponClass;
				if (weaponClass2 != WeaponClass.Stone && weaponClass2 - WeaponClass.ThrowingAxe > 2)
				{
					bool flag8 = !attackerAgent.WieldedWeapon.IsEmpty;
					if (flag8)
					{
						itemObject = attackerAgent.WieldedWeapon.Item;
					}
				}
				else
				{
					missionWeapon = missileWeapon;
					itemObject = missionWeapon.Item;
				}
				bool flag9 = itemObject != null;
				if (flag9)
				{
					List<ItemTrait> traits = itemObject.GetTraits(attackerAgent);
					bool flag10 = traits.Any(delegate(ItemTrait t)
					{
						StatsTuple statsTuple = t.StatsTuple;
						return statsTuple != null && statsTuple.StatType == ItemTraitStatType.ShieldPenetration;
					});
					if (flag10)
					{
						missileWeaponFlags |= WeaponFlags.CanPenetrateShield;
					}
				}
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000100F0 File Offset: 0x0000E2F0
		public override bool CanWeaponDealSneakAttack(in AttackInformation attackInformation, WeaponComponentData weapon)
		{
			bool flag = base.CanWeaponDealSneakAttack(ref attackInformation, weapon);
			Agent attackerAgent = attackInformation.AttackerAgent;
			bool flag2 = !attackInformation.IsVictimAgentHuman || attackInformation.IsVictimPlayer;
			bool flag3;
			if (flag2)
			{
				flag3 = flag;
			}
			else
			{
				bool flag4 = ((attackInformation.VictimAgentAIStateFlags & Agent.AIStateFlag.Alarmed) == Agent.AIStateFlag.None && attackInformation.VictimAgentFlags.HasAnyFlag(AgentFlag.CanGetAlarmed)) || (!attackInformation.VictimAgentAIStateFlags.HasAllFlags(Agent.AIStateFlag.Alarmed) && !attackInformation.IsAttackerAgentNull && Vec2.DotProduct((attackInformation.AttackerAgentPosition - attackInformation.VictimAgentPosition).AsVec2.Normalized(), attackInformation.VictimAgentMovementDirection) < 0.174f);
				bool flag5 = !flag4;
				if (flag5)
				{
					flag3 = flag;
				}
				else
				{
					bool flag6 = attackerAgent == Agent.Main && Hero.MainHero.HasCareerChoice("ForestStalkerPassive1") && weapon != null;
					if (flag6)
					{
						bool flag7 = weapon.WeaponClass == WeaponClass.Arrow || weapon.WeaponClass == WeaponClass.Javelin || weapon.WeaponClass == WeaponClass.ThrowingAxe || weapon.WeaponClass == WeaponClass.ThrowingKnife;
						if (flag7)
						{
							flag = true;
						}
					}
					flag3 = flag;
				}
			}
			return flag3;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001020C File Offset: 0x0000E40C
		public override MeleeCollisionReaction DecidePassiveAttackCollisionReaction(Agent attacker, Agent defender, bool isFatalHit)
		{
			MeleeCollisionReaction meleeCollisionReaction = base.DecidePassiveAttackCollisionReaction(attacker, defender, isFatalHit);
			bool flag = isFatalHit && attacker.IsMainAgent;
			if (flag)
			{
				bool flag2 = Hero.MainHero.HasCareer(TORCareers.KnightOldWorld) && attacker.HasAttribute("KnightlyStrike") && Hero.MainHero.HasCareerChoice("PathOfViliganceKeystone");
				if (flag2)
				{
					attacker.ApplyStatusEffect("knightly_strike", attacker, 30f, false, false, true, -1);
				}
			}
			bool flag3 = meleeCollisionReaction == MeleeCollisionReaction.Bounced;
			if (flag3)
			{
				bool flag4 = attacker.Character.IsPlayerCharacter || attacker.GetPartyLeaderCharacter() == CharacterObject.PlayerCharacter;
				if (flag4)
				{
					StatusEffectComponent component = attacker.GetComponent<StatusEffectComponent>();
					float num = 0f;
					bool flag5 = component != null;
					if (flag5)
					{
						num = component.GetLanceSteadinessModifier();
					}
					bool flag6 = num <= 0f;
					if (flag6)
					{
						return meleeCollisionReaction;
					}
					float num2 = MBRandom.RandomFloatRanged(0f, 1f);
					bool flag7 = num2 < num;
					if (flag7)
					{
						return MeleeCollisionReaction.SlicedThrough;
					}
				}
			}
			return meleeCollisionReaction;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00010318 File Offset: 0x0000E518
		public override float CalculateShieldDamage(in AttackInformation attackInformation, float baseDamage)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(base.CalculateShieldDamage(ref attackInformation, baseDamage), false, null);
			Agent attackerAgent = attackInformation.AttackerAgent;
			bool flag = attackerAgent == null;
			float num;
			if (flag)
			{
				num = explainedNumber.ResultNumber;
			}
			else
			{
				bool isHero = attackerAgent.IsHero;
				if (isHero)
				{
					bool flag2 = attackerAgent.GetHero() == Hero.MainHero;
					if (flag2)
					{
						AttackTypeMask attackTypeMask = AttackTypeMask.Melee;
						MissionWeapon attackerWeapon = attackInformation.AttackerWeapon;
						WeaponComponentData currentUsageItem = attackerWeapon.CurrentUsageItem;
						bool flag3 = currentUsageItem != null && currentUsageItem.IsRangedWeapon;
						if (flag3)
						{
							attackTypeMask = AttackTypeMask.Ranged;
						}
						CareerHelper.ApplyBasicCareerPassives(attackerAgent.GetHero(), ref explainedNumber, PassiveEffectType.BonusDamageShield, attackTypeMask, true);
					}
					List<ItemTrait> traits = attackerAgent.WieldedWeapon.Item.GetTraits();
					bool flag4 = traits.Count > 0;
					if (flag4)
					{
						foreach (ItemTrait itemTrait in traits.Where(delegate(ItemTrait trait)
						{
							StatsTuple statsTuple = trait.StatsTuple;
							return statsTuple != null && statsTuple.StatType == ItemTraitStatType.ShieldDamage;
						}))
						{
							explainedNumber.AddFactor(itemTrait.StatsTuple.Value / 100f, null);
						}
					}
				}
				num = explainedNumber.ResultNumber;
			}
			return num;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0001046C File Offset: 0x0000E66C
		public static float CalculateCustomMissileDamage(Agent shooterAgent)
		{
			bool flag = shooterAgent == null || shooterAgent.WieldedWeapon.IsEmpty;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				MissionWeapon wieldedWeapon = shooterAgent.WieldedWeapon;
				bool flag2 = wieldedWeapon.CurrentUsageItem == null || wieldedWeapon.Item == null;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					float num2 = (float)wieldedWeapon.GetModifiedThrustDamageForCurrentUsage();
					bool flag3 = wieldedWeapon.Item.StringId.Contains("drake");
					if (flag3)
					{
						num2 *= 0.1f;
						num = num2;
					}
					else
					{
						List<ItemTrait> traits = wieldedWeapon.Item.GetTraits(shooterAgent);
						ItemTrait itemTrait = traits.FirstOrDefault(delegate(ItemTrait t)
						{
							StatsTuple statsTuple = t.StatsTuple;
							return statsTuple != null && statsTuple.StatType == ItemTraitStatType.ScatterShot;
						});
						bool flag4 = itemTrait != null;
						if (flag4)
						{
							num2 *= 0.4f;
						}
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00010558 File Offset: 0x0000E758
		public override bool DecideMountRearedByBlow(Agent attackerAgent, Agent victimAgent, in AttackCollisionData collisionData, WeaponComponentData attackerWeapon, in Blow blow)
		{
			bool flag = base.DecideMountRearedByBlow(attackerAgent, victimAgent, ref collisionData, attackerWeapon, ref blow);
			bool flag2 = victimAgent.RiderAgent != null && victimAgent.RiderAgent.HasAttribute("HorseSteady");
			return !flag2 && flag;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000105A0 File Offset: 0x0000E7A0
		public override float ApplyGeneralDamageModifiers(in AttackInformation attackInformation, in AttackCollisionData collisionData, float baseDamage)
		{
			float num = base.ApplyGeneralDamageModifiers(ref attackInformation, ref collisionData, baseDamage);
			Agent agent;
			if (!attackInformation.IsAttackerAgentMount)
			{
				agent = attackInformation.AttackerAgent;
			}
			else
			{
				Agent attackerAgent = attackInformation.AttackerAgent;
				agent = ((attackerAgent != null) ? attackerAgent.RiderAgent : null);
			}
			Agent agent2 = agent;
			Agent agent3;
			if (!attackInformation.IsVictimAgentMount)
			{
				agent3 = attackInformation.VictimAgent;
			}
			else
			{
				Agent victimAgent = attackInformation.VictimAgent;
				agent3 = ((victimAgent != null) ? victimAgent.RiderAgent : null);
			}
			Agent agent4 = agent3;
			bool flag = agent2 == null || agent4 == null;
			float num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				bool flag2 = !agent2.IsHuman || !agent4.IsHuman;
				if (flag2)
				{
					num2 = num;
				}
				else
				{
					bool flag3 = agent2 == agent4;
					if (flag3)
					{
						num2 = num;
					}
					else
					{
						bool flag4 = Mission.Current.IsArenaMission();
						if (flag4)
						{
							num2 = num;
						}
						else
						{
							AttackCollisionData attackCollisionData = collisionData;
							AttackTypeMask attackTypeMask = (attackCollisionData.IsMissile ? AttackTypeMask.Ranged : AttackTypeMask.Melee);
							AgentPropertyContainer agentPropertyContainer = this.CreateAgentPropertyContainer(agent2, PropertyMask.Attack, attackTypeMask);
							AgentPropertyContainer agentPropertyContainer2 = this.CreateAgentPropertyContainer(agent4, PropertyMask.Defense, attackTypeMask);
							float[] damageProportions = agentPropertyContainer.DamageProportions;
							float[] damagePercentages = agentPropertyContainer.DamagePercentages;
							float[] additionalDamagePercentages = agentPropertyContainer.AdditionalDamagePercentages;
							float[] resistancePercentages = agentPropertyContainer2.ResistancePercentages;
							bool flag5 = agent2.Team == agent4.Team;
							TORDamageHelper.ApplyCareerPassives(agent2, agent4, attackTypeMask, additionalDamagePercentages, resistancePercentages);
							bool flag6 = Game.Current.GameType is Campaign && agent2.IsMainAgent;
							if (flag6)
							{
								bool flag7 = attackTypeMask == AttackTypeMask.Ranged && Hero.MainHero.HasCareer(TORCareers.Waywatcher);
								if (flag7)
								{
									bool flag8 = Hero.MainHero.HasCareerChoice("HailOfArrowsPassive4");
									if (flag8)
									{
										CareerPerkMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<CareerPerkMissionBehavior>();
										bool flag9 = missionBehavior != null;
										if (flag9)
										{
											damageProportions[2] += 0.01f * missionBehavior.CareerMissionVariables[0];
										}
									}
								}
								bool flag10 = attackTypeMask == AttackTypeMask.Melee && Hero.MainHero.HasCareer(TORCareers.Slayer);
								if (flag10)
								{
									CareerPerkMissionBehavior missionBehavior2 = Mission.Current.GetMissionBehavior<CareerPerkMissionBehavior>();
									bool flag11 = missionBehavior2 != null;
									if (flag11)
									{
										damageProportions[1] += 0.01f * missionBehavior2.CareerMissionVariables[0];
										bool flag12 = Hero.MainHero.HasCareerChoice("BaneOfChaosKeystone");
										if (flag12)
										{
											resistancePercentages[1] += 0.001f * missionBehavior2.CareerMissionVariables[0];
										}
									}
								}
							}
							float[] array;
							float num3 = TORDamageHelper.CalculateDamageWithProportions(num, damageProportions, damagePercentages, additionalDamagePercentages, resistancePercentages, out array);
							float num4 = this.CalculateWardSaveFactor(agent2, agent4, resistancePercentages, flag5);
							num3 *= num4;
							num2 = num3;
						}
					}
				}
			}
			return num2;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00010810 File Offset: 0x0000EA10
		public override bool DecideAgentShrugOffBlow(Agent victimAgent, in AttackCollisionData collisionData, in Blow blow)
		{
			bool flag = base.DecideAgentShrugOffBlow(victimAgent, ref collisionData, ref blow);
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				flag3 = true;
			}
			else
			{
				bool flag4 = victimAgent.HasAttribute("Unstoppable");
				if (flag4)
				{
					flag3 = true;
				}
				else
				{
					bool flag5 = victimAgent.IsDamageShruggedOff(blow.InflictedDamage);
					if (flag5)
					{
						flag3 = true;
					}
					else
					{
						AttackCollisionData attackCollisionData = collisionData;
						bool flag6 = attackCollisionData.IsMissile && victimAgent.IsMainAgent && Hero.MainHero.HasCareer(TORCareers.Waywatcher);
						if (flag6)
						{
							bool flag7 = Hero.MainHero.HasCareerChoice("HailOfArrowsPassive3");
							if (flag7)
							{
								return true;
							}
						}
						flag3 = false;
					}
				}
			}
			return flag3;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000108AC File Offset: 0x0000EAAC
		public AgentPropertyContainer CreateAgentPropertyContainer(Agent agent, PropertyMask propertyMask, AttackTypeMask attackTypeMask)
		{
			bool isMount = agent.IsMount;
			AgentPropertyContainer agentPropertyContainer;
			if (isMount)
			{
				agentPropertyContainer = AgentPropertyContainer.InitNew();
			}
			else
			{
				bool flag = Mission.Current.IsArenaMission();
				if (flag)
				{
					agentPropertyContainer = AgentPropertyContainer.InitNew();
				}
				else
				{
					bool isHero = agent.IsHero;
					float[] array;
					float[] array2;
					float[] array3;
					float[] array4;
					if (isHero)
					{
						this.AssignCharacterProperties(agent, propertyMask, attackTypeMask, out array, out array2, out array3, out array4);
					}
					else
					{
						this.AssignUnitProperties(agent, propertyMask, attackTypeMask, out array, out array2, out array3, out array4);
					}
					this.AddPerkEffectsToAgentProperties(agent, propertyMask, attackTypeMask, ref array, ref array2, ref array4, ref array3);
					AgentPropertyContainer agentPropertyContainer2 = new AgentPropertyContainer(array, array2, array3, array4);
					agentPropertyContainer = agentPropertyContainer2;
				}
			}
			return agentPropertyContainer;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00010944 File Offset: 0x0000EB44
		public void AssignCharacterProperties(Agent agent, PropertyMask propertyMask, AttackTypeMask attackTypeMask, out float[] damageProportions, out float[] damageAmplifications, out float[] damageResistances, out float[] additionalDamagePercentages)
		{
			damageProportions = new float[8];
			damageAmplifications = new float[8];
			damageResistances = new float[8];
			additionalDamagePercentages = new float[8];
			StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
			bool flag = propertyMask == PropertyMask.Attack || propertyMask == PropertyMask.All;
			if (flag)
			{
				List<ItemTrait> list = new List<ItemTrait>();
				List<ItemObject> characterEquipment = agent.Character.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.ArmorItemEndSlot);
				foreach (ItemObject itemObject in characterEquipment)
				{
					bool flag2 = itemObject.HasAnyTrait();
					if (flag2)
					{
						list.AddRange(itemObject.GetTraits(agent));
					}
				}
				foreach (ItemTrait itemTrait in list)
				{
					AmplifierTuple amplifierTuple = itemTrait.AmplifierTuple;
					bool flag3 = amplifierTuple != null;
					if (flag3)
					{
						damageAmplifications[(int)amplifierTuple.AmplifiedDamageType] += amplifierTuple.DamageAmplifier;
					}
					DamageProportionTuple additionalDamageTuple = itemTrait.AdditionalDamageTuple;
					bool flag4 = additionalDamageTuple != null;
					if (flag4)
					{
						additionalDamagePercentages[(int)additionalDamageTuple.DamageType] += additionalDamageTuple.Percent;
					}
				}
				bool flag5 = component != null;
				if (flag5)
				{
					float[] amplifiers = component.GetAmplifiers(attackTypeMask);
					for (int i = 0; i < damageAmplifications.Length; i++)
					{
						damageAmplifications[i] += amplifiers[i];
					}
				}
				bool flag6 = attackTypeMask == AttackTypeMask.Ranged;
				if (flag6)
				{
					bool flag7 = agent.WieldedWeapon.Item != null;
					if (flag7)
					{
						Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.ShooterAgent == agent);
						ItemObject itemObject2 = ((missile != null) ? missile.Weapon.Item : null);
						bool flag8 = itemObject2 != null;
						if (flag8)
						{
							ItemObject item = agent.WieldedWeapon.Item;
							List<ItemTrait> traits = itemObject2.GetTraits();
							List<ItemTrait> traits2 = item.GetTraits(agent);
							List<ItemTrait> list2 = new List<ItemTrait>(traits.Count + traits2.Count);
							list2.AddRange(traits);
							list2.AddRange(traits2);
							List<ItemTrait> list3 = list2;
							foreach (ItemTrait itemTrait2 in list3)
							{
								AmplifierTuple amplifierTuple2 = itemTrait2.AmplifierTuple;
								bool flag9 = amplifierTuple2 != null;
								if (flag9)
								{
									damageAmplifications[(int)amplifierTuple2.AmplifiedDamageType] += amplifierTuple2.DamageAmplifier;
								}
								DamageProportionTuple additionalDamageTuple2 = itemTrait2.AdditionalDamageTuple;
								bool flag10 = additionalDamageTuple2 != null;
								if (flag10)
								{
									additionalDamagePercentages[(int)additionalDamageTuple2.DamageType] += additionalDamageTuple2.Percent;
								}
							}
							List<DamageProportionTuple> damageProportions2 = itemObject2.GetTorSpecificData().DamageProportions;
							List<DamageProportionTuple> list4 = damageProportions2;
							bool flag11 = list4 != null;
							if (flag11)
							{
								foreach (DamageProportionTuple damageProportionTuple in list4)
								{
									damageProportions[(int)damageProportionTuple.DamageType] = damageProportionTuple.Percent;
								}
							}
						}
					}
					else
					{
						damageProportions[1] = 1f;
					}
				}
				bool flag12 = attackTypeMask == AttackTypeMask.Melee;
				if (flag12)
				{
					bool flag13 = agent.WieldedWeapon.Item != null;
					if (flag13)
					{
						ItemObject item2 = agent.WieldedWeapon.Item;
						ItemObject item3 = agent.WieldedOffhandWeapon.Item;
						List<ItemTrait> list5 = new List<ItemTrait>();
						list5.AddRange(item2.GetTraits(agent));
						bool flag14 = item3 != null;
						if (flag14)
						{
							list5.AddRange(item3.GetTraits());
						}
						foreach (ItemTrait itemTrait3 in list5)
						{
							AmplifierTuple amplifierTuple3 = itemTrait3.AmplifierTuple;
							bool flag15 = amplifierTuple3 != null;
							if (flag15)
							{
								damageAmplifications[(int)amplifierTuple3.AmplifiedDamageType] += amplifierTuple3.DamageAmplifier;
							}
							DamageProportionTuple additionalDamageTuple3 = itemTrait3.AdditionalDamageTuple;
							bool flag16 = additionalDamageTuple3 != null;
							if (flag16)
							{
								additionalDamagePercentages[(int)additionalDamageTuple3.DamageType] += additionalDamageTuple3.Percent;
							}
						}
						List<DamageProportionTuple> damageProportions3 = item2.GetTorSpecificData().DamageProportions;
						bool flag17 = damageProportions3 != null;
						if (flag17)
						{
							foreach (DamageProportionTuple damageProportionTuple2 in damageProportions3)
							{
								damageProportions[(int)damageProportionTuple2.DamageType] = damageProportionTuple2.Percent;
							}
						}
					}
					else
					{
						damageProportions[1] = 1f;
					}
				}
				bool flag18 = attackTypeMask == AttackTypeMask.Spell;
				if (flag18)
				{
					bool flag19 = !agent.WieldedOffhandWeapon.IsEmpty && agent.WieldedOffhandWeapon.Item != null && agent.WieldedOffhandWeapon.Item.StringId.Contains("staff");
					if (flag19)
					{
						List<ItemTrait> traits3 = agent.WieldedOffhandWeapon.Item.GetTraits();
						foreach (ItemTrait itemTrait4 in traits3)
						{
							AmplifierTuple amplifierTuple4 = itemTrait4.AmplifierTuple;
							bool flag20 = amplifierTuple4 != null;
							if (flag20)
							{
								damageAmplifications[(int)amplifierTuple4.AmplifiedDamageType] += amplifierTuple4.DamageAmplifier;
							}
							DamageProportionTuple additionalDamageTuple4 = itemTrait4.AdditionalDamageTuple;
							bool flag21 = additionalDamageTuple4 != null;
							if (flag21)
							{
								additionalDamagePercentages[(int)additionalDamageTuple4.DamageType] += additionalDamageTuple4.Percent;
							}
						}
					}
				}
			}
			bool flag22 = propertyMask == PropertyMask.Defense || propertyMask == PropertyMask.All;
			if (flag22)
			{
				List<ItemTrait> list6 = new List<ItemTrait>();
				List<ItemObject> characterEquipment2 = agent.Character.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.ArmorItemEndSlot);
				foreach (ItemObject itemObject3 in characterEquipment2)
				{
					bool flag23 = itemObject3.HasAnyTrait();
					if (flag23)
					{
						list6.AddRange(itemObject3.GetTraits(agent));
					}
				}
				foreach (ItemTrait itemTrait5 in list6)
				{
					ResistanceTuple resistanceTuple = itemTrait5.ResistanceTuple;
					bool flag24 = resistanceTuple == null;
					if (!flag24)
					{
						damageResistances[(int)resistanceTuple.ResistedDamageType] += resistanceTuple.ReductionPercent;
					}
				}
				bool flag25 = component != null;
				if (flag25)
				{
					float[] resistances = agent.GetComponent<StatusEffectComponent>().GetResistances(attackTypeMask);
					for (int j = 0; j < damageResistances.Length; j++)
					{
						damageResistances[j] += resistances[j];
					}
				}
				bool flag26 = agent.WieldedWeapon.Item != null;
				if (flag26)
				{
					List<ItemTrait> list7 = new List<ItemTrait>();
					ItemObject item4 = agent.WieldedWeapon.Item;
					ItemObject item5 = agent.WieldedOffhandWeapon.Item;
					list7.AddRange(item4.GetTraits());
					bool flag27 = item5 != null;
					if (flag27)
					{
						list7.AddRange(item5.GetTraits());
					}
					foreach (ItemTrait itemTrait6 in list7)
					{
						ResistanceTuple resistanceTuple2 = itemTrait6.ResistanceTuple;
						bool flag28 = resistanceTuple2 == null;
						if (!flag28)
						{
							damageResistances[(int)resistanceTuple2.ResistedDamageType] += resistanceTuple2.ReductionPercent;
						}
					}
				}
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000111FC File Offset: 0x0000F3FC
		public void AddPerkEffectsToAgentProperties(Agent agent, PropertyMask mask, AttackTypeMask attackMask, ref float[] propotions, ref float[] damageAmps, ref float[] damageBonuses, ref float[] resistances)
		{
			CharacterObject characterObject = agent.Character as CharacterObject;
			CharacterObject captainCharacter = agent.GetCaptainCharacter();
			CharacterObject partyLeaderCharacter = agent.GetPartyLeaderCharacter();
			MobileParty originMobileParty = agent.GetOriginMobileParty();
			bool flag = originMobileParty != null && originMobileParty.HasAnyActiveBlessing();
			if (flag)
			{
				bool flag2 = originMobileParty.HasBlessing("cult_of_manaan");
				if (flag2)
				{
					damageBonuses[5] += 0.1f;
				}
				bool flag3 = originMobileParty.HasBlessing("cult_of_asuryan");
				if (flag3)
				{
					damageBonuses[3] += 0.1f;
				}
				bool flag4 = attackMask == AttackTypeMask.Ranged && originMobileParty.HasBlessing("cult_of_kurnous");
				if (flag4)
				{
					damageBonuses[1] += 0.1f;
				}
				bool flag5 = originMobileParty.HasBlessing("cult_of_vaul");
				if (flag5)
				{
					resistances[1] += 0.1f;
				}
				bool flag6 = attackMask == AttackTypeMask.Melee && originMobileParty.HasBlessing("cult_of_gork");
				if (flag6)
				{
					damageBonuses[1] += 0.1f;
				}
				bool flag7 = originMobileParty.HasBlessing("cult_of_mork");
				if (flag7)
				{
					damageBonuses[3] += 0.1f;
				}
				bool flag8 = originMobileParty.HasBlessing("cult_of_grimnir");
				if (flag8)
				{
					damageBonuses[1] += 0.15f;
				}
				bool flag9 = originMobileParty.HasBlessing("cult_of_valaya");
				if (flag9)
				{
					resistances[7] += 0.05f;
				}
			}
			ItemObject item = agent.WieldedWeapon.Item;
			bool flag10 = partyLeaderCharacter != null && partyLeaderCharacter.Culture.StringId == "aserai" && (mask == PropertyMask.Attack || mask == PropertyMask.All);
			if (flag10)
			{
				bool flag11 = partyLeaderCharacter.HasAttribute("Waaagh0");
				if (flag11)
				{
					damageBonuses[1] -= 0.2f;
				}
				else
				{
					bool flag12 = partyLeaderCharacter.HasAttribute("Waaagh1");
					if (flag12)
					{
						damageBonuses[1] -= 0.1f;
					}
					else
					{
						bool flag13 = partyLeaderCharacter.HasAttribute("Waaagh2");
						if (flag13)
						{
							damageBonuses[1] += 0.1f;
						}
						else
						{
							bool flag14 = partyLeaderCharacter.HasAttribute("Waaagh3");
							if (flag14)
							{
								damageBonuses[1] += 0.2f;
							}
						}
					}
				}
			}
			bool flag15 = characterObject != null;
			if (flag15)
			{
				bool flag16 = mask == PropertyMask.Attack || mask == PropertyMask.All;
				if (flag16)
				{
					bool flag17 = captainCharacter != null && captainCharacter.GetPerkValue(TORPerks.Spellcraft.ArcaneLink);
					if (flag17)
					{
						damageBonuses[2] += TORPerks.Spellcraft.ArcaneLink.SecondaryBonus;
					}
					bool flag18 = partyLeaderCharacter != null && partyLeaderCharacter.GetPerkValue(TORPerks.Faith.Superstitious) && characterObject.IsReligiousUnit();
					if (flag18)
					{
						damageBonuses[1] += TORPerks.Faith.Superstitious.SecondaryBonus;
					}
					bool flag19 = item != null && item.HasWeaponComponent && item.IsSpecialAmmunitionItem() && attackMask.HasAnyFlag(AttackTypeMask.Ranged);
					if (flag19)
					{
						bool flag20 = captainCharacter != null && captainCharacter.GetPerkValue(TORPerks.GunPowder.PackItIn);
						if (flag20)
						{
							propotions[3] = propotions[1];
							propotions[1] = 0f;
						}
					}
				}
				bool flag21 = mask == PropertyMask.Defense || mask == PropertyMask.All;
				if (flag21)
				{
					bool flag22 = partyLeaderCharacter != null && partyLeaderCharacter.GetPerkValue(TORPerks.Faith.Imperturbable) && characterObject.IsReligiousUnit();
					if (flag22)
					{
						resistances[1] += TORPerks.Faith.Imperturbable.SecondaryBonus;
					}
					bool flag23 = agent.BelongsToMainParty() && partyLeaderCharacter != null && partyLeaderCharacter.HasAttribute("DwarfBrewersIII");
					if (flag23)
					{
						bool flag24 = characterObject.StringId.Contains("tor_dw_ranger");
						if (flag24)
						{
							resistances[1] += 0.15f;
						}
					}
				}
			}
			bool flag25 = agent.IsHero && agent.BelongsToMainParty();
			if (flag25)
			{
				bool flag26 = Hero.MainHero.HasCareer(TORCareers.Spellsinger);
				if (flag26)
				{
					bool flag27 = Hero.MainHero.HasCareerChoice("FuryOfTheForestPassive1");
					if (flag27)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("FuryOfTheForestPassive1");
						List<Hero> memberHeroes = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
						bool flag28 = memberHeroes.Any((Hero x) => x.HasKnownLore("DarkMagic") && x.CharacterObject.IsElf());
						if (flag28)
						{
							damageBonuses[2] += choice.GetPassiveValue();
						}
					}
					bool flag29 = Hero.MainHero.HasCareerChoice("FuryOfTheForestPassive2");
					if (flag29)
					{
						CareerChoiceObject choice2 = TORCareerChoices.GetChoice("FuryOfTheForestPassive2");
						List<Hero> memberHeroes2 = Hero.MainHero.PartyBelongedTo.GetMemberHeroes();
						bool flag30 = memberHeroes2.Any((Hero x) => x.HasKnownLore("HighMagic") && x.CharacterObject.IsElf());
						if (flag30)
						{
							resistances[7] += choice2.GetPassiveValue();
						}
					}
				}
			}
			bool flag31 = agent != Agent.Main;
			if (!flag31)
			{
				bool flag32 = Hero.MainHero.HasAttribute("WEDurthuSymbol");
				if (flag32)
				{
					resistances[3] -= 0.2f;
				}
				List<string> allCareerChoices = Agent.Main.GetHero().GetAllCareerChoices();
				bool flag33 = mask == PropertyMask.Attack && attackMask == AttackTypeMask.Melee;
				if (flag33)
				{
					bool flag34 = allCareerChoices.Contains("HuntTheWickedPassive3");
					if (flag34)
					{
						List<ItemObject> characterEquipment = agent.Character.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3);
						CareerChoiceObject choice3 = TORCareerChoices.GetChoice("HuntTheWickedPassive3");
						foreach (ItemObject itemObject in characterEquipment)
						{
							foreach (WeaponComponentData weaponComponentData in itemObject.Weapons)
							{
								bool isRangedWeapon = weaponComponentData.IsRangedWeapon;
								if (isRangedWeapon)
								{
									damageBonuses[1] += choice3.GetPassiveValue();
								}
							}
						}
					}
					bool flag35 = allCareerChoices.Contains("FuryOfWarPassive1");
					if (flag35)
					{
						List<ItemObject> characterEquipment2 = agent.Character.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3);
						CareerChoiceObject choice4 = TORCareerChoices.GetChoice("FuryOfWarPassive1");
						foreach (ItemObject itemObject2 in characterEquipment2)
						{
							foreach (WeaponComponentData weaponComponentData2 in itemObject2.Weapons)
							{
								bool isMeleeWeapon = weaponComponentData2.IsMeleeWeapon;
								if (isMeleeWeapon)
								{
									damageBonuses[1] += choice4.GetPassiveValue();
								}
							}
						}
					}
				}
				bool flag36 = mask == PropertyMask.Defense && (attackMask == AttackTypeMask.Melee || attackMask == AttackTypeMask.Ranged);
				if (flag36)
				{
					bool flag37 = allCareerChoices.Contains("RunesOfTheWhiteWolfPassive1");
					if (flag37)
					{
						List<ItemObject> characterEquipment3 = agent.Character.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.NumAllWeaponSlots);
						characterEquipment3.AddRange(agent.Character.GetCharacterEquipment(EquipmentIndex.Cape, EquipmentIndex.Cape));
						CareerChoiceObject choice5 = TORCareerChoices.GetChoice("RunesOfTheWhiteWolfPassive1");
						bool flag38 = !characterEquipment3.IsEmpty<ItemObject>();
						if (flag38)
						{
							foreach (ItemObject itemObject3 in characterEquipment3)
							{
								bool flag39 = itemObject3.StringId.Contains("wolf") || itemObject3.StringId.Contains("cape_kotww");
								if (flag39)
								{
									resistances[7] += choice5.GetPassiveValue();
									break;
								}
							}
						}
					}
				}
				bool flag40 = agent.Character.HasAttribute("NecromancerChampion");
				if (flag40)
				{
					bool flag41 = attackMask == AttackTypeMask.Melee && mask == PropertyMask.Attack;
					if (flag41)
					{
						bool flag42 = agent.Controller == AgentControllerType.Player;
						if (flag42)
						{
							bool flag43 = mask == PropertyMask.Attack && agent.Character.HasAttribute("NecromancerChampion") && allCareerChoices.Contains("LiberMortisKeystone");
							if (flag43)
							{
								CareerChoiceObject choice6 = TORCareerChoices.GetChoice("LiberMortisKeystone");
								damageBonuses[1] += choice6.GetPassiveValue();
							}
							bool flag44 = mask == PropertyMask.Attack && agent.Character.HasAttribute("NecromancerChampion") && allCareerChoices.Contains("BooksOfNagashKeystone");
							if (flag44)
							{
								CareerChoiceObject choice7 = TORCareerChoices.GetChoice("BooksOfNagashKeystone");
								damageBonuses[2] += choice7.GetPassiveValue();
							}
						}
					}
					bool flag45 = mask == PropertyMask.Defense && allCareerChoices.Contains("BookofWsoranKeystone");
					if (flag45)
					{
						CareerChoiceObject choice8 = TORCareerChoices.GetChoice("BookofWsoranKeystone");
						resistances[7] += choice8.GetPassiveValue();
					}
				}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00011B14 File Offset: 0x0000FD14
		public void AssignUnitProperties(Agent agent, PropertyMask propertyMask, AttackTypeMask attackTypeMask, out float[] damageProportions, out float[] damageAmplifications, out float[] damageResistances, out float[] additionalDamagePercentages)
		{
			damageProportions = new float[8];
			damageAmplifications = new float[8];
			damageResistances = new float[8];
			additionalDamagePercentages = new float[8];
			StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
			bool flag = propertyMask == PropertyMask.Attack || propertyMask == PropertyMask.All;
			if (flag)
			{
				List<DamageProportionTuple> unitDamageProportions = agent.Character.GetUnitDamageProportions();
				foreach (DamageProportionTuple damageProportionTuple in unitDamageProportions)
				{
					damageProportions[(int)damageProportionTuple.DamageType] = damageProportionTuple.Percent;
				}
				List<AmplifierTuple> attackProperties = agent.Character.GetAttackProperties();
				foreach (AmplifierTuple amplifierTuple in attackProperties)
				{
					damageAmplifications[(int)amplifierTuple.AmplifiedDamageType] += amplifierTuple.DamageAmplifier;
				}
				ItemTraitAgentComponent component2 = agent.GetComponent<ItemTraitAgentComponent>();
				List<ItemTrait> list = ((component2 != null) ? component2.GetDynamicTraits(agent.WieldedWeapon.Item) : null);
				foreach (ItemTrait itemTrait in list)
				{
					AmplifierTuple amplifierTuple2 = itemTrait.AmplifierTuple;
					bool flag2 = amplifierTuple2 != null;
					if (flag2)
					{
						damageAmplifications[(int)amplifierTuple2.AmplifiedDamageType] += amplifierTuple2.DamageAmplifier;
					}
					DamageProportionTuple additionalDamageTuple = itemTrait.AdditionalDamageTuple;
					bool flag3 = additionalDamageTuple != null;
					if (flag3)
					{
						additionalDamagePercentages[(int)additionalDamageTuple.DamageType] += additionalDamageTuple.Percent;
					}
				}
				bool flag4 = component != null;
				if (flag4)
				{
					float[] amplifiers = agent.GetComponent<StatusEffectComponent>().GetAmplifiers(attackTypeMask);
					for (int i = 0; i < damageAmplifications.Length; i++)
					{
						damageAmplifications[i] += amplifiers[i];
					}
				}
			}
			bool flag5 = propertyMask == PropertyMask.Defense || propertyMask == PropertyMask.All;
			if (flag5)
			{
				List<ResistanceTuple> defenseProperties = agent.Character.GetDefenseProperties();
				foreach (ResistanceTuple resistanceTuple in defenseProperties)
				{
					damageResistances[(int)resistanceTuple.ResistedDamageType] += resistanceTuple.ReductionPercent;
				}
				ItemTraitAgentComponent component3 = agent.GetComponent<ItemTraitAgentComponent>();
				List<ItemTrait> list2 = ((component3 != null) ? component3.GetDynamicTraits(agent.WieldedWeapon.Item) : null);
				foreach (ItemTrait itemTrait2 in list2)
				{
					ResistanceTuple resistanceTuple2 = itemTrait2.ResistanceTuple;
					bool flag6 = resistanceTuple2 != null;
					if (flag6)
					{
						damageResistances[(int)resistanceTuple2.ResistedDamageType] += resistanceTuple2.ReductionPercent;
					}
				}
				bool flag7 = component == null;
				if (flag7)
				{
					float[] resistances = agent.GetComponent<StatusEffectComponent>().GetResistances(attackTypeMask);
					for (int j = 0; j < damageResistances.Length; j++)
					{
						damageResistances[j] += resistances[j];
					}
				}
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00011E88 File Offset: 0x00010088
		public float CalculateWardSaveFactor(Agent attacker, Agent victim, float[] resistances, bool friendlyFire)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			CharacterObject characterObject = victim.Character as CharacterObject;
			bool flag = characterObject != null;
			if (flag)
			{
				bool flag2 = resistances[7] > 0f;
				if (flag2)
				{
					explainedNumber.AddFactor(-resistances[7], null);
				}
				bool perkValue = characterObject.GetPerkValue(TORPerks.Spellcraft.Dampener);
				if (perkValue)
				{
					explainedNumber.AddFactor(TORPerks.Spellcraft.Dampener.SecondaryBonus, null);
				}
				SkillHelper.AddSkillBonusForCharacter(TORSkillEffects.FaithWardSave, characterObject, ref explainedNumber);
			}
			bool flag3 = friendlyFire && !attacker.IsMainAgent && characterObject.IsDwarf();
			if (flag3)
			{
				explainedNumber.AddFactor(-0.9f, null);
			}
			explainedNumber.LimitMax(1f, null);
			bool flag4 = !friendlyFire;
			if (flag4)
			{
				explainedNumber.LimitMin(0.11f);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00011F6C File Offset: 0x0001016C
		public bool ShouldCutThrough(AttackCollisionData collisionData, Agent attacker, Agent victim)
		{
			bool flag = attacker.IsHero && attacker.WieldedWeapon.Item.HasAnyTrait();
			if (flag)
			{
				List<ItemTrait> traits = attacker.WieldedWeapon.Item.GetTraits();
				bool flag2 = traits.AnyQ(delegate(ItemTrait trait)
				{
					StatsTuple statsTuple = trait.StatsTuple;
					return statsTuple != null && statsTuple.StatType == ItemTraitStatType.Cleave;
				});
				if (flag2)
				{
					return true;
				}
			}
			return attacker.HasAttribute("Slice");
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00012000 File Offset: 0x00010200
		public override float CalculateRemainingMomentum(float originalMomentum, in Blow b, in AttackCollisionData collisionData, Agent attacker, Agent victim, in MissionWeapon attackerWeapon, bool isCrushThrough)
		{
			bool flag = isCrushThrough || this.ShouldCutThrough(collisionData, attacker, victim);
			float num;
			if (flag)
			{
				num = originalMomentum * 0.3f;
			}
			else
			{
				num = base.CalculateRemainingMomentum(originalMomentum, ref b, ref collisionData, attacker, victim, ref attackerWeapon, isCrushThrough);
			}
			return num;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00012054 File Offset: 0x00010254
		private static float CalculateExtraCtbSkillGrowthRate()
		{
			int num = 170;
			bool flag = num <= 0;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = MBMath.ClampFloat(0.5f, 0.001f, 0.999f);
				num2 = (float)(-(float)Math.Log(1.0 - (double)num3) / (double)num);
			}
			return num2;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000120AC File Offset: 0x000102AC
		private static float CalculateExtraCtbOverheadChanceFromSkillDiff(int attackerSkillValue, int defenderSkillValue)
		{
			int num = attackerSkillValue - defenderSkillValue;
			bool flag = num <= 30;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				int num3 = num - 30;
				int num4 = 170;
				bool flag2 = num4 <= 0;
				if (flag2)
				{
					num2 = 0f;
				}
				else
				{
					float num5 = 1f - (float)Math.Exp((double)((float)(-(float)num3) * TORAgentApplyDamageModel.ExtraCtbSkillGrowthRate));
					float num6 = 1f - (float)Math.Exp((double)((float)(-(float)num4) * TORAgentApplyDamageModel.ExtraCtbSkillGrowthRate));
					bool flag3 = num6 <= 0f;
					if (flag3)
					{
						num2 = 0f;
					}
					else
					{
						float num7 = num5 / num6;
						float num8 = 0.5f * num7;
						num2 = MBMath.ClampFloat(num8, 0f, 1f);
					}
				}
			}
			return num2;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00012170 File Offset: 0x00010370
		private static float CalculateExtraCtbEnergyFactor(float totalAttackEnergy, float threshold)
		{
			float num = threshold * 0.27f;
			float num2 = (totalAttackEnergy - threshold) / num;
			return MBMath.ClampFloat(num2, 0f, 1f);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000121A0 File Offset: 0x000103A0
		public override bool DecideCrushedThrough(Agent attackerAgent, Agent defenderAgent, float totalAttackEnergy, Agent.UsageDirection attackDirection, StrikeType strikeType, WeaponComponentData defendItem, bool isPassiveUsage)
		{
			bool flag = defendItem != null && defendItem.IsShield;
			bool flag2 = attackerAgent != null && attackerAgent.HasAttribute("MonsterAttack");
			bool flag4;
			if (flag2)
			{
				bool flag3 = defendItem == null || !defendItem.IsShield;
				if (flag3)
				{
					flag4 = true;
				}
				else
				{
					EquipmentIndex equipmentIndex = attackerAgent.GetOffhandWieldedItemIndex();
					bool flag5 = equipmentIndex == EquipmentIndex.None;
					if (flag5)
					{
						equipmentIndex = attackerAgent.GetPrimaryWieldedItemIndex();
					}
					bool flag6 = ((equipmentIndex != EquipmentIndex.None) ? attackerAgent.Equipment[equipmentIndex].CurrentUsageItem : null) == null || isPassiveUsage || strikeType != StrikeType.Swing || (attackDirection != Agent.UsageDirection.AttackUp && !attackerAgent.HasAttribute("CrushThrough"));
					if (flag6)
					{
						flag4 = false;
					}
					else
					{
						float num = 58f;
						bool flag7 = defendItem != null && defendItem.IsShield;
						if (flag7)
						{
							num *= 1.2f;
						}
						bool flag8 = totalAttackEnergy > num;
						flag4 = flag8;
					}
				}
			}
			else
			{
				bool flag9 = defendItem != null && defendItem.IsShield;
				if (flag9)
				{
					flag4 = false;
				}
				else
				{
					EquipmentIndex equipmentIndex2 = attackerAgent.GetOffhandWieldedItemIndex();
					bool flag10 = equipmentIndex2 == EquipmentIndex.None;
					if (flag10)
					{
						equipmentIndex2 = attackerAgent.GetPrimaryWieldedItemIndex();
					}
					WeaponComponentData weaponComponentData = ((equipmentIndex2 != EquipmentIndex.None) ? attackerAgent.Equipment[equipmentIndex2].CurrentUsageItem : null);
					bool flag11 = weaponComponentData != null && !isPassiveUsage && strikeType == StrikeType.Swing && (attackDirection == Agent.UsageDirection.AttackUp || attackerAgent.HasAttribute("CrushThrough")) && totalAttackEnergy > 58f;
					if (flag11)
					{
						CrushThroughDecisionTrace.Trace(attackerAgent, defenderAgent, "BASE_PASS", string.Format("E={0:0.0} thr=58.0 dir={1} shield={2}", totalAttackEnergy, attackDirection, flag), false);
						flag4 = true;
					}
					else
					{
						bool flag12 = weaponComponentData == null || isPassiveUsage || strikeType != StrikeType.Swing || totalAttackEnergy <= 25f;
						if (flag12)
						{
							string text = ((weaponComponentData == null) ? "noUsageItem" : (isPassiveUsage ? "passiveUsage" : ((strikeType != StrikeType.Swing) ? "notSwing" : string.Format("energyBelowThreshold need={0:0.0}", 25f - totalAttackEnergy))));
							CrushThroughDecisionTrace.Trace(attackerAgent, defenderAgent, "EXTRA_FAIL_GATE", string.Format("reason={0} E={1:0.0} thr={2:0.0} dir={3}", new object[] { text, totalAttackEnergy, 25f, attackDirection }), false);
							flag4 = false;
						}
						else
						{
							int num2 = ((weaponComponentData.RelevantSkill != null) ? attackerAgent.Character.GetSkillValue(weaponComponentData.RelevantSkill) : 0);
							int num3 = ((defendItem != null && defendItem.RelevantSkill != null) ? defenderAgent.Character.GetSkillValue(defendItem.RelevantSkill) : 0);
							float num4 = TORAgentApplyDamageModel.CalculateExtraCtbOverheadChanceFromSkillDiff(num2, num3);
							bool flag13 = num4 <= 0f;
							if (flag13)
							{
								int num5 = num2 - num3;
								CrushThroughDecisionTrace.Trace(attackerAgent, defenderAgent, "EXTRA_FAIL_SKILL", string.Format("diff={0} deadzone<={1} A={2} D={3} E={4:0.0} dir={5}", new object[] { num5, 30, num2, num3, totalAttackEnergy, attackDirection }), false);
								flag4 = false;
							}
							else
							{
								float num6 = TORAgentApplyDamageModel.CalculateExtraCtbEnergyFactor(totalAttackEnergy, 25f);
								float num7 = num4 * num6;
								bool flag14 = attackDirection > Agent.UsageDirection.AttackUp;
								if (flag14)
								{
									num7 *= 0.5f;
								}
								num7 = MBMath.ClampFloat(num7, 0f, 1f);
								float randomFloat = MBRandom.RandomFloat;
								bool flag15 = randomFloat < num7;
								int num8 = num2 - num3;
								bool flag16 = attackDirection > Agent.UsageDirection.AttackUp;
								CrushThroughDecisionTrace.Trace(attackerAgent, defenderAgent, flag15 ? "EXTRA_PASS" : "EXTRA_FAIL_ROLL", string.Concat(new string[]
								{
									string.Format("diff={0} A={1} D={2} ", num8, num2, num3),
									string.Format("E={0:0.0} thr={1:0.0} energyFactor={2:0.00} ", totalAttackEnergy, 25f, num6),
									string.Format("skillChanceOH={0:0.00} dir={1} ", num4, flag16 ? "nonOH" : "OH"),
									string.Format("mult={0:0.00} ", flag16 ? 0.5f : 1f),
									string.Format("chance={0:0.00} roll={1:0.00}", num7, randomFloat)
								}), false);
								flag4 = flag15;
							}
						}
					}
				}
			}
			return flag4;
		}

		// Token: 0x04000130 RID: 304
		private const int EXTRA_CTB_SKILL_DEAD_ZONE = 30;

		// Token: 0x04000131 RID: 305
		private const int EXTRA_CTB_TARGET_SKILL_DIFF = 200;

		// Token: 0x04000132 RID: 306
		private const float EXTRA_CTB_TARGET_OVERHEAD_CHANCE_AT_TARGET_DIFF = 0.5f;

		// Token: 0x04000133 RID: 307
		private const float EXTRA_CTB_NON_OVERHEAD_CHANCE_MULTIPLIER = 0.5f;

		// Token: 0x04000134 RID: 308
		private const float EXTRA_CTB_SKILL_GROWTH_RATE = 0.008097f;

		// Token: 0x04000135 RID: 309
		private const float EXTRA_CTB_ENERGY_MARGIN_FOR_FULL_EFFECT = 0.27f;

		// Token: 0x04000136 RID: 310
		private static readonly float ExtraCtbSkillGrowthRate = 0.008097f;
	}
}
