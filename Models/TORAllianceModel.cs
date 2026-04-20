using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x0200007E RID: 126
	public class TORAllianceModel : DefaultAllianceModel
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0001B075 File Offset: 0x00019275
		private static TextObject _loreText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_lore", "Faction disposition", false);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0001B087 File Offset: 0x00019287
		private static TextObject _distanceText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_distance", "Geographic distance", false);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001B099 File Offset: 0x00019299
		private static TextObject _reliabilityText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_reliability", "Partner reliability", false);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0001B0AB File Offset: 0x000192AB
		private static TextObject _powerText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_power", "Military strength", false);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0001B0BD File Offset: 0x000192BD
		private static TextObject _positioningText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_position", "Strategic positioning", false);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0001B0CF File Offset: 0x000192CF
		private static TextObject _commonEnemiesText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_common_enemy", "Common enemies", false);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0001B0E1 File Offset: 0x000192E1
		private static TextObject _entanglementText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_entangle", "Entanglement risk", false);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0001B0F3 File Offset: 0x000192F3
		private static TextObject _protectiveText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_protect", "Protective instinct", false);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0001B105 File Offset: 0x00019305
		private static TextObject _honorText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_honor", "Alliance commitment", false);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0001B117 File Offset: 0x00019317
		private static TextObject _allianceNetworkText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_network", "Alliance network", false);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001B129 File Offset: 0x00019329
		private static TextObject _relationText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_relation", "Personal relations", false);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0001B13B File Offset: 0x0001933B
		private static TextObject _chaosCannotAllyText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_chaos", "The forces of Chaos do not form alliances.", false);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0001B14D File Offset: 0x0001934D
		private static TextObject _greenskinCannotAllyText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_greenskin", "Greenskins do not understand alliances.", false);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0001B15F File Offset: 0x0001935F
		private static TextObject _allianceLimitText
		{
			get
			{
				return TORTextHelper.GetTextObject("tor_alliance_limit", "Alliance limit reached", false);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0001B171 File Offset: 0x00019371
		public override int MaxNumberOfAlliances
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001B174 File Offset: 0x00019374
		public override ExplainedNumber GetScoreOfStartingAlliance(Kingdom proposingKingdom, Kingdom targetKingdom, IFaction evaluatingFaction, out TextObject explanationText, bool includeDescription = false)
		{
			ExplainedNumber scoreOfStartingAlliance = base.GetScoreOfStartingAlliance(proposingKingdom, targetKingdom, evaluatingFaction, out explanationText, includeDescription);
			bool flag = !this.CanFormAlliance(proposingKingdom, targetKingdom);
			ExplainedNumber explainedNumber;
			if (flag)
			{
				scoreOfStartingAlliance.Add(-10000f, TORAllianceModel._loreText, null);
				explainedNumber = scoreOfStartingAlliance;
			}
			else
			{
				bool flag2 = proposingKingdom.GetAllianceCount() >= this.MaxNumberOfAlliances || targetKingdom.GetAllianceCount() >= this.MaxNumberOfAlliances;
				if (flag2)
				{
					scoreOfStartingAlliance.Add(-10000f, TORAllianceModel._allianceLimitText, null);
					explainedNumber = scoreOfStartingAlliance;
				}
				else
				{
					bool flag3 = !DiplomacyHelpers.IsWithinAllianceDistance(proposingKingdom, targetKingdom);
					if (flag3)
					{
						scoreOfStartingAlliance.Add(-500f, TORAllianceModel._distanceText, null);
						explainedNumber = scoreOfStartingAlliance;
					}
					else
					{
						Hero evaluatingLeader = this.GetEvaluatingLeader(evaluatingFaction);
						float traitModifier = DiplomacyHelpers.GetTraitModifier(evaluatingLeader, DefaultTraits.Honor);
						float traitModifier2 = DiplomacyHelpers.GetTraitModifier(evaluatingLeader, DefaultTraits.Calculating);
						float traitModifier3 = DiplomacyHelpers.GetTraitModifier(evaluatingLeader, DefaultTraits.Mercy);
						float traitModifier4 = DiplomacyHelpers.GetTraitModifier(evaluatingLeader, DefaultTraits.Generosity);
						float traitModifier5 = DiplomacyHelpers.GetTraitModifier(evaluatingLeader, DefaultTraits.Valor);
						float inverseTraitModifier = DiplomacyHelpers.GetInverseTraitModifier(evaluatingLeader, DefaultTraits.Valor);
						float inverseTraitModifier2 = DiplomacyHelpers.GetInverseTraitModifier(evaluatingLeader, DefaultTraits.Generosity);
						bool flag4 = this.IsCompatiblePartner(proposingKingdom, targetKingdom);
						float num = this.CalculateLoreConsiderations(proposingKingdom, targetKingdom);
						float num2 = this.CalculateDistanceScore(proposingKingdom, targetKingdom);
						float num3 = this.CalculateReliabilityScore(proposingKingdom, targetKingdom) * traitModifier;
						float num4 = this.CalculatePowerScore(proposingKingdom, targetKingdom) * traitModifier2 * inverseTraitModifier2;
						float num5 = this.CalculateStrategicPositioningScore(proposingKingdom, targetKingdom) * traitModifier2;
						float num6 = this.CalculateCommonEnemiesScore(proposingKingdom, targetKingdom, flag4, traitModifier2);
						float num7 = this.CalculateEntanglementRiskScore(proposingKingdom, targetKingdom) * traitModifier2 * inverseTraitModifier;
						float num8 = this.CalculateAllianceNetworkScore(proposingKingdom, targetKingdom) * traitModifier2;
						float num9 = DiplomacyHelpers.CalculateKingdomToKingdomRelation(proposingKingdom, targetKingdom);
						float num10 = num9 * 0.3f * traitModifier3;
						float num11 = 0f;
						bool flag5 = traitModifier3 > 1f && traitModifier4 > 1f;
						if (flag5)
						{
							float num12 = traitModifier3 - 1f;
							float num13 = traitModifier4 - 1f;
							num11 = this.CalculateProtectiveAllianceScore(proposingKingdom, targetKingdom) * (1f + num12 + num13);
						}
						float num14 = (traitModifier - 1f) * 15f;
						bool flag6 = num != 0f;
						if (flag6)
						{
							scoreOfStartingAlliance.Add(num, TORAllianceModel._loreText, null);
						}
						bool flag7 = num2 != 0f;
						if (flag7)
						{
							scoreOfStartingAlliance.Add(num2, TORAllianceModel._distanceText, null);
						}
						bool flag8 = num3 != 0f;
						if (flag8)
						{
							scoreOfStartingAlliance.Add(num3, TORAllianceModel._reliabilityText, null);
						}
						bool flag9 = num4 != 0f;
						if (flag9)
						{
							scoreOfStartingAlliance.Add(num4, TORAllianceModel._powerText, null);
						}
						bool flag10 = num5 != 0f;
						if (flag10)
						{
							scoreOfStartingAlliance.Add(num5, TORAllianceModel._positioningText, null);
						}
						bool flag11 = num6 != 0f;
						if (flag11)
						{
							scoreOfStartingAlliance.Add(num6, TORAllianceModel._commonEnemiesText, null);
						}
						bool flag12 = num7 != 0f;
						if (flag12)
						{
							scoreOfStartingAlliance.Add(num7, TORAllianceModel._entanglementText, null);
						}
						bool flag13 = num8 != 0f;
						if (flag13)
						{
							scoreOfStartingAlliance.Add(num8, TORAllianceModel._allianceNetworkText, null);
						}
						bool flag14 = num10 != 0f;
						if (flag14)
						{
							scoreOfStartingAlliance.Add(num10, TORAllianceModel._relationText, null);
						}
						bool flag15 = num11 != 0f;
						if (flag15)
						{
							scoreOfStartingAlliance.Add(num11, TORAllianceModel._protectiveText, null);
						}
						bool flag16 = num14 != 0f;
						if (flag16)
						{
							scoreOfStartingAlliance.Add(num14, TORAllianceModel._honorText, null);
						}
						explainedNumber = scoreOfStartingAlliance;
					}
				}
			}
			return explainedNumber;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001B4EC File Offset: 0x000196EC
		private Hero GetEvaluatingLeader(IFaction evaluatingFaction)
		{
			Clan clan = evaluatingFaction as Clan;
			bool flag = clan != null;
			Hero hero;
			if (flag)
			{
				hero = clan.Leader;
			}
			else
			{
				Kingdom kingdom = evaluatingFaction as Kingdom;
				bool flag2 = kingdom != null;
				if (flag2)
				{
					hero = kingdom.Leader;
				}
				else
				{
					hero = null;
				}
			}
			return hero;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001B534 File Offset: 0x00019734
		private bool IsCompatiblePartner(Kingdom kingdom1, Kingdom kingdom2)
		{
			bool flag = DiplomacyHelpers.AreSameReligion(kingdom1, kingdom2);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = DiplomacyHelpers.AreSameCulture(kingdom1, kingdom2);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(kingdom1);
					Pantheon kingdomPantheon2 = DiplomacyHelpers.GetKingdomPantheon(kingdom2);
					bool flag4 = kingdomPantheon == kingdomPantheon2;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = this.IsOrderPantheon(kingdomPantheon) && this.IsOrderPantheon(kingdomPantheon2);
						flag2 = flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001B5A0 File Offset: 0x000197A0
		private bool IsOrderPantheon(Pantheon pantheon)
		{
			return pantheon == Pantheon.Human || pantheon == Pantheon.Dwarven || pantheon == Pantheon.Elven;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001B5C0 File Offset: 0x000197C0
		private float CalculateLoreConsiderations(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			CultureObject culture = proposingKingdom.Culture;
			bool flag = ((culture != null) ? culture.StringId : null) == "eonir";
			if (flag)
			{
				num += 15f;
			}
			CultureObject culture2 = proposingKingdom.Culture;
			string text = ((culture2 != null) ? culture2.StringId : null);
			CultureObject culture3 = targetKingdom.Culture;
			string text2 = ((culture3 != null) ? culture3.StringId : null);
			bool flag2 = (text == "sturgia" && text2 == "battania") || (text == "battania" && text2 == "sturgia");
			if (flag2)
			{
				num += -60f;
			}
			return num;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001B674 File Offset: 0x00019874
		private float CalculateDistanceScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(proposingKingdom, targetKingdom);
			bool flag = kingdomDistance <= 150f;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = (150f - kingdomDistance) * 1.5f;
			}
			return num;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001B6B4 File Offset: 0x000198B4
		private float CalculateReliabilityScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			bool flag = DiplomacyHelpers.AreSameReligion(proposingKingdom, targetKingdom);
			float num;
			if (flag)
			{
				num = 30f;
			}
			else
			{
				bool flag2 = DiplomacyHelpers.AreReligionsHostile(proposingKingdom, targetKingdom);
				if (flag2)
				{
					num = -50f;
				}
				else
				{
					float num2 = 0f;
					bool flag3 = DiplomacyHelpers.AreSameCulture(proposingKingdom, targetKingdom);
					if (flag3)
					{
						num2 += 20f;
					}
					float religionCompatibility = DiplomacyHelpers.GetReligionCompatibility(proposingKingdom, targetKingdom);
					float cultureCompatibility = DiplomacyHelpers.GetCultureCompatibility(proposingKingdom, targetKingdom);
					num2 += religionCompatibility * 20f;
					num2 += cultureCompatibility * 15f;
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001B734 File Offset: 0x00019934
		private float CalculatePowerScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = Math.Max(proposingKingdom.GetAllianceTotalStrength(), 1f);
			float allianceTotalStrength = targetKingdom.GetAllianceTotalStrength();
			float num2 = allianceTotalStrength / num;
			bool flag = num2 < 0.3f;
			float num3;
			if (flag)
			{
				num3 = -20f;
			}
			else
			{
				float num4 = (num2 - 0.3f) * 20f;
				num3 = MBMath.ClampFloat(num4, -20f, 30f);
			}
			return num3;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001B79C File Offset: 0x0001999C
		private float CalculateStrategicPositioningScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			foreach (Kingdom kingdom in proposingKingdom.GetEnemyKingdoms())
			{
				float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(targetKingdom, kingdom);
				bool flag = kingdomDistance <= 300f;
				if (flag)
				{
					num += 25f;
					bool flag2 = kingdomDistance <= 150f;
					if (flag2)
					{
						num += 15f;
					}
				}
			}
			return num;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001B830 File Offset: 0x00019A30
		private float CalculateCommonEnemiesScore(Kingdom proposingKingdom, Kingdom targetKingdom, bool isCompatible, float calculatingModifier)
		{
			float num = 0f;
			foreach (Kingdom kingdom in proposingKingdom.GetEnemyKingdoms())
			{
				bool flag = targetKingdom.IsAtWarWith(kingdom);
				if (flag)
				{
					num += 40f;
				}
			}
			Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(proposingKingdom);
			Pantheon kingdomPantheon2 = DiplomacyHelpers.GetKingdomPantheon(targetKingdom);
			bool flag2 = kingdomPantheon != Pantheon.Chaos && kingdomPantheon2 != Pantheon.Chaos;
			if (flag2)
			{
				bool flag3 = Kingdom.All.Any((Kingdom k) => !k.IsEliminated && DiplomacyHelpers.GetKingdomPantheon(k) == Pantheon.Chaos);
				bool flag4 = flag3;
				if (flag4)
				{
					num += 15f;
				}
			}
			bool flag5 = kingdomPantheon != Pantheon.Greenskin && kingdomPantheon2 != Pantheon.Greenskin;
			if (flag5)
			{
				bool flag6 = Kingdom.All.Any((Kingdom k) => !k.IsEliminated && DiplomacyHelpers.GetKingdomPantheon(k) == Pantheon.Greenskin);
				bool flag7 = flag6;
				if (flag7)
				{
					num += 15f;
				}
			}
			bool flag8 = !DiplomacyHelpers.AreReligionsHostile(proposingKingdom, targetKingdom);
			if (flag8)
			{
				Hero leader = proposingKingdom.Leader;
				ReligionObject religionObject = ((leader != null) ? leader.GetDominantReligion() : null);
				Hero leader2 = targetKingdom.Leader;
				ReligionObject religionObject2 = ((leader2 != null) ? leader2.GetDominantReligion() : null);
				bool flag9 = ((religionObject != null) ? religionObject.HostileReligions : null) != null && ((religionObject2 != null) ? religionObject2.HostileReligions : null) != null;
				if (flag9)
				{
					foreach (ReligionObject religionObject3 in religionObject.HostileReligions)
					{
						bool flag10 = religionObject2.HostileReligions.Contains(religionObject3);
						if (flag10)
						{
							num += 20f;
						}
					}
				}
			}
			float num2;
			if (isCompatible)
			{
				num2 = num;
			}
			else
			{
				float num3 = Math.Max(0f, calculatingModifier - 1f);
				num2 = num * num3 * 1.33f;
			}
			return num2;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001BA44 File Offset: 0x00019C44
		private float CalculateEntanglementRiskScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			int warCount = targetKingdom.GetWarCount();
			num += (float)warCount * -10f;
			float currentTotalStrength = proposingKingdom.CurrentTotalStrength;
			foreach (Kingdom kingdom in targetKingdom.GetEnemyKingdoms())
			{
				bool flag = proposingKingdom.IsAtWarWith(kingdom);
				if (!flag)
				{
					float currentTotalStrength2 = kingdom.CurrentTotalStrength;
					bool flag2 = currentTotalStrength2 > currentTotalStrength * 0.5f;
					if (flag2)
					{
						num += -15f;
					}
					num += -20f;
				}
			}
			return MBMath.ClampFloat(num, -60f, 0f);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001BB00 File Offset: 0x00019D00
		private float CalculateAllianceNetworkScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			foreach (Kingdom kingdom in targetKingdom.GetAlliedKingdoms())
			{
				bool flag = kingdom == proposingKingdom;
				if (!flag)
				{
					bool flag2 = DiplomacyHelpers.AreReligionsHostile(proposingKingdom, kingdom);
					if (flag2)
					{
						num += -40f;
					}
					else
					{
						bool flag3 = this.IsCompatiblePartner(proposingKingdom, kingdom);
						if (flag3)
						{
							num += 15f;
						}
						else
						{
							num += -20f;
						}
					}
				}
			}
			return MBMath.ClampFloat(num, -60f, 45f);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001BBB0 File Offset: 0x00019DB0
		private float CalculateProtectiveAllianceScore(Kingdom proposingKingdom, Kingdom targetKingdom)
		{
			float num = 0f;
			int warCount = targetKingdom.GetWarCount();
			bool flag = warCount > 0;
			if (flag)
			{
				num += (float)warCount * 25f;
			}
			float currentTotalStrength = targetKingdom.CurrentTotalStrength;
			float totalEnemyStrength = targetKingdom.GetTotalEnemyStrength();
			bool flag2 = totalEnemyStrength > currentTotalStrength;
			if (flag2)
			{
				float num2 = Math.Min(totalEnemyStrength / Math.Max(currentTotalStrength, 1f), 3f);
				num += num2 * 15f;
			}
			return MBMath.ClampFloat(num, 0f, 40f);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001BC38 File Offset: 0x00019E38
		public bool CanFormAlliance(Kingdom kingdom1, Kingdom kingdom2)
		{
			Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(kingdom1);
			Pantheon kingdomPantheon2 = DiplomacyHelpers.GetKingdomPantheon(kingdom2);
			bool flag = kingdomPantheon == Pantheon.Chaos || kingdomPantheon2 == Pantheon.Chaos;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = kingdomPantheon == Pantheon.Greenskin || kingdomPantheon2 == Pantheon.Greenskin;
				flag2 = !flag3;
			}
			return flag2;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001BC84 File Offset: 0x00019E84
		public float CalculateHonorAllianceSupport(Clan clan, Kingdom ourKingdom, Kingdom attackedAlly, Kingdom attacker)
		{
			bool flag = ((clan != null) ? clan.Leader : null) == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				Hero leader = clan.Leader;
				float num2 = 0f;
				float traitModifier = DiplomacyHelpers.GetTraitModifier(leader, DefaultTraits.Honor);
				float traitModifier2 = DiplomacyHelpers.GetTraitModifier(leader, DefaultTraits.Valor);
				float inverseTraitModifier = DiplomacyHelpers.GetInverseTraitModifier(leader, DefaultTraits.Valor);
				float traitModifier3 = DiplomacyHelpers.GetTraitModifier(leader, DefaultTraits.Mercy);
				float traitModifier4 = DiplomacyHelpers.GetTraitModifier(leader, DefaultTraits.Calculating);
				float inverseTraitModifier2 = DiplomacyHelpers.GetInverseTraitModifier(leader, DefaultTraits.Calculating);
				num2 += (traitModifier - 1f) * 30f / 0.375f;
				num2 += (traitModifier2 - 1f) * 20f / 0.375f;
				ReligionObject dominantReligion = leader.GetDominantReligion();
				Hero leader2 = attacker.Leader;
				ReligionObject religionObject = ((leader2 != null) ? leader2.GetDominantReligion() : null);
				Hero leader3 = attackedAlly.Leader;
				ReligionObject religionObject2 = ((leader3 != null) ? leader3.GetDominantReligion() : null);
				float num3 = 0f;
				bool flag2 = dominantReligion != null && religionObject != null;
				if (flag2)
				{
					List<ReligionObject> hostileReligions = dominantReligion.HostileReligions;
					bool flag3 = hostileReligions != null && hostileReligions.Contains(religionObject);
					if (flag3)
					{
						num3 += 50f;
					}
					else
					{
						float num4 = ReligionObjectHelper.CalculateReligionCompatibility(dominantReligion, religionObject);
						num3 -= num4 * 20f;
					}
				}
				bool flag4 = dominantReligion != null && religionObject2 != null;
				if (flag4)
				{
					float num5 = ReligionObjectHelper.CalculateReligionCompatibility(dominantReligion, religionObject2);
					num3 += num5 * 15f;
				}
				num2 += num3 * inverseTraitModifier2 * traitModifier3;
				float num6 = DiplomacyHelpers.CalculateClanToKingdomRelation(clan, attackedAlly);
				float num7 = num6 * 0.5f;
				bool flag5 = num6 > 80f;
				if (flag5)
				{
					num7 += 40f;
				}
				else
				{
					bool flag6 = num6 > 50f;
					if (flag6)
					{
						num7 += 20f;
					}
				}
				bool flag7 = num6 < -20f;
				if (flag7)
				{
					num7 += -15f;
				}
				num2 += num7 * traitModifier3 * inverseTraitModifier2;
				float num8 = DiplomacyHelpers.CalculateClanToKingdomRelation(clan, attacker);
				float num9 = -num8 * 0.4f;
				num2 += num9 * inverseTraitModifier2;
				float num10 = ourKingdom.CurrentTotalStrength + attackedAlly.CurrentTotalStrength;
				float currentTotalStrength = attacker.CurrentTotalStrength;
				float num11 = 0f;
				bool flag8 = currentTotalStrength > num10 * 3f;
				if (flag8)
				{
					num11 = -30f;
				}
				else
				{
					bool flag9 = num10 > currentTotalStrength * 2f;
					if (flag9)
					{
						num11 = 15f;
					}
				}
				num2 += num11 * traitModifier4 * inverseTraitModifier;
				CultureObject culture = ourKingdom.Culture;
				string text = ((culture != null) ? culture.StringId : null);
				CultureObject culture2 = attacker.Culture;
				float num12 = ReligionObjectHelper.CalculateCultureCompatibility(text, (culture2 != null) ? culture2.StringId : null);
				float num13 = -num12 * 25f;
				CultureObject culture3 = ourKingdom.Culture;
				string text2 = ((culture3 != null) ? culture3.StringId : null);
				CultureObject culture4 = attackedAlly.Culture;
				float num14 = ReligionObjectHelper.CalculateCultureCompatibility(text2, (culture4 != null) ? culture4.StringId : null);
				float num15 = num14 * 15f;
				num2 += (num13 + num15) * traitModifier * inverseTraitModifier2;
				num = num2;
			}
			return num;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001BF68 File Offset: 0x0001A168
		public bool CanKingdomConsiderAlliance(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Pantheon kingdomPantheon = DiplomacyHelpers.GetKingdomPantheon(kingdom);
				bool flag3 = kingdomPantheon == Pantheon.Chaos || kingdomPantheon == Pantheon.Greenskin;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = kingdom.AlliedKingdoms.Count >= this.MaxNumberOfAlliances;
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
		public List<Kingdom> GetPotentialAlliancePartners(Kingdom kingdom, int maxCandidates = 3)
		{
			bool flag = !this.CanKingdomConsiderAlliance(kingdom);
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
				List<Kingdom> list2 = (from k in candidateKingdoms
					where this.CanFormAlliance(kingdom, k)
					where !kingdom.IsAtWarWith(k)
					where !kingdom.IsAllyWith(k)
					where k.AlliedKingdoms.Count < this.MaxNumberOfAlliances
					select k).ToList<Kingdom>();
				bool flag3 = !list2.Any<Kingdom>();
				if (flag3)
				{
					list = new List<Kingdom>();
				}
				else
				{
					List<Kingdom> list3 = (from x in (from x in list2.Select(delegate(Kingdom k)
							{
								TextObject textObject;
								return new
								{
									Kingdom = k,
									Score = this.GetScoreOfStartingAlliance(kingdom, k, kingdom.RulingClan, out textObject, false).ResultNumber
								};
							})
							where x.Score > 50f
							orderby x.Score descending
							select x).TakeRandom(maxCandidates)
						select x.Kingdom).ToList<Kingdom>();
					list = list3;
				}
			}
			return list;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001C124 File Offset: 0x0001A324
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
						select k).ToList<Kingdom>();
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

		// Token: 0x0400016E RID: 366
		private const float CloseDistanceThreshold = 150f;

		// Token: 0x0400016F RID: 367
		private const float DistancePenaltyMultiplier = 1.5f;

		// Token: 0x04000170 RID: 368
		private const float SameReligionBonus = 30f;

		// Token: 0x04000171 RID: 369
		private const float SameCultureBonus = 20f;

		// Token: 0x04000172 RID: 370
		private const float HostileReligionPenalty = -50f;

		// Token: 0x04000173 RID: 371
		private const float ReligionCompatibilityWeight = 20f;

		// Token: 0x04000174 RID: 372
		private const float CultureCompatibilityWeight = 15f;

		// Token: 0x04000175 RID: 373
		private const float PowerRatioWeight = 20f;

		// Token: 0x04000176 RID: 374
		private const float MinimumUsefulStrengthRatio = 0.3f;

		// Token: 0x04000177 RID: 375
		private const float ProximityToEnemyWeight = 25f;

		// Token: 0x04000178 RID: 376
		private const float SharedBorderWithEnemyBonus = 15f;

		// Token: 0x04000179 RID: 377
		private const float SharedActiveWarWeight = 40f;

		// Token: 0x0400017A RID: 378
		private const float SharedHostileFactionWeight = 20f;

		// Token: 0x0400017B RID: 379
		private const float SharedThreatWeight = 15f;

		// Token: 0x0400017C RID: 380
		private const float EnemyCountPenaltyWeight = -10f;

		// Token: 0x0400017D RID: 381
		private const float StrongEnemyPenaltyWeight = -15f;

		// Token: 0x0400017E RID: 382
		private const float InheritedWarRiskWeight = -20f;

		// Token: 0x0400017F RID: 383
		private const float CompatibleAllyBonus = 15f;

		// Token: 0x04000180 RID: 384
		private const float IncompatibleAllyPenalty = -20f;

		// Token: 0x04000181 RID: 385
		private const float HostileAllyPenalty = -40f;

		// Token: 0x04000182 RID: 386
		private const float ProtectThreatenedWeight = 25f;

		// Token: 0x04000183 RID: 387
		private const float ProtectWeakerWeight = 15f;

		// Token: 0x04000184 RID: 388
		private const float EonirDiplomacyBonus = 15f;

		// Token: 0x04000185 RID: 389
		private const float DawiAsraiRivalryPenalty = -60f;

		// Token: 0x04000186 RID: 390
		private const float HonorTraitWeight = 15f;

		// Token: 0x04000187 RID: 391
		private const float KingdomRelationWeight = 0.3f;

		// Token: 0x04000188 RID: 392
		private const float HonorAllianceBaseHonorWeight = 30f;

		// Token: 0x04000189 RID: 393
		private const float HonorAllianceBaseValorWeight = 20f;

		// Token: 0x0400018A RID: 394
		private const float HonorAllianceHostileReligionBonus = 50f;

		// Token: 0x0400018B RID: 395
		private const float HonorAllianceAttackerReligionWeight = 20f;

		// Token: 0x0400018C RID: 396
		private const float HonorAllianceAllyReligionWeight = 15f;

		// Token: 0x0400018D RID: 397
		private const float HonorAllianceAttackerCultureWeight = 25f;

		// Token: 0x0400018E RID: 398
		private const float HonorAllianceAllyCultureWeight = 15f;

		// Token: 0x0400018F RID: 399
		private const float HonorAllianceRelationWeight = 0.5f;

		// Token: 0x04000190 RID: 400
		private const float HonorAllianceHighRelationBonus = 20f;

		// Token: 0x04000191 RID: 401
		private const float HonorAllianceVeryHighRelationBonus = 40f;

		// Token: 0x04000192 RID: 402
		private const float HonorAllianceLowRelationPenalty = -15f;

		// Token: 0x04000193 RID: 403
		private const float HonorAllianceStrengthHopelessPenalty = -30f;

		// Token: 0x04000194 RID: 404
		private const float HonorAllianceStrengthConfidentBonus = 15f;
	}
}
