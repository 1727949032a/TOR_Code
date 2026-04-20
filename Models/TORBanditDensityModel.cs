using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x0200006A RID: 106
	public class TORBanditDensityModel : DefaultBanditDensityModel
	{
		// Token: 0x060002EC RID: 748 RVA: 0x000144F4 File Offset: 0x000126F4
		public override int GetMaxSupportedNumberOfLootersForClan(Clan clan)
		{
			CampaignTimeModel campaignTimeModel = Campaign.Current.Models.CampaignTimeModel;
			bool flag = (double)campaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow < TORConfig.YearsToEndEarlyCampaign * 84.0;
			int num;
			if (flag)
			{
				num = TORConfig.NumberOfMaximumLooterPartiesEarly;
			}
			else
			{
				bool flag2 = (double)campaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow < TORConfig.YearsToEndMidCampaign * 84.0;
				if (flag2)
				{
					num = TORConfig.NumberOfMaximumLooterParties;
				}
				else
				{
					num = TORConfig.NumberOfMaximumLooterPartiesLate;
				}
			}
			return num;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00014578 File Offset: 0x00012778
		public override int NumberOfMaximumBanditPartiesAroundEachHideout
		{
			get
			{
				return TORConfig.NumberOfMaximumBanditPartiesAroundEachHideout;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0001457F File Offset: 0x0001277F
		public override int NumberOfMaximumBanditPartiesInEachHideout
		{
			get
			{
				return TORConfig.NumberOfMaximumBanditPartiesInEachHideout;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00014586 File Offset: 0x00012786
		public override int NumberOfInitialHideoutsAtEachBanditFaction
		{
			get
			{
				return TORConfig.NumberOfInitialHideoutsAtEachBanditFaction;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001458D File Offset: 0x0001278D
		public override int NumberOfMaximumHideoutsAtEachBanditFaction
		{
			get
			{
				return TORConfig.NumberOfMaximumHideoutsAtEachBanditFaction;
			}
		}

		// Token: 0x04000140 RID: 320
		public const int DAYS_IN_YEAR = 84;
	}
}
