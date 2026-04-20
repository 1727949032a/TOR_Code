using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.MountAndBlade.Options;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000106 RID: 262
	[HarmonyPatch]
	public static class GameKeyOptionsCategoryPatch
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x00035544 File Offset: 0x00033744
		[HarmonyPostfix]
		[HarmonyPatch(typeof(OptionsProvider), "GetGameKeyCategoriesList")]
		public static IEnumerable<string> Postfix(IEnumerable<string> __result)
		{
			return __result.AddItem("TORGameKeyContext");
		}
	}
}
