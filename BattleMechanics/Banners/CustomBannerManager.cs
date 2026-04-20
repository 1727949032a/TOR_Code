using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.Banners
{
	// Token: 0x02000296 RID: 662
	public static class CustomBannerManager
	{
		// Token: 0x060015FA RID: 5626 RVA: 0x000C2434 File Offset: 0x000C0634
		public static Banner GetRandomBannerFor(string cultureId, string faction = "")
		{
			bool flag = faction == "";
			FactionBannerOverride factionBannerOverride;
			if (flag)
			{
				CustomBannerManager._overrides.TryGetValue(cultureId, out factionBannerOverride);
			}
			else
			{
				bool flag2 = faction == "player_faction";
				if (flag2)
				{
					CustomBannerManager._overrides.TryGetValue(Hero.MainHero.Culture.StringId, out factionBannerOverride);
				}
				else
				{
					CustomBannerManager._overrides.TryGetValue(faction, out factionBannerOverride);
					bool flag3;
					if (factionBannerOverride == null)
					{
						flag3 = false;
					}
					else
					{
						List<Banner> banners = factionBannerOverride.Banners;
						int? num = ((banners != null) ? new int?(banners.Count) : null);
						int num2 = 0;
						flag3 = (num.GetValueOrDefault() == num2) & (num != null);
					}
					bool flag4 = flag3;
					if (flag4)
					{
						CustomBannerManager._overrides.TryGetValue(cultureId, out factionBannerOverride);
					}
				}
			}
			bool flag5;
			if (factionBannerOverride == null)
			{
				flag5 = false;
			}
			else
			{
				List<Banner> banners2 = factionBannerOverride.Banners;
				int? num = ((banners2 != null) ? new int?(banners2.Count) : null);
				int num2 = 0;
				flag5 = (num.GetValueOrDefault() > num2) & (num != null);
			}
			bool flag6 = flag5;
			Banner banner;
			if (flag6)
			{
				int num3 = CustomBannerManager._random.Next(0, factionBannerOverride.Banners.Count);
				banner = factionBannerOverride.Banners[num3];
			}
			else
			{
				banner = null;
			}
			return banner;
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000C256C File Offset: 0x000C076C
		public static void LoadXML()
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<FactionBannerOverride>));
				string text = TORPaths.TORCoreModuleExtendedDataPath + "tor_factionbanneroverrides.xml";
				List<FactionBannerOverride> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<FactionBannerOverride>;
				foreach (FactionBannerOverride factionBannerOverride in list)
				{
					bool flag = !CustomBannerManager._overrides.ContainsKey(factionBannerOverride.CultureOrFactionId);
					if (flag)
					{
						foreach (string text2 in factionBannerOverride.BannerCodes)
						{
							factionBannerOverride.Banners.Add(new Banner(text2));
						}
						CustomBannerManager._overrides.Add(factionBannerOverride.CultureOrFactionId, factionBannerOverride);
					}
				}
			}
			catch
			{
				TORCommon.Log("Attempted to load shield patterns but failed.", LogLevel.Error);
			}
		}

		// Token: 0x04000BCE RID: 3022
		private static readonly Dictionary<string, FactionBannerOverride> _overrides = new Dictionary<string, FactionBannerOverride>();

		// Token: 0x04000BCF RID: 3023
		private static readonly Random _random = new Random();
	}
}
