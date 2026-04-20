using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x02000329 RID: 809
	public class Pointer : AbilityCrosshair
	{
		// Token: 0x06001A9B RID: 6811 RVA: 0x000DD8D8 File Offset: 0x000DBAD8
		public Pointer(AbilityTemplate template)
			: base(template)
		{
			this._crosshair = GameEntity.Instantiate(Mission.Current.Scene, "circular_targeting_rune", false, true, "");
			this._crosshair.EntityFlags |= EntityFlags.NotAffectedBySeason;
			MatrixFrame frame = this._crosshair.GetFrame();
			Vec3 vec = new Vec3(template.TargetCapturingRadius, template.TargetCapturingRadius, 1f, -1f);
			frame.Scale(in vec);
			this._crosshair.SetFrame(ref frame, true);
			base.InitializeColors();
			this.AddLight(1);
			this.IsVisible = false;
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000DD97F File Offset: 0x000DBB7F
		public override void Tick()
		{
			this.UpdatePosition();
			base.Rotate();
			base.ChangeColor();
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000DD998 File Offset: 0x000DBB98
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

		// Token: 0x04000E5D RID: 3677
		private float _currentDistance;

		// Token: 0x04000E5E RID: 3678
		private Vec3 _position;

		// Token: 0x04000E5F RID: 3679
		private Vec3 _normal;
	}
}
