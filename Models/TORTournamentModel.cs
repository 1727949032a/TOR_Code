using System;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TOR_Core.BattleMechanics.CustomArenaModes;
using TOR_Core.CampaignMechanics.Assimilation;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x0200009B RID: 155
	public class TORTournamentModel : DefaultTournamentModel
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x00022880 File Offset: 0x00020A80
		public override TournamentGame CreateTournament(Town town)
		{
			CultureObject originalCultureForSettlement = AssimilationCampaignBehavior.GetOriginalCultureForSettlement(town.Settlement);
			bool flag = originalCultureForSettlement != null;
			if (flag)
			{
				bool flag2 = originalCultureForSettlement.StringId == "vlandia" || originalCultureForSettlement.StringId == "mousillon";
				if (flag2)
				{
					return new JoustTournamentGame(town);
				}
				bool flag3 = originalCultureForSettlement.StringId == "battania";
				if (flag3)
				{
					return new ArcheryContestTournamentGame(town);
				}
			}
			return base.CreateTournament(town);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00022904 File Offset: 0x00020B04
		public override float GetTournamentStartChance(Town town)
		{
			bool flag = town.Settlement.SiegeEvent != null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = Math.Abs(town.StringId.GetHashCode() % 3) != CampaignTime.Now.GetWeekOfSeason;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					num = 0.1f * (float)town.Settlement.Parties.Count((MobileParty x) => x.IsLordParty) + 0.05f * (float)town.Settlement.HeroesWithoutParty.WhereQ((Hero x) => x.IsWanderer).Count<Hero>();
				}
			}
			return num;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000229D8 File Offset: 0x00020BD8
		public override MBList<ItemObject> GetRegularRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			MBList<ItemObject> mblist2 = new MBList<ItemObject>();
			foreach (ItemObject itemObject in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
			{
				bool flag = !itemObject.NotMerchandise && itemObject.Tier < ItemObject.ItemTiers.Tier5 && (itemObject.IsCraftedWeapon || itemObject.IsMountable || itemObject.ArmorComponent != null) && !itemObject.IsCraftedByPlayer && itemObject.IsTorItem();
				if (flag)
				{
					bool flag2 = itemObject.Culture == town.Culture;
					if (flag2)
					{
						mblist.Add(itemObject);
					}
					else
					{
						mblist2.Add(itemObject);
					}
				}
			}
			bool flag3 = mblist.IsEmpty<ItemObject>();
			MBList<ItemObject> mblist3;
			if (flag3)
			{
				mblist3 = mblist2;
			}
			else
			{
				mblist3 = mblist;
			}
			return mblist3;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00022AC4 File Offset: 0x00020CC4
		public override MBList<ItemObject> GetEliteRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			foreach (ItemObject itemObject in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
			{
				bool flag = !itemObject.NotMerchandise && itemObject.Culture == town.Culture && itemObject.Tier > ItemObject.ItemTiers.Tier4 && (itemObject.IsCraftedWeapon || itemObject.IsMountable || itemObject.ArmorComponent != null) && !itemObject.IsCraftedByPlayer && itemObject.IsTorItem();
				if (flag)
				{
					mblist.Add(itemObject);
				}
			}
			bool flag2 = mblist.IsEmpty<ItemObject>();
			if (flag2)
			{
				TORCommon.Log("TORTournamentModel : no t5 or 6 item found belonging to the " + town.Culture.StringId + " culture. They get the first item object instead.", LogLevel.Warn);
				mblist.Add(Game.Current.ObjectManager.GetFirstObject<ItemObject>());
			}
			return mblist;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00022BCC File Offset: 0x00020DCC
		public override Equipment GetParticipantArmor(CharacterObject participant)
		{
			bool flag = CampaignMission.Current != null && CampaignMission.Current.Mode != MissionMode.Tournament && Settlement.CurrentSettlement != null;
			if (flag)
			{
				string[] array = null;
				bool flag2 = participant.IsOrc();
				if (flag2)
				{
					array = new string[] { "tor_gs_orc_template" };
				}
				else
				{
					bool flag3 = participant.IsGoblin();
					if (flag3)
					{
						array = new string[] { "tor_gs_goblin_template" };
					}
					else
					{
						bool flag4 = participant.IsDwarf();
						if (flag4)
						{
							array = new string[] { "tor_dw_recruit_template" };
						}
					}
				}
				bool flag5 = array != null;
				if (flag5)
				{
					Equipment randomEquipmentFromRoster = this.GetRandomEquipmentFromRoster(array);
					bool flag6 = randomEquipmentFromRoster != null;
					if (flag6)
					{
						return randomEquipmentFromRoster;
					}
				}
			}
			return base.GetParticipantArmor(participant);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00022C90 File Offset: 0x00020E90
		public Equipment GetParticipantWeapons(CharacterObject participant)
		{
			string[] array = null;
			bool flag = participant.IsOrc();
			if (flag)
			{
				array = new string[] { "tor_gs_tournament_template_one_participant_v1", "tor_gs_tournament_template_two_participant_v1", "tor_gs_tournament_template_four_participant_v1" };
			}
			else
			{
				bool flag2 = participant.IsGoblin();
				if (flag2)
				{
					array = new string[] { "tor_gs_goblin_tournament_template_one_participant_v1", "tor_gs_goblin_tournament_template_two_participant_v1", "tor_gs_goblin_tournament_template_four_participant_v1" };
				}
				else
				{
					bool flag3 = participant.IsDwarf();
					if (flag3)
					{
						array = new string[] { "tor_dw_tournament_template_one_participant_v1", "tor_dw_tournament_template_two_participant_v1", "tor_dw_tournament_template_four_participant_v1" };
					}
				}
			}
			bool flag4 = array != null;
			Equipment equipment;
			if (flag4)
			{
				equipment = this.GetRandomEquipmentFromRoster(array);
			}
			else
			{
				equipment = null;
			}
			return equipment;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00022D44 File Offset: 0x00020F44
		private Equipment GetRandomEquipmentFromRoster(string[] rosterIds)
		{
			bool flag = rosterIds == null || rosterIds.Length == 0;
			Equipment equipment;
			if (flag)
			{
				equipment = null;
			}
			else
			{
				string text = rosterIds[MBRandom.RandomInt(rosterIds.Length)];
				MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>(text);
				bool flag2 = @object != null && @object.AllEquipments.Count > 0;
				if (flag2)
				{
					equipment = @object.AllEquipments[MBRandom.RandomInt(@object.AllEquipments.Count)].Clone(false);
				}
				else
				{
					equipment = null;
				}
			}
			return equipment;
		}
	}
}
