using System;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.GauntletUI;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010D RID: 269
	[HarmonyPatch]
	public static class LoadingScreenPatches
	{
		// Token: 0x060006E9 RID: 1769 RVA: 0x00037092 File Offset: 0x00035292
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LoadingWindowViewModel), "SetTotalGenericImageCount")]
		public static void PostFix(ref int ____totalGenericImageCount)
		{
			____totalGenericImageCount = 12;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0003709C File Offset: 0x0003529C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(LoadingWindowViewModel), "Update")]
		public static void PostFix2(LoadingWindowViewModel __instance)
		{
			int numberOfShaderCompilationsInProgress = Utilities.GetNumberOfShaderCompilationsInProgress();
			bool flag = numberOfShaderCompilationsInProgress > 0;
			if (flag)
			{
				__instance.DescriptionText = "Shader compilation in progress. Remaining shaders to compile: " + numberOfShaderCompilationsInProgress.ToString();
			}
		}
	}
}
