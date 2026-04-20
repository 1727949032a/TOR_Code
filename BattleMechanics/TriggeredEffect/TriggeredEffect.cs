using System;
using System.Collections.Generic;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect.Scripts;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x0200025A RID: 602
	public class TriggeredEffect : IDisposable
	{
		// Token: 0x060014AA RID: 5290 RVA: 0x000B9E5C File Offset: 0x000B805C
		public TriggeredEffect(TriggeredEffectTemplate template, bool isTemplateMutated = false)
		{
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x000B9E73 File Offset: 0x000B8073
		public float EffectRadius
		{
			get
			{
				return this._template.Radius;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x000B9E80 File Offset: 0x000B8080
		public string SummonedTroopId
		{
			get
			{
				return this._template.TroopIdToSummon;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x000B9E8D File Offset: 0x000B808D
		public float ImbuedStatusEffectDuration
		{
			get
			{
				return this._template.ImbuedStatusEffectDuration;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000B9E9A File Offset: 0x000B809A
		public List<string> StatusEffects
		{
			get
			{
				return this._template.ImbuedStatusEffects;
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x000B9EA8 File Offset: 0x000B80A8
		internal static void ProcessPendingDisposals(float currentMissionTime)
		{
			object pendingDisposeLock = TriggeredEffect._pendingDisposeLock;
			lock (pendingDisposeLock)
			{
				for (int i = TriggeredEffect._pendingDisposals.Count - 1; i >= 0; i--)
				{
					TriggeredEffect.PendingDisposal pendingDisposal = TriggeredEffect._pendingDisposals[i];
					bool flag2 = currentMissionTime < pendingDisposal.DisposeAtMissionTime;
					if (!flag2)
					{
						TriggeredEffect._pendingDisposals.RemoveAt(i);
						pendingDisposal.Effect.Dispose();
					}
				}
			}
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x000B9F40 File Offset: 0x000B8140
		internal static void ClearPendingDisposals(float currentMissionTime)
		{
			object pendingDisposeLock = TriggeredEffect._pendingDisposeLock;
			lock (pendingDisposeLock)
			{
				for (int i = TriggeredEffect._pendingDisposals.Count - 1; i >= 0; i--)
				{
					TriggeredEffect.PendingDisposal pendingDisposal = TriggeredEffect._pendingDisposals[i];
					TriggeredEffect._pendingDisposals.RemoveAt(i);
					pendingDisposal.Effect.Dispose();
				}
			}
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x000B9FC8 File Offset: 0x000B81C8
		public void Trigger(Vec3 position, Vec3 normal, Agent triggererAgent, AbilityTemplate originAbilityTemplate = null, MBList<Agent> targets = null, int castId = -1)
		{
			bool flag = this._template == null || !triggererAgent.IsActive();
			if (!flag)
			{
				float num = 1f;
				float num2 = this._template.ImbuedStatusEffectDuration;
				float num3 = this._template.Radius;
				bool flag2 = Game.Current.GameType is Campaign && originAbilityTemplate != null;
				if (flag2)
				{
					TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
					CharacterObject characterObject;
					bool flag3;
					if (abilityModel != null)
					{
						characterObject = triggererAgent.Character as CharacterObject;
						flag3 = characterObject != null;
					}
					else
					{
						flag3 = false;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						num = abilityModel.GetSkillEffectivenessForAbilityDamage(characterObject, originAbilityTemplate);
						num2 = abilityModel.CalculateStatusEffectDurationForAbility(characterObject, originAbilityTemplate, num2);
						num3 = abilityModel.CalculateRadiusForAbility(characterObject, originAbilityTemplate, num3);
					}
				}
				bool flag5 = targets == null && triggererAgent != null;
				if (flag5)
				{
					targets = new MBList<Agent>();
					bool flag6 = this._template.TargetType == TargetType.Self;
					if (flag6)
					{
						targets.Add(triggererAgent);
					}
					else
					{
						bool flag7 = this._template.TargetType == TargetType.Enemy;
						if (flag7)
						{
							targets = Mission.Current.GetNearbyEnemyAgents(position.AsVec2, num3, triggererAgent.Team, targets);
						}
						else
						{
							bool flag8 = this._template.TargetType == TargetType.Friendly;
							if (flag8)
							{
								targets = Mission.Current.GetNearbyAllyAgents(position.AsVec2, num3, triggererAgent.Team, targets);
							}
							else
							{
								bool flag9 = this._template.TargetType == TargetType.All;
								if (flag9)
								{
									targets = Mission.Current.GetNearbyAgents(position.AsVec2, num3, targets);
								}
							}
						}
					}
				}
				bool flag10 = this._template.DamageAmount > 0;
				if (flag10)
				{
					TORMissionHelper.DamageAgents(targets, (int)((float)this._template.DamageAmount * (1f - this._template.DamageVariance) * num), (int)((float)this._template.DamageAmount * (1f + this._template.DamageVariance)), triggererAgent, this._template.TargetType, this._template, this._template.DamageType, this._template.HasShockWave, position, originAbilityTemplate, castId);
				}
				else
				{
					bool flag11 = this._template.DamageAmount < 0;
					if (flag11)
					{
						TORMissionHelper.HealAgents(targets, (int)((float)(-(float)this._template.DamageAmount) * (1f - this._template.DamageVariance) * num), (int)((float)(-(float)this._template.DamageAmount) * (1f + this._template.DamageVariance)), triggererAgent, this._template.TargetType, originAbilityTemplate, castId);
					}
				}
				bool flag12 = this._template.AssociatedStatusEffects != null && this._template.AssociatedStatusEffects.Count > 0;
				if (flag12)
				{
					Mission mission = Mission.Current;
					AbilityManagerMissionLogic abilityManagerMissionLogic = ((mission != null) ? mission.GetMissionBehavior<AbilityManagerMissionLogic>() : null);
					foreach (StatusEffectTemplate statusEffectTemplate in this._template.AssociatedStatusEffects)
					{
						CharacterObject characterObject2 = triggererAgent.Character as CharacterObject;
						bool flag13 = characterObject2 != null && characterObject2.GetPerkValue(TORPerks.Spellcraft.ArcaneLink) && statusEffectTemplate.IsBuffEffect && (this._template.TargetType == TargetType.Friendly || this._template.TargetType == TargetType.FriendlyHero);
						if (flag13)
						{
							bool flag14 = !targets.Contains(triggererAgent);
							if (flag14)
							{
								targets.Add(triggererAgent);
							}
						}
						TORMissionHelper.ApplyStatusEffectToAgents(targets, statusEffectTemplate.StringID, triggererAgent, num2, true, this._isTemplateMutated, -1);
						bool flag15 = castId >= 0 && abilityManagerMissionLogic != null;
						if (flag15)
						{
							int num4 = (int)num2;
							int num5 = (int)((float)num4 * statusEffectTemplate.BaseEffectValue);
							foreach (Agent agent in targets)
							{
								bool flag16 = agent == null;
								if (!flag16)
								{
									abilityManagerMissionLogic.BookSpellStatusEffect(castId, agent);
									bool flag17 = statusEffectTemplate.Type == StatusEffectTemplate.EffectType.DamageOverTime;
									if (flag17)
									{
										abilityManagerMissionLogic.BookSpellDamage(castId, agent, num5, 0, statusEffectTemplate.DamageType);
									}
									else
									{
										bool flag18 = statusEffectTemplate.Type == StatusEffectTemplate.EffectType.HealthOverTime;
										if (flag18)
										{
											abilityManagerMissionLogic.BookSpellHealing(castId, agent, num5);
										}
									}
								}
							}
							abilityManagerMissionLogic.ExtendSessionCollectTime(castId, num2);
						}
					}
				}
				bool doNotAlignParticleEffectPrefabOnImpact = this._template.DoNotAlignParticleEffectPrefabOnImpact;
				if (doNotAlignParticleEffectPrefabOnImpact)
				{
					Vec3 vec = new Vec3(position.x, position.y, position.z - 5f, -1f);
					using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
					{
						float num6;
						Mission.Current.Scene.RayCastForClosestEntityOrTerrain(position, vec, out num6, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForAgent);
						bool flag19 = num6 >= 1E-07f;
						if (flag19)
						{
							position = new Vec3(position.x, position.y, position.z - num6, -1f);
						}
					}
					normal = Vec3.Forward;
				}
				this.SpawnVisuals(position, normal);
				this.PlaySound(position);
				this.TriggerScript(position, triggererAgent, targets, num2);
				bool flag20 = this._sound != null;
				if (flag20)
				{
					float num7 = ((this._template.SoundEffectLength > 0f) ? this._template.SoundEffectLength : 2f);
					object pendingDisposeLock = TriggeredEffect._pendingDisposeLock;
					lock (pendingDisposeLock)
					{
						TriggeredEffect._pendingDisposals.Add(new TriggeredEffect.PendingDisposal(this, Mission.Current.CurrentTime + num7));
					}
				}
				else
				{
					this.Dispose();
				}
			}
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x000BA5E4 File Offset: 0x000B87E4
		private void SpawnVisuals(Vec3 position, Vec3 normal)
		{
			TriggeredEffectTemplate template = this._template;
			string text;
			if (template == null)
			{
				text = null;
			}
			else
			{
				string burstParticleEffectPrefab = template.BurstParticleEffectPrefab;
				text = ((burstParticleEffectPrefab != null) ? burstParticleEffectPrefab.Trim() : null);
			}
			string text2 = text;
			bool flag = !string.IsNullOrEmpty(text2) && text2 != "none";
			if (flag)
			{
				GameEntity gameEntity = GameEntity.CreateEmpty(Mission.Current.Scene, true, true, true);
				MatrixFrame identity = MatrixFrame.Identity;
				ParticleSystem.CreateParticleSystemAttachedToEntity(text2, gameEntity, ref identity);
				Mat3 mat = Mat3.CreateMat3WithForward(in normal);
				MatrixFrame matrixFrame = new MatrixFrame(in mat, in position);
				gameEntity.SetGlobalFrame(in matrixFrame, true);
				gameEntity.FadeOut(this._template.SoundEffectLength, true);
			}
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x000BA684 File Offset: 0x000B8884
		private void PlaySound(Vec3 position)
		{
			bool flag = this._template == null;
			if (!flag)
			{
				string text = this._template.SoundEffectId;
				bool flag2 = string.IsNullOrWhiteSpace(text);
				if (!flag2)
				{
					text = text.Trim();
					bool flag3 = text == "none";
					if (!flag3)
					{
						int eventIdFromString = SoundEvent.GetEventIdFromString(text);
						bool flag4 = eventIdFromString < 0;
						if (flag4)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								"[TOR] Missing sound event '",
								text,
								"' for triggered effect '",
								this._template.StringID,
								"'."
							}));
						}
						this._soundIndex = eventIdFromString;
						this._sound = SoundEvent.CreateEvent(this._soundIndex, Mission.Current.Scene);
						SoundEvent sound = this._sound;
						if (sound != null)
						{
							sound.PlayInPosition(position);
						}
					}
				}
			}
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x000BA760 File Offset: 0x000B8960
		private void TriggerScript(Vec3 position, Agent triggerer, IEnumerable<Agent> triggeredAgents, float duration)
		{
			TriggeredEffectTemplate template = this._template;
			string text;
			if (template == null)
			{
				text = null;
			}
			else
			{
				string scriptNameToTrigger = template.ScriptNameToTrigger;
				text = ((scriptNameToTrigger != null) ? scriptNameToTrigger.Trim() : null);
			}
			string text2 = text;
			bool flag = !string.IsNullOrEmpty(text2) && text2 != "none";
			if (flag)
			{
				try
				{
					Type type = Type.GetType(text2, false);
					bool flag2 = type == null;
					if (flag2)
					{
						TORCommon.Log("Tried to spawn TriggeredScript: " + text2 + ", but type couldnt be resolved.", LogLevel.Error);
					}
					else
					{
						object obj = Activator.CreateInstance(type);
						bool flag3 = obj is PrefabSpawnerScript;
						if (flag3)
						{
							PrefabSpawnerScript prefabSpawnerScript = obj as PrefabSpawnerScript;
							prefabSpawnerScript.OnInit(this._template.SpawnPrefabName);
						}
						else
						{
							bool flag4 = obj is AnvilOfDoomSpawnerScript;
							if (flag4)
							{
								AnvilOfDoomSpawnerScript anvilOfDoomSpawnerScript = obj as AnvilOfDoomSpawnerScript;
								anvilOfDoomSpawnerScript.OnInit(this._template.SpawnPrefabName);
							}
							else
							{
								bool flag5 = obj is SummonScript && this._template.TroopIdToSummon != "none";
								if (flag5)
								{
									SummonScript summonScript = obj as SummonScript;
									summonScript.OnInit(this._template.TroopIdToSummon, this._template.NumberToSummon);
								}
							}
						}
						bool flag6 = obj is ITriggeredScript;
						if (flag6)
						{
							ITriggeredScript triggeredScript = obj as ITriggeredScript;
							triggeredScript.OnTrigger(position, triggerer, triggeredAgents, duration);
						}
					}
				}
				catch (Exception)
				{
					TORCommon.Log("Tried to spawn TriggeredScript: " + text2 + ", but failed.", LogLevel.Error);
				}
			}
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x000BA8FC File Offset: 0x000B8AFC
		public void Dispose()
		{
			this.CleanUp();
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x000BA906 File Offset: 0x000B8B06
		private void CleanUp()
		{
			SoundEvent sound = this._sound;
			if (sound != null)
			{
				sound.Release();
			}
			this._sound = null;
			this._soundIndex = -1;
			this._template = null;
		}

		// Token: 0x04000B30 RID: 2864
		private TriggeredEffectTemplate _template = template;

		// Token: 0x04000B31 RID: 2865
		private int _soundIndex;

		// Token: 0x04000B32 RID: 2866
		private SoundEvent _sound;

		// Token: 0x04000B33 RID: 2867
		private readonly bool _isTemplateMutated = isTemplateMutated;

		// Token: 0x04000B34 RID: 2868
		private static readonly object _pendingDisposeLock = new object();

		// Token: 0x04000B35 RID: 2869
		private static readonly List<TriggeredEffect.PendingDisposal> _pendingDisposals = new List<TriggeredEffect.PendingDisposal>();

		// Token: 0x02000541 RID: 1345
		private struct PendingDisposal
		{
			// Token: 0x0600249B RID: 9371 RVA: 0x000F07D3 File Offset: 0x000EE9D3
			public PendingDisposal(TriggeredEffect effect, float disposeAtMissionTime)
			{
				this.Effect = effect;
				this.DisposeAtMissionTime = disposeAtMissionTime;
			}

			// Token: 0x040016C5 RID: 5829
			public TriggeredEffect Effect;

			// Token: 0x040016C6 RID: 5830
			public float DisposeAtMissionTime;
		}
	}
}
