using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029E RID: 670
	public abstract class BaseFieldSiegeWeapon : RangedSiegeWeapon
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600163F RID: 5695
		public abstract float ProjectileVelocity { get; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x000C4710 File Offset: 0x000C2910
		public override BattleSideEnum Side
		{
			get
			{
				return this._side;
			}
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000C4718 File Offset: 0x000C2918
		public void SetSide(BattleSideEnum side)
		{
			this._side = side;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x000C4721 File Offset: 0x000C2921
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x000C4729 File Offset: 0x000C2929
		public Target Target { get; protected set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x000C4732 File Offset: 0x000C2932
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x000C473A File Offset: 0x000C293A
		public Team Team { get; set; }

		// Token: 0x06001646 RID: 5702 RVA: 0x000C4743 File Offset: 0x000C2943
		public void SetTarget(Target target)
		{
			this.Target = target;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000C474D File Offset: 0x000C294D
		public void ClearTarget()
		{
			this.Target = null;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000C4758 File Offset: 0x000C2958
		public bool IsTargetInRange(Vec3 position)
		{
			Vec3 projectileEntityCurrentGlobalPosition = this.ProjectileEntityCurrentGlobalPosition;
			Vec3 vec = position - projectileEntityCurrentGlobalPosition;
			float maximumRange = Ballistics.GetMaximumRange(this.ShootingSpeed, vec.z);
			vec.z = 0f;
			return vec.Length < maximumRange;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000C47A4 File Offset: 0x000C29A4
		public bool IsSafeToFire()
		{
			float num;
			Agent agent;
			float num2;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				Mission mission = Mission.Current;
				Vec3 missileStartingGlobalPositionForSimulation = base.MissileStartingGlobalPositionForSimulation;
				Vec3 missileStartingGlobalPositionForSimulation2 = base.MissileStartingGlobalPositionForSimulation;
				Vec3 shootingDirection = this.ShootingDirection;
				agent = mission.RayCastForClosestAgent(missileStartingGlobalPositionForSimulation, missileStartingGlobalPositionForSimulation2 + shootingDirection.NormalizedCopy() * 60f, -1, 0.05f, out num);
				WeakGameEntity weakGameEntity;
				Mission.Current.Scene.RayCastForClosestEntityOrTerrain(base.MissileStartingGlobalPositionForSimulation, base.MissileStartingGlobalPositionForSimulation + this.ShootingDirection.NormalizedCopy() * 25f, out num2, out shootingDirection, out weakGameEntity, 0.05f, BodyFlags.CommonFocusRayCastExcludeFlags);
			}
			return (num >= 50f || agent == null || agent.IsEnemyOf(base.PilotAgent)) && num2 >= 15f;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000C4898 File Offset: 0x000C2A98
		public float GetEstimatedCurrentFlightTime()
		{
			bool flag = this.Target == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				Vec3 vec = this.Target.SelectedWorldPosition - base.MissileStartingGlobalPositionForSimulation;
				num = Ballistics.GetTimeOfProjectileFlight(this.ShootingSpeed, this.CurrentReleaseAngle, vec.Length);
			}
			return num;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000C48F0 File Offset: 0x000C2AF0
		public override float GetTargetReleaseAngle(Vec3 target)
		{
			Vec3 vec;
			float num = this.GetTargetReleaseAngle(target, out vec);
			bool flag = num == float.NaN;
			if (flag)
			{
				num = base.GetTargetReleaseAngle(target);
			}
			return num;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000C4924 File Offset: 0x000C2B24
		public float GetTargetReleaseAngle(Vec3 target, out Vec3 launchVec)
		{
			Vec3 zero = Vec3.Zero;
			Vec3 zero2 = Vec3.Zero;
			launchVec = Vec3.Zero;
			int launchVectorForProjectileToHitTarget = Ballistics.GetLaunchVectorForProjectileToHitTarget(base.MissileStartingGlobalPositionForSimulation, this.ShootingSpeed, target, out zero, out zero2);
			bool flag = launchVectorForProjectileToHitTarget <= 0;
			float num;
			if (flag)
			{
				num = float.NaN;
			}
			else
			{
				bool flag2 = launchVectorForProjectileToHitTarget == 2;
				if (flag2)
				{
					bool preferHighAngle = this.PreferHighAngle;
					if (preferHighAngle)
					{
						launchVec = zero2;
					}
					else
					{
						launchVec = zero;
					}
				}
				else
				{
					bool flag3 = zero != Vec3.Zero;
					if (flag3)
					{
						launchVec = zero;
					}
					else
					{
						launchVec = zero2;
					}
				}
				Vec3 vec = launchVec.NormalizedCopy();
				vec.z = 0f;
				Vec3 vec2 = launchVec.NormalizedCopy();
				Vec3 vec3 = vec2 - vec;
				float z = vec3.z;
				float num2 = Vec3.AngleBetweenTwoVectors(vec, vec2);
				bool flag4 = z < 0f;
				if (flag4)
				{
					num2 = -num2;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000C4A20 File Offset: 0x000C2C20
		public new Vec3 GetEstimatedTargetMovementVector(Vec3 targetCurrentPosition, Vec3 targetVelocity)
		{
			bool flag = targetVelocity == Vec3.Zero;
			Vec3 vec;
			if (flag)
			{
				vec = Vec3.Zero;
			}
			else
			{
				vec = targetVelocity * this.GetEstimatedCurrentFlightTime();
			}
			return vec;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000C4A58 File Offset: 0x000C2C58
		public override bool IsDisabledForBattleSideAI(BattleSideEnum sideEnum)
		{
			return sideEnum != this.Side;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x000C4A78 File Offset: 0x000C2C78
		protected void ForceAmmoPointUsage()
		{
			bool flag = base.State == RangedSiegeWeapon.WeaponState.LoadingAmmo && !this.LoadAmmoStandingPoint.HasUser && !this.LoadAmmoStandingPoint.HasAIMovingTo;
			if (flag)
			{
				foreach (StandingPoint standingPoint in base.AmmoPickUpPoints)
				{
					bool isDeactivated = standingPoint.IsDeactivated;
					if (isDeactivated)
					{
						standingPoint.SetIsDeactivatedSynched(false);
					}
				}
			}
			else
			{
				foreach (StandingPoint standingPoint2 in base.AmmoPickUpPoints)
				{
					bool flag2 = !standingPoint2.IsDeactivated;
					if (flag2)
					{
						standingPoint2.SetIsDeactivatedSynched(true);
					}
				}
			}
		}

		// Token: 0x04000C0E RID: 3086
		public bool PreferHighAngle = false;

		// Token: 0x04000C0F RID: 3087
		private BattleSideEnum _side;
	}
}
