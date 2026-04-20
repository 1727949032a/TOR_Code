using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TOR_Core.Models
{
	// Token: 0x02000063 RID: 99
	public class TORMinorFactionsModel : DefaultMinorFactionsModel
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		public override int GetMercenaryAwardFactorToJoinKingdom(Clan mercenaryClan, Kingdom kingdom, bool neededAmountForClanToJoinCalculation = false)
		{
			int num;
			if (neededAmountForClanToJoinCalculation)
			{
				num = base.GetMercenaryAwardFactorToJoinKingdom(mercenaryClan, kingdom, true);
			}
			else
			{
				float num2 = TORMinorFactionsModel.CalculateVanillaMercenaryAwardFactor(mercenaryClan, kingdom);
				float num3 = MathF.Max(1f, MathF.Min(80f, num2));
				float num4 = (num3 - 1f) / 79f;
				int num5 = MathF.Round(100f + num4 * 200f);
				bool flag = mercenaryClan.IsMinorFaction && kingdom.Leader == Hero.MainHero && kingdom.Leader.GetPerkValue(DefaultPerks.Trade.ManOfMeans);
				if (flag)
				{
					num5 = MathF.Round((float)num5 * (1f + DefaultPerks.Trade.ManOfMeans.PrimaryBonus));
				}
				bool flag2 = mercenaryClan.Culture.HasFeat(DefaultCulturalFeats.VlandianRenownMercenaryFeat);
				if (flag2)
				{
					num5 += (int)((float)num5 * 0.15f);
				}
				num = num5;
			}
			return num;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
		private static float CalculateVanillaMercenaryAwardFactor(Clan mercenaryClan, Kingdom kingdom)
		{
			float powerRatioToEnemies = FactionHelper.GetPowerRatioToEnemies(kingdom);
			float num = ((powerRatioToEnemies > 2f) ? 0.5f : ((powerRatioToEnemies > 1f) ? (1f - (powerRatioToEnemies - 1f) * 0.5f) : ((powerRatioToEnemies > 0.5f) ? (1f + (1f - powerRatioToEnemies)) : (1.5f + (0.5f - powerRatioToEnemies)))));
			float num2 = MathF.Sqrt(FactionHelper.GetPowerRatioToTributePayedKingdoms(kingdom));
			float num3 = ((num2 > 1f) ? 1f : (2f - num2));
			float num4 = 1f + (float)mercenaryClan.Leader.Clan.Tier * 0.15f;
			int num5 = 0;
			float num6 = 0f;
			float num7 = 0f;
			foreach (Clan clan in kingdom.Clans)
			{
				bool isUnderMercenaryService = clan.IsUnderMercenaryService;
				if (!isUnderMercenaryService)
				{
					int num8 = ((clan.Leader != kingdom.Leader) ? 1 : 2);
					num6 += (float)(num8 * clan.Leader.Gold);
					num5 += num8;
					bool flag = clan.Leader.Gold < 30000;
					if (flag)
					{
						num7 += (float)num8 * (1f - (float)clan.Leader.Gold / 30000f);
					}
				}
			}
			int num9 = MathF.Min(1000000, kingdom.KingdomBudgetWallet);
			float num10 = (num6 + (float)num9 * 0.5f) / (float)num5;
			float num11 = MathF.Min(3.5f, MathF.Pow((num10 + 2000f) / 10000f, 0.3f)) - 0.5f;
			float num12 = 1f - 0.8f * (num7 / (float)num5);
			float num13 = ((kingdom.Clans.Count < 10) ? (1f + (float)((10 - kingdom.Clans.Count) * (10 - kingdom.Clans.Count)) / 81f) : 1f);
			int num14 = 0;
			foreach (Clan clan2 in kingdom.Clans)
			{
				bool isUnderMercenaryService2 = clan2.IsUnderMercenaryService;
				if (isUnderMercenaryService2)
				{
					num14++;
				}
			}
			int num15 = 0;
			foreach (Town town in kingdom.Fiefs)
			{
				num15 += (town.IsTown ? 2 : 1);
			}
			float num16 = ((num15 < 25) ? (1f + MathF.Min(1f, (float)((25 - num15) * (25 - num15)) * 0.003f)) : 1f);
			bool flag2 = num16 > 1f && num < 1f;
			if (flag2)
			{
				float num17 = MathF.Pow(1f / num, 1f / num16);
				num *= num17;
			}
			bool flag3 = num14 > 0;
			if (flag3)
			{
				bool flag4 = num16 > 1f;
				if (flag4)
				{
					num16 = 1f + (num16 - 1f) / MathF.Sqrt((float)(1 + num14));
				}
				bool flag5 = num > 1f;
				if (flag5)
				{
					num = 1f + (num - 1f) / MathF.Pow((float)(1 + num14), 0.33f);
				}
				bool flag6 = num3 > 1f;
				if (flag6)
				{
					num3 = 1f + (num3 - 1f) / MathF.Sqrt((float)(1 + num14));
				}
			}
			return num13 * num * num3 * num4 * num11 * num12 * num16 * 6f;
		}

		// Token: 0x04000126 RID: 294
		private const float MIN_VANILLA_AWARD_FACTOR = 1f;

		// Token: 0x04000127 RID: 295
		private const float MAX_VANILLA_AWARD_FACTOR = 80f;

		// Token: 0x04000128 RID: 296
		private const int MIN_MERCENARY_AWARD = 100;

		// Token: 0x04000129 RID: 297
		private const int MAX_MERCENARY_AWARD = 300;
	}
}
