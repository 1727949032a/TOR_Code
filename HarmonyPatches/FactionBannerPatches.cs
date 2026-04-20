using System;
using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000105 RID: 261
	[HarmonyPatch]
	public static class FactionBannerPatches
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x000353A0 File Offset: 0x000335A0
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Clan), "Deserialize")]
		public static void Postfix(XmlNode node, Clan __instance)
		{
			string text;
			if (node == null)
			{
				text = null;
			}
			else
			{
				XmlAttributeCollection attributes = node.Attributes;
				if (attributes == null)
				{
					text = null;
				}
				else
				{
					XmlNode namedItem = attributes.GetNamedItem("banner_key");
					text = ((namedItem != null) ? namedItem.Value : null);
				}
			}
			string text2 = text;
			bool flag = text2 != null;
			if (flag)
			{
				FactionBannerPatches._cache[__instance.StringId] = new Banner(text2);
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x000353FC File Offset: 0x000335FC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Kingdom), "Deserialize")]
		public static void Postfix2(XmlNode node, Kingdom __instance)
		{
			string text;
			if (node == null)
			{
				text = null;
			}
			else
			{
				XmlAttributeCollection attributes = node.Attributes;
				if (attributes == null)
				{
					text = null;
				}
				else
				{
					XmlNode namedItem = attributes.GetNamedItem("banner_key");
					text = ((namedItem != null) ? namedItem.Value : null);
				}
			}
			string text2 = text;
			bool flag = text2 != null;
			if (flag)
			{
				FactionBannerPatches._cache[__instance.StringId] = new Banner(text2);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00035458 File Offset: 0x00033658
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Clan), "Banner", MethodType.Getter)]
		public static void Postfix3(ref Banner __result, Clan __instance, ref Banner ____banner)
		{
			Banner banner;
			FactionBannerPatches._cache.TryGetValue(__instance.StringId, out banner);
			bool flag = banner != null;
			if (flag)
			{
				__result = banner;
				____banner = banner;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0003548C File Offset: 0x0003368C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Kingdom), "Banner", MethodType.Getter)]
		public static void Postfix4(ref Banner __result, Kingdom __instance)
		{
			Banner banner;
			bool flag = FactionBannerPatches._cache.TryGetValue(__instance.StringId, out banner);
			if (flag)
			{
				__result = banner;
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000354B4 File Offset: 0x000336B4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Clan), "UpdateBannerColorsAccordingToKingdom")]
		public static bool Prefix()
		{
			return false;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x000354C8 File Offset: 0x000336C8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Banner), "TryGetBannerDataFromCode")]
		public static void StripImageResource(ref string bannerCode)
		{
			string[] array = bannerCode.Split(new char[] { ':' });
			bool flag = array.Length > 1;
			if (flag)
			{
				bannerCode = array[0];
				ExtendedInfoManager.AddBannerImageResource(array[0], array[1]);
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00035508 File Offset: 0x00033708
		[HarmonyPostfix]
		[HarmonyPatch(typeof(BannerVisual), "ConvertToMultiMesh")]
		public static void AddImageResourceToMetaMesh(BannerVisual __instance, ref MetaMesh __result)
		{
			string bannerImageResource = __instance.Banner.GetBannerImageResource();
			bool flag = bannerImageResource != null;
			if (flag)
			{
				__instance.AddBannerImageResource(ref __result, bannerImageResource);
			}
		}

		// Token: 0x040002B9 RID: 697
		private static readonly Dictionary<string, Banner> _cache = new Dictionary<string, Banner>();
	}
}
