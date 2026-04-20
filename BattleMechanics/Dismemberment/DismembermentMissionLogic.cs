using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Dismemberment
{
	// Token: 0x0200028D RID: 653
	public class DismembermentMissionLogic : MissionLogic
	{
		// Token: 0x060015C9 RID: 5577 RVA: 0x000C0E1C File Offset: 0x000BF01C
		public override void AfterStart()
		{
			bool isFriendlyMission = base.Mission.IsFriendlyMission;
			if (!isFriendlyMission)
			{
				this._pooledDismemberedLimbs = new GameEntity[20][];
				for (int i = 0; i < 20; i++)
				{
					this._pooledDismemberedLimbs[i] = new GameEntity[14];
					this._pooledDismemberedLimbs[i][0] = this.InstantiateObjectAtPoolIndex("exploded_head_001", "exploded_torso_001", i);
					this._pooledDismemberedLimbs[i][1] = this.InstantiateObjectAtPoolIndex("exploded_arms_001", "", 0);
					this._pooledDismemberedLimbs[i][2] = this.InstantiateObjectAtPoolIndex("exploded_arms_002", "", 0);
					this._pooledDismemberedLimbs[i][3] = this.InstantiateObjectAtPoolIndex("exploded_legs_002", "", 0);
					this._pooledDismemberedLimbs[i][4] = this.InstantiateObjectAtPoolIndex("exploded_legs_003", "", 0);
					this._pooledDismemberedLimbs[i][5] = this.InstantiateObjectAtPoolIndex("exploded_flesh_pieces_001", "", 0);
					this._pooledDismemberedLimbs[i][6] = this.InstantiateObjectAtPoolIndex("exploded_flesh_pieces_002", "", 0);
					this._pooledDismemberedLimbs[i][7] = this.InstantiateObjectAtPoolIndex("exploded_flesh_pieces_003", "", 0);
					this._pooledDismemberedLimbs[i][8] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_001", "", 0);
					this._pooledDismemberedLimbs[i][9] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_002", "", 0);
					this._pooledDismemberedLimbs[i][10] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_003", "", 0);
					this._pooledDismemberedLimbs[i][11] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_001", "", 0);
					this._pooledDismemberedLimbs[i][12] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_002", "", 0);
					this._pooledDismemberedLimbs[i][13] = this.InstantiateObjectAtPoolIndex("exploded_limb_pieces_003", "", 0);
				}
			}
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x000C0FF2 File Offset: 0x000BF1F2
		public override void OnClearScene()
		{
			this.Clear();
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		private void Clear()
		{
			bool flag = this._pooledDismemberedLimbs == null;
			if (!flag)
			{
				foreach (GameEntity[] array in this._pooledDismemberedLimbs)
				{
					for (int j = 0; j < array.Length; j++)
					{
						array[j].Remove(0);
						array[j] = null;
					}
				}
				this._pooledDismemberedLimbs = null;
			}
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x000C1068 File Offset: 0x000BF268
		private GameEntity InstantiateObjectAtPoolIndex(string prefabName, string secondPrefabVariantName = "", int index = 0)
		{
			string text = prefabName;
			bool flag = index % 2 != 0 && secondPrefabVariantName != "";
			if (flag)
			{
				text = secondPrefabVariantName;
			}
			GameEntity gameEntity = GameEntity.Instantiate(Mission.Current.Scene, text, false, true, "");
			bool flag2 = gameEntity == null;
			if (flag2)
			{
				throw new Exception("Pooled object was not found return");
			}
			Vec3 vec = new Vec3(Mission.Current.GetFormationSpawnPosition(Mission.Current.PlayerTeam, FormationClass.Infantry), 1f, -1f);
			vec += Vec3.Up * 50f;
			Mat3 identity = Mat3.Identity;
			MatrixFrame matrixFrame = new MatrixFrame(in identity, in vec);
			gameEntity.SetGlobalFrame(in matrixFrame, true);
			using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
			{
				gameEntity.AddPhysics(gameEntity.Mass, gameEntity.CenterOfMass, gameEntity.GetBodyShape(), Vec3.Zero, Vec3.Zero, PhysicsMaterial.GetFromName("flesh"), false, -1);
			}
			gameEntity.SetAlpha(0f);
			return gameEntity;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x000C1190 File Offset: 0x000BF390
		public override void OnMissionTick(float dt)
		{
			bool flag = this.slowMotionEndTime > 0f && base.Mission.CurrentTime >= this.slowMotionEndTime;
			if (flag)
			{
				Mission.Current.RemoveTimeSpeedRequest(this._timeSpeedRequestID);
				this.slowMotionEndTime = -1f;
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000C11E8 File Offset: 0x000BF3E8
		public override void OnRegisterBlow(Agent attacker, Agent victim, WeakGameEntity realHitEntity, Blow blow, ref AttackCollisionData collisionData, in MissionWeapon attackerWeapon)
		{
			bool flag = victim == null || attacker == null;
			if (!flag)
			{
				bool flag2 = !victim.IsHuman;
				if (!flag2)
				{
					bool isMainAgent = victim.IsMainAgent;
					if (!isMainAgent)
					{
						bool flag3 = victim.Health >= 0f && victim.State != AgentState.Killed;
						if (!flag3)
						{
							try
							{
								bool flag4 = !blow.IsMissile;
								if (flag4)
								{
									bool flag5 = (collisionData.VictimHitBodyPart == BoneBodyPartType.Neck || collisionData.VictimHitBodyPart == BoneBodyPartType.Head) && blow.DamageType == DamageTypes.Cut && (blow.WeaponRecord.WeaponClass == WeaponClass.OneHandedAxe || blow.WeaponRecord.WeaponClass == WeaponClass.OneHandedSword || blow.WeaponRecord.WeaponClass == WeaponClass.TwoHandedAxe || blow.WeaponRecord.WeaponClass == WeaponClass.TwoHandedSword) && (attacker.AttackDirection == Agent.UsageDirection.AttackLeft || attacker.AttackDirection == Agent.UsageDirection.AttackRight);
									bool flag6 = !flag5;
									if (!flag6)
									{
										bool flag7 = attacker == Agent.Main;
										if (flag7)
										{
											bool flag8 = !this.ShouldBeDismembered(attacker, victim, blow);
											if (!flag8)
											{
												this.DismemberHead(victim, collisionData);
												bool flag9 = this.slowMotionFrequency == DismembermentMissionLogic.Probability.Always;
												if (flag9)
												{
													this.EnableSlowMotion();
												}
												else
												{
													bool flag10 = this.slowMotionFrequency == DismembermentMissionLogic.Probability.Probably && MBRandom.RandomFloatRanged(0f, 1f) > 0.75f;
													if (flag10)
													{
														this.EnableSlowMotion();
													}
												}
											}
										}
										else
										{
											bool flag11 = this.canTroopDismember;
											if (flag11)
											{
												this.DismemberHead(victim, collisionData);
											}
										}
									}
								}
								else
								{
									bool flag12 = victim.IsUndead();
									if (!flag12)
									{
										bool flag13;
										if (blow.InflictedDamage > 80)
										{
											MissionWeapon missionWeapon = attackerWeapon;
											if (missionWeapon.Item != null)
											{
												missionWeapon = attackerWeapon;
												flag13 = missionWeapon.Item.IsExplosiveAmmunition();
											}
											else
											{
												flag13 = false;
											}
										}
										else
										{
											flag13 = false;
										}
										bool flag14 = flag13;
										if (flag14)
										{
											this.InitializeBodyExplosion(victim, blow.GlobalPosition);
										}
									}
								}
							}
							catch (Exception ex)
							{
								TORCommon.Log("crashed inside Dismemberment interaction " + ex.Message, LogLevel.Error);
								throw;
							}
						}
					}
				}
			}
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x000C142C File Offset: 0x000BF62C
		private void InitializeBodyExplosion(Agent agent, Vec3 position)
		{
			bool flag = agent == null;
			if (!flag)
			{
				float num = agent.Position.Distance(position);
				bool flag2 = num > 2f;
				if (!flag2)
				{
					this.RunParticleEffect(position, "blood_explosion");
					agent.Disappear();
					MatrixFrame matrixFrame = agent.Frame.Elevate(1f);
					this.MoveCorpseParts(matrixFrame);
				}
			}
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000C1498 File Offset: 0x000BF698
		private Vec3 GetRandomDirection(float deviation, bool fixZ = true)
		{
			float num = MBRandom.RandomFloatRanged(-deviation, deviation);
			float num2 = MBRandom.RandomFloatRanged(-deviation, deviation);
			float num3 = (fixZ ? 1f : MBRandom.RandomFloatRanged(-deviation, deviation));
			return new Vec3(num, num2, num3, -1f);
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000C14DC File Offset: 0x000BF6DC
		private bool RestoreMissingPooledLimbPhysics(GameEntity pooledLimb)
		{
			bool flag = pooledLimb.HasDynamicRigidBody();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				PhysicsShape bodyShape = pooledLimb.GetBodyShape();
				bool flag3 = pooledLimb.HasPhysicsBody();
				if (flag3)
				{
					pooledLimb.RemovePhysics(false);
				}
				bool flag4 = bodyShape == null;
				if (flag4)
				{
					flag2 = false;
				}
				else
				{
					pooledLimb.AddPhysics(pooledLimb.Mass, pooledLimb.CenterOfMass, bodyShape, Vec3.Zero, Vec3.Zero, PhysicsMaterial.GetFromName("flesh"), false, -1);
					flag2 = pooledLimb.HasDynamicRigidBody();
				}
			}
			return flag2;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x000C155C File Offset: 0x000BF75C
		private void MoveCorpseParts(MatrixFrame frame)
		{
			bool flag = this._pooledDismemberedLimbs == null;
			if (!flag)
			{
				bool flag2 = this._index >= 20;
				if (flag2)
				{
					this._index = 0;
					this._fullyInstantiated = true;
				}
				for (int i = 0; i < this._pooledDismemberedLimbs[this._index].Length; i++)
				{
					GameEntity gameEntity = this._pooledDismemberedLimbs[this._index][i];
					bool flag3 = gameEntity == null;
					if (!flag3)
					{
						Vec3 randomDirection = this.GetRandomDirection(3f, true);
						bool flag4;
						using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
						{
							flag4 = this.RestoreMissingPooledLimbPhysics(gameEntity);
							bool flag5 = flag4;
							if (flag5)
							{
								gameEntity.SetGlobalFrame(in frame, true);
								gameEntity.ApplyLocalImpulseToDynamicBody(Vec3.Up * -1f, randomDirection * 25f);
							}
						}
						bool flag6 = !flag4;
						if (flag6)
						{
							gameEntity.SetAlpha(0f);
						}
						else
						{
							gameEntity.SetAlpha(1f);
						}
					}
				}
				this._index++;
			}
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x000C1698 File Offset: 0x000BF898
		private void EnableSlowMotion()
		{
			float num;
			bool requestedTimeSpeed = Mission.Current.GetRequestedTimeSpeed(this._timeSpeedRequestID, out num);
			if (requestedTimeSpeed)
			{
				Mission.Current.RemoveTimeSpeedRequest(this._timeSpeedRequestID);
			}
			this.slowMotionEndTime = base.Mission.CurrentTime + 0.5f;
			Mission.TimeSpeedRequest timeSpeedRequest = new Mission.TimeSpeedRequest(0.5f, this._timeSpeedRequestID);
			Mission.Current.AddTimeSpeedRequest(timeSpeedRequest);
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000C1704 File Offset: 0x000BF904
		private bool ShouldBeDismembered(Agent attacker, Agent victim, Blow blow)
		{
			bool flag = this.dismembermentFrequency == DismembermentMissionLogic.Probability.Probably;
			bool flag3;
			if (flag)
			{
				float num = (float)blow.InflictedDamage / victim.HealthLimit;
				bool flag2 = num > 1f;
				if (flag2)
				{
					num = 1f;
				}
				bool isMainAgent = attacker.IsMainAgent;
				if (isMainAgent)
				{
					num = num * this.maxChance / 100f;
				}
				else
				{
					num = num * this.maxTroopChance / 100f;
				}
				flag3 = num > MBRandom.RandomFloatRanged(0f, 1f);
			}
			else
			{
				bool flag4 = this.dismembermentFrequency == DismembermentMissionLogic.Probability.Always;
				flag3 = flag4;
			}
			return flag3;
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000C17A0 File Offset: 0x000BF9A0
		private void DismemberHead(Agent victim, AttackCollisionData attackCollision)
		{
			MBAgentVisuals agentVisuals = victim.AgentVisuals;
			bool flag = agentVisuals == null || !agentVisuals.IsValid();
			if (!flag)
			{
				Skeleton skeleton = agentVisuals.GetSkeleton();
				bool flag2 = skeleton == null || !skeleton.IsValid;
				if (!flag2)
				{
					GameEntity gameEntity = this.CopyHead(skeleton);
					ref MatrixFrame ptr = ref victim.LookFrame;
					Vec3 eyeGlobalPosition = victim.GetEyeGlobalPosition();
					MatrixFrame matrixFrame = new MatrixFrame(in ptr.rotation, in eyeGlobalPosition);
					gameEntity.SetGlobalFrame(in matrixFrame, true);
					float num = 0f;
					EquipmentElement equipmentElement = victim.SpawnEquipment[EquipmentIndex.NumAllWeaponSlots];
					bool flag3 = !equipmentElement.IsEmpty;
					if (flag3)
					{
						num = equipmentElement.Weight;
						DismembermentMissionLogic.MeshTag meshTag;
						GameEntity gameEntity2 = this.CopyHeadArmor(victim, skeleton, equipmentElement, out meshTag);
						bool flag4 = meshTag == DismembermentMissionLogic.MeshTag.SHA;
						if (flag4)
						{
							gameEntity2.SetGlobalFrame(in matrixFrame, true);
							this.AddPhysics(gameEntity2, attackCollision, num);
						}
						else
						{
							gameEntity.AddChild(gameEntity2, false);
						}
					}
					this.AddPhysics(gameEntity, attackCollision, 1.5f + num);
					bool flag5 = !victim.IsUndead();
					if (flag5)
					{
						this.CoverCutWithFlesh(skeleton, gameEntity);
						this.CreateBloodBurst(victim, agentVisuals.GetRealBoneIndex(HumanBone.Head));
					}
				}
			}
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000C18DC File Offset: 0x000BFADC
		private GameEntity CopyHead(Skeleton victimSkeleton)
		{
			GameEntity gameEntity = GameEntity.CreateEmptyDynamic(Mission.Current.Scene, true);
			Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Zero);
			Vec3 vec = new Vec3(0f, 0f, -1.6f, -1f);
			MatrixFrame matrixFrame = new MatrixFrame(in mat, in vec);
			IEnumerable<Mesh> allMeshes = victimSkeleton.GetAllMeshes();
			foreach (Mesh mesh in allMeshes)
			{
				foreach (string text in this.headMeshes)
				{
					bool flag = mesh.Name.ToLower().Contains(text);
					if (flag)
					{
						mesh.SetVisibilityMask(VisibilityMaskFlags.ShadowStatic);
						Mesh mesh2 = mesh.GetBaseMesh().CreateCopy();
						mesh2.SetLocalFrame(matrixFrame);
						gameEntity.AddMesh(mesh2, true);
						break;
					}
				}
			}
			return gameEntity;
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000C19E4 File Offset: 0x000BFBE4
		private GameEntity CopyHeadArmor(Agent victim, Skeleton victimSkeleton, EquipmentElement equipment, out DismembermentMissionLogic.MeshTag tag)
		{
			tag = DismembermentMissionLogic.MeshTag.NSHA;
			GameEntity gameEntity = GameEntity.CreateEmptyDynamic(Mission.Current.Scene, true);
			Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Zero);
			Vec3 vec = new Vec3(0f, 0f, -1.6f, -1f);
			MatrixFrame matrixFrame = new MatrixFrame(in mat, in vec);
			MetaMesh metaMesh = ItemCollectionElementViewExtensions.GetMultiMesh(equipment, victim.IsFemale, false, true);
			IEnumerable<Mesh> allMeshes = victimSkeleton.GetAllMeshes();
			for (int i = 0; i < metaMesh.MeshCount; i++)
			{
				Mesh equipMesh = metaMesh.GetMeshAtIndex(i);
				Mesh mesh = allMeshes.FirstOrDefault((Mesh m) => m.Name == equipMesh.Name);
				mesh.SetVisibilityMask(VisibilityMaskFlags.ShadowStatic);
			}
			bool flag = metaMesh.GetFirstMeshWithTag("SHA") != null;
			if (flag)
			{
				tag = DismembermentMissionLogic.MeshTag.SHA;
			}
			metaMesh = metaMesh.CreateCopy();
			gameEntity.AddMultiMesh(metaMesh, true);
			metaMesh.Frame = matrixFrame;
			return gameEntity;
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x000C1ADC File Offset: 0x000BFCDC
		private void AddPhysics(GameEntity entity, AttackCollisionData collisionData, float weight = 1f)
		{
			using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
			{
				entity.AddSphereAsBody(Vec3.Zero, 0.15f, BodyFlags.BodyOwnerEntity);
				entity.EnableDynamicBody();
				Vec3 weaponBlowDir = collisionData.WeaponBlowDir;
				entity.AddPhysics(weight, entity.CenterOfMass, entity.GetBodyShape(), weaponBlowDir * 2f, weaponBlowDir * 10f, PhysicsMaterial.GetFromName("flesh"), false, -1);
			}
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x000C1B74 File Offset: 0x000BFD74
		private void CoverCutWithFlesh(Skeleton victimSkeleton, GameEntity head)
		{
			Mesh fromResource = Mesh.GetFromResource("dismemberment_head_throat");
			Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Zero);
			Vec3 vec = new Vec3(0f, 0f, -1.6f, -1f);
			MatrixFrame matrixFrame = new MatrixFrame(in mat, in vec);
			fromResource.SetLocalFrame(matrixFrame);
			GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			gameEntity.AddMesh(fromResource, true);
			head.AddChild(gameEntity, false);
			Mesh mesh = Mesh.GetFromResource("dismemberment_head_neck").CreateCopy();
			victimSkeleton.AddMesh(mesh);
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x000C1C03 File Offset: 0x000BFE03
		private void CreateBloodBurst(Agent victim, sbyte boneIndex)
		{
			victim.CreateBloodBurstAtLimb(boneIndex, 0.5f + MBRandom.RandomFloat * 0.5f);
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x000C1C20 File Offset: 0x000BFE20
		private void RunParticleEffect(Vec3 position, string particleEffectID)
		{
			GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			MatrixFrame identity = MatrixFrame.Identity;
			ParticleSystem.CreateParticleSystemAttachedToEntity(particleEffectID, gameEntity, ref identity);
			Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Zero);
			MatrixFrame matrixFrame = new MatrixFrame(in mat, in position);
			gameEntity.SetGlobalFrame(in matrixFrame, true);
		}

		// Token: 0x04000BB5 RID: 2997
		private bool canTroopDismember = true;

		// Token: 0x04000BB6 RID: 2998
		private DismembermentMissionLogic.Probability dismembermentFrequency = DismembermentMissionLogic.Probability.Always;

		// Token: 0x04000BB7 RID: 2999
		private DismembermentMissionLogic.Probability slowMotionFrequency = DismembermentMissionLogic.Probability.Probably;

		// Token: 0x04000BB8 RID: 3000
		private float slowMotionEndTime = -1f;

		// Token: 0x04000BB9 RID: 3001
		private float maxChance = 33f;

		// Token: 0x04000BBA RID: 3002
		private float maxTroopChance = 10f;

		// Token: 0x04000BBB RID: 3003
		private readonly string[] headMeshes = new string[] { "head", "hair", "beard", "eyebrow" };

		// Token: 0x04000BBC RID: 3004
		private const int poolSize = 20;

		// Token: 0x04000BBD RID: 3005
		private GameEntity[][] _pooledDismemberedLimbs;

		// Token: 0x04000BBE RID: 3006
		private int _index;

		// Token: 0x04000BBF RID: 3007
		private bool _fullyInstantiated;

		// Token: 0x04000BC0 RID: 3008
		private int _timeSpeedRequestID = 1111;

		// Token: 0x02000564 RID: 1380
		public enum Probability
		{
			// Token: 0x0400171B RID: 5915
			Always,
			// Token: 0x0400171C RID: 5916
			Probably,
			// Token: 0x0400171D RID: 5917
			Never
		}

		// Token: 0x02000565 RID: 1381
		public enum MeshTag
		{
			// Token: 0x0400171F RID: 5919
			None,
			// Token: 0x04001720 RID: 5920
			SHA,
			// Token: 0x04001721 RID: 5921
			NSHA
		}
	}
}
