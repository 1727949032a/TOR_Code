using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.SFX;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x02000319 RID: 793
	public class ShadowStepScript : CareerAbilityScript
	{
		// Token: 0x06001A46 RID: 6726 RVA: 0x000DAECC File Offset: 0x000D90CC
		public override void Initialize(Ability ability, ref GameEntity entity)
		{
			base.Initialize(ability, ref entity);
			this.SaveKeyBindings();
			this._speed = 10f;
			bool flag = Agent.Main.GetHero().GetAllCareerChoices().Contains("FeralKeystone");
			if (flag)
			{
				this._speed *= 1.2f;
			}
			this._previousCameraAddedDistance = Mission.CameraAddedDistance;
			Mission.CameraAddedDistance = 200f;
			this._effectTickInterval = ability.Template.TickInterval;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x000DAF50 File Offset: 0x000D9150
		private void InstantiateFlightPrefab(MatrixFrame frame)
		{
			GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "FlyableObject", frame, true, "");
			gameEntity.BodyFlag = BodyFlags.Barrier3D;
			gameEntity.BodyFlag |= BodyFlags.DontCollideWithCamera;
			gameEntity.BodyFlag |= BodyFlags.CommonCollisionExcludeFlagsForAgent;
			gameEntity.EntityVisibilityFlags |= EntityVisibilityFlags.VisibleOnlyForEnvmap;
			this._playerFlyableObjectScript = gameEntity.GetFirstScriptOfType<PlayerFlyableObjectScript>();
			this._playerFlyableObjectScript.ActivateFlying();
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x000DAFD4 File Offset: 0x000D91D4
		private void SaveKeyBindings()
		{
			for (int i = 0; i < 4; i++)
			{
				this._axisKeys[i] = this._keyContext.GetGameKey(i).KeyboardKey.InputKey;
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000DB010 File Offset: 0x000D9210
		private void RestoreKeyBindings()
		{
			this._keyContext.GetGameKey(0).KeyboardKey.ChangeKey(this._axisKeys[0]);
			this._keyContext.GetGameKey(1).KeyboardKey.ChangeKey(this._axisKeys[1]);
			this._keyContext.GetGameKey(2).KeyboardKey.ChangeKey(this._axisKeys[2]);
			this._keyContext.GetGameKey(3).KeyboardKey.ChangeKey(this._axisKeys[3]);
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000DB09C File Offset: 0x000D929C
		private void DisbindKeyBindings()
		{
			for (int i = 1; i < 4; i++)
			{
				this._keyContext.GetGameKey(i).KeyboardKey.ChangeKey(InputKey.Invalid);
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000DB0D4 File Offset: 0x000D92D4
		protected override void OnBeforeTick(float dt)
		{
			bool flag = base.CasterAgent == null || base.CasterAgent.State != AgentState.Active || base.CasterAgent.Health <= 0f;
			if (flag)
			{
				bool flag2 = this._playerFlyableObjectScript.IsReady();
				if (flag2)
				{
					this._playerFlyableObjectScript.DeactivateFlying();
				}
			}
			else
			{
				bool flag3 = !base.HasTickedOnce;
				if (flag3)
				{
					base.CasterAgent.Disappear();
					base.CasterAgent.ToggleInvulnerable();
					bool isPlayerControlled = base.CasterAgent.IsPlayerControlled;
					if (isPlayerControlled)
					{
						this.DisbindKeyBindings();
					}
					MatrixFrame matrixFrame = base.CasterAgent.Frame.Elevate(3f);
					Agent.Main.TeleportToPosition(matrixFrame.origin);
					base.GameEntity.SetGlobalFrame(in matrixFrame, true);
					this.InstantiateFlightPrefab(matrixFrame);
				}
				else
				{
					bool flag4 = Input.IsKeyDown(this._axisKeys[0]);
					if (flag4)
					{
						bool flag5 = this._playerFlyableObjectScript.IsReady() && this.GetDistance() > 2f;
						if (flag5)
						{
							this.Fly(dt);
						}
						else
						{
							this.Fly(-dt * 0.5f);
						}
					}
				}
			}
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x000DB218 File Offset: 0x000D9418
		private float GetDistance()
		{
			float num = 3f;
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			Vec3 origin2 = base.GameEntity.GetGlobalFrame().Elevate(-2f).origin;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				float num2;
				bool flag = Mission.Current.Scene.RayCastForClosestEntityOrTerrain(origin, origin2, out num2, 0.01f, BodyFlags.CommonFocusRayCastExcludeFlags);
				if (flag)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x000DB2C0 File Offset: 0x000D94C0
		private void Fly(float dt)
		{
			bool flag = this._playerFlyableObjectScript.GameEntity == null;
			if (!flag)
			{
				MatrixFrame globalFrame = this._playerFlyableObjectScript.GameEntity.GetGlobalFrame();
				globalFrame.rotation = Mission.Current.GetCameraFrame().rotation;
				globalFrame.Elevate(-this._speed * dt);
				this._playerFlyableObjectScript.Advance(globalFrame);
				base.GameEntity.SetGlobalFrame(in globalFrame, true);
			}
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x000DB340 File Offset: 0x000D9540
		protected override void OnBeforeRemoved(int removeReason)
		{
			this.RestoreKeyBindings();
			bool flag = base.CasterAgent.State == AgentState.Unconscious || base.CasterAgent.State == AgentState.Killed;
			if (flag)
			{
				base.CasterAgent.AgentVisuals.GetEntity().ActivateRagdoll();
			}
			base.CasterAgent.Appear();
			base.CasterAgent.ToggleInvulnerable();
			this._playerFlyableObjectScript.DeactivateFlying();
			this._playerFlyableObjectScript.GameEntity.Remove(0);
			Mission.CameraAddedDistance = this._previousCameraAddedDistance;
		}

		// Token: 0x04000E1E RID: 3614
		private readonly InputKey[] _axisKeys = new InputKey[4];

		// Token: 0x04000E1F RID: 3615
		private readonly GameKeyContext _keyContext = HotKeyManager.GetCategory("Generic");

		// Token: 0x04000E20 RID: 3616
		private const float _minimalDistance = 2f;

		// Token: 0x04000E21 RID: 3617
		private float _speed = 10f;

		// Token: 0x04000E22 RID: 3618
		private float _effectTickInterval;

		// Token: 0x04000E23 RID: 3619
		private float _previousCameraAddedDistance = 0f;

		// Token: 0x04000E24 RID: 3620
		private PlayerFlyableObjectScript _playerFlyableObjectScript;
	}
}
