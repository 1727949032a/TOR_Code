using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.CrossHairs;
using TOR_Core.BattleMechanics.Crosshairs;
using TOR_Core.Extensions;

namespace TOR_Core.Battle.CrosshairMissionBehavior
{
	// Token: 0x02000246 RID: 582
	[OverrideView(typeof(MissionCrosshair))]
	public class CustomCrosshairMissionBehavior : MissionView
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x000B6352 File Offset: 0x000B4552
		public ICrosshair CurrentCrosshair
		{
			get
			{
				return this._currentCrosshair;
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000B635C File Offset: 0x000B455C
		public override void OnMissionScreenTick(float dt)
		{
			bool flag = !this._areCrosshairsInitialized;
			if (flag)
			{
				bool flag2 = Agent.Main != null && base.MissionScreen != null;
				if (!flag2)
				{
					return;
				}
				this.InitializeCrosshairs();
			}
			bool flag3 = this.CanUseCrosshair();
			if (flag3)
			{
				bool flag4 = this.CanUseAbilityCrosshair();
				if (flag4)
				{
					bool flag5 = this._currentCrosshair == this._weaponCrosshair;
					if (flag5)
					{
						this._weaponCrosshair.DisableTargetGadgetOpacities();
					}
					bool flag6 = this._currentCrosshair != this._abilityCrosshair;
					if (flag6)
					{
						this.ChangeCrosshair(this._abilityCrosshair);
					}
				}
				else
				{
					bool flag7 = !Agent.Main.WieldedWeapon.IsEmpty;
					if (flag7)
					{
						bool flag8 = this.CanUseSniperScope() && Agent.Main.WieldedWeapon.CurrentUsageItem.IsRangedWeapon;
						if (flag8)
						{
							bool flag9 = this._currentCrosshair != this._sniperScope;
							if (flag9)
							{
								this.ChangeCrosshair(this._sniperScope);
							}
						}
						else
						{
							bool flag10 = this._currentCrosshair != this._weaponCrosshair;
							if (flag10)
							{
								this.ChangeCrosshair(this._weaponCrosshair);
							}
						}
					}
					else
					{
						this.ChangeCrosshair(null);
					}
				}
				bool flag11 = this._currentCrosshair != null;
				if (flag11)
				{
					this._currentCrosshair.Tick();
				}
			}
			else
			{
				bool flag12 = this._currentCrosshair != null;
				if (flag12)
				{
					this.ChangeCrosshair(null);
				}
			}
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000B64D8 File Offset: 0x000B46D8
		private void ChangeCrosshair(ICrosshair crosshair)
		{
			ICrosshair currentCrosshair = this._currentCrosshair;
			if (currentCrosshair != null)
			{
				currentCrosshair.Hide();
			}
			this._currentCrosshair = crosshair;
			bool flag = this._currentCrosshair != null;
			if (flag)
			{
				this._currentCrosshair.Show();
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000B6518 File Offset: 0x000B4718
		private bool CanUseCrosshair()
		{
			bool flag = this._careerAbility != null && this._careerAbility.RequiresDisabledCrosshairDuringAbility && this._careerAbility.IsActive;
			return Agent.Main != null && Agent.Main.State == AgentState.Active && !flag && base.Mission.Mode != MissionMode.Conversation && base.Mission.Mode != MissionMode.Deployment && base.Mission.Mode != MissionMode.CutScene && base.MissionScreen != null && base.MissionScreen.CustomCamera == null && (base.MissionScreen.OrderFlag == null || !base.MissionScreen.OrderFlag.IsVisible) && !base.MissionScreen.IsViewingCharacter() && !base.MissionScreen.IsPhotoModeEnabled && !MBEditor.EditModeEnabled && BannerlordConfig.DisplayTargetingReticule && !ScreenManager.GetMouseVisibility();
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x000B660C File Offset: 0x000B480C
		private bool CanUseAbilityCrosshair()
		{
			TextObject textObject;
			return !base.Mission.IsFriendlyMission && this._missionLogic != null && this._missionLogic.CurrentState == AbilityModeState.Targeting && !this._abilityComponent.CurrentAbility.IsDisabled(Agent.Main, out textObject);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x000B6660 File Offset: 0x000B4860
		private void InitializeCrosshairs()
		{
			this._weaponCrosshair = new Crosshair();
			this._weaponCrosshair.InitializeCrosshair();
			this._sniperScope = new SniperScope();
			bool flag = Agent.Main.IsAbilityUser() && (this._abilityComponent = Agent.Main.GetComponent<AbilityComponent>()) != null;
			if (flag)
			{
				this._missionLogic = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
				this._abilityComponent.CurrentAbilityChanged += this.ChangeAbilityCrosshair;
				this._abilityComponent.InitializeCrosshairs();
				Ability currentAbility = this._abilityComponent.CurrentAbility;
				this._abilityCrosshair = ((currentAbility != null) ? currentAbility.Crosshair : null);
				bool flag2 = Game.Current.GameType is Campaign;
				if (flag2)
				{
					AbilityComponent abilityComponent = this._abilityComponent;
					this._careerAbility = ((abilityComponent != null) ? abilityComponent.CareerAbility : null);
				}
			}
			this._areCrosshairsInitialized = true;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x000B6748 File Offset: 0x000B4948
		public override void OnMissionScreenFinalize()
		{
			bool flag = !this._areCrosshairsInitialized;
			if (!flag)
			{
				ICrosshair currentCrosshair = this._currentCrosshair;
				if (currentCrosshair != null)
				{
					currentCrosshair.Hide();
				}
				bool flag2 = this._abilityComponent != null;
				if (flag2)
				{
					this._abilityComponent.CurrentAbilityChanged -= this.ChangeAbilityCrosshair;
				}
				this._weaponCrosshair.FinalizeCrosshair();
				this._sniperScope.FinalizeCrosshair();
				this._careerAbility = null;
				this._missionLogic = null;
				this._abilityComponent = null;
				this._abilityCrosshair = null;
				this._sniperScope = null;
				this._currentCrosshair = null;
				this._areCrosshairsInitialized = false;
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x000B67EC File Offset: 0x000B49EC
		private bool CanUseSniperScope()
		{
			return base.Mission.CameraIsFirstPerson && base.Input.IsKeyDown(InputKey.LeftShift) && base.Input.IsKeyDown(InputKey.LeftMouseButton) && Agent.Main.GetCurrentActionType(1) == Agent.ActionCodeType.ReadyRanged && Agent.Main.WieldedWeapon.Item.StringId.Contains("longrifle") && this.IsRightAngleToShoot();
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x000B6867 File Offset: 0x000B4A67
		private void ChangeAbilityCrosshair(AbilityCrosshair crosshair)
		{
			AbilityCrosshair abilityCrosshair = this._abilityCrosshair;
			if (abilityCrosshair != null)
			{
				abilityCrosshair.Hide();
			}
			this._abilityCrosshair = crosshair;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000B6884 File Offset: 0x000B4A84
		private bool IsRightAngleToShoot()
		{
			float num = MBMath.WrapAngle(Agent.Main.LookDirection.AsVec2.RotationInRadians - Agent.Main.GetMovementDirection().RotationInRadians);
			Vec2 bodyRotationConstraint = Agent.Main.GetBodyRotationConstraint(1);
			return Mission.Current.MainAgent.MountAgent == null || MBMath.IsBetween(num, bodyRotationConstraint.x, bodyRotationConstraint.y) || (bodyRotationConstraint.x >= -0.1f && bodyRotationConstraint.y <= 0.1f);
		}

		// Token: 0x04000AFC RID: 2812
		private bool _areCrosshairsInitialized;

		// Token: 0x04000AFD RID: 2813
		private ICrosshair _currentCrosshair;

		// Token: 0x04000AFE RID: 2814
		private Crosshair _weaponCrosshair;

		// Token: 0x04000AFF RID: 2815
		private SniperScope _sniperScope;

		// Token: 0x04000B00 RID: 2816
		private AbilityCrosshair _abilityCrosshair;

		// Token: 0x04000B01 RID: 2817
		private AbilityComponent _abilityComponent;

		// Token: 0x04000B02 RID: 2818
		private AbilityManagerMissionLogic _missionLogic;

		// Token: 0x04000B03 RID: 2819
		private CareerAbility _careerAbility;
	}
}
