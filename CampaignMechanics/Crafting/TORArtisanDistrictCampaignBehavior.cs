using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000226 RID: 550
	public class TORArtisanDistrictCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x000AAF22 File Offset: 0x000A9122
		public static TORArtisanDistrictCampaignBehavior Instance
		{
			get
			{
				return Campaign.Current.GetCampaignBehavior<TORArtisanDistrictCampaignBehavior>();
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x000AAF2E File Offset: 0x000A912E
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x000AAF36 File Offset: 0x000A9136
		public TorItemBeingCraftedData ItemBeingCrafted { get; set; } = null;

		// Token: 0x060012C3 RID: 4803 RVA: 0x000AAF40 File Offset: 0x000A9140
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			TORCampaignEvents.Instance.ItemDuplicated += this.OnItemDuplicated;
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000AAF98 File Offset: 0x000A9198
		private void OnItemDuplicated(object sender, ItemDuplicatedEventArgs e)
		{
			bool flag = !this._customCraftedItems.ContainsKey(e.NewItem);
			if (flag)
			{
				string stringId = e.OldItem.StringId;
				this._customCraftedItems.Add(e.NewItem, new TorItemDuplicationData
				{
					OriginalItemStringId = e.OldItem.StringId,
					NewItemName = e.NewItem.Name.ToString(),
					ItemTraits = e.Traits,
					IsPlayerCrafted = e.NewItem.IsCraftedByPlayer
				});
				ExtendedItemObjectManager.AddCraftedItem(stringId, e.NewItem.StringId, e.Traits);
			}
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000AB048 File Offset: 0x000A9248
		private void AfterSessionLaunched(CampaignGameStarter obj)
		{
			GameMenu gameMenu = Campaign.Current.GameMenuManager.GetGameMenu("town");
			if (gameMenu != null)
			{
				gameMenu.RemoveGameMenuOption("town_smithy");
			}
			TORSettlementMenuHelpers.RearrangeTownMenus(gameMenu, "town_artisan", "town_backstreet", false);
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000AB090 File Offset: 0x000A9290
		private void OnSessionStart(CampaignGameStarter starter)
		{
			AccessTools.Property(typeof(ItemObject), "Name").SetValue(DefaultItems.IronIngot6, TORTextHelper.GetTextObject("ironingot6_name", "Gromril{@Plural}loads of gromril{\\@}", false));
			TorEnchantingIngredients.LoadIngredients();
			this.AddTownMenu(starter);
			TORSmithingModel smithingModel = Campaign.Current.Models.GetSmithingModel();
			bool flag = smithingModel != null;
			if (flag)
			{
				smithingModel.ValidateHiddenCraftingTemplates();
			}
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x000AB0FC File Offset: 0x000A92FC
		private void AddTownMenu(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("town", "town_artisan", TORTextHelper.GetText("tor_artisan_district_menu_option_text", "Go to the artisan district", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty());
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town_artisan");
			}, false, 4, false, null);
			starter.AddGameMenu("town_artisan", "{ARTISAN_INTRODUCTION}", delegate(MenuCallbackArgs args)
			{
				args.MenuTitle = TORTextHelper.GetTextObject("tor_artisan_district_title_text", "Artisan District", false);
				TextObject textObject = TORTextHelper.GetTextObject("tor_settlement_artisan_introduction", "You have arrived at {SETTLEMENT_NAME}'s Artisan District. It is a lively place where artisans and craftsmen of varying professions are busy in their workshops.", false);
				MBTextManager.SetTextVariable("SETTLEMENT_NAME", Settlement.CurrentSettlement.Name, false);
				MBTextManager.SetTextVariable("ARTISAN_INTRODUCTION", textObject, false);
			}, GameMenu.MenuOverlayType.SettlementWithBoth, GameMenu.MenuFlags.None, null);
			string text = "town_artisan";
			string text2 = "town_artisan_smithy";
			string text3 = TORTextHelper.GetText("tor_artisan_weaponsmith_option_text", "Visit the weaponsmith", false);
			GameMenuOption.OnConditionDelegate onConditionDelegate;
			if ((onConditionDelegate = TORArtisanDistrictCampaignBehavior.<>O.<0>__game_menu_craft_weapon_on_condition) == null)
			{
				onConditionDelegate = (TORArtisanDistrictCampaignBehavior.<>O.<0>__game_menu_craft_weapon_on_condition = new GameMenuOption.OnConditionDelegate(TORArtisanDistrictCampaignBehavior.game_menu_craft_weapon_on_condition));
			}
			starter.AddGameMenuOption(text, text2, text3, onConditionDelegate, delegate(MenuCallbackArgs args)
			{
				CraftingHelper.OpenCrafting(CraftingTemplate.All[0], null);
			}, false, -1, false, null);
			string text4 = "town_artisan";
			string text5 = "town_artisan_enchanting";
			string text6 = TORTextHelper.GetText("tor_artisan_enchanter_option_text", "Visit the enchanter", false);
			GameMenuOption.OnConditionDelegate onConditionDelegate2;
			if ((onConditionDelegate2 = TORArtisanDistrictCampaignBehavior.<>O.<1>__game_menu_enchant_weapon_on_condition) == null)
			{
				onConditionDelegate2 = (TORArtisanDistrictCampaignBehavior.<>O.<1>__game_menu_enchant_weapon_on_condition = new GameMenuOption.OnConditionDelegate(TORArtisanDistrictCampaignBehavior.game_menu_enchant_weapon_on_condition));
			}
			starter.AddGameMenuOption(text4, text5, text6, onConditionDelegate2, delegate(MenuCallbackArgs args)
			{
				EnchantingScreen.Open();
			}, false, -1, false, null);
			starter.AddGameMenuOption("town_artisan", "town_artisan_leave", TORTextHelper.GetText("tor_artisan_leave_option_text", "Leave", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, true, -1, false, null);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000AB2C4 File Offset: 0x000A94C4
		private static bool game_menu_craft_weapon_on_condition(MenuCallbackArgs args)
		{
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Craft, out flag2, out textObject);
			args.optionLeaveType = GameMenuOption.LeaveType.Craft;
			ICraftingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
			CraftingCampaignBehavior.CraftingOrderSlots craftingOrderSlots;
			bool flag3 = Settlement.CurrentSettlement.IsTown && campaignBehavior != null && campaignBehavior.CraftingOrders != null && campaignBehavior.CraftingOrders.TryGetValue(Settlement.CurrentSettlement.Town, out craftingOrderSlots) && craftingOrderSlots.CustomOrders.Count > 0;
			if (flag3)
			{
				args.OptionQuestData |= GameMenuOption.IssueQuestFlags.ActiveIssue;
			}
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x000AB36C File Offset: 0x000A956C
		private static bool game_menu_enchant_weapon_on_condition(MenuCallbackArgs args)
		{
			bool flag2;
			TextObject textObject;
			bool flag = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Craft, out flag2, out textObject);
			args.optionLeaveType = GameMenuOption.LeaveType.Craft;
			return MenuHelper.SetOptionProperties(args, flag, flag2, textObject);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000AB3B0 File Offset: 0x000A95B0
		public void InitializeSavedCraftedItems()
		{
			foreach (KeyValuePair<ItemObject, TorItemDuplicationData> keyValuePair in this._customCraftedItems)
			{
				ItemObject key = keyValuePair.Key;
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(keyValuePair.Value.OriginalItemStringId);
				bool flag = @object == null;
				if (!flag)
				{
					key.CopyPropertiesFrom(@object);
					AccessTools.Property(typeof(ItemObject), "Name").SetValue(key, new TextObject(keyValuePair.Value.NewItemName, null));
					key.Initialize();
					bool isPlayerCrafted = keyValuePair.Value.IsPlayerCrafted;
					if (isPlayerCrafted)
					{
						ItemObject.InitAsPlayerCraftedItem(ref key);
					}
					key.DetermineItemCategoryForItem();
					key.IsReady = true;
					ExtendedItemObjectManager.AddCraftedItem(keyValuePair.Value.OriginalItemStringId, key.StringId, keyValuePair.Value.ItemTraits);
				}
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000AB4C0 File Offset: 0x000A96C0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<ItemObject, TorItemDuplicationData>>("_customCraftedItems", ref this._customCraftedItems);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000AB4D8 File Offset: 0x000A96D8
		~TORArtisanDistrictCampaignBehavior()
		{
			TORCampaignEvents.Instance.ItemDuplicated -= this.OnItemDuplicated;
		}

		// Token: 0x04000A73 RID: 2675
		private bool _hasSmithyBeenRemoved;

		// Token: 0x04000A74 RID: 2676
		private Dictionary<ItemObject, TorItemDuplicationData> _customCraftedItems = new Dictionary<ItemObject, TorItemDuplicationData>();

		// Token: 0x02000518 RID: 1304
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400165D RID: 5725
			public static GameMenuOption.OnConditionDelegate <0>__game_menu_craft_weapon_on_condition;

			// Token: 0x0400165E RID: 5726
			public static GameMenuOption.OnConditionDelegate <1>__game_menu_enchant_weapon_on_condition;
		}
	}
}
