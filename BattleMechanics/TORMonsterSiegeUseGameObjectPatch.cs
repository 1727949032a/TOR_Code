using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024F RID: 591
	[HarmonyPatch(typeof(Agent), "UseGameObject", new Type[]
	{
		typeof(UsableMissionObject),
		typeof(int)
	})]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeUseGameObjectPatch
	{
		// Token: 0x06001457 RID: 5207 RVA: 0x000B89D0 File Offset: 0x000B6BD0
		[HarmonyPrefix]
		private static bool Prefix(Agent __instance, UsableMissionObject usedObject)
		{
			return !TORMonsterSiegeLogic.ShouldBlockLadderUsage(__instance);
		}
	}
}
