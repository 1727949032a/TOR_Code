using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F4 RID: 244
	[HarmonyPatch(typeof(MapEvent), "CanPartyJoinBattle")]
	public static class MapEventJoinRestrictionsPatch
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x0003236C File Offset: 0x0003056C
		[HarmonyPostfix]
		public static void CanPartyJoinBattlePostfix(MapEvent __instance, PartyBase party, BattleSideEnum side, ref bool __result)
		{
			bool flag = !__result;
			if (!flag)
			{
				TORReinforcementRestrictionModel reinforcementRestrictionModel = Campaign.Current.Models.GetReinforcementRestrictionModel();
				bool flag2 = reinforcementRestrictionModel == null;
				if (!flag2)
				{
					bool flag3 = !reinforcementRestrictionModel.CanPartyJoinRequestedSide(__instance, party, side);
					if (flag3)
					{
						__result = false;
					}
				}
			}
		}
	}
}
