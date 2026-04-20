using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x0200008A RID: 138
	public class TORPartyHealingModel : DefaultPartyHealingModel
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0001E130 File Offset: 0x0001C330
		public override float GetSurvivalChance(PartyBase party, CharacterObject character, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null)
		{
			bool flag = character.IsHero || character.HasAttribute("Survivor");
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				float num2 = TORPartyHealingModel.CalculateRegularSurvivalChance_TweakedVanilla(party, character, damageType, canDamageKillEvenIfBlunt, enemyParty);
				bool flag2 = ((party != null) ? party.LeaderHero : null) != null && party.LeaderHero.GetPerkValue(TORPerks.Faith.Revival);
				if (flag2)
				{
					float primaryBonus = TORPerks.Faith.Revival.PrimaryBonus;
					num2 += (1f - num2) * primaryBonus;
				}
				bool flag3 = ((party != null) ? party.MobileParty : null) != null;
				if (flag3)
				{
					MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(party.MobileParty.StringId);
					List<string> list;
					bool flag4 = partyInfoFor != null && partyInfoFor.TroopAttributes.TryGetValue(character.StringId, out list);
					if (flag4)
					{
						bool flag5 = list.Contains("ShallyaSeal3");
						if (flag5)
						{
							num2 = MathF.Min(1f, num2 + 0.2f);
						}
					}
				}
				bool flag6 = !character.IsUndead();
				if (flag6)
				{
					num = num2;
				}
				else
				{
					bool flag7 = character.Tier < 4;
					if (flag7)
					{
						num = 0f;
					}
					else
					{
						bool flag8 = party != null && party.LeaderHero != null && party.LeaderHero == Hero.MainHero && party.LeaderHero.HasAnyCareer();
						if (flag8)
						{
							List<string> allCareerChoices = party.LeaderHero.GetAllCareerChoices();
							bool flag9 = allCareerChoices.Contains("MasterOfDeadPassive4");
							if (flag9)
							{
								CareerChoiceObject choice = TORCareerChoices.GetChoice("MasterOfDeadPassive4");
								bool flag10 = choice != null;
								if (flag10)
								{
									return num2 + choice.GetPassiveValue();
								}
							}
							bool flag11 = allCareerChoices.Contains("CodexMortificaPassive4");
							if (flag11)
							{
								CareerChoiceObject choice2 = TORCareerChoices.GetChoice("CodexMortificaPassive4");
								bool flag12 = choice2 != null;
								if (flag12)
								{
									return num2 + choice2.GetPassiveValue();
								}
							}
							bool flag13 = allCareerChoices.Contains("WellspringOfDharPassive2");
							if (flag13)
							{
								CareerChoiceObject choice3 = TORCareerChoices.GetChoice("WellspringOfDharPassive2");
								bool flag14 = choice3 != null;
								if (flag14)
								{
									return num2 + choice3.GetPassiveValue();
								}
							}
						}
						num = 0f;
					}
				}
			}
			return num;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001E348 File Offset: 0x0001C548
		private static float CalculateRegularSurvivalChance_TweakedVanilla(PartyBase party, CharacterObject character, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty)
		{
			bool flag = damageType == DamageTypes.Blunt && !canDamageKillEvenIfBlunt;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				MobileParty mobileParty = ((party != null) ? party.MobileParty : null);
				bool flag2 = mobileParty == null;
				if (flag2)
				{
					num = 0f;
				}
				else
				{
					ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
					TORPartyHealingModel.AddScaledSurgeonSurvivalBonus(mobileParty, ref explainedNumber);
					bool flag3 = ((enemyParty != null) ? enemyParty.MobileParty : null) != null && enemyParty.MobileParty.HasPerk(DefaultPerks.Medicine.DoctorsOath, false);
					if (flag3)
					{
						TORPartyHealingModel.AddScaledSurgeonSurvivalBonus(enemyParty.MobileParty, ref explainedNumber);
						SkillLevelingManager.OnSurgeryApplied(enemyParty.MobileParty, false, character.Tier);
					}
					explainedNumber.Add((float)character.Level * 0.01f, null, null);
					bool flag4 = party.MapEvent != null && character.Tier < 3;
					if (flag4)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Medicine.PhysicianOfPeople, mobileParty, false, ref explainedNumber, mobileParty.IsCurrentlyAtSea);
					}
					float num2 = 1f / explainedNumber.ResultNumber;
					num = 1f - MBMath.ClampFloat(num2, 0f, 1f);
				}
			}
			return num;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001E470 File Offset: 0x0001C670
		private static void AddScaledSurgeonSurvivalBonus(MobileParty mobileParty, ref ExplainedNumber survivalChanceDenominator)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
			SkillHelper.AddSkillBonusForParty(DefaultSkillEffects.SurgeonSurvivalBonus, mobileParty, ref explainedNumber);
			survivalChanceDenominator.Add(explainedNumber.ResultNumber * 0.5f, null, null);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001E4B0 File Offset: 0x0001C6B0
		public override ExplainedNumber GetDailyHealingForRegulars(PartyBase party, bool isPrisoners, bool includeDescriptions = false)
		{
			bool flag = ((party != null) ? party.MobileParty : null) == null || !party.MobileParty.IsLordParty;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = base.GetDailyHealingForRegulars(party, isPrisoners, includeDescriptions);
			}
			else
			{
				MobileParty mobileParty = party.MobileParty;
				bool flag2 = mobileParty.IsAffectedByCurse() && mobileParty.CurrentSettlement == null && mobileParty.BesiegedSettlement == null;
				if (flag2)
				{
					explainedNumber = new ExplainedNumber(0f, true, GameTexts.FindText("tor_customSettlement_generic_inCursedRegion", null));
				}
				else
				{
					ExplainedNumber dailyHealingForRegulars = base.GetDailyHealingForRegulars(party, isPrisoners, includeDescriptions);
					bool flag3 = mobileParty != MobileParty.MainParty;
					if (flag3)
					{
						explainedNumber = dailyHealingForRegulars;
					}
					else
					{
						bool flag4 = mobileParty.HasBlessing("cult_of_sigmar");
						if (flag4)
						{
							dailyHealingForRegulars.AddFactor(0.2f, GameTexts.FindText("tor_religion_blessing_name", "cult_of_sigmar"));
						}
						this.AddCareerPassivesForTroopRegeneration(mobileParty, ref dailyHealingForRegulars);
						bool flag5 = Hero.MainHero.HasAttribute("WEWardancerSymbol");
						if (flag5)
						{
							dailyHealingForRegulars.AddFactor(-0.25f, ForestHarmonyHelper.TreeSymbolText("WEWardancerSymbol"));
						}
						explainedNumber = dailyHealingForRegulars;
					}
				}
			}
			return explainedNumber;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001E5C4 File Offset: 0x0001C7C4
		public override ExplainedNumber GetDailyHealingHpForHeroes(PartyBase party, bool isPrisoners, bool includeDescriptions = false)
		{
			bool flag = ((party != null) ? party.MobileParty : null) == null || !party.MobileParty.IsLordParty;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = base.GetDailyHealingHpForHeroes(party, isPrisoners, includeDescriptions);
			}
			else
			{
				bool flag2 = party.MobileParty.IsAffectedByCurse();
				if (flag2)
				{
					explainedNumber = new ExplainedNumber(0f, true, GameTexts.FindText("tor_customSettlement_generic_inCursedRegion", null));
				}
				else
				{
					ExplainedNumber dailyHealingHpForHeroes = base.GetDailyHealingHpForHeroes(party, isPrisoners, includeDescriptions);
					bool flag3 = party.MobileParty != MobileParty.MainParty && party.LeaderHero != null && party.LeaderHero.IsVampire();
					if (flag3)
					{
						dailyHealingHpForHeroes.AddFactor(0.2f, null);
					}
					bool flag4 = !party.MobileParty.IsMainParty;
					if (flag4)
					{
						explainedNumber = dailyHealingHpForHeroes;
					}
					else
					{
						bool flag5 = party.MobileParty.HasBlessing("cult_of_shallya");
						if (flag5)
						{
							dailyHealingHpForHeroes.AddFactor(0.2f, GameTexts.FindText("tor_religion_blessing_name", "cult_of_shallya"));
						}
						this.AddCareerPassivesForHeroRegeneration(party.MobileParty, ref dailyHealingHpForHeroes);
						Hero leaderHero = party.LeaderHero;
						string text;
						if (leaderHero == null)
						{
							text = null;
						}
						else
						{
							CultureObject culture = leaderHero.Culture;
							text = ((culture != null) ? culture.StringId : null);
						}
						bool flag6 = text == "battania";
						if (flag6)
						{
							bool flag7 = !Hero.MainHero.HasAttribute("WEWandererSymbol");
							if (flag7)
							{
								switch (Hero.MainHero.GetForestHarmonyLevel())
								{
								case ForestHarmonyLevel.Unbound:
									dailyHealingHpForHeroes.AddFactor(ForestHarmonyHelper.HealthRegDebuffUnBound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Unbound.ToString()));
									break;
								case ForestHarmonyLevel.Bound:
									dailyHealingHpForHeroes.AddFactor(ForestHarmonyHelper.HealthRegDebuffBound, GameTexts.FindText("tor_forest_harmony_level", ForestHarmonyLevel.Bound.ToString()));
									break;
								}
							}
							bool flag8 = Hero.MainHero.HasAttribute("WEWardancerSymbol");
							if (flag8)
							{
								dailyHealingHpForHeroes.AddFactor(0.25f, ForestHarmonyHelper.TreeSymbolText("WEWardancerSymbol"));
							}
						}
						explainedNumber = dailyHealingHpForHeroes;
					}
				}
			}
			return explainedNumber;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001E7D0 File Offset: 0x0001C9D0
		private void AddCareerPassivesForTroopRegeneration(MobileParty party, ref ExplainedNumber explainedNumber)
		{
			bool flag = party.LeaderHero.HasAnyCareer();
			if (flag)
			{
				CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref explainedNumber, PassiveEffectType.TroopRegeneration, false, null);
				bool flag2 = Hero.MainHero.HasCareer(TORCareers.KnightOldWorld);
				if (flag2)
				{
					ReligionObject religionObject = ReligionObject.All.FirstOrDefaultQ((ReligionObject x) => x.StringId == "cult_of_shallya");
					bool flag3 = Hero.MainHero.GetDevotionLevelForReligion(religionObject) >= DevotionLevel.Fanatic;
					if (flag3)
					{
						MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(party.StringId);
						bool flag4 = partyInfoFor == null;
						if (flag4)
						{
							return;
						}
						Dictionary<string, List<string>> troopAttributes = partyInfoFor.TroopAttributes;
						float num = 0f;
						foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
						{
							List<string> list;
							bool flag5 = troopAttributes.TryGetValue(troopRosterElement.Character.StringId, out list);
							if (flag5)
							{
								bool flag6 = list.Contains("ShallyaSeal1");
								if (flag6)
								{
									num += 0.05f * (float)troopRosterElement.Number;
								}
							}
						}
						explainedNumber.Add(num, TORTextHelper.GetTextObject("tor_healing_shallya_seal_text", "Shallya Seal", false), null);
					}
				}
				bool flag7 = Hero.MainHero.HasCareerChoice("ForHearthAndHomePassive3");
				if (flag7)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("ForHearthAndHomePassive3");
					bool flag8 = choice != null;
					if (flag8)
					{
						float num2 = 0f;
						foreach (TroopRosterElement troopRosterElement2 in party.MemberRoster.GetTroopRoster())
						{
							bool flag9 = troopRosterElement2.Character.HasUnitRune();
							if (flag9)
							{
								num2 += choice.GetPassiveValue() * (float)troopRosterElement2.Number;
							}
						}
						bool flag10 = num2 > 0f;
						if (flag10)
						{
							explainedNumber.Add(num2, TORTextHelper.GetTextObject("tor_healing_rune_text", "Runic Protection", false), null);
						}
					}
				}
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0001EA10 File Offset: 0x0001CC10
		private void AddCareerPassivesForHeroRegeneration(MobileParty party, ref ExplainedNumber explainedNumber)
		{
			bool flag = party.LeaderHero.HasAnyCareer();
			if (flag)
			{
				CareerHelper.ApplyBasicCareerPassives(party.LeaderHero, ref explainedNumber, PassiveEffectType.HealthRegeneration, false, null);
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001EA40 File Offset: 0x0001CC40
		public override int GetHeroesEffectedHealingAmount(Hero hero, float healingRate)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)base.GetHeroesEffectedHealingAmount(hero, healingRate), false, null);
			bool flag = hero.PartyBelongedTo == MobileParty.MainParty;
			if (flag)
			{
				float aggregatedStatEffectFromEquipment = hero.GetAggregatedStatEffectFromEquipment(ItemTraitStatType.HealthRegen);
				bool flag2 = aggregatedStatEffectFromEquipment > 0f;
				if (flag2)
				{
					explainedNumber.AddFactor(aggregatedStatEffectFromEquipment, GameTexts.FindText("tor_generic_enchantedEquipment", null));
				}
			}
			float resultNumber = explainedNumber.ResultNumber;
			bool flag3 = resultNumber - (float)((int)resultNumber) > MBRandom.RandomFloat;
			int num;
			if (flag3)
			{
				num = (int)resultNumber + 1;
			}
			else
			{
				num = (int)resultNumber;
			}
			return num;
		}

		// Token: 0x040001B4 RID: 436
		private const float SURVIVAL_CHANCE_PER_CHARACTER_LEVEL = 0.01f;

		// Token: 0x040001B5 RID: 437
		private const float SURGEON_SURVIVAL_BONUS_MULTIPLIER = 0.5f;
	}
}
