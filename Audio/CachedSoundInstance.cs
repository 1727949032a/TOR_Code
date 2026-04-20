using System;
using System.Linq;
using NAudio.Wave;

namespace TOR_Core.Audio
{
	// Token: 0x020002CD RID: 717
	public class CachedSoundInstance : IDisposable, ISampleProvider
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x000CDA9F File Offset: 0x000CBC9F
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x000CDAA7 File Offset: 0x000CBCA7
		public float CurrentVolume { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x000CDAB0 File Offset: 0x000CBCB0
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x000CDAB8 File Offset: 0x000CBCB8
		public long CurrentPosition { get; set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x000CDAC1 File Offset: 0x000CBCC1
		public float[] AudioData
		{
			get
			{
				return this._cachedSound.AudioData;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600178A RID: 6026 RVA: 0x000CDACE File Offset: 0x000CBCCE
		// (set) Token: 0x0600178B RID: 6027 RVA: 0x000CDAD6 File Offset: 0x000CBCD6
		public bool IsLooping { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x000CDADF File Offset: 0x000CBCDF
		public bool IsLoaded
		{
			get
			{
				return this._cachedSound.IsLoaded;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x000CDAEC File Offset: 0x000CBCEC
		public bool IsPlaying
		{
			get
			{
				return TORAudioEngine.Instance.Mixer.MixerInputs.Contains(this);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600178E RID: 6030 RVA: 0x000CDB03 File Offset: 0x000CBD03
		public string AudioName
		{
			get
			{
				return this._cachedSound.AudioName;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x000CDB10 File Offset: 0x000CBD10
		public WaveFormat WaveFormat
		{
			get
			{
				return this._cachedSound.WaveFormat;
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000CDB2D File Offset: 0x000CBD2D
		public CachedSoundInstance(CachedSound cachedSound, bool isLooping = false, float startingVolume = 1f)
		{
			this._cachedSound = cachedSound;
			this.CurrentVolume = startingVolume;
			this.IsLooping = isLooping;
			this.CurrentPosition = 0L;
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000CDB58 File Offset: 0x000CBD58
		public int Read(float[] buffer, int offset, int count)
		{
			long num = (long)this._cachedSound.AudioData.Length - this.CurrentPosition;
			long num2 = Math.Min(num, (long)count);
			int num3 = offset;
			int num4 = 0;
			while ((long)num4 < num2)
			{
				float num5;
				float num6;
				checked
				{
					num5 = this._cachedSound.AudioData[(int)((IntPtr)(unchecked(this.CurrentPosition + (long)num4)))];
					num6 = this._cachedSound.AudioData[(int)((IntPtr)(unchecked(this.CurrentPosition + (long)num4 + 1L)))];
				}
				buffer[num3] = num5 * this.CurrentVolume;
				buffer[num3 + 1] = num6 * this.CurrentVolume;
				num3 += 2;
				num4 += 2;
			}
			this.CurrentPosition += num2;
			bool flag = this.CurrentPosition >= (long)this.AudioData.Length && this.IsLooping && num2 <= (long)count;
			if (flag)
			{
				int num7 = (int)((long)count - num2);
				this.CurrentPosition = 0L;
				for (int i = 0; i < num7; i += 2)
				{
					float num8;
					float num9;
					checked
					{
						num8 = this._cachedSound.AudioData[(int)((IntPtr)(unchecked(this.CurrentPosition + (long)i)))];
						num9 = this._cachedSound.AudioData[(int)((IntPtr)(unchecked(this.CurrentPosition + (long)i + 1L)))];
					}
					buffer[num3] = num8 * this.CurrentVolume;
					buffer[num3 + 1] = num9 * this.CurrentVolume;
					num3 += 2;
				}
				this.CurrentPosition += (long)num7;
				num2 += (long)num7;
			}
			return (int)num2;
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000CDCC6 File Offset: 0x000CBEC6
		public void RewindToStart()
		{
			this.CurrentPosition = 0L;
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x000CDCD4 File Offset: 0x000CBED4
		public void SkipToEnd()
		{
			bool isLoaded = this.IsLoaded;
			if (isLoaded)
			{
				this.CurrentPosition = (long)this.AudioData.Length;
			}
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000CDCFC File Offset: 0x000CBEFC
		public void Play()
		{
			bool isLoaded = this.IsLoaded;
			if (isLoaded)
			{
				TORAudioEngine.Instance.PlaySound(this);
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x000CDD20 File Offset: 0x000CBF20
		public void Remove()
		{
			bool isPlaying = this.IsPlaying;
			if (isPlaying)
			{
				TORAudioEngine.Instance.RemoveSound(this);
			}
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000CDD44 File Offset: 0x000CBF44
		public void Dispose()
		{
			this._cachedSound = null;
		}

		// Token: 0x04000CA4 RID: 3236
		private CachedSound _cachedSound;
	}
}
