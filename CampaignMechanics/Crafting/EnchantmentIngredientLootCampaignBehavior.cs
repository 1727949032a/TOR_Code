using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000223 RID: 547
	public class EnchantmentIngredientLootCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x000A90E9 File Offset: 0x000A72E9
		public ItemObject GetDungeonLootIngredient
		{
			get
			{
				return TorEnchantingIngredients.DragonBlood;
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000A90F0 File Offset: 0x000A72F0
		public override void RegisterEvents()
		{
			CampaignEvents.OnPlayerBattleEndEvent.ClearListeners(this);
			CampaignEvents.DailyTickSettlementEvent.ClearListeners(this);
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.SetLootedIngredients));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.SettlementDailyTickEvent));
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000A9148 File Offset: 0x000A7348
		private void SettlementDailyTickEvent(Settlement settlement)
		{
			using (IEnumerator<ItemObject> enumerator = TorEnchantingIngredients.All.SelectQ((KeyValuePair<TorTradeGoodType, ItemObject> x) => x.Value).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemObject ingredientItem = enumerator.Current;
					ItemRosterElement itemRosterElement = settlement.ItemRoster.FirstOrDefaultQ((ItemRosterElement x) => x.EquipmentElement.Item == ingredientItem);
					bool flag = itemRosterElement.Amount > 0;
					if (flag)
					{
						settlement.ItemRoster.Remove(itemRosterElement);
					}
				}
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000A91F8 File Offset: 0x000A73F8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000A91FC File Offset: 0x000A73FC
		private void SetLootedIngredients(MapEvent mapEvent)
		{
			bool flag = mapEvent == null;
			if (!flag)
			{
				bool flag2 = Hero.MainHero.IsEnlisted();
				if (!flag2)
				{
					bool flag3 = !mapEvent.HasWinner;
					if (!flag3)
					{
						bool flag4 = mapEvent.PlayerSide != mapEvent.WinningSide;
						if (!flag4)
						{
							List<TorTradeGoodType> list = this._goodsFactors.Keys.ToList<TorTradeGoodType>();
							foreach (TorTradeGoodType torTradeGoodType in list)
							{
								this._goodsFactors[torTradeGoodType] = 0f;
							}
							BattleSideEnum battleSideEnum = ((mapEvent.PlayerSide == BattleSideEnum.Attacker) ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
							MapEventSide mapEventSide = mapEvent.GetMapEventSide(battleSideEnum);
							bool flag5 = mapEventSide == null;
							if (!flag5)
							{
								TOREnchantmentIngredientsModel enchantmentIngredientModel = Campaign.Current.Models.GetEnchantmentIngredientModel();
								foreach (MapEventParty mapEventParty in mapEventSide.Parties)
								{
									foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in mapEventParty.Troops)
									{
										CharacterObject troop = flattenedTroopRosterElement.Troop;
										foreach (TorTradeGoodType torTradeGoodType2 in list)
										{
											Dictionary<TorTradeGoodType, float> goodsFactors = this._goodsFactors;
											TorTradeGoodType torTradeGoodType3 = torTradeGoodType2;
											goodsFactors[torTradeGoodType3] += enchantmentIngredientModel.GetIngredientDropFactorForCharacter(troop, torTradeGoodType2, mapEvent);
										}
									}
								}
								float num;
								float num2;
								float num3;
								float num4;
								float num5;
								mapEvent.GetBattleRewards(PartyBase.MainParty, out num, out num2, out num3, out num4, out num5);
								PlayerEncounter playerEncounter = PlayerEncounter.Current;
								ItemRoster itemRoster = ((playerEncounter != null) ? playerEncounter.RosterToReceiveLootItems : null);
								bool flag6 = itemRoster == null;
								ItemRoster itemRoster2 = itemRoster ?? PartyBase.MainParty.ItemRoster;
								bool flag7 = false;
								foreach (TorTradeGoodType torTradeGoodType4 in list)
								{
									float num6 = this._goodsFactors[torTradeGoodType4];
									int num7 = enchantmentIngredientModel.CalculateResultAmount(num6, torTradeGoodType4, num5);
									bool flag8 = num7 <= 0;
									if (!flag8)
									{
										ItemObject itemObjectForIngredient = TorEnchantingIngredients.GetItemObjectForIngredient(torTradeGoodType4);
										flag7 = true;
										itemRoster2.Add(new ItemRosterElement(itemObjectForIngredient, num7, null));
									}
								}
								bool flag9 = flag6 && flag7;
								if (flag9)
								{
									InformationManager.DisplayMessage(new InformationMessage(TORTextHelper.GetText("tor_crafting_ingredient_loot_fallback", "Looted enchantment ingredients were added directly to your party inventory.", false)));
								}
								foreach (TorTradeGoodType torTradeGoodType5 in list)
								{
									this._goodsFactors[torTradeGoodType5] = 0f;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000A9530 File Offset: 0x000A7730
		private void CalculatePotentialLootedEnchantmentResources(IMission obj)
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
				TOREnchantmentIngredientsModel enchantmentIngredientModel = Campaign.Current.Models.GetEnchantmentIngredientModel();
				foreach (CharacterObject characterObject in mapEventSide.Parties.SelectMany((MapEventParty enemyParties) => enemyParties.Troops, delegate(MapEventParty enemyParties, FlattenedTroopRosterElement troop)
				{
					FlattenedTroopRosterElement flattenedTroopRosterElement = troop;
					return flattenedTroopRosterElement.Troop;
				}))
				{
					List<TorTradeGoodType> list = this._goodsFactors.Keys.ToList<TorTradeGoodType>();
					foreach (TorTradeGoodType torTradeGoodType in list)
					{
						Dictionary<TorTradeGoodType, float> goodsFactors = this._goodsFactors;
						TorTradeGoodType torTradeGoodType2 = torTradeGoodType;
						goodsFactors[torTradeGoodType2] += enchantmentIngredientModel.GetIngredientDropFactorForCharacter(characterObject, torTradeGoodType, mapEvent);
					}
				}
			}
		}

		// Token: 0x04000A6E RID: 2670
		private Dictionary<TorTradeGoodType, float> _goodsFactors = new Dictionary<TorTradeGoodType, float>
		{
			{
				TorTradeGoodType.AmberCrystal,
				0f
			},
			{
				TorTradeGoodType.BlessedWater,
				0f
			},
			{
				TorTradeGoodType.WarpstoneDust,
				0f
			},
			{
				TorTradeGoodType.ArcaneScroll,
				0f
			},
			{
				TorTradeGoodType.DragonBlood,
				0f
			},
			{
				TorTradeGoodType.GemStone,
				0f
			}
		};
	}
}
