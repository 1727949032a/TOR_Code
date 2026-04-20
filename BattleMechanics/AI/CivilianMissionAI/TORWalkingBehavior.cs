using System;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Objects.AnimationPoints;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Missions;

namespace TOR_Core.BattleMechanics.AI.CivilianMissionAI
{
	// Token: 0x020002B7 RID: 695
	public class TORWalkingBehavior : AgentBehavior
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x000CA4FC File Offset: 0x000C86FC
		private bool CanWander
		{
			get
			{
				return (this._isIndoor && this._indoorWanderingIsActive) || (!this._isIndoor && this._outdoorWanderingIsActive);
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x000CA534 File Offset: 0x000C8734
		public TORWalkingBehavior(AgentBehaviorGroup behaviorGroup)
			: base(behaviorGroup)
		{
			this._wanderTarget = null;
			this._isIndoor = Mission.Current.Scene.IsAtmosphereIndoor;
			this._indoorWanderingIsActive = true;
			this._outdoorWanderingIsActive = true;
			this._wasSimulation = false;
			this._agentHandler = base.Mission.GetMissionBehavior<TORMissionAgentHandler>();
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000CA58C File Offset: 0x000C878C
		public void SetIndoorWandering(bool isActive)
		{
			this._indoorWanderingIsActive = isActive;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000CA596 File Offset: 0x000C8796
		public void SetOutdoorWandering(bool isActive)
		{
			this._outdoorWanderingIsActive = isActive;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000CA5A0 File Offset: 0x000C87A0
		public override void Tick(float dt, bool isSimulation)
		{
			bool flag = this._wanderTarget == null || base.Navigator.TargetUsableMachine == null || this._wanderTarget.IsDisabled || !this._wanderTarget.IsStandingPointAvailableForAgent(base.OwnerAgent);
			if (flag)
			{
				this._wanderTarget = this.FindTarget();
			}
			else
			{
				bool flag2 = base.Navigator.GetDistanceToTarget(this._wanderTarget) < 5f;
				if (flag2)
				{
					bool flag3 = this._wasSimulation && !isSimulation && this._wanderTarget != null && this._waitTimer != null;
					bool flag4 = this._waitTimer == null;
					if (flag4)
					{
						AnimationPoint animationPoint = base.OwnerAgent.CurrentlyUsedGameObject as AnimationPoint;
						float num = ((animationPoint != null) ? animationPoint.GetRandomWaitInSeconds() : 5f);
						this._waitTimer = new Timer(base.Mission.CurrentTime, (num < 0f) ? 5f : num, true);
					}
					else
					{
						bool flag5 = this._waitTimer.Check(base.Mission.CurrentTime) || flag3;
						if (flag5)
						{
							bool canWander = this.CanWander;
							if (canWander)
							{
								this._waitTimer = null;
								UsableMachine usableMachine = this.FindTarget();
								bool flag6 = usableMachine == null || this.IsChildrenOfSameParent(usableMachine, this._wanderTarget);
								if (flag6)
								{
									AnimationPoint animationPoint2 = base.OwnerAgent.CurrentlyUsedGameObject as AnimationPoint;
									float num2 = ((animationPoint2 != null) ? animationPoint2.GetRandomWaitInSeconds() : 5f);
									this._waitTimer = new Timer(base.Mission.CurrentTime, (num2 < 0f) ? 5f : num2, true);
								}
								else
								{
									this._wanderTarget = usableMachine;
								}
							}
							else
							{
								this._waitTimer.Reset(100f);
							}
						}
					}
				}
			}
			base.Navigator.SetTarget(this._wanderTarget, false, Agent.AIScriptedFrameFlags.None);
			this._wasSimulation = isSimulation;
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x000CA790 File Offset: 0x000C8990
		private bool IsChildrenOfSameParent(UsableMachine machine, UsableMachine otherMachine)
		{
			WeakGameEntity weakGameEntity = machine.GameEntity;
			while (weakGameEntity.Parent != null)
			{
				weakGameEntity = weakGameEntity.Parent;
			}
			WeakGameEntity weakGameEntity2 = otherMachine.GameEntity;
			while (weakGameEntity2.Parent != null)
			{
				weakGameEntity2 = weakGameEntity2.Parent;
			}
			return weakGameEntity == weakGameEntity2;
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x000CA7F4 File Offset: 0x000C89F4
		public override void ConversationTick()
		{
			bool flag = this._waitTimer != null;
			if (flag)
			{
				this._waitTimer.Reset(base.Mission.CurrentTime);
			}
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000CA828 File Offset: 0x000C8A28
		public override float GetAvailability(bool isSimulation)
		{
			bool flag = this.FindTarget() == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x000CA858 File Offset: 0x000C8A58
		public override void SetCustomWanderTarget(UsableMachine customUsableMachine)
		{
			this._wanderTarget = customUsableMachine;
			bool flag = this._waitTimer != null;
			if (flag)
			{
				this._waitTimer = null;
			}
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000CA884 File Offset: 0x000C8A84
		private UsableMachine FindRandomWalkingTarget(bool forWaiting)
		{
			bool flag = forWaiting && (this._wanderTarget ?? base.Navigator.TargetUsableMachine) != null;
			UsableMachine usableMachine;
			if (flag)
			{
				usableMachine = null;
			}
			else
			{
				usableMachine = this._agentHandler.FindUnusedPointWithTagForAgent(base.OwnerAgent, "npc_common");
			}
			return usableMachine;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
		private UsableMachine FindTarget()
		{
			return this.FindRandomWalkingTarget(this._isIndoor && !this._indoorWanderingIsActive);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000CA900 File Offset: 0x000C8B00
		private float GetTargetScore(UsableMachine usableMachine)
		{
			bool flag = base.OwnerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.SpecialTargetTag != null && !usableMachine.GameEntity.HasTag(base.OwnerAgent.GetComponent<CampaignAgentComponent>().AgentNavigator.SpecialTargetTag);
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				StandingPoint vacantStandingPointForAI = usableMachine.GetVacantStandingPointForAI(base.OwnerAgent);
				bool flag2 = vacantStandingPointForAI == null || vacantStandingPointForAI.IsDisabledForAgent(base.OwnerAgent);
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					float num2 = 1f;
					Vec3 vec = vacantStandingPointForAI.GetUserFrameForAgent(base.OwnerAgent).Origin.GetGroundVec3MT() - base.OwnerAgent.Position;
					bool flag3 = vec.Length < 2f;
					if (flag3)
					{
						num2 *= vec.Length / 2f;
					}
					num = num2 * (0.8f + MBRandom.RandomFloat * 0.2f);
				}
			}
			return num;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000CAA00 File Offset: 0x000C8C00
		public override void OnSpecialTargetChanged()
		{
			bool flag = this._wanderTarget == null;
			if (!flag)
			{
				bool flag2 = !base.Navigator.SpecialTargetTag.IsEmpty<char>() && !this._wanderTarget.GameEntity.HasTag(base.Navigator.SpecialTargetTag);
				if (flag2)
				{
					this._wanderTarget = null;
					base.Navigator.SetTarget(this._wanderTarget, false, Agent.AIScriptedFrameFlags.None);
				}
				else
				{
					bool flag3 = base.Navigator.SpecialTargetTag.IsEmpty<char>() && !this._wanderTarget.GameEntity.HasTag("npc_common");
					if (flag3)
					{
						this._wanderTarget = null;
						base.Navigator.SetTarget(this._wanderTarget, false, Agent.AIScriptedFrameFlags.None);
					}
				}
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000CAACC File Offset: 0x000C8CCC
		public override string GetDebugInfo()
		{
			string text = "Walk ";
			bool flag = this._waitTimer != null;
			if (flag)
			{
				text = string.Concat(new object[]
				{
					text,
					"(Wait ",
					(int)this._waitTimer.ElapsedTime(),
					"/",
					this._waitTimer.Duration,
					")"
				});
			}
			else
			{
				bool flag2 = this._wanderTarget == null;
				if (flag2)
				{
					text += "(search for target!)";
				}
			}
			return text;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000CAB60 File Offset: 0x000C8D60
		protected override void OnDeactivate()
		{
			base.Navigator.ClearTarget();
			this._wanderTarget = null;
			this._waitTimer = null;
		}

		// Token: 0x04000C72 RID: 3186
		private readonly bool _isIndoor;

		// Token: 0x04000C73 RID: 3187
		private UsableMachine _wanderTarget;

		// Token: 0x04000C74 RID: 3188
		private Timer _waitTimer;

		// Token: 0x04000C75 RID: 3189
		private bool _indoorWanderingIsActive;

		// Token: 0x04000C76 RID: 3190
		private bool _outdoorWanderingIsActive;

		// Token: 0x04000C77 RID: 3191
		private bool _wasSimulation;

		// Token: 0x04000C78 RID: 3192
		private TORMissionAgentHandler _agentHandler;
	}
}
