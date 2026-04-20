using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000114 RID: 276
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class ModelPatches
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x00037F70 File Offset: 0x00036170
		[HarmonyPrefix]
		[HarmonyPatch(typeof(DefaultClanFinanceModel), "CalculateShareFactor")]
		public static bool Prefix(ref float __result, Clan clan)
		{
			bool flag = clan == Clan.PlayerClan && clan.Kingdom != null && clan.Kingdom.RulingClan != Clan.PlayerClan;
			bool flag2;
			if (flag)
			{
				__result = 0f;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00037FBC File Offset: 0x000361BC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ChangeClanInfluenceAction), "Apply")]
		private static void Prefix_FreezeHirelingInfluence(Clan clan, ref float amount)
		{
			bool flag = clan != Clan.PlayerClan || !Hero.MainHero.IsEnlisted();
			if (!flag)
			{
				amount = -clan.Influence;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00037FF4 File Offset: 0x000361F4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(DefaultSettlementGarrisonModel), "GetMaximumDailyAutoRecruitmentCount")]
		private static bool Prefix_UncapDailyGarrisonAutoRecruitment(ref int __result)
		{
			__result = int.MaxValue;
			return false;
		}

		// Token: 0x020003DB RID: 987
		internal static class CapturedSettlementGarrisonMoraleFloor
		{
			// Token: 0x06001D15 RID: 7445 RVA: 0x000E32E8 File Offset: 0x000E14E8
			public static void Start(Settlement settlement)
			{
				ModelPatches.CapturedSettlementGarrisonMoraleFloor._activeUntilDayBySettlementId[settlement.StringId] = CampaignTime.DaysFromNow(14f).ToDays;
			}

			// Token: 0x06001D16 RID: 7446 RVA: 0x000E331C File Offset: 0x000E151C
			public static bool IsActiveForGarrison(MobileParty mobileParty)
			{
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				bool flag = currentSettlement == null;
				double num;
				return !flag && ModelPatches.CapturedSettlementGarrisonMoraleFloor._activeUntilDayBySettlementId.TryGetValue(currentSettlement.StringId, out num) && CampaignTime.Now.ToDays < num;
			}

			// Token: 0x04001080 RID: 4224
			internal const float MIN_GARRISON_MORALE = 40f;

			// Token: 0x04001081 RID: 4225
			private const float DURATION_DAYS = 14f;

			// Token: 0x04001082 RID: 4226
			private static readonly Dictionary<string, double> _activeUntilDayBySettlementId = new Dictionary<string, double>();
		}

		// Token: 0x020003DC RID: 988
		[HarmonyPatch(typeof(CampaignEvents), "OnSettlementOwnerChanged")]
		internal static class CapturedSettlementGarrisonMoraleFloorMarkerPatch
		{
			// Token: 0x06001D18 RID: 7448 RVA: 0x000E3378 File Offset: 0x000E1578
			[HarmonyPostfix]
			private static void Postfix(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
			{
				bool flag = settlement == null || !settlement.IsFortification;
				if (!flag)
				{
					bool flag2 = detail != ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege;
					if (!flag2)
					{
						ModelPatches.CapturedSettlementGarrisonMoraleFloor.Start(settlement);
					}
				}
			}
		}

		// Token: 0x020003DD RID: 989
		[HarmonyPatch(typeof(TORPartyMoraleModel), "GetEffectivePartyMorale")]
		internal static class CapturedSettlementGarrisonMoraleFloorMoraleModelPatch
		{
			// Token: 0x06001D19 RID: 7449 RVA: 0x000E33B4 File Offset: 0x000E15B4
			[HarmonyPostfix]
			private static void Postfix(MobileParty mobileParty, ref ExplainedNumber __result)
			{
				bool flag = mobileParty == null || !mobileParty.IsGarrison;
				if (!flag)
				{
					bool flag2 = !ModelPatches.CapturedSettlementGarrisonMoraleFloor.IsActiveForGarrison(mobileParty);
					if (!flag2)
					{
						__result.LimitMin(40f);
					}
				}
			}
		}

		// Token: 0x020003DE RID: 990
		[HarmonyPatch(typeof(DefaultSettlementGarrisonModel), "FindNumberOfTroopsToLeaveToGarrison")]
		internal static class ClampTroopsLeftToGarrisonCapacityPatch
		{
			// Token: 0x06001D1A RID: 7450 RVA: 0x000E33F4 File Offset: 0x000E15F4
			[HarmonyPostfix]
			private static void Postfix(MobileParty mobileParty, Settlement settlement, ref int __result)
			{
				bool flag = settlement == null || !settlement.IsFortification;
				if (!flag)
				{
					MobileParty garrisonParty = settlement.Town.GarrisonParty;
					int numberOfAllMembers = garrisonParty.Party.NumberOfAllMembers;
					int num = (int)Campaign.Current.Models.PartySizeLimitModel.CalculateGarrisonPartySizeLimit(settlement, false).ResultNumber;
					int num2 = num - numberOfAllMembers;
					bool flag2 = num2 < 0;
					if (flag2)
					{
						num2 = 0;
					}
					bool flag3 = __result > num2;
					if (flag3)
					{
						__result = num2;
					}
					bool flag4 = __result < 0;
					if (flag4)
					{
						__result = 0;
					}
				}
			}
		}
	}
}
