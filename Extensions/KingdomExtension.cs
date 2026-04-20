using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TOR_Core.CampaignMechanics.Diplomacy;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017C RID: 380
	public static class KingdomExtension
	{
		// Token: 0x06000AE1 RID: 2785 RVA: 0x0006AD84 File Offset: 0x00068F84
		public static bool IsAllyTriggered(this IFaction obj)
		{
			KingdomExtension.KingdomAdditionalInfo kingdomAdditionalInfo;
			bool flag = KingdomExtension.ExtraData.TryGetValue(obj, out kingdomAdditionalInfo);
			return flag && kingdomAdditionalInfo.IsAllyTriggered;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0006ADB4 File Offset: 0x00068FB4
		public static void SetAllyTriggered(this IFaction obj, bool value)
		{
			KingdomExtension.KingdomAdditionalInfo orCreateValue = KingdomExtension.ExtraData.GetOrCreateValue(obj);
			orCreateValue.IsAllyTriggered = value;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0006ADD8 File Offset: 0x00068FD8
		public static bool IsCoastalKingdom(this Kingdom kingdom)
		{
			return kingdom.StringId == "nordland" || kingdom.StringId == "ostland" || kingdom.StringId == "wasteland" || kingdom.StringId == "couronne" || kingdom.StringId == "anguille" || kingdom.StringId == "lyonesse" || kingdom.StringId == "mousillon" || kingdom.StringId == "bordeleaux" || kingdom.StringId == "brionne";
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0006AE90 File Offset: 0x00069090
		public static bool IsCastleFaction(this Kingdom kingdom)
		{
			return kingdom.RulingClan.IsCastleFaction();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0006AEB0 File Offset: 0x000690B0
		public static IEnumerable<Kingdom> GetTradeAgreementKingdoms(this Kingdom kingdom)
		{
			KingdomExtension.<>c__DisplayClass6_0 CS$<>8__locals1 = new KingdomExtension.<>c__DisplayClass6_0();
			CS$<>8__locals1.kingdom = kingdom;
			KingdomExtension.<>c__DisplayClass6_0 CS$<>8__locals2 = CS$<>8__locals1;
			Campaign campaign = Campaign.Current;
			CS$<>8__locals2.tradeAgreementBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<TradeAgreementsCampaignBehavior>() : null);
			bool flag = CS$<>8__locals1.tradeAgreementBehavior == null;
			IEnumerable<Kingdom> enumerable;
			if (flag)
			{
				enumerable = Enumerable.Empty<Kingdom>();
			}
			else
			{
				enumerable = from k in Kingdom.All
					where k != CS$<>8__locals1.kingdom && !k.IsEliminated
					where CS$<>8__locals1.tradeAgreementBehavior.HasTradeAgreement(CS$<>8__locals1.kingdom, k)
					select k;
			}
			return enumerable;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0006AF24 File Offset: 0x00069124
		public static int GetTradeAgreementCount(this Kingdom kingdom)
		{
			return kingdom.GetTradeAgreementKingdoms().Count<Kingdom>();
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0006AF44 File Offset: 0x00069144
		public static bool HasTradeAgreementWith(this Kingdom kingdom, Kingdom otherKingdom)
		{
			Campaign campaign = Campaign.Current;
			TradeAgreementsCampaignBehavior tradeAgreementsCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<TradeAgreementsCampaignBehavior>() : null);
			bool flag = tradeAgreementsCampaignBehavior == null;
			return !flag && tradeAgreementsCampaignBehavior.HasTradeAgreement(kingdom, otherKingdom);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0006AF7C File Offset: 0x0006917C
		public static IEnumerable<Kingdom> GetEnemyKingdoms(this Kingdom kingdom)
		{
			bool flag = kingdom == null;
			IEnumerable<Kingdom> enumerable;
			if (flag)
			{
				enumerable = Enumerable.Empty<Kingdom>();
			}
			else
			{
				enumerable = Kingdom.All.Where((Kingdom k) => k != kingdom && !k.IsEliminated && kingdom.IsAtWarWith(k));
			}
			return enumerable;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0006AFC8 File Offset: 0x000691C8
		public static float GetTotalEnemyStrength(this Kingdom kingdom)
		{
			return kingdom.GetEnemyKingdoms().Sum((Kingdom k) => k.CurrentTotalStrength);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0006B004 File Offset: 0x00069204
		public static IEnumerable<Kingdom> GetAlliedKingdoms(this IFaction faction)
		{
			Kingdom kingdom = faction as Kingdom;
			return (kingdom != null) ? kingdom.GetAlliedKingdoms() : null;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0006B02C File Offset: 0x0006922C
		public static IEnumerable<Kingdom> GetAlliedKingdoms(this Kingdom kingdom)
		{
			bool flag = kingdom == null;
			IEnumerable<Kingdom> enumerable;
			if (flag)
			{
				enumerable = Enumerable.Empty<Kingdom>();
			}
			else
			{
				enumerable = Kingdom.All.Where((Kingdom k) => k != kingdom && !k.IsEliminated && kingdom.IsAllyWith(k));
			}
			return enumerable;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0006B078 File Offset: 0x00069278
		public static int GetAllianceCount(this Kingdom kingdom)
		{
			return kingdom.GetAlliedKingdoms().Count<Kingdom>();
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0006B098 File Offset: 0x00069298
		public static int GetWarCount(this Kingdom kingdom)
		{
			return kingdom.GetEnemyKingdoms().Count<Kingdom>();
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0006B0B8 File Offset: 0x000692B8
		public static float GetAllianceTotalStrength(this Kingdom kingdom)
		{
			bool flag = kingdom == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = kingdom.CurrentTotalStrength;
				foreach (Kingdom kingdom2 in kingdom.GetAlliedKingdoms())
				{
					num2 += kingdom2.CurrentTotalStrength;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0006B12C File Offset: 0x0006932C
		public static float GetTotalEnemyAllianceStrength(this Kingdom kingdom)
		{
			bool flag = kingdom == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = 0f;
				foreach (Kingdom kingdom2 in kingdom.GetEnemyKingdoms())
				{
					num2 += kingdom2.GetAllianceTotalStrength();
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0006B1A0 File Offset: 0x000693A0
		public static void SetAlliance(this Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = kingdom1 == null || kingdom2 == null;
			if (!flag)
			{
				Campaign campaign = Campaign.Current;
				IAllianceCampaignBehavior allianceCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<IAllianceCampaignBehavior>() : null);
				if (allianceCampaignBehavior != null)
				{
					allianceCampaignBehavior.StartAlliance(kingdom1, kingdom2);
				}
			}
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0006B1E0 File Offset: 0x000693E0
		public static void SetAllianceClean(this Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = kingdom1 == null || kingdom2 == null;
			if (!flag)
			{
				List<Kingdom> list = kingdom1.GetEnemyKingdoms().ToList<Kingdom>();
				List<Kingdom> list2 = kingdom2.GetEnemyKingdoms().ToList<Kingdom>();
				Campaign campaign = Campaign.Current;
				IAllianceCampaignBehavior allianceCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<IAllianceCampaignBehavior>() : null);
				if (allianceCampaignBehavior != null)
				{
					allianceCampaignBehavior.StartAlliance(kingdom1, kingdom2);
				}
				KingdomExtension.JoinAllyWars(kingdom1, kingdom2, list2);
				KingdomExtension.JoinAllyWars(kingdom2, kingdom1, list);
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0006B248 File Offset: 0x00069448
		private static void JoinAllyWars(Kingdom kingdom, Kingdom ally, List<Kingdom> allyEnemies)
		{
			Campaign campaign = Campaign.Current;
			TORAllianceWarBehavior torallianceWarBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<TORAllianceWarBehavior>() : null);
			foreach (Kingdom kingdom2 in allyEnemies)
			{
				bool flag = kingdom.IsAtWarWith(kingdom2);
				if (!flag)
				{
					CultureObject culture = kingdom2.Culture;
					bool flag2 = ((culture != null) ? culture.StringId : null) == "chaos_culture";
					if (!flag2)
					{
						bool flag3 = kingdom2 == kingdom;
						if (!flag3)
						{
							if (torallianceWarBehavior != null)
							{
								torallianceWarBehavior.MarkAsAllianceWar(kingdom, kingdom2, ally);
							}
							DeclareWarAction.ApplyByKingdomDecision(kingdom, kingdom2);
						}
					}
				}
			}
		}

		// Token: 0x040007F8 RID: 2040
		private static readonly ConditionalWeakTable<IFaction, KingdomExtension.KingdomAdditionalInfo> ExtraData = new ConditionalWeakTable<IFaction, KingdomExtension.KingdomAdditionalInfo>();

		// Token: 0x0200045F RID: 1119
		private class KingdomAdditionalInfo
		{
			// Token: 0x040013AA RID: 5034
			public bool IsAllyTriggered = false;
		}
	}
}
