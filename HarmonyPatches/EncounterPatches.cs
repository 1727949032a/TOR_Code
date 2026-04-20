using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.PostBattleLoot;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000100 RID: 256
	[HarmonyPatch]
	public static class EncounterPatches
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x00034498 File Offset: 0x00032698
		internal static bool ShouldBypassDeadHirelingEncounter()
		{
			bool flag = !Hero.MainHero.IsEnlisted() || ServeAsAHirelingCampaignBehavior.IsStartingBattle;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = PlayerEncounter.EncounterSettlement != null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					PlayerEncounter playerEncounter = PlayerEncounter.Current;
					bool flag4 = playerEncounter == null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
						bool flag5;
						if (playerEncounter.EncounterState != PlayerEncounterState.End && (playerMapEvent == null || playerMapEvent.State != MapEventState.WaitingRemoval))
						{
							MapEvent battle = PlayerEncounter.Battle;
							flag5 = battle != null && battle.HasWinner;
						}
						else
						{
							flag5 = true;
						}
						flag2 = flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00034520 File Offset: 0x00032720
		[HarmonyPrefix]
		[HarmonyPatch(typeof(VillageHostileActionCampaignBehavior), "village_raid_game_menu_init")]
		public static bool VillageRaidGameMenuInitPrefix(MenuCallbackArgs args)
		{
			bool flag = PlayerEncounter.EncounterSettlement == null;
			bool flag4;
			if (flag)
			{
				bool flag2 = Hero.MainHero.IsEnlisted();
				if (flag2)
				{
					Hero enlistingHero = Hero.MainHero.GetEnlistingHero();
					MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
					Settlement currentSettlement = enlistingHero.CurrentSettlement;
					bool flag3 = currentSettlement != null;
					if (flag3)
					{
						MBTextManager.SetTextVariable("VILLAGE_NAME", currentSettlement.Name, false);
					}
				}
				else
				{
					MBTextManager.SetTextVariable("VILLAGE_NAME", "unknown_settlement", false);
				}
				flag4 = false;
			}
			else
			{
				flag4 = true;
			}
			return flag4;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000345A8 File Offset: 0x000327A8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(VillageHostileActionCampaignBehavior), "wait_menu_start_raiding_on_condition")]
		public static bool WaitMenuStartRaidingOnConditionPrefix(MenuCallbackArgs args, ref bool __result)
		{
			bool flag = Hero.MainHero.IsEnlisted();
			bool flag2;
			if (flag)
			{
				__result = false;
				GameMenu.SwitchToMenu("hireling_menu");
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000345DC File Offset: 0x000327DC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(GameMenu), "ActivateGameMenu")]
		public static bool ActivateGameMenuPrefix(ref string menuId)
		{
			bool flag = menuId == "encounter" && Hero.MainHero.IsEnlisted();
			if (flag)
			{
				bool isStartingBattle = ServeAsAHirelingCampaignBehavior.IsStartingBattle;
				if (isStartingBattle)
				{
					return true;
				}
				bool flag2 = EncounterPatches.ShouldBypassDeadHirelingEncounter();
				if (flag2)
				{
					bool flag3 = ServeAsAHirelingCampaignBehavior.TryFinalizeTrackedHirelingVictory();
					if (flag3)
					{
						return false;
					}
					bool flag4 = ServeAsAHirelingCampaignBehavior.CleanupTrackedDeadHirelingResultEncounter();
					if (flag4)
					{
						menuId = "hireling_menu";
						ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
						return true;
					}
					menuId = "hireling_menu";
					ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
					return true;
				}
				else
				{
					bool flag5 = ServeAsAHirelingCampaignBehavior.TryFinalizeTrackedHirelingVictory();
					if (flag5)
					{
						return false;
					}
					bool flag6 = ServeAsAHirelingCampaignBehavior.CleanupTrackedDeadHirelingResultEncounter();
					if (flag6)
					{
						menuId = "hireling_menu";
						ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
						return true;
					}
					PlayerEncounter playerEncounter = PlayerEncounter.Current;
					bool flag7 = playerEncounter != null && PlayerEncounter.EncounterSettlement == null;
					if (flag7)
					{
						return true;
					}
					Campaign campaign = Campaign.Current;
					ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
					MobileParty mobileParty;
					if (serveAsAHirelingCampaignBehavior == null)
					{
						mobileParty = null;
					}
					else
					{
						Hero enlistingLord = serveAsAHirelingCampaignBehavior.EnlistingLord;
						mobileParty = ((enlistingLord != null) ? enlistingLord.PartyBelongedTo : null);
					}
					MobileParty mobileParty2 = mobileParty;
					MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
					MapEvent mapEvent = ((partyBelongedTo != null) ? partyBelongedTo.MapEvent : null);
					MobileParty partyBelongedTo2 = Hero.MainHero.PartyBelongedTo;
					BattleSideEnum? battleSideEnum;
					if (partyBelongedTo2 == null)
					{
						battleSideEnum = null;
					}
					else
					{
						MapEventSide mapEventSide = partyBelongedTo2.MapEventSide;
						battleSideEnum = ((mapEventSide != null) ? new BattleSideEnum?(mapEventSide.MissionSide) : null);
					}
					BattleSideEnum? battleSideEnum2 = battleSideEnum;
					BattleSideEnum? battleSideEnum3;
					if (mobileParty2 == null)
					{
						battleSideEnum3 = null;
					}
					else
					{
						MapEventSide mapEventSide2 = mobileParty2.MapEventSide;
						battleSideEnum3 = ((mapEventSide2 != null) ? new BattleSideEnum?(mapEventSide2.MissionSide) : null);
					}
					BattleSideEnum? battleSideEnum4 = battleSideEnum3;
					bool flag8 = ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(mapEvent, battleSideEnum2) || ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent((mobileParty2 != null) ? mobileParty2.MapEvent : null, battleSideEnum4);
					bool flag9 = ServeAsAHirelingCampaignBehavior.HasPendingNativeEncounterCleanup();
					bool flag10 = flag8;
					if (flag10)
					{
						menuId = "hireling_battle_menu";
					}
					else
					{
						bool flag11 = flag9;
						if (flag11)
						{
							return true;
						}
						menuId = "hireling_menu";
					}
				}
			}
			return true;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000347DC File Offset: 0x000329DC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(GameMenu), "SwitchToMenu")]
		public static bool SwitchToMenuPrefix(ref string menuId)
		{
			bool flag = !Hero.MainHero.IsEnlisted() || !ServeAsAHirelingCampaignBehavior.InPostBattleTransition;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = menuId != "menu_settlement_taken" && menuId != "menu_settlement_taken_player_leader" && menuId != "menu_settlement_taken_player_army_member" && menuId != "menu_settlement_taken_player_participant";
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					menuId = "hireling_menu";
					ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00034860 File Offset: 0x00032A60
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PlayerEncounter), "Finish")]
		public static bool PlayerEncounterFinishPrefix()
		{
			bool flag = !Hero.MainHero.IsEnlisted() || !ServeAsAHirelingCampaignBehavior.InPostBattleTransition;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = PlayerEncounter.EncounterSettlement == null;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Campaign campaign = Campaign.Current;
					ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
					MobileParty mobileParty;
					if (serveAsAHirelingCampaignBehavior == null)
					{
						mobileParty = null;
					}
					else
					{
						Hero enlistingLord = serveAsAHirelingCampaignBehavior.EnlistingLord;
						mobileParty = ((enlistingLord != null) ? enlistingLord.PartyBelongedTo : null);
					}
					MobileParty mobileParty2 = mobileParty;
					bool flag4;
					if (!ServeAsAHirelingCampaignBehavior.IsOngoingHirelingMapEvent(MapEvent.PlayerMapEvent))
					{
						MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
						if (!ServeAsAHirelingCampaignBehavior.IsOngoingHirelingMapEvent((partyBelongedTo != null) ? partyBelongedTo.MapEvent : null))
						{
							flag4 = ServeAsAHirelingCampaignBehavior.IsOngoingHirelingMapEvent((mobileParty2 != null) ? mobileParty2.MapEvent : null);
							goto IL_00A1;
						}
					}
					flag4 = true;
					IL_00A1:
					bool flag5 = flag4;
					bool flag6 = !flag5;
					flag2 = flag6;
				}
			}
			return flag2;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00034928 File Offset: 0x00032B28
		[HarmonyPrefix]
		[HarmonyPatch(typeof(GainKingdomInfluenceAction), "ApplyForBattle")]
		public static bool GainKingdomInfluenceActionApplyForBattlePrefix(Hero hero, float value)
		{
			bool flag = ServeAsAHirelingCampaignBehavior.ShouldSuppressHirelingBattleInfluence(hero, value);
			return !flag;
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0003494C File Offset: 0x00032B4C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PlayerEncounter), "DoCaptureHeroes")]
		public static bool DoCaptureHeroesPrefix(PlayerEncounter __instance)
		{
			bool flag = ServeAsAHirelingCampaignBehavior.TryFinalizeTrackedHirelingVictory() || ServeAsAHirelingCampaignBehavior.TryFinalizeTrackedHirelingVictoryFromCaptureHeroes();
			return !flag;
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00034978 File Offset: 0x00032B78
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ChangeClanInfluenceAction), "Apply", new Type[]
		{
			typeof(Clan),
			typeof(float)
		})]
		public static bool ChangeClanInfluenceActionApplyPrefix(Clan clan, float amount)
		{
			bool flag = ServeAsAHirelingCampaignBehavior.ShouldSuppressHirelingInfluenceGain(clan, amount);
			return !flag;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0003499C File Offset: 0x00032B9C
		private static void ClearRoster(TroopRoster roster)
		{
			bool flag = roster == null;
			if (!flag)
			{
				List<TroopRosterElement> list = roster.GetTroopRoster().ToList<TroopRosterElement>();
				foreach (TroopRosterElement troopRosterElement in list)
				{
					bool flag2 = troopRosterElement.Number > 0;
					if (flag2)
					{
						roster.AddToCounts(troopRosterElement.Character, -troopRosterElement.Number, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00034A2C File Offset: 0x00032C2C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PlayerEncounter), "DoApplyMapEventResults")]
		public static void DoApplyMapEventResultsPostfix()
		{
			bool flag = !Hero.MainHero.IsEnlisted();
			if (!flag)
			{
				ServeAsAHirelingCampaignBehavior.ClearCurrentHirelingLoot();
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00034A54 File Offset: 0x00032C54
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MapEvent), "GetMemberRosterReceivingLootShare")]
		public static void GetMemberRosterPostfix(MapEvent __instance, TroopRoster __result)
		{
			bool flag = __result == null;
			if (!flag)
			{
				bool flag2 = ServeAsAHirelingCampaignBehavior.ShouldSuppressTrackedHirelingBattleLoot(__instance);
				if (flag2)
				{
					EncounterPatches.ClearRoster(__result);
					PendingLootedTroopManager.ResetAllPendingState();
				}
				else
				{
					bool hasPendingModifications = PendingLootedTroopManager.HasPendingModifications;
					if (hasPendingModifications)
					{
						PendingLootedTroopManager.ApplyMemberModifications(__result);
						PendingLootedTroopManager.ConsumeMemberModifications();
					}
				}
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00034AA0 File Offset: 0x00032CA0
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MapEvent), "GetPrisonerRosterReceivingLootShare")]
		public static void GetPrisonerRosterPostfix(MapEvent __instance, TroopRoster __result)
		{
			bool flag = __result == null;
			if (!flag)
			{
				bool flag2 = ServeAsAHirelingCampaignBehavior.ShouldSuppressTrackedHirelingBattleLoot(__instance);
				if (flag2)
				{
					EncounterPatches.ClearRoster(__result);
					PendingLootedTroopManager.ResetAllPendingState();
				}
				else
				{
					bool hasPendingModifications = PendingLootedTroopManager.HasPendingModifications;
					if (hasPendingModifications)
					{
						PendingLootedTroopManager.ApplyPrisonerModifications(__result);
						PendingLootedTroopManager.ConsumePrisonerModifications();
					}
				}
			}
		}
	}
}
