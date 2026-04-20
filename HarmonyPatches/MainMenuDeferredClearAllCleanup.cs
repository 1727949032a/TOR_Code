using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010E RID: 270
	[HarmonyPatch(typeof(Module), "GetInitialStateOptions")]
	internal static class MainMenuDeferredClearAllCleanup
	{
		// Token: 0x060006EB RID: 1771 RVA: 0x000370D2 File Offset: 0x000352D2
		[HarmonyPostfix]
		[HarmonyPriority(800)]
		private static void Postfix(ref IEnumerable<InitialStateOption> __result)
		{
			ToMainMenuClearAllFix.TryFlushDeferredFromMainMenu();
		}
	}
}
