using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NAudio.Vorbis;
using NAudio.Wave;
using NLog;
using TOR_Core.Utilities;

namespace TOR_Core.Audio
{
	// Token: 0x020002CC RID: 716
	public class CachedSound
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600177A RID: 6010 RVA: 0x000CD8B4 File Offset: 0x000CBAB4
		// (set) Token: 0x0600177B RID: 6011 RVA: 0x000CD8BC File Offset: 0x000CBABC
		public float[] AudioData { get; private set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x000CD8C5 File Offset: 0x000CBAC5
		// (set) Token: 0x0600177D RID: 6013 RVA: 0x000CD8CD File Offset: 0x000CBACD
		public WaveFormat WaveFormat { get; private set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600177E RID: 6014 RVA: 0x000CD8D6 File Offset: 0x000CBAD6
		public bool IsLoaded
		{
			get
			{
				return this.AudioData != null && this.AudioData.Length != 0;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x000CD8ED File Offset: 0x000CBAED
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x000CD8F5 File Offset: 0x000CBAF5
		public string SoundFilePath { get; private set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x000CD8FE File Offset: 0x000CBAFE
		public string FilePath { get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x000CD906 File Offset: 0x000CBB06
		public string AudioName { get; }

		// Token: 0x06001783 RID: 6019 RVA: 0x000CD910 File Offset: 0x000CBB10
		public CachedSound(string audioFileName, string audioName, bool isLooping = false)
		{
			this.SoundFilePath = audioFileName;
			this.AudioName = audioName;
			FileInfo fileInfo = new FileInfo(audioFileName);
			bool exists = fileInfo.Exists;
			if (exists)
			{
				bool flag = fileInfo.Extension == ".ogg";
				if (flag)
				{
					using (VorbisWaveReader vorbisWaveReader = new VorbisWaveReader(audioFileName))
					{
						bool flag2 = !this.EnsureSampleRateAndChannels(vorbisWaveReader);
						if (!flag2)
						{
							this.WaveFormat = vorbisWaveReader.WaveFormat;
							List<float> list = new List<float>((int)(vorbisWaveReader.Length / 4L));
							float[] array = new float[TORAudioEngine.Instance.SampleRate * TORAudioEngine.Instance.Channels];
							int num;
							while ((num = vorbisWaveReader.Read(array, 0, array.Length)) > 0)
							{
								list.AddRange(array.Take(num));
							}
							this.AudioData = list.ToArray();
						}
					}
				}
				else
				{
					TORCommon.Log(string.Format("Sound file at path: {0} must have an .ogg file extension. Sound not loaded.", this.SoundFilePath), LogLevel.Warn);
				}
			}
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x000CDA34 File Offset: 0x000CBC34
		private bool EnsureSampleRateAndChannels(ISampleProvider provider)
		{
			bool flag = provider.WaveFormat.SampleRate != TORAudioEngine.Instance.SampleRate || provider.WaveFormat.Channels != TORAudioEngine.Instance.Channels;
			bool flag2;
			if (flag)
			{
				TORCommon.Log(string.Format("Sound file at path: {0} is either mono or not sampled at 44100. Sound not loaded.", this.SoundFilePath), LogLevel.Warn);
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}
	}
}
