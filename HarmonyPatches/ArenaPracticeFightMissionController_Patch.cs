using System;
using System.Collections.Generic;
using HarmonyLib;
using SandBox.Missions.MissionLogics.Arena;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F3 RID: 243
	[HarmonyPatch(typeof(ArenaPracticeFightMissionController))]
	public class ArenaPracticeFightMissionController_Patch
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x000321D4 File Offset: 0x000303D4
		[HarmonyPrefix]
		[HarmonyPatch("AddRandomWeapons")]
		public static bool AddRandomWeapons_Prefix(Equipment equipment, int spawnIndex, ArenaPracticeFightMissionController __instance)
		{
			List<CharacterObject> list = (List<CharacterObject>)AccessTools.Field(typeof(ArenaPracticeFightMissionController), "_participantCharacters").GetValue(__instance);
			CharacterObject characterObject = null;
			bool flag = spawnIndex == 0;
			if (flag)
			{
				characterObject = CharacterObject.PlayerCharacter;
			}
			else
			{
				bool flag2 = list != null && spawnIndex > 0 && spawnIndex <= list.Count;
				if (flag2)
				{
					characterObject = list[spawnIndex - 1];
				}
			}
			bool flag3 = characterObject != null && (characterObject.IsOrc() || characterObject.IsGoblin() || characterObject.IsDwarf());
			bool flag7;
			if (flag3)
			{
				TORTournamentModel tortournamentModel = Campaign.Current.Models.TournamentModel as TORTournamentModel;
				bool flag4 = tortournamentModel != null;
				if (flag4)
				{
					Equipment participantWeapons = tortournamentModel.GetParticipantWeapons(characterObject);
					bool flag5 = participantWeapons != null;
					if (flag5)
					{
						for (int i = 0; i <= 4; i++)
						{
							EquipmentElement equipmentFromSlot = participantWeapons.GetEquipmentFromSlot((EquipmentIndex)i);
							bool flag6 = equipmentFromSlot.Item != null;
							if (flag6)
							{
								equipment.AddEquipmentToSlotWithoutAgent((EquipmentIndex)i, equipmentFromSlot);
							}
						}
					}
				}
				flag7 = false;
			}
			else
			{
				flag7 = true;
			}
			return flag7;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000322F0 File Offset: 0x000304F0
		[HarmonyPostfix]
		[HarmonyPatch("CheckPracticeEndedForPlayer")]
		public static void CheckPracticeEndedForPlayer_Postfix(bool __result, ArenaPracticeFightMissionController __instance)
		{
			bool flag = !__result;
			if (!flag)
			{
				bool flag2 = __instance.RemainingOpponentCount != 0;
				if (!flag2)
				{
					Mission mission = Mission.Current;
					bool flag3 = ((mission != null) ? mission.MainAgent : null) == null || !Mission.Current.MainAgent.IsActive();
					if (!flag3)
					{
						TORCampaignEvents instance = TORCampaignEvents.Instance;
						if (instance != null)
						{
							instance.OnPracticeFightWon(Hero.MainHero, __instance.OpponentCountBeatenByPlayer);
						}
					}
				}
			}
		}
	}
}
