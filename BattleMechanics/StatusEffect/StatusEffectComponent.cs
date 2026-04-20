using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.SFX;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.StatusEffect
{
	// Token: 0x0200027A RID: 634
	public class StatusEffectComponent : AgentComponent, IDisposable
	{
		// Token: 0x0600152C RID: 5420 RVA: 0x000BC5AC File Offset: 0x000BA7AC
		public StatusEffectComponent(Agent agent)
			: base(agent)
		{
			this._currentEffects = new Dictionary<StatusEffect, StatusEffectComponent.EffectData>();
			this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			this._dummyEntity = GameEntity.CreateEmpty(Mission.Current.Scene, false, true, true);
			this._dummyEntity.Name = "_dummyEntity_" + this.Agent.Index.ToString();
			this._baseValues = new Dictionary<DrivenProperty, float>();
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x000BC644 File Offset: 0x000BA844
		public void SynchronizeBaseValues(bool mountOnly = false)
		{
			bool flag = this.Agent == null;
			if (!flag)
			{
				bool flag2 = this.Agent.AgentDrivenProperties == null;
				if (!flag2)
				{
					bool flag3 = !mountOnly;
					if (flag3)
					{
						this._baseValues.AddOrReplace(DrivenProperty.MaxSpeedMultiplier, this.Agent.AgentDrivenProperties.MaxSpeedMultiplier);
						this._baseValues.AddOrReplace(DrivenProperty.SwingSpeedMultiplier, this.Agent.AgentDrivenProperties.SwingSpeedMultiplier);
						this._baseValues.AddOrReplace(DrivenProperty.ThrustOrRangedReadySpeedMultiplier, this.Agent.AgentDrivenProperties.ThrustOrRangedReadySpeedMultiplier);
						this._baseValues.AddOrReplace(DrivenProperty.ReloadSpeed, this.Agent.AgentDrivenProperties.ReloadSpeed);
						this._baseValues.AddOrReplace(DrivenProperty.BipedalRangedReloadSpeedMultiplier, this.Agent.AgentDrivenProperties.BipedalRangedReloadSpeedMultiplier);
					}
					bool flag4 = !this.Agent.HasMount;
					if (!flag4)
					{
						this._baseValues.AddOrReplace(DrivenProperty.MountManeuver, this.Agent.MountAgent.AgentDrivenProperties.MountManeuver);
						this._baseValues.AddOrReplace(DrivenProperty.MountSpeed, this.Agent.MountAgent.AgentDrivenProperties.MountSpeed);
						this._baseValues.AddOrReplace(DrivenProperty.MountDashAccelerationMultiplier, this.Agent.MountAgent.AgentDrivenProperties.MountDashAccelerationMultiplier);
					}
				}
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x000BC79C File Offset: 0x000BA99C
		public void RunStatusEffect(string effectId, Agent applierAgent, float duration, bool append, bool isMutated, bool stack, int castId = -1)
		{
			bool flag = this.Agent == null;
			if (!flag)
			{
				bool disabled = this._disabled;
				if (!disabled)
				{
					StatusEffect statusEffect = this._currentEffects.Keys.Where((StatusEffect e) => e.Template.StringID.Contains(effectId)).FirstOrDefault<StatusEffect>();
					bool flag2 = statusEffect != null;
					if (flag2)
					{
						if (append)
						{
							statusEffect.CurrentDuration += duration;
						}
						else
						{
							statusEffect.CurrentDuration = duration;
						}
						bool flag3 = castId >= 0;
						if (flag3)
						{
							statusEffect.CastId = castId;
						}
						if (stack)
						{
							StatusEffect statusEffect2 = StatusEffectManager.CreateNewStatusEffect(effectId, applierAgent, true, castId);
							statusEffect2.CurrentDuration = duration;
							this.AddEffect(statusEffect2);
						}
					}
					else
					{
						statusEffect = StatusEffectManager.CreateNewStatusEffect(effectId, applierAgent, isMutated, castId);
						bool flag4 = applierAgent != null && applierAgent.IsMainAgent;
						if (flag4)
						{
							CareerObject career = applierAgent.GetHero().GetCareer();
							bool flag5 = career != null;
							if (flag5)
							{
								career.MutateStatusEffect(statusEffect.Template, applierAgent);
							}
						}
						statusEffect.CurrentDuration = duration;
						this.AddEffect(statusEffect);
					}
				}
			}
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x000BC8D0 File Offset: 0x000BAAD0
		public bool AreBaseValuesInitialized()
		{
			return this._initBaseValues;
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x000BC8E8 File Offset: 0x000BAAE8
		public override void OnAgentRemoved()
		{
			this.CleanUp();
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000BC8F1 File Offset: 0x000BAAF1
		public override void OnComponentRemoved()
		{
			this.CleanUp();
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000BC8FC File Offset: 0x000BAAFC
		public void OnElapsed(float dt)
		{
			bool flag = !this._initBaseValues;
			if (flag)
			{
				this.SynchronizeBaseValues(false);
				this._initBaseValues = true;
			}
			foreach (KeyValuePair<StatusEffect, StatusEffectComponent.EffectData> keyValuePair in this._currentEffects.ToList<KeyValuePair<StatusEffect, StatusEffectComponent.EffectData>>())
			{
				StatusEffect key = keyValuePair.Key;
				key.CurrentDuration -= 1f;
				bool flag2 = key.CurrentDuration <= 0f;
				if (flag2)
				{
					this.RemoveEffect(key);
				}
			}
			this.CalculateEffectAggregate();
			bool flag3 = this.Agent != null && this.Agent.IsActive() && !this.Agent.IsFadingOut();
			if (flag3)
			{
				bool flag4 = this._effectAggregate == null;
				if (!flag4)
				{
					bool flag5 = this._effectAggregate != null && this._effectAggregate.WindsOverTime > 0f;
					if (flag5)
					{
						bool flag6 = this.Agent.IsHero && this.Agent.IsSpellCaster();
						if (flag6)
						{
							this.Agent.GetHero().AddWindsOfMagic(this._effectAggregate.WindsOverTime);
						}
					}
					bool flag7 = this._effectAggregate.DamageOverTime > 0f;
					if (flag7)
					{
						int num = (int)this._effectAggregate.DamageOverTime;
						StatusEffect statusEffect;
						if ((statusEffect = this._currentEffects.Keys.FirstOrDefault((StatusEffect x) => x.Template.Type == StatusEffectTemplate.EffectType.DamageOverTime && x.ApplierAgent == Agent.Main)) == null)
						{
							statusEffect = this._currentEffects.Keys.FirstOrDefault((StatusEffect x) => x.Template.Type == StatusEffectTemplate.EffectType.DamageOverTime);
						}
						StatusEffect statusEffect2 = statusEffect;
						Agent agent = ((statusEffect2 != null) ? statusEffect2.ApplierAgent : null);
						this.Agent.ApplyDamage(num, this.Agent.Position, agent, false, false, true);
						bool flag8 = statusEffect2 != null && statusEffect2.CastId >= 0 && (this.Agent.Health <= 0f || this.Agent.State == AgentState.Killed || this.Agent.State == AgentState.Unconscious);
						if (flag8)
						{
							Mission mission = Mission.Current;
							AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
							if (abilityManagerMissionLogic != null)
							{
								abilityManagerMissionLogic.BookSpellKill(statusEffect2.CastId, this.Agent);
							}
						}
					}
					else
					{
						bool flag9 = this._effectAggregate.HealthOverTime > 0f;
						if (flag9)
						{
							int num2 = (int)this._effectAggregate.HealthOverTime;
							this.Agent.Heal((float)num2);
							bool flag10 = this.Agent.HasMount && this.Agent.HasAttribute("HorseLink");
							if (flag10)
							{
								this.Agent.MountAgent.Heal((float)num2);
							}
						}
					}
					bool flag11 = this._effectAggregate == null;
					if (!flag11)
					{
						this.ModifiedDrivenProperties = this._effectAggregate.SpeedProperties != 0f || this._effectAggregate.AttackSpeedProperties != 0f || this._effectAggregate.ReloadSpeedProperties != 0f;
						bool flag12 = !this.ModifiedDrivenProperties;
						if (flag12)
						{
							bool restoredBaseValues = this._restoredBaseValues;
							if (!restoredBaseValues)
							{
								this.Agent.UpdateAgentProperties();
								bool hasMount = this.Agent.HasMount;
								if (hasMount)
								{
									this.Agent.MountAgent.UpdateAgentProperties();
								}
								this._restoredBaseValues = true;
							}
						}
						else
						{
							this._restoredBaseValues = false;
							this.Agent.UpdateAgentProperties();
							bool hasMount2 = this.Agent.HasMount;
							if (hasMount2)
							{
								this.Agent.MountAgent.UpdateAgentProperties();
							}
							bool flag13 = (double)Math.Abs(this._effectAggregate.SpeedProperties - -1f) < 0.01;
							if (flag13)
							{
								bool flag14 = !this.Agent.HasMount;
								if (!flag14)
								{
									Agent mountAgent = this.Agent.MountAgent;
									int num3 = 0;
									ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_horse_stand_1");
									mountAgent.SetActionChannel(num3, in actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x000BCD70 File Offset: 0x000BAF70
		private void CalculateEffectAggregate()
		{
			this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			foreach (KeyValuePair<StatusEffect, StatusEffectComponent.EffectData> keyValuePair in this._currentEffects)
			{
				this._effectAggregate.AddEffect(keyValuePair);
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x000BCDDC File Offset: 0x000BAFDC
		public new void OnTick(float dt)
		{
			this._deltaSinceLastTick += dt;
			bool flag = this._deltaSinceLastTick > this._updateFrequency;
			if (flag)
			{
				this._deltaSinceLastTick = MBRandom.RandomFloatRanged(0f, 0.1f);
				this.OnElapsed(dt);
			}
			this.UpdateDummyEntity(dt);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000BCE34 File Offset: 0x000BB034
		private void UpdateDummyEntity(float dt)
		{
			bool flag = this._dummyEntity == null || this.Agent == null || !this.Agent.IsActive() || this.Agent.IsFadingOut();
			if (!flag)
			{
				GameEntity dummyEntity = this._dummyEntity;
				ref MatrixFrame ptr = ref this._dummyEntity.GetFrame();
				Vec3 chestGlobalPosition = this.Agent.GetChestGlobalPosition();
				MatrixFrame matrixFrame = new MatrixFrame(in ptr.rotation, in chestGlobalPosition);
				dummyEntity.SetGlobalFrame(in matrixFrame, true);
			}
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x000BCEB0 File Offset: 0x000BB0B0
		private void RemoveEffect(StatusEffect effect)
		{
			StatusEffectComponent.EffectData effectData = this._currentEffects[effect];
			bool isParticleAttachedToAgentSkeleton = effectData.IsParticleAttachedToAgentSkeleton;
			if (isParticleAttachedToAgentSkeleton)
			{
				foreach (GameEntity gameEntity in effectData.Entities)
				{
					bool flag = gameEntity == null;
					if (!flag)
					{
						gameEntity.FadeOut(1f, true);
						gameEntity.RemoveAllParticleSystems();
						this.Agent.TryRemoveChildEntity(gameEntity, 0);
					}
				}
			}
			GameEntity dummyEntity = this._dummyEntity;
			if (dummyEntity != null)
			{
				dummyEntity.RemoveAllParticleSystems();
			}
			bool flag2 = effectData.Effect.Template.Type == StatusEffectTemplate.EffectType.MovementManipulation;
			if (flag2)
			{
				bool flag3 = Mathf.Abs(this.GetMovementSpeedModifier() - effect.Template.BaseEffectValue) - 1E-05f <= 0f;
				if (flag3)
				{
					this.Agent.UpdateAgentProperties();
				}
			}
			this._currentEffects.Remove(effect);
			foreach (StatusEffect statusEffect in this._currentEffects.Keys)
			{
				bool flag4 = !this._currentEffects[statusEffect].IsParticleAttachedToAgentSkeleton;
				if (flag4)
				{
					this._currentEffects[statusEffect].Particles.Clear();
					MatrixFrame identity = MatrixFrame.Identity;
					this._currentEffects[statusEffect].Particles.Add(ParticleSystem.CreateParticleSystemAttachedToEntity(statusEffect.Template.ParticleId, this._dummyEntity, ref identity));
				}
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x000BD078 File Offset: 0x000BB278
		public float[] GetAmplifiers(AttackTypeMask mask)
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.DamageAmplifications[mask];
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x000BD0B4 File Offset: 0x000BB2B4
		public float[] GetResistances(AttackTypeMask mask)
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.Resistances[mask];
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x000BD0F0 File Offset: 0x000BB2F0
		public float GetDamageOverTimeAggregate()
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.DamageOverTime;
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000BD128 File Offset: 0x000BB328
		public float GetMovementSpeedModifier()
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.SpeedProperties;
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x000BD160 File Offset: 0x000BB360
		public float GetAttackSpeedModifier()
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.AttackSpeedProperties;
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x000BD198 File Offset: 0x000BB398
		public float GetReloadSpeedModifier()
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.ReloadSpeedProperties;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000BD1D0 File Offset: 0x000BB3D0
		public float GetLanceSteadinessModifier()
		{
			bool flag = this._effectAggregate == null;
			if (flag)
			{
				this._effectAggregate = new StatusEffectComponent.EffectAggregate();
			}
			return this._effectAggregate.LanceSteadinessChance;
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000BD208 File Offset: 0x000BB408
		public float GetBaseValueForDrivenProperty(DrivenProperty property)
		{
			bool flag = this._baseValues == null;
			if (flag)
			{
				this._baseValues = new Dictionary<DrivenProperty, float>();
				this.SynchronizeBaseValues(false);
			}
			bool flag2 = !this._baseValues.ContainsKey(property);
			if (flag2)
			{
				throw new ArgumentException("The property was not defined in the status effect system", property.ToString());
			}
			return this._baseValues[property];
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000BD274 File Offset: 0x000BB474
		public List<string> GetTemporaryAttributes(bool retrieveDuplicates = false)
		{
			List<string> list = new List<string>();
			foreach (StatusEffect statusEffect in this._currentEffects.Keys)
			{
				foreach (string text in statusEffect.Template.TemporaryAttributes)
				{
					bool flag = retrieveDuplicates || !list.Contains(text);
					if (flag)
					{
						list.Add(text);
					}
				}
			}
			return list;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x000BD340 File Offset: 0x000BB540
		public int GetActiveEffectCount(string effectId)
		{
			return this._currentEffects.Keys.Count((StatusEffect effect) => effect.Template.StringID == effectId);
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x000BD37C File Offset: 0x000BB57C
		private void AddEffect(StatusEffect effect)
		{
			bool doNotAttachToAgentSkeleton = effect.Template.DoNotAttachToAgentSkeleton;
			StatusEffectComponent.EffectData effectData;
			if (doNotAttachToAgentSkeleton)
			{
				MatrixFrame identity = MatrixFrame.Identity;
				ParticleSystem particleSystem = ParticleSystem.CreateParticleSystemAttachedToEntity(effect.Template.ParticleId, this._dummyEntity, ref identity);
				bool rotation = effect.Template.Rotation;
				if (rotation)
				{
					this._dummyEntity.CreateAndAddScriptComponent("TORSpinner", true);
					this._dummyEntity.GetFirstScriptOfType<TORSpinner>().RotationSpeed = (float)effect.Template.RotationSpeed;
				}
				effectData = new StatusEffectComponent.EffectData(effect, new List<ParticleSystem> { particleSystem }, null);
				effectData.IsParticleAttachedToAgentSkeleton = false;
			}
			else
			{
				List<GameEntity> list2;
				List<ParticleSystem> list = TORParticleSystem.ApplyParticleToAgent(this.Agent, effect.Template.ParticleId, out list2, effect.Template.ParticleIntensity, effect.Template.ApplyToRootBoneOnly);
				effectData = new StatusEffectComponent.EffectData(effect, list, list2);
			}
			this._currentEffects.Add(effect, effectData);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x000BD468 File Offset: 0x000BB668
		private void CleanUp()
		{
			foreach (KeyValuePair<StatusEffect, StatusEffectComponent.EffectData> keyValuePair in this._currentEffects.ToList<KeyValuePair<StatusEffect, StatusEffectComponent.EffectData>>())
			{
				this.RemoveEffect(keyValuePair.Key);
			}
			this._currentEffects.Clear();
			this._effectAggregate = null;
			GameEntity dummyEntity = this._dummyEntity;
			if (dummyEntity != null)
			{
				dummyEntity.RemoveAllChildren();
			}
			GameEntity dummyEntity2 = this._dummyEntity;
			if (dummyEntity2 != null)
			{
				dummyEntity2.Remove(0);
			}
			this._dummyEntity = null;
			this._disabled = true;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x000BD514 File Offset: 0x000BB714
		public void Dispose()
		{
			this.CleanUp();
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x000BD520 File Offset: 0x000BB720
		public void RemoveStatusEffect(string StatusEffectID, StatusEffectComponent.EffectFlag flag = StatusEffectComponent.EffectFlag.Single)
		{
			bool flag2 = flag > StatusEffectComponent.EffectFlag.Single;
			if (flag2)
			{
				List<StatusEffect> list = this._currentEffects.Keys.Where((StatusEffect x) => x.Template.StringID.Contains(StatusEffectID)).ToList<StatusEffect>();
				foreach (StatusEffect statusEffect in list)
				{
					StatusEffectTemplate.EffectType type = statusEffect.Template.Type;
					bool flag3 = flag == StatusEffectComponent.EffectFlag.Enemy;
					if (flag3)
					{
						bool flag4 = type == StatusEffectTemplate.EffectType.DamageOverTime || (statusEffect.Template.BaseEffectValue < 0f && (type == StatusEffectTemplate.EffectType.DamageAmplification || type == StatusEffectTemplate.EffectType.ReloadSpeedManipulation || type == StatusEffectTemplate.EffectType.AttackSpeedManipulation || type == StatusEffectTemplate.EffectType.MovementManipulation));
						bool flag5 = flag4;
						if (flag5)
						{
							this.RemoveEffect(statusEffect);
						}
					}
					this.RemoveEffect(statusEffect);
				}
			}
			StatusEffect statusEffect2 = this._currentEffects.Keys.FirstOrDefault((StatusEffect x) => x.Template.StringID.Contains(StatusEffectID));
			bool flag6 = statusEffect2 == null;
			if (!flag6)
			{
				this.RemoveEffect(statusEffect2);
			}
		}

		// Token: 0x04000B51 RID: 2897
		private GameEntity _dummyEntity;

		// Token: 0x04000B52 RID: 2898
		private float _updateFrequency = 1f;

		// Token: 0x04000B53 RID: 2899
		private float _deltaSinceLastTick = MBRandom.RandomFloatRanged(0f, 0.1f);

		// Token: 0x04000B54 RID: 2900
		private Dictionary<StatusEffect, StatusEffectComponent.EffectData> _currentEffects;

		// Token: 0x04000B55 RID: 2901
		private StatusEffectComponent.EffectAggregate _effectAggregate;

		// Token: 0x04000B56 RID: 2902
		public bool ModifiedDrivenProperties;

		// Token: 0x04000B57 RID: 2903
		private bool _restoredBaseValues;

		// Token: 0x04000B58 RID: 2904
		private bool _initBaseValues;

		// Token: 0x04000B59 RID: 2905
		private bool _disabled;

		// Token: 0x04000B5A RID: 2906
		private Dictionary<DrivenProperty, float> _baseValues;

		// Token: 0x02000556 RID: 1366
		private class EffectData
		{
			// Token: 0x060024D9 RID: 9433 RVA: 0x000F0B01 File Offset: 0x000EED01
			public EffectData(StatusEffect effect, List<ParticleSystem> particles, List<GameEntity> entities)
			{
				this.Effect = effect;
				this.Particles = particles;
				this.Entities = entities;
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x060024DA RID: 9434 RVA: 0x000F0B2A File Offset: 0x000EED2A
			// (set) Token: 0x060024DB RID: 9435 RVA: 0x000F0B32 File Offset: 0x000EED32
			public List<ParticleSystem> Particles { get; set; }

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x060024DC RID: 9436 RVA: 0x000F0B3B File Offset: 0x000EED3B
			// (set) Token: 0x060024DD RID: 9437 RVA: 0x000F0B43 File Offset: 0x000EED43
			public List<GameEntity> Entities { get; set; }

			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x060024DE RID: 9438 RVA: 0x000F0B4C File Offset: 0x000EED4C
			// (set) Token: 0x060024DF RID: 9439 RVA: 0x000F0B54 File Offset: 0x000EED54
			public StatusEffect Effect { get; set; }

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x060024E0 RID: 9440 RVA: 0x000F0B5D File Offset: 0x000EED5D
			// (set) Token: 0x060024E1 RID: 9441 RVA: 0x000F0B65 File Offset: 0x000EED65
			public bool IsParticleAttachedToAgentSkeleton { get; set; } = true;
		}

		// Token: 0x02000557 RID: 1367
		private class EffectAggregate
		{
			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x060024E2 RID: 9442 RVA: 0x000F0B6E File Offset: 0x000EED6E
			// (set) Token: 0x060024E3 RID: 9443 RVA: 0x000F0B76 File Offset: 0x000EED76
			public float WindsOverTime { get; set; } = 0f;

			// Token: 0x17000422 RID: 1058
			// (get) Token: 0x060024E4 RID: 9444 RVA: 0x000F0B7F File Offset: 0x000EED7F
			// (set) Token: 0x060024E5 RID: 9445 RVA: 0x000F0B87 File Offset: 0x000EED87
			public float HealthOverTime { get; set; } = 0f;

			// Token: 0x17000423 RID: 1059
			// (get) Token: 0x060024E6 RID: 9446 RVA: 0x000F0B90 File Offset: 0x000EED90
			// (set) Token: 0x060024E7 RID: 9447 RVA: 0x000F0B98 File Offset: 0x000EED98
			public float DamageOverTime { get; set; } = 0f;

			// Token: 0x17000424 RID: 1060
			// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000F0BA1 File Offset: 0x000EEDA1
			public Dictionary<AttackTypeMask, float[]> DamageAmplifications { get; }

			// Token: 0x17000425 RID: 1061
			// (get) Token: 0x060024E9 RID: 9449 RVA: 0x000F0BA9 File Offset: 0x000EEDA9
			public Dictionary<AttackTypeMask, float[]> Resistances { get; }

			// Token: 0x060024EA RID: 9450 RVA: 0x000F0BB4 File Offset: 0x000EEDB4
			public EffectAggregate()
			{
				this.DamageAmplifications = new Dictionary<AttackTypeMask, float[]>();
				this.Resistances = new Dictionary<AttackTypeMask, float[]>();
				foreach (object obj in Enum.GetValues(typeof(AttackTypeMask)))
				{
					AttackTypeMask attackTypeMask = (AttackTypeMask)obj;
					this.DamageAmplifications.Add(attackTypeMask, new float[8]);
					this.Resistances.Add(attackTypeMask, new float[8]);
				}
			}

			// Token: 0x060024EB RID: 9451 RVA: 0x000F0C78 File Offset: 0x000EEE78
			public void AddEffect(KeyValuePair<StatusEffect, StatusEffectComponent.EffectData> effect)
			{
				StatusEffectTemplate template = effect.Key.Template;
				float baseEffectValue = template.BaseEffectValue;
				switch (template.Type)
				{
				case StatusEffectTemplate.EffectType.HealthOverTime:
					this.HealthOverTime += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.WindsOverTime:
					this.WindsOverTime += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.LanceSteadiness:
					this.LanceSteadinessChance += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.DamageOverTime:
					this.DamageOverTime += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.DamageAmplification:
					this.AddDamageAmplification(template.DamageType, template.AttackTypeMask, baseEffectValue);
					break;
				case StatusEffectTemplate.EffectType.Resistance:
					this.AddResistance(template.DamageType, template.AttackTypeMask, baseEffectValue);
					break;
				case StatusEffectTemplate.EffectType.MovementManipulation:
					this.SpeedProperties += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.AttackSpeedManipulation:
					this.AttackSpeedProperties += baseEffectValue;
					break;
				case StatusEffectTemplate.EffectType.ReloadSpeedManipulation:
					this.ReloadSpeedProperties += baseEffectValue;
					break;
				}
			}

			// Token: 0x060024EC RID: 9452 RVA: 0x000F0D7C File Offset: 0x000EEF7C
			private void AddResistance(DamageType damageType, AttackTypeMask attackMask, float value)
			{
				bool flag = attackMask.HasAnyFlag(AttackTypeMask.Ranged);
				if (flag)
				{
					this.Resistances[AttackTypeMask.Ranged][(int)damageType] += value;
				}
				bool flag2 = attackMask.HasAnyFlag(AttackTypeMask.Spell);
				if (flag2)
				{
					this.Resistances[AttackTypeMask.Spell][(int)damageType] += value;
				}
				bool flag3 = attackMask.HasAnyFlag(AttackTypeMask.Melee);
				if (flag3)
				{
					this.Resistances[AttackTypeMask.Melee][(int)damageType] += value;
				}
			}

			// Token: 0x060024ED RID: 9453 RVA: 0x000F0DF8 File Offset: 0x000EEFF8
			private void AddDamageAmplification(DamageType damageType, AttackTypeMask attackMask, float value)
			{
				bool flag = attackMask.HasAnyFlag(AttackTypeMask.Ranged);
				if (flag)
				{
					this.DamageAmplifications[AttackTypeMask.Ranged][(int)damageType] += value;
				}
				bool flag2 = attackMask.HasAnyFlag(AttackTypeMask.Spell);
				if (flag2)
				{
					this.DamageAmplifications[AttackTypeMask.Spell][(int)damageType] += value;
				}
				bool flag3 = attackMask.HasAnyFlag(AttackTypeMask.Melee);
				if (flag3)
				{
					this.DamageAmplifications[AttackTypeMask.Melee][(int)damageType] += value;
				}
			}

			// Token: 0x040016F9 RID: 5881
			public float SpeedProperties;

			// Token: 0x040016FA RID: 5882
			public float AttackSpeedProperties;

			// Token: 0x040016FB RID: 5883
			public float ReloadSpeedProperties;

			// Token: 0x040016FC RID: 5884
			public float LanceSteadinessChance;
		}

		// Token: 0x02000558 RID: 1368
		public enum EffectFlag
		{
			// Token: 0x040016FE RID: 5886
			Single,
			// Token: 0x040016FF RID: 5887
			All,
			// Token: 0x04001700 RID: 5888
			Enemy
		}
	}
}
