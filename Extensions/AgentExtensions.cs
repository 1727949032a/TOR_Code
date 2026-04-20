using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Security;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x02000170 RID: 368
	public static class AgentExtensions
	{
		// Token: 0x060009F1 RID: 2545 RVA: 0x00065AB4 File Offset: 0x00063CB4
		public static CharacterObject GetCaptainCharacter(this Agent agent)
		{
			bool flag = ((agent != null) ? agent.Formation : null) != null && agent.Formation.Captain != null && agent.Formation.Captain.Character != null;
			if (flag)
			{
				CharacterObject characterObject = agent.Formation.Captain.Character as CharacterObject;
				bool flag2 = characterObject != null;
				if (flag2)
				{
					return characterObject;
				}
			}
			return null;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00065B20 File Offset: 0x00063D20
		public static CharacterObject GetPartyLeaderCharacter(this Agent agent)
		{
			object obj;
			if (agent == null)
			{
				obj = null;
			}
			else
			{
				IAgentOriginBase origin = agent.Origin;
				obj = ((origin != null) ? origin.BattleCombatant : null);
			}
			bool flag = obj is PartyBase;
			CharacterObject characterObject;
			if (flag)
			{
				PartyBase partyBase = (PartyBase)agent.Origin.BattleCombatant;
				Hero leaderHero = partyBase.LeaderHero;
				characterObject = ((leaderHero != null) ? leaderHero.CharacterObject : null);
			}
			else
			{
				characterObject = null;
			}
			return characterObject;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00065B80 File Offset: 0x00063D80
		public static CharacterObject GetArmyCommanderCharacter(this Agent agent)
		{
			object obj;
			if (agent == null)
			{
				obj = null;
			}
			else
			{
				IAgentOriginBase origin = agent.Origin;
				obj = ((origin != null) ? origin.BattleCombatant : null);
			}
			bool flag = obj is PartyBase;
			CharacterObject characterObject2;
			if (flag)
			{
				PartyBase partyBase = (PartyBase)agent.Origin.BattleCombatant;
				CharacterObject characterObject = partyBase.General as CharacterObject;
				characterObject2 = characterObject;
			}
			else
			{
				characterObject2 = null;
			}
			return characterObject2;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00065BDC File Offset: 0x00063DDC
		public static MobileParty GetOriginMobileParty(this Agent agent)
		{
			PartyBase partyBase = ((agent != null) ? agent.GetOriginPartyBase() : null);
			bool flag = partyBase == null;
			MobileParty mobileParty;
			if (flag)
			{
				mobileParty = null;
			}
			else
			{
				mobileParty = partyBase.MobileParty;
			}
			return mobileParty;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00065C10 File Offset: 0x00063E10
		public static PartyBase GetOriginPartyBase(this Agent agent)
		{
			object obj;
			if (agent == null)
			{
				obj = null;
			}
			else
			{
				IAgentOriginBase origin = agent.Origin;
				obj = ((origin != null) ? origin.BattleCombatant : null);
			}
			bool flag = obj is PartyBase;
			PartyBase partyBase;
			if (flag)
			{
				partyBase = agent.Origin.BattleCombatant as PartyBase;
			}
			else
			{
				partyBase = null;
			}
			return partyBase;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00065C5C File Offset: 0x00063E5C
		public static bool IsExpendable(this Agent agent)
		{
			return agent.GetAttributes().Contains("Expendable");
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00065C80 File Offset: 0x00063E80
		public static bool IsUnbreakable(this Agent agent)
		{
			return agent.GetAttributes().Contains("Unbreakable");
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00065CA4 File Offset: 0x00063EA4
		public static bool IsUndead(this Agent agent)
		{
			return agent.GetAttributes().Contains("Undead");
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00065CC8 File Offset: 0x00063EC8
		public static bool IsTreeSpirit(this Agent agent)
		{
			bool flag = Campaign.Current != null && agent.IsHero;
			bool flag2;
			if (flag)
			{
				flag2 = agent.GetHero().IsTreeSpirit();
			}
			else
			{
				flag2 = agent.Character.IsTreeSpirit();
			}
			return flag2;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00065D08 File Offset: 0x00063F08
		public static bool IsTroll(this Agent agent)
		{
			bool flag = Campaign.Current != null && agent.IsHero;
			bool flag2;
			if (flag)
			{
				flag2 = agent.GetHero().CharacterObject.IsTroll();
			}
			else
			{
				flag2 = agent.Character.IsTroll();
			}
			return flag2;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00065D50 File Offset: 0x00063F50
		public static bool IsSlayer(this Agent agent)
		{
			return agent.Character.Culture.StringId == "sturgia" && agent.Character.StringId.Contains("slayer");
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00065D98 File Offset: 0x00063F98
		public static bool IsDamageShruggedOff(this Agent agent, int inflictedDamage = 0)
		{
			bool flag = Campaign.Current == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = agent.IsMainAgent && agent.GetHero().HasAnyCareer();
				if (flag3)
				{
					bool flag4 = CareerHelper.ShruggedOffDamage(Hero.MainHero, inflictedDamage);
					if (flag4)
					{
						return true;
					}
				}
				bool flag5 = Hero.MainHero.HasCareer(TORCareers.Necromancer);
				if (flag5)
				{
					bool flag6 = Hero.MainHero.HasCareerChoice("BookofWsoranKeystone") && agent.HasAttribute("NecromancerChampion");
					if (flag6)
					{
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00065E2C File Offset: 0x0006402C
		public static bool ShouldNotBleed(this Agent agent)
		{
			return agent.GetAttributes().Contains("ClearBloodBurst");
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00065E50 File Offset: 0x00064050
		public static bool IsVampire(this Agent agent)
		{
			return agent.Character != null && agent.Character.IsVampire();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00065E78 File Offset: 0x00064078
		public static bool IsAbilityUser(this Agent agent)
		{
			return agent.GetAttributes().Contains("AbilityUser");
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00065E9C File Offset: 0x0006409C
		public static bool IsSpellCaster(this Agent agent)
		{
			return agent.GetAttributes().Contains("SpellCaster");
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00065EC0 File Offset: 0x000640C0
		public static bool CanPlaceArtillery(this Agent agent)
		{
			return agent.GetAttributes().Contains("CanPlaceArtillery");
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00065EE4 File Offset: 0x000640E4
		public static bool HasPartyAnvilOfDoom(this Agent agent)
		{
			Hero hero = agent.GetHero();
			MobileParty mobileParty = ((hero != null) ? hero.PartyBelongedTo : null);
			bool flag = mobileParty == null;
			return !flag && mobileParty.HasAnvilOfDoom();
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00065F1C File Offset: 0x0006411C
		public static bool HasAttribute(this Agent agent, string attributeName)
		{
			return agent.GetAttributes().Contains(attributeName);
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00065F3C File Offset: 0x0006413C
		public static bool TryCastCurrentAbility(this Agent agent, out TextObject failureReason)
		{
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null;
			if (flag)
			{
				bool flag2 = component.CurrentAbility != null;
				if (flag2)
				{
					return component.CurrentAbility.TryCast(agent, out failureReason);
				}
			}
			failureReason = TORTextHelper.GetTextObject("tor_cast_fail_comp_null", "Abilitycomponent is null!", false);
			return false;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00065F90 File Offset: 0x00064190
		public static AgentPropertyContainer GetProperties(this Agent agent, PropertyMask propertyMask, AttackTypeMask attackTypeMask)
		{
			TORAgentApplyDamageModel toragentApplyDamageModel = MissionGameModels.Current.AgentApplyDamageModel as TORAgentApplyDamageModel;
			bool flag = toragentApplyDamageModel == null;
			AgentPropertyContainer agentPropertyContainer;
			if (flag)
			{
				agentPropertyContainer = AgentPropertyContainer.InitNew();
			}
			else
			{
				agentPropertyContainer = toragentApplyDamageModel.CreateAgentPropertyContainer(agent, propertyMask, attackTypeMask);
			}
			return agentPropertyContainer;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00065FD0 File Offset: 0x000641D0
		public static Ability GetCurrentAbility(this Agent agent)
		{
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null;
			Ability ability;
			if (flag)
			{
				ability = component.CurrentAbility;
			}
			else
			{
				ability = null;
			}
			return ability;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00065FFC File Offset: 0x000641FC
		public static void SelectAbility(this Agent agent, int abilityindex)
		{
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null;
			if (flag)
			{
				component.SelectAbility(abilityindex);
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00066024 File Offset: 0x00064224
		public static void SelectAbility(this Agent agent, Ability ability)
		{
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null;
			if (flag)
			{
				component.SelectAbility(ability);
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0006604C File Offset: 0x0006424C
		public static Hero GetHero(this Agent agent)
		{
			bool flag = agent == null;
			Hero hero;
			if (flag)
			{
				hero = null;
			}
			else
			{
				bool flag2 = agent.Character == null;
				if (flag2)
				{
					hero = null;
				}
				else
				{
					Hero hero2 = null;
					bool flag3 = Game.Current.GameType is Campaign;
					if (flag3)
					{
						CharacterObject characterObject = agent.Character as CharacterObject;
						bool flag4 = characterObject != null && characterObject.IsHero;
						if (flag4)
						{
							hero2 = characterObject.HeroObject;
						}
					}
					hero = hero2;
				}
			}
			return hero;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000660C4 File Offset: 0x000642C4
		public static bool IsSummoned(this Agent agent)
		{
			bool flag = agent == null;
			return !flag && agent.Origin != null && agent.Origin.GetType() == typeof(SummonedAgentOrigin);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00066108 File Offset: 0x00064308
		public static int GetPlaceableArtilleryCount(this Agent agent)
		{
			int num = 0;
			bool flag = agent.CanPlaceArtillery() || agent.HasAttribute("EngineerCompanion");
			if (flag)
			{
				bool flag2 = Game.Current.GameType is Campaign && agent.GetHero() != null;
				if (flag2)
				{
					num = agent.GetHero().GetPlaceableArtilleryCount();
				}
				else
				{
					bool flag3 = Game.Current.GameType is CustomGame;
					if (flag3)
					{
						num = 5;
					}
				}
			}
			return num;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00066188 File Offset: 0x00064388
		public static List<string> GetAbilities(this Agent agent)
		{
			Hero hero = ((agent != null) ? agent.GetHero() : null);
			BasicCharacterObject basicCharacterObject = ((agent != null) ? agent.Character : null);
			bool flag = hero != null;
			List<string> list;
			if (flag)
			{
				list = hero.GetExtendedInfo().AllAbilities;
			}
			else
			{
				bool flag2 = basicCharacterObject != null;
				if (flag2)
				{
					list = agent.Character.GetAbilities();
				}
				else
				{
					list = new List<string>();
				}
			}
			return list;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000661EC File Offset: 0x000643EC
		public static CareerAbility GetCareerAbility(this Agent agent)
		{
			bool flag = agent.IsMainAgent && agent.GetHero().HasAnyCareer();
			CareerAbility careerAbility;
			if (flag)
			{
				careerAbility = agent.GetComponent<AbilityComponent>().CareerAbility;
			}
			else
			{
				careerAbility = null;
			}
			return careerAbility;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00066228 File Offset: 0x00064428
		public static List<string> GetSelectedAbilities(this Agent agent)
		{
			Hero hero = ((agent != null) ? agent.GetHero() : null);
			BasicCharacterObject character = agent.Character;
			List<string> list = new List<string>();
			bool flag = hero != null;
			if (flag)
			{
				list.AddRange(hero.GetExtendedInfo().SelectedAbilities);
			}
			else
			{
				bool flag2 = character != null;
				if (flag2)
				{
					list.AddRange(agent.Character.GetAbilities());
				}
			}
			return list;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00066294 File Offset: 0x00064494
		public static Ability GetAbility(this Agent agent, int abilityindex)
		{
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null;
			Ability ability;
			if (flag)
			{
				ability = component.GetAbility(abilityindex);
			}
			else
			{
				ability = null;
			}
			return ability;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000662C4 File Offset: 0x000644C4
		public static bool BelongsToMainParty(this Agent agent)
		{
			MobileParty originMobileParty = agent.GetOriginMobileParty();
			return originMobileParty != null && originMobileParty.IsMainParty;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x000662EC File Offset: 0x000644EC
		public static List<string> GetAttributes(this Agent agent)
		{
			List<string> list = new List<string>();
			Hero hero = agent.GetHero();
			BasicCharacterObject character = agent.Character;
			bool flag = hero != null;
			if (flag)
			{
				HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
				bool flag2 = extendedInfo != null && extendedInfo.AllAttributes.Count > 0;
				if (flag2)
				{
					foreach (string text in extendedInfo.AllAttributes)
					{
						bool flag3 = !list.Contains(text);
						if (flag3)
						{
							list.Add(text);
						}
					}
				}
			}
			else
			{
				bool flag4 = character != null;
				if (flag4)
				{
					foreach (string text2 in character.GetAttributes())
					{
						bool flag5 = !list.Contains(text2);
						if (flag5)
						{
							list.Add(text2);
						}
					}
				}
			}
			StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
			bool flag6 = component != null;
			if (flag6)
			{
				foreach (string text3 in component.GetTemporaryAttributes(false))
				{
					bool flag7 = !list.Contains(text3);
					if (flag7)
					{
						list.Add(text3);
					}
				}
			}
			return list;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00066480 File Offset: 0x00064680
		[SecurityCritical]
		[HandleProcessCorruptedStateExceptions]
		public static void ApplyDamage(this Agent agent, int damageAmount, Vec3 impactPosition, Agent damager = null, bool doBlow = true, bool hasShockWave = false, bool originatesFromAbility = true)
		{
			bool flag = agent == null;
			if (flag)
			{
				TORCommon.Log("ApplyDamage: attempted to apply damage to a null agent.", LogLevel.Warn);
				bool flag2 = damager != null;
				if (flag2)
				{
					TORCommon.Log("ApplyDamage: damager was : " + damager.ToString() + ".", LogLevel.Warn);
				}
			}
			else
			{
				bool flag3 = !agent.IsHuman || !agent.IsActive() || agent.Health < 1f;
				if (flag3)
				{
					TORCommon.Log("ApplyDamage: attempted to apply damage to a dead or non-human agent : " + agent.ToString() + ".", LogLevel.Warn);
				}
				else
				{
					try
					{
						bool flag4 = agent.IsFadingOut();
						if (!flag4)
						{
							bool flag5 = agent.State == AgentState.Active || agent.State == AgentState.Routed;
							if (flag5)
							{
								bool flag6 = !doBlow && agent.Health > (float)damageAmount;
								if (flag6)
								{
									agent.Health -= (float)damageAmount;
								}
								else
								{
									Agent agent2 = damager ?? agent;
									Blow blow = new Blow(agent2.Index);
									blow.DamageType = DamageTypes.Blunt;
									blow.BoneIndex = agent.Monster.HeadLookDirectionBoneIndex;
									blow.GlobalPosition = agent.GetChestGlobalPosition();
									blow.BaseMagnitude = (float)damageAmount;
									blow.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
									blow.WeaponRecord.Weight = 5f;
									blow.InflictedDamage = damageAmount;
									Vec3 vec = ((blow.GlobalPosition == impactPosition) ? (-agent.LookDirection) : (blow.GlobalPosition - impactPosition));
									vec.Normalize();
									blow.Direction = vec;
									blow.SwingDirection = vec;
									blow.DamageCalculated = true;
									blow.AttackType = AgentAttackType.Kick;
									blow.BlowFlag = BlowFlags.NoSound;
									blow.VictimBodyPart = BoneBodyPartType.Chest;
									blow.StrikeType = StrikeType.Thrust;
									if (hasShockWave)
									{
										bool hasMount = agent.HasMount;
										if (hasMount)
										{
											blow.BlowFlag |= BlowFlags.CanDismount;
										}
										else
										{
											blow.BlowFlag |= BlowFlags.KnockDown;
										}
										blow.BaseMagnitude = 1000f;
									}
									bool flag7 = !originatesFromAbility;
									if (flag7)
									{
										blow.AttackType = AgentAttackType.Standard;
									}
									blow.WeaponRecord.Velocity = vec * blow.BaseMagnitude;
									bool flag8 = agent.Health <= (float)damageAmount && !doBlow;
									if (flag8)
									{
										agent.Die(blow, Agent.KillInfo.Invalid);
									}
									else
									{
										sbyte mainHandItemBoneIndex = agent2.Monster.MainHandItemBoneIndex;
										int num = (originatesFromAbility ? (-999) : (-1));
										AttackCollisionData attackCollisionDataForDebugPurpose = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(false, false, false, true, false, false, false, false, false, false, false, false, CombatCollisionResult.StrikeAgent, num, 1, 2, blow.BoneIndex, blow.VictimBodyPart, mainHandItemBoneIndex, Agent.UsageDirection.AttackUp, -1, CombatHitResultFlags.NormalHit, 0.5f, 1f, 0f, 0f, 0f, 0f, 0f, 0f, Vec3.Up, blow.Direction, blow.GlobalPosition, Vec3.Zero, Vec3.Zero, agent.Velocity, Vec3.Up);
										agent.RegisterBlow(blow, in attackCollisionDataForDebugPurpose);
									}
								}
							}
						}
					}
					catch (AccessViolationException ex)
					{
						TORCommon.Log("ApplyDamage: attempted to damage agent, but application quit with access violation.", LogLevel.Error);
						TORCommon.Log(ex.ToString(), LogLevel.Error);
						Process.GetCurrentProcess().Kill();
					}
					catch (Exception ex2)
					{
						TORCommon.Log("ApplyDamage: attempted to damage agent, but: " + ex2.Message, LogLevel.Error);
					}
				}
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00066824 File Offset: 0x00064A24
		public static void Heal(this Agent agent, float healingAmount)
		{
			agent.Health = Math.Min(agent.Health + healingAmount, agent.HealthLimit);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00066844 File Offset: 0x00064A44
		public static void ApplyStatusEffect(this Agent agent, string effectId, Agent applierAgent, float duration = 5f, bool append = true, bool isMutated = false, bool stack = false, int castId = -1)
		{
			StatusEffectComponent statusEffectComponent = ((agent != null) ? agent.GetComponent<StatusEffectComponent>() : null);
			bool flag = statusEffectComponent != null;
			if (flag)
			{
				statusEffectComponent.RunStatusEffect(effectId, applierAgent, duration, append, isMutated, stack, castId);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0006687C File Offset: 0x00064A7C
		public static void RemoveStatusEffect(this Agent agent, string effectId)
		{
			bool flag = agent == null;
			if (!flag)
			{
				StatusEffectComponent component = agent.GetComponent<StatusEffectComponent>();
				bool flag2 = component != null;
				if (flag2)
				{
					component.RemoveStatusEffect(effectId, StatusEffectComponent.EffectFlag.Single);
				}
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000668AC File Offset: 0x00064AAC
		public static void FallDown(this Agent agent)
		{
			int num = 0;
			ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_strike_fall_back_heavy_back_rise_continue");
			agent.SetActionChannel(num, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000668F4 File Offset: 0x00064AF4
		public static bool HasUsableVisuals(this Agent agent)
		{
			return agent != null && !agent.IsFadingOut() && agent.AgentVisuals != null && agent.AgentVisuals.IsValid();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00066930 File Offset: 0x00064B30
		public static bool TrySetContourColor(this Agent agent, uint? color, bool alwaysVisible = true)
		{
			bool flag = !agent.HasUsableVisuals();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				agent.AgentVisuals.SetContourColor(color, alwaysVisible);
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00066964 File Offset: 0x00064B64
		public static bool TryRemoveChildEntity(this Agent agent, GameEntity entity, int removeReason = 0)
		{
			bool flag = !agent.HasUsableVisuals() || entity == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				agent.AgentVisuals.RemoveChildEntity(entity, removeReason);
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000669A0 File Offset: 0x00064BA0
		public static void Appear(this Agent agent)
		{
			MBAgentVisuals agentVisuals = agent.AgentVisuals;
			if (agentVisuals != null)
			{
				agentVisuals.SetVisible(true);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000669B6 File Offset: 0x00064BB6
		public static void Disappear(this Agent agent)
		{
			MBAgentVisuals agentVisuals = agent.AgentVisuals;
			if (agentVisuals != null)
			{
				agentVisuals.SetVisible(false);
			}
		}
	}
}
