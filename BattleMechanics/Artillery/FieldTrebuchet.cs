using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.ArtilleryAI;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x020002A0 RID: 672
	public class FieldTrebuchet : BaseFieldSiegeWeapon
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001654 RID: 5716 RVA: 0x000C4BC7 File Offset: 0x000C2DC7
		public override float DirectionRestriction
		{
			get
			{
				return 1.3962635f;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x000C4BCE File Offset: 0x000C2DCE
		public override float ProjectileVelocity
		{
			get
			{
				return this.ShootingSpeed;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x000C4BD6 File Offset: 0x000C2DD6
		protected override float MaximumBallisticError
		{
			get
			{
				return 0.1f;
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x000C4BE0 File Offset: 0x000C2DE0
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			bool flag = usableGameObject.GameEntity.HasTag(this.AmmoPickUpTag);
			TextObject textObject;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_artillery_pick_up", "{KEY} Pick Up", false);
			}
			else
			{
				bool flag2 = usableGameObject.GameEntity.HasTag("reload");
				if (flag2)
				{
					textObject = TORTextHelper.GetTextObject((base.PilotStandingPoint == usableGameObject) ? "tor_artillery_use" : "tor_artillery_rearm", (base.PilotStandingPoint == usableGameObject) ? "{KEY} Use" : "{KEY} Rearm", false);
				}
				else
				{
					bool flag3 = usableGameObject.GameEntity.HasTag("rotate");
					if (flag3)
					{
						textObject = TORTextHelper.GetTextObject("tor_artillery_rotate", "{KEY} Rotate", false);
					}
					else
					{
						bool flag4 = usableGameObject.GameEntity.HasTag("ammoload");
						if (flag4)
						{
							textObject = TORTextHelper.GetTextObject("tor_artillery_load_ammo", "{KEY} Load Ammo", false);
						}
						else
						{
							textObject = TextObject.GetEmpty();
						}
					}
				}
			}
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000C4CF8 File Offset: 0x000C2EF8
		protected override void RegisterAnimationParameters()
		{
			this.SkeletonOwnerObjects = new SynchedMissionObject[3];
			this.Skeletons = new Skeleton[3];
			this.SkeletonNames = new string[3];
			this.FireAnimations = new string[3];
			this.FireAnimationIndices = new int[3];
			this.SetUpAnimations = new string[3];
			this.SetUpAnimationIndices = new int[3];
			this.SkeletonOwnerObjects[0] = this._body;
			this.Skeletons[0] = this._body.GameEntity.Skeleton;
			this.SkeletonNames[0] = "trebuchet_a_skeleton";
			this.FireAnimations[0] = this.BodyFireAnimation;
			this.FireAnimationIndices[0] = MBAnimation.GetAnimationIndexWithName(this.BodyFireAnimation);
			this.SetUpAnimations[0] = this.BodySetUpAnimation;
			this.SetUpAnimationIndices[0] = MBAnimation.GetAnimationIndexWithName(this.BodySetUpAnimation);
			this.SkeletonOwnerObjects[1] = this._sling;
			this.Skeletons[1] = this._sling.GameEntity.Skeleton;
			this.SkeletonNames[1] = "trebuchet_a_sling_skeleton";
			this.FireAnimations[1] = this.SlingFireAnimation;
			this.FireAnimationIndices[1] = MBAnimation.GetAnimationIndexWithName(this.SlingFireAnimation);
			this.SetUpAnimations[1] = this.SlingSetUpAnimation;
			this.SetUpAnimationIndices[1] = MBAnimation.GetAnimationIndexWithName(this.SlingSetUpAnimation);
			this.SkeletonOwnerObjects[2] = this._rope;
			this.Skeletons[2] = this._rope.GameEntity.Skeleton;
			this.SkeletonNames[2] = "trebuchet_a_rope_skeleton";
			this.FireAnimations[2] = this.RopeFireAnimation;
			this.FireAnimationIndices[2] = MBAnimation.GetAnimationIndexWithName(this.RopeFireAnimation);
			this.SetUpAnimations[2] = this.RopeSetUpAnimation;
			this.SetUpAnimationIndices[2] = MBAnimation.GetAnimationIndexWithName(this.RopeSetUpAnimation);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x000C4EC4 File Offset: 0x000C30C4
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.Trebuchet;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x000C4EDB File Offset: 0x000C30DB
		protected override void GetSoundEventIndices()
		{
			this.MoveSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/trebuchet/move");
			this.ReloadSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/trebuchet/reload");
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x000C4EFE File Offset: 0x000C30FE
		protected override float ShootingSpeed
		{
			get
			{
				return this.ProjectileSpeed;
			}
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x000C4F08 File Offset: 0x000C3108
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new FieldSiegeWeaponAI(this);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x000C4F20 File Offset: 0x000C3120
		protected override void OnInit()
		{
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("body");
			this._body = list[0];
			list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("sling");
			this._sling = list[0];
			list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("rope");
			this._rope = list[0];
			List<WeakGameEntity> list2 = base.GameEntity.CollectChildrenEntitiesWithTag("vertical_adjuster");
			this._verticalAdjuster = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(list2[0]);
			this._verticalAdjusterSkeleton = this._verticalAdjuster.Skeleton;
			this._verticalAdjusterSkeleton.SetAnimationAtChannel(this.VerticalAdjusterAnimation, 0, 1f, -1f, 0f);
			this._verticalAdjusterStartingLocalFrame = this._verticalAdjuster.GetFrame();
			this._verticalAdjusterStartingLocalFrame = this._body.GameEntity.GetBoneEntitialFrameWithIndex(0).TransformToLocal(in this._verticalAdjusterStartingLocalFrame);
			list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("rotate_entity");
			this.RotationObject = list[0];
			base.OnInit();
			this.TimeGapBetweenShootActionAndProjectileLeaving = this.TimeGapBetweenShootActionAndProjectileLeaving;
			this.TimeGapBetweenShootingEndAndReloadingStart = 0f;
			this._ammoLoadPoints = new List<StandingPointWithWeaponRequirement>();
			bool flag = base.StandingPoints != null;
			if (flag)
			{
				for (int i = 0; i < base.StandingPoints.Count; i++)
				{
					bool flag2 = base.StandingPoints[i].GameEntity.HasTag("ammoload");
					if (flag2)
					{
						this._ammoLoadPoints.Add(base.StandingPoints[i] as StandingPointWithWeaponRequirement);
					}
				}
				MatrixFrame globalFrame = this._body.GameEntity.GetGlobalFrame();
				this._standingPointLocalIKFrames = new MatrixFrame[base.StandingPoints.Count];
				for (int j = 0; j < base.StandingPoints.Count; j++)
				{
					this._standingPointLocalIKFrames[j] = base.StandingPoints[j].GameEntity.GetGlobalFrame().TransformToLocal(in globalFrame);
					base.StandingPoints[j].AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
				}
			}
			this.ApplyAimChange();
			bool flag3 = !GameNetwork.IsClientOrReplay;
			if (flag3)
			{
				this.SetActivationLoadAmmoPoint(false);
				this.EnemyRangeToStopUsing = 11f;
				this.MachinePositionOffsetToStopUsingLocal = new Vec2(-2.05f, -1.9f);
				this._sling.SetAnimationAtChannelSynched((base.State == RangedSiegeWeapon.WeaponState.Idle) ? this.IdleWithAmmoAnimation : this.IdleEmptyAnimation, 0, 1f);
			}
			this._missileBoneIndex = Skeleton.GetBoneIndexFromName(this._sling.GameEntity.Skeleton.GetName(), "bn_projectile_holder");
			this._shootAnimPlayed = false;
			this.UpdateAmmoMesh();
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.UpdateProjectilePosition();
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x000C5224 File Offset: 0x000C3424
		protected override void OnRangedSiegeWeaponStateChange()
		{
			base.OnRangedSiegeWeaponStateChange();
			bool flag = base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
			if (flag)
			{
				this.UpdateProjectilePosition();
			}
			bool isClientOrReplay = GameNetwork.IsClientOrReplay;
			if (!isClientOrReplay)
			{
				RangedSiegeWeapon.WeaponState state = base.State;
				bool flag2 = state <= RangedSiegeWeapon.WeaponState.Shooting;
				if (flag2)
				{
					bool flag3 = state == RangedSiegeWeapon.WeaponState.Idle;
					if (flag3)
					{
						base.Projectile.SetVisibleSynched(true, false);
					}
					else
					{
						bool flag4 = state != RangedSiegeWeapon.WeaponState.Shooting;
						if (!flag4)
						{
							base.Projectile.SetVisibleSynched(false, false);
						}
					}
				}
				else
				{
					bool flag5 = state == RangedSiegeWeapon.WeaponState.LoadingAmmo;
					if (flag5)
					{
						this._sling.SetAnimationAtChannelSynched(this.IdleEmptyAnimation, 0, 1f);
					}
					else
					{
						bool flag6 = state != RangedSiegeWeapon.WeaponState.Reloading;
						if (!flag6)
						{
							this._shootAnimPlayed = false;
						}
					}
				}
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x000C52EB File Offset: 0x000C34EB
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return 0.1f;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x000C52F2 File Offset: 0x000C34F2
		protected override float VerticalAimSensitivity
		{
			get
			{
				return 0.075f;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x000C52FC File Offset: 0x000C34FC
		protected override Vec3 ShootingDirection
		{
			get
			{
				Mat3 rotation = this.RotationObject.GameEntity.GetGlobalFrame().rotation;
				rotation.RotateAboutSide(-this.CurrentReleaseAngle);
				Vec3 vec = new Vec3(0f, -1f, 0f, -1f);
				return rotation.TransformToParent(in vec);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x000C535C File Offset: 0x000C355C
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x000C5399 File Offset: 0x000C3599
		protected override bool HasAmmo
		{
			get
			{
				return base.HasAmmo || base.CurrentlyUsedAmmoPickUpPoint != null || this.LoadAmmoStandingPoint.HasUser || this.LoadAmmoStandingPoint.HasAIMovingTo;
			}
			set
			{
				base.HasAmmo = value;
			}
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000C53A4 File Offset: 0x000C35A4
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
				bool flag2 = flags.HasAnyFlag(TargetFlags.None);
				if (flag2)
				{
					baseValue *= 1.5f;
				}
				bool flag3 = flags.HasAnyFlag(TargetFlags.IsSiegeEngine);
				if (flag3)
				{
					baseValue *= 2.5f;
				}
				bool flag4 = flags.HasAnyFlag(TargetFlags.IsStructure);
				if (flag4)
				{
					baseValue *= 0.1f;
				}
				bool flag5 = flags.HasAnyFlag(TargetFlags.DebugThreat);
				if (flag5)
				{
					baseValue *= 10000f;
				}
				num = baseValue;
			}
			return num;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000C542C File Offset: 0x000C362C
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			targetFlags |= TargetFlags.IsFlammable;
			targetFlags |= TargetFlags.IsSiegeEngine;
			targetFlags |= TargetFlags.IsAttacker;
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

		// Token: 0x06001666 RID: 5734 RVA: 0x000C54B0 File Offset: 0x000C36B0
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 40f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]) * base.GetHitPointMultiplierOfWeapon();
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x000C54E4 File Offset: 0x000C36E4
		protected override bool CanRotate()
		{
			return base.State == RangedSiegeWeapon.WeaponState.Idle || base.State == RangedSiegeWeapon.WeaponState.LoadingAmmo || base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x000C5514 File Offset: 0x000C3714
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			bool flag = base.GameEntity.IsVisibleIncludeParents();
			ScriptComponentBehavior.TickRequirement tickRequirement;
			if (flag)
			{
				tickRequirement = base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			else
			{
				tickRequirement = base.GetTickRequirement();
			}
			return tickRequirement;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000C554C File Offset: 0x000C374C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			base.ForceAmmoPointUsage();
			this.HandleAITeamUsage();
			bool flag = !base.GameEntity.IsVisibleIncludeParents();
			if (!flag)
			{
				bool flag2 = !GameNetwork.IsClientOrReplay;
				if (flag2)
				{
					foreach (StandingPoint standingPoint in base.AmmoPickUpPoints)
					{
						StandingPointWithWeaponRequirement standingPointWithWeaponRequirement = (StandingPointWithWeaponRequirement)standingPoint;
						bool hasUser = standingPointWithWeaponRequirement.HasUser;
						if (hasUser)
						{
							Agent userAgent = standingPointWithWeaponRequirement.UserAgent;
							ActionIndexCache currentAction = userAgent.GetCurrentAction(1);
							bool flag3 = !(currentAction == FieldTrebuchet.act_pickup_boulder_begin);
							if (flag3)
							{
								bool flag4 = currentAction == FieldTrebuchet.act_pickup_boulder_end;
								if (flag4)
								{
									MissionWeapon missionWeapon = new MissionWeapon(this.OriginalMissileItem, null, null);
									userAgent.EquipWeaponToExtraSlotAndWield(ref missionWeapon);
									userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
									this.ConsumeAmmo();
									bool isAIControlled = userAgent.IsAIControlled;
									if (isAIControlled)
									{
										bool flag5 = !this.LoadAmmoStandingPoint.HasUser && !this.LoadAmmoStandingPoint.IsDeactivated;
										if (flag5)
										{
											userAgent.AIMoveToGameObjectEnable(this.LoadAmmoStandingPoint, this, Agent.AIScriptedFrameFlags.NoAttack);
										}
										else
										{
											bool flag6 = this.ReloaderAgentOriginalPoint != null && !this.ReloaderAgentOriginalPoint.HasUser && !this.ReloaderAgentOriginalPoint.HasAIMovingTo;
											if (flag6)
											{
												userAgent.AIMoveToGameObjectEnable(this.ReloaderAgentOriginalPoint, this, Agent.AIScriptedFrameFlags.NoAttack);
											}
											else
											{
												Agent reloaderAgent = this.ReloaderAgent;
												bool flag7 = reloaderAgent != null;
												if (flag7)
												{
													Formation formation = reloaderAgent.Formation;
													bool flag8 = formation != null;
													if (flag8)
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
									bool flag9 = !userAgent.SetActionChannel(1, in FieldTrebuchet.act_pickup_boulder_begin, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && userAgent.Controller != AgentControllerType.AI;
									if (flag9)
									{
										userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
									}
								}
							}
						}
					}
				}
				switch (base.State)
				{
				case RangedSiegeWeapon.WeaponState.LoadingAmmo:
				{
					bool flag10 = !GameNetwork.IsClientOrReplay;
					if (flag10)
					{
						bool flag11 = false;
						foreach (StandingPointWithWeaponRequirement standingPointWithWeaponRequirement2 in this._ammoLoadPoints)
						{
							bool flag12 = flag11;
							if (flag12)
							{
								bool isDeactivated = standingPointWithWeaponRequirement2.IsDeactivated;
								if (isDeactivated)
								{
									bool flag13 = (standingPointWithWeaponRequirement2.HasUser || standingPointWithWeaponRequirement2.HasAIMovingTo) && (standingPointWithWeaponRequirement2.UserAgent == this.ReloaderAgent || standingPointWithWeaponRequirement2.MovingAgent == this.ReloaderAgent);
									if (flag13)
									{
										base.SendReloaderAgentToOriginalPoint();
									}
									standingPointWithWeaponRequirement2.SetIsDeactivatedSynched(true);
								}
							}
							else
							{
								bool hasUser2 = standingPointWithWeaponRequirement2.HasUser;
								if (hasUser2)
								{
									flag11 = true;
									Agent userAgent2 = standingPointWithWeaponRequirement2.UserAgent;
									ActionIndexCache currentAction2 = userAgent2.GetCurrentAction(1);
									bool flag14 = currentAction2 == FieldTrebuchet.act_usage_trebuchet_load_ammo && userAgent2.GetCurrentActionProgress(1) > 0.56f;
									if (flag14)
									{
										EquipmentIndex primaryWieldedItemIndex = userAgent2.GetPrimaryWieldedItemIndex();
										bool flag15 = primaryWieldedItemIndex != EquipmentIndex.None && userAgent2.Equipment[primaryWieldedItemIndex].CurrentUsageItem.WeaponClass == this.OriginalMissileItem.PrimaryWeapon.WeaponClass;
										if (flag15)
										{
											base.ChangeProjectileEntityServer(userAgent2, userAgent2.Equipment[primaryWieldedItemIndex].Item.StringId);
											userAgent2.RemoveEquippedWeapon(primaryWieldedItemIndex);
											this._timeElapsedAfterLoading = 0f;
											base.Projectile.SetVisibleSynched(true, false);
											this._sling.SetAnimationAtChannelSynched(this.IdleWithAmmoAnimation, 0, 1f);
											base.State = RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
										}
										else
										{
											userAgent2.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
											bool flag16 = !userAgent2.IsPlayerControlled;
											if (flag16)
											{
												base.SendAgentToAmmoPickup(userAgent2);
											}
										}
									}
									else
									{
										bool flag17 = currentAction2 != FieldTrebuchet.act_usage_trebuchet_load_ammo && !userAgent2.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_load_ammo, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
										if (flag17)
										{
											for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumAllWeaponSlots; equipmentIndex++)
											{
												bool flag18 = !userAgent2.Equipment[equipmentIndex].IsEmpty && userAgent2.Equipment[equipmentIndex].CurrentUsageItem.WeaponClass == this.OriginalMissileItem.PrimaryWeapon.WeaponClass;
												if (flag18)
												{
													userAgent2.RemoveEquippedWeapon(equipmentIndex);
												}
											}
											userAgent2.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
											bool flag19 = !userAgent2.IsPlayerControlled;
											if (flag19)
											{
												base.SendAgentToAmmoPickup(userAgent2);
											}
										}
									}
								}
								else
								{
									bool hasAIMovingTo = standingPointWithWeaponRequirement2.HasAIMovingTo;
									if (hasAIMovingTo)
									{
										Agent movingAgent = standingPointWithWeaponRequirement2.MovingAgent;
										EquipmentIndex primaryWieldedItemIndex2 = movingAgent.GetPrimaryWieldedItemIndex();
										bool flag20 = primaryWieldedItemIndex2 == EquipmentIndex.None || movingAgent.Equipment[primaryWieldedItemIndex2].CurrentUsageItem.WeaponClass != this.OriginalMissileItem.PrimaryWeapon.WeaponClass;
										if (flag20)
										{
											movingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
											base.SendAgentToAmmoPickup(movingAgent);
										}
									}
								}
							}
						}
					}
					break;
				}
				case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
				{
					this._timeElapsedAfterLoading += dt;
					bool flag21 = this._timeElapsedAfterLoading > 1f;
					if (flag21)
					{
						base.State = RangedSiegeWeapon.WeaponState.Idle;
					}
					break;
				}
				}
			}
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000C5B60 File Offset: 0x000C3D60
		protected override void OnTickParallel(float dt)
		{
			base.OnTickParallel(dt);
			bool flag = !base.GameEntity.IsVisibleIncludeParents();
			if (!flag)
			{
				bool flag2 = base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving;
				if (flag2)
				{
					this.UpdateProjectilePosition();
				}
				float num = MBMath.ClampFloat((this.CurrentReleaseAngle - this.BottomReleaseAngleRestriction) / (this.TopReleaseAngleRestriction - this.BottomReleaseAngleRestriction), 0f, 1f);
				this._verticalAdjusterSkeleton.SetAnimationParameterAtChannel(0, num);
				MatrixFrame matrixFrame = this._body.GameEntity.GetBoneEntitialFrameWithIndex(0).TransformToParent(in this._verticalAdjusterStartingLocalFrame);
				this._verticalAdjuster.SetFrame(ref matrixFrame, true);
				MatrixFrame globalFrame = this._body.GameEntity.GetGlobalFrame();
				for (int i = 0; i < base.StandingPoints.Count; i++)
				{
					bool hasUser = base.StandingPoints[i].HasUser;
					if (hasUser)
					{
						bool isInBeingStruckAction = base.StandingPoints[i].UserAgent.IsInBeingStruckAction;
						if (isInBeingStruckAction)
						{
							base.StandingPoints[i].UserAgent.ClearHandInverseKinematics();
						}
						else
						{
							bool flag3 = base.StandingPoints[i] != base.PilotStandingPoint;
							if (flag3)
							{
								bool flag4 = base.StandingPoints[i].UserAgent.GetCurrentAction(1) == FieldTrebuchet.act_usage_trebuchet_reload_2;
								if (flag4)
								{
									base.StandingPoints[i].UserAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(in this._standingPointLocalIKFrames[i], in globalFrame, 0f);
								}
								else
								{
									base.StandingPoints[i].UserAgent.ClearHandInverseKinematics();
								}
							}
							else
							{
								base.StandingPoints[i].UserAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(in this._standingPointLocalIKFrames[i], in globalFrame, 0f);
							}
						}
					}
				}
				bool flag5 = !GameNetwork.IsClientOrReplay;
				if (flag5)
				{
					bool flag6 = base.PilotAgent != null;
					if (flag6)
					{
						ActionIndexCache currentAction = base.PilotAgent.GetCurrentAction(1);
						bool flag7 = base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving || base.State == RangedSiegeWeapon.WeaponState.Shooting || base.State == RangedSiegeWeapon.WeaponState.WaitingBeforeReloading;
						if (flag7)
						{
							bool flag8 = !this._shootAnimPlayed && currentAction != FieldTrebuchet.act_usage_trebuchet_shoot;
							if (flag8)
							{
								this._shootAnimPlayed = base.PilotAgent.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_shoot, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							}
							else
							{
								bool flag9 = currentAction != FieldTrebuchet.act_usage_trebuchet_shoot && !base.PilotAgent.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_reload_idle, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI;
								if (flag9)
								{
									base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
						else
						{
							bool flag10 = currentAction != FieldTrebuchet.act_usage_trebuchet_reload && currentAction != FieldTrebuchet.act_usage_trebuchet_shoot && !base.PilotAgent.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_idle, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI;
							if (flag10)
							{
								base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							}
						}
					}
					bool flag11 = base.State != RangedSiegeWeapon.WeaponState.Reloading;
					if (flag11)
					{
						foreach (StandingPoint standingPoint in this.ReloadStandingPoints)
						{
							bool flag12 = standingPoint.HasUser && standingPoint != base.PilotStandingPoint;
							if (flag12)
							{
								Agent userAgent = standingPoint.UserAgent;
								bool flag13 = !userAgent.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_reload_2_idle, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && userAgent.Controller != AgentControllerType.AI;
								if (flag13)
								{
									userAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
								}
							}
						}
					}
					foreach (StandingPoint standingPoint2 in base.StandingPoints)
					{
						bool flag14 = standingPoint2.HasUser && this.ReloadStandingPoints.IndexOf(standingPoint2) < 0 && (!(standingPoint2 is StandingPointWithWeaponRequirement) || (this._ammoLoadPoints.IndexOf((StandingPointWithWeaponRequirement)standingPoint2) < 0 && base.AmmoPickUpPoints.IndexOf((StandingPointWithWeaponRequirement)standingPoint2) < 0));
						if (flag14)
						{
							Agent userAgent2 = standingPoint2.UserAgent;
							bool flag15 = !userAgent2.SetActionChannel(1, in FieldTrebuchet.act_usage_trebuchet_reload_2_idle, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && userAgent2.Controller != AgentControllerType.AI;
							if (flag15)
							{
								userAgent2.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							}
						}
					}
				}
				RangedSiegeWeapon.WeaponState state = base.State;
				bool flag16 = state == RangedSiegeWeapon.WeaponState.Reloading;
				if (flag16)
				{
					for (int j = 0; j < this.ReloadStandingPoints.Count; j++)
					{
						bool hasUser2 = this.ReloadStandingPoints[j].HasUser;
						if (hasUser2)
						{
							Agent userAgent3 = this.ReloadStandingPoints[j].UserAgent;
							ActionIndexCache currentAction2 = userAgent3.GetCurrentAction(1);
							bool flag17 = currentAction2 == FieldTrebuchet.act_usage_trebuchet_reload || currentAction2 == FieldTrebuchet.act_usage_trebuchet_reload_2;
							if (flag17)
							{
								userAgent3.SetCurrentActionProgress(1, this.Skeletons[0].GetAnimationParameterAtChannel(0));
							}
							else
							{
								bool flag18 = !GameNetwork.IsClientOrReplay;
								if (flag18)
								{
									ActionIndexCache actionIndexCache = FieldTrebuchet.act_usage_trebuchet_reload;
									bool flag19 = this.ReloadStandingPoints[j].GameEntity.HasTag("right");
									if (flag19)
									{
										actionIndexCache = FieldTrebuchet.act_usage_trebuchet_reload_2;
									}
									bool flag20 = !userAgent3.SetActionChannel(1, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, this.Skeletons[0].GetAnimationParameterAtChannel(0), false, -0.2f, 0, true) && userAgent3.Controller != AgentControllerType.AI;
									if (flag20)
									{
										userAgent3.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000C625C File Offset: 0x000C445C
		private void HandleAITeamUsage()
		{
			bool flag = base.Team != null;
			if (flag)
			{
				bool flag2 = base.UserFormations.Count == 0;
				if (flag2)
				{
					Formation formation = base.Team.GetFormations().ToList<Formation>().FirstOrDefault((Formation x) => x.CountOfDetachableNonPlayerUnits >= 4);
					bool flag3 = formation != null;
					if (flag3)
					{
						formation.StartUsingMachine(this, true);
					}
				}
				else
				{
					bool flag4 = !this.HasAnyUser();
					if (flag4)
					{
						Formation formation2 = base.Team.GetFormations().ToList<Formation>().FirstOrDefault((Formation x) => x.CountOfDetachableNonPlayerUnits >= 4 && !base.UserFormations.Contains(x));
						bool flag5 = formation2 != null;
						if (flag5)
						{
							formation2.StartUsingMachine(this, true);
						}
					}
				}
			}
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000C6324 File Offset: 0x000C4524
		private bool HasAnyUser()
		{
			return base.StandingPoints.Any((StandingPoint x) => x.HasUser || x.HasAIMovingTo);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000C6360 File Offset: 0x000C4560
		protected override void SetActivationLoadAmmoPoint(bool activate)
		{
			foreach (StandingPointWithWeaponRequirement standingPointWithWeaponRequirement in this._ammoLoadPoints)
			{
				standingPointWithWeaponRequirement.SetIsDeactivatedSynched(!activate);
			}
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x000C63BC File Offset: 0x000C45BC
		protected override void UpdateProjectilePosition()
		{
			MatrixFrame boneEntitialFrameWithIndex = this._sling.GameEntity.GetBoneEntitialFrameWithIndex(this._missileBoneIndex);
			base.Projectile.GameEntity.SetFrame(ref boneEntitialFrameWithIndex, true);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x000C63FC File Offset: 0x000C45FC
		protected override bool IsStandingPointNotUsedOnAccountOfBeingAmmoLoad(StandingPoint standingPoint)
		{
			return (this._ammoLoadPoints.Contains(standingPoint) && this.LoadAmmoStandingPoint != standingPoint) || base.IsStandingPointNotUsedOnAccountOfBeingAmmoLoad(standingPoint);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000C6430 File Offset: 0x000C4630
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			bool flag = !gameEntity.HasTag(this.AmmoPickUpTag);
			TextObject textObject;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_trebuchet", "Trebuchet", false);
			}
			else
			{
				textObject = TORTextHelper.GetTextObject("tor_boulder", "Boulder", false);
			}
			return textObject;
		}

		// Token: 0x04000C12 RID: 3090
		private static readonly ActionIndexCache act_usage_trebuchet_idle = ActionIndexCache.Create("act_usage_trebuchet_idle");

		// Token: 0x04000C13 RID: 3091
		public const float TrebuchetDirectionRestriction = 1.3962635f;

		// Token: 0x04000C14 RID: 3092
		private static readonly ActionIndexCache act_usage_trebuchet_reload = ActionIndexCache.Create("act_usage_trebuchet_reload");

		// Token: 0x04000C15 RID: 3093
		private static readonly ActionIndexCache act_usage_trebuchet_reload_2 = ActionIndexCache.Create("act_usage_trebuchet_reload_2");

		// Token: 0x04000C16 RID: 3094
		private static readonly ActionIndexCache act_usage_trebuchet_reload_idle = ActionIndexCache.Create("act_usage_trebuchet_reload_idle");

		// Token: 0x04000C17 RID: 3095
		private static readonly ActionIndexCache act_usage_trebuchet_reload_2_idle = ActionIndexCache.Create("act_usage_trebuchet_reload_2_idle");

		// Token: 0x04000C18 RID: 3096
		private static readonly ActionIndexCache act_usage_trebuchet_load_ammo = ActionIndexCache.Create("act_usage_trebuchet_load_ammo");

		// Token: 0x04000C19 RID: 3097
		private static readonly ActionIndexCache act_usage_trebuchet_shoot = ActionIndexCache.Create("act_usage_trebuchet_shoot");

		// Token: 0x04000C1A RID: 3098
		private static readonly ActionIndexCache act_strike_bent_over = ActionIndexCache.Create("act_strike_bent_over");

		// Token: 0x04000C1B RID: 3099
		private static readonly ActionIndexCache act_pickup_boulder_begin = ActionIndexCache.Create("act_pickup_boulder_begin");

		// Token: 0x04000C1C RID: 3100
		private static readonly ActionIndexCache act_pickup_boulder_end = ActionIndexCache.Create("act_pickup_boulder_end");

		// Token: 0x04000C1D RID: 3101
		private const string BodyTag = "body";

		// Token: 0x04000C1E RID: 3102
		private const string SlideTag = "slide";

		// Token: 0x04000C1F RID: 3103
		private const string SlingTag = "sling";

		// Token: 0x04000C20 RID: 3104
		private const string RopeTag = "rope";

		// Token: 0x04000C21 RID: 3105
		private const string RotateTag = "rotate";

		// Token: 0x04000C22 RID: 3106
		private const string VerticalAdjusterTag = "vertical_adjuster";

		// Token: 0x04000C23 RID: 3107
		private const string MissileBoneName = "bn_projectile_holder";

		// Token: 0x04000C24 RID: 3108
		private const string LeftTag = "left";

		// Token: 0x04000C25 RID: 3109
		private const string _rotateObjectTag = "rotate_entity";

		// Token: 0x04000C26 RID: 3110
		public float ProjectileSpeed = 45f;

		// Token: 0x04000C27 RID: 3111
		public string AIAmmoLoadTag = "ammoload_ai";

		// Token: 0x04000C28 RID: 3112
		private SynchedMissionObject _body;

		// Token: 0x04000C29 RID: 3113
		private SynchedMissionObject _sling;

		// Token: 0x04000C2A RID: 3114
		private SynchedMissionObject _rope;

		// Token: 0x04000C2B RID: 3115
		public string IdleWithAmmoAnimation;

		// Token: 0x04000C2C RID: 3116
		public string IdleEmptyAnimation;

		// Token: 0x04000C2D RID: 3117
		public string BodyFireAnimation;

		// Token: 0x04000C2E RID: 3118
		public string BodySetUpAnimation;

		// Token: 0x04000C2F RID: 3119
		public string SlingFireAnimation;

		// Token: 0x04000C30 RID: 3120
		public string SlingSetUpAnimation;

		// Token: 0x04000C31 RID: 3121
		public string RopeFireAnimation;

		// Token: 0x04000C32 RID: 3122
		public string RopeSetUpAnimation;

		// Token: 0x04000C33 RID: 3123
		public string VerticalAdjusterAnimation;

		// Token: 0x04000C34 RID: 3124
		public new float TimeGapBetweenShootActionAndProjectileLeaving = 1.6f;

		// Token: 0x04000C35 RID: 3125
		private GameEntity _verticalAdjuster;

		// Token: 0x04000C36 RID: 3126
		private Skeleton _verticalAdjusterSkeleton;

		// Token: 0x04000C37 RID: 3127
		private MatrixFrame _verticalAdjusterStartingLocalFrame;

		// Token: 0x04000C38 RID: 3128
		private float _timeElapsedAfterLoading;

		// Token: 0x04000C39 RID: 3129
		private bool _shootAnimPlayed;

		// Token: 0x04000C3A RID: 3130
		private MatrixFrame[] _standingPointLocalIKFrames;

		// Token: 0x04000C3B RID: 3131
		private List<StandingPointWithWeaponRequirement> _ammoLoadPoints;

		// Token: 0x04000C3C RID: 3132
		private sbyte _missileBoneIndex;
	}
}
