using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Firearms
{
	// Token: 0x0200028A RID: 650
	public class FirearmsMissionLogic : MissionLogic
	{
		// Token: 0x060015B4 RID: 5556 RVA: 0x000BFA50 File Offset: 0x000BDC50
		public FirearmsMissionLogic()
		{
			for (int i = 0; i < this._grenadeSoundNames.Length; i++)
			{
				this._grenadeSoundNames[i] = "grenadelauncher_muzzle_" + (i + 1).ToString();
			}
			for (int j = 0; j < this._soundNames.Length; j++)
			{
				this._soundNames[j] = "musket_fire_sound_" + (j + 1).ToString();
			}
			this._random = new Random();
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x000BFB38 File Offset: 0x000BDD38
		private void ValidateSoundEvents()
		{
			for (int i = 0; i < this._soundNames.Length; i++)
			{
				string text = this._soundNames[i];
				int eventIdFromString = SoundEvent.GetEventIdFromString(text);
				bool flag = eventIdFromString < 0;
				if (flag)
				{
					throw new InvalidOperationException("[TOR] Missing firearm sound event '" + text + "' in FirearmsMissionLogic.");
				}
			}
			for (int j = 0; j < this._grenadeSoundNames.Length; j++)
			{
				string text2 = this._grenadeSoundNames[j];
				int eventIdFromString2 = SoundEvent.GetEventIdFromString(text2);
				bool flag2 = eventIdFromString2 < 0;
				if (flag2)
				{
					throw new InvalidOperationException("[TOR] Missing grenade launcher sound event '" + text2 + "' in FirearmsMissionLogic.");
				}
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x000BFBE8 File Offset: 0x000BDDE8
		public override void OnMissionTick(float dt)
		{
			bool flag = !this._soundEventsValidated;
			if (flag)
			{
				this.ValidateSoundEvents();
				this._soundEventsValidated = true;
			}
			this._firingAgentsToRemove.Clear();
			foreach (int num in this._continousFiringAgents.Keys.ToList<int>())
			{
				ContinousFiringData continousFiringData = this._continousFiringAgents[num];
				Agent ownerAgent = continousFiringData.OwnerAgent;
				bool flag2 = ownerAgent == null || !ownerAgent.IsActive();
				if (flag2)
				{
					continousFiringData.IsParticleEnabled = false;
					this.RemoveLastProjectileByShooterIndex(num);
					this._firingAgentsToRemove.Add(num);
				}
				else
				{
					continousFiringData.RemainingTime -= dt;
					bool flag3 = continousFiringData.RemainingTime <= 0f;
					if (flag3)
					{
						continousFiringData.IsParticleEnabled = false;
						this.RemoveLastProjectileByShooterIndex(num);
						this._firingAgentsToRemove.Add(num);
					}
					else
					{
						bool flag4 = continousFiringData.RemainingTime <= 0.5f;
						if (flag4)
						{
							continousFiringData.IsParticleEnabled = false;
						}
						bool flag5 = ownerAgent.WieldedWeapon.IsEmpty || ownerAgent.WieldedWeapon.CurrentUsageItem == null;
						if (flag5)
						{
							continousFiringData.IsParticleEnabled = false;
							this._firingAgentsToRemove.Add(num);
						}
						else
						{
							bool flag6 = MissionTime.Now.ToMilliseconds - (double)this._continousFiringInterval > continousFiringData.LastFiredTime;
							if (flag6)
							{
								continousFiringData.LastFiredTime = MissionTime.Now.ToMilliseconds;
								this.BurstFireShot(ownerAgent, 0.2f, continousFiringData.FireAmmoId);
							}
						}
					}
				}
			}
			foreach (int num2 in this._firingAgentsToRemove)
			{
				this._continousFiringAgents.Remove(num2);
			}
			this._soundsToRemove.Clear();
			foreach (KeyValuePair<int, SoundEvent> keyValuePair in this._activeSounds)
			{
				bool flag7 = !keyValuePair.Value.IsValid || !keyValuePair.Value.IsPlaying();
				if (flag7)
				{
					this._soundsToRemove.Add(keyValuePair.Key);
				}
			}
			foreach (int num3 in this._soundsToRemove)
			{
				SoundEvent soundEvent = this._activeSounds[num3];
				if (soundEvent != null)
				{
					soundEvent.Release();
				}
				this._activeSounds.Remove(num3);
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x000BFF30 File Offset: 0x000BE130
		protected override void OnEndMission()
		{
			this._soundsToRemove.Clear();
			foreach (KeyValuePair<int, SoundEvent> keyValuePair in this._activeSounds)
			{
				SoundEvent value = keyValuePair.Value;
				if (value != null)
				{
					value.Stop();
				}
				SoundEvent value2 = keyValuePair.Value;
				if (value2 != null)
				{
					value2.Release();
				}
			}
			this._activeSounds.Clear();
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x000BFFC0 File Offset: 0x000BE1C0
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			int index = affectedAgent.Index;
			ContinousFiringData continousFiringData;
			bool flag = this._continousFiringAgents.TryGetValue(index, out continousFiringData);
			if (flag)
			{
				continousFiringData.IsParticleEnabled = false;
				this.RemoveLastProjectileByShooterIndex(index);
				this._continousFiringAgents.Remove(index);
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000C0008 File Offset: 0x000BE208
		public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
		{
			WeaponComponentData currentUsageItem = shooterAgent.WieldedWeapon.CurrentUsageItem;
			ItemObject item = shooterAgent.WieldedWeapon.Item;
			List<ItemTrait> list = ((item != null) ? item.GetTraits(shooterAgent) : null);
			ItemTrait itemTrait;
			if (list == null)
			{
				itemTrait = null;
			}
			else
			{
				itemTrait = list.FirstOrDefaultQ(delegate(ItemTrait t)
				{
					StatsTuple statsTuple = t.StatsTuple;
					return statsTuple != null && statsTuple.StatType == ItemTraitStatType.ScatterShot;
				});
			}
			ItemTrait itemTrait2 = itemTrait;
			bool flag = itemTrait2 != null;
			if (flag)
			{
				this.RemoveLastProjectile(shooterAgent);
				float num = 0.05f;
				short num2 = (short)itemTrait2.StatsTuple.Value;
				this.ScatterShot(shooterAgent, num, shooterAgent.WieldedWeapon.AmmoWeapon, position, orientation, (float)currentUsageItem.MissileSpeed, num2);
			}
			else
			{
				bool flag2 = currentUsageItem.WeaponClass != WeaponClass.Musket && currentUsageItem.WeaponClass != WeaponClass.Pistol;
				if (!flag2)
				{
					MatrixFrame matrixFrame = new MatrixFrame(in orientation, in position);
					int num3 = (shooterAgent.WieldedWeapon.CurrentUsageItem.WeaponLength + 30) / 100;
					matrixFrame.Advance((float)num3);
					bool flag3 = shooterAgent.WieldedWeapon.Item.StringId.Contains("_gun_trollhammer");
					if (flag3)
					{
						Agent shooterAgent2 = shooterAgent;
						int num4 = 1;
						ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_hw_release");
						shooterAgent2.SetActionChannel(num4, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						this.CreateMuzzleFireSound(position, MuzzleFireSoundType.Grenadelauncher);
					}
					else
					{
						bool flag4 = shooterAgent.WieldedWeapon.Item.StringId.Contains("_gun_drakegun");
						if (flag4)
						{
							string stringId = shooterAgent.WieldedWeapon.AmmoWeapon.Item.StringId;
							this.RemoveLastProjectile(shooterAgent);
							this._continousFiringAgents[shooterAgent.Index] = new ContinousFiringData
							{
								OwnerAgent = shooterAgent,
								FireAmmoId = stringId,
								RemainingTime = this._continousFiringBurstLength,
								LastFiredTime = MissionTime.Now.ToMilliseconds,
								IsParticleEnabled = true
							};
							this.BurstFireShot(shooterAgent, 0.1f, stringId);
							this.CreateMuzzleFireSound(position, MuzzleFireSoundType.DrakeGun);
						}
						else
						{
							string stringId2 = shooterAgent.WieldedWeapon.AmmoWeapon.Item.StringId;
							bool flag5 = stringId2.Contains("scatter") || stringId2.Contains("buckshot");
							if (flag5)
							{
								this.RemoveLastProjectile(shooterAgent);
								float num5 = 1f / ((float)currentUsageItem.Accuracy * 1.2f);
								short num6 = 6;
								CharacterObject characterObject = shooterAgent.Character as CharacterObject;
								bool flag6 = characterObject != null && characterObject.GetPerkValue(TORPerks.GunPowder.PackItIn);
								if (flag6)
								{
									ExplainedNumber explainedNumber = new ExplainedNumber((float)num6, false, null);
									PerkHelper.AddPerkBonusForCharacter(TORPerks.GunPowder.PackItIn, characterObject, true, ref explainedNumber, false);
									num6 = (short)explainedNumber.ResultNumber;
								}
								this.ScatterShot(shooterAgent, num5, shooterAgent.WieldedWeapon.AmmoWeapon, position, orientation, (float)currentUsageItem.MissileSpeed, num6);
							}
							bool flag7 = shooterAgent.WieldedWeapon.Item.StringId.Contains("drakefire");
							if (flag7)
							{
								Mission.Missile missile = base.Mission.MissilesList.FirstOrDefaultQ((Mission.Missile x) => x.ShooterAgent == shooterAgent);
								bool flag8 = missile != null;
								if (flag8)
								{
									missile.Entity.AddParticleSystemComponent("drakefire_effect");
									Light light = Light.CreatePointLight(5f);
									light.Intensity = 80f;
									light.LightColor = new Vec3(1f, 0.5f, 0.1f, -1f);
									light.SetLightFlicker(0.3f, 0.1f);
									light.Frame = MatrixFrame.Identity;
									light.SetVisibility(true);
									missile.Entity.AddLight(light);
									this.CreateMuzzleFireSound(position, MuzzleFireSoundType.DrakeGun);
									return;
								}
							}
							bool flag9 = !shooterAgent.WieldedWeapon.AmmoWeapon.Item.StringId.Contains("grenade") && !shooterAgent.WieldedWeapon.AmmoWeapon.Item.StringId.Contains("blasting_charges");
							if (flag9)
							{
								base.Mission.AddParticleSystemBurstByName("handgun_shoot_2", matrixFrame, false);
								this.CreateMuzzleFireSound(position, MuzzleFireSoundType.Musket);
							}
						}
					}
				}
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x000C0500 File Offset: 0x000BE700
		private void CreateMuzzleFireSound(Vec3 position, MuzzleFireSoundType soundTypetype = MuzzleFireSoundType.Musket)
		{
			switch (soundTypetype)
			{
			case MuzzleFireSoundType.Musket:
			{
				bool flag = this._soundNames.Length != 0;
				if (flag)
				{
					int num = this._random.Next(0, this._soundNames.Length - 1);
					int eventIdFromString = SoundEvent.GetEventIdFromString(this._soundNames[num]);
					SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, base.Mission.Scene);
					this._activeSounds.Add(soundEvent.GetSoundId(), soundEvent);
					soundEvent.PlayInPosition(position);
				}
				break;
			}
			case MuzzleFireSoundType.Grenadelauncher:
			{
				bool flag2 = this._grenadeSoundNames.Length != 0;
				if (flag2)
				{
					int num = this._random.Next(0, this._grenadeSoundNames.Length - 1);
					int eventIdFromString2 = SoundEvent.GetEventIdFromString(this._grenadeSoundNames[num]);
					SoundEvent soundEvent2 = SoundEvent.CreateEvent(eventIdFromString2, base.Mission.Scene);
					this._activeSounds.Add(soundEvent2.GetSoundId(), soundEvent2);
					soundEvent2.PlayInPosition(position);
				}
				break;
			}
			case MuzzleFireSoundType.DrakeGun:
			{
				string text = "drakefire";
				int eventIdFromString3 = SoundEvent.GetEventIdFromString(text);
				SoundEvent soundEvent3 = SoundEvent.CreateEvent(eventIdFromString3, base.Mission.Scene);
				this._activeSounds.Add(soundEvent3.GetSoundId(), soundEvent3);
				soundEvent3.PlayInPosition(position);
				break;
			}
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x000C0650 File Offset: 0x000BE850
		private void RemoveLastProjectile(Agent shooterAgent)
		{
			Mission.Missile missile = base.Mission.MissilesList.FirstOrDefault((Mission.Missile missle) => missle.ShooterAgent == shooterAgent);
			bool flag = missile != null;
			if (flag)
			{
				base.Mission.RemoveMissileAsClient(missile.Index);
			}
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x000C06A4 File Offset: 0x000BE8A4
		private void RemoveLastProjectileByShooterIndex(int shooterAgentIndex)
		{
			Mission.Missile missile = base.Mission.MissilesList.FirstOrDefault(delegate(Mission.Missile m)
			{
				Agent shooterAgent = m.ShooterAgent;
				return shooterAgent != null && shooterAgent.Index == shooterAgentIndex;
			});
			bool flag = missile != null;
			if (flag)
			{
				base.Mission.RemoveMissileAsClient(missile.Index);
			}
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x000C06F8 File Offset: 0x000BE8F8
		public void ScatterShot(Agent shooterAgent, float accuracy, MissionWeapon projectileType, Vec3 shotPosition, Mat3 shotOrientation, float missileSpeed, short scatterShotAmount)
		{
			for (int i = 0; i < (int)scatterShotAmount; i++)
			{
				Mat3 randomOrientation = TORCommon.GetRandomOrientation(shotOrientation, accuracy);
				Mission.Missile missile = base.Mission.AddCustomMissileWithWeaponDamage(shooterAgent, projectileType, shotPosition, randomOrientation.f, randomOrientation, missileSpeed, missileSpeed, false, null, -1);
				FirearmsMissionLogic.ApplyWeaponTraitParticles(missile, shooterAgent);
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x000C0748 File Offset: 0x000BE948
		public static void ApplyWeaponTraitParticles(Mission.Missile missile, Agent shooterAgent)
		{
			bool flag = missile == null || shooterAgent == null || shooterAgent.WieldedWeapon.IsEmpty;
			if (!flag)
			{
				MissionWeapon wieldedWeapon = shooterAgent.WieldedWeapon;
				bool flag2 = wieldedWeapon.Item == null || !wieldedWeapon.Item.HasAnyTrait(shooterAgent);
				if (!flag2)
				{
					List<ItemTrait> traits = wieldedWeapon.Item.GetTraits(shooterAgent);
					foreach (ItemTrait itemTrait in traits)
					{
						bool flag3 = itemTrait.WeaponParticlePreset != null;
						if (flag3)
						{
							missile.Entity.AddParticleSystemComponent(itemTrait.WeaponParticlePreset.ParticlePrefab);
						}
					}
				}
			}
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x000C081C File Offset: 0x000BEA1C
		public void BurstFireShot(Agent shooterAgent, float accuracy, string ammoID)
		{
			bool flag = shooterAgent == null || shooterAgent.State != AgentState.Active || shooterAgent.IsFadingOut() || shooterAgent.AgentVisuals == null || shooterAgent.WieldedWeapon.IsEmpty || shooterAgent.WieldedWeapon.CurrentUsageItem == null;
			if (!flag)
			{
				MatrixFrame matrixFrame = shooterAgent.AgentVisuals.GetBoneEntitialFrame(Game.Current.DefaultMonster.MainHandItemBoneIndex, false);
				matrixFrame = shooterAgent.AgentVisuals.GetGlobalFrame().TransformToParent(in matrixFrame);
				int num = (shooterAgent.WieldedWeapon.CurrentUsageItem.WeaponLength + 40) / 100;
				float num2 = 85f;
				float num3 = 1f;
				matrixFrame.rotation.RotateAboutSide(num2.ToRadians());
				matrixFrame.rotation.RotateAboutUp(num3.ToRadians());
				MatrixFrame matrixFrame2 = matrixFrame.Advance((float)num);
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(ammoID);
				MissionWeapon missionWeapon = new MissionWeapon(@object, null, null, 1);
				int num4 = 15;
				int num5 = 18;
				Mission.Missile missile = base.Mission.AddCustomMissileWithWeaponDamage(shooterAgent, missionWeapon, matrixFrame2.origin, matrixFrame2.rotation.f, matrixFrame2.rotation, (float)num4, (float)num5, true, null, -1);
				missile.Entity.RemoveAllParticleSystems();
			}
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x000C096C File Offset: 0x000BEB6C
		public override void OnMissileCollisionReaction(Mission.MissileCollisionReaction collisionReaction, Agent attackerAgent, Agent attachedAgent, sbyte attachedBoneIndex)
		{
			base.OnMissileCollisionReaction(collisionReaction, attackerAgent, attachedAgent, attachedBoneIndex);
			bool flag = collisionReaction != Mission.MissileCollisionReaction.BecomeInvisible;
			if (!flag)
			{
				Mission.Missile missile2 = base.Mission.MissilesList.FirstOrDefault((Mission.Missile missile) => missile.ShooterAgent == attackerAgent);
				bool flag2 = missile2 == null;
				if (!flag2)
				{
					Vec3 globalPosition = missile2.Entity.GlobalPosition;
					bool flag3 = missile2.Weapon.Item.StringId.Contains("grenade") || missile2.Weapon.Item.StringId.Contains("blasting_charges");
					if (flag3)
					{
						this.RunExplosionSoundEffects(globalPosition, "mortar_explosion_1", null);
						this.RunExplosionVisualEffects(globalPosition, "cannonball_explosion_8");
					}
					bool flag4 = missile2.Weapon.Item.StringId.Contains("trollhammer_torpedo");
					if (flag4)
					{
						this.RunExplosionSoundEffects(globalPosition, "mortar_explosion_1", null);
						this.RunExplosionVisualEffects(globalPosition, "psys_fireball_explosion_1");
						this.ApplySplashDamage(attackerAgent, globalPosition, 4.2f, 125, 0.25f);
					}
					bool flag5 = missile2.Weapon.Item.StringId.Contains("cannonball");
					if (flag5)
					{
						this.RunExplosionSoundEffects(globalPosition, "mortar_explosion_1", null);
						this.RunExplosionVisualEffects(globalPosition, "cannonball_explosion_7");
						this.ApplySplashDamage(attackerAgent, globalPosition, 6f, 125, 0.25f);
					}
				}
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000C0AFC File Offset: 0x000BECFC
		private void RunExplosionVisualEffects(Vec3 position, string particleEffectID)
		{
			GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
			MatrixFrame identity = MatrixFrame.Identity;
			ParticleSystem.CreateParticleSystemAttachedToEntity(particleEffectID, gameEntity, ref identity);
			Mat3 mat = Mat3.CreateMat3WithForward(in Vec3.Zero);
			MatrixFrame matrixFrame = new MatrixFrame(in mat, in position);
			gameEntity.SetGlobalFrame(in matrixFrame, true);
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x000C0B4C File Offset: 0x000BED4C
		private void RunExplosionSoundEffects(Vec3 position, string soundID, string farAwaySoundID = null)
		{
			if (farAwaySoundID == null)
			{
				farAwaySoundID = soundID;
			}
			float num = position.Distance(Mission.Current.GetCameraFrame().origin);
			int num2 = ((num < 30f) ? SoundEvent.GetEventIdFromString(soundID) : SoundEvent.GetEventIdFromString(farAwaySoundID));
			SoundEvent soundEvent = SoundEvent.CreateEvent(num2, Mission.Current.Scene);
			if (soundEvent != null)
			{
				soundEvent.PlayInPosition(position);
			}
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x000C0BAC File Offset: 0x000BEDAC
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			base.OnScoreHit(affectedAgent, affectorAgent, attackerWeapon, isBlocked, isSiegeEngineHit, in blow, in collisionData, damagedHp, hitDistance, shotDifficulty);
			bool flag = attackerWeapon != null && attackerWeapon.WeaponClass == WeaponClass.Stone;
			if (flag)
			{
				bool flag2 = attackerWeapon.ItemUsage == "dwarf_hand_grenade";
				if (flag2)
				{
					bool isHero = affectorAgent.IsHero;
					if (isHero)
					{
						affectorAgent.GetHero().AddSkillXp(TORSkills.GunPowder, damagedHp);
					}
				}
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x000C0C20 File Offset: 0x000BEE20
		private static bool CanUseAffectorForScriptedExplosion(Agent affector)
		{
			return affector != null && Mission.Current != null && Mission.Current.FindAgentWithIndex(affector.Index) == affector && affector.IsActive() && !affector.IsFadingOut() && affector.Team != null && affector.Team != Team.Invalid && affector.Origin != null && affector.Character != null && affector.Monster != null;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x000C0C90 File Offset: 0x000BEE90
		private void ApplySplashDamage(Agent affector, Vec3 position, float explosionRadius, int explosionDamage, float damageVariance)
		{
			Agent[] array = Mission.Current.GetNearbyAgents(position.AsVec2, explosionRadius, new MBList<Agent>()).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = !FirearmsMissionLogic.CanUseAffectorForScriptedExplosion(affector);
				if (flag)
				{
					break;
				}
				Agent agent = array[i];
				float num = agent.Position.Distance(position);
				bool flag2 = num <= explosionRadius;
				if (flag2)
				{
					float num2 = (float)explosionDamage * MBRandom.RandomFloatRanged(1f - damageVariance, 1f + damageVariance);
					float num3 = (explosionRadius - num) / explosionRadius * num2;
					agent.ApplyDamage((int)num3, position, affector, true, true, true);
				}
			}
		}

		// Token: 0x04000B9A RID: 2970
		private readonly string[] _grenadeSoundNames = new string[5];

		// Token: 0x04000B9B RID: 2971
		private readonly string[] _soundNames = new string[5];

		// Token: 0x04000B9C RID: 2972
		private readonly Random _random;

		// Token: 0x04000B9D RID: 2973
		private bool _soundEventsValidated;

		// Token: 0x04000B9E RID: 2974
		private readonly Dictionary<int, ContinousFiringData> _continousFiringAgents = new Dictionary<int, ContinousFiringData>();

		// Token: 0x04000B9F RID: 2975
		private readonly float _continousFiringInterval = 100f;

		// Token: 0x04000BA0 RID: 2976
		private readonly float _continousFiringBurstLength = 1.2f;

		// Token: 0x04000BA1 RID: 2977
		private readonly Dictionary<int, SoundEvent> _activeSounds = new Dictionary<int, SoundEvent>();

		// Token: 0x04000BA2 RID: 2978
		private readonly List<int> _soundsToRemove = new List<int>();

		// Token: 0x04000BA3 RID: 2979
		private readonly List<int> _firingAgentsToRemove = new List<int>();

		// Token: 0x04000BA4 RID: 2980
		private const int _explosionDamage = 125;

		// Token: 0x04000BA5 RID: 2981
		private const float _explosionRadius = 6f;

		// Token: 0x04000BA6 RID: 2982
		private const float __explosionDamageVariance = 0.25f;

		// Token: 0x04000BA7 RID: 2983
		private const int _torpedoExplosionDamage = 125;

		// Token: 0x04000BA8 RID: 2984
		private const float _torpedoExplosionRadius = 4.2f;

		// Token: 0x04000BA9 RID: 2985
		private const float _torpedoExplosionDamageVariance = 0.25f;
	}
}
