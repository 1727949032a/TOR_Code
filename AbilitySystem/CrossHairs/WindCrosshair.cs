using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x0200032E RID: 814
	public class WindCrosshair : AbilityCrosshair
	{
		// Token: 0x06001ABB RID: 6843 RVA: 0x000DE3EC File Offset: 0x000DC5EC
		public WindCrosshair(AbilityTemplate template)
			: base(template)
		{
			this._crosshair = GameEntity.CreateEmpty(this._mission.Scene, false, true, true);
			GameEntity gameEntity = GameEntity.Instantiate(this._mission.Scene, "linear_targeting_rune", false, true, "");
			MatrixFrame frame = gameEntity.GetFrame();
			Vec3 vec = new Vec3(template.Radius, template.Radius, 1f, -1f);
			frame.Scale(in vec);
			frame.Advance(-0.8f);
			frame.Strafe(0.025f);
			gameEntity.SetFrame(ref frame, true);
			this._crosshair.AddChild(gameEntity, false);
			this._crosshair.EntityFlags |= EntityFlags.NotAffectedBySeason;
			base.InitializeColors();
			this.AddLight((int)template.Radius * 8);
			this.IsVisible = false;
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000DE4CE File Offset: 0x000DC6CE
		public override void Tick()
		{
			this.UpdateFrame();
			base.ChangeColor();
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000DE4E0 File Offset: 0x000DC6E0
		private void UpdateFrame()
		{
			bool flag = this._caster != null;
			if (flag)
			{
				this._missionScreen.GetProjectedMousePositionOnGround(ref this._position, ref this._normal, BodyFlags.CommonFocusRayCastExcludeFlags, true);
				this._currentHeight = this._mission.Scene.GetGroundHeightAtPosition(base.Position, BodyFlags.CommonCollisionExcludeFlags);
				this._currentDistance = this._caster.Position.Distance(this._position);
				this._frame = this._caster.LookFrame;
				this._frame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				bool flag2 = this._currentDistance < this._template.MinDistance;
				if (flag2)
				{
					this._position = this._frame.Advance(this._template.MinDistance).origin;
					this._position.z = this._currentHeight;
				}
				else
				{
					bool flag3 = this._currentDistance > this._template.MaxDistance;
					if (flag3)
					{
						this._position = this._caster.LookFrame.Advance(this._template.MaxDistance).origin;
						this._position.z = this._currentHeight;
					}
				}
				this._frame.origin = this._position;
				Mat3 mat = Mat3.CreateMat3WithForward(in this._normal);
				this._frame.rotation.u = mat.f;
				this._frame.rotation.RotateAboutSide(5f.ToRadians());
				this._frame.rotation.Orthonormalize();
				this._crosshair.SetGlobalFrame(in this._frame, true);
			}
		}

		// Token: 0x04000E6C RID: 3692
		private float _currentHeight;

		// Token: 0x04000E6D RID: 3693
		private float _currentDistance;

		// Token: 0x04000E6E RID: 3694
		private Vec3 _position;

		// Token: 0x04000E6F RID: 3695
		private Vec3 _normal;

		// Token: 0x04000E70 RID: 3696
		private MatrixFrame _frame;
	}
}
