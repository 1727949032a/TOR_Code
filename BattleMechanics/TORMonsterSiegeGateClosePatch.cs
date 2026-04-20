using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000252 RID: 594
	[HarmonyPatch(typeof(CastleGate), "CloseDoor")]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeGateClosePatch
	{
		// Token: 0x0600145A RID: 5210 RVA: 0x000B8A83 File Offset: 0x000B6C83
		[HarmonyPostfix]
		private static void Postfix()
		{
			TORMonsterSiegeLogic.RefreshCurrentMissionGateTargets();
		}
	}
}
