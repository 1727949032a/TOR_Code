using System;
using HarmonyLib;
using psai.net;
using SandBox.View;
using TaleWorlds.MountAndBlade;
using TOR_Core.CampaignMechanics;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000111 RID: 273
	[HarmonyPatch]
	public static class MBMusicManagerPatches
	{
		// Token: 0x06000700 RID: 1792 RVA: 0x00037A18 File Offset: 0x00035C18
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MBMusicManager), "ActivateMenuMode")]
		public static bool UseTORMusicHandler(ref MBMusicManager __instance)
		{
			Random random = new Random();
			int num = random.Next(500, 502);
			typeof(MBMusicManager).GetProperty("CurrentMode").SetValue(__instance, MusicMode.Menu);
			PsaiCore.Instance.MenuModeEnter(num, 0.5f);
			return false;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00037A75 File Offset: 0x00035C75
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CampaignMusicHandler), "Create")]
		public static void UseTORMenuMusicId()
		{
			TORCampaignMusicHandler.Create();
		}
	}
}
