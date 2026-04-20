using System;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000102 RID: 258
	[HarmonyPatch]
	public static class HideoutPatches
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00034B50 File Offset: 0x00032D50
		private static bool CanAttackHideout()
		{
			HideoutModel hideoutModel = Campaign.Current.Models.HideoutModel;
			float currentHourInDay = CampaignTime.Now.CurrentHourInDay;
			return currentHourInDay >= (float)hideoutModel.CanAttackHideoutStartTime || currentHourInDay < (float)hideoutModel.CanAttackHideoutEndTime;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00034B98 File Offset: 0x00032D98
		[HarmonyPrefix]
		[HarmonyPatch(typeof(HideoutCampaignBehavior), "game_menu_hideout_sneak_in_on_condition")]
		public static bool DisableSneakForGreenskins(MenuCallbackArgs args, ref bool __result)
		{
			bool flag = Hero.MainHero.Culture.StringId == "aserai";
			bool flag2;
			if (flag)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
				__result = MenuHelper.SetOptionProperties(args, false, true, TORTextHelper.GetTextObject("tor_hideout_greenskin_no_sneak", "You are too clumsy to sneak in undetected.", false));
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00034BF0 File Offset: 0x00032DF0
		[HarmonyPostfix]
		[HarmonyPatch(typeof(HideoutCampaignBehavior), "game_menu_wait_until_nightfall_on_condition")]
		public static void DisableWaitForNightfallForGreenskins(MenuCallbackArgs args, ref bool __result)
		{
			bool flag = Hero.MainHero.Culture.StringId == "aserai" && !HideoutPatches.CanAttackHideout();
			if (flag)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Wait;
				__result = MenuHelper.SetOptionProperties(args, false, true, TORTextHelper.GetTextObject("tor_hideout_greenskin_no_wait", "You are too clumsy to sneak in undetected. Why even wait?", false));
			}
		}
	}
}
