using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x0200024D RID: 589
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeDetachmentSlotAvailabilityPatch
	{
		// Token: 0x06001454 RID: 5204 RVA: 0x000B893C File Offset: 0x000B6B3C
		[HarmonyPatch]
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method(typeof(UsableMachine), "TaleWorlds.MountAndBlade.IDetachment.IsSlotAtIndexAvailableForAgent", new Type[]
			{
				typeof(int),
				typeof(Agent)
			}, null);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x000B8984 File Offset: 0x000B6B84
		[HarmonyPrefix]
		private static bool Prefix(UsableMachine __instance, int slotIndex, Agent agent, ref bool __result)
		{
			bool flag = !TORMonsterSiegeLogic.ShouldBlockLadderUsage(agent);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				__result = false;
				flag2 = false;
			}
			return flag2;
		}
	}
}
