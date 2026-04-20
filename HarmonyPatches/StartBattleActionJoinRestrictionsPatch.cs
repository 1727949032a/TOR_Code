using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F5 RID: 245
	[HarmonyPatch(typeof(StartBattleAction), "ApplyInternal")]
	public static class StartBattleActionJoinRestrictionsPatch
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x000323B8 File Offset: 0x000305B8
		[HarmonyPrefix]
		public static bool ApplyInternalPrefix(PartyBase attackerParty, PartyBase defenderParty)
		{
			bool flag = defenderParty.MapEvent == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				TORReinforcementRestrictionModel reinforcementRestrictionModel = Campaign.Current.Models.GetReinforcementRestrictionModel();
				bool flag3 = reinforcementRestrictionModel == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					BattleSideEnum battleSideEnum = ((defenderParty.Side == BattleSideEnum.Defender) ? BattleSideEnum.Attacker : BattleSideEnum.Defender);
					bool flag4 = reinforcementRestrictionModel.CanPartyJoinRequestedSide(defenderParty.MapEvent, attackerParty, battleSideEnum);
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool isMobile = attackerParty.IsMobile;
						if (isMobile)
						{
							attackerParty.MobileParty.SetMoveModeHold();
							attackerParty.MobileParty.Ai.RethinkAtNextHourlyTick = true;
						}
						flag2 = false;
					}
				}
			}
			return flag2;
		}
	}
}
