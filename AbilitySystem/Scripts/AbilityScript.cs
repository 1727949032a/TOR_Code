using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem.Scripts
{
	// Token: 0x020002FF RID: 767
	public abstract class AbilityScript : ScriptComponentBehavior
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000D8014 File Offset: 0x000D6214
		public Agent CasterAgent
		{
			get
			{
				return this._casterAgent;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x000D801C File Offset: 0x000D621C
		public int CastID
		{
			get
			{
				return this._castId;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x000D8024 File Offset: 0x000D6224
		public MBReadOnlyList<Agent> ExplicitTargetAgents
		{
			get
			{
				bool flag = this._targetAgents == null;
				MBReadOnlyList<Agent> mbreadOnlyList;
				if (flag)
				{
					mbreadOnlyList = new MBReadOnlyList<Agent>();
				}
				else
				{
					mbreadOnlyList = new MBReadOnlyList<Agent>(this._targetAgents);
				}
				return mbreadOnlyList;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x000D8056 File Offset: 0x000D6256
		public Ability Ability
		{
			get
			{
				return this._ability;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000D805E File Offset: 0x000D625E
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x000D8066 File Offset: 0x000D6266
		public bool IsFading { get; private set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x000D8070 File Offset: 0x000D6270
		public Vec3 CurrentGlobalPosition
		{
			get
			{
				return base.GameEntity.GetGlobalFrame().origin;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000D8090 File Offset: 0x000D6290
		public Vec3 LastFrameGlobalPosition
		{
			get
			{
				return this._previousFrameOrigin;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x000D8098 File Offset: 0x000D6298
		public bool HasTickedOnce
		{
			get
			{
				return this._hasTickedOnce;
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x000D80A0 File Offset: 0x000D62A0
		public void SetTargetSeeking(Target target, SeekerParameters parameters)
		{
			this._controller = new SeekerController(target, parameters);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000D80AF File Offset: 0x000D62AF
		public void SetCasterAgent(Agent agent)
		{
			this._casterAgent = agent;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000D80B8 File Offset: 0x000D62B8
		public void SetExplicitTargetAgents(MBList<Agent> agents)
		{
			this._targetAgents = agents;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000D80C1 File Offset: 0x000D62C1
		protected override bool MovesEntity()
		{
			return true;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000D80C4 File Offset: 0x000D62C4
		protected virtual bool ShouldMove()
		{
			return this._ability.Template.AbilityEffectType == AbilityEffectType.Missile || this._ability.Template.AbilityEffectType == AbilityEffectType.SeekerMissile || this._ability.Template.AbilityEffectType == AbilityEffectType.Vortex || this._ability.Template.AbilityEffectType == AbilityEffectType.Wind;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x000D8125 File Offset: 0x000D6325
		private bool IsSingleTarget()
		{
			return this._ability.Template.AbilityTargetType == AbilityTargetType.SingleAlly || this._ability.Template.AbilityTargetType == AbilityTargetType.SingleEnemy;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000D8150 File Offset: 0x000D6350
		protected override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000D8160 File Offset: 0x000D6360
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000D8174 File Offset: 0x000D6374
		public virtual void Initialize(Ability ability, ref GameEntity entity)
		{
			this._ability = ability;
			this._entity = entity;
			string soundEffectToPlay = this._ability.Template.SoundEffectToPlay;
			string text = ((soundEffectToPlay != null) ? soundEffectToPlay.Trim() : null);
			bool flag = !string.IsNullOrEmpty(text) && text != "none";
			if (flag)
			{
				this._soundIndex = SoundEvent.GetEventIdFromString(text);
				bool flag2 = this._soundIndex < 0;
				if (flag2)
				{
					TORCommon.Log(string.Concat(new string[]
					{
						"Sound effect '",
						text,
						"' not found for ability '",
						this._ability.Template.StringID,
						"'."
					}), LogLevel.Warn);
				}
				this._sound = SoundEvent.CreateEvent(this._soundIndex, base.Scene);
			}
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000D8241 File Offset: 0x000D6441
		protected virtual void OnBeforeTick(float dt)
		{
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000D8244 File Offset: 0x000D6444
		protected virtual void OnAfterTick(float dt)
		{
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000D8248 File Offset: 0x000D6448
		protected sealed override void OnTick(float dt)
		{
			bool flag = Mission.Current.CurrentState != Mission.State.Continuing || Mission.Current.MissionEnded || Mission.Current.IsMissionEnding || Mission.Current.MissionIsEnding;
			if (flag)
			{
				this.Stop();
			}
			else
			{
				bool flag2 = this._ability == null;
				if (!flag2)
				{
					this.OnBeforeTick(dt);
					this._timeSinceLastTick += dt;
					this.UpdateLifeTime(dt);
					bool isFading = this.IsFading;
					if (!isFading)
					{
						MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame();
						bool flag3 = this._controller != null;
						if (flag3)
						{
							matrixFrame = this._controller.CalculateRotatedFrame(matrixFrame, dt);
						}
						this.UpdateSound(matrixFrame.origin);
						bool flag4 = this._ability.Template.TriggerType == TriggerType.OnCollision && this.CollidedWithAgent();
						if (flag4)
						{
							this.HandleCollision(matrixFrame.origin, matrixFrame.origin.NormalizedCopy());
						}
						else
						{
							bool flag5 = this._ability.Template.TriggerType == TriggerType.EveryTick && !this._hasTriggered;
							if (flag5)
							{
								this.TriggerEffects(matrixFrame.origin, matrixFrame.origin.NormalizedCopy());
							}
							else
							{
								bool flag6 = this._ability.Template.TriggerType == TriggerType.EveryTick && this._timeSinceLastTick > this._ability.Template.TickInterval;
								if (flag6)
								{
									this._timeSinceLastTick = 0f;
									this.TriggerEffects(matrixFrame.origin, matrixFrame.origin.NormalizedCopy());
								}
								else
								{
									bool flag7 = this._ability.Template.TriggerType == TriggerType.TickOnce && this._abilityLife > this._ability.Template.TickInterval && !this._hasTriggered;
									if (flag7)
									{
										Vec3 vec = matrixFrame.origin;
										Vec3 vec2 = matrixFrame.origin.NormalizedCopy();
										bool flag8 = this._ability.Template.AbilityEffectType == AbilityEffectType.Blast;
										if (flag8)
										{
											vec = matrixFrame.Advance(this._ability.Template.Offset).origin;
											vec2 = matrixFrame.rotation.f.NormalizedCopy();
										}
										this.TriggerEffects(vec, vec2);
									}
								}
							}
							this._hasTickedOnce = true;
							bool flag9 = this.ShouldMove();
							if (flag9)
							{
								this.UpdatePosition(matrixFrame, dt);
							}
							this.OnAfterTick(dt);
							bool lifeTimeExpired = this._lifeTimeExpired;
							if (lifeTimeExpired)
							{
								this.Stop();
							}
						}
					}
				}
			}
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000D84E0 File Offset: 0x000D66E0
		private void UpdatePosition(MatrixFrame frame, float dt)
		{
			this._previousFrameOrigin = frame.origin;
			MatrixFrame nextGlobalFrame = this.GetNextGlobalFrame(frame, dt);
			base.GameEntity.SetGlobalFrame(in nextGlobalFrame, true);
			using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
			{
				PhysicsShape bodyShape = base.GameEntity.GetBodyShape();
				if (bodyShape != null)
				{
					bodyShape.ManualInvalidate();
				}
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000D855C File Offset: 0x000D675C
		protected virtual MatrixFrame GetNextGlobalFrame(MatrixFrame oldFrame, float dt)
		{
			return oldFrame.Advance(this._ability.Template.BaseMovementSpeed * dt);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000D8588 File Offset: 0x000D6788
		private void UpdateLifeTime(float dt)
		{
			bool flag = this._abilityLife < 0f;
			if (flag)
			{
				this._abilityLife = 0f;
			}
			else
			{
				this._abilityLife += dt;
			}
			bool flag2 = this._ability != null;
			if (flag2)
			{
				bool flag3 = this._abilityLife > this._ability.Template.Duration + this._additionalDuration && !this.IsFading;
				if (flag3)
				{
					this._lifeTimeExpired = true;
				}
			}
			bool flag4 = this._abilityLife > this._minArmingTimeForCollision;
			if (flag4)
			{
				this._canCollide = true;
			}
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000D8624 File Offset: 0x000D6824
		public void ExtendLifeTime(float time)
		{
			this._additionalDuration += time;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000D8638 File Offset: 0x000D6838
		private void UpdateSound(Vec3 position)
		{
			bool flag = this._sound != null;
			if (flag)
			{
				this._sound.SetPosition(position);
				bool flag2 = this.IsSoundPlaying();
				if (!flag2)
				{
					bool flag3 = !this._soundStarted;
					if (flag3)
					{
						this._sound.Play();
						this._soundStarted = true;
					}
					else
					{
						bool shouldSoundLoopOverDuration = this._ability.Template.ShouldSoundLoopOverDuration;
						if (shouldSoundLoopOverDuration)
						{
							this._sound.Play();
						}
						else
						{
							this._sound.Release();
							this._sound = null;
						}
					}
				}
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000D86D0 File Offset: 0x000D68D0
		private bool IsSoundPlaying()
		{
			return this._sound != null && this._sound.IsValid && this._sound.IsPlaying();
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000D8708 File Offset: 0x000D6908
		protected virtual bool CollidedWithAgent()
		{
			bool flag = !this._canCollide;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float collisionRadius = this._ability.Template.Radius + 1f;
				MBList<Agent> mblist = new MBList<Agent>();
				mblist = Mission.Current.GetNearbyAgents(base.GameEntity.GetGlobalFrame().origin.AsVec2, collisionRadius, mblist);
				flag2 = mblist.Any((Agent agent) => agent != this._casterAgent && Math.Abs(this.GameEntity.GetGlobalFrame().origin.Z - agent.Position.Z) < collisionRadius);
			}
			return flag2;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000D879C File Offset: 0x000D699C
		protected sealed override void OnPhysicsCollision(ref PhysicsContact contact, WeakGameEntity entity0, WeakGameEntity entity1, bool isFirstShape)
		{
			bool flag = this._ability.Template.TriggerType == TriggerType.OnCollision && this._canCollide;
			if (flag)
			{
				this.HandleCollision(contact.ContactPair0.Contact0.Position, contact.ContactPair0.Contact0.Normal);
			}
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000D87F4 File Offset: 0x000D69F4
		protected virtual void HandleCollision(Vec3 position, Vec3 normal)
		{
			bool flag = !this._hasTickedOnce;
			if (!flag)
			{
				bool flag2 = !this._hasCollided && position.IsValid && position.IsNonZero;
				if (flag2)
				{
					this.TriggerEffects(position, normal);
					this._hasCollided = true;
					this.Stop();
				}
			}
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000D884C File Offset: 0x000D6A4C
		private void TriggerEffects(Vec3 position, Vec3 normal)
		{
			this.EnsureSpellSession();
			List<TriggeredEffect> effectsToTrigger = this.GetEffectsToTrigger();
			foreach (TriggeredEffect triggeredEffect in effectsToTrigger)
			{
				bool flag = triggeredEffect != null;
				if (flag)
				{
					bool flag2 = this._ability.Template.AbilityTargetType == AbilityTargetType.Self;
					if (flag2)
					{
						triggeredEffect.Trigger(position, normal, this._casterAgent, this._ability.Template, new MBList<Agent> { this._casterAgent }, this._castId);
					}
					else
					{
						bool flag3 = this._targetAgents != null && this._targetAgents.Count<Agent>() > 0;
						if (flag3)
						{
							triggeredEffect.Trigger(position, normal, this._casterAgent, this._ability.Template, this._targetAgents.ToMBList<Agent>(), this._castId);
						}
						else
						{
							triggeredEffect.Trigger(position, normal, this._casterAgent, this._ability.Template, null, this._castId);
						}
					}
				}
			}
			this._hasTriggered = true;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000D8980 File Offset: 0x000D6B80
		private void EnsureSpellSession()
		{
			bool flag = this._castId >= 0 || this._casterAgent == null || this._ability == null;
			if (!flag)
			{
				Mission mission = Mission.Current;
				AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
				bool flag2 = abilityManagerMissionLogic != null;
				if (flag2)
				{
					this._castId = abilityManagerMissionLogic.CreateSpellSession(this._casterAgent, this._ability.Template);
				}
			}
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000D89EC File Offset: 0x000D6BEC
		protected virtual List<TriggeredEffect> GetEffectsToTrigger()
		{
			List<TriggeredEffect> list = new List<TriggeredEffect>();
			bool flag = this._ability == null;
			List<TriggeredEffect> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				foreach (TriggeredEffectTemplate triggeredEffectTemplate in this._ability.Template.AssociatedTriggeredEffectTemplates)
				{
					list.Add(new TriggeredEffect(triggeredEffectTemplate, false));
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000D8A74 File Offset: 0x000D6C74
		protected sealed override void OnRemoved(int removeReason)
		{
			bool flag = this._castId >= 0;
			if (flag)
			{
				Mission mission = Mission.Current;
				AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
				if (abilityManagerMissionLogic != null)
				{
					abilityManagerMissionLogic.CollectSpellSession(this._castId);
				}
				this._castId = -1;
			}
			this.OnBeforeRemoved(removeReason);
			SoundEvent sound = this._sound;
			if (sound != null)
			{
				sound.Release();
			}
			this._sound = null;
			this._ability = null;
			this._entity = null;
			this._casterAgent = null;
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x000D8AF5 File Offset: 0x000D6CF5
		protected virtual void OnBeforeRemoved(int removeReason)
		{
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x000D8AF8 File Offset: 0x000D6CF8
		public void Stop()
		{
			bool isFading = this.IsFading;
			if (!isFading)
			{
				bool flag = base.GameEntity != null && this.Ability.Template.TriggerType == TriggerType.OnStop;
				if (flag)
				{
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					this.TriggerEffects(globalFrame.origin, globalFrame.origin.NormalizedCopy());
				}
				this.IsFading = true;
				GameEntity entity = this._entity;
				if (entity != null)
				{
					entity.FadeOut(0.05f, true);
				}
			}
		}

		// Token: 0x04000DF4 RID: 3572
		private Ability _ability;

		// Token: 0x04000DF5 RID: 3573
		private int _soundIndex = -1;

		// Token: 0x04000DF6 RID: 3574
		private SoundEvent _sound;

		// Token: 0x04000DF7 RID: 3575
		private Agent _casterAgent;

		// Token: 0x04000DF8 RID: 3576
		private float _abilityLife = -1f;

		// Token: 0x04000DF9 RID: 3577
		private float _timeSinceLastTick = 0f;

		// Token: 0x04000DFA RID: 3578
		private bool _hasCollided;

		// Token: 0x04000DFB RID: 3579
		private bool _hasTickedOnce;

		// Token: 0x04000DFC RID: 3580
		private bool _hasTriggered;

		// Token: 0x04000DFD RID: 3581
		private float _minArmingTimeForCollision = 0.1f;

		// Token: 0x04000DFE RID: 3582
		private bool _canCollide;

		// Token: 0x04000DFF RID: 3583
		private SeekerController _controller;

		// Token: 0x04000E00 RID: 3584
		private bool _soundStarted;

		// Token: 0x04000E01 RID: 3585
		private MBList<Agent> _targetAgents;

		// Token: 0x04000E02 RID: 3586
		private float _additionalDuration = 0f;

		// Token: 0x04000E03 RID: 3587
		private Vec3 _previousFrameOrigin = Vec3.Zero;

		// Token: 0x04000E04 RID: 3588
		private bool _lifeTimeExpired;

		// Token: 0x04000E05 RID: 3589
		private GameEntity _entity;

		// Token: 0x04000E06 RID: 3590
		private int _castId = -1;
	}
}
