using System;
using System.Reflection;
using HarmonyLib;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011C RID: 284
	[HarmonyPatch(typeof(TournamentFightMissionController))]
	public class TournamentFightMissionController_Patch
	{
		// Token: 0x0600073A RID: 1850 RVA: 0x000397B0 File Offset: 0x000379B0
		[HarmonyPostfix]
		[HarmonyPatch("PrepareForMatch")]
		public static void PrepareForMatch_Postfix(TournamentFightMissionController __instance)
		{
			FieldInfo fieldInfo = AccessTools.Field(typeof(TournamentFightMissionController), "_match");
			TournamentMatch tournamentMatch = (TournamentMatch)fieldInfo.GetValue(__instance);
			bool flag = tournamentMatch == null;
			if (!flag)
			{
				TORTournamentModel tortournamentModel = Campaign.Current.Models.TournamentModel as TORTournamentModel;
				bool flag2 = tortournamentModel == null;
				if (!flag2)
				{
					foreach (TournamentTeam tournamentTeam in tournamentMatch.Teams)
					{
						foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
						{
							bool flag3 = tournamentParticipant.Character == null;
							if (!flag3)
							{
								bool flag4 = tournamentParticipant.Character.IsGoblin() || tournamentParticipant.Character.IsOrc() || tournamentParticipant.Character.IsDwarf();
								if (flag4)
								{
									Equipment participantWeapons = tortournamentModel.GetParticipantWeapons(tournamentParticipant.Character);
									bool flag5 = participantWeapons != null;
									if (flag5)
									{
										for (int i = 0; i <= 4; i++)
										{
											EquipmentElement equipmentFromSlot = participantWeapons.GetEquipmentFromSlot((EquipmentIndex)i);
											bool flag6 = equipmentFromSlot.Item != null;
											if (flag6)
											{
												tournamentParticipant.MatchEquipment.AddEquipmentToSlotWithoutAgent((EquipmentIndex)i, equipmentFromSlot);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}
}
