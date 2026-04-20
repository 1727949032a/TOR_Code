using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000249 RID: 585
	public class TORMonsterSiegeLogic : MissionLogic
	{
		// Token: 0x06001433 RID: 5171 RVA: 0x000B79EC File Offset: 0x000B5BEC
		public override void AfterStart()
		{
			bool flag = !TORMonsterSiegeLogic.IsRelevantSiege(base.Mission) || !base.Mission.IsDeploymentFinished;
			if (!flag)
			{
				this.RegisterForcedGateAgents();
				this.PrepareForcedGateAgents();
				this.RefreshForcedGateTargets();
			}
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000B7A34 File Offset: 0x000B5C34
		public override void OnDeploymentFinished()
		{
			bool flag = !TORMonsterSiegeLogic.IsRelevantSiege(base.Mission);
			if (!flag)
			{
				this.RegisterForcedGateAgents();
				this.PrepareForcedGateAgents();
				this.RefreshForcedGateTargets();
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000B7A6C File Offset: 0x000B5C6C
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			bool flag = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
			if (!flag)
			{
				bool flag2 = !this._forcedGateAgents.Contains(agent);
				if (flag2)
				{
					this._forcedGateAgents.Add(agent);
				}
				bool isDeploymentFinished = base.Mission.IsDeploymentFinished;
				if (isDeploymentFinished)
				{
					this.PrepareForcedGateAgent(agent);
				}
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x000B7AC8 File Offset: 0x000B5CC8
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			this._forcedGateAgents.Remove(affectedAgent);
			this._monsterGateDetachment.RemoveAgent(affectedAgent);
			bool flag = this.GetPreferredClosedGate() != null;
			if (!flag)
			{
				for (int i = this._forcedGateAgents.Count - 1; i >= 0; i--)
				{
					Agent agent = this._forcedGateAgents[i];
					bool flag2 = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
					if (flag2)
					{
						this._forcedGateAgents.RemoveAt(i);
					}
					else
					{
						Agent targetAgent = agent.GetTargetAgent();
						bool flag3 = targetAgent == null || !targetAgent.IsActive() || targetAgent == affectedAgent;
						if (flag3)
						{
							this.AttackClosestSameLevelEnemy(agent);
						}
					}
				}
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x000B7B78 File Offset: 0x000B5D78
		public override void OnMissionTick(float dt)
		{
			bool pendingGateStateRefresh = this._pendingGateStateRefresh;
			if (pendingGateStateRefresh)
			{
				this._pendingGateStateRefresh = false;
				bool flag = TORMonsterSiegeLogic.IsRelevantSiege(base.Mission);
				if (flag)
				{
					this.RefreshForcedGateTargetsAfterGateStateChange();
				}
			}
			bool flag2 = this._breachWidthFilterTimeRemaining <= 0f;
			if (!flag2)
			{
				float breachWidthFilterTimeRemaining = this._breachWidthFilterTimeRemaining;
				this._breachWidthFilterTimeRemaining -= dt;
				bool flag3 = breachWidthFilterTimeRemaining > 0f && this._breachWidthFilterTimeRemaining <= 0f;
				if (flag3)
				{
					this.RefreshForcedGateTargets();
				}
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x000B7C07 File Offset: 0x000B5E07
		protected override void OnEndMission()
		{
			this._pendingGateStateRefresh = false;
			this._breachWidthFilterTimeRemaining = 0f;
			this._hasLastGateFrame = false;
			this._forcedGateAgents.Clear();
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000B7C30 File Offset: 0x000B5E30
		private void RegisterForcedGateAgents()
		{
			this._forcedGateAgents.Clear();
			foreach (Agent agent in base.Mission.Agents)
			{
				bool flag = TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
				if (flag)
				{
					this._forcedGateAgents.Add(agent);
				}
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000B7CAC File Offset: 0x000B5EAC
		private void PrepareForcedGateAgents()
		{
			for (int i = this._forcedGateAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._forcedGateAgents[i];
				bool flag = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
				if (flag)
				{
					this._forcedGateAgents.RemoveAt(i);
				}
				else
				{
					this.PrepareForcedGateAgent(agent);
				}
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x000B7D10 File Offset: 0x000B5F10
		private void PrepareForcedGateAgent(Agent agent)
		{
			TORMonsterSiegeLogic.StripCurrentUsage(agent);
			agent.TryRemoveAllDetachmentScores();
			bool flag = agent.IsDetachedFromFormation && agent.Detachment != this._monsterGateDetachment;
			if (flag)
			{
				agent.TryAttachToFormation();
			}
			bool flag2 = agent.Formation != null;
			if (flag2)
			{
				this.EnsureMonsterGateDetachment(agent.Formation);
				agent.SetDetachableFromFormation(false);
				bool flag3 = !agent.IsDetachedFromFormation || agent.Detachment != this._monsterGateDetachment;
				if (flag3)
				{
					this._monsterGateDetachment.AddAgentAtSlotIndex(agent, -1);
				}
			}
			this.AssignCurrentGateTarget(agent);
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x000B7DB4 File Offset: 0x000B5FB4
		private void EnsureMonsterGateDetachment(Formation formation)
		{
			foreach (IDetachment detachment in formation.Detachments)
			{
				bool flag = detachment == this._monsterGateDetachment;
				if (flag)
				{
					return;
				}
			}
			formation.JoinDetachment(this._monsterGateDetachment);
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000B7E24 File Offset: 0x000B6024
		private void RefreshForcedGateTargets()
		{
			for (int i = this._forcedGateAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._forcedGateAgents[i];
				bool flag = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
				if (flag)
				{
					this._forcedGateAgents.RemoveAt(i);
				}
				else
				{
					this.AssignCurrentGateTarget(agent);
				}
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000B7E88 File Offset: 0x000B6088
		private void RefreshForcedGateTargetsAfterGateStateChange()
		{
			CastleGate preferredClosedGate = this.GetPreferredClosedGate();
			bool flag = preferredClosedGate != null;
			if (flag)
			{
				this._breachWidthFilterTimeRemaining = 0f;
			}
			else
			{
				bool hasLastGateFrame = this._hasLastGateFrame;
				if (hasLastGateFrame)
				{
					this._breachWidthFilterTimeRemaining = 2.1f;
				}
				else
				{
					this._breachWidthFilterTimeRemaining = 0f;
				}
			}
			for (int i = this._forcedGateAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._forcedGateAgents[i];
				bool flag2 = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
				if (flag2)
				{
					this._forcedGateAgents.RemoveAt(i);
				}
				else
				{
					bool flag3 = preferredClosedGate != null;
					if (flag3)
					{
						TORMonsterSiegeLogic.StripCurrentUsage(agent);
						TORMonsterSiegeLogic.ClearScriptedTarget(agent);
						this._lastGateFrame = preferredClosedGate.GameEntity.GetGlobalFrame();
						this._hasLastGateFrame = true;
						agent.SetAutomaticTargetSelection(false);
						agent.SetScriptedTargetEntity(preferredClosedGate.GameEntity, Agent.AISpecialCombatModeFlags.AttackEntity, false);
						agent.ForceAiBehaviorSelection();
					}
					else
					{
						this.RetargetWithoutScenePathQuery(agent);
					}
				}
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000B7F94 File Offset: 0x000B6194
		private void AssignCurrentGateTarget(Agent agent)
		{
			CastleGate preferredClosedGate = this.GetPreferredClosedGate();
			bool flag = preferredClosedGate == null;
			if (flag)
			{
				this.AttackClosestSameLevelEnemy(agent);
			}
			else
			{
				TORMonsterSiegeLogic.StripCurrentUsage(agent);
				TORMonsterSiegeLogic.ClearScriptedTarget(agent);
				this._lastGateFrame = preferredClosedGate.GameEntity.GetGlobalFrame();
				this._hasLastGateFrame = true;
				this._breachWidthFilterTimeRemaining = 0f;
				agent.SetAutomaticTargetSelection(false);
				agent.SetScriptedTargetEntity(preferredClosedGate.GameEntity, Agent.AISpecialCombatModeFlags.AttackEntity, false);
				agent.ForceAiBehaviorSelection();
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x000B8010 File Offset: 0x000B6210
		private void AttackClosestSameLevelEnemy(Agent agent)
		{
			TORMonsterSiegeLogic.StripCurrentUsage(agent);
			TORMonsterSiegeLogic.ClearScriptedTarget(agent);
			Mission mission = agent.Mission;
			bool flag = mission == null || agent.Team == null || mission.Scene == null;
			if (!flag)
			{
				Agent agent2 = this.FindClosestReachableSameLevelEnemy(agent, mission);
				bool flag2 = agent2 == null;
				if (flag2)
				{
					TORMonsterSiegeLogic.ClearMonsterCombatTarget(agent);
				}
				else
				{
					agent.SetAutomaticTargetSelection(false);
					agent.SetTargetAgent(agent2);
					agent.ForceAiBehaviorSelection();
				}
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000B8088 File Offset: 0x000B6288
		private CastleGate GetPreferredClosedGate()
		{
			CastleGate castleGate = null;
			foreach (CastleGate castleGate2 in base.Mission.ActiveMissionObjects.FindAllWithType<CastleGate>())
			{
				bool flag = castleGate2 == null || castleGate2.IsDestroyed || castleGate2.IsGateOpen;
				if (!flag)
				{
					bool flag2 = castleGate2.GameEntity.HasTag("outer_gate");
					if (flag2)
					{
						return castleGate2;
					}
					bool flag3 = castleGate2.GameEntity.HasTag("inner_gate");
					if (flag3)
					{
						castleGate = castleGate2;
					}
				}
			}
			return castleGate;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x000B8140 File Offset: 0x000B6340
		private bool IsInsideLastGateCorridor(Agent targetAgent)
		{
			bool flag = !this._hasLastGateFrame || targetAgent == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = this._breachWidthFilterTimeRemaining <= 0f;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Vec2 vec = targetAgent.Position.AsVec2 - this._lastGateFrame.origin.AsVec2;
					Vec2 asVec = this._lastGateFrame.rotation.s.AsVec2;
					asVec.Normalize();
					float num = MathF.Abs(vec.X * asVec.X + vec.Y * asVec.Y);
					flag2 = num <= 1.5f;
				}
			}
			return flag2;
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000B8200 File Offset: 0x000B6400
		private bool IsPastLastGateFront(Agent targetAgent)
		{
			bool flag = !this._hasLastGateFrame || targetAgent == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = this._breachWidthFilterTimeRemaining <= 0f;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Vec2 vec = targetAgent.Position.AsVec2 - this._lastGateFrame.origin.AsVec2;
					Vec2 asVec = this._lastGateFrame.rotation.f.AsVec2;
					asVec.Normalize();
					float num = vec.X * asVec.X + vec.Y * asVec.Y;
					flag2 = num >= 1f;
				}
			}
			return flag2;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000B82BC File Offset: 0x000B64BC
		private static void StripCurrentUsage(Agent agent)
		{
			bool isInLadderQueue = agent.IsInLadderQueue;
			if (isInLadderQueue)
			{
				agent.DisableScriptedMovement();
				agent.SetIsInLadderQueue(false);
				agent.SetIsLadderQueueUsing(false);
			}
			bool flag = agent.IsUsingGameObject || agent.InteractingWithAnyGameObject();
			if (flag)
			{
				agent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.None);
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x000B8310 File Offset: 0x000B6510
		private static void ClearScriptedTarget(Agent agent)
		{
			bool flag = agent.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity);
			if (flag)
			{
				agent.DisableScriptedCombatMovement();
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000B8337 File Offset: 0x000B6537
		private static void ClearMonsterCombatTarget(Agent agent)
		{
			agent.SetAutomaticTargetSelection(false);
			agent.InvalidateTargetAgent();
			agent.ForceAiBehaviorSelection();
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000B8350 File Offset: 0x000B6550
		private void RetargetWithoutScenePathQuery(Agent agent)
		{
			TORMonsterSiegeLogic.StripCurrentUsage(agent);
			TORMonsterSiegeLogic.ClearScriptedTarget(agent);
			Mission mission = agent.Mission;
			bool flag = mission == null || agent.Team == null;
			if (!flag)
			{
				Agent targetAgent = agent.GetTargetAgent();
				bool flag2 = targetAgent != null && targetAgent.IsActive() && targetAgent.IsEnemyOf(agent) && MathF.Abs(targetAgent.Position.z - agent.Position.z) <= 1.5f && this.IsInsideLastGateCorridor(targetAgent) && this.IsPastLastGateFront(targetAgent);
				if (!flag2)
				{
					Agent agent2 = this.FindClosestSameLevelEnemy(agent, mission);
					bool flag3 = agent2 == null;
					if (flag3)
					{
						TORMonsterSiegeLogic.ClearMonsterCombatTarget(agent);
					}
					else
					{
						agent.SetAutomaticTargetSelection(false);
						agent.SetTargetAgent(agent2);
						agent.ForceAiBehaviorSelection();
					}
				}
			}
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x000B841C File Offset: 0x000B661C
		private void ReleaseForcedGateAgentsToNativeCombat()
		{
			for (int i = this._forcedGateAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._forcedGateAgents[i];
				bool flag = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(agent);
				if (flag)
				{
					this._forcedGateAgents.RemoveAt(i);
				}
				else
				{
					TORMonsterSiegeLogic.StripCurrentUsage(agent);
					TORMonsterSiegeLogic.ClearScriptedTarget(agent);
					agent.SetAutomaticTargetSelection(true);
					agent.InvalidateTargetAgent();
					agent.ForceAiBehaviorSelection();
				}
			}
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x000B849C File Offset: 0x000B669C
		private Agent FindClosestSameLevelEnemy(Agent agent, Mission mission)
		{
			Agent agent2 = null;
			float num = 225f;
			float z = agent.Position.z;
			foreach (Agent agent3 in mission.Agents)
			{
				bool flag = !agent3.IsActive() || !agent3.IsHuman || !agent3.IsEnemyOf(agent);
				if (!flag)
				{
					bool flag2 = MathF.Abs(agent3.Position.z - z) > 1.5f;
					if (!flag2)
					{
						bool flag3 = !this.IsInsideLastGateCorridor(agent3);
						if (!flag3)
						{
							bool flag4 = !this.IsPastLastGateFront(agent3);
							if (!flag4)
							{
								float lengthSquared = (agent3.Position.AsVec2 - agent.Position.AsVec2).LengthSquared;
								bool flag5 = lengthSquared < num;
								if (flag5)
								{
									num = lengthSquared;
									agent2 = agent3;
								}
							}
						}
					}
				}
			}
			return agent2;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x000B85C8 File Offset: 0x000B67C8
		private Agent FindClosestReachableSameLevelEnemy(Agent agent, Mission mission)
		{
			Agent agent2 = null;
			float num = float.MaxValue;
			float num2 = 225f;
			float z = agent.Position.z;
			WorldPosition worldPosition = agent.GetWorldPosition();
			foreach (Agent agent3 in mission.Agents)
			{
				bool flag = !agent3.IsActive() || !agent3.IsHuman || !agent3.IsEnemyOf(agent);
				if (!flag)
				{
					bool flag2 = MathF.Abs(agent3.Position.z - z) > 1.5f;
					if (!flag2)
					{
						bool flag3 = !this.IsInsideLastGateCorridor(agent3);
						if (!flag3)
						{
							bool flag4 = !this.IsPastLastGateFront(agent3);
							if (!flag4)
							{
								float lengthSquared = (agent3.Position.AsVec2 - agent.Position.AsVec2).LengthSquared;
								bool flag5 = lengthSquared > num2;
								if (!flag5)
								{
									WorldPosition worldPosition2 = agent3.GetWorldPosition();
									float num3;
									bool flag6 = !mission.Scene.GetPathDistanceBetweenPositions(ref worldPosition, ref worldPosition2, 1.15f, out num3);
									if (!flag6)
									{
										float num4 = MathF.Sqrt(lengthSquared);
										bool flag7 = num3 > num4 * 1.05f;
										if (!flag7)
										{
											bool flag8 = num3 < num;
											if (flag8)
											{
												num = num3;
												agent2 = agent3;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return agent2;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x000B8770 File Offset: 0x000B6970
		internal static bool ShouldBlockLadderUsage(Agent agent)
		{
			bool flag;
			if (agent != null && agent.IsActive() && TORMonsterSiegeLogic.IsRelevantSiege(agent.Mission))
			{
				BasicCharacterObject character = agent.Character;
				flag = character != null && !character.CanClimbLadders();
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x000B87B4 File Offset: 0x000B69B4
		internal static bool ShouldUseMonsterSiegeBehavior(Agent agent)
		{
			if (agent != null && agent.IsActive() && TORMonsterSiegeLogic.IsRelevantSiege(agent.Mission))
			{
				Team team = agent.Team;
				if (team != null && team.Side == BattleSideEnum.Attacker)
				{
					BasicCharacterObject character = agent.Character;
					return character != null && !character.CanClimbLadders();
				}
			}
			return false;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000B8810 File Offset: 0x000B6A10
		internal static bool IsClosedGate(DestructableComponent destructableComponent)
		{
			bool flag = destructableComponent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CastleGate firstScriptOfType = destructableComponent.GameEntity.GetFirstScriptOfType<CastleGate>();
				flag2 = firstScriptOfType != null && !firstScriptOfType.IsDestroyed && !firstScriptOfType.IsGateOpen;
			}
			return flag2;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x000B8858 File Offset: 0x000B6A58
		internal static void RefreshCurrentMissionGateTargets()
		{
			Mission mission = Mission.Current;
			bool flag = mission == null;
			if (!flag)
			{
				TORMonsterSiegeLogic missionBehavior = mission.GetMissionBehavior<TORMonsterSiegeLogic>();
				bool flag2 = missionBehavior == null;
				if (!flag2)
				{
					missionBehavior._pendingGateStateRefresh = true;
				}
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x000B8890 File Offset: 0x000B6A90
		private static bool IsRelevantSiege(Mission mission)
		{
			return mission != null && mission.IsSiegeBattle && !mission.IsSallyOutBattle;
		}

		// Token: 0x04000B0E RID: 2830
		internal const float GateDamageMultiplier = 4f;

		// Token: 0x04000B0F RID: 2831
		private const float LocalEnemySearchRadius = 15f;

		// Token: 0x04000B10 RID: 2832
		private const float MaxSameLevelHeightDifference = 1.5f;

		// Token: 0x04000B11 RID: 2833
		private const float BreachHalfWidth = 1.5f;

		// Token: 0x04000B12 RID: 2834
		private const float PostBreachMinForwardOffset = 1f;

		// Token: 0x04000B13 RID: 2835
		private const float PostBreachFilterDuration = 2.1f;

		// Token: 0x04000B14 RID: 2836
		private float _breachWidthFilterTimeRemaining;

		// Token: 0x04000B15 RID: 2837
		private MatrixFrame _lastGateFrame;

		// Token: 0x04000B16 RID: 2838
		private bool _hasLastGateFrame;

		// Token: 0x04000B17 RID: 2839
		private bool _pendingGateStateRefresh;

		// Token: 0x04000B18 RID: 2840
		private readonly List<Agent> _forcedGateAgents = new List<Agent>();

		// Token: 0x04000B19 RID: 2841
		private readonly MonsterGateDetachment _monsterGateDetachment = new MonsterGateDetachment();
	}
}
