using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000320 RID: 800
	public class VortexScript : AbilityScript
	{
		// Token: 0x06001A67 RID: 6759 RVA: 0x000DBEAC File Offset: 0x000DA0AC
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
			this._maxDeviation = base.Ability.Template.MaxRandomDeviation;
			List<WeakGameEntity> list = base.GameEntity.GetChildren().ToList<WeakGameEntity>();
			this._vortexPrefab = list[0];
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x000DBEFC File Offset: 0x000DA0FC
		protected override void OnAfterTick(float dt)
		{
			bool shouldRotateVisuals = base.Ability.Template.ShouldRotateVisuals;
			if (shouldRotateVisuals)
			{
				MatrixFrame frame = this._vortexPrefab.GetFrame();
				frame.rotation.RotateAboutUp(base.Ability.Template.VisualsRotationVelocity);
				this._vortexPrefab.SetFrame(ref frame, true);
				frame.origin = base.GameEntity.GlobalPosition;
			}
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000DBF70 File Offset: 0x000DA170
		protected override MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			MatrixFrame matrixFrame = new MatrixFrame(in oldFrame.rotation, in oldFrame.origin);
			bool flag = this._counter >= 1f;
			if (flag)
			{
				this._counter = 0f;
				this._currentDeviation = MBRandom.RandomFloatRanged(-this._maxDeviation, this._maxDeviation) * dt;
			}
			else
			{
				bool flag2 = this._counter < 1f;
				if (flag2)
				{
					this._counter += dt;
				}
			}
			matrixFrame.rotation.RotateAboutUp(this._currentDeviation);
			float num = base.Ability.Template.BaseMovementSpeed * dt;
			matrixFrame.Advance(num);
			float groundHeightAtPosition;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				groundHeightAtPosition = Mission.Current.Scene.GetGroundHeightAtPosition(matrixFrame.origin, BodyFlags.CommonCollisionExcludeFlags);
			}
			matrixFrame.origin.z = groundHeightAtPosition + base.Ability.Template.Offset;
			oldFrame.origin = matrixFrame.origin;
			return oldFrame;
		}

		// Token: 0x04000E34 RID: 3636
		private float _counter = 1f;

		// Token: 0x04000E35 RID: 3637
		private float _maxDeviation;

		// Token: 0x04000E36 RID: 3638
		private float _currentDeviation;

		// Token: 0x04000E37 RID: 3639
		private WeakGameEntity _vortexPrefab;
	}
}
