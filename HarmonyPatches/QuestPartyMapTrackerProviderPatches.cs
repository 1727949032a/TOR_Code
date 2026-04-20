using System;
using System.Reflection;
using HarmonyLib;
using SandBox.ViewModelCollection.Map.Tracker;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.Quests;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FF RID: 255
	[HarmonyPatch(typeof(MapTrackerProvider))]
	internal static class QuestPartyMapTrackerProviderPatches
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x000343C0 File Offset: 0x000325C0
		[HarmonyPostfix]
		[HarmonyPatch("CanAddMobileParty")]
		private static void CanAddMobilePartyPostfix(MobileParty party, ref bool __result)
		{
			bool flag = __result;
			if (!flag)
			{
				bool flag2 = !party.IsCurrentlyUsedByAQuest;
				if (!flag2)
				{
					bool flag3 = !(party.PartyComponent is QuestPartyComponent);
					if (!flag3)
					{
						bool flag4 = Campaign.Current.VisualTrackerManager.CheckTracked(party);
						if (flag4)
						{
							__result = true;
						}
					}
				}
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00034414 File Offset: 0x00032614
		[HarmonyPostfix]
		[HarmonyPatch("OnPartyQuestStatusChanged")]
		private static void OnPartyQuestStatusChangedPostfix(MapTrackerProvider __instance, MobileParty mobileParty, bool isUsedByQuest)
		{
			bool flag = !isUsedByQuest;
			if (!flag)
			{
				bool flag2 = !(mobileParty.PartyComponent is QuestPartyComponent);
				if (!flag2)
				{
					bool flag3 = !Campaign.Current.VisualTrackerManager.CheckTracked(mobileParty);
					if (!flag3)
					{
						MethodInfo methodInfo = AccessTools.Method(typeof(MapTrackerProvider), "AddIfEligible", new Type[] { typeof(MobileParty) }, null);
						methodInfo.Invoke(__instance, new object[] { mobileParty });
					}
				}
			}
		}
	}
}
