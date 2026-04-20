using System;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CivilianMissionAI
{
	// Token: 0x020002B4 RID: 692
	public class TORAlarmedBehaviorGroup : AgentBehaviorGroup
	{
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x000C9A28 File Offset: 0x000C7C28
		private static ActionIndexCache ActScaredToNormal1
		{
			get
			{
				bool flag = TORAlarmedBehaviorGroup._actScaredToNormal1 == null;
				if (flag)
				{
					TORAlarmedBehaviorGroup._actScaredToNormal1 = new ActionIndexCache?(ActionIndexCache.Create("act_scared_to_normal_1"));
				}
				return TORAlarmedBehaviorGroup._actScaredToNormal1.Value;
			}
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x000C9A69 File Offset: 0x000C7C69
		public TORAlarmedBehaviorGroup(AgentNavigator navigator, Mission mission)
			: base(navigator, mission)
		{
			this._alarmedTimer = new BasicMissionTimer();
			this._checkCalmDownTimer = new BasicMissionTimer();
			this._missionFightHandler = base.Mission.GetMissionBehavior<MissionFightHandler>();
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x000C9A9C File Offset: 0x000C7C9C
		public override void Tick(float dt, bool isSimulation)
		{
			bool flag = base.ScriptedBehavior != null;
			if (flag)
			{
				bool flag2 = !base.ScriptedBehavior.IsActive;
				if (flag2)
				{
					base.DisableAllBehaviors();
					base.ScriptedBehavior.IsActive = true;
				}
			}
			else
			{
				float num = 0f;
				int num2 = -1;
				for (int i = 0; i < this.Behaviors.Count; i++)
				{
					float availability = this.Behaviors[i].GetAvailability(isSimulation);
					bool flag3 = availability > num;
					if (flag3)
					{
						num = availability;
						num2 = i;
					}
				}
				bool flag4 = num > 0f && num2 != -1 && !this.Behaviors[num2].IsActive;
				if (flag4)
				{
					base.DisableAllBehaviors();
					this.Behaviors[num2].IsActive = true;
				}
			}
			this.TickActiveBehaviors(dt, isSimulation);
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000C9B88 File Offset: 0x000C7D88
		private void TickActiveBehaviors(float dt, bool isSimulation)
		{
			foreach (AgentBehavior agentBehavior in this.Behaviors)
			{
				bool isActive = agentBehavior.IsActive;
				if (isActive)
				{
					agentBehavior.Tick(dt, isSimulation);
				}
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x000C9BF0 File Offset: 0x000C7DF0
		public override float GetScore(bool isSimulation)
		{
			bool flag = base.OwnerAgent.CurrentWatchState == Agent.WatchState.Alarmed;
			float num2;
			if (flag)
			{
				bool flag2 = !this.DisableCalmDown && this._alarmedTimer.ElapsedTime > 10f && this._checkCalmDownTimer.ElapsedTime > 1f;
				if (flag2)
				{
					bool flag3 = !this._isCalmingDown;
					if (flag3)
					{
						this._checkCalmDownTimer.Reset();
						bool flag4 = !this.IsNearDanger();
						if (flag4)
						{
							this._isCalmingDown = true;
							base.OwnerAgent.DisableScriptedMovement();
							Agent ownerAgent = base.OwnerAgent;
							int num = 0;
							ActionIndexCache actionIndexCache = TORAlarmedBehaviorGroup.ActScaredToNormal1;
							ownerAgent.SetActionChannel(num, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, MBRandom.RandomFloat, false, -0.2f, 0, true);
						}
					}
					else
					{
						MBActionSet actionSet = base.OwnerAgent.ActionSet;
						ActionIndexCache actionIndexCache = base.OwnerAgent.GetCurrentAction(0);
						ActionIndexCache actScaredToNormal = TORAlarmedBehaviorGroup.ActScaredToNormal1;
						bool flag5 = !actionSet.AreActionsAlternatives(in actionIndexCache, in actScaredToNormal);
						if (flag5)
						{
							this._isCalmingDown = false;
							return 0f;
						}
					}
				}
				num2 = 1f;
			}
			else
			{
				bool flag6 = this.IsNearDanger();
				if (flag6)
				{
					AlarmedBehaviorGroup.AlarmAgent(base.OwnerAgent);
					num2 = 1f;
				}
				else
				{
					num2 = 0f;
				}
			}
			return num2;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000C9D44 File Offset: 0x000C7F44
		private bool IsNearDanger()
		{
			float num;
			Agent closestAlarmSource = this.GetClosestAlarmSource(out num);
			return closestAlarmSource != null && (num < 225f || this.Navigator.CanSeeAgent(closestAlarmSource));
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x000C9D7C File Offset: 0x000C7F7C
		public Agent GetClosestAlarmSource(out float distanceSquared)
		{
			distanceSquared = float.MaxValue;
			bool flag = this._missionFightHandler == null || !this._missionFightHandler.IsThereActiveFight();
			Agent agent;
			if (flag)
			{
				agent = null;
			}
			else
			{
				Agent agent2 = null;
				foreach (Agent agent3 in this._missionFightHandler.GetDangerSources(base.OwnerAgent))
				{
					float num = agent3.Position.DistanceSquared(base.OwnerAgent.Position);
					bool flag2 = num < distanceSquared;
					if (flag2)
					{
						distanceSquared = num;
						agent2 = agent3;
					}
				}
				agent = agent2;
			}
			return agent;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x000C9E38 File Offset: 0x000C8038
		public static void AlarmAgent(Agent agent)
		{
			agent.SetWatchState(Agent.WatchState.Alarmed);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000C9E44 File Offset: 0x000C8044
		protected override void OnActivate()
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_ai_activate_alarmed", "{p0} {p1} activate alarmed behavior group.", false);
			textObject.SetTextVariable("p0", base.OwnerAgent.Name);
			textObject.SetTextVariable("p1", base.OwnerAgent.Index);
			this._isCalmingDown = false;
			this._alarmedTimer.Reset();
			this._checkCalmDownTimer.Reset();
			base.OwnerAgent.DisableScriptedMovement();
			base.OwnerAgent.ClearTargetFrame();
			this.Navigator.SetItemsVisibility(false);
			bool flag = this.Navigator.MemberOfAlley != null || MissionFightHandler.IsAgentAggressive(base.OwnerAgent);
			if (flag)
			{
				this.DisableCalmDown = true;
			}
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000C9F00 File Offset: 0x000C8100
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this._isCalmingDown = false;
			bool flag = base.OwnerAgent.IsActive();
			if (flag)
			{
				base.OwnerAgent.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.WithAnimationUninterruptible);
				base.OwnerAgent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.WithAnimationUninterruptible);
				bool flag2 = base.OwnerAgent.Team.IsValid && base.OwnerAgent.Team == base.Mission.PlayerEnemyTeam;
				if (flag2)
				{
					base.OwnerAgent.SetTeam(new Team(MBTeam.InvalidTeam, BattleSideEnum.None, null, uint.MaxValue, uint.MaxValue, null), true);
				}
				base.OwnerAgent.SetWatchState(Agent.WatchState.Patrolling);
				base.OwnerAgent.ResetLookAgent();
				base.OwnerAgent.SetActionChannel(0, in ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				base.OwnerAgent.SetActionChannel(1, in ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x04000C6A RID: 3178
		private static ActionIndexCache? _actScaredToNormal1;

		// Token: 0x04000C6B RID: 3179
		public const float SafetyDistance = 15f;

		// Token: 0x04000C6C RID: 3180
		public const float SafetyDistanceSquared = 225f;

		// Token: 0x04000C6D RID: 3181
		private readonly MissionFightHandler _missionFightHandler;

		// Token: 0x04000C6E RID: 3182
		public bool DisableCalmDown;

		// Token: 0x04000C6F RID: 3183
		private readonly BasicMissionTimer _alarmedTimer;

		// Token: 0x04000C70 RID: 3184
		private readonly BasicMissionTimer _checkCalmDownTimer;

		// Token: 0x04000C71 RID: 3185
		private bool _isCalmingDown;
	}
}
