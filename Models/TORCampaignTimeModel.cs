using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace TOR_Core.Models
{
	// Token: 0x0200006F RID: 111
	internal class TORCampaignTimeModel : DefaultCampaignTimeModel
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00014E50 File Offset: 0x00013050
		public override CampaignTime CampaignStartTime
		{
			get
			{
				return CampaignTime.Years(2502f) + CampaignTime.Weeks(4f) + CampaignTime.Days(5f) + CampaignTime.Hours(12f);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00014E9C File Offset: 0x0001309C
		public override int SunRise
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00014EB0 File Offset: 0x000130B0
		public override int SunSet
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00014EC4 File Offset: 0x000130C4
		public override long TimeTicksPerMillisecond
		{
			get
			{
				return 10L;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00014EDC File Offset: 0x000130DC
		public override int MillisecondInSecond
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00014EF4 File Offset: 0x000130F4
		public override int SecondsInMinute
		{
			get
			{
				return 60;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00014F08 File Offset: 0x00013108
		public override int MinutesInHour
		{
			get
			{
				return 60;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00014F1C File Offset: 0x0001311C
		public override int HoursInDay
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00014F30 File Offset: 0x00013130
		public override int DaysInWeek
		{
			get
			{
				bool flag = Campaign.Current.Options.AccelerationMode != GameAccelerationMode.Fast;
				int num;
				if (flag)
				{
					num = 7;
				}
				else
				{
					num = 3;
				}
				return num;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00014F64 File Offset: 0x00013164
		public override int WeeksInSeason
		{
			get
			{
				bool flag = Campaign.Current.Options.AccelerationMode != GameAccelerationMode.Fast;
				int num;
				if (flag)
				{
					num = 3;
				}
				else
				{
					num = 2;
				}
				return num;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00014F98 File Offset: 0x00013198
		public override int SeasonsInYear
		{
			get
			{
				return 4;
			}
		}
	}
}
