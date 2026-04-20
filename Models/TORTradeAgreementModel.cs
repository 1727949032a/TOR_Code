using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000080 RID: 128
	public class TORTradeAgreementModel : DefaultTradeAgreementModel
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x0001C4EE File Offset: 0x0001A6EE
		public override int GetMaximumTradeAgreementCount(Kingdom kingdom)
		{
			return 3;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001C4F4 File Offset: 0x0001A6F4
		public override float GetScoreOfStartingTradeAgreement(Kingdom kingdom, Kingdom targetKingdom, Clan clan, out TextObject explanation, bool includeExplanation = false)
		{
			float scoreOfStartingTradeAgreement = base.GetScoreOfStartingTradeAgreement(kingdom, targetKingdom, clan, out explanation, includeExplanation);
			bool flag = scoreOfStartingTradeAgreement <= 0f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = !DiplomacyHelpers.IsWithinTradeDistance(kingdom, targetKingdom);
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					Hero hero = ((clan != null) ? clan.Leader : null);
					float traitModifier = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Calculating);
					float traitModifier2 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Generosity);
					float traitModifier3 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Honor);
					float traitModifier4 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Mercy);
					float num2 = this.CalculateDistanceScore(kingdom, targetKingdom);
					float num3 = this.CalculateCultureScore(kingdom, targetKingdom);
					float num4 = this.CalculateReligionScore(kingdom, targetKingdom);
					float num5 = this.CalculateLoreConsiderations(kingdom, targetKingdom);
					float num6 = this.CalculateEconomicBenefitScore(kingdom, targetKingdom) * traitModifier;
					float num7 = this.CalculateWarAlternativePenalty(kingdom, targetKingdom, traitModifier);
					float num8 = this.CalculateCalculatingScore(traitModifier);
					float num9 = this.CalculateGenerosityScore(traitModifier2);
					float num10 = this.CalculateHonorScore(kingdom, targetKingdom, traitModifier3);
					float num11 = DiplomacyHelpers.CalculateKingdomToKingdomRelation(kingdom, targetKingdom);
					float num12 = num11 * 0.2f * traitModifier4;
					float num13 = scoreOfStartingTradeAgreement + num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num12;
					num = MBMath.ClampFloat(num13, 0f, 100f);
				}
			}
			return num;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001C634 File Offset: 0x0001A834
		private float CalculateDistanceScore(Kingdom kingdom, Kingdom targetKingdom)
		{
			float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(kingdom, targetKingdom);
			bool flag = kingdomDistance <= 300f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = (300f - kingdomDistance) * 0.2f;
			}
			return num;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001C674 File Offset: 0x0001A874
		private float CalculateCultureScore(Kingdom kingdom, Kingdom targetKingdom)
		{
			bool flag = DiplomacyHelpers.AreSameCulture(kingdom, targetKingdom);
			float num;
			if (flag)
			{
				num = 15f;
			}
			else
			{
				float cultureCompatibility = DiplomacyHelpers.GetCultureCompatibility(kingdom, targetKingdom);
				num = cultureCompatibility * 15f;
			}
			return num;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001C6A8 File Offset: 0x0001A8A8
		private float CalculateReligionScore(Kingdom kingdom, Kingdom targetKingdom)
		{
			bool flag = DiplomacyHelpers.AreSameReligion(kingdom, targetKingdom);
			float num;
			if (flag)
			{
				num = 25f;
			}
			else
			{
				bool flag2 = DiplomacyHelpers.AreReligionsHostile(kingdom, targetKingdom);
				if (flag2)
				{
					num = -30f;
				}
				else
				{
					float pantheonCompatibility = DiplomacyHelpers.GetPantheonCompatibility(kingdom, targetKingdom);
					float religionCompatibility = DiplomacyHelpers.GetReligionCompatibility(kingdom, targetKingdom);
					num = pantheonCompatibility * 10f + religionCompatibility * 15f;
				}
			}
			return num;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001C704 File Offset: 0x0001A904
		private float CalculateLoreConsiderations(Kingdom kingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			CultureObject culture = kingdom.Culture;
			bool flag = ((culture != null) ? culture.StringId : null) == "eonir";
			if (flag)
			{
				num += 10f;
			}
			bool flag2 = targetKingdom.StringId == "wasteland";
			if (flag2)
			{
				num += 20f;
			}
			bool flag3 = kingdom.StringId == "montfort" && DiplomacyHelpers.GetKingdomPantheon(targetKingdom) == Pantheon.Human;
			if (flag3)
			{
				num += 20f;
			}
			float loreRivalryLevel = DiplomacyHelpers.GetLoreRivalryLevel(kingdom, targetKingdom);
			num += loreRivalryLevel * -25f;
			float loreAffinityLevel = DiplomacyHelpers.GetLoreAffinityLevel(kingdom, targetKingdom);
			return num + loreAffinityLevel * 20f;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		private float CalculateEconomicBenefitScore(Kingdom kingdom, Kingdom targetKingdom)
		{
			bool flag = kingdom.Settlements == null || targetKingdom.Settlements == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				HashSet<string> hashSet = new HashSet<string>();
				bool flag2 = false;
				float num2 = 0f;
				foreach (Settlement settlement in kingdom.Settlements)
				{
					bool flag3;
					if (settlement.IsVillage)
					{
						Village village = settlement.Village;
						flag3 = ((village != null) ? village.VillageType : null) != null;
					}
					else
					{
						flag3 = false;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						string stringId = settlement.Village.VillageType.StringId;
						hashSet.Add(stringId);
						bool flag5 = TORTradeAgreementModel.FoodResources.Contains(stringId);
						if (flag5)
						{
							flag2 = true;
						}
					}
					else
					{
						bool flag6 = settlement.IsTown && settlement.Town != null;
						if (flag6)
						{
							num2 += settlement.Town.Prosperity;
						}
					}
				}
				HashSet<string> hashSet2 = new HashSet<string>();
				bool flag7 = false;
				float num3 = 0f;
				foreach (Settlement settlement2 in targetKingdom.Settlements)
				{
					bool flag8;
					if (settlement2.IsVillage)
					{
						Village village2 = settlement2.Village;
						flag8 = ((village2 != null) ? village2.VillageType : null) != null;
					}
					else
					{
						flag8 = false;
					}
					bool flag9 = flag8;
					if (flag9)
					{
						string stringId2 = settlement2.Village.VillageType.StringId;
						hashSet2.Add(stringId2);
						bool flag10 = TORTradeAgreementModel.FoodResources.Contains(stringId2);
						if (flag10)
						{
							flag7 = true;
						}
					}
					else
					{
						bool flag11 = settlement2.IsTown && settlement2.Town != null;
						if (flag11)
						{
							num3 += settlement2.Town.Prosperity;
						}
					}
				}
				float num4 = 0f;
				int num5 = 0;
				foreach (string text in hashSet2)
				{
					bool flag12 = !hashSet.Contains(text);
					if (flag12)
					{
						num5++;
						bool flag13 = TORTradeAgreementModel.LuxuryResources.Contains(text) || TORTradeAgreementModel.MilitaryResources.Contains(text);
						if (flag13)
						{
							num5++;
						}
					}
				}
				num4 += (float)num5 * 3f;
				bool flag14 = !flag2 && flag7;
				if (flag14)
				{
					num4 += 10f;
				}
				bool flag15 = num3 > num2;
				if (flag15)
				{
					float num6 = num3 - num2;
					num4 += num6 * 0.002f;
				}
				num = num4;
			}
			return num;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001CA88 File Offset: 0x0001AC88
		private float CalculateWarAlternativePenalty(Kingdom kingdom, Kingdom targetKingdom, float calculatingModifier)
		{
			bool flag = calculatingModifier <= 1f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				bool flag2 = kingdom.IsAtWarWith(targetKingdom);
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					Campaign campaign = Campaign.Current;
					object obj;
					if (campaign == null)
					{
						obj = null;
					}
					else
					{
						GameModels models = campaign.Models;
						obj = ((models != null) ? models.DiplomacyModel : null);
					}
					TORDiplomacyModel tordiplomacyModel = obj as TORDiplomacyModel;
					bool flag3 = tordiplomacyModel == null;
					if (flag3)
					{
						num = 0f;
					}
					else
					{
						TextObject textObject;
						float scoreOfDeclaringWar = tordiplomacyModel.GetScoreOfDeclaringWar(kingdom, targetKingdom, kingdom.RulingClan, out textObject, false);
						bool flag4 = scoreOfDeclaringWar <= 0f;
						if (flag4)
						{
							num = 0f;
						}
						else
						{
							float num2 = Math.Min(scoreOfDeclaringWar / 10000f, 3f);
							float num3 = -num2 * 10f * (calculatingModifier - 1f);
							num = Math.Max(num3, -30f);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001CB64 File Offset: 0x0001AD64
		private float CalculateCalculatingScore(float calculatingModifier)
		{
			return (calculatingModifier - 1f) * 10f;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001CB84 File Offset: 0x0001AD84
		private float CalculateGenerosityScore(float generosityModifier)
		{
			return (generosityModifier - 1f) * 8f;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001CBA4 File Offset: 0x0001ADA4
		private float CalculateHonorScore(Kingdom kingdom, Kingdom targetKingdom, float honorModifier)
		{
			bool flag = DiplomacyHelpers.AreSameCulture(kingdom, targetKingdom) || DiplomacyHelpers.AreSameReligion(kingdom, targetKingdom);
			bool flag2 = !flag;
			float num;
			if (flag2)
			{
				num = 0f;
			}
			else
			{
				num = (honorModifier - 1f) * 6f;
			}
			return num;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001CBE7 File Offset: 0x0001ADE7
		private static TextObject _chaosCannotTradeText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_trade_chaos", "The forces of Chaos do not engage in trade.", false);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0001CBF9 File Offset: 0x0001ADF9
		private static TextObject _greenskinCannotTradeText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_trade_greenskin", "Greenskins do not understand the concept of trade.", false);
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001CC0C File Offset: 0x0001AE0C
		public override bool CanMakeTradeAgreement(Kingdom kingdom, Kingdom other, bool checkOtherSideTradeSupport, out TextObject reason, bool includeReason = false)
		{
			reason = (includeReason ? TextObject.GetEmpty() : null);
			Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(kingdom);
			Pantheon kingdomPantheon2 = DiplomacyHelpers.GetKingdomPantheon(other);
			bool flag = kingdomPantheon == Pantheon.Chaos || kingdomPantheon2 == Pantheon.Chaos;
			bool flag2;
			if (flag)
			{
				reason = TORTradeAgreementModel._chaosCannotTradeText;
				flag2 = false;
			}
			else
			{
				bool flag3 = kingdomPantheon == Pantheon.Greenskin || kingdomPantheon2 == Pantheon.Greenskin;
				if (flag3)
				{
					reason = TORTradeAgreementModel._greenskinCannotTradeText;
					flag2 = false;
				}
				else
				{
					flag2 = base.CanMakeTradeAgreement(kingdom, other, checkOtherSideTradeSupport, out reason, includeReason);
				}
			}
			return flag2;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001CC84 File Offset: 0x0001AE84
		public List<Kingdom> GetPotentialTradePartners(Kingdom kingdom, int maxCandidates = 3)
		{
			bool flag = kingdom == null;
			List<Kingdom> list;
			if (flag)
			{
				list = new List<Kingdom>();
			}
			else
			{
				Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(kingdom);
				bool flag2 = kingdomPantheon == Pantheon.Undead;
				List<Kingdom> candidateKingdoms = this.GetCandidateKingdoms(kingdom, flag2);
				List<Kingdom> list2 = candidateKingdoms.Where(delegate(Kingdom k)
				{
					TextObject textObject;
					return this.CanMakeTradeAgreement(kingdom, k, true, out textObject, false);
				}).ToList<Kingdom>();
				bool flag3 = !list2.Any<Kingdom>();
				if (flag3)
				{
					list = new List<Kingdom>();
				}
				else
				{
					List<Kingdom> list3 = (from x in (from x in list2.Select(delegate(Kingdom k)
							{
								TextObject textObject2;
								return new
								{
									Kingdom = k,
									Score = this.GetScoreOfStartingTradeAgreement(kingdom, k, kingdom.RulingClan, out textObject2, false)
								};
							})
							where x.Score > 0f
							orderby x.Score descending
							select x).Take(maxCandidates)
						select x.Kingdom).ToList<Kingdom>();
					list = list3;
				}
			}
			return list;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001CDAC File Offset: 0x0001AFAC
		private List<Kingdom> GetCandidateKingdoms(Kingdom kingdom, bool isUndead)
		{
			List<Kingdom> list2;
			if (isUndead)
			{
				List<Kingdom> list = (from k in Kingdom.All
					where k != kingdom && !k.IsEliminated
					where DiplomacyHelpers.GetKingdomPantheon(k) == Pantheon.Undead
					select k).ToList<Kingdom>();
				bool flag = list.Any<Kingdom>();
				if (flag)
				{
					list2 = list;
				}
				else
				{
					list2 = (from k in Kingdom.All
						where k != kingdom && !k.IsEliminated
						orderby DiplomacyHelpers.GetKingdomDistance(kingdom, k)
						select k).Take(10).ToList<Kingdom>();
				}
			}
			else
			{
				list2 = (from k in Kingdom.All
					where k != kingdom && !k.IsEliminated
					orderby DiplomacyHelpers.GetKingdomDistance(kingdom, k)
					select k).Take(5).ToList<Kingdom>();
			}
			return list2;
		}

		// Token: 0x0400019F RID: 415
		private const float SameCultureBonus = 15f;

		// Token: 0x040001A0 RID: 416
		private const float CultureCompatibilityWeight = 15f;

		// Token: 0x040001A1 RID: 417
		private const float SameReligionBonus = 25f;

		// Token: 0x040001A2 RID: 418
		private const float HostileReligionPenalty = -30f;

		// Token: 0x040001A3 RID: 419
		private const float PantheonCompatibilityWeight = 10f;

		// Token: 0x040001A4 RID: 420
		private const float ReligionCompatibilityWeight = 15f;

		// Token: 0x040001A5 RID: 421
		private const float CalculatingTraitWeight = 10f;

		// Token: 0x040001A6 RID: 422
		private const float GenerosityTraitWeight = 8f;

		// Token: 0x040001A7 RID: 423
		private const float HonorTraitWeight = 6f;

		// Token: 0x040001A8 RID: 424
		private const float ComplementaryResourceWeight = 3f;

		// Token: 0x040001A9 RID: 425
		private const float FoodScarcityBonusWeight = 10f;

		// Token: 0x040001AA RID: 426
		private const float ProsperityDifferenceWeight = 0.002f;

		// Token: 0x040001AB RID: 427
		private const float EonirTradeBonus = 10f;

		// Token: 0x040001AC RID: 428
		private const float WastelandBonus = 20f;

		// Token: 0x040001AD RID: 429
		private const float MontfortBonus = 20f;

		// Token: 0x040001AE RID: 430
		private const float LoreRivalryTradePenalty = -25f;

		// Token: 0x040001AF RID: 431
		private const float LoreAffinityTradeBonus = 20f;

		// Token: 0x040001B0 RID: 432
		private const float KingdomRelationWeight = 0.2f;

		// Token: 0x040001B1 RID: 433
		private static readonly HashSet<string> FoodResources = new HashSet<string> { "grain_farm", "cattle_farm", "sheep_farm", "swine_farm", "fisherman", "date_farm", "olive_trees" };

		// Token: 0x040001B2 RID: 434
		private static readonly HashSet<string> LuxuryResources = new HashSet<string> { "silver_mine", "vineyard", "silk", "silkworm_farm", "fur_trader" };

		// Token: 0x040001B3 RID: 435
		private static readonly HashSet<string> MilitaryResources = new HashSet<string> { "iron_mine", "europe_horse_ranch", "steppe_horse_ranch", "desert_horse_ranch", "lumberjack" };
	}
}
