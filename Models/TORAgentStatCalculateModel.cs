using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using SandBox.GameComponents;
using SandBox.Missions.MissionLogics.Hideout;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.Battle.CrosshairMissionBehavior;
using TOR_Core.BattleMechanics.Crosshairs;
using TOR_Core.BattleMechanics.CustomArenaModes;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000068 RID: 104
	public class TORAgentStatCalculateModel : SandboxAgentStatCalculateModel
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x00012600 File Offset: 0x00010800
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
			float toreffectiveEquipmentEncumbrance = this.GetTOREffectiveEquipmentEncumbrance(agent, agentDrivenProperties.WeaponsEncumbrance);
			agentDrivenProperties.WeaponsEncumbrance = toreffectiveEquipmentEncumbrance;
			this.UpdateAgentDrivenProperties(agent, agentDrivenProperties);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00012639 File Offset: 0x00010839
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.UpdateAgentStats(agent, agentDrivenProperties);
			this.UpdateAgentDrivenProperties(agent, agentDrivenProperties);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00012650 File Offset: 0x00010850
		public override bool CanAgentRideMount(Agent agent, Agent targetMount)
		{
			bool flag = agent.Character.IsDwarf();
			return !flag && agent.CheckSkillForMounting(targetMount);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00012680 File Offset: 0x00010880
		public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill)
		{
			float weaponInaccuracy = base.GetWeaponInaccuracy(agent, weapon, weaponSkill);
			ExplainedNumber explainedNumber = new ExplainedNumber(weaponInaccuracy, false, null);
			CharacterObject captainCharacter = agent.GetCaptainCharacter();
			CharacterObject characterObject = agent.Character as CharacterObject;
			bool flag = characterObject != null;
			if (flag)
			{
				bool flag2 = weapon.IsRangedWeapon && weapon.RelevantSkill == TORSkills.GunPowder;
				if (flag2)
				{
					SkillHelper.AddSkillBonusForCharacter(TORSkillEffects.GunAccuracy, characterObject, ref explainedNumber);
					bool hasMount = agent.HasMount;
					if (hasMount)
					{
						PerkHelper.AddPerkBonusForCharacter(TORPerks.GunPowder.MountedHeritage, characterObject, true, ref explainedNumber, false);
					}
					bool flag3 = weapon.WeaponClass == WeaponClass.Musket;
					if (flag3)
					{
						PerkHelper.AddPerkBonusFromCaptain(TORPerks.GunPowder.DeadEye, captainCharacter, ref explainedNumber);
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0001273C File Offset: 0x0001093C
		public override float GetKnockDownResistance(Agent agent, StrikeType strikeType)
		{
			bool flag = agent.HasAttribute("Tubthumping");
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				num = base.GetKnockDownResistance(agent, strikeType);
			}
			return num;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00012770 File Offset: 0x00010970
		public override void InitializeMissionEquipment(Agent agent)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				base.InitializeMissionEquipment(agent);
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					CharacterObject characterObject = agent.Character as CharacterObject;
					MobileParty originMobileParty = agent.GetOriginMobileParty();
					bool flag2 = agent != Agent.Main && characterObject != null;
					if (flag2)
					{
						bool flag3 = Mission.Current.IsSiegeBattle || (Mission.Current.IsFriendlyMission && Mission.Current.GetMissionBehavior<JoustTournamentBehavior>() == null) || Mission.Current.GetMissionBehavior<HideoutMissionController>() != null;
						if (flag3)
						{
							TOREquipmentHelper.RemoveLanceFromEquipment(agent, Mission.Current.IsFriendlyMission);
						}
					}
					bool flag4 = characterObject != null && originMobileParty != null && !Mission.Current.IsArenaMission();
					if (flag4)
					{
						MissionEquipment equipment = agent.Equipment;
						for (int i = 0; i < 5; i++)
						{
							EquipmentIndex equipmentIndex = (EquipmentIndex)i;
							MissionWeapon missionWeapon = equipment[equipmentIndex];
							bool flag5 = !missionWeapon.IsEmpty;
							if (flag5)
							{
								WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
								bool flag6 = currentUsageItem != null && (currentUsageItem.IsAmmo || currentUsageItem.AmmoClass == WeaponClass.Stone) && currentUsageItem.RelevantSkill != null;
								if (flag6)
								{
									ExplainedNumber explainedNumber = new ExplainedNumber((float)missionWeapon.Amount, false, null);
									bool flag7 = agent.IsMainAgent && !missionWeapon.Item.IsSpecialAmmunitionItem();
									if (flag7)
									{
										CareerHelper.ApplyBasicCareerPassives(characterObject.HeroObject, ref explainedNumber, PassiveEffectType.Ammo, false, null);
									}
									bool flag8 = agent.IsMainAgent && characterObject.HeroObject.HasAnyCareer();
									if (flag8)
									{
										List<string> allCareerChoices = characterObject.HeroObject.GetAllCareerChoices();
										bool flag9 = missionWeapon.Item.IsSpecialAmmunitionItem() && allCareerChoices.Contains("MercenaryLordPassive1");
										if (flag9)
										{
											CareerChoiceObject choice = TORCareerChoices.GetChoice("MercenaryLordPassive1");
											bool flag10 = choice != null;
											if (flag10)
											{
												explainedNumber.Add(choice.GetPassiveValue(), null, null);
											}
										}
									}
									bool flag11 = Hero.MainHero.HasCareer(TORCareers.Ironbreaker);
									if (flag11)
									{
										bool flag12 = missionWeapon.HasAnyUsageWithWeaponClass(WeaponClass.Stone) && currentUsageItem.ItemUsage.Contains("dwarf_hand_grenade");
										if (flag12)
										{
											bool flag13 = agent.Character.IsHero && agent.GetHero() == Hero.MainHero && Hero.MainHero.HasCareerChoice("NestCleansingPassive3");
											if (flag13)
											{
												explainedNumber.Add(2f, null, null);
											}
											bool flag14 = agent.Character.IsIronbreakerUnit() && !agent.Character.IsHero && Hero.MainHero.HasCareerChoice("NestCleansingPassive4") && MBRandom.RandomFloat < 0.5f;
											if (flag14)
											{
												explainedNumber.Add(1f, null, null);
											}
										}
										bool flag15 = Hero.MainHero.HasCareerChoice("IronDrakesPassive4") && agent.GetOriginMobileParty() == MobileParty.MainParty && agent.Character.IsIronbreakerUnit();
										if (flag15)
										{
											foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
											{
												bool flag16 = troopRosterElement.Character.StringId == "tor_dw_ironbeard";
												if (flag16)
												{
													explainedNumber.AddFactor(0.1f, null);
												}
											}
										}
										bool flag17 = agent.Character.IsHero && agent.GetHero() == Hero.MainHero;
										if (flag17)
										{
											bool flag18 = missionWeapon.Item.IsFlameThrowerItem();
											if (flag18)
											{
												bool flag19 = Hero.MainHero.HasCareerChoice("IronDrakesPassive3");
												if (flag19)
												{
													explainedNumber.Add(12f, null, null);
												}
											}
										}
									}
									bool flag20 = currentUsageItem.RelevantSkill == TORSkills.GunPowder && currentUsageItem.WeaponClass == WeaponClass.Cartridge;
									if (flag20)
									{
										PerkHelper.AddPerkBonusForParty(TORPerks.GunPowder.AmmoWagons, originMobileParty, true, ref explainedNumber, false);
									}
									int num = MathF.Round(explainedNumber.ResultNumber);
									bool flag21 = num != (int)missionWeapon.Amount;
									if (flag21)
									{
										equipment.SetAmountOfSlot(equipmentIndex, (short)num, true);
									}
								}
								bool flag22 = currentUsageItem.IsShield && agent.IsHero;
								if (flag22)
								{
									int num2 = (int)missionWeapon.HitPoints;
									bool flag23 = agent == Agent.Main && Hero.MainHero.HasCareer(TORCareers.Ironbreaker) && Hero.MainHero.HasCareerChoice("ShieldwallPassive4");
									if (flag23)
									{
										int skillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Crafting);
										num2 += (int)((float)skillValue * 0.5f);
									}
									List<ItemTrait> list = (from x in agent.WieldedOffhandWeapon.Item.GetTraits()
										where x.StatsTuple.StatType == ItemTraitStatType.ShieldHealth
										select x).ToList<ItemTrait>();
									bool flag24 = list.Count > 0;
									if (flag24)
									{
										num2 += list.Sum((ItemTrait trait) => (int)trait.StatsTuple.Value);
									}
									equipment.SetHitPointsOfSlot(equipmentIndex, (short)num2, true);
								}
							}
						}
						bool flag25 = agent.BelongsToMainParty() && agent.Character.IsIronbreakerUnit() && !agent.Character.IsRanged;
						if (flag25)
						{
							bool flag26 = !Hero.MainHero.HasCareer(TORCareers.Ironbreaker);
							if (!flag26)
							{
								bool flag27 = Hero.MainHero.HasCareerChoice("NestCleansingPassive4") && MBRandom.RandomFloat < 0.5f;
								if (flag27)
								{
									MissionEquipment equipment2 = agent.Equipment;
									for (int j = 0; j < 5; j++)
									{
										EquipmentIndex equipmentIndex2 = (EquipmentIndex)j;
										bool isEmpty = equipment[equipmentIndex2].IsEmpty;
										if (isEmpty)
										{
											ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_dwarf_weapon_grenade_dwarf_hand_grenade");
											MissionWeapon missionWeapon2 = new MissionWeapon(@object, null, Hero.MainHero.ClanBanner);
											agent.EquipWeaponWithNewEntity((EquipmentIndex)j, ref missionWeapon2);
											break;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00012DB8 File Offset: 0x00010FB8
		public override int GetEffectiveSkill(Agent agent, SkillObject skill)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			int num;
			if (flag)
			{
				num = agent.Character.GetSkillValue(skill);
			}
			else
			{
				int effectiveSkill = base.GetEffectiveSkill(agent, skill);
				ExplainedNumber explainedNumber = new ExplainedNumber((float)effectiveSkill, false, null);
				Hero hero = agent.GetHero();
				bool flag2 = hero != null;
				if (flag2)
				{
					float aggregatedSkillEffectFromEquipment = hero.GetAggregatedSkillEffectFromEquipment(skill.StringId);
					bool flag3 = aggregatedSkillEffectFromEquipment != 0f;
					if (flag3)
					{
						explainedNumber.Add(aggregatedSkillEffectFromEquipment, GameTexts.FindText("tor_generic_enchantedEquipment", null), null);
					}
				}
				IAgentOriginBase origin = agent.Origin;
				PartyBase partyBase = ((origin != null) ? origin.BattleCombatant : null) as PartyBase;
				bool flag4 = partyBase != null && partyBase.IsMobile;
				if (flag4)
				{
					MobileParty mobileParty = partyBase.MobileParty;
					bool flag5 = mobileParty != null;
					if (flag5)
					{
						bool flag6 = skill == TORSkills.GunPowder && agent.Character.Equipment.HasWeaponOfClass(WeaponClass.Cartridge);
						if (flag6)
						{
							PerkHelper.AddPerkBonusForParty(TORPerks.GunPowder.RunAndGun, mobileParty, false, ref explainedNumber, false);
						}
						bool flag7 = skill == DefaultSkills.OneHanded && agent.Character.Equipment.HasWeaponOfClass(WeaponClass.Cartridge);
						if (flag7)
						{
							PerkHelper.AddPerkBonusForParty(TORPerks.GunPowder.CloseQuarters, mobileParty, false, ref explainedNumber, false);
						}
						bool flag8 = skill == DefaultSkills.Riding && agent.Character.IsMounted && agent.Character.Equipment.HasWeaponOfClass(WeaponClass.Cartridge);
						if (flag8)
						{
							PerkHelper.AddPerkBonusForParty(TORPerks.GunPowder.MountedHeritage, mobileParty, false, ref explainedNumber, false);
						}
						bool flag9 = mobileParty == MobileParty.MainParty;
						if (flag9)
						{
							bool flag10 = mobileParty.LeaderHero.HasAnyCareer();
							if (flag10)
							{
								bool flag11 = !agent.IsMainAgent && !agent.Character.IsHero;
								if (flag11)
								{
									CareerHelper.ApplySkillBonusForTroops(ref explainedNumber, skill, agent.Character);
								}
							}
						}
					}
				}
				num = (int)explainedNumber.ResultNumber;
			}
			return num;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00012FA8 File Offset: 0x000111A8
		public override string GetMissionDebugInfoForAgent(Agent agent)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			string text;
			if (flag)
			{
				text = "Impossible to debug summoned units. Base implementation has invalid IAgentOriginBase to PartyBase type cast.";
			}
			else
			{
				text = base.GetMissionDebugInfoForAgent(agent);
			}
			return text;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00012FDC File Offset: 0x000111DC
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			bool flag = agent == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = agent.Origin is SummonedAgentOrigin;
				if (flag2)
				{
					num = agent.BaseHealthLimit;
				}
				else
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(base.GetEffectiveMaxHealth(agent), false, null);
					bool isMount = agent.IsMount;
					if (isMount)
					{
						bool flag3 = agent.RiderAgent != null && agent.RiderAgent.IsHero && agent.RiderAgent.GetHero() == Hero.MainHero;
						if (flag3)
						{
							CareerHelper.ApplyBasicCareerPassives(agent.RiderAgent.GetHero(), ref explainedNumber, PassiveEffectType.HorseHealth, true, null);
						}
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001308C File Offset: 0x0001128C
		private void UpdateAgentDrivenProperties(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			bool flag = !this._checkedMissionType && Mission.Current != null;
			if (flag)
			{
				this._isDuelMission = Mission.Current.IsDuelMission();
				this._isJoustMission = Mission.Current.IsJoustMission();
				this._checkedMissionType = true;
			}
			bool isJoustMission = this._isJoustMission;
			if (isJoustMission)
			{
				bool isMount = agent.IsMount;
				if (isMount)
				{
					agentDrivenProperties.TopSpeedReachDuration = 0.8f;
					agentDrivenProperties.MaxSpeedMultiplier = 1.5f;
					agentDrivenProperties.CombatMaxSpeedMultiplier = 1.5f;
				}
				else
				{
					bool flag2 = agent.IsHuman && !agent.IsPlayerControlled;
					if (flag2)
					{
						agentDrivenProperties.AttributeRiding = 350f;
						agentDrivenProperties.AIHoldingReadyMaxDuration = 0.8f;
						agentDrivenProperties.AiChargeHorsebackTargetDistFactor = 2f;
					}
				}
			}
			bool flag3 = this._isDuelMission && agent.Character != null && agent.Character.StringId == "tor_ti_vittorio";
			if (flag3)
			{
				agentDrivenProperties.TopSpeedReachDuration = 0.8f;
				agentDrivenProperties.MaxSpeedMultiplier = 1.5f;
				agentDrivenProperties.CombatMaxSpeedMultiplier = 1.5f;
				agentDrivenProperties.AIEstimateStunDurationPrecision = 0.95f;
				agentDrivenProperties.KickStunDurationMultiplier = 0.1f;
				agentDrivenProperties.ShieldBashStunDurationMultiplier = 0.1f;
				agentDrivenProperties.AiMovementDelayFactor = 0.5f;
			}
			else
			{
				bool flag4 = agent.Character != null && !agent.WieldedWeapon.IsEmpty;
				if (flag4)
				{
					bool isRangedWeapon = agent.WieldedWeapon.CurrentUsageItem.IsRangedWeapon;
					if (isRangedWeapon)
					{
						string stringId = agent.WieldedWeapon.Item.StringId;
						bool flag5 = stringId == "tor_dw_weapon_gun_drakegun" || stringId == "tor_dw_weapon_gun_trollhammer";
						if (flag5)
						{
							agentDrivenProperties.ReloadSpeed *= 0.2f;
						}
					}
				}
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					this.AddSkillEffectsForAgent(agent, agentDrivenProperties);
					this.AddPerkEffectsForAgent(agent, agentDrivenProperties);
					CharacterObject characterObject = agent.Character as CharacterObject;
					bool flag6 = characterObject != null;
					if (flag6)
					{
						bool flag7 = characterObject.IsVampire();
						if (flag7)
						{
							float num = this.vampireDaySpeedModificator;
							bool flag8 = Campaign.Current != null && Campaign.Current.IsNight;
							if (flag8)
							{
								num = this.vampireNightSpeedModificator;
							}
							agentDrivenProperties.TopSpeedReachDuration *= num;
							agentDrivenProperties.MaxSpeedMultiplier *= num;
							agentDrivenProperties.CombatMaxSpeedMultiplier *= num;
						}
						bool flag9 = characterObject.IsMinotaur();
						if (flag9)
						{
							agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanDefend);
							agent.Defensiveness = 0.001f;
							agentDrivenProperties.SwingSpeedMultiplier *= 1.5f;
						}
						bool flag10 = characterObject.IsTreeSpirit();
						if (flag10)
						{
							agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanDefend);
							agent.Defensiveness = 0.001f;
						}
						bool flag11 = characterObject.IsTroll();
						if (flag11)
						{
							agent.Defensiveness = 0.001f;
						}
						bool flag12 = characterObject.IsDwarf();
						if (flag12)
						{
							agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanRide);
							bool flag13 = characterObject.IsIronbreakerUnit();
							if (flag13)
							{
								bool flag14 = !characterObject.StringId.Contains("trollhammer");
								if (flag14)
								{
									agentDrivenProperties.WeaponInaccuracy += 0.095f;
								}
								else
								{
									agentDrivenProperties.WeaponInaccuracy += 0.02f;
								}
							}
							agentDrivenProperties.MaxSpeedMultiplier *= 0.8f;
						}
						bool flag15 = characterObject.IsOrc();
						if (flag15)
						{
							agentDrivenProperties.MaxSpeedMultiplier *= 0.95f;
						}
						bool flag16 = characterObject.IsGoblin();
						if (flag16)
						{
							agentDrivenProperties.MaxSpeedMultiplier *= 1.1f;
						}
					}
				}
				bool isHero = agent.IsHero;
				if (isHero)
				{
					foreach (ItemObject itemObject in agent.Character.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.ArmorItemEndSlot))
					{
						foreach (ItemTrait itemTrait in itemObject.GetTraits())
						{
							StatsTuple statsTuple = itemTrait.StatsTuple;
							bool flag17 = statsTuple != null && statsTuple.StatType == ItemTraitStatType.MovementSpeed;
							if (flag17)
							{
								agentDrivenProperties.MaxSpeedMultiplier *= 1f + itemTrait.StatsTuple.Value / 100f;
							}
						}
					}
					bool flag18 = !agent.WieldedWeapon.IsEmpty;
					if (flag18)
					{
						bool flag19 = agent.WieldedWeapon.Item.IsMeleeWeapon();
						if (flag19)
						{
							foreach (ItemTrait itemTrait2 in agent.WieldedWeapon.Item.GetTraits())
							{
								StatsTuple statsTuple2 = itemTrait2.StatsTuple;
								bool flag20 = statsTuple2 != null && statsTuple2.StatType == ItemTraitStatType.SwingSpeed;
								if (flag20)
								{
									agentDrivenProperties.SwingSpeedMultiplier *= 1f + itemTrait2.StatsTuple.Value / 100f;
								}
							}
						}
						bool isRangedWeapon2 = agent.WieldedWeapon.CurrentUsageItem.IsRangedWeapon;
						if (isRangedWeapon2)
						{
							foreach (ItemTrait itemTrait3 in agent.WieldedWeapon.Item.GetTraits())
							{
								StatsTuple statsTuple3 = itemTrait3.StatsTuple;
								bool flag21 = statsTuple3 != null && statsTuple3.StatType == ItemTraitStatType.ReloadSpeed;
								if (flag21)
								{
									agentDrivenProperties.ReloadSpeed *= 1f + itemTrait3.StatsTuple.Value / 100f;
								}
								StatsTuple statsTuple4 = itemTrait3.StatsTuple;
								bool flag22 = statsTuple4 != null && statsTuple4.StatType == ItemTraitStatType.MissileSpeed;
								if (flag22)
								{
									agentDrivenProperties.MissileSpeedMultiplier *= 1f + itemTrait3.StatsTuple.Value / 100f;
								}
							}
							bool flag23 = !agent.WieldedWeapon.AmmoWeapon.IsEmpty;
							if (flag23)
							{
								foreach (ItemTrait itemTrait4 in agent.WieldedWeapon.AmmoWeapon.Item.GetTraits())
								{
									StatsTuple statsTuple5 = itemTrait4.StatsTuple;
									bool flag24 = statsTuple5 != null && statsTuple5.StatType == ItemTraitStatType.MissileSpeed;
									if (flag24)
									{
										agentDrivenProperties.MissileSpeedMultiplier *= 1f + itemTrait4.StatsTuple.Value / 100f;
									}
								}
							}
						}
					}
				}
				this.UpdateDynamicAgentDrivenProperties(agent, agentDrivenProperties);
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000137F0 File Offset: 0x000119F0
		private void UpdateDynamicAgentDrivenProperties(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			StatusEffectComponent statusEffectComponent;
			if (!agent.IsMount)
			{
				statusEffectComponent = agent.GetComponent<StatusEffectComponent>();
			}
			else
			{
				Agent riderAgent = agent.RiderAgent;
				statusEffectComponent = ((riderAgent != null) ? riderAgent.GetComponent<StatusEffectComponent>() : null);
			}
			StatusEffectComponent statusEffectComponent2 = statusEffectComponent;
			bool flag = statusEffectComponent2 == null;
			if (!flag)
			{
				bool flag2 = !statusEffectComponent2.AreBaseValuesInitialized() || !statusEffectComponent2.ModifiedDrivenProperties;
				if (!flag2)
				{
					bool isMount = agent.IsMount;
					float movementSpeedModifier = statusEffectComponent2.GetMovementSpeedModifier();
					float num = ((movementSpeedModifier != 0f) ? Mathf.Clamp(movementSpeedModifier + 1f, 0f, 2f) : 1f);
					bool flag3 = isMount;
					if (flag3)
					{
						agentDrivenProperties.SetDynamicMountMovementProperties(statusEffectComponent2, num);
					}
					else
					{
						agentDrivenProperties.SetDynamicHumanoidMovementProperties(statusEffectComponent2, num);
					}
					float attackSpeedModifier = statusEffectComponent2.GetAttackSpeedModifier();
					bool flag4 = attackSpeedModifier != 0f;
					if (flag4)
					{
						bool flag5 = isMount;
						if (flag5)
						{
							return;
						}
						float num2 = Mathf.Clamp(attackSpeedModifier + 1f, 0.05f, 2f);
						agentDrivenProperties.SetDynamicCombatProperties(statusEffectComponent2, num2);
					}
					else
					{
						agentDrivenProperties.SetDynamicCombatProperties(statusEffectComponent2, 1f);
					}
					float reloadSpeedModifier = statusEffectComponent2.GetReloadSpeedModifier();
					bool flag6 = reloadSpeedModifier != 0f;
					if (flag6)
					{
						bool flag7 = isMount;
						if (!flag7)
						{
							float num3 = Mathf.Clamp(reloadSpeedModifier + 1f, 0.05f, 2f);
							agentDrivenProperties.SetDynamicReloadProperties(statusEffectComponent2, num3);
						}
					}
					else
					{
						agentDrivenProperties.SetDynamicReloadProperties(statusEffectComponent2, 1f);
					}
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00013958 File Offset: 0x00011B58
		private void AddSkillEffectsForAgent(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = ((primaryWieldedItemIndex != EquipmentIndex.None) ? agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem : null);
			CharacterObject characterObject = agent.Character as CharacterObject;
			bool flag = weaponComponentData == null || characterObject == null || weaponComponentData.RelevantSkill != TORSkills.GunPowder;
			if (!flag)
			{
				int effectiveSkill = this.GetEffectiveSkill(agent, weaponComponentData.RelevantSkill);
				ExplainedNumber explainedNumber = new ExplainedNumber(agentDrivenProperties.ReloadSpeed, false, null);
				SkillHelper.AddSkillBonusForCharacter(TORSkillEffects.GunReloadSpeed, characterObject, ref explainedNumber);
				agentDrivenProperties.ReloadSpeed = explainedNumber.ResultNumber;
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000139F0 File Offset: 0x00011BF0
		private void AddPerkEffectsForAgent(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			WeaponComponentData weaponComponentData = ((primaryWieldedItemIndex != EquipmentIndex.None) ? agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem : null);
			CharacterObject characterObject = agent.Character as CharacterObject;
			bool flag = weaponComponentData != null && characterObject != null && weaponComponentData.WeaponClass == WeaponClass.Pistol && !agent.HasMount;
			bool flag2 = agent.IsMainAgent && agent.GetHero().HasAnyCareer();
			bool flag3 = agent.IsMainAgent && Hero.MainHero.HasAttribute("WEWardancerSymbol");
			bool flag4 = !flag && !flag2 && !flag3;
			if (!flag4)
			{
				bool flag5 = flag || flag2;
				if (flag5)
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(agentDrivenProperties.WeaponMaxMovementAccuracyPenalty, false, null);
					bool flag6 = flag;
					if (flag6)
					{
						PerkHelper.AddPerkBonusForCharacter(TORPerks.GunPowder.RunAndGun, characterObject, true, ref explainedNumber, false);
					}
					bool flag7 = flag2;
					if (flag7)
					{
						CareerHelper.ApplyBasicCareerPassives(agent.GetHero(), ref explainedNumber, PassiveEffectType.RangedMovementPenalty, true, null);
					}
					agentDrivenProperties.WeaponMaxMovementAccuracyPenalty = explainedNumber.ResultNumber;
				}
				bool flag8 = flag2;
				if (flag8)
				{
					ExplainedNumber explainedNumber2 = new ExplainedNumber(agentDrivenProperties.WeaponInaccuracy, false, null);
					CareerHelper.ApplyBasicCareerPassives(agent.GetHero(), ref explainedNumber2, PassiveEffectType.AccuracyPenalty, true, null);
					agentDrivenProperties.WeaponInaccuracy = explainedNumber2.ResultNumber;
				}
				bool flag9 = flag2 || flag3;
				if (flag9)
				{
					ExplainedNumber explainedNumber3 = new ExplainedNumber(agentDrivenProperties.SwingSpeedMultiplier, false, null);
					bool flag10 = flag2;
					if (flag10)
					{
						CareerHelper.ApplyBasicCareerPassives(agent.GetHero(), ref explainedNumber3, PassiveEffectType.SwingSpeed, true, null);
					}
					bool flag11 = flag3;
					if (flag11)
					{
						explainedNumber3.AddFactor(0.1f, null);
					}
					agentDrivenProperties.SwingSpeedMultiplier = explainedNumber3.ResultNumber;
				}
				bool flag12 = flag2;
				if (flag12)
				{
					ExplainedNumber explainedNumber4 = new ExplainedNumber(agentDrivenProperties.MaxSpeedMultiplier, false, null);
					CareerHelper.ApplyBasicCareerPassives(agent.GetHero(), ref explainedNumber4, PassiveEffectType.MovementSpeed, true, null);
					agentDrivenProperties.MaxSpeedMultiplier = explainedNumber4.ResultNumber;
				}
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00013BC8 File Offset: 0x00011DC8
		public override float GetMaxCameraZoom(Agent agent)
		{
			if (this._crosshairBehavior == null)
			{
				this._crosshairBehavior = Mission.Current.GetMissionBehavior<CustomCrosshairMissionBehavior>();
			}
			bool flag = this._crosshairBehavior != null && this._crosshairBehavior.CurrentCrosshair is SniperScope && this._crosshairBehavior.CurrentCrosshair.IsVisible;
			float num;
			if (flag)
			{
				num = 3f;
			}
			else
			{
				num = base.GetMaxCameraZoom(agent);
			}
			return num;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00013C34 File Offset: 0x00011E34
		public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon)
		{
			float num = base.GetSneakAttackMultiplier(agent, weapon);
			bool flag = agent == Agent.Main && Hero.MainHero.HasCareerChoice("SilverHammerPassive3");
			if (flag)
			{
				CareerChoiceObject choice = TORCareerChoices.GetChoice("SilverHammerPassive3");
				bool flag2 = choice != null;
				if (flag2)
				{
					int skillValue = Hero.MainHero.GetSkillValue(TORSkills.Faith);
					num += (float)skillValue * choice.GetPassiveValue();
				}
			}
			return num;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00013CA8 File Offset: 0x00011EA8
		public override float GetEquipmentStealthBonus(Agent agent)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(base.GetEquipmentStealthBonus(agent), false, null);
			bool flag = agent == Agent.Main && Hero.MainHero.HasAnyCareer();
			if (flag)
			{
				CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber, PassiveEffectType.StealthBonus, true, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00013D00 File Offset: 0x00011F00
		public float GetTOREffectiveEquipmentEncumbrance(Agent agent, float value)
		{
			bool flag = agent == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool isMount = agent.IsMount;
				if (isMount)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(value, false, null);
					bool flag2 = agent.GetHero() == Hero.MainHero;
					if (flag2)
					{
						CareerHelper.ApplyBasicCareerPassives(agent.GetHero(), ref explainedNumber, PassiveEffectType.EquipmentWeightReduction, true, null);
					}
					num = explainedNumber.ResultNumber;
				}
			}
			return num;
		}

		// Token: 0x04000137 RID: 311
		private const float OrcSpeedModificatior = 0.95f;

		// Token: 0x04000138 RID: 312
		private const float GoblinSpeedModificatior = 1.1f;

		// Token: 0x04000139 RID: 313
		private const float DwarfSpeedModificatior = 0.8f;

		// Token: 0x0400013A RID: 314
		private float vampireDaySpeedModificator = 1.1f;

		// Token: 0x0400013B RID: 315
		private float vampireNightSpeedModificator = 1.2f;

		// Token: 0x0400013C RID: 316
		private CustomCrosshairMissionBehavior _crosshairBehavior;

		// Token: 0x0400013D RID: 317
		private bool _checkedMissionType = false;

		// Token: 0x0400013E RID: 318
		private bool _isDuelMission = false;

		// Token: 0x0400013F RID: 319
		private bool _isJoustMission = false;
	}
}
