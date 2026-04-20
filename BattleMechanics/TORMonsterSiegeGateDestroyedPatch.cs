using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000253 RID: 595
	[HarmonyPatch(typeof(CastleGate), "OnDestroyed")]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeGateDestroyedPatch
	{
		// Token: 0x0600145B RID: 5211 RVA: 0x000B8A8C File Offset: 0x000B6C8C
		[HarmonyPostfix]
		private static void Postfix()
		{
			TORMonsterSiegeLogic.RefreshCurrentMissionGateTargets();
		}
	}
}
