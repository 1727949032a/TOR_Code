using System;
using NAudio.Wave;

namespace TOR_Core.Audio
{
	// Token: 0x020002CF RID: 719
	public class TORAudioEngine : IDisposable
	{
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x000CDF8E File Offset: 0x000CC18E
		// (set) Token: 0x060017A3 RID: 6051 RVA: 0x000CDF96 File Offset: 0x000CC196
		public int SampleRate { get; private set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x000CDF9F File Offset: 0x000CC19F
		// (set) Token: 0x060017A5 RID: 6053 RVA: 0x000CDFA7 File Offset: 0x000CC1A7
		public int Channels { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x000CDFB0 File Offset: 0x000CC1B0
		public TORMixingSampleProvider Mixer
		{
			get
			{
				return this._mixer;
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x000CDFB8 File Offset: 0x000CC1B8
		public TORAudioEngine(int sampleRate = 48000, int channelCount = 2)
		{
			this.SampleRate = sampleRate;
			this.Channels = channelCount;
			this._outputDevice = new WaveOutEvent();
			this._mixer = new TORMixingSampleProvider(WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channelCount));
			this._mixer.ReadFully = true;
			WaveExtensionMethods.Init(this._outputDevice, this._mixer, false);
			this._outputDevice.Play();
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000CE026 File Offset: 0x000CC226
		public void PlaySound(CachedSoundInstance sound)
		{
			TORMixingSampleProvider mixer = this._mixer;
			if (mixer != null)
			{
				mixer.AddMixerInput(sound);
			}
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x000CE03B File Offset: 0x000CC23B
		public void RemoveSound(CachedSoundInstance sound)
		{
			TORMixingSampleProvider mixer = this._mixer;
			if (mixer != null)
			{
				mixer.RemoveMixerInput(sound);
			}
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x000CE050 File Offset: 0x000CC250
		public void ClearSounds()
		{
			TORMixingSampleProvider mixer = this._mixer;
			if (mixer != null)
			{
				mixer.RemoveAllMixerInputs();
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000CE064 File Offset: 0x000CC264
		public void Dispose()
		{
			IWavePlayer outputDevice = this._outputDevice;
			if (outputDevice != null)
			{
				outputDevice.Dispose();
			}
		}

		// Token: 0x04000CAF RID: 3247
		private readonly IWavePlayer _outputDevice;

		// Token: 0x04000CB0 RID: 3248
		private readonly TORMixingSampleProvider _mixer;

		// Token: 0x04000CB3 RID: 3251
		public static readonly TORAudioEngine Instance = new TORAudioEngine(48000, 2);
	}
}
