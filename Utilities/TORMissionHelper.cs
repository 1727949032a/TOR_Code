using System;
using System.Collections.Generic;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CivilianMissionAI;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004D RID: 77
	public static class TORMissionHelper
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00008084 File Offset: 0x00006284
		public static void DamageAgents(IEnumerable<Agent> agents, int minDamage, int maxDamage = -1, Agent damager = null, TargetType targetType = TargetType.All, TriggeredEffectTemplate triggeredeffectTemplate = null, DamageType damageType = DamageType.Physical, bool hasShockWave = false, Vec3 impactPosition = default(Vec3), AbilityTemplate originSpellTemplate = null, int castId = -1)
		{
			bool flag = agents == null || damager == null;
			if (!flag)
			{
				bool flag2 = Game.Current.GameType is Campaign;
				if (flag2)
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					bool flag3 = abilityModel != null;
					if (flag3)
					{
						abilityModel.ApplySpellDamageToAgents(agents, minDamage, maxDamage, damager, damageType, originSpellTemplate, triggeredeffectTemplate, hasShockWave, impactPosition, castId);
						return;
					}
				}
				foreach (Agent agent in agents)
				{
					bool flag4 = agent == null;
					if (!flag4)
					{
						int num = ((maxDamage < minDamage) ? minDamage : MBRandom.RandomInt(minDamage, maxDamage));
						bool flag5 = num < 0;
						if (!flag5)
						{
							bool flag6 = impactPosition != default(Vec3) && hasShockWave && triggeredeffectTemplate != null;
							if (flag6)
							{
								float num2 = agent.Position.Distance(impactPosition);
								num = (int)((triggeredeffectTemplate.Radius - num2) / triggeredeffectTemplate.Radius * (float)num);
							}
							agent.ApplyDamage(num, impactPosition, damager, true, hasShockWave, originSpellTemplate != null);
						}
					}
				}
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000081CC File Offset: 0x000063CC
		public static void HealAgents(IEnumerable<Agent> agents, int minHeal, int maxHeal = -1, Agent healer = null, TargetType targetType = TargetType.Friendly, AbilityTemplate originSpellTemplate = null, int castId = -1)
		{
			bool flag = agents == null;
			if (!flag)
			{
				bool flag2 = Game.Current.GameType is Campaign;
				if (flag2)
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					bool flag3 = abilityModel != null;
					if (flag3)
					{
						abilityModel.ApplySpellHealingToAgents(agents, minHeal, maxHeal, healer, originSpellTemplate, castId);
						return;
					}
				}
				Mission mission = Mission.Current;
				AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
				foreach (Agent agent in agents)
				{
					bool flag4 = agent == null;
					if (!flag4)
					{
						int num = minHeal;
						bool flag5 = maxHeal < minHeal;
						if (flag5)
						{
							agent.Heal((float)minHeal);
						}
						else
						{
							num = MBRandom.RandomInt(minHeal, maxHeal);
							agent.Heal((float)num);
						}
						bool flag6 = castId >= 0 && abilityManagerMissionLogic != null;
						if (flag6)
						{
							abilityManagerMissionLogic.BookSpellHealing(castId, agent, num);
						}
						bool flag7 = CareerHelper.IsValidCareerMissionInteractionBetweenAgents(healer, agent);
						if (flag7)
						{
							CareerHelper.ApplyCareerAbilityCharge(num, ChargeType.Healed, AttackTypeMask.Spell, healer, agent, default(AttackCollisionData));
						}
					}
				}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000830C File Offset: 0x0000650C
		public static void ApplyStatusEffectToAgents(IEnumerable<Agent> agents, string effectId, Agent applierAgent, float duration = 5f, bool append = true, bool isMutated = false, int castId = -1)
		{
			bool flag = agents != null;
			if (flag)
			{
				foreach (Agent agent in agents)
				{
					bool flag2 = agent == null;
					if (!flag2)
					{
						agent.ApplyStatusEffect(effectId, applierAgent, duration, append, isMutated, false, castId);
					}
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008378 File Offset: 0x00006578
		public static void MakeEnemyAgentsHostile()
		{
			bool flag = Mission.Current == null;
			if (!flag)
			{
				List<Agent> list = new List<Agent>();
				foreach (Agent agent in Mission.Current.Agents)
				{
					bool flag2 = !agent.IsActive() || !agent.IsHuman;
					if (!flag2)
					{
						bool flag3 = agent.Team == Mission.Current.PlayerEnemyTeam;
						if (flag3)
						{
							list.Add(agent);
						}
					}
				}
				Mission.Current.SetMissionMode(MissionMode.Battle, false);
				Mission.Current.PlayerTeam.SetIsEnemyOf(Mission.Current.PlayerEnemyTeam, true);
				foreach (Agent agent2 in list)
				{
					TORMissionHelper.ForceAgentForFight(agent2);
				}
				Team playerEnemyTeam = Mission.Current.PlayerEnemyTeam;
				bool flag4 = ((playerEnemyTeam != null) ? playerEnemyTeam.MasterOrderController : null) != null;
				if (flag4)
				{
					Mission.Current.PlayerEnemyTeam.MasterOrderController.SelectAllFormations(false);
					Mission.Current.PlayerEnemyTeam.MasterOrderController.SetOrder(OrderType.Charge);
				}
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000084DC File Offset: 0x000066DC
		private static void ForceAgentForFight(Agent agent)
		{
			AgentFlag agentFlags = agent.GetAgentFlags();
			agent.SetAgentFlags((agentFlags | AgentFlag.CanAttack) & ~AgentFlag.CanRetreat);
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			AgentNavigator agentNavigator = ((component != null) ? component.AgentNavigator : null);
			bool flag = agentNavigator != null;
			if (flag)
			{
				agentNavigator.RemoveBehaviorGroup<TORDailyBehaviorGroup>();
				agentNavigator.ClearTarget();
			}
			agent.SetWatchState(Agent.WatchState.Alarmed);
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			bool flag2 = Agent.Main != null && agent.Team != Agent.Main.Team;
			if (flag2)
			{
				agent.SetTargetAgent(Agent.Main);
			}
		}
	}
}
