using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000121 RID: 289
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class ViewModelRefreshPatch
	{
		// Token: 0x06000749 RID: 1865 RVA: 0x00039E3A File Offset: 0x0003803A
		[HarmonyTargetMethods]
		private static IEnumerable<MethodBase> PatchInventoryMethods()
		{
			return new ViewModelRefreshPatch.<PatchInventoryMethods>d__0(-2);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00039E44 File Offset: 0x00038044
		[HarmonyPostfix]
		private static void Postfix(ViewModel __instance)
		{
			IViewModelExtension extensionInstance = __instance.GetExtensionInstance();
			if (extensionInstance != null)
			{
				extensionInstance.RefreshValues();
			}
		}
	}
}
