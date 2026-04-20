using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000113 RID: 275
	[HarmonyPatch]
	public static class MobilePartyPatches
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x00037EF8 File Offset: 0x000360F8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PartyBase), "UpdateVisibilityAndInspected", MethodType.Normal)]
		public static bool PreIsVisible(ref PartyBase __instance)
		{
			bool flag = !__instance.IsMobile || !__instance.MobileParty.IsMainParty;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = __instance.LeaderHero.IsEnlisted();
				if (flag3)
				{
					__instance.MobileParty.IsVisible = false;
					flag2 = false;
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00037F54 File Offset: 0x00036154
		[HarmonyPrefix]
		[HarmonyPatch(typeof(HeroSpawnCampaignBehavior), "CalculateScoreToCreateParty")]
		public static bool GiveHighScore(ref float __result)
		{
			__result = 999f;
			return false;
		}
	}
}
