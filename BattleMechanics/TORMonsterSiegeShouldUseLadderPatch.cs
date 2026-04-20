using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024B RID: 587
	[HarmonyPatch(typeof(LadderQueueManager), "ShouldAgentUseTheLadder", new Type[] { typeof(Agent) })]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeShouldUseLadderPatch
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x000B88FC File Offset: 0x000B6AFC
		[HarmonyPostfix]
		private static void Postfix(Agent agent, ref bool __result)
		{
			bool flag = __result && TORMonsterSiegeLogic.ShouldBlockLadderUsage(agent);
			if (flag)
			{
				__result = false;
			}
		}
	}
}
