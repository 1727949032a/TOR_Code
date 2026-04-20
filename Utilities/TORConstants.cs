using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace TOR_Core.Utilities
{
	// Token: 0x02000044 RID: 68
	public static class TORConstants
	{
		// Token: 0x04000072 RID: 114
		public const int TotalNumberOfUniqueLoadingScreenImages = 12;

		// Token: 0x04000073 RID: 115
		public const int MIRACLE_CHANCE = 5;

		// Token: 0x04000074 RID: 116
		public const int MAXIMUM_DEVOTION_LEVEL = 100;

		// Token: 0x04000075 RID: 117
		public const int DEVOTED_TRESHOLD = 50;

		// Token: 0x04000076 RID: 118
		public const int FANATIC_TRESHOLD = 75;

		// Token: 0x04000077 RID: 119
		public const int DEFAULT_BLESSING_DURATION = 72;

		// Token: 0x04000078 RID: 120
		public const int DEFAULT_WARDING_DURATION = 72;

		// Token: 0x04000079 RID: 121
		public const int DEFAULT_PRAYING_DEVOTION_INCREASE = 5;

		// Token: 0x0400007A RID: 122
		public const int DEFAULT_WARDING_DEVOTION_INCREASE = 5;

		// Token: 0x0400007B RID: 123
		public const int DEFAULT_CURSE_WOUND_STRENGTH = 1;

		// Token: 0x0400007C RID: 124
		public const int DEFAULT_PRAYING_FAITH_XP = 10;

		// Token: 0x0400007D RID: 125
		public const int DEFAULT_CURSE_RADIUS = 25;

		// Token: 0x0400007E RID: 126
		public const int BOUNTY_QUEST_CHANCE = 25;

		// Token: 0x0400007F RID: 127
		public const int SKELETON_VOICE_INDEX_START = 24;

		// Token: 0x04000080 RID: 128
		public const int SKELETON_VOICES_COUNT = 1;

		// Token: 0x04000081 RID: 129
		public const int VAMPIRE_VOICE_INDEX_START = 25;

		// Token: 0x04000082 RID: 130
		public const int VAMPIRE_VOICES_COUNT = 2;

		// Token: 0x04000083 RID: 131
		public const int EMPIRE_VOICE_INDEX_START = 27;

		// Token: 0x04000084 RID: 132
		public const int EMPIRE_VOICES_COUNT = 2;

		// Token: 0x04000085 RID: 133
		public const int BRETONNIA_VOICE_INDEX_START = 29;

		// Token: 0x04000086 RID: 134
		public const int BRETONNIA_VOICES_COUNT = 3;

		// Token: 0x04000087 RID: 135
		public const int ELVEN_VOICE_INDEX_START = 32;

		// Token: 0x04000088 RID: 136
		public const int ELVEN_VOICES_COUNT = 1;

		// Token: 0x04000089 RID: 137
		public const int TREESPIRIT_VOICE_INDEX_START = 33;

		// Token: 0x0400008A RID: 138
		public const int TREESPIRIT_VOICES_COUNT = 1;

		// Token: 0x0400008B RID: 139
		public const float SHRINE_PRAYING_DURATION = 6f;

		// Token: 0x02000340 RID: 832
		public readonly struct Cultures
		{
			// Token: 0x04000EA3 RID: 3747
			public const string EMPIRE = "empire";

			// Token: 0x04000EA4 RID: 3748
			public const string HERRIMAULT = "desert_bandits";

			// Token: 0x04000EA5 RID: 3749
			public const string BRETONNIA = "vlandia";

			// Token: 0x04000EA6 RID: 3750
			public const string SYLVANIA = "khuzait";

			// Token: 0x04000EA7 RID: 3751
			public const string MOUSILLON = "mousillon";

			// Token: 0x04000EA8 RID: 3752
			public const string ASRAI = "battania";

			// Token: 0x04000EA9 RID: 3753
			public const string DRUCHII = "druchii";

			// Token: 0x04000EAA RID: 3754
			public const string BEASTMEN = "steppe_bandits";

			// Token: 0x04000EAB RID: 3755
			public const string CHAOS = "chaos_culture";

			// Token: 0x04000EAC RID: 3756
			public const string EONIR = "eonir";

			// Token: 0x04000EAD RID: 3757
			public const string DAWI = "sturgia";

			// Token: 0x04000EAE RID: 3758
			public const string GREENSKIN = "aserai";

			// Token: 0x04000EAF RID: 3759
			public const string GREENSKIN_BANDIT = "greenskin_bandit";

			// Token: 0x04000EB0 RID: 3760
			public static readonly List<string> All = new List<string>(8) { "empire", "vlandia", "khuzait", "mousillon", "battania", "eonir", "sturgia", "aserai" };
		}

		// Token: 0x02000341 RID: 833
		public readonly struct Factions
		{
			// Token: 0x04000EB1 RID: 3761
			public const string REIKLAND = "reikland";

			// Token: 0x04000EB2 RID: 3762
			public const string MIDDENLAND = "middenland";

			// Token: 0x04000EB3 RID: 3763
			public const string OSTLAND = "ostland";

			// Token: 0x04000EB4 RID: 3764
			public const string OSTERMARK = "ostermark";

			// Token: 0x04000EB5 RID: 3765
			public const string STIRLAND = "stirland";

			// Token: 0x04000EB6 RID: 3766
			public const string HOCHLAND = "hochland";

			// Token: 0x04000EB7 RID: 3767
			public const string AVERLAND = "averland";

			// Token: 0x04000EB8 RID: 3768
			public const string WISSENLAND = "wissenland";

			// Token: 0x04000EB9 RID: 3769
			public const string TALABECLAND = "talabecland";

			// Token: 0x04000EBA RID: 3770
			public const string NORDLAND = "nordland";

			// Token: 0x04000EBB RID: 3771
			public const string MOOT = "moot";

			// Token: 0x04000EBC RID: 3772
			public const string WASTELAND = "wasteland";

			// Token: 0x04000EBD RID: 3773
			public const string COURONNE = "couronne";

			// Token: 0x04000EBE RID: 3774
			public const string AQUITAINE = "aquitaine";

			// Token: 0x04000EBF RID: 3775
			public const string ARTOIS = "artois";

			// Token: 0x04000EC0 RID: 3776
			public const string BORDELEAUX = "bordeleaux";

			// Token: 0x04000EC1 RID: 3777
			public const string GISOREUX = "gisoreux";

			// Token: 0x04000EC2 RID: 3778
			public const string MONTFORT = "montfort";

			// Token: 0x04000EC3 RID: 3779
			public const string PARRAVON = "parravon";

			// Token: 0x04000EC4 RID: 3780
			public const string QUENELLES = "quenelles";

			// Token: 0x04000EC5 RID: 3781
			public const string CARCASSONNE = "carcassonne";

			// Token: 0x04000EC6 RID: 3782
			public const string BASTONNE = "bastonne";

			// Token: 0x04000EC7 RID: 3783
			public const string BRIONNE = "brionne";

			// Token: 0x04000EC8 RID: 3784
			public const string ANGUILLE = "anguille";

			// Token: 0x04000EC9 RID: 3785
			public const string LYONESSE = "lyonesse";

			// Token: 0x04000ECA RID: 3786
			public const string SYLVANIA = "sylvania";

			// Token: 0x04000ECB RID: 3787
			public const string MOUSILLON = "mousillon";

			// Token: 0x04000ECC RID: 3788
			public const string NECRACHS = "necrachs";

			// Token: 0x04000ECD RID: 3789
			public const string BLOODDRAGONS = "blooddragons";

			// Token: 0x04000ECE RID: 3790
			public const string KARAK_KADRIN = "karak_kadrin";

			// Token: 0x04000ECF RID: 3791
			public const string KARAK_NORN = "karak_norn";

			// Token: 0x04000ED0 RID: 3792
			public const string KARAK_HIRN = "karak_hirn";

			// Token: 0x04000ED1 RID: 3793
			public const string KARAK_IZOR = "karak_izor";

			// Token: 0x04000ED2 RID: 3794
			public const string KARAK_AZGARAZ = "karak_azgaraz";

			// Token: 0x04000ED3 RID: 3795
			public const string KARAK_KAFERKAMMAZ = "karak_kaferkammaz";

			// Token: 0x04000ED4 RID: 3796
			public const string KARAK_ZIFLIN = "karak_ziflin";

			// Token: 0x04000ED5 RID: 3797
			public const string KARAK_ZHUFBAR = "karak_zhufbar";

			// Token: 0x04000ED6 RID: 3798
			public const string KARAK_GANTUK = "karak_gantuk";

			// Token: 0x04000ED7 RID: 3799
			public const string KARAK_EKSFILAZ = "karak_eksfilaz";

			// Token: 0x04000ED8 RID: 3800
			public const string KARAK_ANGAZHAR = "karak_angazhar";

			// Token: 0x04000ED9 RID: 3801
			public const string ATHEL_LOREN = "athel_loren";

			// Token: 0x04000EDA RID: 3802
			public const string LAURELORN = "laurelorn";

			// Token: 0x04000EDB RID: 3803
			public const string BAD_AXES = "bad_axes";

			// Token: 0x04000EDC RID: 3804
			public const string BLACK_PIT = "black_pit";

			// Token: 0x04000EDD RID: 3805
			public const string BLACK_SUNZ = "black_sunz";

			// Token: 0x04000EDE RID: 3806
			public const string BLOODY_SPEARZ = "bloody_spearz";

			// Token: 0x04000EDF RID: 3807
			public const string BRASSKEEP = "brasskeep";

			// Token: 0x04000EE0 RID: 3808
			public const string CROOKED_EYE = "crooked_eye";

			// Token: 0x04000EE1 RID: 3809
			public const string DEFF_GRINDAZ = "deff_grindaz";

			// Token: 0x04000EE2 RID: 3810
			public const string IRON_TRIBE = "iron_tribe";

			// Token: 0x04000EE3 RID: 3811
			public const string MASSIF_CHOPPAS = "massif_choppas";

			// Token: 0x04000EE4 RID: 3812
			public const string NECK_SNAPPERS = "neck_snappers";

			// Token: 0x04000EE5 RID: 3813
			public const string RED_EYE = "red_eye";

			// Token: 0x04000EE6 RID: 3814
			public const string SKULL_SMASHERZ = "skull_smasherz";

			// Token: 0x04000EE7 RID: 3815
			public const string REAVAZ = "reavaz";

			// Token: 0x04000EE8 RID: 3816
			public static readonly List<string> AllEmpire = new List<string>(11)
			{
				"reikland", "middenland", "ostland", "ostermark", "stirland", "hochland", "averland", "wissenland", "talabecland", "nordland",
				"moot"
			};

			// Token: 0x04000EE9 RID: 3817
			public static readonly List<string> AllBretonnia = new List<string>(13)
			{
				"couronne", "aquitaine", "artois", "bordeleaux", "gisoreux", "montfort", "parravon", "quenelles", "carcassonne", "bastonne",
				"brionne", "anguille", "lyonesse"
			};

			// Token: 0x04000EEA RID: 3818
			public static readonly List<string> AllVampire = new List<string>(4) { "sylvania", "mousillon", "necrachs", "blooddragons" };

			// Token: 0x04000EEB RID: 3819
			public static readonly List<string> AllDwarfs = new List<string>(11)
			{
				"karak_kadrin", "karak_norn", "karak_hirn", "karak_izor", "karak_azgaraz", "karak_kaferkammaz", "karak_ziflin", "karak_zhufbar", "karak_gantuk", "karak_eksfilaz",
				"karak_angazhar"
			};

			// Token: 0x04000EEC RID: 3820
			public static readonly List<string> AllElves = new List<string>(2) { "athel_loren", "laurelorn" };

			// Token: 0x04000EED RID: 3821
			public static readonly List<string> AllGreenskins = new List<string>(12)
			{
				"bad_axes", "black_pit", "black_sunz", "bloody_spearz", "brasskeep", "crooked_eye", "deff_grindaz", "iron_tribe", "massif_choppas", "neck_snappers",
				"red_eye", "skull_smasherz"
			};

			// Token: 0x04000EEE RID: 3822
			public static readonly List<string> All = new List<string>(55)
			{
				"reikland", "middenland", "ostland", "ostermark", "stirland", "hochland", "averland", "wissenland", "talabecland", "nordland",
				"moot", "wasteland", "couronne", "aquitaine", "artois", "bordeleaux", "gisoreux", "montfort", "parravon", "quenelles",
				"carcassonne", "bastonne", "brionne", "anguille", "lyonesse", "sylvania", "mousillon", "necrachs", "blooddragons", "karak_kadrin",
				"karak_norn", "karak_hirn", "karak_izor", "karak_azgaraz", "karak_kaferkammaz", "karak_ziflin", "karak_zhufbar", "karak_gantuk", "karak_eksfilaz", "karak_angazhar",
				"athel_loren", "laurelorn", "bad_axes", "black_pit", "black_sunz", "bloody_spearz", "brasskeep", "crooked_eye", "deff_grindaz", "iron_tribe",
				"massif_choppas", "neck_snappers", "red_eye", "skull_smasherz", "reavaz"
			};
		}

		// Token: 0x02000342 RID: 834
		public static class SettlementPrefixToFaction
		{
			// Token: 0x06001AEA RID: 6890 RVA: 0x000DEF58 File Offset: 0x000DD158
			public static string GetRightfulOwner(string settlementId)
			{
				bool flag = string.IsNullOrEmpty(settlementId);
				string text;
				if (flag)
				{
					text = null;
				}
				else
				{
					string text2 = null;
					bool flag2 = settlementId.StartsWith("town_") && settlementId.Length >= 7;
					if (flag2)
					{
						text2 = settlementId.Substring(5, 2).ToUpper();
					}
					else
					{
						bool flag3 = settlementId.StartsWith("castle_") && settlementId.Length >= 9;
						if (flag3)
						{
							text2 = settlementId.Substring(7, 2).ToUpper();
						}
					}
					string text3;
					bool flag4 = text2 != null && TORConstants.SettlementPrefixToFaction._prefixMap.TryGetValue(text2, out text3);
					if (flag4)
					{
						text = text3;
					}
					else
					{
						text = null;
					}
				}
				return text;
			}

			// Token: 0x06001AEB RID: 6891 RVA: 0x000DF004 File Offset: 0x000DD204
			public static bool SettlementBelongsOriginallyToFaction(Settlement settlement, Kingdom faction)
			{
				string text = "";
				bool flag = settlement != null;
				if (flag)
				{
					text = settlement.StringId;
				}
				string rightfulOwner = TORConstants.SettlementPrefixToFaction.GetRightfulOwner(text);
				return rightfulOwner != null && rightfulOwner == faction.StringId;
			}

			// Token: 0x06001AEC RID: 6892 RVA: 0x000DF050 File Offset: 0x000DD250
			public static string GetFactionCulture(string factionId)
			{
				bool flag = string.IsNullOrEmpty(factionId);
				string text;
				if (flag)
				{
					text = null;
				}
				else
				{
					bool flag2 = TORConstants.Factions.AllEmpire.Contains(factionId);
					if (flag2)
					{
						text = "empire";
					}
					else
					{
						bool flag3 = TORConstants.Factions.AllBretonnia.Contains(factionId);
						if (flag3)
						{
							text = "vlandia";
						}
						else
						{
							bool flag4 = factionId == "sylvania";
							if (flag4)
							{
								text = "khuzait";
							}
							else
							{
								bool flag5 = factionId == "mousillon";
								if (flag5)
								{
									text = "mousillon";
								}
								else
								{
									bool flag6 = factionId == "necrachs" || factionId == "blooddragons";
									if (flag6)
									{
										text = "khuzait";
									}
									else
									{
										bool flag7 = TORConstants.Factions.AllDwarfs.Contains(factionId);
										if (flag7)
										{
											text = "sturgia";
										}
										else
										{
											bool flag8 = factionId == "athel_loren";
											if (flag8)
											{
												text = "battania";
											}
											else
											{
												bool flag9 = factionId == "laurelorn";
												if (flag9)
												{
													text = "eonir";
												}
												else
												{
													bool flag10 = TORConstants.Factions.AllGreenskins.Contains(factionId) || factionId == "reavaz";
													if (flag10)
													{
														text = "aserai";
													}
													else
													{
														bool flag11 = factionId == "wasteland";
														if (flag11)
														{
															text = "empire";
														}
														else
														{
															text = null;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				return text;
			}

			// Token: 0x04000EEF RID: 3823
			private static readonly Dictionary<string, string> _prefixMap = new Dictionary<string, string>
			{
				{ "RL", "reikland" },
				{ "ML", "middenland" },
				{ "OL", "ostland" },
				{ "OM", "ostermark" },
				{ "ST", "stirland" },
				{ "HL", "hochland" },
				{ "AV", "averland" },
				{ "WI", "wissenland" },
				{ "TB", "talabecland" },
				{ "NL", "nordland" },
				{ "MT", "moot" },
				{ "CO", "couronne" },
				{ "AQ", "aquitaine" },
				{ "AS", "artois" },
				{ "BL", "bordeleaux" },
				{ "GX", "gisoreux" },
				{ "MO", "montfort" },
				{ "PA", "parravon" },
				{ "QU", "quenelles" },
				{ "CC", "carcassonne" },
				{ "BA", "bastonne" },
				{ "BE", "brionne" },
				{ "LA", "anguille" },
				{ "LY", "lyonesse" },
				{ "SY", "sylvania" },
				{ "MS", "mousillon" },
				{ "KK", "karak_kadrin" },
				{ "NO", "karak_norn" },
				{ "KH", "karak_hirn" },
				{ "KI", "karak_izor" },
				{ "AZ", "karak_azgaraz" },
				{ "KF", "karak_kaferkammaz" },
				{ "ZI", "karak_ziflin" },
				{ "ZH", "karak_zhufbar" },
				{ "KG", "karak_gantuk" },
				{ "EZ", "karak_eksfilaz" },
				{ "AN", "karak_angazhar" },
				{ "AL", "athel_loren" },
				{ "LL", "laurelorn" },
				{ "BX", "bad_axes" },
				{ "BP", "black_pit" },
				{ "BZ", "black_sunz" },
				{ "BS", "bloody_spearz" },
				{ "BK", "brasskeep" },
				{ "CE", "crooked_eye" },
				{ "DG", "deff_grindaz" },
				{ "IT", "iron_tribe" },
				{ "MC", "massif_choppas" },
				{ "NS", "neck_snappers" },
				{ "RE", "red_eye" },
				{ "SM", "skull_smasherz" },
				{ "RZ", "reavaz" },
				{ "WA", "wasteland" }
			};
		}
	}
}
