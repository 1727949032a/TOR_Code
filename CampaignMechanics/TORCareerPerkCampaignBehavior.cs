using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A0 RID: 416
	public class TORCareerPerkCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C2A RID: 3114 RVA: 0x00071D60 File Offset: 0x0006FF60
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyCareerTickEvents));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyCareerTickEvents));
			CampaignEvents.ItemsLooted.AddNonSerializedListener(this, new Action<MobileParty, ItemRoster>(this.RaidingPartyEvent));
			CampaignEvents.OnUnitRecruitedEvent.AddNonSerializedListener(this, new Action<CharacterObject, int>(this.PlayerRecruitmentEvent));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.PostBattleEvents));
			TORCampaignEvents.Instance.ItemDuplicated += this.OnItemDuplicated;
			CampaignEvents.OnEquipmentSmeltedByHeroEvent.AddNonSerializedListener(this, new Action<Hero, EquipmentElement>(this.SmeltingPartyEvent));
			CampaignEvents.OnNewItemCraftedEvent.AddNonSerializedListener(this, new Action<ItemObject, ItemModifier, bool>(this.OnSmithedItem));
			CampaignEvents.OnItemsRefinedEvent.AddNonSerializedListener(this, new Action<Hero, Crafting.RefiningFormula>(this.RefinedItemEvent));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyPartyEvent));
			TORCampaignEvents.Instance.BrawlWon += this.OnBrawlWon;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00071E8C File Offset: 0x0007008C
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			CareerHelper.RefreshCareerChoicesCache();
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00071E98 File Offset: 0x00070098
		private void HourlyPartyEvent()
		{
			MobileParty mainParty = MobileParty.MainParty;
			bool flag = mainParty.CurrentSettlement != null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("ForgefireBurningPassive3");
				if (flag2)
				{
					ICraftingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
					foreach (Hero hero in mainParty.GetMemberHeroes())
					{
						int heroCraftingStamina = campaignBehavior.GetHeroCraftingStamina(hero);
						int maxHeroCraftingStamina = campaignBehavior.GetMaxHeroCraftingStamina(hero);
						bool flag3 = heroCraftingStamina >= maxHeroCraftingStamina;
						if (!flag3)
						{
							int num = Math.Min(maxHeroCraftingStamina, heroCraftingStamina + 4);
							campaignBehavior.SetHeroCraftingStamina(hero, num);
						}
					}
				}
			}
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00071F60 File Offset: 0x00070160
		private void RefinedItemEvent(Hero hero, Crafting.RefiningFormula arg2)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				int num = 0;
				switch (arg2.Output)
				{
				case CraftingMaterials.Iron1:
				case CraftingMaterials.Iron2:
					num = 10;
					break;
				case CraftingMaterials.Iron3:
				case CraftingMaterials.Iron4:
					num = 20;
					break;
				case CraftingMaterials.Iron5:
				case CraftingMaterials.Iron6:
					num = 30;
					break;
				}
				this.RuneSmithForgeFirePerk(hero, num);
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00071FC8 File Offset: 0x000701C8
		private void OnSmithedItem(ItemObject item, ItemModifier modifier, bool crafted)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				int num = item.Value / 10;
				this.RuneSmithForgeFirePerk(Hero.MainHero, num);
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00072004 File Offset: 0x00070204
		private void SmeltingPartyEvent(Hero hero, EquipmentElement equipmentElement)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				int num = equipmentElement.Item.Value / 10;
				this.RuneSmithForgeFirePerk(hero, num);
			}
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00072040 File Offset: 0x00070240
		private void RuneSmithForgeFirePerk(Hero hero, int value)
		{
			bool flag = Hero.MainHero.HasCareerChoice("ForgefireBurningPassive4");
			if (flag)
			{
				hero.AddSkillXp(TORSkills.Faith, (float)value);
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00072070 File Offset: 0x00070270
		private void OnItemDuplicated(object sender, ItemDuplicatedEventArgs e)
		{
			bool flag = Hero.MainHero.HasCareer(TORCareers.Runelord) && Hero.MainHero.HasCareerChoice("TeachingsOfThungniPassive2");
			if (flag)
			{
				bool flag2 = !e.NewItem.IsCraftedByPlayer;
				if (!flag2)
				{
					List<ItemTrait> list = ItemTrait.All.Where((ItemTrait x) => e.Traits.Contains(x.ItemTraitStringId)).ToList<ItemTrait>();
					int num = 0;
					foreach (ItemTrait itemTrait in list)
					{
						switch (itemTrait.IngredientItem)
						{
						case TorTradeGoodType.ArcaneScroll:
						case TorTradeGoodType.BlessedWater:
						case TorTradeGoodType.AmberCrystal:
						case TorTradeGoodType.WarpstoneDust:
						case TorTradeGoodType.GemStone:
							num += 3;
							break;
						case TorTradeGoodType.DragonBlood:
							num += 10;
							break;
						}
						num *= itemTrait.IngredientAmount;
					}
					Hero.MainHero.AddSkillXp(DefaultSkills.Crafting, (float)(num * 100));
					Hero.MainHero.AddSkillXp(TORSkills.Spellcraft, (float)(num * 100));
				}
			}
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000721A4 File Offset: 0x000703A4
		private void OnBrawlWon(object sender, BrawlWonEventArgs e)
		{
			bool flag = e.Hero == Hero.MainHero && Hero.MainHero.HasCareerChoice("BonesAnFirepitzPassive1");
			if (flag)
			{
				CareerChoiceObject choice = TORCareerChoices.GetChoice("BonesAnFirepitzPassive1");
				Hero.MainHero.AddWindsOfMagic(choice.GetPassiveValue());
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000721F4 File Offset: 0x000703F4
		private void PostBattleEvents(MapEvent mapEvent)
		{
			this.CheckWarriorPriestPerks(mapEvent);
			bool flag = Hero.MainHero.HasCareerChoice("SecretOfFellfangPassive3");
			if (flag)
			{
				CareerChoiceObject choice = TORCareerChoices.GetChoice("SecretOfFellfangPassive3");
				TORAbilityModel abilityModel = Campaign.Current.Models.GetAbilityModel();
				float maximumWindsOfMagic = abilityModel.GetMaximumWindsOfMagic(Hero.MainHero.CharacterObject);
				float num = maximumWindsOfMagic * choice.GetPassiveValue();
				Hero.MainHero.AddWindsOfMagic(num);
			}
			bool flag2 = Hero.MainHero.HasCareerChoice("GiftzFromDaGreatGreenPassive4");
			if (flag2)
			{
				CareerChoiceObject choice2 = TORCareerChoices.GetChoice("GiftzFromDaGreatGreenPassive4");
				Hero.MainHero.AddWindsOfMagic(choice2.GetPassiveValue());
			}
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00072298 File Offset: 0x00070498
		private void CheckWarriorPriestPerks(MapEvent mapEvent)
		{
			bool flag = Hero.MainHero.HasCareerChoice("BookOfSigmarPassive3");
			if (flag)
			{
				MobileParty mainParty = MobileParty.MainParty;
				bool flag2 = mainParty == null;
				if (!flag2)
				{
					List<Hero> memberHeroes = mainParty.GetMemberHeroes();
					foreach (Hero hero2 in memberHeroes.Where((Hero hero) => !hero.IsHealthFull()))
					{
						CareerChoiceObject choice = TORCareerChoices.GetChoice("BookOfSigmarPassive3");
						hero2.Heal((int)choice.GetPassiveValue(), false);
					}
				}
			}
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00072354 File Offset: 0x00070554
		private void PlayerRecruitmentEvent(CharacterObject characterObject, int amount)
		{
			bool flag = Hero.MainHero.HasAnyCareer();
			if (flag)
			{
				MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
				List<string> allCareerChoices = Hero.MainHero.GetAllCareerChoices();
				bool flag2 = allCareerChoices.Contains("PaymasterPassive2");
				if (flag2)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("PaymasterPassive2");
					bool flag3 = choice != null;
					if (flag3)
					{
						this.AddExtraTroopsWithChanceIfPossible(characterObject, amount, partyBelongedTo, choice.GetPassiveValue());
					}
				}
				bool flag4 = allCareerChoices.Contains("InspirationOfTheLadyPassive1");
				if (flag4)
				{
					CareerChoiceObject choice2 = TORCareerChoices.GetChoice("InspirationOfTheLadyPassive1");
					bool flag5 = choice2 != null;
					if (flag5)
					{
						this.AddExtraTroopsWithChanceIfPossible(characterObject, amount, partyBelongedTo, choice2.GetPassiveValue());
					}
				}
				bool flag6 = allCareerChoices.Contains("UnbreakableArmyPassive2");
				if (flag6)
				{
					CareerChoiceObject choice3 = TORCareerChoices.GetChoice("UnbreakableArmyPassive2");
					bool flag7 = choice3 != null;
					if (flag7)
					{
						this.AddExtraTroopsWithChanceIfPossible(characterObject, amount, partyBelongedTo, choice3.GetPassiveValue());
					}
				}
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0007243C File Offset: 0x0007063C
		private void AddExtraTroopsWithChanceIfPossible(CharacterObject troop, int originalAmount, MobileParty party, float chance)
		{
			for (int i = 0; i < originalAmount; i++)
			{
				bool flag = party.Party.PartySizeLimit - party.Party.NumberOfAllMembers + 1 < 0;
				if (flag)
				{
					break;
				}
				bool flag2 = MBRandom.RandomFloatRanged(0f, 1f) < chance;
				if (flag2)
				{
					party.AddElementToMemberRoster(troop, 1, false);
				}
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000724A0 File Offset: 0x000706A0
		private void RaidingPartyEvent(MobileParty mobileParty, ItemRoster itemRoster)
		{
			bool flag = mobileParty != MobileParty.MainParty && mobileParty.MapEvent.IsRaid;
			if (!flag)
			{
				bool flag2 = mobileParty == null || mobileParty.LeaderHero != Hero.MainHero;
				if (!flag2)
				{
					bool flag3 = !MobileParty.MainParty.LeaderHero.HasAnyCareer();
					if (!flag3)
					{
						List<string> allCareerChoices = MobileParty.MainParty.LeaderHero.GetAllCareerChoices();
						bool flag4 = allCareerChoices.Contains("BladeMasterPassive4");
						if (flag4)
						{
							CareerChoiceObject choice = TORCareerChoices.GetChoice("BladeMasterPassive4");
							bool flag5 = choice == null;
							if (!flag5)
							{
								MBList<TroopRosterElement> troopRoster = mobileParty.MemberRoster.GetTroopRoster();
								for (int i = 0; i < troopRoster.Count; i++)
								{
									TroopRosterElement troopRosterElement = troopRoster[i];
									bool flag6 = troopRosterElement.Character.IsVampire() && !troopRosterElement.Character.IsHero;
									if (flag6)
									{
										mobileParty.MemberRoster.AddXpToTroopAtIndex((int)choice.GetPassiveValue(), i);
									}
									else
									{
										bool flag7 = troopRosterElement.Character.IsHero && troopRosterElement.Character.IsVampire() && troopRosterElement.Character.IsHero;
										if (flag7)
										{
											Hero heroObject = troopRosterElement.Character.HeroObject;
											List<SkillObject> list = new List<SkillObject>
											{
												DefaultSkills.OneHanded,
												DefaultSkills.TwoHanded,
												DefaultSkills.Polearm,
												DefaultSkills.Riding,
												DefaultSkills.Tactics
											};
											SkillObject randomElement = list.GetRandomElement<SkillObject>();
											heroObject.AddSkillXp(randomElement, choice.GetPassiveValue());
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00072668 File Offset: 0x00070868
		private void DailyCareerTickEvents()
		{
			MobileParty mainParty = MobileParty.MainParty;
			bool flag = !mainParty.LeaderHero.HasAnyCareer();
			if (!flag)
			{
				List<string> allCareerChoices = mainParty.LeaderHero.GetAllCareerChoices();
				bool flag2 = allCareerChoices.Contains("SurvivalistPassive4") || allCareerChoices.Contains("PathfinderPassive4");
				if (flag2)
				{
					TORCareerPerkCampaignBehavior.LaunchHuntingEvent(mainParty);
				}
				bool flag3 = allCareerChoices.Contains("PeerlessWarriorPassive4");
				if (flag3)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("PeerlessWarriorPassive4");
					bool flag4 = choice != null;
					if (flag4)
					{
						List<SkillObject> list = new List<SkillObject>
						{
							DefaultSkills.OneHanded,
							DefaultSkills.TwoHanded,
							DefaultSkills.Polearm
						};
						SkillObject randomElement = list.GetRandomElement<SkillObject>();
						Hero.MainHero.AddSkillXp(randomElement, choice.GetPassiveValue());
					}
				}
				bool flag5 = allCareerChoices.Contains("ErrantryWarPassive4");
				if (flag5)
				{
					MBList<TroopRosterElement> troopRoster = mainParty.MemberRoster.GetTroopRoster();
					for (int i = 0; i < troopRoster.Count; i++)
					{
						TroopRosterElement troopRosterElement = troopRoster[i];
						bool flag6 = !troopRosterElement.Character.IsRanged && !troopRosterElement.Character.IsHero;
						if (flag6)
						{
							CareerChoiceObject choice2 = TORCareerChoices.GetChoice("ErrantryWarPassive4");
							bool flag7 = choice2 != null;
							if (flag7)
							{
								mainParty.MemberRoster.AddXpToTroopAtIndex((int)choice2.GetPassiveValue(), i);
							}
						}
					}
				}
				bool flag8 = allCareerChoices.Contains("JustCausePassive2");
				if (flag8)
				{
					MBList<TroopRosterElement> troopRoster2 = mainParty.MemberRoster.GetTroopRoster();
					for (int j = 0; j < troopRoster2.Count; j++)
					{
						TroopRosterElement troopRosterElement2 = troopRoster2[j];
						bool flag9 = !troopRosterElement2.Character.IsKnightUnit();
						if (flag9)
						{
							CareerChoiceObject choice3 = TORCareerChoices.GetChoice("JustCausePassive2");
							bool flag10 = choice3 != null;
							if (flag10)
							{
								mainParty.MemberRoster.AddXpToTroopAtIndex((int)choice3.GetPassiveValue(), j);
							}
						}
					}
				}
				bool flag11 = allCareerChoices.Contains("HailOfArrowsPassive2");
				if (flag11)
				{
					MBList<TroopRosterElement> troopRoster3 = mainParty.MemberRoster.GetTroopRoster();
					for (int k = 0; k < troopRoster3.Count; k++)
					{
						TroopRosterElement troopRosterElement3 = troopRoster3[k];
						bool flag12 = !troopRosterElement3.Character.IsKnightUnit();
						if (flag12)
						{
							CareerChoiceObject choice4 = TORCareerChoices.GetChoice("HailOfArrowsPassive2");
							bool flag13 = choice4 != null;
							if (flag13)
							{
								mainParty.MemberRoster.AddXpToTroopAtIndex((int)choice4.GetPassiveValue(), k);
							}
						}
					}
				}
				bool flag14 = allCareerChoices.Contains("CurseOfMousillonPassive4");
				if (flag14)
				{
					List<Hero> memberHeroes = mainParty.GetMemberHeroes();
					float num = 0f + memberHeroes.Where((Hero hero) => hero.HasAttribute("IllFated")).Sum((Hero hero) => 0.1f);
					bool flag15 = num <= 0f;
					if (!flag15)
					{
						float num2 = mainParty.Morale / 200f;
						num += num2;
						MBList<TroopRosterElement> troopRoster4 = mainParty.MemberRoster.GetTroopRoster();
						List<TroopRosterElement> list2 = troopRoster4.FindAll((TroopRosterElement x) => !x.Character.IsEliteTroop() && x.Character.Culture.StringId == "vlandia");
						for (int l = 0; l < list2.Count; l++)
						{
							TroopRosterElement troopRosterElement4 = list2[l];
							for (int m = 0; m < troopRosterElement4.Number; m++)
							{
								float randomFloat = MBRandom.RandomFloat;
								bool flag16 = randomFloat >= num;
								if (!flag16)
								{
									CharacterObject mousillonEquivalent = TORRecruitmentHelpers.GetMousillonEquivalent(troopRosterElement4.Character);
									bool flag17 = mousillonEquivalent == null;
									if (!flag17)
									{
										mainParty.AddElementToMemberRoster(mousillonEquivalent, 1, false);
										mainParty.AddElementToMemberRoster(troopRosterElement4.Character, -1, false);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00072A60 File Offset: 0x00070C60
		private void WeeklyCareerTickEvents()
		{
			MobileParty mainParty = MobileParty.MainParty;
			bool flag = mainParty == null || !mainParty.LeaderHero.HasAnyCareer();
			if (!flag)
			{
				List<string> allCareerChoices = mainParty.LeaderHero.GetAllCareerChoices();
				bool flag2 = allCareerChoices.Contains("ImperialEnchantmentPassive1");
				if (flag2)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("ImperialEnchantmentPassive1");
					bool flag3 = choice != null;
					if (flag3)
					{
						List<Hero> memberHeroes = mainParty.GetMemberHeroes();
						List<Hero> list = memberHeroes.Where((Hero h) => h.IsImperialMagister()).ToList<Hero>();
						bool flag4 = list.Count > 0;
						if (flag4)
						{
							int num = (int)choice.GetPassiveValue();
							int num2 = 0;
							foreach (Hero hero in list)
							{
								num2 += MBRandom.RandomInt(0, num + 1);
							}
							bool flag5 = num2 > 0;
							if (flag5)
							{
								ItemObject arcaneScroll = TorEnchantingIngredients.ArcaneScroll;
								bool flag6 = arcaneScroll != null;
								if (flag6)
								{
									mainParty.ItemRoster.Add(new ItemRosterElement(arcaneScroll, num2, null));
									TextObject textObject = TORTextHelper.GetTextObject("tor_magister_scrolls_scribed", "Your Imperial Magisters have scribed {AMOUNT} Arcane Scrolls.", false);
									textObject.SetTextVariable("AMOUNT", num2);
									InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), Colors.Cyan));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00072BE4 File Offset: 0x00070DE4
		private static void LaunchHuntingEvent(MobileParty mobileParty)
		{
			bool flag = mobileParty.CurrentSettlement != null || mobileParty.Army != null;
			if (!flag)
			{
				TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
				int skillValue = mobileParty.LeaderHero.GetSkillValue(DefaultSkills.Scouting);
				SkillObject skillObject = DefaultSkills.Bow;
				IEnumerable<ItemObject> enumerable = from x in mobileParty.LeaderHero.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3)
					where x.WeaponComponent.PrimaryWeapon.IsRangedWeapon || x.PrimaryWeapon.RelevantSkill == DefaultSkills.Polearm
					select x;
				bool flag2 = enumerable.IsEmpty<ItemObject>();
				if (!flag2)
				{
					ItemObject itemObject = enumerable.ToList<ItemObject>().MaxBy((ItemObject x) => mobileParty.LeaderHero.GetSkillValue(x.RelevantSkill));
					bool flag3 = itemObject == null;
					if (!flag3)
					{
						skillObject = itemObject.PrimaryWeapon.RelevantSkill;
						int skillValue2 = mobileParty.LeaderHero.GetSkillValue(itemObject.PrimaryWeapon.RelevantSkill);
						float num = (float)skillValue / 300f * 0.9f;
						bool flag4 = faceTerrainType == TerrainType.Forest;
						if (flag4)
						{
							num += 0.1f;
						}
						float num2 = (float)(skillValue + skillValue2) / 600f;
						bool flag5 = mobileParty.HasBlessing("cult_of_taal");
						if (flag5)
						{
							num2 *= 1.1f;
						}
						int num3 = MBRandom.RandomInt(1, 3);
						bool flag6 = MBRandom.RandomFloatRanged(0f, 1f) >= num;
						if (flag6)
						{
							InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("tor_hunt_perk_result", "CompletelyFailed").ToString(), Colors.Yellow));
						}
						else
						{
							mobileParty.LeaderHero.AddSkillXp(DefaultSkills.Scouting, 50f * (float)num3);
							string text = "";
							switch (num3)
							{
							case 1:
								text = TORTextHelper.GetText("tor_hunt_perk_animal_large", "large Animal", false);
								break;
							case 2:
								text = TORTextHelper.GetText("tor_hunt_perk_animal_medium", "medium Animal", false);
								break;
							case 3:
								text = TORTextHelper.GetText("tor_hunt_perk_animal_small", "small Animal", false);
								break;
							}
							MBTextManager.SetTextVariable("PERK_HUNT_ANIMAL_SIZE", text, false);
							bool flag7 = MBRandom.RandomFloatRanged(0f, 1f) >= num2;
							if (flag7)
							{
								InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("tor_hunt_perk_result", "Failed").ToString(), Colors.Yellow));
							}
							else
							{
								string text2 = ((num3 > 1) ? string.Format("({0} {1}, {2}{3})", new object[]
								{
									num3,
									DefaultItems.Meat.Name,
									num3,
									DefaultItems.Hides.Name
								}) : string.Format("{0} {1}", num3, DefaultItems.Meat.Name));
								MBTextManager.SetTextVariable("PERK_HUNT_PREY", text2, false);
								mobileParty.LeaderHero.AddSkillXp(skillObject, 50f * (float)num3);
								mobileParty.ItemRoster.Add(new ItemRosterElement(DefaultItems.Meat, num3, null));
								bool flag8 = num3 > 1;
								if (flag8)
								{
									mobileParty.ItemRoster.Add(new ItemRosterElement(DefaultItems.Hides, num3, null));
								}
								InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("tor_hunt_perk_result", "Success").ToString(), Colors.Yellow));
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00072F74 File Offset: 0x00071174
		~TORCareerPerkCampaignBehavior()
		{
			TORCampaignEvents.Instance.ItemDuplicated -= this.OnItemDuplicated;
			TORCampaignEvents.Instance.BrawlWon -= this.OnBrawlWon;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00072FCC File Offset: 0x000711CC
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
