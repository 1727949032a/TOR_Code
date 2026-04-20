using System;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000248 RID: 584
	[DefaultView]
	public class CinematicCameraMissionView : MissionView
	{
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x000B7644 File Offset: 0x000B5844
		protected IInputContext Input
		{
			get
			{
				return base.MissionScreen.InputManager;
			}
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x000B7651 File Offset: 0x000B5851
		public CinematicCameraMissionView()
		{
			this._hasInitialized = false;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x000B767B File Offset: 0x000B587B
		public override void AfterStart()
		{
			this._agentController = base.Mission.GetMissionBehavior<MissionMainAgentController>();
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000B7690 File Offset: 0x000B5890
		public override bool UpdateOverridenCamera(float dt)
		{
			bool flag = this._hasInitialized && this._isCameraActive;
			if (flag)
			{
				Vec2 vec = new Vec2(this.Input.GetMouseMoveX(), this.Input.GetMouseMoveY());
				bool flag2 = MathF.Abs(vec.x) < 0.2f;
				if (flag2)
				{
					vec.x = 0f;
				}
				bool flag3 = MathF.Abs(vec.y) < 0.2f;
				if (flag3)
				{
					vec.y = 0f;
				}
				MatrixFrame frame = this._camera.Frame;
				frame.rotation.RotateAboutSide(-vec.y.ToRadians() * dt * this._cameraSpeed);
				frame.rotation.RotateAboutForward(-vec.x.ToRadians() * dt * this._cameraSpeed);
				float num = 0f;
				float num2 = 0f;
				bool flag4 = this.Input.IsGameKeyDown(0);
				if (flag4)
				{
					num -= 1f;
				}
				bool flag5 = this.Input.IsGameKeyDown(1);
				if (flag5)
				{
					num += 1f;
				}
				bool flag6 = this.Input.IsGameKeyDown(2);
				if (flag6)
				{
					num2 -= 1f;
				}
				bool flag7 = this.Input.IsGameKeyDown(3);
				if (flag7)
				{
					num2 += 1f;
				}
				frame.Elevate(num * dt * this._cameraSpeed);
				frame.Strafe(num2 * dt * this._cameraSpeed);
				Vec3 vec2 = new Vec3(0f, 0f, 1f, -1f);
				Vec3 u = frame.rotation.u;
				u.Normalize();
				Vec3 vec3 = Vec3.CrossProduct(vec2, u);
				bool flag8 = vec3.LengthSquared < 0.01f;
				if (flag8)
				{
					vec3 = frame.rotation.s;
				}
				else
				{
					vec3.Normalize();
				}
				Vec3 vec4 = Vec3.CrossProduct(u, vec3);
				vec4.Normalize();
				frame.rotation.u = u;
				frame.rotation.s = vec3;
				frame.rotation.f = vec4;
				this._camera.Frame = frame;
			}
			return false;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x000B78CC File Offset: 0x000B5ACC
		public override void OnMissionScreenTick(float dt)
		{
			bool flag = !this._hasInitialized && this._camera == null && base.MissionScreen.CombatCamera != null && base.MissionScreen.MissionStartedRendering();
			if (flag)
			{
				this._camera = Camera.CreateCamera();
				this._camera.FillParametersFrom(base.MissionScreen.CombatCamera);
				this._hasInitialized = true;
			}
			bool flag2 = this.Input.IsKeyReleased(InputKey.NumpadPlus);
			if (flag2)
			{
				this._camera.Frame = base.MissionScreen.CombatCamera.Frame;
				base.MissionScreen.CustomCamera = this._camera;
				this._agentController.IsDisabled = true;
				this._agentController.Disable();
				this._isCameraActive = true;
			}
			bool flag3 = this.Input.IsKeyReleased(InputKey.NumpadMinus);
			if (flag3)
			{
				base.MissionScreen.CustomCamera = null;
				this._agentController.IsDisabled = false;
				this._agentController.Enable();
				this._isCameraActive = false;
			}
			this.UpdateOverridenCamera(dt);
		}

		// Token: 0x04000B09 RID: 2825
		private Camera _camera;

		// Token: 0x04000B0A RID: 2826
		private bool _hasInitialized = false;

		// Token: 0x04000B0B RID: 2827
		private bool _isCameraActive = false;

		// Token: 0x04000B0C RID: 2828
		private float _cameraSpeed = 5f;

		// Token: 0x04000B0D RID: 2829
		private MissionMainAgentController _agentController;
	}
}
