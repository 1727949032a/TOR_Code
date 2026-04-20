using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024C RID: 588
	[HarmonyPatch(typeof(LadderQueueManager), "AddAgentToQueue", new Type[] { typeof(Agent) })]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeAddAgentToQueuePatch
	{
		// Token: 0x06001453 RID: 5203 RVA: 0x000B8920 File Offset: 0x000B6B20
		[HarmonyPrefix]
		private static bool Prefix(Agent agent)
		{
			return !TORMonsterSiegeLogic.ShouldBlockLadderUsage(agent);
		}
	}
}
