using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Models
{
	// Token: 0x02000075 RID: 117
	public class TORCombatSimulationModel : DefaultCombatSimulationModel
	{
		// Token: 0x0600032B RID: 811 RVA: 0x00016154 File Offset: 0x00014354
		public override void GetBattleAdvantage(MapEvent mapEvent, out ExplainedNumber defenderAdvantage, out ExplainedNumber attackerAdvantage)
		{
			base.GetBattleAdvantage(mapEvent, out defenderAdvantage, out attackerAdvantage);
			Hero leaderHero = mapEvent.GetLeaderParty(BattleSideEnum.Defender).LeaderHero;
			Hero leaderHero2 = mapEvent.GetLeaderParty(BattleSideEnum.Attacker).LeaderHero;
			bool flag = leaderHero != null && leaderHero.GetPerkValue(TORPerks.Spellcraft.WellControlled);
			if (flag)
			{
				defenderAdvantage.Add(TORPerks.Spellcraft.WellControlled.SecondaryBonus, null, null);
			}
			bool flag2 = leaderHero2 != null && leaderHero2.GetPerkValue(TORPerks.Spellcraft.WellControlled);
			if (flag2)
			{
				attackerAdvantage.Add(TORPerks.Spellcraft.WellControlled.SecondaryBonus, null, null);
			}
			this.ApplyMyrmidiaSealAdvantage(mapEvent, BattleSideEnum.Attacker, ref attackerAdvantage);
			this.ApplyMyrmidiaSealAdvantage(mapEvent, BattleSideEnum.Defender, ref defenderAdvantage);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000161F0 File Offset: 0x000143F0
		private void ApplyMyrmidiaSealAdvantage(MapEvent mapEvent, BattleSideEnum side, ref ExplainedNumber advantage)
		{
			PartyBase leaderParty = mapEvent.GetLeaderParty(side);
			bool flag = ((leaderParty != null) ? leaderParty.MobileParty : null) == null;
			if (!flag)
			{
				MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(leaderParty.MobileParty.StringId);
				bool flag2 = partyInfoFor == null;
				if (!flag2)
				{
					int num = 0;
					foreach (TroopRosterElement troopRosterElement in leaderParty.MobileParty.MemberRoster.GetTroopRoster())
					{
						List<string> list;
						bool flag3 = partyInfoFor.TroopAttributes.TryGetValue(troopRosterElement.Character.StringId, out list);
						if (flag3)
						{
							bool flag4 = list.Contains("MyrmidiaSeal1");
							if (flag4)
							{
								num++;
							}
						}
					}
					bool flag5 = num > 0;
					if (flag5)
					{
						advantage.Add(0.02f * (float)num, TORTextHelper.GetTextObject("tor_myrmidia_seal", "Myrmidia Seal", false), null);
					}
				}
			}
		}
	}
}
