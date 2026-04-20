using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200007C RID: 124
	public static class DiplomacyHelpers
	{
		// Token: 0x0600034C RID: 844 RVA: 0x00018668 File Offset: 0x00016868
		public static float GetKingdomDistance(Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = ((kingdom1 != null) ? kingdom1.FactionMidSettlement : null) == null || ((kingdom2 != null) ? kingdom2.FactionMidSettlement : null) == null;
			float num;
			if (flag)
			{
				num = float.MaxValue;
			}
			else
			{
				num = kingdom1.FactionMidSettlement.Position.Distance(kingdom2.FactionMidSettlement.Position);
			}
			return num;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000186C4 File Offset: 0x000168C4
		public static bool IsWithinWarDistance(Kingdom kingdom1, Kingdom kingdom2)
		{
			return DiplomacyHelpers.GetKingdomDistance(kingdom1, kingdom2) <= 300f;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000186E8 File Offset: 0x000168E8
		public static bool IsWithinAllianceDistance(Kingdom kingdom1, Kingdom kingdom2)
		{
			return DiplomacyHelpers.GetKingdomDistance(kingdom1, kingdom2) <= 500f;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0001870C File Offset: 0x0001690C
		public static bool IsWithinTradeDistance(Kingdom kingdom1, Kingdom kingdom2)
		{
			return DiplomacyHelpers.GetKingdomDistance(kingdom1, kingdom2) <= 600f;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00018730 File Offset: 0x00016930
		public static float GetTraitModifier(Hero leader, TraitObject trait)
		{
			bool flag = leader == null || trait == null;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				int traitLevel = leader.GetTraitLevel(trait);
				num = 1f + (float)traitLevel * 0.375f;
			}
			return num;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00018770 File Offset: 0x00016970
		public static float GetInverseTraitModifier(Hero leader, TraitObject trait)
		{
			bool flag = leader == null || trait == null;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				int traitLevel = leader.GetTraitLevel(trait);
				num = 1f - (float)traitLevel * 0.375f;
			}
			return num;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000187B0 File Offset: 0x000169B0
		public static Pantheon GetKingdomPantheon(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			Pantheon pantheon;
			if (flag)
			{
				pantheon = Pantheon.Human;
			}
			else
			{
				Hero leader = kingdom.Leader;
				ReligionObject religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
				bool flag2 = religionObject != null;
				if (flag2)
				{
					pantheon = religionObject.Pantheon;
				}
				else
				{
					CultureObject culture = kingdom.Culture;
					pantheon = ReligionObjectHelper.GetPantheon((culture != null) ? culture.StringId : null);
				}
			}
			return pantheon;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0001880C File Offset: 0x00016A0C
		public static bool AreSameCulture(Kingdom kingdom1, Kingdom kingdom2)
		{
			string text;
			if (kingdom1 == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = kingdom1.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			string text2 = text;
			string text3;
			if (kingdom2 == null)
			{
				text3 = null;
			}
			else
			{
				CultureObject culture2 = kingdom2.Culture;
				text3 = ((culture2 != null) ? culture2.StringId : null);
			}
			string text4 = text3;
			return !string.IsNullOrEmpty(text2) && text2 == text4;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00018864 File Offset: 0x00016A64
		public static float GetCultureCompatibility(Kingdom kingdom1, Kingdom kingdom2)
		{
			string text;
			if (kingdom1 == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = kingdom1.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			string text2 = text;
			string text3;
			if (kingdom2 == null)
			{
				text3 = null;
			}
			else
			{
				CultureObject culture2 = kingdom2.Culture;
				text3 = ((culture2 != null) ? culture2.StringId : null);
			}
			string text4 = text3;
			bool flag = string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text4);
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = ReligionObjectHelper.CalculateCultureCompatibility(text2, text4);
			}
			return num;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000188CC File Offset: 0x00016ACC
		public static bool AreSameReligion(Kingdom kingdom1, Kingdom kingdom2)
		{
			ReligionObject religionObject;
			if (kingdom1 == null)
			{
				religionObject = null;
			}
			else
			{
				Hero leader = kingdom1.Leader;
				religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
			}
			ReligionObject religionObject2 = religionObject;
			ReligionObject religionObject3;
			if (kingdom2 == null)
			{
				religionObject3 = null;
			}
			else
			{
				Hero leader2 = kingdom2.Leader;
				religionObject3 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
			}
			ReligionObject religionObject4 = religionObject3;
			return religionObject2 != null && religionObject2 == religionObject4;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0001891C File Offset: 0x00016B1C
		public static bool AreReligionsHostile(Kingdom kingdom1, Kingdom kingdom2)
		{
			ReligionObject religionObject;
			if (kingdom1 == null)
			{
				religionObject = null;
			}
			else
			{
				Hero leader = kingdom1.Leader;
				religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
			}
			ReligionObject religionObject2 = religionObject;
			ReligionObject religionObject3;
			if (kingdom2 == null)
			{
				religionObject3 = null;
			}
			else
			{
				Hero leader2 = kingdom2.Leader;
				religionObject3 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
			}
			ReligionObject religionObject4 = religionObject3;
			bool flag = religionObject2 == null || religionObject4 == null;
			return !flag && religionObject2.HostileReligions != null && religionObject2.HostileReligions.Contains(religionObject4);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0001898C File Offset: 0x00016B8C
		public static float GetReligionCompatibility(Kingdom kingdom1, Kingdom kingdom2)
		{
			ReligionObject religionObject;
			if (kingdom1 == null)
			{
				religionObject = null;
			}
			else
			{
				Hero leader = kingdom1.Leader;
				religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
			}
			ReligionObject religionObject2 = religionObject;
			ReligionObject religionObject3;
			if (kingdom2 == null)
			{
				religionObject3 = null;
			}
			else
			{
				Hero leader2 = kingdom2.Leader;
				religionObject3 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
			}
			ReligionObject religionObject4 = religionObject3;
			bool flag = religionObject2 == null || religionObject4 == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = ReligionObjectHelper.CalculateReligionCompatibility(religionObject2, religionObject4);
			}
			return num;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000189F0 File Offset: 0x00016BF0
		public static float GetPantheonCompatibility(Kingdom kingdom1, Kingdom kingdom2)
		{
			ReligionObject religionObject;
			if (kingdom1 == null)
			{
				religionObject = null;
			}
			else
			{
				Hero leader = kingdom1.Leader;
				religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
			}
			ReligionObject religionObject2 = religionObject;
			ReligionObject religionObject3;
			if (kingdom2 == null)
			{
				religionObject3 = null;
			}
			else
			{
				Hero leader2 = kingdom2.Leader;
				religionObject3 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
			}
			ReligionObject religionObject4 = religionObject3;
			bool flag = religionObject2 == null || religionObject4 == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = ReligionObjectHelper.GetPantheonCompatibility(religionObject2.Pantheon, religionObject4.Pantheon);
			}
			return num;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00018A5C File Offset: 0x00016C5C
		public static float CalculateClanToKingdomRelation(Clan clan, Kingdom kingdom)
		{
			bool flag = clan == null || kingdom == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				List<Hero> list = clan.Heroes.Where((Hero h) => h.IsAlive && !h.IsChild).ToList<Hero>();
				List<Hero> list2 = (from c in kingdom.Clans
					where c.Leader != null && c.Leader.IsAlive
					select c.Leader).ToList<Hero>();
				bool flag2 = !list.Any<Hero>() || !list2.Any<Hero>();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					float num2 = 0f;
					int num3 = 0;
					foreach (Hero hero in list)
					{
						foreach (Hero hero2 in list2)
						{
							num2 += (float)hero.GetRelation(hero2);
							num3++;
						}
					}
					num = ((num3 > 0) ? (num2 / (float)num3) : 0f);
				}
			}
			return num;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00018BDC File Offset: 0x00016DDC
		public static float CalculateKingdomToKingdomRelation(Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = kingdom1 == null || kingdom2 == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				List<Hero> list = (from c in kingdom1.Clans
					where c.Leader != null && c.Leader.IsAlive
					select c.Leader).ToList<Hero>();
				List<Hero> list2 = (from c in kingdom2.Clans
					where c.Leader != null && c.Leader.IsAlive
					select c.Leader).ToList<Hero>();
				bool flag2 = !list.Any<Hero>() || !list2.Any<Hero>();
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					float num2 = 0f;
					int num3 = 0;
					foreach (Hero hero in list)
					{
						foreach (Hero hero2 in list2)
						{
							num2 += (float)hero.GetRelation(hero2);
							num3++;
						}
					}
					num = ((num3 > 0) ? (num2 / (float)num3) : 0f);
				}
			}
			return num;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00018D80 File Offset: 0x00016F80
		public static float GetLoreRivalryLevel(Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = kingdom1 == null || kingdom2 == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				CultureObject culture = kingdom1.Culture;
				string text = ((culture != null) ? culture.StringId : null);
				CultureObject culture2 = kingdom2.Culture;
				string text2 = ((culture2 != null) ? culture2.StringId : null);
				string stringId = kingdom1.StringId;
				string stringId2 = kingdom2.StringId;
				bool flag2 = (text == "sturgia" && text2 == "battania") || (text == "battania" && text2 == "sturgia");
				if (flag2)
				{
					num = 1.5f;
				}
				else
				{
					bool flag3 = (text == "sturgia" && stringId2 == "laurelorn") || (stringId == "laurelorn" && text2 == "sturgia");
					if (flag3)
					{
						num = 1.5f;
					}
					else
					{
						bool flag4 = (stringId == "middenland" && stringId2 == "reikland") || (stringId == "reikland" && stringId2 == "middenland");
						if (flag4)
						{
							num = 1.5f;
						}
						else
						{
							bool flag5 = (stringId == "nordland" && stringId2 == "laurelorn") || (stringId == "laurelorn" && stringId2 == "nordland");
							if (flag5)
							{
								num = 1f;
							}
							else
							{
								bool flag6 = DiplomacyHelpers.IsGreyMountainsRivalry(stringId, stringId2);
								if (flag6)
								{
									num = 1f;
								}
								else
								{
									bool flag7 = (stringId == "gisoreux" && stringId2 == "wasteland") || (stringId == "wasteland" && stringId2 == "gisoreux");
									if (flag7)
									{
										num = 1f;
									}
									else
									{
										bool flag8 = DiplomacyHelpers.IsMontfortXenophobiaRivalry(stringId, stringId2, kingdom1, kingdom2);
										if (flag8)
										{
											num = 1f;
										}
										else
										{
											num = 0f;
										}
									}
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00018F90 File Offset: 0x00017190
		private static bool IsGreyMountainsRivalry(string faction1, string faction2)
		{
			bool flag = faction1 == "parravon" || faction1 == "montfort";
			bool flag2 = faction2 == "parravon" || faction2 == "montfort";
			bool flag3 = faction1 == "wissenland" || faction1 == "reikland";
			bool flag4 = faction2 == "wissenland" || faction2 == "reikland";
			return (flag && flag4) || (flag3 && flag2);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00019020 File Offset: 0x00017220
		private static bool IsMontfortXenophobiaRivalry(string faction1, string faction2, Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag;
			if (faction1 == "montfort")
			{
				object obj;
				if (kingdom2 == null)
				{
					obj = null;
				}
				else
				{
					Hero leader = kingdom2.Leader;
					obj = ((leader != null) ? leader.CharacterObject : null);
				}
				flag = obj != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				flag3 = !kingdom2.Leader.CharacterObject.IsHuman();
			}
			else
			{
				bool flag4;
				if (faction2 == "montfort")
				{
					object obj2;
					if (kingdom1 == null)
					{
						obj2 = null;
					}
					else
					{
						Hero leader2 = kingdom1.Leader;
						obj2 = ((leader2 != null) ? leader2.CharacterObject : null);
					}
					flag4 = obj2 != null;
				}
				else
				{
					flag4 = false;
				}
				bool flag5 = flag4;
				flag3 = flag5 && !kingdom1.Leader.CharacterObject.IsHuman();
			}
			return flag3;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000190C0 File Offset: 0x000172C0
		public static float GetLoreAffinityLevel(Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = kingdom1 == null || kingdom2 == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				CultureObject culture = kingdom1.Culture;
				string text = ((culture != null) ? culture.StringId : null);
				CultureObject culture2 = kingdom2.Culture;
				string text2 = ((culture2 != null) ? culture2.StringId : null);
				string stringId = kingdom1.StringId;
				string stringId2 = kingdom2.StringId;
				bool flag2 = (text == "sturgia" && text2 == "empire") || (text == "empire" && text2 == "sturgia");
				if (flag2)
				{
					num = 1.5f;
				}
				else
				{
					bool flag3 = text == "eonir" || text2 == "eonir";
					if (flag3)
					{
						string text3 = ((text == "eonir") ? text2 : text);
						string text4 = ((text == "eonir") ? stringId2 : stringId);
						bool flag4 = text3 == "sturgia";
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							bool flag5 = text4 == "nordland";
							if (flag5)
							{
								num = 0f;
							}
							else
							{
								num = 1f;
							}
						}
					}
					else
					{
						bool flag6 = (text == "vlandia" && text2 == "battania") || (text == "battania" && text2 == "vlandia");
						if (flag6)
						{
							num = 0.75f;
						}
						else
						{
							bool flag7 = DiplomacyHelpers.IsMontfortHumanAffinity(stringId, stringId2, kingdom1, kingdom2);
							if (flag7)
							{
								num = 0.5f;
							}
							else
							{
								num = 0f;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00019260 File Offset: 0x00017460
		private static bool IsMontfortHumanAffinity(string faction1, string faction2, Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag;
			if (faction1 == "montfort")
			{
				object obj;
				if (kingdom2 == null)
				{
					obj = null;
				}
				else
				{
					Hero leader = kingdom2.Leader;
					obj = ((leader != null) ? leader.CharacterObject : null);
				}
				flag = obj != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				flag3 = kingdom2.Leader.CharacterObject.IsHuman();
			}
			else
			{
				bool flag4;
				if (faction2 == "montfort")
				{
					object obj2;
					if (kingdom1 == null)
					{
						obj2 = null;
					}
					else
					{
						Hero leader2 = kingdom1.Leader;
						obj2 = ((leader2 != null) ? leader2.CharacterObject : null);
					}
					flag4 = obj2 != null;
				}
				else
				{
					flag4 = false;
				}
				bool flag5 = flag4;
				flag3 = flag5 && kingdom1.Leader.CharacterObject.IsHuman();
			}
			return flag3;
		}

		// Token: 0x04000148 RID: 328
		public const float MaxWarDistance = 300f;

		// Token: 0x04000149 RID: 329
		public const float MaxAllianceDistance = 500f;

		// Token: 0x0400014A RID: 330
		public const float MaxTradeDistance = 600f;

		// Token: 0x0400014B RID: 331
		private const float TraitModifierStep = 0.375f;
	}
}
