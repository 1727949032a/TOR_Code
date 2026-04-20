using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000224 RID: 548
	public class LootCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060012A5 RID: 4773 RVA: 0x000A96F8 File Offset: 0x000A78F8
		public override void RegisterEvents()
		{
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.AddMagicalItemsFromBattle));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.RemovedUnusedLootItems));
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.StoreInitialArmy));
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000A9750 File Offset: 0x000A7950
		private void StoreInitialArmy(IMission obj)
		{
			MapEvent mapEvent = Campaign.Current.MainParty.MapEvent;
			BattleSideEnum battleSideEnum = BattleSideEnum.Attacker;
			bool flag = mapEvent == null;
			if (!flag)
			{
				bool flag2 = mapEvent.PlayerSide == BattleSideEnum.Attacker;
				if (flag2)
				{
					battleSideEnum = BattleSideEnum.Defender;
				}
				MapEventSide mapEventSide = mapEvent.GetMapEventSide(battleSideEnum);
				foreach (CharacterObject characterObject in mapEventSide.Parties.SelectMany((MapEventParty enemyParties) => enemyParties.Troops, delegate(MapEventParty enemyParties, FlattenedTroopRosterElement troop)
				{
					FlattenedTroopRosterElement flattenedTroopRosterElement = troop;
					return flattenedTroopRosterElement.Troop;
				}))
				{
					int num;
					bool flag3 = this._initialEnemyArmy.TryGetValue(characterObject, out num);
					if (flag3)
					{
						this._initialEnemyArmy[characterObject] = num + 1;
					}
					else
					{
						this._initialEnemyArmy.Add(characterObject, 1);
					}
				}
			}
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000A9854 File Offset: 0x000A7A54
		private void RemovedUnusedLootItems()
		{
			MBList<ItemObject> mblist = (from x in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
				where x.HasAnyLootTraits()
				select x).ToMBList<ItemObject>();
			List<ItemObject> list = new List<ItemObject>();
			List<Settlement> list2 = new List<Settlement>();
			bool isKingdomLeader = Hero.MainHero.IsKingdomLeader;
			if (isKingdomLeader)
			{
				list2 = Hero.MainHero.Clan.Kingdom.Settlements.ToList<Settlement>();
			}
			else
			{
				list2 = Hero.MainHero.Clan.Settlements.ToList<Settlement>();
			}
			foreach (Workshop workshop in Hero.MainHero.OwnedWorkshops)
			{
				list2.Add(workshop.Settlement);
			}
			list2 = list2.Distinct<Settlement>().ToMBList<Settlement>();
			using (List<ItemObject>.Enumerator enumerator2 = mblist.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ItemObject item2 = enumerator2.Current;
					Func<ItemRosterElement, bool> <>9__2;
					bool flag = list2.AnyQ(delegate(Settlement settlement)
					{
						IReadOnlyList<ItemRosterElement> itemRoster4 = settlement.ItemRoster;
						Func<ItemRosterElement, bool> func4;
						if ((func4 = <>9__2) == null)
						{
							func4 = (<>9__2 = (ItemRosterElement x) => x.EquipmentElement.Item == item2);
						}
						return itemRoster4.AnyQ(func4);
					});
					MBReadOnlyList<Hero> mbreadOnlyList = (Hero.MainHero.IsKingdomLeader ? Hero.MainHero.Clan.Kingdom.Heroes : Hero.MainHero.Clan.Heroes);
					MobileParty mainParty = MobileParty.MainParty;
					bool flag2 = mainParty != null && mainParty.ItemRoster.AnyQ((ItemRosterElement x) => x.EquipmentElement.Item == item2);
					if (flag2)
					{
						flag = true;
					}
					Func<ItemObject, bool> <>9__6;
					bool flag3 = mbreadOnlyList.Where((Hero hero) => hero.IsActive).Any(delegate(Hero hero)
					{
						List<ItemObject> characterEquipment = hero.CharacterObject.GetCharacterEquipment(EquipmentIndex.NumAllWeaponSlots, EquipmentIndex.HorseHarness);
						Func<ItemObject, bool> func5;
						if ((func5 = <>9__6) == null)
						{
							func5 = (<>9__6 = (ItemObject x) => x == item2);
						}
						return characterEquipment.AnyQ(func5);
					});
					if (flag3)
					{
						flag = true;
					}
					bool flag4 = !flag;
					if (flag4)
					{
						list.Add(item2);
					}
				}
			}
			using (List<ItemObject>.Enumerator enumerator3 = list.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					ItemObject item = enumerator3.Current;
					Func<ItemRosterElement, bool> <>9__7;
					Func<ItemRosterElement, bool> <>9__8;
					foreach (Settlement settlement2 in Settlement.All)
					{
						IReadOnlyList<ItemRosterElement> itemRoster = settlement2.ItemRoster;
						Func<ItemRosterElement, bool> func;
						if ((func = <>9__7) == null)
						{
							func = (<>9__7 = (ItemRosterElement x) => x.EquipmentElement.Item == item);
						}
						bool flag5 = !itemRoster.AnyQ(func);
						if (!flag5)
						{
							IEnumerable<ItemRosterElement> itemRoster2 = settlement2.ItemRoster;
							Func<ItemRosterElement, bool> func2;
							if ((func2 = <>9__8) == null)
							{
								func2 = (<>9__8 = (ItemRosterElement x) => x.EquipmentElement.Item == item);
							}
							int num = itemRoster2.Count(func2);
							settlement2.ItemRoster.Remove(new ItemRosterElement(item, 0, null));
						}
					}
					Func<ItemRosterElement, bool> <>9__10;
					foreach (MobileParty mobileParty in MobileParty.AllLordParties.WhereQ((MobileParty x) => x.ActualClan != null && x.ActualClan != Clan.PlayerClan))
					{
						IReadOnlyList<ItemRosterElement> itemRoster3 = mobileParty.ItemRoster;
						Func<ItemRosterElement, bool> func3;
						if ((func3 = <>9__10) == null)
						{
							func3 = (<>9__10 = (ItemRosterElement x) => x.EquipmentElement.Item == item);
						}
						bool flag6 = !itemRoster3.AnyQ(func3);
						if (!flag6)
						{
							mobileParty.ItemRoster.Remove(new ItemRosterElement(item, 0, null));
						}
					}
					MBObjectManager.Instance.UnregisterObject(item);
				}
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000A9C90 File Offset: 0x000A7E90
		private void AddMagicalItemsFromBattle(MapEvent mapEvent)
		{
			bool flag = Hero.MainHero.IsEnlisted();
			if (flag)
			{
				this._initialEnemyArmy.Clear();
			}
			else
			{
				bool flag2 = mapEvent.PlayerSide != mapEvent.WinningSide;
				if (!flag2)
				{
					float num;
					float num2;
					float num3;
					float num4;
					float num5;
					mapEvent.GetBattleRewards(PartyBase.MainParty, out num, out num2, out num3, out num4, out num5);
					ItemRoster rosterToReceiveLootItems = PlayerEncounter.Current.RosterToReceiveLootItems;
					int num6 = ((mapEvent.PlayerSide == BattleSideEnum.Attacker) ? 0 : 1);
					TORBattleRewardModel torbattleRewardModel = (TORBattleRewardModel)Campaign.Current.Models.BattleRewardModel;
					foreach (KeyValuePair<CharacterObject, int> keyValuePair in this._initialEnemyArmy)
					{
						CharacterObject key = keyValuePair.Key;
						float num7 = torbattleRewardModel.DropChanceForMagicalItemsLoot(key, keyValuePair.Value, num5);
						bool flag3 = MBRandom.RandomFloatRanged(0f, 1f) > num7;
						if (!flag3)
						{
							bool flag4 = key.HeroObject != null && key.HeroObject.HasAttribute("LegendaryLord");
							if (!flag4)
							{
								int traitCountForTroops = torbattleRewardModel.GetTraitCountForTroops(key, keyValuePair.Value, num5);
								bool flag5 = traitCountForTroops <= 0;
								if (!flag5)
								{
									List<string> traitList = new List<string>();
									ItemObject itemObject = (from x in key.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Cape)
										where !x.IsBannerItem()
										select x).TakeRandom(1).FirstOrDefault<ItemObject>();
									bool notMerchandise = itemObject.NotMerchandise;
									if (!notMerchandise)
									{
										Func<ItemTrait, bool> <>9__3;
										for (int i = 0; i < traitCountForTroops; i++)
										{
											bool flag6 = itemObject != null;
											if (flag6)
											{
												IEnumerable<ItemTrait> enumerable = ItemTrait.All.Where((ItemTrait x) => x.ItemTraitStringId.Contains("lesser_loot"));
												bool flag7 = itemObject.IsArmor();
												if (flag7)
												{
													enumerable = enumerable.Where((ItemTrait x) => x.ValidItemType == ItemTraitItemType.Armor).ToList<ItemTrait>();
												}
												else
												{
													HashSet<ItemTraitItemType> validTypes = new HashSet<ItemTraitItemType>();
													bool flag8 = itemObject.HasWeaponComponent && itemObject.PrimaryWeapon != null;
													if (flag8)
													{
														WeaponComponentData primaryWeapon = itemObject.PrimaryWeapon;
														bool isAmmo = primaryWeapon.IsAmmo;
														if (isAmmo)
														{
															validTypes.Add(ItemTraitItemType.Ammo);
														}
														else
														{
															bool flag9 = primaryWeapon.IsShield || itemObject.ItemType == ItemObject.ItemTypeEnum.Shield;
															if (flag9)
															{
																validTypes.Add(ItemTraitItemType.Shield);
															}
															else
															{
																validTypes.Add(ItemTraitItemType.Weapon);
																bool isMeleeWeapon = primaryWeapon.IsMeleeWeapon;
																if (isMeleeWeapon)
																{
																	validTypes.Add(ItemTraitItemType.Melee);
																}
																bool isRangedWeapon = primaryWeapon.IsRangedWeapon;
																if (isRangedWeapon)
																{
																	validTypes.Add(ItemTraitItemType.Ranged);
																}
																bool flag10 = primaryWeapon.IsRangedWeapon && primaryWeapon.IsConsumable;
																if (flag10)
																{
																	validTypes.Add(ItemTraitItemType.Thrown);
																}
															}
														}
													}
													else
													{
														bool flag11 = itemObject.ItemType == ItemObject.ItemTypeEnum.Shield;
														if (flag11)
														{
															validTypes.Add(ItemTraitItemType.Shield);
														}
														else
														{
															validTypes.Add(ItemTraitItemType.Weapon);
														}
													}
													enumerable = enumerable.Where((ItemTrait x) => validTypes.Contains(x.ValidItemType)).ToList<ItemTrait>();
												}
												IEnumerable<ItemTrait> enumerable2 = enumerable;
												Func<ItemTrait, bool> func;
												if ((func = <>9__3) == null)
												{
													func = (<>9__3 = (ItemTrait x) => !traitList.Contains(x.ItemTraitStringId));
												}
												enumerable = enumerable2.Where(func).ToList<ItemTrait>();
												ItemTrait itemTrait = enumerable.TakeRandom(1).FirstOrDefault<ItemTrait>();
												bool flag12 = itemTrait == null;
												if (!flag12)
												{
													traitList.Add(itemTrait.ItemTraitStringId);
												}
											}
										}
										bool flag13 = traitList.Count == 0;
										if (!flag13)
										{
											string nameModifierForTraits = torbattleRewardModel.GetNameModifierForTraits(traitList.Count);
											GameTexts.SetVariable("NAMEMODIFIER", nameModifierForTraits);
											GameTexts.SetVariable("NAMEOFITEM", itemObject.Name);
											TextObject name = itemObject.Name;
											string text = ((name != null) ? name.ToString() : null) + ", " + nameModifierForTraits;
											TextObject textObject = TORTextHelper.GetTextObject("tor_magical_items_trait_nameComposition", text, false);
											ItemObject itemObject2 = EnchantmentHelper.CreateEnchantedItem(itemObject, traitList, textObject.ToString(), false, null);
											rosterToReceiveLootItems.Add(new ItemRosterElement(itemObject2, 1, null));
										}
									}
								}
							}
						}
					}
					this._initialEnemyArmy.Clear();
				}
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000AA164 File Offset: 0x000A8364
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000A6F RID: 2671
		protected readonly Dictionary<CharacterObject, int> _initialEnemyArmy = new Dictionary<CharacterObject, int>();
	}
}
