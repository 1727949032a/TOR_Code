using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Diplomacy;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x0200007D RID: 125
	public class TORDiplomacyModel : DefaultDiplomacyModel
	{
		// Token: 0x06000360 RID: 864 RVA: 0x000192F9 File Offset: 0x000174F9
		public override int GetInfluenceCostOfProposingPeace(Clan proposingClan)
		{
			return 150;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00019300 File Offset: 0x00017500
		public override int GetInfluenceCostOfProposingWar(Clan proposingClan)
		{
			return 150;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00019308 File Offset: 0x00017508
		public override float GetRelationIncreaseFactor(Hero hero1, Hero hero2, float relationChange)
		{
			float relationIncreaseFactor = base.GetRelationIncreaseFactor(hero1, hero2, relationChange);
			ExplainedNumber explainedNumber = new ExplainedNumber(relationIncreaseFactor, false, null);
			Hero hero3 = ((hero1.IsHumanPlayerCharacter || hero2.IsHumanPlayerCharacter) ? (hero1.IsHumanPlayerCharacter ? hero1 : hero2) : null);
			bool flag = hero3 == null;
			float num;
			if (flag)
			{
				num = relationIncreaseFactor;
			}
			else
			{
				Hero hero4 = ((!hero1.IsHumanPlayerCharacter || !hero2.IsHumanPlayerCharacter) ? ((!hero1.IsHumanPlayerCharacter) ? hero1 : hero2) : null);
				bool flag2 = hero3.HasAnyCareer();
				if (flag2)
				{
					List<string> allCareerChoices = hero3.GetAllCareerChoices();
					bool flag3 = allCareerChoices.Contains("CourtleyPassive1");
					if (flag3)
					{
						bool flag4 = relationIncreaseFactor > 0f;
						if (flag4)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("CourtleyPassive1");
							bool flag5 = choice != null;
							if (flag5)
							{
								float num2 = (choice.Passive.InterpretAsPercentage ? (choice.Passive.EffectMagnitude / 100f) : choice.Passive.EffectMagnitude);
								explainedNumber.AddFactor(num2, null);
							}
						}
					}
					bool flag6 = allCareerChoices.Contains("JustCausePassive4");
					if (flag6)
					{
						bool flag7 = relationIncreaseFactor > 0f;
						if (flag7)
						{
							bool flag8 = hero4 != null && hero4.Culture.StringId == "vlandia";
							if (flag8)
							{
								CareerChoiceObject choice2 = TORCareerChoices.GetChoice("JustCausePassive4");
								bool flag9 = choice2 != null;
								if (flag9)
								{
									float num3 = (choice2.Passive.InterpretAsPercentage ? (choice2.Passive.EffectMagnitude / 100f) : choice2.Passive.EffectMagnitude);
									explainedNumber.AddFactor(num3, null);
								}
							}
						}
					}
				}
				num = explainedNumber.ResultNumber;
			}
			return num;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000194B8 File Offset: 0x000176B8
		public override float GetScoreOfDeclaringWar(IFaction factionDeclaresWar, IFaction factionDeclaredWar, Clan evaluatingClan, out TextObject reason, bool includeReason = false)
		{
			reason = new TextObject("It is time to declare war!", null);
			Kingdom kingdom = factionDeclaresWar as Kingdom;
			Kingdom kingdom2;
			bool flag;
			if (kingdom != null)
			{
				kingdom2 = factionDeclaredWar as Kingdom;
				flag = kingdom2 != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			float num;
			if (flag2)
			{
				int offensiveWarCount = this.GetOffensiveWarCount(kingdom);
				bool flag3 = (float)offensiveWarCount >= TORConfig.NumMaxKingdomWars;
				if (flag3)
				{
					num = -100000f;
				}
				else
				{
					float num2 = this.CalculateWarTargetScore(kingdom, kingdom2, evaluatingClan);
					num2 += (float)MBRandom.RandomInt(-25, 25);
					num = num2;
				}
			}
			else
			{
				num = base.GetScoreOfDeclaringWar(factionDeclaresWar, factionDeclaredWar, evaluatingClan, out reason, includeReason);
			}
			return num;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00019548 File Offset: 0x00017748
		public override float GetScoreOfDeclaringPeace(IFaction factionDeclaresPeace, IFaction factionDeclaredPeace)
		{
			bool flag = factionDeclaresPeace.Culture.StringId == "chaos_culture" || factionDeclaredPeace.Culture.StringId == "chaos_culture";
			float num;
			if (flag)
			{
				num = float.MinValue;
			}
			else
			{
				Kingdom kingdom = factionDeclaresPeace as Kingdom;
				Kingdom kingdom2;
				bool flag2;
				if (kingdom != null)
				{
					kingdom2 = factionDeclaredPeace as Kingdom;
					flag2 = kingdom2 != null;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					int warCount = kingdom.GetWarCount();
					bool flag4 = (float)warCount <= TORConfig.NumMinKingdomWars;
					if (flag4)
					{
						num = -100000f;
					}
					else
					{
						float num2 = this.CalculatePeaceScore(kingdom, kingdom2, kingdom.RulingClan);
						float decisionMakingThreshold = this.GetDecisionMakingThreshold(kingdom);
						num = num2 * (decisionMakingThreshold / 80f);
					}
				}
				else
				{
					num = base.GetScoreOfDeclaringPeace(factionDeclaresPeace, factionDeclaredPeace);
				}
			}
			return num;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00019608 File Offset: 0x00017808
		public override float GetScoreOfDeclaringPeaceForClan(IFaction factionDeclaresPeace, IFaction factionDeclaredPeace, Clan evaluatingClan, out TextObject reason, bool includeReason = false)
		{
			reason = TextObject.GetEmpty();
			bool flag = factionDeclaresPeace.Culture.StringId == "chaos_culture" || factionDeclaredPeace.Culture.StringId == "chaos_culture";
			float num;
			if (flag)
			{
				num = float.MinValue;
			}
			else
			{
				Kingdom kingdom = factionDeclaresPeace as Kingdom;
				Kingdom kingdom2;
				bool flag2;
				if (kingdom != null)
				{
					kingdom2 = factionDeclaredPeace as Kingdom;
					flag2 = kingdom2 != null;
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					int warCount = kingdom.GetWarCount();
					bool flag4 = (float)warCount <= TORConfig.NumMinKingdomWars;
					if (flag4)
					{
						num = -100000f;
					}
					else
					{
						float num2 = this.CalculatePeaceScore(kingdom, kingdom2, evaluatingClan);
						float decisionMakingThreshold = this.GetDecisionMakingThreshold(kingdom);
						num = num2 * (decisionMakingThreshold / 80f);
					}
				}
				else
				{
					num = base.GetScoreOfDeclaringPeaceForClan(factionDeclaresPeace, factionDeclaredPeace, evaluatingClan, out reason, includeReason);
				}
			}
			return num;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x000196D0 File Offset: 0x000178D0
		public float CalculatePeaceScore(Kingdom kingdom, Kingdom enemyKingdom, Clan evaluatingClan)
		{
			float num = 0f;
			Hero hero = ((evaluatingClan != null) ? evaluatingClan.Leader : null);
			float traitModifier = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Honor);
			float inverseTraitModifier = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Honor);
			float inverseTraitModifier2 = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Valor);
			float traitModifier2 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Calculating);
			float traitModifier3 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Mercy);
			float inverseTraitModifier3 = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Generosity);
			Campaign campaign = Campaign.Current;
			TORAllianceWarBehavior torallianceWarBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<TORAllianceWarBehavior>() : null);
			bool flag = torallianceWarBehavior != null && torallianceWarBehavior.IsAllianceWar(kingdom, enemyKingdom);
			StanceLink stanceWith = kingdom.GetStanceWith(enemyKingdom);
			float num2 = ((stanceWith != null) ? stanceWith.WarStartDate.ElapsedDaysUntilNow : 0f);
			num += this.CalculateStrengthPeaceScore(kingdom, enemyKingdom) * inverseTraitModifier * traitModifier2;
			num += this.CalculateWarWearinessScore(num2) * inverseTraitModifier2;
			num += this.CalculateRelationPeaceScore(evaluatingClan, enemyKingdom, num2);
			num += this.CalculateCompatibilityPeaceScore(kingdom, enemyKingdom, num2) * traitModifier3;
			num += this.CalculateTerritorialSatisfactionScore(kingdom, enemyKingdom) * inverseTraitModifier3;
			num += this.CalculateWarLimitPeaceScore(kingdom, enemyKingdom, flag);
			num += this.CalculateExternalThreatPeaceScore(kingdom, enemyKingdom);
			num += this.CalculateLoreRelationshipPeaceScore(kingdom, enemyKingdom);
			bool flag2 = flag;
			if (flag2)
			{
				num += -60f * traitModifier;
			}
			return num;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001980C File Offset: 0x00017A0C
		private float CalculateStrengthPeaceScore(Kingdom kingdom, Kingdom enemyKingdom)
		{
			float allianceTotalStrength = kingdom.GetAllianceTotalStrength();
			float num = Math.Max(enemyKingdom.GetAllianceTotalStrength(), 1f);
			float num2 = allianceTotalStrength / num;
			bool flag = num2 > 1.4f;
			float num4;
			if (flag)
			{
				float num3 = Math.Min(num2 - 1f, 2f);
				num4 = -50f * num3;
			}
			else
			{
				bool flag2 = num2 >= 1f;
				if (flag2)
				{
					num4 = 0f;
				}
				else
				{
					bool flag3 = num2 < 0.7f;
					if (flag3)
					{
						float num5 = 0.7f / Math.Max(num2, 0.1f);
						num4 = 50f * num5;
					}
					else
					{
						num4 = 25f * (1f - num2) / 0.3f;
					}
				}
			}
			return num4;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000198C4 File Offset: 0x00017AC4
		private float CalculateWarWearinessScore(float warDurationDays)
		{
			bool flag = warDurationDays <= 30f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = warDurationDays - 30f;
				num = num2 * 0.5f;
			}
			return num;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000198FC File Offset: 0x00017AFC
		private float CalculateRelationPeaceScore(Clan evaluatingClan, Kingdom enemyKingdom, float warDurationDays)
		{
			float num = DiplomacyHelpers.CalculateClanToKingdomRelation(evaluatingClan, enemyKingdom);
			float num2 = num * 0.3f;
			float num3 = num * warDurationDays * 0.01f;
			return num2 + num3;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0001992C File Offset: 0x00017B2C
		private float CalculateCompatibilityPeaceScore(Kingdom kingdom, Kingdom enemyKingdom, float warDurationDays)
		{
			float religionCompatibility = DiplomacyHelpers.GetReligionCompatibility(kingdom, enemyKingdom);
			float cultureCompatibility = DiplomacyHelpers.GetCultureCompatibility(kingdom, enemyKingdom);
			float num = religionCompatibility + cultureCompatibility;
			float num2 = num * 20f;
			float num3 = num * warDurationDays * 0.3f;
			return num2 + num3;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0001996C File Offset: 0x00017B6C
		private float CalculateTerritorialSatisfactionScore(Kingdom kingdom, Kingdom enemyKingdom)
		{
			int num = 0;
			int num2 = 0;
			foreach (Settlement settlement in enemyKingdom.Settlements)
			{
				bool flag = settlement.Town == null;
				if (!flag)
				{
					string rightfulOwner = TORConstants.SettlementPrefixToFaction.GetRightfulOwner(settlement.StringId);
					bool flag2 = rightfulOwner == kingdom.StringId;
					if (flag2)
					{
						num++;
					}
				}
			}
			foreach (Settlement settlement2 in kingdom.Settlements)
			{
				bool flag3 = settlement2.Town == null;
				if (!flag3)
				{
					string rightfulOwner2 = TORConstants.SettlementPrefixToFaction.GetRightfulOwner(settlement2.StringId);
					bool flag4 = rightfulOwner2 == enemyKingdom.StringId;
					if (flag4)
					{
						num2++;
					}
				}
			}
			bool flag5 = num > 0;
			float num3;
			if (flag5)
			{
				num3 = -40f * (float)num;
			}
			else
			{
				bool flag6 = num2 > 0;
				if (flag6)
				{
					num3 = 40f;
				}
				else
				{
					num3 = 12f;
				}
			}
			return num3;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00019AA4 File Offset: 0x00017CA4
		private float CalculateWarLimitPeaceScore(Kingdom kingdom, Kingdom enemyKingdom, bool isAllianceWar)
		{
			int offensiveWarCount = this.GetOffensiveWarCount(kingdom);
			int warCount = kingdom.GetWarCount();
			bool flag = (float)warCount <= TORConfig.NumMaxKingdomWars;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				int num2 = warCount - (int)TORConfig.NumMaxKingdomWars;
				if (isAllianceWar)
				{
					num = 80f * (float)num2 * 0.3f;
				}
				else
				{
					num = 80f * (float)num2;
				}
			}
			return num;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00019B0C File Offset: 0x00017D0C
		private float CalculateExternalThreatPeaceScore(Kingdom kingdom, Kingdom enemyKingdom)
		{
			float allianceTotalStrength = kingdom.GetAllianceTotalStrength();
			float num = 0f;
			foreach (Kingdom kingdom2 in kingdom.GetEnemyKingdoms())
			{
				bool flag = kingdom2 == enemyKingdom;
				if (!flag)
				{
					CultureObject culture = kingdom2.Culture;
					bool flag2 = ((culture != null) ? culture.StringId : null) == "chaos_culture";
					if (flag2)
					{
						num = Math.Max(num, kingdom2.GetAllianceTotalStrength() * 1.5f);
					}
					else
					{
						num = Math.Max(num, kingdom2.GetAllianceTotalStrength());
					}
				}
			}
			bool flag3 = num < allianceTotalStrength * 1.5f;
			float num2;
			if (flag3)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = num / allianceTotalStrength;
				float allianceTotalStrength2 = enemyKingdom.GetAllianceTotalStrength();
				float num4 = num / Math.Max(allianceTotalStrength2, 1f);
				num2 = 60f * (num3 - 1.5f) * Math.Min(num4, 3f);
			}
			return num2;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00019C18 File Offset: 0x00017E18
		private float CalculateLoreRelationshipPeaceScore(Kingdom kingdom, Kingdom enemyKingdom)
		{
			float num = 0f;
			float loreRivalryLevel = DiplomacyHelpers.GetLoreRivalryLevel(kingdom, enemyKingdom);
			num += loreRivalryLevel * -50f;
			float loreAffinityLevel = DiplomacyHelpers.GetLoreAffinityLevel(kingdom, enemyKingdom);
			return num + loreAffinityLevel * 40f;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00019C58 File Offset: 0x00017E58
		private float CalculateWarTargetScore(Kingdom declaringKingdom, Kingdom targetKingdom, Clan evaluatingClan)
		{
			bool flag = !DiplomacyHelpers.IsWithinWarDistance(declaringKingdom, targetKingdom);
			float num;
			if (flag)
			{
				num = -200000f;
			}
			else
			{
				Hero hero = ((evaluatingClan != null) ? evaluatingClan.Leader : null);
				float traitModifier = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Honor);
				float inverseTraitModifier = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Generosity);
				float traitModifier2 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Calculating);
				float inverseTraitModifier2 = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Calculating);
				float traitModifier3 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Mercy);
				float traitModifier4 = DiplomacyHelpers.GetTraitModifier(hero, DefaultTraits.Valor);
				float num2 = (declaringKingdom.HasTradeAgreementWith(targetKingdom) ? (-3000f * traitModifier) : 0f);
				float num3 = (declaringKingdom.IsAllyWith(targetKingdom) ? (-7000f * traitModifier) : 0f);
				float num4 = this.CalculateRichesScore(declaringKingdom, targetKingdom) * inverseTraitModifier * traitModifier2;
				float num5 = this.CalculateRelationScore(evaluatingClan, targetKingdom) * traitModifier3;
				float num6 = this.CalculateDistanceScore(declaringKingdom, targetKingdom);
				float num7 = this.CalculateReligionScore(declaringKingdom, targetKingdom) * inverseTraitModifier2 * traitModifier3;
				float num8 = this.CalculateCultureScore(declaringKingdom, targetKingdom) * traitModifier * inverseTraitModifier2;
				float num9 = this.CalculateTerritorialIntegrityScore(declaringKingdom, targetKingdom, hero);
				float num10 = this.CalculateLorewiseRivalryScore(declaringKingdom, targetKingdom) * traitModifier4;
				float num11 = this.CalculateTacticalScore(declaringKingdom, targetKingdom);
				float inverseTraitModifier3 = DiplomacyHelpers.GetInverseTraitModifier(hero, DefaultTraits.Mercy);
				float num12 = ((num11 >= 0f) ? (num11 * traitModifier4 * inverseTraitModifier3) : (num11 / Math.Max(traitModifier4 * traitModifier3, 0.1f)));
				float num13 = num12 * traitModifier2;
				float num14 = num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num13;
				num = num14;
			}
			return num;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00019DD4 File Offset: 0x00017FD4
		private float CalculateLorewiseRivalryScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			CultureObject culture = declaringKingdom.Culture;
			bool flag = ((culture != null) ? culture.StringId : null) == "sturgia";
			if (flag)
			{
				Pantheon pantheon = targetKingdom.Leader.GetDominantReligion().Pantheon;
				bool flag2 = pantheon == Pantheon.Greenskin;
				if (flag2)
				{
					int num2 = 0;
					foreach (Settlement settlement in targetKingdom.Settlements)
					{
						bool flag3 = settlement.Town == null;
						if (!flag3)
						{
							bool flag4 = !settlement.IsDwarfKarak();
							if (!flag4)
							{
								num2++;
							}
						}
					}
					num += (float)num2 * 15000f;
				}
			}
			CultureObject culture2 = targetKingdom.Culture;
			string text = ((culture2 != null) ? culture2.StringId : null);
			bool flag5 = text == "chaos_culture";
			if (flag5)
			{
				Pantheon pantheon2 = declaringKingdom.Leader.GetDominantReligion().Pantheon;
				bool flag6 = pantheon2 == Pantheon.Human || pantheon2 == Pantheon.Dwarven || pantheon2 == Pantheon.Elven;
				if (flag6)
				{
					int num3 = targetKingdom.Settlements.Count((Settlement s) => s.Town != null);
					num += (float)num3 * 12000f;
				}
			}
			float loreRivalryLevel = DiplomacyHelpers.GetLoreRivalryLevel(declaringKingdom, targetKingdom);
			num += loreRivalryLevel * 5000f;
			float loreAffinityLevel = DiplomacyHelpers.GetLoreAffinityLevel(declaringKingdom, targetKingdom);
			num += loreAffinityLevel * -3000f;
			return num;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00019F60 File Offset: 0x00018160
		private float CalculateTerritorialIntegrityScore(Kingdom declaringKingdom, Kingdom targetKingdom, Hero leader = null)
		{
			float inverseTraitModifier = DiplomacyHelpers.GetInverseTraitModifier(leader, DefaultTraits.Generosity);
			float traitModifier = DiplomacyHelpers.GetTraitModifier(leader, DefaultTraits.Mercy);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			Hero leader2 = declaringKingdom.Leader;
			Pantheon? pantheon;
			if (leader2 == null)
			{
				pantheon = null;
			}
			else
			{
				ReligionObject dominantReligion = leader2.GetDominantReligion();
				pantheon = ((dominantReligion != null) ? new Pantheon?(dominantReligion.Pantheon) : null);
			}
			Pantheon? pantheon2 = pantheon;
			Pantheon valueOrDefault = pantheon2.GetValueOrDefault();
			Settlement factionMidSettlement = declaringKingdom.FactionMidSettlement;
			foreach (Settlement settlement in targetKingdom.Settlements)
			{
				bool flag = settlement.Town == null;
				if (!flag)
				{
					string rightfulOwner = TORConstants.SettlementPrefixToFaction.GetRightfulOwner(settlement.StringId);
					bool flag2 = string.IsNullOrEmpty(rightfulOwner);
					if (!flag2)
					{
						float num4 = this.CalculateSettlementDistanceFactor(factionMidSettlement, settlement);
						bool flag3 = rightfulOwner == declaringKingdom.StringId;
						if (!flag3)
						{
							string factionCulture = TORConstants.SettlementPrefixToFaction.GetFactionCulture(rightfulOwner);
							if (factionCulture == null)
							{
								goto IL_0133;
							}
							string text = factionCulture;
							CultureObject culture = declaringKingdom.Culture;
							if (!(text == ((culture != null) ? culture.StringId : null)))
							{
								goto IL_0133;
							}
							CultureObject culture2 = targetKingdom.Culture;
							bool flag4 = ((culture2 != null) ? culture2.StringId : null) != factionCulture;
							IL_0134:
							bool flag5 = flag4;
							if (flag5)
							{
								num2 += num4;
								continue;
							}
							Pantheon pantheon3 = ReligionObjectHelper.GetPantheon(factionCulture);
							Hero leader3 = targetKingdom.Leader;
							Pantheon? pantheon4;
							if (leader3 == null)
							{
								pantheon4 = null;
							}
							else
							{
								ReligionObject dominantReligion2 = leader3.GetDominantReligion();
								pantheon4 = ((dominantReligion2 != null) ? new Pantheon?(dominantReligion2.Pantheon) : null);
							}
							pantheon2 = pantheon4;
							Pantheon valueOrDefault2 = pantheon2.GetValueOrDefault();
							bool flag6 = pantheon3 == valueOrDefault && valueOrDefault2 != pantheon3;
							if (flag6)
							{
								num3 += num4;
							}
							continue;
							IL_0133:
							flag4 = false;
							goto IL_0134;
						}
						num += num4;
					}
				}
			}
			return num * 5000f * inverseTraitModifier + num2 * 2500f * traitModifier + num3 * 1000f * traitModifier;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001A178 File Offset: 0x00018378
		private float CalculateRichesScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			bool flag = targetKingdom.Settlements == null || !targetKingdom.Settlements.Any<Settlement>();
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = 0f;
				float num3 = 0f;
				HashSet<string> hashSet = new HashSet<string>();
				HashSet<string> hashSet2 = new HashSet<string>();
				foreach (Settlement settlement in declaringKingdom.Settlements)
				{
					bool flag2;
					if (settlement.IsVillage)
					{
						Village village = settlement.Village;
						flag2 = ((village != null) ? village.VillageType : null) != null;
					}
					else
					{
						flag2 = false;
					}
					bool flag3 = flag2;
					if (flag3)
					{
						hashSet.Add(settlement.Village.VillageType.StringId);
					}
				}
				foreach (Settlement settlement2 in targetKingdom.Settlements)
				{
					bool flag4 = settlement2.IsVillage && settlement2.Village != null;
					if (flag4)
					{
						num2 += settlement2.Village.Hearth;
						bool flag5 = settlement2.Village.VillageType != null;
						if (flag5)
						{
							hashSet2.Add(settlement2.Village.VillageType.StringId);
						}
					}
					else
					{
						bool flag6 = settlement2.IsTown && settlement2.Town != null;
						if (flag6)
						{
							num3 += settlement2.Town.Prosperity;
						}
					}
				}
				float num4 = 0f;
				foreach (string text in hashSet2)
				{
					bool flag7 = !hashSet.Contains(text);
					if (flag7)
					{
						num4 += TORDiplomacyModel.ResourceValues.GetValueOrDefault(text, 100f);
					}
				}
				float num5 = num2 * 0.5f;
				float num6 = num3 * 0.1f;
				float num7 = num5 + num6 + num4;
				int warCount = targetKingdom.GetWarCount();
				float num8 = Math.Max(0.2f, 1f - (float)warCount * 0.25f);
				num = num7 * num8;
			}
			return num;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0001A3D4 File Offset: 0x000185D4
		private float CalculateRelationScore(Clan evaluatingClan, Kingdom targetKingdom)
		{
			bool flag = ((evaluatingClan != null) ? evaluatingClan.Leader : null) == null || targetKingdom == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				Hero leader = evaluatingClan.Leader;
				float num2 = 0f;
				int num3 = 0;
				foreach (Clan clan in targetKingdom.Clans)
				{
					bool flag2 = clan.Leader != null && clan.Leader.IsAlive;
					if (flag2)
					{
						num2 += (float)leader.GetRelation(clan.Leader);
						num3++;
					}
				}
				bool flag3 = num3 == 0;
				if (flag3)
				{
					num = 1000f;
				}
				else
				{
					float num4 = num2 / (float)num3;
					bool flag4 = num4 >= 80f;
					if (flag4)
					{
						num = -3000f;
					}
					else
					{
						bool flag5 = num4 >= 25f;
						if (flag5)
						{
							num = -1500f;
						}
						else
						{
							bool flag6 = num4 >= -25f;
							if (flag6)
							{
								num = 1000f;
							}
							else
							{
								bool flag7 = num4 >= -80f;
								if (flag7)
								{
									num = 2000f;
								}
								else
								{
									num = 3000f;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0001A520 File Offset: 0x00018720
		private float CalculateDistanceScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(declaringKingdom, targetKingdom);
			bool flag = kingdomDistance >= 300f;
			float num;
			if (flag)
			{
				num = -5000f;
			}
			else
			{
				float num2 = (500f - kingdomDistance) * 5f;
				num = Math.Max(-5000f, Math.Min(2500f, num2));
			}
			return num;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001A574 File Offset: 0x00018774
		private float CalculateReligionScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			float religionCompatibility = DiplomacyHelpers.GetReligionCompatibility(declaringKingdom, targetKingdom);
			return -religionCompatibility * TORConfig.DeclareWarScoreReligiousEffectMultiplier * 100f;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0001A59C File Offset: 0x0001879C
		private float CalculateCultureScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			float cultureCompatibility = DiplomacyHelpers.GetCultureCompatibility(declaringKingdom, targetKingdom);
			return -cultureCompatibility * 3000f;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001A5C0 File Offset: 0x000187C0
		private float CalculateTacticalScore(Kingdom declaringKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			float allianceTotalStrength = declaringKingdom.GetAllianceTotalStrength();
			float num2 = Math.Max(targetKingdom.GetAllianceTotalStrength(), 1f);
			float num3 = allianceTotalStrength / num2;
			num += num3 * TORConfig.DeclareWarScoreFactionStrengthMultiplier * 100f;
			int warCount = targetKingdom.GetWarCount();
			num += Math.Min((float)warCount * 1500f, 3000f);
			int offensiveWarCount = this.GetOffensiveWarCount(declaringKingdom);
			num += (float)(1 - offensiveWarCount) * 2000f;
			return Math.Max(num, -4000f);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001A648 File Offset: 0x00018848
		private int GetOffensiveWarCount(Kingdom kingdom)
		{
			Campaign campaign = Campaign.Current;
			TORAllianceWarBehavior torallianceWarBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<TORAllianceWarBehavior>() : null);
			bool flag = torallianceWarBehavior != null;
			int num;
			if (flag)
			{
				num = torallianceWarBehavior.GetOffensiveWarCount(kingdom);
			}
			else
			{
				num = kingdom.GetWarCount();
			}
			return num;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0001A688 File Offset: 0x00018888
		public override float GetScoreOfMercenaryToLeaveKingdom(Clan mercenaryClan, Kingdom kingdom)
		{
			float num = base.GetScoreOfMercenaryToLeaveKingdom(mercenaryClan, kingdom);
			bool flag = mercenaryClan.Culture.StringId == "empire" && mercenaryClan.StringId.Contains("rogue");
			if (flag)
			{
				Kingdom kingdom2 = Kingdom.All.FirstOrDefaultQ((Kingdom x) => x.StringId == "empire");
				bool flag2 = kingdom2 != null;
				if (flag2)
				{
					bool flag3 = kingdom.IsAtWarWith(kingdom2);
					if (flag3)
					{
						num += 10000f;
					}
				}
			}
			return num;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001A724 File Offset: 0x00018924
		public override float GetScoreOfMercenaryToJoinKingdom(Clan mercenaryClan, Kingdom kingdom)
		{
			float num = base.GetScoreOfMercenaryToJoinKingdom(mercenaryClan, kingdom);
			bool flag = kingdom == null || mercenaryClan == null;
			float num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				bool flag2 = kingdom.Culture.StringId == "empire";
				if (flag2)
				{
					bool flag3 = mercenaryClan.Culture.StringId == "empire" && (mercenaryClan.StringId.Contains("empire_college_magic") || mercenaryClan.StringId.Contains("empire_cult_sigmar"));
					if (flag3)
					{
						num += 1000f;
					}
				}
				bool flag4 = kingdom.Culture.StringId == "vlandia";
				if (flag4)
				{
					bool flag5 = mercenaryClan.Culture.StringId == "vlandia";
					if (flag5)
					{
						num = 1000f;
					}
					else
					{
						num = -10000f;
					}
				}
				bool flag6 = kingdom.Culture.StringId != "empire" && mercenaryClan.Culture.StringId == "empire" && (mercenaryClan.StringId.Contains("empire_college_magic") || mercenaryClan.StringId.Contains("empire_cult_sigmar"));
				if (flag6)
				{
					num2 = -10000f;
				}
				else
				{
					bool flag7 = kingdom.Culture.StringId != "vlandia" && mercenaryClan.Culture.StringId == "vlandia";
					if (flag7)
					{
						num2 = -10000f;
					}
					else
					{
						bool flag8 = mercenaryClan.StringId == "tor_dog_clan_hero_curse" && (kingdom.Culture.StringId == "khuzait" || kingdom.Culture.StringId == "mousillon" || kingdom.Culture.StringId == "vlandia");
						if (flag8)
						{
							num2 = -10000f;
						}
						else
						{
							bool flag9 = mercenaryClan.Culture.StringId == "druchii";
							if (flag9)
							{
								num = -10000f;
							}
							num2 = num;
						}
					}
				}
			}
			return num2;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001A940 File Offset: 0x00018B40
		public Kingdom GetWarDeclarationTargetCandidate(Kingdom consideringKingdom)
		{
			TORDiplomacyModel.<>c__DisplayClass61_0 CS$<>8__locals1 = new TORDiplomacyModel.<>c__DisplayClass61_0();
			CS$<>8__locals1.consideringKingdom = consideringKingdom;
			bool flag = CS$<>8__locals1.consideringKingdom == null;
			Kingdom kingdom;
			if (flag)
			{
				kingdom = null;
			}
			else
			{
				TORDiplomacyModel.<>c__DisplayClass61_0 CS$<>8__locals2 = CS$<>8__locals1;
				Campaign campaign = Campaign.Current;
				KingdomDecisionPermissionModel kingdomDecisionPermissionModel;
				if (campaign == null)
				{
					kingdomDecisionPermissionModel = null;
				}
				else
				{
					GameModels models = campaign.Models;
					kingdomDecisionPermissionModel = ((models != null) ? models.KingdomDecisionPermissionModel : null);
				}
				CS$<>8__locals2.permissionModel = kingdomDecisionPermissionModel;
				bool flag2 = CS$<>8__locals1.permissionModel == null;
				if (flag2)
				{
					kingdom = null;
				}
				else
				{
					List<Kingdom> list = Kingdom.All.WhereQ(delegate(Kingdom x)
					{
						TextObject textObject;
						bool flag5;
						if (!x.IsEliminated && x != CS$<>8__locals1.consideringKingdom && CS$<>8__locals1.permissionModel.IsWarDecisionAllowedBetweenKingdoms(CS$<>8__locals1.consideringKingdom, x, out textObject) && !CS$<>8__locals1.consideringKingdom.IsAtWarWith(x))
						{
							StanceLink stanceWith = x.GetStanceWith(CS$<>8__locals1.consideringKingdom);
							bool flag4;
							if (stanceWith == null)
							{
								flag4 = true;
							}
							else
							{
								CampaignTime peaceDeclarationDate = stanceWith.PeaceDeclarationDate;
								flag4 = false;
							}
							if (!flag4)
							{
								StanceLink stanceWith2 = x.GetStanceWith(CS$<>8__locals1.consideringKingdom);
								float? num = ((stanceWith2 != null) ? new float?(stanceWith2.PeaceDeclarationDate.ElapsedDaysUntilNow) : null);
								float minPeaceDays = TORConfig.MinPeaceDays;
								flag5 = (num.GetValueOrDefault() > minPeaceDays) & (num != null);
							}
							else
							{
								flag5 = true;
							}
						}
						else
						{
							flag5 = false;
						}
						return flag5;
					}).ToListQ<Kingdom>();
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						Dictionary<Kingdom, float> dictionary = new Dictionary<Kingdom, float>();
						foreach (Kingdom kingdom2 in list)
						{
							dictionary[kingdom2] = this.CalculateWarTargetScore(CS$<>8__locals1.consideringKingdom, kingdom2, CS$<>8__locals1.consideringKingdom.RulingClan);
						}
						Kingdom key = dictionary.OrderByDescending((KeyValuePair<Kingdom, float> x) => x.Value).Take(3).GetRandomElementInefficiently<KeyValuePair<Kingdom, float>>()
							.Key;
						kingdom = key;
					}
					else
					{
						kingdom = null;
					}
				}
			}
			return kingdom;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0001AA88 File Offset: 0x00018C88
		public Kingdom GetPeaceDeclarationTargetCandidate(Kingdom consideringKingdom, bool isEmergency = false)
		{
			TORDiplomacyModel.<>c__DisplayClass62_0 CS$<>8__locals1 = new TORDiplomacyModel.<>c__DisplayClass62_0();
			CS$<>8__locals1.consideringKingdom = consideringKingdom;
			CS$<>8__locals1.isEmergency = isEmergency;
			bool flag = CS$<>8__locals1.consideringKingdom == null;
			Kingdom kingdom;
			if (flag)
			{
				kingdom = null;
			}
			else
			{
				TORDiplomacyModel.<>c__DisplayClass62_0 CS$<>8__locals2 = CS$<>8__locals1;
				Campaign campaign = Campaign.Current;
				KingdomDecisionPermissionModel kingdomDecisionPermissionModel;
				if (campaign == null)
				{
					kingdomDecisionPermissionModel = null;
				}
				else
				{
					GameModels models = campaign.Models;
					kingdomDecisionPermissionModel = ((models != null) ? models.KingdomDecisionPermissionModel : null);
				}
				CS$<>8__locals2.permissionModel = kingdomDecisionPermissionModel;
				bool flag2 = CS$<>8__locals1.permissionModel == null;
				if (flag2)
				{
					kingdom = null;
				}
				else
				{
					List<Kingdom> list = Kingdom.All.WhereQ(delegate(Kingdom x)
					{
						TextObject textObject;
						bool flag5;
						if (!x.IsEliminated && x != CS$<>8__locals1.consideringKingdom && CS$<>8__locals1.permissionModel.IsPeaceDecisionAllowedBetweenKingdoms(CS$<>8__locals1.consideringKingdom, x, out textObject) && CS$<>8__locals1.consideringKingdom.IsAtWarWith(x))
						{
							StanceLink stanceWith = x.GetStanceWith(CS$<>8__locals1.consideringKingdom);
							float? num2 = ((stanceWith != null) ? new float?(stanceWith.WarStartDate.ElapsedDaysUntilNow) : null);
							float minWarDays = TORConfig.MinWarDays;
							flag5 = ((num2.GetValueOrDefault() > minWarDays) & (num2 != null)) | CS$<>8__locals1.isEmergency;
						}
						else
						{
							flag5 = false;
						}
						return flag5;
					}).ToListQ<Kingdom>();
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						List<Tuple<Kingdom, float>> list2 = list.SelectQ((Kingdom x) => new Tuple<Kingdom, float>(x, x.GetAllianceTotalStrength())).ToListQ<Tuple<Kingdom, float>>();
						Dictionary<Kingdom, float> dictionary = new Dictionary<Kingdom, float>();
						foreach (Tuple<Kingdom, float> tuple in list2)
						{
							dictionary[tuple.Item1] = tuple.Item1.GetAllianceTotalStrength() / CS$<>8__locals1.consideringKingdom.GetAllianceTotalStrength();
						}
						float num = dictionary.Values.Max();
						bool flag4 = num > 1f;
						if (flag4)
						{
							return dictionary.MaxBy((KeyValuePair<Kingdom, float> x) => x.Value).Key;
						}
					}
					kingdom = null;
				}
			}
			return kingdom;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0001AC1C File Offset: 0x00018E1C
		public Kingdom GetAllianceDeclarationTargetCandidate(Kingdom consideringKingdom)
		{
			TORDiplomacyModel.<>c__DisplayClass63_0 CS$<>8__locals1 = new TORDiplomacyModel.<>c__DisplayClass63_0();
			CS$<>8__locals1.consideringKingdom = consideringKingdom;
			bool flag = CS$<>8__locals1.consideringKingdom == null;
			Kingdom kingdom;
			if (flag)
			{
				kingdom = null;
			}
			else
			{
				TORDiplomacyModel.<>c__DisplayClass63_0 CS$<>8__locals2 = CS$<>8__locals1;
				Campaign campaign = Campaign.Current;
				KingdomDecisionPermissionModel kingdomDecisionPermissionModel;
				if (campaign == null)
				{
					kingdomDecisionPermissionModel = null;
				}
				else
				{
					GameModels models = campaign.Models;
					kingdomDecisionPermissionModel = ((models != null) ? models.KingdomDecisionPermissionModel : null);
				}
				CS$<>8__locals2.permissionModel = kingdomDecisionPermissionModel;
				bool flag2 = CS$<>8__locals1.permissionModel == null;
				if (flag2)
				{
					kingdom = null;
				}
				else
				{
					List<Kingdom> list = Kingdom.All.WhereQ(delegate(Kingdom x)
					{
						TextObject textObject;
						return !x.IsEliminated && x != CS$<>8__locals1.consideringKingdom && !CS$<>8__locals1.consideringKingdom.IsAtWarWith(x) && !CS$<>8__locals1.consideringKingdom.IsAllyWith(x) && CS$<>8__locals1.permissionModel.IsStartAllianceDecisionAllowedBetweenKingdoms(CS$<>8__locals1.consideringKingdom, x, out textObject);
					}).ToListQ<Kingdom>();
					bool flag3 = list.Count > 0;
					if (flag3)
					{
						Dictionary<Kingdom, float> dictionary = new Dictionary<Kingdom, float>();
						foreach (Kingdom kingdom2 in list)
						{
							float num = 0f;
							float num2 = ReligionObjectHelper.CalculateReligionCompatibility(kingdom2.Leader.GetDominantReligion(), CS$<>8__locals1.consideringKingdom.Leader.GetDominantReligion());
							num += num2 * 100f;
							CultureObject culture = CS$<>8__locals1.consideringKingdom.Culture;
							string text = ((culture != null) ? culture.StringId : null);
							CultureObject culture2 = kingdom2.Culture;
							float num3 = ReligionObjectHelper.CalculateCultureCompatibility(text, (culture2 != null) ? culture2.StringId : null);
							num += num3 * 75f;
							float totalEnemyAllianceStrength = CS$<>8__locals1.consideringKingdom.GetTotalEnemyAllianceStrength();
							bool flag4 = totalEnemyAllianceStrength > CS$<>8__locals1.consideringKingdom.CurrentTotalStrength;
							if (flag4)
							{
								num += kingdom2.CurrentTotalStrength / CS$<>8__locals1.consideringKingdom.CurrentTotalStrength * 50f;
							}
							float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(CS$<>8__locals1.consideringKingdom, kingdom2);
							num -= kingdomDistance * 0.01f;
							float loreRivalryLevel = DiplomacyHelpers.GetLoreRivalryLevel(CS$<>8__locals1.consideringKingdom, kingdom2);
							num += loreRivalryLevel * -80f;
							float loreAffinityLevel = DiplomacyHelpers.GetLoreAffinityLevel(CS$<>8__locals1.consideringKingdom, kingdom2);
							num += loreAffinityLevel * 60f;
							dictionary[kingdom2] = num;
						}
						bool flag5 = dictionary.Any<KeyValuePair<Kingdom, float>>();
						if (flag5)
						{
							KeyValuePair<Kingdom, float> keyValuePair = dictionary.MaxBy((KeyValuePair<Kingdom, float> x) => x.Value);
							bool flag6 = keyValuePair.Value > 50f;
							if (flag6)
							{
								return keyValuePair.Key;
							}
						}
					}
					kingdom = null;
				}
			}
			return kingdom;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0001AE80 File Offset: 0x00019080
		private float CalculateSettlementDistanceFactor(Settlement fromSettlement, Settlement toSettlement)
		{
			bool flag = fromSettlement == null || toSettlement == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = fromSettlement.Position.Distance(toSettlement.Position);
				float num3 = 1f / (1f + num2 / 100f);
				num = 0.2f + num3 * 0.8f;
			}
			return num;
		}

		// Token: 0x0400014C RID: 332
		private const float WarCultureCompatibilityWeight = 3000f;

		// Token: 0x0400014D RID: 333
		private const float DirectClaimWeight = 5000f;

		// Token: 0x0400014E RID: 334
		private const float CulturalClaimWeight = 2500f;

		// Token: 0x0400014F RID: 335
		private const float PantheonClaimWeight = 1000f;

		// Token: 0x04000150 RID: 336
		private const float KarakReclamationWeight = 15000f;

		// Token: 0x04000151 RID: 337
		private const float AntiChaosWeight = 12000f;

		// Token: 0x04000152 RID: 338
		private const float LoreRivalryWarWeight = 5000f;

		// Token: 0x04000153 RID: 339
		private const float LoreAffinityWarPenalty = -3000f;

		// Token: 0x04000154 RID: 340
		private const float TerritorialDistanceScaling = 100f;

		// Token: 0x04000155 RID: 341
		private const float TerritorialMinDistanceFactor = 0.2f;

		// Token: 0x04000156 RID: 342
		private const float AllianceReligionCompatibilityWeight = 100f;

		// Token: 0x04000157 RID: 343
		private const float AllianceCultureCompatibilityWeight = 75f;

		// Token: 0x04000158 RID: 344
		private const float AllianceStrengthWeight = 50f;

		// Token: 0x04000159 RID: 345
		private const float AllianceDistancePenaltyFactor = 0.01f;

		// Token: 0x0400015A RID: 346
		private const float AllianceMinimumScoreThreshold = 50f;

		// Token: 0x0400015B RID: 347
		private const float AllianceLoreRivalryPenalty = -80f;

		// Token: 0x0400015C RID: 348
		private const float AllianceLoreAffinityBonus = 60f;

		// Token: 0x0400015D RID: 349
		private const float PeaceLosingWarWeight = 50f;

		// Token: 0x0400015E RID: 350
		private const float PeaceLosingWarThreshold = 0.7f;

		// Token: 0x0400015F RID: 351
		private const float PeaceWarDurationWeight = 0.5f;

		// Token: 0x04000160 RID: 352
		private const float PeaceWarDurationThreshold = 30f;

		// Token: 0x04000161 RID: 353
		private const float PeaceRelationWeight = 0.3f;

		// Token: 0x04000162 RID: 354
		private const float PeaceRelationDurationScale = 0.01f;

		// Token: 0x04000163 RID: 355
		private const float PeaceCompatibilityWeight = 20f;

		// Token: 0x04000164 RID: 356
		private const float PeaceCompatibilityDurationScale = 0.3f;

		// Token: 0x04000165 RID: 357
		private const float PeaceTerritorialSatisfactionWeight = 40f;

		// Token: 0x04000166 RID: 358
		private const float PeaceOverWarLimitWeight = 80f;

		// Token: 0x04000167 RID: 359
		private const float PeaceExternalThreatWeight = 60f;

		// Token: 0x04000168 RID: 360
		private const float PeaceExternalThreatThreshold = 1.5f;

		// Token: 0x04000169 RID: 361
		private const float PeaceAllianceWarPenalty = -60f;

		// Token: 0x0400016A RID: 362
		private const float PeaceLoreRivalryPenalty = -50f;

		// Token: 0x0400016B RID: 363
		private const float PeaceLoreAffinityBonus = 40f;

		// Token: 0x0400016C RID: 364
		private const float PeaceScoreThresholdBaseline = 80f;

		// Token: 0x0400016D RID: 365
		private static readonly Dictionary<string, float> ResourceValues = new Dictionary<string, float>
		{
			{ "iron_mine", 1500f },
			{ "silver_mine", 1500f },
			{ "salt_mine", 800f },
			{ "europe_horse_ranch", 600f },
			{ "steppe_horse_ranch", 600f },
			{ "desert_horse_ranch", 600f },
			{ "battanian_horse_ranch", 600f },
			{ "sturgian_horse_ranch", 600f },
			{ "vlandian_horse_ranch", 600f },
			{ "lumberjack", 400f },
			{ "clay_mine", 300f },
			{ "flax_plant", 300f },
			{ "silk_plant", 500f },
			{ "trapper", 400f },
			{ "vineyard", 300f },
			{ "wheat_farm", 200f },
			{ "fisherman", 200f },
			{ "cattle_farm", 200f },
			{ "sheep_farm", 200f },
			{ "swine_farm", 200f },
			{ "date_farm", 150f },
			{ "olive_trees", 150f }
		};
	}
}
