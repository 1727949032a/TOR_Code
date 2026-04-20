using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Models
{
	// Token: 0x02000090 RID: 144
	public class TORPartyWageModel : DefaultPartyWageModel
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x0002029C File Offset: 0x0001E49C
		private int CalculateCharacterWageCache(CharacterObject character)
		{
			bool flag = !TORPartyWageModel._wageCache.ContainsKey(character);
			int num2;
			if (flag)
			{
				int num = 0;
				bool flag2 = !character.IsUndead() && !character.IsTreeSpirit();
				if (flag2)
				{
					num = TORPartyWageModel.GetWageForTier(character.Tier);
					bool flag3 = character.Culture.StringId == "vlandia" && character.IsKnightUnit();
					if (flag3)
					{
						num *= 2;
					}
					bool flag4 = character.Culture.StringId == "eonir" && character.IsEliteTroop();
					if (flag4)
					{
						num *= 2;
					}
				}
				TORPartyWageModel._wageCache[character] = num;
				num2 = num;
			}
			else
			{
				num2 = TORPartyWageModel._wageCache[character];
			}
			return num2;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00020364 File Offset: 0x0001E564
		public override int GetCharacterWage(CharacterObject character)
		{
			int num;
			bool flag = TORPartyWageModel._wageCache.TryGetValue(character, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				num2 = this.CalculateCharacterWageCache(character);
			}
			return num2;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00020394 File Offset: 0x0001E594
		private static int GetWageForTier(int tier)
		{
			int num;
			switch (tier)
			{
			case 0:
				num = 1;
				break;
			case 1:
				num = 2;
				break;
			case 2:
				num = 3;
				break;
			case 3:
				num = 5;
				break;
			case 4:
				num = 8;
				break;
			case 5:
				num = 12;
				break;
			case 6:
				num = 17;
				break;
			case 7:
				num = 23;
				break;
			case 8:
				num = 30;
				break;
			default:
				num = 40;
				break;
			}
			return num;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00020400 File Offset: 0x0001E600
		public override ExplainedNumber GetTotalWage(MobileParty mobileParty, TroopRoster troopRoster, bool includeDescriptions = false)
		{
			TORPartyWageModel.<>c__DisplayClass8_0 CS$<>8__locals1;
			CS$<>8__locals1.mobileParty = mobileParty;
			CS$<>8__locals1.includeDescriptions = includeDescriptions;
			CS$<>8__locals1.cacheEntry = null;
			CS$<>8__locals1.nowTimestamp = 0L;
			CS$<>8__locals1.leaderHeroStringId = null;
			CS$<>8__locals1.totalManCount = 0;
			bool flag = CS$<>8__locals1.mobileParty != null;
			if (flag)
			{
				CS$<>8__locals1.nowTimestamp = Stopwatch.GetTimestamp();
				Hero leaderHero = CS$<>8__locals1.mobileParty.LeaderHero;
				CS$<>8__locals1.leaderHeroStringId = ((leaderHero != null) ? leaderHero.StringId : null) ?? string.Empty;
				CS$<>8__locals1.totalManCount = troopRoster.TotalManCount;
				bool flag2 = TORPartyWageModel._totalWageCache.TryGetValue(CS$<>8__locals1.mobileParty, out CS$<>8__locals1.cacheEntry) && CS$<>8__locals1.cacheEntry.IncludeDescriptions == CS$<>8__locals1.includeDescriptions && CS$<>8__locals1.cacheEntry.TotalManCount == CS$<>8__locals1.totalManCount && CS$<>8__locals1.cacheEntry.LeaderHeroStringId == CS$<>8__locals1.leaderHeroStringId && CS$<>8__locals1.nowTimestamp - CS$<>8__locals1.cacheEntry.Timestamp <= TORPartyWageModel.TotalWageCacheTtlTicks;
				if (flag2)
				{
					return CS$<>8__locals1.cacheEntry.Value;
				}
				bool flag3 = CS$<>8__locals1.cacheEntry == null;
				if (flag3)
				{
					CS$<>8__locals1.cacheEntry = TORPartyWageModel._totalWageCache.GetValue(CS$<>8__locals1.mobileParty, (MobileParty _) => new TORPartyWageModel.TotalWageCacheEntry());
				}
			}
			CS$<>8__locals1.value = base.GetTotalWage(CS$<>8__locals1.mobileParty, troopRoster, CS$<>8__locals1.includeDescriptions);
			CS$<>8__locals1.value.LimitMin(0f);
			bool flag4 = CS$<>8__locals1.mobileParty == null;
			ExplainedNumber explainedNumber;
			if (flag4)
			{
				explainedNumber = CS$<>8__locals1.value;
			}
			else
			{
				bool flag5 = !CS$<>8__locals1.mobileParty.IsMainParty;
				if (flag5)
				{
					TORPartyWageModel.<GetTotalWage>g__StoreCacheIfPossible|8_1(ref CS$<>8__locals1);
					explainedNumber = CS$<>8__locals1.value;
				}
				else
				{
					Hero leaderHero2 = CS$<>8__locals1.mobileParty.LeaderHero;
					bool flag6 = leaderHero2 != Hero.MainHero;
					if (flag6)
					{
						TORPartyWageModel.<GetTotalWage>g__StoreCacheIfPossible|8_1(ref CS$<>8__locals1);
						explainedNumber = CS$<>8__locals1.value;
					}
					else
					{
						bool flag7 = leaderHero2.HasAnyCareer();
						CultureObject culture = leaderHero2.Culture;
						MobilePartyExtendedInfo mobilePartyExtendedInfo = ((flag7 && leaderHero2.HasCareer(TORCareers.KnightOldWorld)) ? ExtendedInfoManager.Instance.GetPartyInfoFor(CS$<>8__locals1.mobileParty.StringId) : null);
						for (int i = 0; i < CS$<>8__locals1.mobileParty.MemberRoster.Count; i++)
						{
							TroopRosterElement elementCopyAtIndex = CS$<>8__locals1.mobileParty.MemberRoster.GetElementCopyAtIndex(i);
							CharacterObject character = elementCopyAtIndex.Character;
							bool flag8 = character.IsHero && character.HeroObject == Hero.MainHero;
							if (!flag8)
							{
								float num = (float)(elementCopyAtIndex.Character.TroopWage * elementCopyAtIndex.Number);
								bool flag9 = flag7;
								if (flag9)
								{
									ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, CS$<>8__locals1.includeDescriptions, null);
									explainedNumber2 = this.AddCareerSpecificWagePerks(explainedNumber2, leaderHero2, elementCopyAtIndex);
									bool includeDescriptions2 = CS$<>8__locals1.includeDescriptions;
									if (includeDescriptions2)
									{
										foreach (ValueTuple<string, float> valueTuple in explainedNumber2.GetLines())
										{
											CS$<>8__locals1.value.Add(valueTuple.Item2, new TextObject(valueTuple.Item1, null), null);
										}
									}
									else
									{
										CS$<>8__locals1.value.Add(explainedNumber2.ResultNumber, null, null);
									}
									List<string> list;
									bool flag10 = mobilePartyExtendedInfo != null && mobilePartyExtendedInfo.TroopAttributes.TryGetValue(elementCopyAtIndex.Character.StringId, out list) && list != null;
									if (flag10)
									{
										for (int j = 0; j < list.Count; j++)
										{
											bool flag11 = list[j] == "SecularSeal2";
											if (flag11)
											{
												CS$<>8__locals1.value.Add(-0.25f * num, CS$<>8__locals1.includeDescriptions ? new TextObject("Secular Seal", null) : null, null);
											}
										}
									}
								}
								bool flag12 = culture.StringId == "sturgia";
								if (flag12)
								{
									bool flag13 = elementCopyAtIndex.Character.HasAttribute("DwarfGun");
									if (flag13)
									{
										bool flag14 = leaderHero2.HasAttribute("DwarfEngineersIII");
										if (flag14)
										{
											CS$<>8__locals1.value.Add(-0.25f * num, CS$<>8__locals1.includeDescriptions ? new TextObject("Engineers Guild", null) : null, null);
										}
										else
										{
											bool flag15 = leaderHero2.HasAttribute("DwarfEngineersII");
											if (flag15)
											{
												CS$<>8__locals1.value.Add(-0.15f * num, CS$<>8__locals1.includeDescriptions ? new TextObject("Engineers Guild", null) : null, null);
											}
										}
									}
								}
								bool flag16 = culture.StringId == "vlandia" && elementCopyAtIndex.Character.IsKnightUnit();
								if (flag16)
								{
									ChivalryLevel chivalryLevel = leaderHero2.GetChivalryLevel();
									float num2 = 0f;
									switch (chivalryLevel)
									{
									case ChivalryLevel.Unknightly:
										num2 = 0.75f;
										break;
									case ChivalryLevel.Uninspiring:
										num2 = 0.5f;
										break;
									case ChivalryLevel.Sincere:
										num2 = 0.25f;
										break;
									case ChivalryLevel.Noteworthy:
										num2 = 0.1f;
										break;
									case ChivalryLevel.Honourable:
										num2 = -0.1f;
										break;
									case ChivalryLevel.Chivalrous:
										num2 = -0.2f;
										break;
									}
									CS$<>8__locals1.value.Add(num * num2, CS$<>8__locals1.includeDescriptions ? ChivalryHelper.GetChivalryRankText(chivalryLevel) : null, null);
								}
								bool flag17 = culture.StringId == "battania";
								if (flag17)
								{
									bool flag18 = leaderHero2.HasAttribute("WEOrionSymbol");
									if (flag18)
									{
										bool flag19 = elementCopyAtIndex.Character.IsElf() && elementCopyAtIndex.Character.Culture.StringId == "battania";
										if (flag19)
										{
											CS$<>8__locals1.value.Add(-0.5f * num, ForestHarmonyHelper.TreeSymbolText("WEOrionSymbol"), null);
										}
									}
									bool flag20 = leaderHero2.HasAttribute("WEArielSymbol");
									if (flag20)
									{
										CS$<>8__locals1.value.Add(0.5f * num, ForestHarmonyHelper.TreeSymbolText("WEArielSymbol"), null);
									}
									bool flag21 = leaderHero2.HasAttribute("WEWandererSymbol");
									if (flag21)
									{
										CS$<>8__locals1.value.Add(0.5f * num, ForestHarmonyHelper.TreeSymbolText("WEWandererSymbol"), null);
									}
									bool flag22 = leaderHero2.HasAttribute("WETreekinSymbol") && !elementCopyAtIndex.Character.IsTreeSpirit();
									if (flag22)
									{
										CS$<>8__locals1.value.Add(0.25f * num, ForestHarmonyHelper.TreeSymbolText("WETreekinSymbol"), null);
									}
									bool flag23 = leaderHero2.HasAttribute("WEKithbandSymbol");
									if (flag23)
									{
										CS$<>8__locals1.value.Add(0.15f * num, ForestHarmonyHelper.TreeSymbolText("WEKithbandSymbol"), null);
									}
								}
							}
						}
						TORPartyWageModel.<GetTotalWage>g__StoreCacheIfPossible|8_1(ref CS$<>8__locals1);
						explainedNumber = CS$<>8__locals1.value;
					}
				}
			}
			return explainedNumber;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00020B18 File Offset: 0x0001ED18
		public override ExplainedNumber GetTroopRecruitmentCost(CharacterObject troop, Hero buyerHero, bool withoutItemCost = false)
		{
			ExplainedNumber troopRecruitmentCost = base.GetTroopRecruitmentCost(troop, buyerHero, withoutItemCost);
			bool flag = troop.Level <= 41;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = troopRecruitmentCost;
			}
			else
			{
				int num = 2500;
				bool flag2 = troop.Occupation == Occupation.Mercenary || troop.Occupation == Occupation.Gangster || troop.Occupation == Occupation.CaravanGuard;
				bool flag3 = flag2;
				if (flag3)
				{
					num = MathF.Round((float)num * 2f);
				}
				bool flag4 = buyerHero != null;
				if (flag4)
				{
					ExplainedNumber explainedNumber2 = new ExplainedNumber(1f, false, null);
					bool flag5 = troop.Tier >= 2 && buyerHero.GetPerkValue(DefaultPerks.Throwing.HeadHunter);
					if (flag5)
					{
						explainedNumber2.AddFactor(DefaultPerks.Throwing.HeadHunter.SecondaryBonus, null);
					}
					bool isInfantry = troop.IsInfantry;
					if (isInfantry)
					{
						bool perkValue = buyerHero.GetPerkValue(DefaultPerks.OneHanded.ChinkInTheArmor);
						if (perkValue)
						{
							explainedNumber2.AddFactor(DefaultPerks.OneHanded.ChinkInTheArmor.SecondaryBonus, null);
						}
						bool perkValue2 = buyerHero.GetPerkValue(DefaultPerks.TwoHanded.ShowOfStrength);
						if (perkValue2)
						{
							explainedNumber2.AddFactor(DefaultPerks.TwoHanded.ShowOfStrength.SecondaryBonus, null);
						}
						bool perkValue3 = buyerHero.GetPerkValue(DefaultPerks.Polearm.HardyFrontline);
						if (perkValue3)
						{
							explainedNumber2.AddFactor(DefaultPerks.Polearm.HardyFrontline.SecondaryBonus, null);
						}
						bool flag6 = buyerHero.Culture.HasFeat(DefaultCulturalFeats.KhuzaitRecruitUpgradeFeat);
						if (flag6)
						{
							explainedNumber2.AddFactor(DefaultCulturalFeats.KhuzaitRecruitUpgradeFeat.EffectBonus, GameTexts.FindText("str_culture", null));
						}
					}
					else
					{
						bool isRanged = troop.IsRanged;
						if (isRanged)
						{
							bool perkValue4 = buyerHero.GetPerkValue(DefaultPerks.Bow.RenownedArcher);
							if (perkValue4)
							{
								explainedNumber2.AddFactor(DefaultPerks.Bow.RenownedArcher.SecondaryBonus, null);
							}
							bool perkValue5 = buyerHero.GetPerkValue(DefaultPerks.Crossbow.Piercer);
							if (perkValue5)
							{
								explainedNumber2.AddFactor(DefaultPerks.Crossbow.Piercer.SecondaryBonus, null);
							}
						}
					}
					bool flag7 = troop.IsMounted && buyerHero.Culture.HasFeat(DefaultCulturalFeats.KhuzaitRecruitUpgradeFeat);
					if (flag7)
					{
						explainedNumber2.AddFactor(DefaultCulturalFeats.KhuzaitRecruitUpgradeFeat.EffectBonus, GameTexts.FindText("str_culture", null));
					}
					bool flag8 = buyerHero.IsPartyLeader && buyerHero.GetPerkValue(DefaultPerks.Steward.Frugal);
					if (flag8)
					{
						explainedNumber2.AddFactor(DefaultPerks.Steward.Frugal.SecondaryBonus, null);
					}
					bool flag9 = flag2;
					if (flag9)
					{
						bool perkValue6 = buyerHero.GetPerkValue(DefaultPerks.Trade.SwordForBarter);
						if (perkValue6)
						{
							explainedNumber2.AddFactor(DefaultPerks.Trade.SwordForBarter.PrimaryBonus, null);
						}
						bool perkValue7 = buyerHero.GetPerkValue(DefaultPerks.Charm.SlickNegotiator);
						if (perkValue7)
						{
							explainedNumber2.AddFactor(DefaultPerks.Charm.SlickNegotiator.PrimaryBonus, null);
						}
					}
					num = MathF.Max(1, MathF.Round((float)num * explainedNumber2.ResultNumber));
				}
				explainedNumber = new ExplainedNumber((float)num, false, null);
			}
			return explainedNumber;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00020DC0 File Offset: 0x0001EFC0
		private ExplainedNumber AddCareerSpecificWagePerks(ExplainedNumber resultValue, Hero hero, TroopRosterElement unit)
		{
			bool flag = hero != Hero.MainHero || !Hero.MainHero.HasAnyCareer();
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = resultValue;
			}
			else
			{
				List<string> allCareerChoices = hero.GetAllCareerChoices();
				foreach (string text in allCareerChoices)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice(text);
					bool flag2;
					if (choice == null)
					{
						flag2 = true;
					}
					else
					{
						CareerChoiceObject.PassiveEffect passive = choice.Passive;
						flag2 = ((passive != null) ? new PassiveEffectType?(passive.PassiveEffectType) : null).GetValueOrDefault() != PassiveEffectType.TroopWages;
					}
					bool flag3 = flag2;
					if (!flag3)
					{
						bool flag4 = !choice.Passive.IsValidCharacterObject(unit.Character);
						if (!flag4)
						{
							TextObject textObject;
							float num = CareerHelper.CalculateTroopWageCareerPerkEffect(unit, choice, out textObject);
							resultValue.Add(num, textObject, null);
						}
					}
				}
				explainedNumber = resultValue;
			}
			return explainedNumber;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		public static void ClearCharacterWageCache()
		{
			TORPartyWageModel._wageCache.Clear();
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00020F08 File Offset: 0x0001F108
		[CompilerGenerated]
		internal static void <GetTotalWage>g__StoreCacheIfPossible|8_1(ref TORPartyWageModel.<>c__DisplayClass8_0 A_0)
		{
			bool flag = A_0.mobileParty == null || A_0.cacheEntry == null;
			if (!flag)
			{
				bool flag2 = A_0.nowTimestamp == 0L;
				if (flag2)
				{
					A_0.nowTimestamp = Stopwatch.GetTimestamp();
				}
				A_0.cacheEntry.Timestamp = A_0.nowTimestamp;
				A_0.cacheEntry.TotalManCount = A_0.totalManCount;
				A_0.cacheEntry.LeaderHeroStringId = A_0.leaderHeroStringId ?? string.Empty;
				A_0.cacheEntry.IncludeDescriptions = A_0.includeDescriptions;
				A_0.cacheEntry.Value = A_0.value;
			}
		}

		// Token: 0x040001B6 RID: 438
		private static readonly Dictionary<CharacterObject, int> _wageCache = new Dictionary<CharacterObject, int>();

		// Token: 0x040001B7 RID: 439
		private const double TOTAL_WAGE_CACHE_TTL_SECONDS = 0.3;

		// Token: 0x040001B8 RID: 440
		private static readonly long TotalWageCacheTtlTicks = (long)((double)Stopwatch.Frequency * 0.3);

		// Token: 0x040001B9 RID: 441
		private static readonly ConditionalWeakTable<MobileParty, TORPartyWageModel.TotalWageCacheEntry> _totalWageCache = new ConditionalWeakTable<MobileParty, TORPartyWageModel.TotalWageCacheEntry>();

		// Token: 0x02000386 RID: 902
		private sealed class TotalWageCacheEntry
		{
			// Token: 0x04000FA3 RID: 4003
			public long Timestamp;

			// Token: 0x04000FA4 RID: 4004
			public int TotalManCount;

			// Token: 0x04000FA5 RID: 4005
			public string LeaderHeroStringId;

			// Token: 0x04000FA6 RID: 4006
			public bool IncludeDescriptions;

			// Token: 0x04000FA7 RID: 4007
			public ExplainedNumber Value;
		}
	}
}
