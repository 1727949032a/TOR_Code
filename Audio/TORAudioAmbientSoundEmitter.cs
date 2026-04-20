using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TOR_Core.Audio
{
	// Token: 0x020002CE RID: 718
	public class TORAudioAmbientSoundEmitter : ScriptComponentBehavior
	{
		// Token: 0x06001797 RID: 6039 RVA: 0x000CDD4E File Offset: 0x000CBF4E
		protected override void OnEditorInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x000CDD5D File Offset: 0x000CBF5D
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x000CDD60 File Offset: 0x000CBF60
		protected override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
			bool flag = !string.IsNullOrEmpty(this.AudioName);
			if (flag)
			{
				this._cachedSound = TORAudioManager.CreateSoundInstance(this.AudioName, true, 0f);
				bool flag2 = this._cachedSound != null;
				if (flag2)
				{
					this._cachedSound.Play();
				}
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000CDDC0 File Offset: 0x000CBFC0
		protected override void OnTick(float dt)
		{
			bool flag = this._cachedSound != null && this._cachedSound.IsLoaded;
			if (flag)
			{
				Vec3 lastFinalRenderCameraPosition = base.Scene.LastFinalRenderCameraPosition;
				Vec3 globalPosition = base.GameEntity.GlobalPosition;
				float length = (globalPosition - lastFinalRenderCameraPosition).Length;
				bool flag2 = length <= (float)this.Range;
				if (flag2)
				{
					float num = length / (float)this.Range;
					num = 1f - num;
					num = Math.Max(0f, num);
					this._cachedSound.CurrentVolume = num * (float)(this.MaxVolumePercent / 100);
				}
				else
				{
					this._cachedSound.CurrentVolume = 0f;
				}
			}
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x000CDE7E File Offset: 0x000CC07E
		protected override void OnEditorTick(float dt)
		{
			this.OnTick(dt);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x000CDE88 File Offset: 0x000CC088
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			bool flag = variableName == "LoadSound";
			if (flag)
			{
				this.DoLoadSound();
			}
			bool flag2 = variableName == "PlaySound";
			if (flag2)
			{
				this.DoPlaySound();
			}
			bool flag3 = variableName == "StopSound";
			if (flag3)
			{
				this.DoStopSound();
			}
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x000CDEE0 File Offset: 0x000CC0E0
		protected override void OnRemoved(int removeReason)
		{
			this.DoStopSound();
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x000CDEEC File Offset: 0x000CC0EC
		private void DoStopSound()
		{
			bool flag = this._cachedSound != null && this._cachedSound.IsPlaying;
			if (flag)
			{
				this._cachedSound.Remove();
			}
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x000CDF20 File Offset: 0x000CC120
		private void DoPlaySound()
		{
			bool flag = this._cachedSound != null && this._cachedSound.IsLoaded;
			if (flag)
			{
				this._cachedSound.Play();
			}
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x000CDF54 File Offset: 0x000CC154
		private void DoLoadSound()
		{
			this.DoStopSound();
			this._cachedSound = TORAudioManager.CreateSoundInstance(this.AudioName, true, 0f);
		}

		// Token: 0x04000CA8 RID: 3240
		public string AudioName;

		// Token: 0x04000CA9 RID: 3241
		public int Range = 25;

		// Token: 0x04000CAA RID: 3242
		public int MaxVolumePercent = 100;

		// Token: 0x04000CAB RID: 3243
		public SimpleButton LoadSound;

		// Token: 0x04000CAC RID: 3244
		public SimpleButton PlaySound;

		// Token: 0x04000CAD RID: 3245
		public SimpleButton StopSound;

		// Token: 0x04000CAE RID: 3246
		private CachedSoundInstance _cachedSound;
	}
}
