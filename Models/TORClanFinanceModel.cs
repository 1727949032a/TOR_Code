using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000072 RID: 114
	public class TORClanFinanceModel : DefaultClanFinanceModel
	{
		// Token: 0x0600031F RID: 799 RVA: 0x00015C70 File Offset: 0x00013E70
		public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			long num = 0L;
			bool flag = clan != null && !includeDescriptions && !includeDetails;
			bool flag2 = flag;
			if (flag2)
			{
				num = Stopwatch.GetTimestamp();
				string stringId = clan.StringId;
				TORClanFinanceModel.ClanGoldChangeCacheEntry clanGoldChangeCacheEntry;
				bool flag3 = TORClanFinanceModel._goldChangeCache.TryGetValue(stringId, out clanGoldChangeCacheEntry) && clanGoldChangeCacheEntry.ApplyWithdrawals == applyWithdrawals && clanGoldChangeCacheEntry.IncludeDetails == includeDetails && num - clanGoldChangeCacheEntry.Timestamp <= TORClanFinanceModel.GoldChangeCacheTtlTicks;
				if (flag3)
				{
					return clanGoldChangeCacheEntry.Value;
				}
			}
			ExplainedNumber explainedNumber = base.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
			this.AddCareerPerkBenefits(clan, ref explainedNumber);
			bool flag4 = explainedNumber.ResultNumber < 0f && clan.Kingdom != null && clan != Clan.PlayerClan && !clan.IsMinorFaction && clan.Gold < 200000;
			if (flag4)
			{
				IEnumerable<ValueTuple<string, float>> enumerable = from x in explainedNumber.GetLines()
					where x.Item1 == TORClanFinanceModel._cheatGoldAdjustmentName
					select x;
				bool flag5 = enumerable != null && enumerable.Count<ValueTuple<string, float>>() < 1;
				if (flag5)
				{
					this.AdjustIncomeForAI(ref explainedNumber);
				}
			}
			bool flag6 = Hero.MainHero.Clan == clan;
			if (flag6)
			{
				bool flag7 = Hero.MainHero.IsEnlisted();
				if (flag7)
				{
					ServeAsAHirelingHelpers.AddHirelingWage(Hero.MainHero, ref explainedNumber);
				}
			}
			bool flag8 = flag;
			if (flag8)
			{
				bool flag9 = num == 0L;
				if (flag9)
				{
					num = Stopwatch.GetTimestamp();
				}
				TORClanFinanceModel._goldChangeCache[clan.StringId] = new TORClanFinanceModel.ClanGoldChangeCacheEntry
				{
					Timestamp = num,
					ApplyWithdrawals = applyWithdrawals,
					IncludeDetails = includeDetails,
					Value = explainedNumber
				};
			}
			return explainedNumber;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00015E20 File Offset: 0x00014020
		public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
		{
			ExplainedNumber explainedNumber = base.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
			this.AddCareerPerkBenefits(clan, ref explainedNumber);
			IEnumerable<ValueTuple<string, float>> enumerable = from x in this.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, false).GetLines()
				where x.Item1 == TORClanFinanceModel._cheatGoldAdjustmentName
				select x;
			bool flag = enumerable != null && enumerable.Count<ValueTuple<string, float>>() > 0;
			if (flag)
			{
				explainedNumber.Add(enumerable.FirstOrDefault<ValueTuple<string, float>>().Item2, new TextObject(TORClanFinanceModel._cheatGoldAdjustmentName, null), null);
			}
			bool flag2 = Hero.MainHero.Clan == clan;
			if (flag2)
			{
				bool flag3 = Hero.MainHero.IsEnlisted();
				if (flag3)
				{
					ServeAsAHirelingHelpers.AddHirelingWage(Hero.MainHero, ref explainedNumber);
				}
			}
			return explainedNumber;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00015EEC File Offset: 0x000140EC
		private void AddCareerPerkBenefits(Clan clan, ref ExplainedNumber income)
		{
			bool flag = clan != Clan.PlayerClan;
			if (!flag)
			{
				Hero mainHero = Hero.MainHero;
				bool flag2 = mainHero.HasAnyCareer();
				if (flag2)
				{
					List<string> allCareerChoices = mainHero.GetAllCareerChoices();
					bool flag3 = allCareerChoices.Contains("MercenaryLordPassive3");
					if (flag3)
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("MercenaryLordPassive3");
						int num = MathF.Ceiling(clan.Influence * (1f / Campaign.Current.Models.ClanFinanceModel.RevenueSmoothenFraction())) * clan.MercenaryAwardMultiplier;
						float num2 = (float)mainHero.GetSkillValue(DefaultSkills.Trade) / 300f;
						float num3 = (float)num * num2;
						income.Add((float)((int)num3), choice.BelongsToGroup.Name, null);
					}
				}
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00015FAC File Offset: 0x000141AC
		private void AdjustIncomeForAI(ref ExplainedNumber num)
		{
			num.Add(Math.Abs(num.ResultNumber) + (float)TORConfig.AIGoldAdjustmentAmount, new TextObject(TORClanFinanceModel._cheatGoldAdjustmentName, null), null);
		}

		// Token: 0x04000141 RID: 321
		private static readonly string _cheatGoldAdjustmentName = "AI Gold Adjustment";

		// Token: 0x04000142 RID: 322
		private const double GOLD_CHANGE_CACHE_TTL_SECONDS = 0.5;

		// Token: 0x04000143 RID: 323
		private static readonly long GoldChangeCacheTtlTicks = (long)((double)Stopwatch.Frequency * 0.5);

		// Token: 0x04000144 RID: 324
		private static readonly Dictionary<string, TORClanFinanceModel.ClanGoldChangeCacheEntry> _goldChangeCache = new Dictionary<string, TORClanFinanceModel.ClanGoldChangeCacheEntry>();

		// Token: 0x02000367 RID: 871
		private sealed class ClanGoldChangeCacheEntry
		{
			// Token: 0x04000F41 RID: 3905
			public long Timestamp;

			// Token: 0x04000F42 RID: 3906
			public bool ApplyWithdrawals;

			// Token: 0x04000F43 RID: 3907
			public bool IncludeDetails;

			// Token: 0x04000F44 RID: 3908
			public ExplainedNumber Value;
		}
	}
}
