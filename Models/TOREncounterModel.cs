using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;

namespace TOR_Core.Models
{
	// Token: 0x02000083 RID: 131
	public class TOREncounterModel : DefaultEncounterModel
	{
		// Token: 0x060003BD RID: 957 RVA: 0x0001D338 File Offset: 0x0001B538
		public override Hero GetLeaderOfSiegeEvent(SiegeEvent siegeEvent, BattleSideEnum side)
		{
			return base.GetLeaderOfSiegeEvent(siegeEvent, side);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001D354 File Offset: 0x0001B554
		public override float GetSurrenderChance(MobileParty defenderParty, MobileParty attackerParty)
		{
			float surrenderChance = base.GetSurrenderChance(defenderParty, attackerParty);
			bool flag = defenderParty == null || (!defenderParty.IsCaravan && !defenderParty.IsVillager);
			float num;
			if (flag)
			{
				num = surrenderChance;
			}
			else
			{
				MapEvent mapEvent = defenderParty.MapEvent;
				bool flag2 = mapEvent == null;
				if (flag2)
				{
					num = surrenderChance;
				}
				else
				{
					foreach (MapEventParty mapEventParty in mapEvent.DefenderSide.Parties)
					{
						PartyBase party = mapEventParty.Party;
						MobileParty mobileParty = ((party != null) ? party.MobileParty : null);
						bool flag3 = mobileParty != null && mobileParty != defenderParty && mobileParty.IsLordParty;
						if (flag3)
						{
							return 0f;
						}
					}
					num = surrenderChance;
				}
			}
			return num;
		}
	}
}
