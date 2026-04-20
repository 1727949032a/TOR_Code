using System;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x0200032C RID: 812
	public class SingleTargetCrosshair : MissileCrosshair
	{
		// Token: 0x06001AA9 RID: 6825 RVA: 0x000DDC02 File Offset: 0x000DBE02
		public SingleTargetCrosshair(AbilityTemplate template)
			: base(template)
		{
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000DDC0C File Offset: 0x000DBE0C
		public override void Tick()
		{
			this.FindTarget();
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000DDC16 File Offset: 0x000DBE16
		public override void Show()
		{
			base.Show();
			this._cachedTarget = null;
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000DDC27 File Offset: 0x000DBE27
		public override void Hide()
		{
			base.Hide();
			this.UnlockTarget();
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000DDC38 File Offset: 0x000DBE38
		private void FindTarget()
		{
			Vec3 zero = Vec3.Zero;
			Vec3 zero2 = Vec3.Zero;
			this._missionScreen.ScreenPointToWorldRay(Input.MousePositionRanged, ref zero, ref zero2);
			bool flag = !this._mission.CameraIsFirstPerson;
			if (flag)
			{
				Vec3 vec;
				this._missionScreen.GetProjectedMousePositionOnGround(ref zero2, ref vec, BodyFlags.CommonFocusRayCastExcludeFlags, true);
			}
			float num;
			Agent agent;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				agent = this._mission.RayCastForClosestAgent(zero, zero2, -1, 0.05f, out num);
			}
			bool flag2 = agent == null;
			if (flag2)
			{
				this.UnlockTarget();
			}
			else
			{
				bool flag3 = agent.IsMount && agent.RiderAgent != null;
				if (flag3)
				{
					agent = agent.RiderAgent;
				}
				AbilityTargetType abilityTargetType = this._template.AbilityTargetType;
				bool flag4 = num <= this._template.MaxDistance && (((abilityTargetType == AbilityTargetType.SingleEnemy || abilityTargetType == AbilityTargetType.EnemiesInAOE) && agent.IsEnemyOf(this._caster)) || ((abilityTargetType == AbilityTargetType.SingleAlly || abilityTargetType == AbilityTargetType.AlliesInAOE) && !agent.IsEnemyOf(this._caster)));
				bool flag5 = flag4;
				if (flag5)
				{
					bool flag6 = agent != this._cachedTarget;
					if (flag6)
					{
						this.UnlockTarget();
					}
					this.LockTarget(agent);
					base.Position = agent.Position;
				}
				else
				{
					this.UnlockTarget();
					Vec3 vec = default(Vec3);
					base.Position = vec;
				}
			}
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000DDDC0 File Offset: 0x000DBFC0
		private void LockTarget(Agent newTarget)
		{
			this._cachedTarget = newTarget;
			bool flag = newTarget.IsEnemyOf(this._caster);
			if (flag)
			{
				this._cachedTarget.TrySetContourColor(this.enemyColor, true);
			}
			else
			{
				this._cachedTarget.TrySetContourColor(this.friendColor, true);
			}
			this._isTargetLocked = true;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000DDE18 File Offset: 0x000DC018
		public void UnlockTarget()
		{
			bool flag = Mission.Current.CurrentState != Mission.State.Over;
			if (flag)
			{
				this._cachedTarget.TrySetContourColor(this.colorLess, true);
			}
			this._isTargetLocked = false;
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x000DDE56 File Offset: 0x000DC056
		public Agent CachedTarget
		{
			get
			{
				return this._cachedTarget;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x000DDE5E File Offset: 0x000DC05E
		public bool IsTargetLocked
		{
			get
			{
				return this._isTargetLocked;
			}
		}

		// Token: 0x04000E64 RID: 3684
		private Agent _cachedTarget;

		// Token: 0x04000E65 RID: 3685
		private bool _isTargetLocked;
	}
}
