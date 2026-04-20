using System;
using Helpers;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.CampaignMechanics.TORCustomSettlement;

namespace TOR_Core.Models
{
	// Token: 0x02000082 RID: 130
	public class TOREncounterGameMenuModel : DefaultEncounterGameMenuModel
	{
		// Token: 0x060003BB RID: 955 RVA: 0x0001D1F0 File Offset: 0x0001B3F0
		public override string GetEncounterMenu(PartyBase attackerParty, PartyBase defenderParty, out bool startBattle, out bool joinBattle)
		{
			Settlement settlement = MapEventHelper.GetEncounteredPartyBase(attackerParty, defenderParty).Settlement;
			bool flag = settlement != null && settlement.SettlementComponent is TORBaseSettlementComponent;
			string text;
			if (flag)
			{
				startBattle = false;
				joinBattle = false;
				bool flag2 = settlement.SettlementComponent is ShrineComponent;
				if (flag2)
				{
					text = "shrine_menu";
				}
				else
				{
					bool flag3 = settlement.SettlementComponent is OakOfAgesComponent;
					if (flag3)
					{
						text = "oak_of_ages_menu";
					}
					else
					{
						bool flag4 = settlement.SettlementComponent is WorldRootsComponent;
						if (flag4)
						{
							text = "worldroots_menu";
						}
						else
						{
							bool flag5 = settlement.SettlementComponent is ChaosPortalComponent;
							if (flag5)
							{
								text = "raidingsite_menu";
							}
							else
							{
								bool flag6 = settlement.SettlementComponent is HerdStoneComponent;
								if (flag6)
								{
									text = "raidingsite_menu";
								}
								else
								{
									bool flag7 = settlement.SettlementComponent is SlaverCampComponent;
									if (flag7)
									{
										text = "raidingsite_menu";
									}
									else
									{
										bool flag8 = settlement.SettlementComponent is CursedSiteComponent;
										if (flag8)
										{
											text = "cursedsite_menu";
										}
										else
										{
											bool flag9 = settlement.SettlementComponent is TrollCaveComponent;
											if (flag9)
											{
												text = "trollcave_menu";
											}
											else
											{
												text = string.Empty;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			else
			{
				text = base.GetEncounterMenu(attackerParty, defenderParty, out startBattle, out joinBattle);
			}
			return text;
		}
	}
}
