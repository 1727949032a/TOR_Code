using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.ArtilleryAI;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x02000299 RID: 665
	public class ArtilleryRangedSiegeWeapon : BaseFieldSiegeWeapon
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x000C2E4B File Offset: 0x000C104B
		protected override float ShootingSpeed
		{
			get
			{
				return this.BaseMuzzleVelocity;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x000C2E53 File Offset: 0x000C1053
		public override float ProjectileVelocity
		{
			get
			{
				return this.ShootingSpeed;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x000C2E5C File Offset: 0x000C105C
		protected override Vec3 ShootingDirection
		{
			get
			{
				return base.Projectile.GameEntity.GetGlobalFrame().rotation.f;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x000C2E86 File Offset: 0x000C1086
		protected override float MaximumBallisticError
		{
			get
			{
				return 0.2f;
			}
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000C2E90 File Offset: 0x000C1090
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new FieldSiegeWeaponAI(this);
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x000C2EA8 File Offset: 0x000C10A8
		protected override void OnInit()
		{
			this.CollectEntities();
			base.OnInit();
			base.Projectile.SetVisibleSynched(false, false);
			bool flag = this.MissileStartingPositionEntityForSimulation == null;
			if (flag)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref list);
				WeakGameEntity weakGameEntity = list.FirstOrDefault((WeakGameEntity x) => x.Name == "projectile_leaving_position");
				this.MissileStartingPositionEntityForSimulation = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity);
			}
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				bool flag2 = standingPoint.GameEntity.HasTag(this.WaitStandingPointTag);
				if (flag2)
				{
					this._waitStandingPoint = standingPoint;
					break;
				}
			}
			this.TimeGapBetweenShootActionAndProjectileLeaving = 0f;
			this.TimeGapBetweenShootingEndAndReloadingStart = 0f;
			this.EnemyRangeToStopUsing = 5f;
			base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
			this._barrelInitialLocalFrame = this._barrel.GameEntity.GetFrame();
			Vec3 vec = new Vec3(0f, this.ShootingDirection.AsVec2.Length, this.ShootingDirection.Z, -1f);
			this._verticalOffsetAngle = Vec3.AngleBetweenTwoVectors(vec, Vec3.Forward);
			this._lastCurrentDirection = this.CurrentDirection;
			this.ApplyAimChange();
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x000C3044 File Offset: 0x000C1244
		protected override void OnTick(float dt)
		{
			this.CheckNullReloaderOriginalPoint();
			bool flag = base.Target != null;
			if (flag)
			{
				base.OnTick(dt);
			}
			this.HandleAnimations();
			this.HandleAmmoPickup();
			this.HandleAmmoLoad();
			base.ForceAmmoPointUsage();
			this.HandleWaitingTimer();
			this.UpdateRecoilEffect(dt);
			this.UpdateWheelRotation(dt);
			this.HandleAITeamUsage();
			this.EnsureCrewDetachedFromFormation();
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000C30B4 File Offset: 0x000C12B4
		private void EnsureCrewDetachedFromFormation()
		{
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				bool flag = standingPoint.GameEntity.HasTag(this.WaitStandingPointTag);
				if (!flag)
				{
					bool flag2 = standingPoint.HasUser && standingPoint.UserAgent != null && standingPoint.UserAgent.IsAIControlled;
					if (flag2)
					{
						Agent userAgent = standingPoint.UserAgent;
						bool flag3 = userAgent.Formation != null && !userAgent.IsDetachedFromFormation;
						if (flag3)
						{
							userAgent.Formation.DetachUnit(userAgent, false);
						}
					}
				}
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000C3184 File Offset: 0x000C1384
		private void HandleAITeamUsage()
		{
			Team team = base.Team;
			bool flag = team != null && !team.IsPlayerTeam;
			if (flag)
			{
				bool flag2;
				if (base.UserFormations.Count > 0)
				{
					flag2 = base.UserFormations.All((Formation formation) => formation.Index != 11);
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					Formation formation4 = base.UserFormations[0];
					if (formation4 != null)
					{
						formation4.StopUsingMachine(this, false);
					}
				}
				bool flag4 = base.UserFormations.Count == 0;
				if (flag4)
				{
					Formation formation2 = base.Team.FormationsIncludingSpecialAndEmpty.ToList<Formation>().FirstOrDefault((Formation form) => form.Index == 11);
					formation2.StartUsingMachine(this, false);
				}
			}
			else
			{
				Team team2 = base.Team;
				bool flag5 = team2 != null && team2.IsPlayerTeam;
				if (flag5)
				{
					bool flag6 = base.UserFormations.Count == 0;
					if (flag6)
					{
						Formation formation3 = base.Team.GetFormations().ToList<Formation>().FirstOrDefault((Formation formation) => formation.Arrangement.GetAllUnits().FindAll((IFormationUnit unit) => ((Agent)unit).HasAttribute("ArtilleryCrew")).Count<IFormationUnit>() > 2);
						bool flag7 = formation3 != null;
						if (flag7)
						{
							formation3.StartUsingMachine(this, true);
						}
					}
				}
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000C32DC File Offset: 0x000C14DC
		private void CheckNullReloaderOriginalPoint()
		{
			bool flag = this.ReloaderAgentOriginalPoint == null && this.ReloaderAgent != null;
			if (flag)
			{
				this.ReloaderAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				this.ReloaderAgent = null;
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000C331C File Offset: 0x000C151C
		private void HandleWaitingTimer()
		{
			bool flag = base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
			if (flag)
			{
				bool flag2 = base.PilotAgent != null && base.PilotAgent.IsAIControlled;
				if (flag2)
				{
					ActionIndexCache currentAction = base.PilotAgent.GetCurrentAction(1);
					bool flag3 = currentAction != ArtilleryRangedSiegeWeapon.act_lookout_idle && currentAction != this._shootAnimationActionIndex;
					if (flag3)
					{
						base.PilotAgent.SetActionChannel(1, in ArtilleryRangedSiegeWeapon.act_lookout_idle, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					}
				}
				bool flag4 = this._timer != null && this._timer.Check(Mission.Current.CurrentTime);
				if (flag4)
				{
					this._timer = null;
					base.State = RangedSiegeWeapon.WeaponState.Idle;
				}
			}
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000C33F4 File Offset: 0x000C15F4
		private void HandleAnimations()
		{
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000C33FC File Offset: 0x000C15FC
		private void HandleAmmoLoad()
		{
			bool flag = this.LoadAmmoStandingPoint != null && this.LoadAmmoStandingPoint.HasUser;
			if (flag)
			{
				Agent userAgent = this.LoadAmmoStandingPoint.UserAgent;
				this._lastLoaderAgent = userAgent;
				bool flag2 = userAgent.GetCurrentAction(1) == this._loadAmmoEndAnimationActionIndex;
				if (flag2)
				{
					EquipmentIndex primaryWieldedItemIndex = userAgent.GetPrimaryWieldedItemIndex();
					bool flag3 = primaryWieldedItemIndex != EquipmentIndex.None && userAgent.Equipment[primaryWieldedItemIndex].CurrentUsageItem.WeaponClass == this.OriginalMissileItem.PrimaryWeapon.WeaponClass;
					if (flag3)
					{
						userAgent.RemoveEquippedWeapon(primaryWieldedItemIndex);
						userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
						base.State = RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
					}
					userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					userAgent.TryRemoveAllDetachmentScores();
				}
				else
				{
					bool flag4 = userAgent.GetCurrentAction(1) != this._loadAmmoBeginAnimationActionIndex && !this.LoadAmmoStandingPoint.UserAgent.SetActionChannel(1, in this._loadAmmoBeginAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					if (flag4)
					{
						for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
						{
							bool flag5 = !userAgent.Equipment[equipmentIndex].IsEmpty && userAgent.Equipment[equipmentIndex].CurrentUsageItem.WeaponClass == this.OriginalMissileItem.PrimaryWeapon.WeaponClass;
							if (flag5)
							{
								userAgent.RemoveEquippedWeapon(equipmentIndex);
							}
						}
						userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						userAgent.TryRemoveAllDetachmentScores();
					}
				}
			}
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000C35A8 File Offset: 0x000C17A8
		private void HandleAmmoPickup()
		{
			foreach (StandingPoint standingPoint in base.AmmoPickUpPoints)
			{
				bool flag = standingPoint is StandingPointWithWeaponRequirement;
				if (flag)
				{
					StandingPointWithWeaponRequirement standingPointWithWeaponRequirement = standingPoint as StandingPointWithWeaponRequirement;
					bool hasUser = standingPointWithWeaponRequirement.HasUser;
					if (hasUser)
					{
						Agent userAgent = standingPointWithWeaponRequirement.UserAgent;
						ActionIndexCache currentAction = userAgent.GetCurrentAction(1);
						bool flag2 = !(currentAction == ArtilleryRangedSiegeWeapon.act_pickup_boulder_begin);
						if (flag2)
						{
							bool flag3 = currentAction == ArtilleryRangedSiegeWeapon.act_pickup_boulder_end;
							if (flag3)
							{
								MissionWeapon missionWeapon = new MissionWeapon(base.LoadedMissileItem, null, null, 1);
								userAgent.EquipWeaponToExtraSlotAndWield(ref missionWeapon);
								userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
								bool isAIControlled = userAgent.IsAIControlled;
								if (isAIControlled)
								{
									bool flag4 = !this.LoadAmmoStandingPoint.HasUser && !this.LoadAmmoStandingPoint.IsDeactivated;
									if (flag4)
									{
										userAgent.AIMoveToGameObjectEnable(this.LoadAmmoStandingPoint, this, Agent.AIScriptedFrameFlags.NoAttack);
									}
									else
									{
										bool flag5 = this.ReloaderAgentOriginalPoint != null && !this.ReloaderAgentOriginalPoint.HasUser && !this.ReloaderAgentOriginalPoint.HasAIMovingTo;
										if (flag5)
										{
											userAgent.AIMoveToGameObjectEnable(this.ReloaderAgentOriginalPoint, this, Agent.AIScriptedFrameFlags.NoAttack);
										}
										else
										{
											if (this.ReloaderAgentOriginalPoint != null)
											{
												if (this.ReloaderAgentOriginalPoint.HasUser)
												{
													string text = "OriginalPoint has user '";
													Agent userAgent2 = this.ReloaderAgentOriginalPoint.UserAgent;
													text + ((userAgent2 != null) ? userAgent2.Name : null) + "'";
												}
											}
											Agent reloaderAgent = this.ReloaderAgent;
											bool flag6 = reloaderAgent != null;
											if (flag6)
											{
												Formation formation = reloaderAgent.Formation;
												bool flag7 = formation != null;
												if (flag7)
												{
													formation.AttachUnit(this.ReloaderAgent);
												}
											}
											this.ReloaderAgent = null;
										}
									}
								}
							}
							else
							{
								bool flag8 = !userAgent.SetActionChannel(1, in ArtilleryRangedSiegeWeapon.act_pickup_boulder_begin, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
								if (flag8)
								{
									userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000C3804 File Offset: 0x000C1A04
		protected override void OnRangedSiegeWeaponStateChange()
		{
			base.OnRangedSiegeWeaponStateChange();
			switch (base.State)
			{
			case RangedSiegeWeapon.WeaponState.Idle:
			{
				bool flag = base.PilotAgent != null && base.PilotAgent.GetCurrentAction(1) == ArtilleryRangedSiegeWeapon.act_lookout_idle;
				if (flag)
				{
					base.PilotAgent.SetActionChannel(1, in this._idleAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				}
				break;
			}
			case RangedSiegeWeapon.WeaponState.Shooting:
				this.PlayFireProjectileEffects();
				base.State = RangedSiegeWeapon.WeaponState.WaitingAfterShooting;
				break;
			case RangedSiegeWeapon.WeaponState.WaitingAfterShooting:
				this.DoSlideBack();
				break;
			case RangedSiegeWeapon.WeaponState.LoadingAmmo:
				this.SetActivationWaitingPoint(false);
				break;
			case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
				this.SendLoaderAgentToWaitingPoint();
				this.SetWaitingTimer();
				break;
			}
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x000C38E8 File Offset: 0x000C1AE8
		private void SendLoaderAgentToWaitingPoint()
		{
			bool flag = this._lastLoaderAgent != null && this._waitStandingPoint != null;
			if (flag)
			{
				this.SetActivationWaitingPoint(true);
				this._lastLoaderAgent.AIMoveToGameObjectEnable(this._waitStandingPoint, this, Agent.AIScriptedFrameFlags.NoAttack);
			}
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x000C392C File Offset: 0x000C1B2C
		protected override void ApplyAimChange()
		{
			base.ApplyAimChange();
			MatrixFrame barrelInitialLocalFrame = this._barrelInitialLocalFrame;
			barrelInitialLocalFrame.rotation.RotateAboutSide(-this.CurrentReleaseAngle + this._verticalOffsetAngle);
			this._barrel.GameEntity.SetFrame(ref barrelInitialLocalFrame, true);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000C397C File Offset: 0x000C1B7C
		protected override void ApplyCurrentDirectionToEntity()
		{
			bool flag = this._lastCurrentDirection != this.CurrentDirection;
			if (flag)
			{
				this._isRotating = true;
				bool flag2 = this.CurrentDirection - this._lastCurrentDirection > 0f;
				if (flag2)
				{
					this._rotationDirection = 1;
				}
				else
				{
					bool flag3 = this.CurrentDirection - this._lastCurrentDirection < 0f;
					if (flag3)
					{
						this._rotationDirection = -1;
					}
					else
					{
						this._rotationDirection = 0;
					}
				}
			}
			else
			{
				this._isRotating = false;
				this._rotationDirection = 0;
			}
			base.ApplyCurrentDirectionToEntity();
			this._lastCurrentDirection = this.CurrentDirection;
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000C3A18 File Offset: 0x000C1C18
		private void CollectEntities()
		{
			this._body = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._baseTag)[0];
			this._barrel = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._barrelTag)[0];
			this._wheel_L = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._leftWheelTag)[0];
			this._wheel_R = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._rightWheelTag)[0];
			this.RotationObject = this._body;
			this.CollectGears();
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000C3AB0 File Offset: 0x000C1CB0
		private void CollectGears()
		{
			this._gearsLeft.Clear();
			this._gearsRight.Clear();
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._leftGearTag);
			List<SynchedMissionObject> list2 = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this._rightGearTag);
			this._gearsLeft.AddRange(list);
			this._gearsRight.AddRange(list2);
			this._isDwarfCannon = this._gearsLeft.Count > 0 || this._gearsRight.Count > 0;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000C3B3C File Offset: 0x000C1D3C
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			bool flag = usableGameObject.GameEntity.HasTag("ammoload");
			TextObject textObject;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_artillery_reload", "{KEY} Reload", false);
			}
			else
			{
				bool flag2 = usableGameObject.GameEntity.HasTag(this.AmmoPickUpTag);
				if (flag2)
				{
					textObject = TORTextHelper.GetTextObject("tor_artillery_pick_up", "{KEY} Pick Up", false);
				}
				else
				{
					textObject = TORTextHelper.GetTextObject("tor_artillery_use", "{KEY} Use", false);
				}
			}
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000C3BE0 File Offset: 0x000C1DE0
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject(this.DisplayName, null);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000C3BFE File Offset: 0x000C1DFE
		public override SiegeEngineType GetSiegeEngineType()
		{
			return (this.Side != BattleSideEnum.Attacker) ? DefaultSiegeEngineTypes.Catapult : DefaultSiegeEngineTypes.Onager;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x000C3C18 File Offset: 0x000C1E18
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.IsFlammable | TargetFlags.IsSiegeEngine | TargetFlags.IsAttacker;
			bool flag = base.IsDestroyed || this.IsDeactivated;
			if (flag)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			bool flag2 = this.Side == BattleSideEnum.Attacker && DebugSiegeBehavior.DebugDefendState == DebugSiegeBehavior.DebugStateDefender.DebugDefendersToMangonels;
			if (flag2)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			bool flag3 = this.Side == BattleSideEnum.Defender && DebugSiegeBehavior.DebugAttackState == DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToMangonels;
			if (flag3)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			return targetFlags;
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x000C3C89 File Offset: 0x000C1E89
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 40f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]) * base.GetHitPointMultiplierOfWeapon();
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000C3CAC File Offset: 0x000C1EAC
		public override float ProcessTargetValue(float baseValue, TargetFlags flags)
		{
			bool flag = flags.HasAnyFlag(TargetFlags.NotAThreat);
			float num;
			if (flag)
			{
				num = -1000f;
			}
			else
			{
				bool flag2 = flags.HasAnyFlag(TargetFlags.IsSiegeEngine);
				if (flag2)
				{
					baseValue *= 0.2f;
				}
				bool flag3 = flags.HasAnyFlag(TargetFlags.IsStructure);
				if (flag3)
				{
					baseValue *= 0.05f;
				}
				bool flag4 = flags.HasAnyFlag(TargetFlags.DebugThreat);
				if (flag4)
				{
					baseValue *= 10000f;
				}
				num = baseValue;
			}
			return num;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x000C3D1C File Offset: 0x000C1F1C
		protected override void GetSoundEventIndices()
		{
			this.MoveSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/mangonel/move");
			this._fireSoundIndex = SoundEvent.GetEventIdFromString(this.FireSoundID);
			this._fireSoundIndex2 = SoundEvent.GetEventIdFromString(this.FireSoundID2);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x000C3D51 File Offset: 0x000C1F51
		protected override void SetActivationLoadAmmoPoint(bool activate)
		{
			this.LoadAmmoStandingPoint.SetIsDeactivatedSynched(!activate);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000C3D64 File Offset: 0x000C1F64
		private void SetActivationWaitingPoint(bool activate)
		{
			this._waitStandingPoint.SetIsDeactivatedSynched(!activate);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x000C3D78 File Offset: 0x000C1F78
		private void SetWaitingTimer()
		{
			float num = 5f;
			bool flag = Campaign.Current != null;
			if (flag)
			{
				TORSiegeEngineCalculationModel siegeEngineCalculationModel = Campaign.Current.Models.GetSiegeEngineCalculationModel();
				num = siegeEngineCalculationModel.CalculateCannonReloadSpeed(siegeEngineCalculationModel.BaseCannonReloadSpeed, base.PilotAgent, this._lastLoaderAgent);
			}
			this._timer = new Timer(Mission.Current.CurrentTime, num, false);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x000C3DDC File Offset: 0x000C1FDC
		protected override void RegisterAnimationParameters()
		{
			this.SkeletonOwnerObjects = new SynchedMissionObject[0];
			this.Skeletons = new Skeleton[0];
			this._idleAnimationActionIndex = ActionIndexCache.Create(this.IdleActionName);
			this._shootAnimationActionIndex = ActionIndexCache.Create(this.ShootActionName);
			this._reload1AnimationActionIndex = ActionIndexCache.Create(this.Reload1ActionName);
			this._reload2AnimationActionIndex = ActionIndexCache.Create(this.Reload2ActionName);
			this._rotateLeftAnimationActionIndex = ActionIndexCache.Create(this.RotateLeftActionName);
			this._rotateRightAnimationActionIndex = ActionIndexCache.Create(this.RotateRightActionName);
			this._loadAmmoBeginAnimationActionIndex = ActionIndexCache.Create(this.LoadAmmoBeginActionName);
			this._loadAmmoEndAnimationActionIndex = ActionIndexCache.Create(this.LoadAmmoEndActionName);
			this._reload2IdleActionIndex = ActionIndexCache.Create(this.Reload2IdleActionName);
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x000C3E9C File Offset: 0x000C209C
		private void PlayFireProjectileEffects()
		{
			MatrixFrame globalFrame = this.MissileStartingPositionEntityForSimulation.GetGlobalFrame();
			Mission.Current.AddParticleSystemBurstByName("psys_cannon_shot_1", globalFrame, false);
			bool flag = this._fireSound == null || !this._fireSound.IsValid;
			if (flag)
			{
				bool flag2 = MBRandom.RandomFloat > 0.5f;
				if (flag2)
				{
					this._fireSound = SoundEvent.CreateEvent(this._fireSoundIndex, base.Scene);
				}
				else
				{
					this._fireSound = SoundEvent.CreateEvent(this._fireSoundIndex2, base.Scene);
				}
				this._fireSound.PlayInPosition(base.GameEntity.GlobalPosition);
			}
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x000C3F48 File Offset: 0x000C2148
		private void DoSlideBack()
		{
			MatrixFrame frame = this._body.GameEntity.GetFrame();
			this._currentSlideBackFrameOrig = frame;
			this._currentSlideBackFrame = frame.Advance(0.6f);
			this._lastRecoilTimeStart = Mission.Current.CurrentTime;
			this._currentRecoilTimer = 0f;
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x000C3FA0 File Offset: 0x000C21A0
		private void UpdateRecoilEffect(float dt)
		{
			bool flag = base.State != RangedSiegeWeapon.WeaponState.WaitingAfterShooting;
			if (!flag)
			{
				this._currentRecoilTimer += dt;
				bool flag2 = this._currentRecoilTimer > this.RecoilDuration + this.Recoil2Duration;
				if (flag2)
				{
					base.State = RangedSiegeWeapon.WeaponState.LoadingAmmo;
					bool flag3 = this._fireSound != null;
					if (flag3)
					{
						this._fireSound.Stop();
						this._fireSound.Release();
						this._fireSound = null;
					}
				}
				else
				{
					bool flag4 = this._currentRecoilTimer < this.RecoilDuration;
					if (flag4)
					{
						MatrixFrame matrixFrame = this._body.GameEntity.GetFrame();
						float num = this._currentRecoilTimer / this.RecoilDuration;
						matrixFrame = MatrixFrame.Lerp(in this._currentSlideBackFrameOrig, in this._currentSlideBackFrame, num);
						bool flag5 = num < 0.5f;
						if (flag5)
						{
							matrixFrame.origin.z = MBMath.Lerp(matrixFrame.origin.z, matrixFrame.origin.z + 0.2f, num * 2f, 1E-05f);
						}
						else
						{
							matrixFrame.origin.z = MBMath.Lerp(matrixFrame.origin.z, matrixFrame.origin.z + 0.2f, 1f - num, 1E-05f);
						}
						this._body.GameEntity.SetFrame(ref matrixFrame, true);
						this.DoWheelRotation(dt, 1f, -1f, 5f);
					}
					else
					{
						bool flag6 = this._currentRecoilTimer < this.Recoil2Duration;
						if (flag6)
						{
							MatrixFrame matrixFrame2 = this._body.GameEntity.GetFrame();
							float num2 = (this._currentRecoilTimer - this.RecoilDuration) / this.Recoil2Duration;
							matrixFrame2 = MatrixFrame.Lerp(in this._currentSlideBackFrame, in this._currentSlideBackFrameOrig, num2);
							this._body.GameEntity.SetFrame(ref matrixFrame2, true);
							this.DoWheelRotation(dt, -1f, 1f, 1f);
						}
					}
				}
			}
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000C41C0 File Offset: 0x000C23C0
		private void DoWheelRotation(float dt, float leftwheeldirection, float rightwheeldirection, float speed = 1f)
		{
			MatrixFrame frame = this._wheel_L.GameEntity.GetFrame();
			frame.rotation.RotateAboutSide(leftwheeldirection * dt * speed);
			this._wheel_L.GameEntity.SetFrame(ref frame, true);
			MatrixFrame frame2 = this._wheel_R.GameEntity.GetFrame();
			frame2.rotation.RotateAboutSide(rightwheeldirection * dt * speed);
			this._wheel_R.GameEntity.SetFrame(ref frame2, true);
			bool isDwarfCannon = this._isDwarfCannon;
			if (isDwarfCannon)
			{
				this.DoGearRotation(dt, leftwheeldirection, rightwheeldirection, speed);
			}
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x000C4264 File Offset: 0x000C2464
		private void DoGearRotation(float dt, float leftDirection, float rightDirection, float speed = 1f)
		{
			float num = 2f;
			foreach (SynchedMissionObject synchedMissionObject in this._gearsLeft)
			{
				MatrixFrame frame = synchedMissionObject.GameEntity.GetFrame();
				frame.rotation.RotateAboutSide(leftDirection * dt * speed * num);
				synchedMissionObject.GameEntity.SetFrame(ref frame, true);
			}
			foreach (SynchedMissionObject synchedMissionObject2 in this._gearsRight)
			{
				MatrixFrame frame2 = synchedMissionObject2.GameEntity.GetFrame();
				frame2.rotation.RotateAboutSide(rightDirection * dt * speed * num);
				synchedMissionObject2.GameEntity.SetFrame(ref frame2, true);
			}
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x000C4370 File Offset: 0x000C2570
		private void UpdateWheelRotation(float dt)
		{
			bool flag = !this.CanRotate();
			if (flag)
			{
				this._isRotating = false;
			}
			bool isRotating = this._isRotating;
			if (isRotating)
			{
				this.DoWheelRotation(dt, (float)this._rotationDirection, (float)this._rotationDirection, 1f);
			}
		}

		// Token: 0x04000BD7 RID: 3031
		private ActionIndexCache _idleAnimationActionIndex;

		// Token: 0x04000BD8 RID: 3032
		private ActionIndexCache _shootAnimationActionIndex;

		// Token: 0x04000BD9 RID: 3033
		private ActionIndexCache _reload1AnimationActionIndex;

		// Token: 0x04000BDA RID: 3034
		private ActionIndexCache _reload2AnimationActionIndex;

		// Token: 0x04000BDB RID: 3035
		private ActionIndexCache _rotateLeftAnimationActionIndex;

		// Token: 0x04000BDC RID: 3036
		private ActionIndexCache _rotateRightAnimationActionIndex;

		// Token: 0x04000BDD RID: 3037
		private ActionIndexCache _loadAmmoBeginAnimationActionIndex;

		// Token: 0x04000BDE RID: 3038
		private ActionIndexCache _loadAmmoEndAnimationActionIndex;

		// Token: 0x04000BDF RID: 3039
		private ActionIndexCache _reload2IdleActionIndex;

		// Token: 0x04000BE0 RID: 3040
		private static readonly ActionIndexCache act_pickup_boulder_begin = ActionIndexCache.Create("act_pickup_boulder_begin");

		// Token: 0x04000BE1 RID: 3041
		private static readonly ActionIndexCache act_pickup_boulder_end = ActionIndexCache.Create("act_pickup_boulder_end");

		// Token: 0x04000BE2 RID: 3042
		private static readonly ActionIndexCache act_lookout_idle = ActionIndexCache.Create("act_usage_trebuchet_idle");

		// Token: 0x04000BE3 RID: 3043
		public string IdleActionName;

		// Token: 0x04000BE4 RID: 3044
		public string ShootActionName;

		// Token: 0x04000BE5 RID: 3045
		public string Reload1ActionName;

		// Token: 0x04000BE6 RID: 3046
		public string Reload2ActionName;

		// Token: 0x04000BE7 RID: 3047
		public string RotateLeftActionName;

		// Token: 0x04000BE8 RID: 3048
		public string RotateRightActionName;

		// Token: 0x04000BE9 RID: 3049
		public string LoadAmmoBeginActionName;

		// Token: 0x04000BEA RID: 3050
		public string LoadAmmoEndActionName;

		// Token: 0x04000BEB RID: 3051
		public string Reload2IdleActionName;

		// Token: 0x04000BEC RID: 3052
		private readonly string _barrelTag = "Barrel";

		// Token: 0x04000BED RID: 3053
		private readonly string _baseTag = "Battery_Base";

		// Token: 0x04000BEE RID: 3054
		private readonly string _leftWheelTag = "Wheel_L";

		// Token: 0x04000BEF RID: 3055
		private readonly string _rightWheelTag = "Wheel_R";

		// Token: 0x04000BF0 RID: 3056
		public string FireSoundID = "mortar_shot_1";

		// Token: 0x04000BF1 RID: 3057
		public string FireSoundID2 = "mortar_shot_2";

		// Token: 0x04000BF2 RID: 3058
		public float RecoilDuration = 0.1f;

		// Token: 0x04000BF3 RID: 3059
		public float Recoil2Duration = 0.8f;

		// Token: 0x04000BF4 RID: 3060
		public string DisplayName = "Artillery";

		// Token: 0x04000BF5 RID: 3061
		public float BaseMuzzleVelocity = 40f;

		// Token: 0x04000BF6 RID: 3062
		private int _fireSoundIndex;

		// Token: 0x04000BF7 RID: 3063
		private int _fireSoundIndex2;

		// Token: 0x04000BF8 RID: 3064
		private SynchedMissionObject _body;

		// Token: 0x04000BF9 RID: 3065
		private SynchedMissionObject _barrel;

		// Token: 0x04000BFA RID: 3066
		private SynchedMissionObject _wheel_R;

		// Token: 0x04000BFB RID: 3067
		private SynchedMissionObject _wheel_L;

		// Token: 0x04000BFC RID: 3068
		private readonly string _leftGearTag = "Gear_L";

		// Token: 0x04000BFD RID: 3069
		private readonly string _rightGearTag = "Gear_R";

		// Token: 0x04000BFE RID: 3070
		private List<SynchedMissionObject> _gearsLeft = new List<SynchedMissionObject>();

		// Token: 0x04000BFF RID: 3071
		private List<SynchedMissionObject> _gearsRight = new List<SynchedMissionObject>();

		// Token: 0x04000C00 RID: 3072
		private bool _isDwarfCannon = false;

		// Token: 0x04000C01 RID: 3073
		private float _verticalOffsetAngle;

		// Token: 0x04000C02 RID: 3074
		private MatrixFrame _barrelInitialLocalFrame;

		// Token: 0x04000C03 RID: 3075
		private Agent _lastLoaderAgent;

		// Token: 0x04000C04 RID: 3076
		private StandingPoint _waitStandingPoint;

		// Token: 0x04000C05 RID: 3077
		private Timer _timer;

		// Token: 0x04000C06 RID: 3078
		private SoundEvent _fireSound;

		// Token: 0x04000C07 RID: 3079
		private MatrixFrame _currentSlideBackFrameOrig;

		// Token: 0x04000C08 RID: 3080
		private MatrixFrame _currentSlideBackFrame;

		// Token: 0x04000C09 RID: 3081
		private float _lastRecoilTimeStart;

		// Token: 0x04000C0A RID: 3082
		private float _currentRecoilTimer;

		// Token: 0x04000C0B RID: 3083
		private bool _isRotating;

		// Token: 0x04000C0C RID: 3084
		private int _rotationDirection = 0;

		// Token: 0x04000C0D RID: 3085
		private float _lastCurrentDirection;
	}
}
