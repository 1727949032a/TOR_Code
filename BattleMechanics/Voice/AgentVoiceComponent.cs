using System;
using System.Collections.Generic;
using NLog;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Voice
{
	// Token: 0x02000286 RID: 646
	public class AgentVoiceComponent : AgentComponent
	{
		// Token: 0x06001599 RID: 5529 RVA: 0x000BEAFF File Offset: 0x000BCCFF
		public AgentVoiceComponent(Agent agent)
			: base(agent)
		{
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x000BEB3C File Offset: 0x000BCD3C
		public void SetWantsToPlayVoiceWithDelay(SkinVoiceManager.SkinVoiceType voiceType, float delay)
		{
			this._wantsToPlayVoice = true;
			this._wantsToPlayVoiceType = voiceType;
			this._lastPlayVoiceStartTime = MissionTime.Now;
			this._playbackDelay = delay + MBRandom.RandomFloatRanged(0f, 0.5f);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x000BEB70 File Offset: 0x000BCD70
		public override void OnTick(float dt)
		{
			bool flag = this._wantsToPlayVoice && this._lastPlayVoiceStartTime.ToSeconds + (double)this._playbackDelay < MissionTime.Now.ToSeconds;
			if (flag)
			{
				bool flag2 = this.Agent == null;
				if (flag2)
				{
					TORCommon.Log("AgentVoiceComponent : agent is null.", LogLevel.Warn);
				}
				this._wantsToPlayVoice = false;
				try
				{
					bool flag3 = this.Agent.IsHuman && this.Agent.IsActive() && this.Agent.Health > 1f;
					if (flag3)
					{
						this.PlayVoice(this._wantsToPlayVoiceType);
					}
				}
				catch (Exception ex)
				{
					TORCommon.Log("AgentVoiceComponent.OnTickAsAI : error while attempting to play voice. Error: " + ex.Message, LogLevel.Error);
				}
			}
			this._soundsToRemove.Clear();
			foreach (KeyValuePair<int, SoundEvent> keyValuePair in this._activeSounds)
			{
				bool flag4 = !keyValuePair.Value.IsValid || !keyValuePair.Value.IsPlaying();
				if (flag4)
				{
					this._soundsToRemove.Add(keyValuePair.Key);
				}
				else
				{
					bool flag5 = keyValuePair.Value.IsPlaying();
					if (flag5)
					{
						keyValuePair.Value.SetPosition(this.Agent.Position);
					}
				}
			}
			foreach (int num in this._soundsToRemove)
			{
				SoundEvent soundEvent = this._activeSounds[num];
				if (soundEvent != null)
				{
					soundEvent.Release();
				}
				this._activeSounds.Remove(num);
			}
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x000BED74 File Offset: 0x000BCF74
		public override void OnAgentRemoved()
		{
			this.CleanUp();
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x000BED7E File Offset: 0x000BCF7E
		public override void OnComponentRemoved()
		{
			this.CleanUp();
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x000BED88 File Offset: 0x000BCF88
		private void CleanUp()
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

		// Token: 0x0600159F RID: 5535 RVA: 0x000BEE18 File Offset: 0x000BD018
		private void PlayVoice(SkinVoiceManager.SkinVoiceType voiceType)
		{
			bool flag = this.Agent.IsFemale || !TORConfig.UseAlternativeVoiceManager;
			if (flag)
			{
				this.Agent.MakeVoice(voiceType, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
			}
			else
			{
				this.PlayVoiceNonVanilla(voiceType);
			}
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x000BEE60 File Offset: 0x000BD060
		public void PlayVoiceNonVanilla(SkinVoiceManager.SkinVoiceType voiceType)
		{
			bool flag = this.Agent == null || !this.Agent.IsActive() || Mission.Current == null;
			if (!flag)
			{
				try
				{
					string text = TORVoiceManager.Instance.GetVoiceToPlay(this.Agent, voiceType);
					bool flag2 = string.IsNullOrWhiteSpace(text);
					if (flag2)
					{
						TORCommon.Log("VoiceManager: No voice definition found for agent race/character", LogLevel.Warn);
					}
					else
					{
						text = text.Trim();
						bool flag3 = text.Equals("none", StringComparison.OrdinalIgnoreCase);
						if (!flag3)
						{
							this.PlaySound(text);
						}
					}
				}
				catch (Exception ex)
				{
					TORCommon.Log("VoiceManager.PlayAgentVoice: Error playing voice. " + ex.Message, LogLevel.Error);
				}
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x000BEF1C File Offset: 0x000BD11C
		private void PlaySound(string soundDef)
		{
			bool flag = string.IsNullOrWhiteSpace(soundDef);
			if (!flag)
			{
				soundDef = soundDef.Trim();
				bool flag2 = soundDef.Equals("none", StringComparison.OrdinalIgnoreCase);
				if (!flag2)
				{
					int eventIdFromString = SoundEvent.GetEventIdFromString(soundDef);
					bool flag3 = eventIdFromString < 0;
					if (flag3)
					{
						string[] array = new string[5];
						array[0] = "[TOR] Missing voice sound event '";
						array[1] = soundDef;
						array[2] = "' for agent '";
						int num = 3;
						Agent agent = this.Agent;
						string text;
						if (agent == null)
						{
							text = null;
						}
						else
						{
							BasicCharacterObject character = agent.Character;
							text = ((character != null) ? character.StringId : null);
						}
						array[num] = text ?? "null";
						array[4] = "'.";
						throw new InvalidOperationException(string.Concat(array));
					}
					SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Current.Scene);
					bool flag4 = !soundEvent.IsNullSoundEvent();
					if (flag4)
					{
						soundEvent.PlayInPosition(this.Agent.Position);
						this._activeSounds.Add(soundEvent.GetSoundId(), soundEvent);
					}
					else if (soundEvent != null)
					{
						soundEvent.Release();
					}
				}
			}
		}

		// Token: 0x04000B8C RID: 2956
		private MissionTime _lastPlayVoiceStartTime;

		// Token: 0x04000B8D RID: 2957
		private float _playbackDelay = 0.9f;

		// Token: 0x04000B8E RID: 2958
		private bool _wantsToPlayVoice = false;

		// Token: 0x04000B8F RID: 2959
		private SkinVoiceManager.SkinVoiceType _wantsToPlayVoiceType = SkinVoiceManager.VoiceType.Idle;

		// Token: 0x04000B90 RID: 2960
		private readonly Dictionary<int, SoundEvent> _activeSounds = new Dictionary<int, SoundEvent>();

		// Token: 0x04000B91 RID: 2961
		private readonly List<int> _soundsToRemove = new List<int>();
	}
}
