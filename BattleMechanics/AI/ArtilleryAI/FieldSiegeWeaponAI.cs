using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.BattleMechanics.Artillery;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.ArtilleryAI
{
	// Token: 0x020002CB RID: 715
	public class FieldSiegeWeaponAI : UsableMachineAIBase
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x000CD344 File Offset: 0x000CB544
		public FieldSiegeWeaponAI(BaseFieldSiegeWeapon usableMachine)
			: base(usableMachine)
		{
			this._fieldSiegeWeapon = usableMachine;
			this.targetDecisionFunctions = this.CreateTargetingFunctions();
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x000CD362 File Offset: 0x000CB562
		public override bool HasActionCompleted
		{
			get
			{
				return base.HasActionCompleted;
			}
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x000CD36C File Offset: 0x000CB56C
		protected override void OnTick(Agent agentToCompareTo, Formation formationToCompareTo, Team potentialUsersTeam, float dt)
		{
			base.OnTick(agentToCompareTo, formationToCompareTo, potentialUsersTeam, dt);
			bool flag = this._fieldSiegeWeapon.PilotAgent != null && this._fieldSiegeWeapon.PilotAgent.IsAIControlled;
			if (flag)
			{
				bool flag2 = this._fieldSiegeWeapon.State == RangedSiegeWeapon.WeaponState.Idle;
				if (flag2)
				{
					bool flag3 = this._target != null;
					if (flag3)
					{
						bool flag4 = this._fieldSiegeWeapon.Target != this._target;
						if (flag4)
						{
							this._fieldSiegeWeapon.SetTarget(this._target);
						}
						bool flag5 = this._fieldSiegeWeapon.Target != null && this._fieldSiegeWeapon.PilotAgent.Formation.FiringOrder.OrderType != OrderType.HoldFire;
						if (flag5)
						{
							Vec3 adjustedTargetPosition = this.GetAdjustedTargetPosition(this._fieldSiegeWeapon.Target);
							bool flag6 = adjustedTargetPosition != Vec3.Zero && this._fieldSiegeWeapon.AimAtThreat(this._fieldSiegeWeapon.Target) && this._fieldSiegeWeapon.IsTargetInRange(adjustedTargetPosition) && this._fieldSiegeWeapon.IsSafeToFire();
							if (flag6)
							{
								this._fieldSiegeWeapon.AiRequestsShoot();
								this._target = null;
							}
							bool flag7 = !this._fieldSiegeWeapon.IsSafeToFire();
							if (flag7)
							{
								this._target = null;
							}
						}
					}
					else
					{
						this._fieldSiegeWeapon.ClearTarget();
						this._target = this.FindNewTarget();
					}
				}
			}
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x000CD4F0 File Offset: 0x000CB6F0
		private Vec3 GetAdjustedTargetPosition(Target target)
		{
			bool flag = ((target != null) ? target.Formation : null) == null;
			Vec3 vec;
			if (flag)
			{
				vec = Vec3.Zero;
			}
			else
			{
				Agent agent = ((target.SelectedWorldPosition == Vec3.Zero) ? CommonAIFunctions.GetRandomAgent(target.Formation) : target.Agent);
				bool flag2 = agent == null;
				if (flag2)
				{
					vec = Vec3.Zero;
				}
				else
				{
					target.Agent = agent;
					Vec3 vec2 = target.Formation.CachedCurrentVelocity.ToVec3(0f);
					float estimatedCurrentFlightTime = this._fieldSiegeWeapon.GetEstimatedCurrentFlightTime();
					target.SelectedWorldPosition = target.Position + vec2 * estimatedCurrentFlightTime;
					vec = target.SelectedWorldPosition;
				}
			}
			return vec;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x000CD5A8 File Offset: 0x000CB7A8
		private Target FindNewTarget()
		{
			List<Target> list = this.GetAllThreats().FindAll(delegate(Target target)
			{
				bool flag;
				if (target.Formation != null)
				{
					flag = target.Formation.GetCountOfUnitsWithCondition((Agent x) => x.IsActive()) > 0;
				}
				else
				{
					flag = true;
				}
				return flag;
			}).ToList<Target>();
			Target target2;
			if (list.Count <= 0)
			{
				target2 = null;
			}
			else
			{
				target2 = list.MaxBy((Target target) => target.UtilityValue);
			}
			return target2;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x000CD61C File Offset: 0x000CB81C
		private List<Target> GetAllThreats()
		{
			List<Target> list = new List<Target>();
			foreach (Formation formation in this.GetUnemployedEnemyFormations())
			{
				Target targetValueOfFormation = this.GetTargetValueOfFormation(formation);
				bool flag = targetValueOfFormation.UtilityValue != -1f && this._fieldSiegeWeapon.IsTargetInRange(targetValueOfFormation.GetPosition());
				if (flag)
				{
					list.Add(targetValueOfFormation);
				}
			}
			return list;
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x000CD6B0 File Offset: 0x000CB8B0
		private Target GetTargetValueOfFormation(Formation formation)
		{
			Target target = new Target
			{
				Formation = formation
			};
			target.UtilityValue = this.targetDecisionFunctions.GeometricMean(target);
			return target;
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000CD6E4 File Offset: 0x000CB8E4
		private IEnumerable<Formation> GetUnemployedEnemyFormations()
		{
			return from f in Mission.Current.Teams.Where((Team t) => t.Side.GetOppositeSide() == this._fieldSiegeWeapon.Side).SelectMany((Team t) => t.GetFormationsIncludingSpecial())
				where f.CountOfUnits > 0
				select f;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000CD75C File Offset: 0x000CB95C
		private List<Axis> CreateTargetingFunctions()
		{
			List<Axis> list = new List<Axis>();
			list.Add(new Axis(0f, 300f, (float x) => 0.7f - 3f * (float)Math.Pow((double)(x - 0.3f), 3.0) + (float)Math.Pow((double)x, 2.0), CommonAIDecisionFunctions.DistanceToTarget(() => this._fieldSiegeWeapon.GameEntity.GlobalPosition), null));
			list.Add(new Axis(0f, CommonAIDecisionFunctions.CalculateEnemyTotalPower(this._fieldSiegeWeapon.Team), (float x) => x, CommonAIDecisionFunctions.FormationPower(), null));
			list.Add(new Axis(0f, 70f, (float x) => x, CommonAIDecisionFunctions.UnitCount(), null));
			list.Add(new Axis(0f, 10f, (float x) => x, CommonAIDecisionFunctions.TargetDistanceToHostiles(null), null));
			return list;
		}

		// Token: 0x04000C9C RID: 3228
		private readonly BaseFieldSiegeWeapon _fieldSiegeWeapon;

		// Token: 0x04000C9D RID: 3229
		private Target _target;

		// Token: 0x04000C9E RID: 3230
		private List<Axis> targetDecisionFunctions;
	}
}
