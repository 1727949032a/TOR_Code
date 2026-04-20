using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BB RID: 443
	public class TORCustomSettlementCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0007C2EB File Offset: 0x0007A4EB
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0007C2F2 File Offset: 0x0007A4F2
		public static MBReadOnlyList<Settlement> AllCustomSettlements { get; private set; } = new MBReadOnlyList<Settlement>();

		// Token: 0x06000D57 RID: 3415 RVA: 0x0007C2FC File Offset: 0x0007A4FC
		public int LastDefileTime(Hero hero)
		{
			int num;
			bool flag = this._lastDefileTime.TryGetValue(hero.StringId, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				this._lastDefileTime.Add(hero.StringId, 0);
				num2 = this._lastDefileTime[hero.StringId];
			}
			return num2;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0007C350 File Offset: 0x0007A550
		public int LastGhostRecruitmentTime(Hero hero)
		{
			int num;
			bool flag = this._lastGhostRecruitmentTime.TryGetValue(hero.StringId, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				this._lastGhostRecruitmentTime.Add(hero.StringId, 0);
				num2 = this._lastGhostRecruitmentTime[hero.StringId];
			}
			return num2;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0007C3A3 File Offset: 0x0007A5A3
		public void SetLastDefileTime(Hero hero, int value)
		{
			this._lastDefileTime.AddOrReplace(hero.StringId, value);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0007C3B9 File Offset: 0x0007A5B9
		public void SetLastGhostRecruitmentTime(Hero hero, int value)
		{
			this._lastGhostRecruitmentTime.AddOrReplace(hero.StringId, value);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0007C3D0 File Offset: 0x0007A5D0
		public int LastPrayerTime(Hero hero)
		{
			int num;
			bool flag = this._lastPrayerTime.TryGetValue(hero.StringId, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				this._lastPrayerTime.Add(hero.StringId, 0);
				num2 = this._lastPrayerTime[hero.StringId];
			}
			return num2;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0007C422 File Offset: 0x0007A622
		public void SetLastPrayerTime(Hero hero, int value)
		{
			this._lastPrayerTime.AddOrReplace(hero.StringId, value);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0007C438 File Offset: 0x0007A638
		public int LastPrayerTroopRewardTime(Hero hero)
		{
			int num;
			bool flag = this._lastPrayerTroopRewardTime.TryGetValue(hero.StringId, out num);
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0007C467 File Offset: 0x0007A667
		public void SetLastPrayerTroopRewardTime(Hero hero, int time)
		{
			this._lastPrayerTroopRewardTime.AddOrReplace(hero.StringId, time);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0007C480 File Offset: 0x0007A680
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
			CampaignEvents.HourlyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnSettlementHourlyTick));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			CampaignEvents.TickPartialHourlyAiEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnAiTick));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStart));
			CampaignEvents.OnBeforeSaveEvent.AddNonSerializedListener(this, new Action(this.CollectSettlementData));
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0007C550 File Offset: 0x0007A750
		public void UnlockOakUpgrade(string unlockedUpgrade)
		{
			bool flag = !this._unlockedOakUpgrades.Contains(unlockedUpgrade);
			if (flag)
			{
				this._unlockedOakUpgrades.Add(unlockedUpgrade);
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0007C580 File Offset: 0x0007A780
		public bool HasUnlockedOakUpgrade(string unlockedUpgrade)
		{
			return this._unlockedOakUpgrades.Contains(unlockedUpgrade);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0007C5A0 File Offset: 0x0007A7A0
		public List<string> GetUnlockedOakUpgradeCategory(string unlockedUpgradeCategory)
		{
			return this._unlockedOakUpgrades.Where((string x) => x.StartsWith(unlockedUpgradeCategory)).ToList<string>();
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0007C5DC File Offset: 0x0007A7DC
		private void OnMissionEnded(IMission obj)
		{
			Settlement settlement2 = Settlement.FindFirst(delegate(Settlement settlement)
			{
				BaseRaiderSpawnerComponent baseRaiderSpawnerComponent2 = settlement.SettlementComponent as BaseRaiderSpawnerComponent;
				bool flag25 = baseRaiderSpawnerComponent2 != null;
				return flag25 && baseRaiderSpawnerComponent2.IsBattleUnderway;
			});
			bool flag = settlement2 != null;
			if (flag)
			{
				BaseRaiderSpawnerComponent baseRaiderSpawnerComponent = settlement2.SettlementComponent as BaseRaiderSpawnerComponent;
				baseRaiderSpawnerComponent.IsBattleUnderway = false;
				Mission mission = obj as Mission;
				bool flag2 = ((mission != null) ? mission.MissionResult : null) != null && mission.MissionResult.BattleResolved && mission.MissionResult.PlayerVictory;
				if (flag2)
				{
					TORCustomSettlementCampaignBehavior.<>c__DisplayClass25_0 CS$<>8__locals1 = new TORCustomSettlementCampaignBehavior.<>c__DisplayClass25_0();
					baseRaiderSpawnerComponent.IsActive = false;
					List<InquiryElement> list = new List<InquiryElement>();
					TORCustomSettlementCampaignBehavior.<>c__DisplayClass25_0 CS$<>8__locals2 = CS$<>8__locals1;
					MBReadOnlyList<ReligionObject> all = ReligionObject.All;
					HashSet<string> hashSet;
					if (all == null)
					{
						hashSet = null;
					}
					else
					{
						hashSet = (from i in all.SelectMany((ReligionObject r) => r.ReligiousArtifacts)
							select i.StringId).ToHashSet<string>();
					}
					CS$<>8__locals2.artifactIds = hashSet ?? new HashSet<string>();
					CS$<>8__locals1.heroCulture = Hero.MainHero.Culture;
					List<ItemObject> list2 = (from id in baseRaiderSpawnerComponent.RewardItemIds
						select MBObjectManager.Instance.GetObject<ItemObject>(id) into i
						where i != null
						where !CS$<>8__locals1.artifactIds.Contains(i.StringId)
						select i).ToList<ItemObject>();
					List<ItemObject> list3 = new List<ItemObject>();
					bool flag3 = list2.Count > 0;
					if (flag3)
					{
						List<ItemObject> list4 = list2;
						bool flag4 = list2.Count > 2;
						if (flag4)
						{
							list4 = list2.TakeRandom(2).ToList<ItemObject>();
						}
						list3 = list4.Where((ItemObject i) => i.StringId.StartsWith("tor_learn_")).ToList<ItemObject>();
					}
					int num = 3 - list3.Count;
					bool flag5 = num < 0;
					if (flag5)
					{
						num = 0;
					}
					List<ItemObject> list5 = (from id in baseRaiderSpawnerComponent.RewardItemIds
						select MBObjectManager.Instance.GetObject<ItemObject>(id) into i
						where i != null
						where i.IsWeapon() || i.IsArmor() || i.ItemType == ItemObject.ItemTypeEnum.Shield
						where !i.IsCraftedByPlayer
						where !CS$<>8__locals1.artifactIds.Contains(i.StringId)
						select i).ToList<ItemObject>();
					List<ItemObject> list6 = (from i in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
						where i.IsTorItem()
						where i.Culture == CS$<>8__locals1.heroCulture
						where i.IsWeapon() || i.IsArmor() || i.ItemType == ItemObject.ItemTypeEnum.Shield
						where !i.IsCraftedByPlayer
						where !CS$<>8__locals1.artifactIds.Contains(i.StringId)
						group i by i.StringId into g
						select g.First<ItemObject>()).ToList<ItemObject>();
					List<ItemObject> list7 = list6.Where((ItemObject i) => i.Tier >= ItemObject.ItemTiers.Tier3).ToList<ItemObject>();
					List<ItemObject> list8 = list6.Where((ItemObject i) => i.IsWeapon() || i.IsArmor()).ToList<ItemObject>();
					CS$<>8__locals1.equipmentItems = (from i in list5
						group i by i.StringId into g
						select g.First<ItemObject>() into _
						orderby MBRandom.RandomFloat
						select _).Take(num).ToList<ItemObject>();
					bool flag6 = CS$<>8__locals1.equipmentItems.Count < num;
					if (flag6)
					{
						int num2 = num - CS$<>8__locals1.equipmentItems.Count;
						List<ItemObject> fillerItems = (from i in list7
							where CS$<>8__locals1.equipmentItems.All((ItemObject selected) => selected.StringId != i.StringId)
							select i into _
							orderby MBRandom.RandomFloat
							select _).Take(num2).ToList<ItemObject>();
						bool flag7 = fillerItems.Count < num2;
						if (flag7)
						{
							int num3 = num2 - fillerItems.Count;
							List<ItemObject> list9 = (from i in list6
								where CS$<>8__locals1.equipmentItems.All((ItemObject selected) => selected.StringId != i.StringId)
								where fillerItems.All((ItemObject selected) => selected.StringId != i.StringId)
								select i into _
								orderby MBRandom.RandomFloat
								select _).Take(num3).ToList<ItemObject>();
							fillerItems.AddRange(list9);
						}
						CS$<>8__locals1.equipmentItems.AddRange(fillerItems);
					}
					ItemObject itemObject = null;
					HashSet<string> excludedItemIds = new HashSet<string>(StringComparer.Ordinal);
					foreach (ItemObject itemObject2 in CS$<>8__locals1.equipmentItems)
					{
						excludedItemIds.Add(itemObject2.StringId);
					}
					foreach (ItemObject itemObject3 in list3)
					{
						excludedItemIds.Add(itemObject3.StringId);
					}
					List<ItemObject> list10 = (from i in list8
						where !i.NotMerchandise
						where !excludedItemIds.Contains(i.StringId)
						select i).ToList<ItemObject>();
					bool flag8 = list10.Count > 0;
					if (flag8)
					{
						List<ItemObject> list11 = list10.Where((ItemObject i) => i.Tier == ItemObject.ItemTiers.Tier3).ToList<ItemObject>();
						List<ItemObject> list12 = list10.Where((ItemObject i) => i.Tier == ItemObject.ItemTiers.Tier4).ToList<ItemObject>();
						List<ItemObject> list13 = list10.Where((ItemObject i) => i.Tier == ItemObject.ItemTiers.Tier5).ToList<ItemObject>();
						List<ItemObject> list14 = list10.Where((ItemObject i) => i.Tier == ItemObject.ItemTiers.Tier6).ToList<ItemObject>();
						List<ValueTuple<float, List<ItemObject>>> list15 = new List<ValueTuple<float, List<ItemObject>>>();
						list15.Add(new ValueTuple<float, List<ItemObject>>(40f, list11));
						list15.Add(new ValueTuple<float, List<ItemObject>>(30f, list12));
						list15.Add(new ValueTuple<float, List<ItemObject>>(20f, list13));
						list15.Add(new ValueTuple<float, List<ItemObject>>(10f, list14));
						List<ValueTuple<float, List<ItemObject>>> list16 = list15.Where(([TupleElementNames(new string[] { "Weight", "Items" })] ValueTuple<float, List<ItemObject>> t) => t.Item2.Count > 0).ToList<ValueTuple<float, List<ItemObject>>>();
						bool flag9 = list16.Count > 0;
						if (flag9)
						{
							float num4 = list16.Sum(([TupleElementNames(new string[] { "Weight", "Items" })] ValueTuple<float, List<ItemObject>> t) => t.Item1);
							float num5 = MBRandom.RandomFloat * num4;
							foreach (ValueTuple<float, List<ItemObject>> valueTuple in list16)
							{
								num5 -= valueTuple.Item1;
								bool flag10 = num5 <= 0f;
								if (flag10)
								{
									itemObject = valueTuple.Item2.OrderBy((ItemObject _) => MBRandom.RandomFloat).First<ItemObject>();
									break;
								}
							}
							if (itemObject == null)
							{
								itemObject = list16.Last<ValueTuple<float, List<ItemObject>>>().Item2.OrderBy((ItemObject _) => MBRandom.RandomFloat).First<ItemObject>();
							}
						}
						else
						{
							itemObject = list10.OrderBy((ItemObject _) => MBRandom.RandomFloat).First<ItemObject>();
						}
					}
					List<ItemObject> list17 = new List<ItemObject>();
					list17.AddRange(CS$<>8__locals1.equipmentItems);
					bool flag11 = itemObject != null;
					if (flag11)
					{
						list17.Add(itemObject);
					}
					foreach (ItemObject itemObject4 in list3)
					{
						bool flag12 = !list17.Contains(itemObject4);
						if (flag12)
						{
							list17.Add(itemObject4);
						}
					}
					list17 = list17.OrderBy((ItemObject _) => MBRandom.RandomFloat).ToList<ItemObject>();
					TORBattleRewardModel torbattleRewardModel = (TORBattleRewardModel)Campaign.Current.Models.BattleRewardModel;
					List<ItemObject> list18 = new List<ItemObject>(list17.Count);
					List<ItemObject> list19 = new List<ItemObject>();
					foreach (ItemObject itemObject5 in list17)
					{
						bool flag13 = itemObject5.IsWeapon() || itemObject5.IsArmor() || itemObject5.ItemType == ItemObject.ItemTypeEnum.Shield;
						bool flag14 = flag13 && !itemObject5.HasAnyTrait();
						bool flag15 = !flag14;
						if (flag15)
						{
							list18.Add(itemObject5);
						}
						else
						{
							List<ItemTrait> list20 = ItemTrait.All.Where((ItemTrait x) => x.ItemTraitStringId.Contains("lesser_loot")).ToList<ItemTrait>();
							bool flag16 = itemObject5.IsArmor();
							if (flag16)
							{
								list20 = list20.Where((ItemTrait x) => x.ValidItemType == ItemTraitItemType.Armor).ToList<ItemTrait>();
							}
							else
							{
								HashSet<ItemTraitItemType> validTypes = new HashSet<ItemTraitItemType>();
								bool flag17 = itemObject5.ItemType == ItemObject.ItemTypeEnum.Shield;
								if (flag17)
								{
									validTypes.Add(ItemTraitItemType.Shield);
								}
								else
								{
									bool flag18 = itemObject5.HasWeaponComponent && itemObject5.PrimaryWeapon != null;
									if (flag18)
									{
										WeaponComponentData primaryWeapon = itemObject5.PrimaryWeapon;
										bool isAmmo = primaryWeapon.IsAmmo;
										if (isAmmo)
										{
											validTypes.Add(ItemTraitItemType.Ammo);
										}
										else
										{
											bool flag19 = primaryWeapon.IsShield || itemObject5.ItemType == ItemObject.ItemTypeEnum.Shield;
											if (flag19)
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
												bool flag20 = primaryWeapon.IsRangedWeapon && primaryWeapon.IsConsumable;
												if (flag20)
												{
													validTypes.Add(ItemTraitItemType.Thrown);
												}
											}
										}
									}
									else
									{
										bool flag21 = itemObject5.ItemType == ItemObject.ItemTypeEnum.Shield;
										if (flag21)
										{
											validTypes.Add(ItemTraitItemType.Shield);
										}
										else
										{
											validTypes.Add(ItemTraitItemType.Weapon);
										}
									}
								}
								list20 = list20.Where((ItemTrait x) => validTypes.Contains(x.ValidItemType)).ToList<ItemTrait>();
							}
							ItemTrait itemTrait = list20.TakeRandom(1).FirstOrDefault<ItemTrait>();
							bool flag22 = itemTrait == null;
							if (flag22)
							{
								list18.Add(itemObject5);
							}
							else
							{
								List<string> list21 = new List<string> { itemTrait.ItemTraitStringId };
								string nameModifierForTraits = torbattleRewardModel.GetNameModifierForTraits(1);
								ItemObject itemObject6 = itemObject5;
								List<string> list22 = list21;
								string text = nameModifierForTraits;
								string text2 = " ";
								TextObject name = itemObject5.Name;
								ItemObject itemObject7 = EnchantmentHelper.CreateEnchantedItem(itemObject6, list22, text + text2 + ((name != null) ? name.ToString() : null), false, null);
								list19.Add(itemObject7);
							}
						}
					}
					list18.AddRange(list19);
					list17 = list18;
					EnchantmentIngredientLootCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<EnchantmentIngredientLootCampaignBehavior>();
					bool flag23 = campaignBehavior != null;
					if (flag23)
					{
						list17.Add(campaignBehavior.GetDungeonLootIngredient);
					}
					foreach (ItemObject itemObject8 in list17)
					{
						List<ItemTrait> traits = itemObject8.GetTraits();
						MBStringBuilder mbstringBuilder = default(MBStringBuilder);
						mbstringBuilder.Initialize(16, "OnMissionEnded");
						ExtendedItemObjectProperties torSpecificDataReadOnly = itemObject8.GetTorSpecificDataReadOnly();
						bool flag24 = torSpecificDataReadOnly != null && !torSpecificDataReadOnly.Description.IsEmpty<char>();
						if (flag24)
						{
							mbstringBuilder.AppendLine<string>(torSpecificDataReadOnly.Description);
						}
						foreach (ItemTrait itemTrait2 in traits)
						{
							mbstringBuilder.AppendLine<string>(itemTrait2.ItemTraitDescription);
						}
						list.Add(new InquiryElement(itemObject8, itemObject8.Name.ToString(), new ItemImageIdentifier(itemObject8, ""), true, mbstringBuilder.ToStringAndRelease()));
					}
					MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("tor_custom_settlement_chaos_portal_victory_title", "Victory!", false), TORTextHelper.GetText("tor_custom_settlement_chaos_portal_victory_str", "You are Victorious! Claim your reward! Select one!", false), list, false, 1, 1, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, new Action<List<InquiryElement>>(this.OnRewardClaimed), null, "", false);
					MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, false, false);
				}
				else
				{
					InquiryData inquiryData = new InquiryData(TORTextHelper.GetText("tor_custom_settlement_chaos_portal_defeat_title", "Defeated!", false), TORTextHelper.GetText("tor_custom_settlement_chaos_portal_lose", "The enemy proved more than a match for you. Better luck next time!", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null);
					InformationManager.ShowInquiry(inquiryData, false, false);
				}
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0007D530 File Offset: 0x0007B730
		private void OnRewardClaimed(List<InquiryElement> obj)
		{
			ItemObject itemObject = obj[0].Identifier as ItemObject;
			int num = 1;
			EnchantmentIngredientLootCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<EnchantmentIngredientLootCampaignBehavior>();
			bool flag = campaignBehavior != null;
			if (flag)
			{
				bool flag2 = campaignBehavior.GetDungeonLootIngredient == itemObject;
				if (flag2)
				{
					num = 5;
				}
			}
			Hero.MainHero.PartyBelongedTo.Party.ItemRoster.AddToCounts(itemObject, num);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0007D598 File Offset: 0x0007B798
		private void CollectSettlementData()
		{
			IEnumerable<Settlement> enumerable = Settlement.FindAll((Settlement x) => x.SettlementComponent is TORBaseSettlementComponent);
			TORCustomSettlementCampaignBehavior.AllCustomSettlements = new MBReadOnlyList<Settlement>(enumerable);
			foreach (Settlement settlement in enumerable)
			{
				TORBaseSettlementComponent torbaseSettlementComponent = settlement.SettlementComponent as TORBaseSettlementComponent;
				this._customSettlementActiveStates[settlement.StringId] = torbaseSettlementComponent.IsActive;
				CursedSiteComponent cursedSiteComponent = torbaseSettlementComponent as CursedSiteComponent;
				bool flag = cursedSiteComponent != null;
				if (flag)
				{
					this._cursedSiteWardDurationLeft[settlement.StringId] = cursedSiteComponent.WardHours;
				}
			}
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0007D664 File Offset: 0x0007B864
		private void OnNewGameStart(CampaignGameStarter starter)
		{
			IEnumerable<Settlement> enumerable = Settlement.FindAll((Settlement x) => x.SettlementComponent is TORBaseSettlementComponent);
			TORCustomSettlementCampaignBehavior.AllCustomSettlements = new MBReadOnlyList<Settlement>(enumerable);
			foreach (Settlement settlement in enumerable)
			{
				TORBaseSettlementComponent torbaseSettlementComponent = settlement.SettlementComponent as TORBaseSettlementComponent;
				torbaseSettlementComponent.IsActive = true;
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0007D6F0 File Offset: 0x0007B8F0
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			SettlementComponent settlementComponent = settlement.SettlementComponent;
			bool flag = party == null || leaderHero == null || party == MobileParty.MainParty;
			if (!flag)
			{
				bool flag2 = !(settlementComponent is ShrineComponent) && !(settlementComponent is CursedSiteComponent);
				if (!flag2)
				{
					ShrineComponent shrineComponent = settlementComponent as ShrineComponent;
					bool flag3 = shrineComponent != null;
					if (flag3)
					{
						party.AddBlessingToParty(shrineComponent.Religion.StringId);
						bool flag4 = shrineComponent.Religion.ReligiousTroops != null && shrineComponent.Religion.ReligiousTroops.Count > 0;
						if (flag4)
						{
							ReligionObject dominantReligion = leaderHero.GetDominantReligion();
							bool flag5 = dominantReligion == shrineComponent.Religion;
							if (flag5)
							{
								int num = party.Party.PartySizeLimit - party.MemberRoster.TotalManCount;
								bool flag6 = num > 0;
								if (flag6)
								{
									CharacterObject characterObject = shrineComponent.Religion.ReligiousTroops.FirstOrDefault((CharacterObject x) => x.IsBasicTroop && x.Occupation == Occupation.Soldier);
									bool flag7 = characterObject != null;
									if (flag7)
									{
										int num2;
										switch (leaderHero.GetDevotionLevelForReligion(dominantReligion))
										{
										case DevotionLevel.Follower:
											num2 = MBRandom.RandomInt(3, 7);
											break;
										case DevotionLevel.Devoted:
											num2 = MBRandom.RandomInt(7, 11);
											break;
										case DevotionLevel.Fanatic:
											num2 = MBRandom.RandomInt(11, 15);
											break;
										default:
											num2 = 0;
											break;
										}
										bool flag8 = num2 > 0;
										if (flag8)
										{
											bool flag9 = num < num2;
											if (flag9)
											{
												num2 = num;
											}
											party.MemberRoster.AddToCounts(characterObject, num2, false, 0, 0, true, -1);
											CampaignEventDispatcher.Instance.OnTroopRecruited(leaderHero, settlement, null, characterObject, num2);
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag10 = settlementComponent is CursedSiteComponent;
						if (flag10)
						{
							bool flag11 = leaderHero.IsNecromancer() || leaderHero.IsVampire();
							if (flag11)
							{
								int num3 = party.Party.PartySizeLimit - party.MemberRoster.TotalManCount;
								bool flag12 = num3 > 0;
								if (flag12)
								{
									CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_spirit_host");
									int num4 = Math.Max(1, (int)leaderHero.GetExtendedInfo().SpellCastingLevel);
									int num5 = MBRandom.RandomInt(0, 4);
									num5 *= num4;
									bool flag13 = num3 < num5;
									if (flag13)
									{
										num5 = num3;
									}
									party.MemberRoster.AddToCounts(@object, num5, false, 0, 0, true, -1);
									CampaignEventDispatcher.Instance.OnTroopRecruited(party.LeaderHero, settlement, null, @object, num5);
									bool flag14 = this._lastGhostRecruitmentTime.ContainsKey(party.LeaderHero.StringId);
									if (flag14)
									{
										this._lastGhostRecruitmentTime[party.LeaderHero.StringId] = (int)CampaignTime.Now.ToDays;
									}
									else
									{
										this._lastGhostRecruitmentTime.Add(party.LeaderHero.StringId, (int)CampaignTime.Now.ToDays);
									}
								}
							}
						}
					}
					LeaveSettlementAction.ApplyForParty(party);
					bool flag15 = party.Army == null || party.Army.LeaderParty == party;
					if (flag15)
					{
						party.SetMoveModeHold();
						party.Ai.SetDoNotMakeNewDecisions(false);
						party.Ai.RethinkAtNextHourlyTick = true;
					}
				}
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0007DA3C File Offset: 0x0007BC3C
		private void OnAiTick(MobileParty party)
		{
			bool flag = !party.IsLordParty || party.LeaderHero == null || party == MobileParty.MainParty;
			if (!flag)
			{
				bool flag2 = ShrineMenuLogic.CanPartyGoToShrine(party);
				if (flag2)
				{
					ReligionObject leaderReligion = party.LeaderHero.GetDominantReligion();
					bool flag3 = leaderReligion != null;
					if (flag3)
					{
						Settlement settlement = (from x in TORCommon.FindSettlementsAroundPosition(party.Position.ToVec2(), 30f, delegate(Settlement x)
							{
								ShrineComponent shrineComponent = x.SettlementComponent as ShrineComponent;
								return shrineComponent != null && shrineComponent.Religion == leaderReligion;
							})
							orderby x.Position.DistanceSquared(party.Position)
							select x).FirstOrDefault<Settlement>();
						bool flag4 = settlement != null;
						if (flag4)
						{
							party.SetMoveGoToSettlement(settlement, MobileParty.NavigationType.Default, false);
							party.Ai.SetDoNotMakeNewDecisions(true);
						}
					}
				}
				bool flag5 = CursedSiteMenuLogic.CanPartyRecruitGhosts(party);
				if (flag5)
				{
					bool flag6 = !this._lastGhostRecruitmentTime.ContainsKey(party.LeaderHero.StringId) || this._lastGhostRecruitmentTime[party.LeaderHero.StringId] + CursedSiteMenuLogic.MinimumDaysBetweenRaisingGhosts < (int)CampaignTime.Now.ToDays;
					if (flag6)
					{
						MBList<Settlement> mblist = TORCommon.FindSettlementsAroundPosition(party.Position.ToVec2(), 20f, (Settlement x) => x.SettlementComponent is CursedSiteComponent);
						bool flag7 = mblist.Count > 0;
						if (flag7)
						{
							party.SetMoveGoToSettlement(mblist.First<Settlement>(), MobileParty.NavigationType.Default, false);
							party.Ai.SetDoNotMakeNewDecisions(true);
						}
					}
				}
			}
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0007DC24 File Offset: 0x0007BE24
		private void AfterSessionLaunched(CampaignGameStarter obj)
		{
			GameMenu gameMenu = Campaign.Current.GameMenuManager.GetGameMenu("castle");
			TORSettlementMenuHelpers.RearrangeTownMenus(gameMenu, "town_bloodkeep_hire", "castle_prison", false);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0007DC5C File Offset: 0x0007BE5C
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this._model = Campaign.Current.Models.GetFaithModel();
			this._customSettlementMenus = new List<TORBaseSettlementMenuLogic>
			{
				new ShrineMenuLogic(starter),
				new CursedSiteMenuLogic(starter),
				new RaidingSiteMenuLogic(starter),
				new OakOfAgesMenuLogic(starter),
				new TrollCaveMenuLogic(starter)
			};
			this.AddBloodKeepHiringButton(starter);
			foreach (KeyValuePair<string, bool> keyValuePair in this._customSettlementActiveStates)
			{
				Settlement settlement = Settlement.Find(keyValuePair.Key);
				bool flag = settlement != null && settlement.SettlementComponent is TORBaseSettlementComponent;
				if (flag)
				{
					TORBaseSettlementComponent torbaseSettlementComponent = settlement.SettlementComponent as TORBaseSettlementComponent;
					torbaseSettlementComponent.IsActive = keyValuePair.Value;
					CursedSiteComponent cursedSiteComponent = torbaseSettlementComponent as CursedSiteComponent;
					bool flag2 = cursedSiteComponent != null && this._cursedSiteWardDurationLeft.ContainsKey(settlement.StringId);
					if (flag2)
					{
						cursedSiteComponent.WardHours = this._cursedSiteWardDurationLeft[keyValuePair.Key];
					}
				}
			}
			this.CollectSettlementData();
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0007DDAC File Offset: 0x0007BFAC
		private void OnSettlementHourlyTick(Settlement settlement)
		{
			bool flag = settlement.SettlementComponent is CursedSiteComponent;
			if (flag)
			{
				CursedSiteComponent site = settlement.SettlementComponent as CursedSiteComponent;
				bool isActive = site.IsActive;
				if (isActive)
				{
					MBReadOnlyList<MobileParty> mbreadOnlyList = TORCommon.FindPartiesAroundPosition(settlement.Position.ToVec2(), 25f, (MobileParty x) => x.IsLordParty && x.LeaderHero != null && x.LeaderHero.GetDominantReligion() != site.Religion && (x.IsLordParty && x.LeaderHero != null) && x.LeaderHero.Culture.StringId != "mousillon");
					bool flag2 = mbreadOnlyList.Contains(MobileParty.MainParty);
					if (flag2)
					{
						bool flag3 = MobileParty.MainParty.LeaderHero.IsEnlisted();
						if (flag3)
						{
							mbreadOnlyList.Remove(MobileParty.MainParty);
						}
					}
					foreach (MobileParty mobileParty in mbreadOnlyList)
					{
						bool flag4 = mobileParty.IsActive && !mobileParty.IsDisbanding && mobileParty.MapEvent == null && mobileParty.BesiegedSettlement == null && mobileParty.CurrentSettlement == null;
						if (flag4)
						{
							bool flag5 = (float)mobileParty.MemberRoster.TotalHealthyCount > (float)mobileParty.MemberRoster.TotalManCount * 0.25f;
							if (flag5)
							{
								mobileParty.MemberRoster.WoundNumberOfNonHeroTroopsRandomly((int)Math.Ceiling((double)((float)mobileParty.MemberRoster.TotalHealthyCount * ((float)this._model.CalculateCursedRegionDamagePerHour(mobileParty) / 100f))));
							}
							foreach (Hero hero in mobileParty.GetMemberHeroes())
							{
								bool flag6 = hero.HitPoints > 25 && hero.HitPoints <= hero.MaxHitPoints;
								if (flag6)
								{
									hero.HitPoints -= this._model.CalculateCursedRegionDamagePerHour(mobileParty);
								}
							}
						}
					}
				}
				else
				{
					site.HourlyTick();
				}
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
		private void AddBloodKeepHiringButton(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("castle", "town_bloodkeep_hire", GameTexts.FindText("tor_bloodkeep_hire_start", null).ToString(), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Recruit;
				bool flag = this.CanHireBloodKnights();
				TextObject textObject;
				bool flag2 = this.ShouldBeDisabledBloodKeep(flag, out textObject);
				bool flag3 = Hero.MainHero.IsEnlisted();
				bool flag4 = flag && flag3;
				bool flag5;
				if (flag4)
				{
					TextObject textObject2 = GameTexts.FindText("tor_bloodkeep_hire_disabled_hireling", null);
					flag5 = MenuHelper.SetOptionProperties(args, false, true, textObject2);
				}
				else
				{
					bool flag6 = flag2;
					if (flag6)
					{
						flag = false;
					}
					flag5 = MenuHelper.SetOptionProperties(args, flag, flag2, textObject ?? TextObject.GetEmpty());
				}
				return flag5;
			}, delegate(MenuCallbackArgs args)
			{
				this.HireBloodKnights();
			}, false, 7, false, null);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0007E034 File Offset: 0x0007C234
		private bool ShouldBeDisabledBloodKeep(bool canHire, out TextObject disableReason)
		{
			disableReason = null;
			bool flag = !Hero.MainHero.IsVampire();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !canHire;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					float customResourceValue = Hero.MainHero.GetCustomResourceValue("DarkEnergy");
					bool flag4 = customResourceValue < 100f;
					if (flag4)
					{
						TextObject textObject = GameTexts.FindText("tor_bloodkeep_hire_disabled_energy", null);
						textObject.SetTextVariable("ENERGY_COST", 100);
						textObject.SetTextVariable("CURRENT_ENERGY", (int)customResourceValue);
						disableReason = textObject;
						flag2 = true;
					}
					else
					{
						int num = Hero.MainHero.PartyBelongedTo.Party.PartySizeLimit - Hero.MainHero.PartyBelongedTo.MemberRoster.TotalManCount;
						bool flag5 = num < 3;
						if (flag5)
						{
							TextObject textObject2 = GameTexts.FindText("tor_bloodkeep_hire_disabled_space", null);
							textObject2.SetTextVariable("MIN_KNIGHTS", 3);
							disableReason = textObject2;
							flag2 = true;
						}
						else
						{
							flag2 = false;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0007E120 File Offset: 0x0007C320
		private bool CanHireBloodKnights()
		{
			bool flag = !Hero.MainHero.IsVampire();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Settlement.CurrentSettlement == null || !Settlement.CurrentSettlement.IsBloodKeep();
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					Hero owner = Settlement.CurrentSettlement.Owner;
					bool flag4 = owner == null || owner.Culture == null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						string stringId = owner.Culture.StringId;
						bool flag5 = stringId != "khuzait" && stringId != "mousillon";
						flag2 = !flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0007E1C4 File Offset: 0x0007C3C4
		private void HireBloodKnights()
		{
			Hero.MainHero.AddCustomResource("DarkEnergy", -100f);
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				bool flag = MBRandom.RandomFloat < 0.1f;
				if (flag)
				{
					num++;
				}
			}
			int num2 = 5 - num;
			int num3 = Hero.MainHero.PartyBelongedTo.Party.PartySizeLimit - Hero.MainHero.PartyBelongedTo.MemberRoster.TotalManCount;
			num = Math.Min(num, num3);
			num2 = Math.Min(num2, num3);
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_bd_blooddragon_knight");
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_bd_blooddragon_initiate");
			bool flag2 = @object != null && num > 0;
			if (flag2)
			{
				Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(@object, num2, false, 0, 0, true, -1);
			}
			bool flag3 = object2 != null && num2 > 0;
			if (flag3)
			{
				Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(object2, num2, false, 0, 0, true, -1);
			}
			TextObject textObject = GameTexts.FindText("tor_bloodkeep_hire_success", null);
			textObject.SetTextVariable("KNIGHT_COUNT", 5);
			textObject.SetTextVariable("ENERGY_COST", 100);
			textObject.SetTextVariable("CR_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString()));
			GameMenu.SwitchToMenu("castle");
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0007E33C File Offset: 0x0007C53C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, bool>>("_customSettlementActiveStates", ref this._customSettlementActiveStates);
			dataStore.SyncData<Dictionary<string, int>>("_cursedSiteWardDurationLeft", ref this._cursedSiteWardDurationLeft);
			dataStore.SyncData<Dictionary<string, int>>("_lastGhostRecruitmentTime", ref this._lastGhostRecruitmentTime);
			dataStore.SyncData<List<string>>("_unlockedOakUpgrades", ref this._unlockedOakUpgrades);
			dataStore.SyncData<Dictionary<string, int>>("_lastPrayerTime", ref this._lastPrayerTime);
		}

		// Token: 0x040008D2 RID: 2258
		private List<TORBaseSettlementMenuLogic> _customSettlementMenus;

		// Token: 0x040008D3 RID: 2259
		[SaveableField(0)]
		private Dictionary<string, bool> _customSettlementActiveStates = new Dictionary<string, bool>();

		// Token: 0x040008D4 RID: 2260
		[SaveableField(1)]
		private Dictionary<string, int> _cursedSiteWardDurationLeft = new Dictionary<string, int>();

		// Token: 0x040008D5 RID: 2261
		[SaveableField(2)]
		private Dictionary<string, int> _lastGhostRecruitmentTime = new Dictionary<string, int>();

		// Token: 0x040008D6 RID: 2262
		[SaveableField(3)]
		private Dictionary<string, int> _lastDefileTime = new Dictionary<string, int>();

		// Token: 0x040008D7 RID: 2263
		[SaveableField(4)]
		private List<string> _unlockedOakUpgrades = new List<string>();

		// Token: 0x040008D8 RID: 2264
		[SaveableField(5)]
		private Dictionary<string, int> _lastPrayerTime = new Dictionary<string, int>();

		// Token: 0x040008D9 RID: 2265
		[SaveableField(6)]
		private Dictionary<string, int> _lastPrayerTroopRewardTime = new Dictionary<string, int>();

		// Token: 0x040008DA RID: 2266
		private TORFaithModel _model;
	}
}
