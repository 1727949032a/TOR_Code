using System;
using System.IO;
using System.Xml.Serialization;
using NLog;

namespace TOR_Core.Utilities
{
	// Token: 0x02000042 RID: 66
	public static class TORConfig
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000049B4 File Offset: 0x00002BB4
		public static int FakeBannerFrequency
		{
			get
			{
				return TORConfig._config.FakeBannerFrequency;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000049C0 File Offset: 0x00002BC0
		public static int MaximumCustomResourceValue
		{
			get
			{
				return TORConfig._config.MaximumCustomResourceValue;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000049CC File Offset: 0x00002BCC
		public static int NumberOfTroopsPerFormationWithStandard
		{
			get
			{
				return TORConfig._config.NumberOfTroopsPerFormationWithStandard;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000049D8 File Offset: 0x00002BD8
		public static double YearsToEndEarlyCampaign
		{
			get
			{
				return TORConfig._config.YearsToEndEarlyCampaign;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000049E4 File Offset: 0x00002BE4
		public static double YearsToEndMidCampaign
		{
			get
			{
				return TORConfig._config.YearsToEndMidCampaign;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000049F0 File Offset: 0x00002BF0
		public static int NumberOfMaximumLooterPartiesEarly
		{
			get
			{
				return TORConfig._config.NumberOfMaximumLooterPartiesEarly;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000049FC File Offset: 0x00002BFC
		public static int NumberOfMaximumLooterParties
		{
			get
			{
				return TORConfig._config.NumberOfMaximumLooterParties;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00004A08 File Offset: 0x00002C08
		public static int NumberOfMaximumLooterPartiesLate
		{
			get
			{
				return TORConfig._config.NumberOfMaximumLooterPartiesLate;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00004A14 File Offset: 0x00002C14
		public static int NumberOfMaximumBanditPartiesAroundEachHideout
		{
			get
			{
				return TORConfig._config.NumberOfMaximumBanditPartiesAroundEachHideout;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00004A20 File Offset: 0x00002C20
		public static int NumberOfMaximumBanditPartiesInEachHideout
		{
			get
			{
				return TORConfig._config.NumberOfMaximumBanditPartiesInEachHideout;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00004A2C File Offset: 0x00002C2C
		public static int NumberOfInitialHideoutsAtEachBanditFaction
		{
			get
			{
				return TORConfig._config.NumberOfInitialHideoutsAtEachBanditFaction;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00004A38 File Offset: 0x00002C38
		public static int NumberOfMaximumHideoutsAtEachBanditFaction
		{
			get
			{
				return TORConfig._config.NumberOfMaximumHideoutsAtEachBanditFaction;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00004A44 File Offset: 0x00002C44
		public static int MaximumNumberOfCareerPerkPoints
		{
			get
			{
				return TORConfig._config.MaximumNumberOfCareerPerkPoints;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00004A50 File Offset: 0x00002C50
		public static float DeclareWarScoreDistanceMultiplier
		{
			get
			{
				return TORConfig._config.DeclareWarScoreDistanceMultiplier;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00004A5C File Offset: 0x00002C5C
		public static float DeclareWarScoreFactionStrengthMultiplier
		{
			get
			{
				return TORConfig._config.DeclareWarScoreFactionStrengthMultiplier;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00004A68 File Offset: 0x00002C68
		public static float DeclareWarScoreReligiousEffectMultiplier
		{
			get
			{
				return TORConfig._config.DeclareWarScoreReligiousEffectMultiplier;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00004A74 File Offset: 0x00002C74
		public static float NumMinKingdomWars
		{
			get
			{
				return TORConfig._config.NumMinKingdomWars;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00004A80 File Offset: 0x00002C80
		public static float NumMaxKingdomWars
		{
			get
			{
				return TORConfig._config.NumMaxKingdomWars;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00004A8C File Offset: 0x00002C8C
		public static float MinPeaceDays
		{
			get
			{
				return (float)TORConfig._config.MinPeaceDays;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00004A99 File Offset: 0x00002C99
		public static float MinWarDays
		{
			get
			{
				return (float)TORConfig._config.MinWarDays;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00004AA6 File Offset: 0x00002CA6
		public static int AIGoldAdjustmentAmount
		{
			get
			{
				return TORConfig._config.AIGoldAdjustmentAmount;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00004AB2 File Offset: 0x00002CB2
		public static bool UseAlternativeVoiceManager
		{
			get
			{
				return TORConfig._config.UseAlternativeVoiceManager;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00004ABE File Offset: 0x00002CBE
		public static bool DisableMinstrelEvent
		{
			get
			{
				return TORConfig._config.DisableMinstrelEvent;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00004ACA File Offset: 0x00002CCA
		public static bool AllowFreeRaceSelection
		{
			get
			{
				return TORConfig._config.AllowFreeRaceSelection;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00004AD8 File Offset: 0x00002CD8
		public static void ReadConfig()
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TORConfig.TORConfiguration));
				string text = TORPaths.TORCoreModuleExtendedDataPath + "tor_config.xml";
				TORConfig._config = xmlSerializer.Deserialize(File.OpenRead(text)) as TORConfig.TORConfiguration;
			}
			catch (Exception ex)
			{
				TORCommon.Log("TOR Config file read failed.", LogLevel.Error);
				throw ex;
			}
		}

		// Token: 0x04000070 RID: 112
		private static TORConfig.TORConfiguration _config;

		// Token: 0x02000335 RID: 821
		[Serializable]
		public class TORConfiguration
		{
			// Token: 0x04000E7A RID: 3706
			[XmlAttribute]
			public int FakeBannerFrequency;

			// Token: 0x04000E7B RID: 3707
			[XmlAttribute]
			public int MaximumCustomResourceValue;

			// Token: 0x04000E7C RID: 3708
			[XmlAttribute]
			public int NumberOfTroopsPerFormationWithStandard;

			// Token: 0x04000E7D RID: 3709
			[XmlAttribute]
			public double YearsToEndEarlyCampaign;

			// Token: 0x04000E7E RID: 3710
			[XmlAttribute]
			public double YearsToEndMidCampaign;

			// Token: 0x04000E7F RID: 3711
			[XmlAttribute]
			public int NumberOfMaximumLooterPartiesEarly;

			// Token: 0x04000E80 RID: 3712
			[XmlAttribute]
			public int NumberOfMaximumLooterParties;

			// Token: 0x04000E81 RID: 3713
			[XmlAttribute]
			public int NumberOfMaximumLooterPartiesLate;

			// Token: 0x04000E82 RID: 3714
			[XmlAttribute]
			public int NumberOfMaximumBanditPartiesAroundEachHideout;

			// Token: 0x04000E83 RID: 3715
			[XmlAttribute]
			public int NumberOfMaximumBanditPartiesInEachHideout;

			// Token: 0x04000E84 RID: 3716
			[XmlAttribute]
			public int NumberOfInitialHideoutsAtEachBanditFaction;

			// Token: 0x04000E85 RID: 3717
			[XmlAttribute]
			public int NumberOfMaximumHideoutsAtEachBanditFaction;

			// Token: 0x04000E86 RID: 3718
			[XmlAttribute]
			public int MaximumNumberOfCareerPerkPoints;

			// Token: 0x04000E87 RID: 3719
			[XmlAttribute]
			public float DeclareWarScoreDistanceMultiplier;

			// Token: 0x04000E88 RID: 3720
			[XmlAttribute]
			public float DeclareWarScoreFactionStrengthMultiplier;

			// Token: 0x04000E89 RID: 3721
			[XmlAttribute]
			public float DeclareWarScoreReligiousEffectMultiplier;

			// Token: 0x04000E8A RID: 3722
			[XmlAttribute]
			public float NumMinKingdomWars;

			// Token: 0x04000E8B RID: 3723
			[XmlAttribute]
			public float NumMaxKingdomWars;

			// Token: 0x04000E8C RID: 3724
			[XmlAttribute]
			public int MinPeaceDays;

			// Token: 0x04000E8D RID: 3725
			[XmlAttribute]
			public int MinWarDays;

			// Token: 0x04000E8E RID: 3726
			[XmlAttribute]
			public int AIGoldAdjustmentAmount;

			// Token: 0x04000E8F RID: 3727
			[XmlAttribute]
			public bool UseAlternativeVoiceManager;

			// Token: 0x04000E90 RID: 3728
			[XmlAttribute]
			public bool DisableMinstrelEvent;

			// Token: 0x04000E91 RID: 3729
			[XmlAttribute]
			public bool AllowFreeRaceSelection;
		}
	}
}
