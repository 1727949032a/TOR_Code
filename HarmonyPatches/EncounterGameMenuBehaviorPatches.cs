using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TOR_Core.CampaignMechanics.ServeAsAHireling;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000101 RID: 257
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class EncounterGameMenuBehaviorPatches
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x00034AEC File Offset: 0x00032CEC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(EncounterGameMenuBehavior), "game_menu_encounter_on_init")]
		public static bool EncounterGameMenuOnInitPrefix(MenuCallbackArgs args)
		{
			bool flag = !EncounterPatches.ShouldBypassDeadHirelingEncounter();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = ServeAsAHirelingCampaignBehavior.TryFinalizeTrackedHirelingVictory();
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = ServeAsAHirelingCampaignBehavior.CleanupTrackedDeadHirelingResultEncounter();
					if (flag4)
					{
						GameMenu.SwitchToMenu("hireling_menu");
						ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
						flag2 = false;
					}
					else
					{
						GameMenu.SwitchToMenu("hireling_menu");
						ServeAsAHirelingCampaignBehavior.MarkHirelingWaitMenuShown();
						flag2 = false;
					}
				}
			}
			return flag2;
		}
	}
}
