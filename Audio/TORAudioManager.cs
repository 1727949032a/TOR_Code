using System;
using System.Collections.Generic;
using System.IO;
using NLog;
using TOR_Core.Utilities;

namespace TOR_Core.Audio
{
	// Token: 0x020002D0 RID: 720
	public class TORAudioManager
	{
		// Token: 0x060017AD RID: 6061 RVA: 0x000CE08C File Offset: 0x000CC28C
		public bool RegisterSound(string filePath, string audioName)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			bool exists = fileInfo.Exists;
			bool flag3;
			if (exists)
			{
				bool flag = fileInfo.Extension == ".ogg";
				if (flag)
				{
					bool flag2 = !this._registeredSounds.ContainsKey(fileInfo.Name);
					if (flag2)
					{
						this._registeredSounds.Add(audioName, new CachedSound(filePath, audioName, false));
						flag3 = true;
					}
					else
					{
						flag3 = false;
					}
				}
				else
				{
					TORCommon.Log(string.Format("Sound file at path: {0} is not in the Ogg Vorbis file format.", filePath), LogLevel.Warn);
					flag3 = false;
				}
			}
			else
			{
				TORCommon.Log(string.Format("Sound file at path: {0} not found.", filePath), LogLevel.Warn);
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000CE134 File Offset: 0x000CC334
		public static CachedSoundInstance CreateSoundInstance(string audioName, bool isLooping, float startingVolume)
		{
			string text = TORPaths.TORArmoryModuleRootPath + "ModuleSounds/" + audioName + ".ogg";
			bool flag = TORAudioManager.Instance._registeredSounds.ContainsKey(audioName);
			CachedSoundInstance cachedSoundInstance;
			if (flag)
			{
				cachedSoundInstance = new CachedSoundInstance(TORAudioManager.Instance._registeredSounds[audioName], isLooping, startingVolume);
			}
			else
			{
				bool flag2 = TORAudioManager.Instance.RegisterSound(text, audioName);
				if (flag2)
				{
					cachedSoundInstance = new CachedSoundInstance(TORAudioManager.Instance._registeredSounds[audioName], isLooping, startingVolume);
				}
				else
				{
					cachedSoundInstance = null;
				}
			}
			return cachedSoundInstance;
		}

		// Token: 0x04000CB4 RID: 3252
		public static readonly TORAudioManager Instance = new TORAudioManager();

		// Token: 0x04000CB5 RID: 3253
		private readonly Dictionary<string, CachedSound> _registeredSounds = new Dictionary<string, CachedSound>();
	}
}
