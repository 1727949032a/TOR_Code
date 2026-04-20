using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.Battle.CrosshairMissionBehavior;
using TOR_Core.BattleMechanics.Crosshairs;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models.CustomBattleModels
{
	// Token: 0x020000A0 RID: 160
	public class TORCustomBattleAgentStatCalculateModel : CustomBattleAgentStatCalculateModel
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00023688 File Offset: 0x00021888
		public override float GetEffectiveMaxHealth(Agent agent)
		{
			bool flag = agent.IsHuman && agent.Character != null;
			if (flag)
			{
				bool flag2 = agent.Character.Race == TaleWorlds.Core.FaceGen.GetRaceOrDefault("large_humanoid_monster");
				if (flag2)
				{
					return 1000f;
				}
				bool flag3 = agent.Character.IsTreeSpirit();
				if (flag3)
				{
					return 250f;
				}
			}
			return base.GetEffectiveMaxHealth(agent);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000236F7 File Offset: 0x000218F7
		public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
		{
			base.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
			agent.HealthLimit = this.GetEffectiveMaxHealth(agent);
			agent.Health = agent.HealthLimit;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00023724 File Offset: 0x00021924
		public override float GetMaxCameraZoom(Agent agent)
		{
			bool flag = this._crosshairBehavior == null;
			if (flag)
			{
				this._crosshairBehavior = Mission.Current.GetMissionBehavior<CustomCrosshairMissionBehavior>();
			}
			bool flag2 = this._crosshairBehavior != null && this._crosshairBehavior.CurrentCrosshair is SniperScope && this._crosshairBehavior.CurrentCrosshair.IsVisible;
			float num;
			if (flag2)
			{
				num = 3f;
			}
			else
			{
				num = base.GetMaxCameraZoom(agent);
			}
			return num;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00023798 File Offset: 0x00021998
		public override void InitializeMissionEquipment(Agent agent)
		{
			bool flag = agent.Origin is SummonedAgentOrigin;
			if (!flag)
			{
				base.InitializeMissionEquipment(agent);
				bool isHuman = agent.IsHuman;
				if (isHuman)
				{
					BasicCharacterObject character = agent.Character;
					bool flag2 = character != null;
					if (flag2)
					{
						bool isSiegeBattle = Mission.Current.IsSiegeBattle;
						if (isSiegeBattle)
						{
							TOREquipmentHelper.RemoveLanceFromEquipment(agent, false);
						}
					}
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000237F8 File Offset: 0x000219F8
		public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
		{
			base.UpdateAgentStats(agent, agentDrivenProperties);
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				bool flag = agent.Character.IsTreeSpirit();
				if (flag)
				{
					agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanDefend);
					agent.Defensiveness = 0.001f;
				}
			}
			this.UpdateDynamicAgentDrivenProperties(agent, agentDrivenProperties);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00023854 File Offset: 0x00021A54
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
					float movementSpeedModifier = statusEffectComponent2.GetMovementSpeedModifier();
					bool flag3 = movementSpeedModifier != 0f;
					if (flag3)
					{
						float num = Mathf.Clamp(movementSpeedModifier + 1f, 0f, 2f);
						bool isMount = agent.IsMount;
						if (isMount)
						{
							agentDrivenProperties.SetDynamicMountMovementProperties(statusEffectComponent2, num);
						}
						else
						{
							agentDrivenProperties.SetDynamicHumanoidMovementProperties(statusEffectComponent2, num);
						}
					}
					else
					{
						bool isMount2 = agent.IsMount;
						if (isMount2)
						{
							agentDrivenProperties.SetDynamicMountMovementProperties(statusEffectComponent2, 1f);
						}
						else
						{
							agentDrivenProperties.SetDynamicHumanoidMovementProperties(statusEffectComponent2, 1f);
						}
					}
					float attackSpeedModifier = statusEffectComponent2.GetAttackSpeedModifier();
					bool flag4 = attackSpeedModifier != 0f;
					if (flag4)
					{
						float num2 = Mathf.Clamp(attackSpeedModifier + 1f, 0.05f, 2f);
						bool isMount3 = agent.IsMount;
						if (!isMount3)
						{
							agentDrivenProperties.SetDynamicCombatProperties(statusEffectComponent2, num2);
						}
					}
					else
					{
						agentDrivenProperties.SetDynamicCombatProperties(statusEffectComponent2, 1f);
					}
				}
			}
		}

		// Token: 0x040001CA RID: 458
		private CustomCrosshairMissionBehavior _crosshairBehavior;
	}
}
