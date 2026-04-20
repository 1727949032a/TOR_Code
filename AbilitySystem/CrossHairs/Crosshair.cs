using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;
using TaleWorlds.ScreenSystem;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.CrossHairs
{
	// Token: 0x02000324 RID: 804
	public class Crosshair : ICrosshair
	{
		// Token: 0x06001A73 RID: 6771 RVA: 0x000DC7CC File Offset: 0x000DA9CC
		public void InitializeCrosshair()
		{
			this._mission = Mission.Current;
			this._missionScreen = ScreenManager.TopScreen as MissionScreen;
			CombatLogManager.OnGenerateCombatLog += this.OnCombatLogGenerated;
			this._crosshairVM = new CrosshairVM();
			this._weaponLayer = new GauntletLayer("GauntletLayer", 1, false);
			this._weaponMovie = this._weaponLayer.LoadMovie("Crosshair", this._crosshairVM);
			bool flag = this._mission.Mode != MissionMode.Conversation && this._mission.Mode != MissionMode.CutScene;
			if (flag)
			{
				this._missionScreen.AddLayer(this._weaponLayer);
			}
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x000DC87C File Offset: 0x000DAA7C
		public void DisableTargetGadgetOpacities()
		{
			for (int i = 0; i < this._targetGadgetOpacities.Length; i++)
			{
				this._targetGadgetOpacities[i] = 0.0;
			}
			this._crosshairVM.SetArrowProperties(this._targetGadgetOpacities[0], this._targetGadgetOpacities[1], this._targetGadgetOpacities[2], this._targetGadgetOpacities[3]);
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x000DC8E0 File Offset: 0x000DAAE0
		public void FinalizeCrosshair()
		{
			CombatLogManager.OnGenerateCombatLog -= this.OnCombatLogGenerated;
			bool flag = this._mission.Mode != MissionMode.Conversation && this._mission.Mode != MissionMode.CutScene;
			if (flag)
			{
				this._missionScreen.RemoveLayer(this._weaponLayer);
			}
			this._mission = null;
			this._missionScreen = null;
			this._crosshairVM = null;
			this._weaponLayer.ReleaseMovie(this._weaponMovie);
			this._weaponMovie = null;
			this._weaponLayer = null;
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x000DC970 File Offset: 0x000DAB70
		public void Tick()
		{
			bool flag = true;
			bool flag2 = false;
			for (int i = 0; i < this._targetGadgetOpacities.Length; i++)
			{
				this._targetGadgetOpacities[i] = 0.0;
			}
			this._crosshairVM.CrosshairType = BannerlordConfig.CrosshairType;
			Agent mainAgent = Mission.Current.MainAgent;
			bool flag3 = mainAgent == null;
			if (!flag3)
			{
				WeaponInfo wieldedWeaponInfo = mainAgent.GetWieldedWeaponInfo(Agent.HandIndex.MainHand);
				this._crosshairVM.IsVisible = wieldedWeaponInfo.IsValid && wieldedWeaponInfo.IsRangedWeapon;
				double num = (double)(this._missionScreen.CameraViewAngle * 0.017453292f);
				double num2 = 2.0 * Math.Tan((double)(mainAgent.CurrentAimingError + mainAgent.CurrentAimingTurbulance) * (0.5 / Math.Tan(num * 0.5)));
				this._crosshairVM.SetProperties(num2, (double)(1f + (this._missionScreen.CombatCamera.HorizontalFov - 1.5707964f) / 1.5707964f));
				float num3 = MBMath.WrapAngle(mainAgent.LookDirection.AsVec2.RotationInRadians - mainAgent.GetMovementDirection().RotationInRadians);
				bool flag4 = wieldedWeaponInfo.IsValid && wieldedWeaponInfo.IsRangedWeapon && BannerlordConfig.DisplayTargetingReticule;
				if (flag4)
				{
					Agent.ActionCodeType currentActionType = mainAgent.GetCurrentActionType(1);
					MissionWeapon wieldedWeapon = mainAgent.WieldedWeapon;
					bool flag5 = (wieldedWeapon.ReloadPhaseCount > 1 || mainAgent.WieldedWeapon.CurrentUsageItem.IsGunPowderWeapon()) && wieldedWeapon.IsReloading && currentActionType == Agent.ActionCodeType.Reload;
					if (flag5)
					{
						StackArray.StackArray10FloatFloatTuple stackArray10FloatFloatTuple = default(StackArray.StackArray10FloatFloatTuple);
						ActionIndexCache itemUsageReloadActionCode = MBItem.GetItemUsageReloadActionCode(wieldedWeapon.CurrentUsageItem.ItemUsage, 9, mainAgent.HasMount, -1, mainAgent.GetIsLeftStance(), mainAgent.IsLookDirectionLow);
						this.FillReloadDurationsFromActions(ref stackArray10FloatFloatTuple, (int)wieldedWeapon.ReloadPhaseCount, mainAgent, itemUsageReloadActionCode);
						float num4 = mainAgent.GetCurrentActionProgress(1);
						ActionIndexCache actionIndexCache = mainAgent.GetCurrentAction(1);
						bool flag6 = actionIndexCache.Index != -1;
						if (flag6)
						{
							float num5 = 1f;
							MBActionSet actionSet = mainAgent.ActionSet;
							actionIndexCache = mainAgent.GetCurrentAction(1);
							float num6 = num5 - MBActionSet.GetActionBlendOutStartProgress(actionSet, in actionIndexCache);
							num4 += num6;
						}
						float animationParameter = MBAnimation.GetAnimationParameter2(mainAgent.AgentVisuals.GetSkeleton().GetAnimationAtChannel(1));
						bool flag7 = num4 > animationParameter;
						float num7 = (flag7 ? 1f : (num4 / animationParameter));
						short reloadPhase = wieldedWeapon.ReloadPhase;
						for (int j = 0; j < (int)reloadPhase; j++)
						{
							stackArray10FloatFloatTuple[j] = new ValueTuple<float, float>(1f, stackArray10FloatFloatTuple[j].Item2);
						}
						bool flag8 = !flag7;
						if (flag8)
						{
							stackArray10FloatFloatTuple[(int)reloadPhase] = new ValueTuple<float, float>(num7, stackArray10FloatFloatTuple[(int)reloadPhase].Item2);
							this._crosshairVM.SetReloadProperties(in stackArray10FloatFloatTuple, (int)wieldedWeapon.ReloadPhaseCount);
						}
						flag = false;
					}
					bool flag9 = currentActionType == Agent.ActionCodeType.ReadyRanged;
					if (flag9)
					{
						Vec2 bodyRotationConstraint = mainAgent.GetBodyRotationConstraint(1);
						flag2 = Mission.Current.MainAgent.MountAgent != null && !MBMath.IsBetween(num3, bodyRotationConstraint.x, bodyRotationConstraint.y) && (bodyRotationConstraint.x < -0.1f || bodyRotationConstraint.y > 0.1f);
					}
				}
				else
				{
					bool flag10 = (wieldedWeaponInfo.IsValid && wieldedWeaponInfo.IsMeleeWeapon) || !wieldedWeaponInfo.IsValid;
					if (flag10)
					{
						Agent.ActionCodeType currentActionType2 = mainAgent.GetCurrentActionType(1);
						Agent.UsageDirection currentActionDirection = mainAgent.GetCurrentActionDirection(1);
						bool flag11 = BannerlordConfig.DisplayAttackDirection && (currentActionType2 == Agent.ActionCodeType.ReadyMelee || currentActionDirection != Agent.UsageDirection.None);
						if (flag11)
						{
							bool flag12 = currentActionType2 == Agent.ActionCodeType.ReadyMelee;
							if (flag12)
							{
								switch (mainAgent.AttackDirection)
								{
								case Agent.UsageDirection.AttackUp:
									this._targetGadgetOpacities[0] = 0.7;
									break;
								case Agent.UsageDirection.AttackDown:
									this._targetGadgetOpacities[2] = 0.7;
									break;
								case Agent.UsageDirection.AttackLeft:
									this._targetGadgetOpacities[3] = 0.7;
									break;
								case Agent.UsageDirection.AttackRight:
									this._targetGadgetOpacities[1] = 0.7;
									break;
								}
							}
							else
							{
								flag2 = true;
								switch (currentActionDirection)
								{
								case Agent.UsageDirection.AttackEnd:
									this._targetGadgetOpacities[0] = 0.7;
									break;
								case Agent.UsageDirection.DefendDown:
									this._targetGadgetOpacities[2] = 0.7;
									break;
								case Agent.UsageDirection.DefendLeft:
									this._targetGadgetOpacities[3] = 0.7;
									break;
								case Agent.UsageDirection.DefendRight:
									this._targetGadgetOpacities[1] = 0.7;
									break;
								}
							}
						}
						else
						{
							bool displayAttackDirection = BannerlordConfig.DisplayAttackDirection;
							if (displayAttackDirection)
							{
								Agent.UsageDirection usageDirection = mainAgent.PlayerAttackDirection();
								bool flag13 = usageDirection >= Agent.UsageDirection.AttackUp && usageDirection < Agent.UsageDirection.AttackEnd;
								if (flag13)
								{
									bool flag14 = usageDirection == Agent.UsageDirection.AttackUp;
									if (flag14)
									{
										this._targetGadgetOpacities[0] = 0.7;
									}
									else
									{
										bool flag15 = usageDirection == Agent.UsageDirection.AttackRight;
										if (flag15)
										{
											this._targetGadgetOpacities[1] = 0.7;
										}
										else
										{
											bool flag16 = usageDirection == Agent.UsageDirection.AttackDown;
											if (flag16)
											{
												this._targetGadgetOpacities[2] = 0.7;
											}
											else
											{
												bool flag17 = usageDirection == Agent.UsageDirection.AttackLeft;
												if (flag17)
												{
													this._targetGadgetOpacities[3] = 0.7;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				bool flag18 = flag;
				if (flag18)
				{
					StackArray.StackArray10FloatFloatTuple stackArray10FloatFloatTuple2 = default(StackArray.StackArray10FloatFloatTuple);
					this._crosshairVM.SetReloadProperties(in stackArray10FloatFloatTuple2, 0);
				}
				this._crosshairVM.SetArrowProperties(this._targetGadgetOpacities[0], this._targetGadgetOpacities[1], this._targetGadgetOpacities[2], this._targetGadgetOpacities[3]);
				this._crosshairVM.IsTargetInvalid = flag2;
			}
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x000DCF38 File Offset: 0x000DB138
		public void Show()
		{
			this._crosshairVM.IsVisible = true;
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x000DCF48 File Offset: 0x000DB148
		public void Hide()
		{
			this._crosshairVM.IsVisible = false;
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x000DCF58 File Offset: 0x000DB158
		private void FillReloadDurationsFromActions(ref StackArray.StackArray10FloatFloatTuple reloadPhases, int reloadPhaseCount, Agent mainAgent, ActionIndexCache reloadAction)
		{
			float num = 0f;
			for (int i = 0; i < reloadPhaseCount; i++)
			{
				bool flag = reloadAction != ActionIndexCache.act_none;
				if (flag)
				{
					float num2 = MBAnimation.GetAnimationParameter2(MBActionSet.GetAnimationIndexOfAction(mainAgent.ActionSet, in reloadAction)) * MBActionSet.GetActionAnimationDuration(mainAgent.ActionSet, in reloadAction);
					reloadPhases[i] = new ValueTuple<float, float>(reloadPhases[i].Item1, num2);
					bool flag2 = num2 > num;
					if (flag2)
					{
						num = num2;
					}
					reloadAction = MBActionSet.GetActionAnimationContinueToAction(mainAgent.ActionSet, in reloadAction);
				}
			}
			bool flag3 = num > 1E-05f;
			if (flag3)
			{
				for (int j = 0; j < reloadPhaseCount; j++)
				{
					reloadPhases[j] = new ValueTuple<float, float>(reloadPhases[j].Item1, reloadPhases[j].Item2 / num);
				}
			}
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x000DD03C File Offset: 0x000DB23C
		private void OnCombatLogGenerated(CombatLogData logData)
		{
			bool isAttackerAgentMine = logData.IsAttackerAgentMine;
			bool flag = !logData.IsVictimAgentSameAsAttackerAgent && !logData.IsFriendlyFire;
			bool flag2 = logData.IsAttackerAgentHuman && logData.BodyPartHit == BoneBodyPartType.Head;
			bool flag3 = isAttackerAgentMine && flag && logData.TotalDamage > 0;
			if (flag3)
			{
				this._crosshairVM.ShowHitMarker(logData.IsFatalDamage, flag2);
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x000DD0A6 File Offset: 0x000DB2A6
		public bool IsVisible
		{
			get
			{
				return this._crosshairVM.IsVisible;
			}
		}

		// Token: 0x04000E3E RID: 3646
		private const float _viewAngleConst = 0.017453292f;

		// Token: 0x04000E3F RID: 3647
		private const float _crosshairAngleConstant = 1.5707964f;

		// Token: 0x04000E40 RID: 3648
		private double[] _targetGadgetOpacities = new double[4];

		// Token: 0x04000E41 RID: 3649
		private GauntletMovieIdentifier _weaponMovie;

		// Token: 0x04000E42 RID: 3650
		private GauntletLayer _weaponLayer;

		// Token: 0x04000E43 RID: 3651
		private CrosshairVM _crosshairVM;

		// Token: 0x04000E44 RID: 3652
		private Mission _mission;

		// Token: 0x04000E45 RID: 3653
		private MissionScreen _missionScreen;
	}
}
