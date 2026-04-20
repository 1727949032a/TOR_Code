using System;
using System.Collections.Generic;
using NAudio.Utils;
using NAudio.Wave;

namespace TOR_Core.Audio
{
	// Token: 0x020002D1 RID: 721
	public class TORMixingSampleProvider : ISampleProvider
	{
		// Token: 0x060017B1 RID: 6065 RVA: 0x000CE1D8 File Offset: 0x000CC3D8
		public TORMixingSampleProvider(WaveFormat waveFormat)
		{
			bool flag = waveFormat.Encoding != 3;
			if (flag)
			{
				throw new ArgumentException("Mixer wave format must be IEEE float");
			}
			this.sources = new List<CachedSoundInstance>();
			this.WaveFormat = waveFormat;
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x000CE21C File Offset: 0x000CC41C
		public IEnumerable<CachedSoundInstance> MixerInputs
		{
			get
			{
				return this.sources;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000CE224 File Offset: 0x000CC424
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000CE22C File Offset: 0x000CC42C
		public bool ReadFully { get; set; }

		// Token: 0x060017B5 RID: 6069 RVA: 0x000CE238 File Offset: 0x000CC438
		public void AddMixerInput(CachedSoundInstance mixerInput)
		{
			List<CachedSoundInstance> list = this.sources;
			lock (list)
			{
				bool flag2 = this.sources.Count >= 1024;
				if (flag2)
				{
					throw new InvalidOperationException("Too many mixer inputs");
				}
				this.sources.Add(mixerInput);
			}
			bool flag3 = this.WaveFormat == null;
			if (flag3)
			{
				this.WaveFormat = mixerInput.WaveFormat;
			}
			else
			{
				bool flag4 = this.WaveFormat.SampleRate != mixerInput.WaveFormat.SampleRate || this.WaveFormat.Channels != mixerInput.WaveFormat.Channels;
				if (flag4)
				{
					throw new ArgumentException("All mixer inputs must have the same WaveFormat");
				}
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000CE314 File Offset: 0x000CC514
		public void RemoveMixerInput(CachedSoundInstance mixerInput)
		{
			List<CachedSoundInstance> list = this.sources;
			lock (list)
			{
				this.sources.Remove(mixerInput);
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000CE360 File Offset: 0x000CC560
		public void RemoveAllMixerInputs()
		{
			List<CachedSoundInstance> list = this.sources;
			lock (list)
			{
				this.sources.Clear();
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000CE3AC File Offset: 0x000CC5AC
		// (set) Token: 0x060017B9 RID: 6073 RVA: 0x000CE3B4 File Offset: 0x000CC5B4
		public WaveFormat WaveFormat { get; private set; }

		// Token: 0x060017BA RID: 6074 RVA: 0x000CE3C0 File Offset: 0x000CC5C0
		public int Read(float[] buffer, int offset, int count)
		{
			int num = 0;
			this.sourceBuffer = BufferHelpers.Ensure(this.sourceBuffer, count);
			List<CachedSoundInstance> list = this.sources;
			lock (list)
			{
				for (int i = this.sources.Count - 1; i >= 0; i--)
				{
					CachedSoundInstance cachedSoundInstance = this.sources[i];
					int num2 = cachedSoundInstance.Read(this.sourceBuffer, 0, count);
					int num3 = offset;
					for (int j = 0; j < num2; j++)
					{
						bool flag2 = j >= num;
						if (flag2)
						{
							buffer[num3++] = this.sourceBuffer[j];
						}
						else
						{
							buffer[num3++] += this.sourceBuffer[j];
						}
					}
					num = Math.Max(num2, num);
					bool flag3 = num2 < count;
					if (flag3)
					{
						bool flag4 = !cachedSoundInstance.IsLooping;
						if (flag4)
						{
							this.sources.RemoveAt(i);
						}
					}
				}
			}
			bool flag5 = this.ReadFully && num < count;
			if (flag5)
			{
				int k = offset + num;
				while (k < offset + count)
				{
					buffer[k++] = 0f;
				}
				num = count;
			}
			return num;
		}

		// Token: 0x04000CB6 RID: 3254
		private readonly List<CachedSoundInstance> sources;

		// Token: 0x04000CB7 RID: 3255
		private float[] sourceBuffer;

		// Token: 0x04000CB8 RID: 3256
		private const int MaxInputs = 1024;
	}
}
