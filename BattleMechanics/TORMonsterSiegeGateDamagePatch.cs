using System;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics
{
	// Token: 0x02000250 RID: 592
	[HarmonyPatch(typeof(DestructableComponent), "OnHit")]
	[HarmonyPatchCategory("LatePatches")]
	internal static class TORMonsterSiegeGateDamagePatch
	{
		// Token: 0x06001458 RID: 5208 RVA: 0x000B89EC File Offset: 0x000B6BEC
		[HarmonyPrefix]
		private static void Prefix(DestructableComponent __instance, Agent attackerAgent, ref int inflictedDamage, MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior)
		{
			bool flag = __instance == null || __instance.IsDestroyed || inflictedDamage <= 0;
			if (!flag)
			{
				bool flag2 = attackerScriptComponentBehavior is BatteringRam;
				if (!flag2)
				{
					bool flag3 = !TORMonsterSiegeLogic.ShouldUseMonsterSiegeBehavior(attackerAgent) || !TORMonsterSiegeLogic.IsClosedGate(__instance);
					if (!flag3)
					{
						bool flag4 = weapon.IsEmpty || weapon.CurrentUsageItem == null || !weapon.CurrentUsageItem.IsMeleeWeapon;
						if (!flag4)
						{
							inflictedDamage = (int)((float)inflictedDamage * 4f);
						}
					}
				}
			}
		}
	}
}
