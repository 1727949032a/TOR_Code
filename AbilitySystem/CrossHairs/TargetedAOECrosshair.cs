using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x0200032D RID: 813
	public class TargetedAOECrosshair : AbilityCrosshair
	{
		// Token: 0x06001AB2 RID: 6834 RVA: 0x000DDE68 File Offset: 0x000DC068
		public TargetedAOECrosshair(AbilityTemplate template)
			: base(template)
		{
			this._targetType = this._template.AbilityTargetType;
			this._crosshair = GameEntity.Instantiate(Mission.Current.Scene, "circular_targeting_rune", false, true, "");
			this._crosshair.EntityFlags |= EntityFlags.NotAffectedBySeason;
			MatrixFrame frame = this._crosshair.GetFrame();
			Vec3 vec = new Vec3(template.TargetCapturingRadius * 2f, template.TargetCapturingRadius * 2f, 1f, -1f);
			frame.Scale(in vec);
			this._crosshair.SetFrame(ref frame, true);
			base.InitializeColors();
			this.AddLight(1);
			this.IsVisible = false;
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000DDF38 File Offset: 0x000DC138
		public override void Tick()
		{
			bool flag = this._caster != null;
			if (flag)
			{
				this.UpdatePosition();
				bool flag2 = this.Targets != null;
				if (flag2)
				{
					this._previousTargets = new MBReadOnlyList<Agent>(new <>z__ReadOnlyArray<Agent>(this.Targets.ToArray<Agent>()));
				}
				this.UpdateTargets();
				this.UpdateAgentsGlow();
				base.Rotate();
				base.ChangeColor();
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000DDFA2 File Offset: 0x000DC1A2
		public override void Hide()
		{
			base.Hide();
			this.ClearArrays();
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000DDFB4 File Offset: 0x000DC1B4
		private void UpdatePosition()
		{
			bool flag = this._caster != null;
			if (flag)
			{
				bool projectedMousePositionOnGround = this._missionScreen.GetProjectedMousePositionOnGround(ref this._position, ref this._normal, BodyFlags.CommonFocusRayCastExcludeFlags, true);
				if (projectedMousePositionOnGround)
				{
					this._currentDistance = this._caster.Position.Distance(this._position);
					bool flag2 = this._currentDistance > this._template.MaxDistance;
					if (flag2)
					{
						this._position = this._caster.LookFrame.Advance(this._template.MaxDistance).origin;
						this._position.z = this._mission.Scene.GetGroundHeightAtPosition(base.Position, BodyFlags.CommonCollisionExcludeFlags);
					}
					base.Position = this._position;
					Mat3 mat = Mat3.CreateMat3WithForward(in this._normal);
					mat.RotateAboutSide(-90f.ToRadians());
					base.Rotation = mat;
				}
				else
				{
					this._position = this._caster.LookFrame.Advance(this._template.MaxDistance).origin;
					this._position.z = this._mission.Scene.GetGroundHeightAtPosition(base.Position, BodyFlags.CommonCollisionExcludeFlags);
					base.Position = this._position;
				}
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000DE11C File Offset: 0x000DC31C
		private void UpdateTargets()
		{
			AbilityTargetType targetType = this._targetType;
			AbilityTargetType abilityTargetType = targetType;
			if (abilityTargetType != AbilityTargetType.EnemiesInAOE)
			{
				if (abilityTargetType == AbilityTargetType.AlliesInAOE)
				{
					this.Targets = this._mission.GetNearbyAllyAgents(base.Position.AsVec2, this._template.TargetCapturingRadius, this._mission.PlayerTeam, this.Targets);
				}
			}
			else
			{
				this.Targets = this._mission.GetNearbyEnemyAgents(base.Position.AsVec2, this._template.TargetCapturingRadius, this._mission.PlayerTeam, this.Targets);
			}
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000DE1BC File Offset: 0x000DC3BC
		private void SetAgentContour(Agent agent, uint? color)
		{
			bool flag = agent == null;
			if (!flag)
			{
				bool flag2 = agent.State != AgentState.Active && agent.State != AgentState.Routed;
				if (!flag2)
				{
					agent.TrySetContourColor(color, true);
				}
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000DE1FD File Offset: 0x000DC3FD
		private void ClearAgentContour(Agent agent)
		{
			agent.TrySetContourColor(this.colorLess, true);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000DE210 File Offset: 0x000DC410
		private void UpdateAgentsGlow()
		{
			bool flag = this.Targets != null;
			if (flag)
			{
				foreach (Agent agent in this.Targets)
				{
					AbilityTargetType targetType = this._targetType;
					AbilityTargetType abilityTargetType = targetType;
					if (abilityTargetType != AbilityTargetType.EnemiesInAOE)
					{
						if (abilityTargetType == AbilityTargetType.AlliesInAOE)
						{
							this.SetAgentContour(agent, this.friendColor);
						}
					}
					else
					{
						this.SetAgentContour(agent, this.enemyColor);
					}
				}
			}
			bool flag2 = this._previousTargets != null;
			if (flag2)
			{
				foreach (Agent agent2 in this._previousTargets.Except(this.Targets))
				{
					this.ClearAgentContour(agent2);
				}
			}
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000DE30C File Offset: 0x000DC50C
		private void ClearArrays()
		{
			bool flag = this.Targets != null;
			if (flag)
			{
				foreach (Agent agent in this.Targets)
				{
					this.ClearAgentContour(agent);
				}
			}
			bool flag2 = this._previousTargets != null;
			if (flag2)
			{
				foreach (Agent agent2 in this._previousTargets.Except(this.Targets))
				{
					this.ClearAgentContour(agent2);
				}
			}
			this._previousTargets = null;
			this.Targets.Clear();
		}

		// Token: 0x04000E66 RID: 3686
		public MBList<Agent> Targets = new MBList<Agent>();

		// Token: 0x04000E67 RID: 3687
		private MBReadOnlyList<Agent> _previousTargets;

		// Token: 0x04000E68 RID: 3688
		private float _currentDistance;

		// Token: 0x04000E69 RID: 3689
		private Vec3 _position;

		// Token: 0x04000E6A RID: 3690
		private Vec3 _normal;

		// Token: 0x04000E6B RID: 3691
		private AbilityTargetType _targetType;
	}
}
