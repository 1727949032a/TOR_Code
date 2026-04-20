using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x0200007A RID: 122
	public class TORCustomResourceModel : GameModel
	{
		// Token: 0x06000342 RID: 834 RVA: 0x00016F28 File Offset: 0x00015128
		public ExplainedNumber GetCultureSpecificCustomResourceChange(Hero hero, string resourceid)
		{
			bool flag = hero.PartyBelongedTo == null;
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = default(ExplainedNumber);
			}
			else
			{
				ExplainedNumber explainedNumber2 = new ExplainedNumber(0f, true, null);
				bool flag2 = hero.GetCultureSpecificCustomResource() == null;
				if (flag2)
				{
					explainedNumber = explainedNumber2;
				}
				else
				{
					MobileParty partyBelongedTo = hero.PartyBelongedTo;
					Clan clan = hero.Clan;
					CultureObject culture = hero.Culture;
					bool flag3 = hero == Hero.MainHero;
					if (flag3)
					{
						CareerHelper.ApplyBasicCareerPassives(hero, ref explainedNumber2, PassiveEffectType.CustomResourceGain, false, null);
						foreach (Hero hero2 in clan.Heroes)
						{
							List<ItemObject> characterEquipment = hero2.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.ArmorItemEndSlot);
							foreach (ItemObject itemObject in characterEquipment)
							{
								List<ItemTrait> traits = itemObject.GetTraits();
								foreach (ItemTrait itemTrait in traits)
								{
									StatsTuple statsTuple = itemTrait.StatsTuple;
									bool flag4 = statsTuple != null && statsTuple.StatType == ItemTraitStatType.CustomResourceGain;
									if (flag4)
									{
										explainedNumber2.Add(itemTrait.StatsTuple.Value, TORCustomResourceModel.ENCHANTEDEQUIPMENTTEXT, null);
									}
								}
							}
						}
						bool flag5 = hero.IsEnlisted();
						if (flag5)
						{
							ServeAsAHirelingHelpers.AddHirelingCustomResourceBenefits(hero, ref explainedNumber2);
						}
						CareerObject career = hero.GetCareer();
						bool flag6 = career == TORCareers.KnightOldWorld;
						if (flag6)
						{
							MobilePartyExtendedInfo partyInfoFor = ExtendedInfoManager.Instance.GetPartyInfoFor(partyBelongedTo.StringId);
							Dictionary<string, List<string>> troopAttributes = partyInfoFor.TroopAttributes;
							MBList<TroopRosterElement> troopRoster = partyBelongedTo.MemberRoster.GetTroopRoster();
							using (IEnumerator<KeyValuePair<string, List<string>>> enumerator4 = troopAttributes.Where((KeyValuePair<string, List<string>> attribute) => attribute.Value.Contains("SigmarSeal3")).GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									KeyValuePair<string, List<string>> attribute = enumerator4.Current;
									TroopRosterElement troopRosterElement = troopRoster.FirstOrDefaultQ((TroopRosterElement x) => x.Character.StringId == attribute.Key);
									bool flag7 = troopRosterElement.Number > 0;
									if (flag7)
									{
										explainedNumber2.AddFactor(0.01f * (float)troopRosterElement.Number, GameTexts.FindText("TORKnightPuritySealName", "SigmarSeal3"));
									}
								}
							}
						}
						bool flag8 = career == TORCareers.Runelord;
						if (flag8)
						{
							bool flag9 = hero.HasCareerChoice("LegacyOfGrungniPassive2");
							if (flag9)
							{
								CareerChoiceObject choice = TORCareerChoices.GetChoice("LegacyOfGrungniPassive2");
								IEnumerable<Workshop> enumerable = hero.OwnedWorkshops.WhereQ((Workshop X) => X.WorkshopType.StringId.Contains("smithy") && X.Settlement.IsDwarfKarak());
								explainedNumber2.Add((float)(2 * enumerable.CountQ<Workshop>()), choice.BelongsToGroup.Name, null);
							}
						}
						bool flag10 = !hero.IsEnlisted() && partyBelongedTo.Army != null && hero.PartyBelongedTo.Army.LeaderParty != partyBelongedTo;
						if (flag10)
						{
							explainedNumber2.Add(5f, GameTexts.FindText("tor_generic_armyMember", null), null);
						}
						bool flag11 = career == TORCareers.Spellsinger && partyBelongedTo.HasBlessing("cult_of_isha");
						if (flag11)
						{
							bool flag12 = hero.HasCareerChoice("ArielsBlessingPassive3");
							if (flag12)
							{
								CareerChoiceObject choice2 = TORCareerChoices.GetChoice("ArielsBlessingPassive3");
								explainedNumber2.Add(choice2.GetPassiveValue(), choice2.BelongsToGroup.Name, null);
							}
						}
						bool flag13 = career == TORCareers.Necromancer;
						if (flag13)
						{
							bool flag14 = hero.HasCareerChoice("BookofWsoranPassive4");
							if (flag14)
							{
								CareerChoiceObject choice3 = TORCareerChoices.GetChoice("BookofWsoranPassive4");
								List<TroopRosterElement> list = partyBelongedTo.MemberRoster.GetTroopRoster().WhereQ((TroopRosterElement x) => x.Character.StringId.Contains("grave_guard")).ToList<TroopRosterElement>();
								float num = 0f;
								foreach (TroopRosterElement troopRosterElement2 in list)
								{
									num += (float)troopRosterElement2.Number;
								}
								explainedNumber2.Add((float)((int)(num * choice3.GetPassiveValue())), choice3.BelongsToGroup.Name, null);
							}
						}
						bool flag15 = ((clan != null) ? clan.Kingdom : null) != null && (culture.StringId == "khuzait" || culture.StringId == "mousillon") && (clan.Kingdom.Culture.StringId == "khuzait" || clan.Kingdom.Culture.StringId == "mousillon") && !hero.IsEnlisted();
						if (flag15)
						{
							Kingdom kingdom = clan.Kingdom;
							MBReadOnlyList<Settlement> settlements = kingdom.Settlements;
							int num2 = 0;
							foreach (Settlement settlement2 in settlements)
							{
								int num3 = 0;
								bool isVillage = settlement2.IsVillage;
								if (!isVillage)
								{
									bool isCastle = settlement2.IsCastle;
									if (isCastle)
									{
										num3 = 2;
									}
									else
									{
										bool isTown = settlement2.IsTown;
										if (isTown)
										{
											num3 = 3;
										}
									}
									bool flag16 = settlement2.OwnerClan == clan;
									if (flag16)
									{
										num3 *= 2;
									}
									num2 += num3;
								}
							}
							explainedNumber2.Add((float)num2, GameTexts.FindText("tor_custom_resource_vc_mo_darkTribute", null), null);
						}
						bool flag17 = clan != null && culture.StringId == "aserai";
						if (flag17)
						{
							IEnumerable<Town> enumerable2 = clan.Fiefs.WhereQ((Town x) => x.Settlement.Owner == Hero.MainHero && x.Settlement.IsGreenskinCamp());
							int num4 = 0;
							foreach (Town town in enumerable2)
							{
								num4 = town.Settlement.Stash.FirstOrDefaultQ((ItemRosterElement x) => x.EquipmentElement.Item.StringId == "tor_gs_loot_pile").Amount / 10;
							}
							explainedNumber2.Add((float)num4, TORTextHelper.GetTextObject("tor_greenskin_teef_tribute_text", "Teef Tribute", false), null);
							bool flag18 = hero.HasCareer(TORCareers.OrcBoss);
							if (flag18)
							{
								bool flag19 = hero.HasCareerChoice("MeanestanDaBaddestPassive4");
								if (flag19)
								{
									CareerChoiceObject choice4 = TORCareerChoices.GetChoice("MeanestanDaBaddestPassive4");
									bool flag20 = choice4 != null;
									if (flag20)
									{
										int num5 = (from x in partyBelongedTo.GetMemberHeroes()
											where x.HasAttribute("BigBoss")
											select x).Count<Hero>();
										explainedNumber2.Add((float)num5 * choice4.GetPassiveValue(), choice4.BelongsToGroup.Name, null);
									}
								}
								MobilePartyExtendedInfo partyInfo = hero.PartyBelongedTo.GetPartyInfo();
								int num6 = (Hero.MainHero.HasCareerChoice("LeafNuffinBehinPassive4") ? 2 : 1);
								using (Dictionary<string, List<string>>.Enumerator enumerator8 = partyInfo.TroopAttributes.GetEnumerator())
								{
									while (enumerator8.MoveNext())
									{
										KeyValuePair<string, List<string>> attributePair = enumerator8.Current;
										List<string> value = attributePair.Value;
										bool flag21 = !value.Contains("Extorsion");
										if (!flag21)
										{
											TroopRosterElement troopRosterElement3 = Hero.MainHero.PartyBelongedTo.MemberRoster.GetTroopRoster().FirstOrDefault((TroopRosterElement x) => x.Character.StringId == attributePair.Key);
											bool flag22 = troopRosterElement3.Character != null;
											if (flag22)
											{
												explainedNumber2.Add((float)(troopRosterElement3.Character.Tier * num6 * troopRosterElement3.Number), TORTextHelper.GetTextObject("tor_greenskin_teef_extorsion_text", "Teef Extorsion", false), null);
											}
										}
									}
								}
							}
						}
						bool flag23 = culture.StringId == "battania";
						if (flag23)
						{
							TextObject textObject = GameTexts.FindText("tor_custom_resource_we_athelLorenHarmony", null);
							explainedNumber2.Add(0.001f, textObject, null);
							float num7 = explainedNumber2.ResultNumber;
							float num8 = 0f;
							List<Town> list2 = Town.AllFiefs.WhereQ((Town x) => x.StringId.Contains("_AL")).ToList<Town>();
							List<Village> weVillages = new List<Village>();
							list2.ForEach(delegate(Town x)
							{
								bool flag49 = x.Settlement.BoundVillages != null;
								if (flag49)
								{
									foreach (Village village2 in x.Settlement.BoundVillages)
									{
										weVillages.Add(village2);
									}
								}
							});
							foreach (Town town2 in list2)
							{
								bool flag24 = town2.Owner.Culture.StringId != "battania";
								if (flag24)
								{
									explainedNumber2.Add(-5f, GameTexts.FindText("tor_generic_isCaptured", null).SetTextVariable("SETTLEMENT", town2.Name), null);
								}
								else
								{
									num8 += 1.5f;
								}
							}
							foreach (Village village in weVillages)
							{
								bool flag25 = village.Owner.Culture.StringId != "battania";
								if (flag25)
								{
									explainedNumber2.Add(-2f, GameTexts.FindText("tor_generic_isCaptured", null).SetTextVariable("SETTLEMENT", village.Name), null);
								}
								else
								{
									bool flag26 = village.VillageState == Village.VillageStates.Looted;
									if (flag26)
									{
										explainedNumber2.Add(-3f, GameTexts.FindText("tor_generic_isLooted", null).SetTextVariable("SETTLEMENT", village.Name), null);
									}
									else
									{
										bool flag27 = village.VillageState == Village.VillageStates.BeingRaided;
										if (flag27)
										{
											explainedNumber2.Add(-2f, GameTexts.FindText("tor_generic_isRaided", null).SetTextVariable("SETTLEMENT", village.Name), null);
										}
										else
										{
											num8 += 0.5f;
										}
									}
								}
							}
							bool flag28 = num8 > 0f;
							if (flag28)
							{
								explainedNumber2.Add(num8 - 0.01f, textObject, null);
								TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
								List<string> unlockedOakUpgradeCategory = campaignBehavior.GetUnlockedOakUpgradeCategory("WEGainUpgrade");
								float num9 = 0.2f * (float)unlockedOakUpgradeCategory.Count;
								bool flag29 = num9 > 0f;
								if (flag29)
								{
									explainedNumber2.Add(num9 * num8, GameTexts.FindText("tor_custom_resource_we_oakSettlementIncomeBonus", null), null);
								}
							}
							int num10 = Settlement.All.Where(delegate(Settlement s)
							{
								HerdStoneComponent herdStoneComponent = s.SettlementComponent as HerdStoneComponent;
								return herdStoneComponent != null && !herdStoneComponent.IsActive;
							}).Count<Settlement>();
							bool flag30 = num10 > 0;
							if (flag30)
							{
								int num11 = num10 * 5;
								explainedNumber2.Add((float)num11, GameTexts.FindText("tor_custom_resource_we_clearedHerdstones", null), null);
								num8 += (float)num11;
							}
							string[] array = new string[]
							{
								"town_LL1", "village_LL1_1", "village_LL1_2", "village_LL1_3", "castle_LL2", "castle_village_LL2_1", "castle_AS1", "castle_village_AS1_1", "castle_AS2", "castle_village_AS2_1",
								"castle_village_AS3_1", "village_PA1_1", "town_PA2", "village_PA2_3", "castle_SM2", "castle_village_SM2_1", "castle_village_SM2_2", "town_OM1", "village_OM1_1", "village_OM1_3",
								"village_OM1_4"
							};
							float num12 = 0f;
							List<Kingdom> list3 = Kingdom.All.Where((Kingdom k) => k.Culture.StringId == "battania").ToList<Kingdom>();
							string[] array2 = array;
							for (int i = 0; i < array2.Length; i++)
							{
								string text = array2[i];
								Settlement settlement = Settlement.Find(text);
								bool flag31 = settlement == null;
								if (!flag31)
								{
									Hero owner = settlement.Owner;
									string text2;
									if (owner == null)
									{
										text2 = null;
									}
									else
									{
										CultureObject culture2 = owner.Culture;
										text2 = ((culture2 != null) ? culture2.StringId : null);
									}
									bool flag32 = text2 == "battania";
									if (flag32)
									{
										num12 += 2f;
									}
									else
									{
										Hero owner2 = settlement.Owner;
										bool flag33 = ((owner2 != null) ? owner2.MapFaction : null) != null && list3.Any((Kingdom af) => af.IsAtWarWith(settlement.Owner.MapFaction));
										if (flag33)
										{
											explainedNumber2.Add(-1f, GameTexts.FindText("tor_custom_resource_we_worldrootHostile", null).SetTextVariable("SETTLEMENT", settlement.Name), null);
										}
									}
								}
							}
							bool flag34 = num12 > 0f;
							if (flag34)
							{
								explainedNumber2.Add(num12, GameTexts.FindText("tor_custom_resource_we_worldrootOwned", null), null);
								num8 += num12;
							}
							num7 += num8;
							bool flag35 = num7 > 0f;
							if (flag35)
							{
								float num13 = ForestHarmonyHelper.HarmonySymbolPenalty();
								explainedNumber2.Add(-num13 * num7, GameTexts.FindText("tor_custom_resource_we_symbolPenalty", null), null);
							}
						}
						bool flag36 = career == TORCareers.BlackGrailKnight && hero.HasCareerChoice("BlackGrailVowPassive4");
						if (flag36)
						{
							CareerChoiceObject choice5 = TORCareerChoices.GetChoice("BlackGrailVowPassive4");
							int num14 = (from hero in partyBelongedTo.GetMemberHeroes()
								where hero.IsNecromancer() || hero.IsVampire()
								select hero).Count<Hero>();
							explainedNumber2.Add((float)num14 * choice5.GetPassiveValue(), choice5.BelongsToGroup.Name, null);
						}
						bool flag37 = career == TORCareers.GrailKnight && hero.HasCareerChoice("QuestingVowPassive4");
						if (flag37)
						{
							CareerChoiceObject choice6 = TORCareerChoices.GetChoice("QuestingVowPassive4");
							bool flag38 = choice6 != null;
							if (flag38)
							{
								int num15 = partyBelongedTo.GetMemberHeroes().Count((Hero x) => x.IsBretonnianKnight());
								explainedNumber2.Add((float)num15 * choice6.GetPassiveValue(), choice6.BelongsToGroup.Name, null);
							}
						}
						bool flag39 = career == TORCareers.Necrarch && hero.HasCareerChoice("EverlingsSecretPassive3");
						if (flag39)
						{
							CareerChoiceObject choice7 = TORCareerChoices.GetChoice("EverlingsSecretPassive3");
							bool flag40 = choice7 != null;
							if (flag40)
							{
								bool flag41 = hero.GetExtendedInfo().MaxWindsOfMagic <= hero.GetCustomResourceValue("WindsOfMagic");
								if (flag41)
								{
									explainedNumber2.Add(hero.GetExtendedInfo().WindsOfMagicRechargeRate * (float)CampaignTime.HoursInDay, choice7.BelongsToGroup.Name, null);
								}
							}
						}
						bool flag42 = culture.StringId == "vlandia";
						if (flag42)
						{
							bool flag43 = partyBelongedTo.HasBlessing("cult_of_lady");
							if (flag43)
							{
								ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_lady");
								bool flag44 = religionObject != null;
								if (flag44)
								{
									explainedNumber2.Add(15f, GameTexts.FindText("tor_religion_blessing_name", "cult_of_lady"), null);
								}
							}
							bool isClanLeader = hero.IsClanLeader;
							if (isClanLeader)
							{
								int num16 = Math.Max((clan.WarPartyComponents.Count - 1) * 2, 0);
								bool flag45 = num16 > 0;
								if (flag45)
								{
									explainedNumber2.Add((float)num16, GameTexts.FindText("tor_custom_resource_bre_clanParties", null), null);
								}
							}
							ChivalryLevel chivalryLevel = hero.GetChivalryLevel();
							bool flag46 = chivalryLevel == ChivalryLevel.Honourable;
							if (flag46)
							{
								explainedNumber2.Add(5f, ChivalryHelper.GetChivalryRankText(chivalryLevel), null);
							}
							bool flag47 = chivalryLevel == ChivalryLevel.Chivalrous;
							if (flag47)
							{
								explainedNumber2.Add(15f, ChivalryHelper.GetChivalryRankText(chivalryLevel), null);
							}
						}
					}
					ExplainedNumber calculatedCustomResourceUpkeep = this.GetCalculatedCustomResourceUpkeep(hero, resourceid);
					bool flag48 = calculatedCustomResourceUpkeep.ResultNumber < 0f;
					if (flag48)
					{
						explainedNumber2.AddFromExplainedNumber(calculatedCustomResourceUpkeep, TORCustomResourceModel.UPKEEPTEXT);
					}
					explainedNumber = explainedNumber2;
				}
			}
			return explainedNumber;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00017FE4 File Offset: 0x000161E4
		public ExplainedNumber GetCalculatedCustomResourceUpkeep(Hero hero, string resourceID = "")
		{
			bool flag = resourceID == "";
			if (flag)
			{
				resourceID = hero.GetCultureSpecificCustomResource().StringId;
			}
			ExplainedNumber explainedNumber = new ExplainedNumber(0f, true, TORCustomResourceModel.UPKEEPTEXT);
			foreach (TroopRosterElement troopRosterElement in hero.PartyBelongedTo.MemberRoster.GetTroopRoster())
			{
				bool flag2 = troopRosterElement.Character.HasCustomResourceUpkeepRequirement();
				if (flag2)
				{
					Tuple<CustomResource, int> customResourceRequiredForUpkeep = troopRosterElement.Character.GetCustomResourceRequiredForUpkeep();
					bool flag3 = customResourceRequiredForUpkeep.Item1.StringId != resourceID;
					if (!flag3)
					{
						ExplainedNumber explainedNumber2 = new ExplainedNumber((float)(customResourceRequiredForUpkeep.Item2 * troopRosterElement.Number), false, null);
						bool flag4 = hero == Hero.MainHero;
						if (flag4)
						{
							CareerHelper.ApplyBasicCareerPassives(hero, ref explainedNumber2, PassiveEffectType.CustomResourceUpkeepModifier, true, troopRosterElement.Character);
							bool flag5 = hero.Culture.StringId == "battania";
							if (flag5)
							{
								bool flag6 = hero.HasAttribute("WETreekinSymbol") && !troopRosterElement.Character.IsElf() && troopRosterElement.Character.Culture.StringId == "battania";
								if (flag6)
								{
									explainedNumber2.AddFactor(-0.5f, ForestHarmonyHelper.TreeSymbolText("WETreekinSymbol"));
								}
								bool flag7 = hero.HasAttribute("WEOrionSymbol") && !troopRosterElement.Character.IsElf() && troopRosterElement.Character.Culture.StringId == "battania";
								if (flag7)
								{
									explainedNumber2.AddFactor(1f, ForestHarmonyHelper.TreeSymbolText("WEOrionSymbol"));
								}
							}
							bool flag8 = hero.Culture.StringId == "khuzait" || hero.Culture.StringId == "mousillon";
							if (flag8)
							{
								bool flag9 = hero.PartyBelongedTo != null && hero.PartyBelongedTo.Army != null && hero.PartyBelongedTo.Army.LeaderParty != MobileParty.MainParty;
								if (flag9)
								{
									explainedNumber2.AddFactor(-0.5f, GameTexts.FindText("tor_generic_armyMember", null));
								}
								else
								{
									bool flag10 = hero.PartyBelongedTo != null && hero.PartyBelongedTo.BesiegedSettlement != null;
									if (flag10)
									{
										explainedNumber2.AddFactor(-0.5f, GameTexts.FindText("tor_generic_siegeCampBonus", null));
									}
								}
							}
						}
						explainedNumber.Add(-explainedNumber2.ResultNumber, TORCustomResourceModel.UPKEEPTEXT, null);
					}
				}
			}
			bool flag11 = !hero.IsClanLeader;
			ExplainedNumber explainedNumber3;
			if (flag11)
			{
				explainedNumber3 = explainedNumber;
			}
			else
			{
				foreach (Settlement settlement in hero.Clan.Settlements)
				{
					bool flag12 = !settlement.IsCastle && !settlement.IsTown;
					if (!flag12)
					{
						bool flag13 = settlement.Town.GarrisonParty == null;
						if (!flag13)
						{
							MBList<TroopRosterElement> troopRoster = settlement.Town.GarrisonParty.MemberRoster.GetTroopRoster();
							foreach (TroopRosterElement troopRosterElement2 in troopRoster)
							{
								bool flag14 = troopRosterElement2.Character.HasCustomResourceUpkeepRequirement();
								if (flag14)
								{
									Tuple<CustomResource, int> customResourceRequiredForUpkeep2 = troopRosterElement2.Character.GetCustomResourceRequiredForUpkeep();
									bool flag15 = customResourceRequiredForUpkeep2 == null;
									if (!flag15)
									{
										bool flag16 = customResourceRequiredForUpkeep2.Item1.StringId != resourceID;
										if (!flag16)
										{
											float num = 0.25f;
											ExplainedNumber explainedNumber4 = new ExplainedNumber((float)(customResourceRequiredForUpkeep2.Item2 * troopRosterElement2.Number) * num, false, null);
											bool flag17 = hero == Hero.MainHero;
											if (flag17)
											{
												CareerHelper.ApplyBasicCareerPassives(Hero.MainHero, ref explainedNumber4, PassiveEffectType.CustomResourceUpkeepModifier, true, troopRosterElement2.Character);
											}
											explainedNumber.Add(-explainedNumber4.ResultNumber, GameTexts.FindText("tor_generic_garrisonUpkeep", null), null);
										}
									}
								}
							}
						}
					}
				}
				explainedNumber3 = explainedNumber;
			}
			return explainedNumber3;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00018474 File Offset: 0x00016674
		public float GetFactorForGeneralizedCosts(CustomResource resource)
		{
			string stringId = resource.StringId;
			string text = stringId;
			float num;
			if (!(text == "Prestige") && !(text == "CouncilFavor") && !(text == "OathGold"))
			{
				if (!(text == "Chivalry"))
				{
					if (!(text == "ForestHarmony") && !(text == "DarkEnergy"))
					{
						num = 1f;
					}
					else
					{
						num = 3f;
					}
				}
				else
				{
					num = 2f;
				}
			}
			else
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x04000146 RID: 326
		private static TextObject ENCHANTEDEQUIPMENTTEXT = GameTexts.FindText("tor_generic_enchantedEquipment", null);

		// Token: 0x04000147 RID: 327
		private static TextObject UPKEEPTEXT = GameTexts.FindText("tor_generic_upkeep", null);
	}
}
