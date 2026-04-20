using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000317 RID: 791
	public class ProjectileScript : AbilityScript
	{
		// Token: 0x06001A37 RID: 6711 RVA: 0x000DAC81 File Offset: 0x000D8E81
		protected override bool ShouldMove()
		{
			return true;
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x000DAC84 File Offset: 0x000D8E84
		protected override void OnBeforeTick(float dt)
		{
			bool hasTickedOnce = base.HasTickedOnce;
			if (hasTickedOnce)
			{
				this.CheckMissile();
			}
			else
			{
				bool flag = base.CasterAgent != null;
				if (flag)
				{
					this.FireMissile();
				}
			}
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000DACBC File Offset: 0x000D8EBC
		private void FireMissile()
		{
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(base.Ability.StringID);
			this._missileId = base.CasterAgent.Index;
			bool flag = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == this._missileId) != null;
			if (flag)
			{
				this.RemoveProjectile();
			}
			float baseMovementSpeed = base.Ability.Template.BaseMovementSpeed;
			MissionWeapon missionWeapon = new MissionWeapon(@object, null, null);
			Mission mission = Mission.Current;
			Agent casterAgent = base.CasterAgent;
			MissionWeapon missionWeapon2 = missionWeapon;
			Vec3 eyeGlobalPosition = base.CasterAgent.GetEyeGlobalPosition();
			Vec3 lookDirection = base.CasterAgent.LookDirection;
			Vec3 lookDirection2 = base.CasterAgent.LookDirection;
			mission.AddCustomMissile(casterAgent, missionWeapon2, eyeGlobalPosition, lookDirection, Mat3.CreateMat3WithForward(in lookDirection2), baseMovementSpeed, baseMovementSpeed, false, null, this._missileId);
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000DAD80 File Offset: 0x000D8F80
		private void CheckMissile()
		{
			Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == this._missileId);
			bool flag = missile == null;
			if (flag)
			{
				base.Stop();
			}
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x000DADBC File Offset: 0x000D8FBC
		protected override MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == this._missileId);
			bool flag = missile != null;
			MatrixFrame matrixFrame2;
			if (flag)
			{
				MatrixFrame matrixFrame = oldFrame;
				matrixFrame.origin = missile.GetPosition();
				matrixFrame2 = matrixFrame;
			}
			else
			{
				matrixFrame2 = MatrixFrame.Identity;
			}
			return matrixFrame2;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000DAE0B File Offset: 0x000D900B
		protected override void OnBeforeRemoved(int removeReason)
		{
			this.RemoveProjectile();
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000DAE18 File Offset: 0x000D9018
		private void RemoveProjectile()
		{
			Mission.Missile missile = Mission.Current.MissilesList.FirstOrDefault((Mission.Missile x) => x.Index == this._missileId);
			bool flag = missile != null;
			if (flag)
			{
				Mission.Current.RemoveMissileAsClient(this._missileId);
				missile.Entity.Remove(0);
			}
		}

		// Token: 0x04000E1D RID: 3613
		private int _missileId;
	}
}
