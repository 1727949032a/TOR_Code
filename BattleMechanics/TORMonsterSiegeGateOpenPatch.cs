using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000251 RID: 593
	[HarmonyPatch(typeof(CastleGate), "OpenDoor")]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeGateOpenPatch
	{
		// Token: 0x06001459 RID: 5209 RVA: 0x000B8A7A File Offset: 0x000B6C7A
		[HarmonyPostfix]
		private static void Postfix()
		{
			TORMonsterSiegeLogic.RefreshCurrentMissionGateTargets();
		}
	}
}
