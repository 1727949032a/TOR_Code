using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024A RID: 586
	[HarmonyPatch(typeof(LadderQueueManager), "ConditionsAreMet", new Type[]
	{
		typeof(Agent),
		typeof(Agent.AIScriptedFrameFlags)
	})]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeLadderQueueConditionsPatch
	{
		// Token: 0x06001451 RID: 5201 RVA: 0x000B88D8 File Offset: 0x000B6AD8
		[HarmonyPostfix]
		private static void Postfix(Agent agent, Agent.AIScriptedFrameFlags flags, ref bool __result)
		{
			bool flag = __result && TORMonsterSiegeLogic.ShouldBlockLadderUsage(agent);
			if (flag)
			{
				__result = false;
			}
		}
	}
}
