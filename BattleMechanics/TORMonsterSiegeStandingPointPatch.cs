using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024E RID: 590
	[HarmonyPatch(typeof(StandingPoint), "IsDisabledForAgent")]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeStandingPointPatch
	{
		// Token: 0x06001456 RID: 5206 RVA: 0x000B89AC File Offset: 0x000B6BAC
		[HarmonyPostfix]
		private static void Postfix(StandingPoint __instance, Agent agent, ref bool __result)
		{
			bool flag = !__result && TORMonsterSiegeLogic.ShouldBlockLadderUsage(agent);
			if (flag)
			{
				__result = true;
			}
		}
	}
}
