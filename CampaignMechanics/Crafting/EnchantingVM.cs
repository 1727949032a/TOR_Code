using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000221 RID: 545
	public class EnchantingVM : ViewModel
	{
		// Token: 0x0600127C RID: 4732 RVA: 0x000A75E0 File Offset: 0x000A57E0
		public EnchantingVM(Action closeScreen)
		{
			this._closeAction = closeScreen;
			this.RefreshValues();
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x000A7630 File Offset: 0x000A5830
		public override void RefreshValues()
		{
			Hero mainHero = Hero.MainHero;
			string text;
			if (mainHero == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = mainHero.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			this.ScreenTitle = ((text == "sturgia") ? TORTextHelper.GetText("tor_runesmithing_title", "Runesmithing", false) : TORTextHelper.GetText("tor_enchanting_title", "Enchanting", false));
			this.Items.Clear();
			this.Traits.Clear();
			this.SelectedTraits.Clear();
			this.Ingredients.Clear();
			this.ItemTableau = new EnchantingItemTableauVM();
			this.IsPreviewEnabled = false;
			foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
			{
				bool flag = itemRosterElement.EquipmentElement.Item.IsEnchantable();
				if (flag)
				{
					EnchantableItemVM enchantableItemVM = new EnchantableItemVM(itemRosterElement.EquipmentElement, new Action<EnchantableItemVM>(this.OnItemSelected));
					this.Items.Add(enchantableItemVM);
				}
			}
			foreach (KeyValuePair<TorTradeGoodType, ItemObject> keyValuePair in TorEnchantingIngredients.All)
			{
				this.Ingredients.Add(new EnchantingIngredientVM(keyValuePair.Key, keyValuePair.Value, MobileParty.MainParty.ItemRoster.GetItemNumber(keyValuePair.Value)));
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000A77CC File Offset: 0x000A59CC
		private void OnTraitSelected(EnchantableTraitVM itemTrait, bool isSelected)
		{
			if (isSelected)
			{
				int num = this.CalculateMaxTraits();
				bool flag = this.SelectedTraits.Count >= num;
				if (flag)
				{
					TextObject textObject = GameTexts.FindText("tor_enchant_hint_max_traits_selectable", null);
					textObject.SetTextVariable("MAX_TRAITS", num);
					InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), textObject.ToString(), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
					itemTrait.DeselectTrait();
					return;
				}
				bool flag2 = !this.SelectedTraits.Contains(itemTrait);
				if (flag2)
				{
					this.SelectedTraits.Add(itemTrait);
					EnchantingIngredientVM enchantingIngredientVM = this.Ingredients.FirstOrDefault((EnchantingIngredientVM x) => x.IngredientType == itemTrait.ItemTrait.IngredientItem);
					if (enchantingIngredientVM != null)
					{
						enchantingIngredientVM.AddPendingAmount(-this.CalculateIngredientAmount(itemTrait.ItemTrait));
					}
				}
			}
			else
			{
				bool flag3 = this.SelectedTraits.Contains(itemTrait);
				if (flag3)
				{
					this.SelectedTraits.Remove(itemTrait);
					EnchantingIngredientVM enchantingIngredientVM2 = this.Ingredients.FirstOrDefault((EnchantingIngredientVM x) => x.IngredientType == itemTrait.ItemTrait.IngredientItem);
					if (enchantingIngredientVM2 != null)
					{
						enchantingIngredientVM2.AddPendingAmount(this.CalculateIngredientAmount(itemTrait.ItemTrait));
					}
				}
			}
			TORArtisanDistrictCampaignBehavior instance = TORArtisanDistrictCampaignBehavior.Instance;
			TorItemBeingCraftedData torItemBeingCraftedData = new TorItemBeingCraftedData();
			torItemBeingCraftedData.EquipmentElement = this.SelectedItem.Item;
			torItemBeingCraftedData.ItemTraits = this.SelectedTraits.Select((EnchantableTraitVM x) => x.ItemTrait).ToList<ItemTrait>();
			instance.ItemBeingCrafted = torItemBeingCraftedData;
			this.ItemTableau.FillFrom(this.SelectedItem.Item);
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000A79C0 File Offset: 0x000A5BC0
		private int CalculateMaxTraits()
		{
			int num = 1;
			TOREnchantmentCraftingModel torenchantmentCraftingModel = (TOREnchantmentCraftingModel)Campaign.Current.Models.GetGameModels().FirstOrDefault((GameModel x) => x.GetType() == typeof(TOREnchantmentCraftingModel));
			bool flag = torenchantmentCraftingModel != null;
			if (flag)
			{
				num = torenchantmentCraftingModel.MaximumAmountOfEnchantments(MobileParty.MainParty.GetMemberHeroes());
			}
			return num;
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x000A7A2C File Offset: 0x000A5C2C
		private int CalculateIngredientAmount(ItemTrait itemTrait)
		{
			int num = itemTrait.IngredientAmount;
			TOREnchantmentCraftingModel torenchantmentCraftingModel = (TOREnchantmentCraftingModel)Campaign.Current.Models.GetGameModels().FirstOrDefault((GameModel x) => x.GetType() == typeof(TOREnchantmentCraftingModel));
			bool flag = torenchantmentCraftingModel != null;
			if (flag)
			{
				num = torenchantmentCraftingModel.GetEffectiveIngredientAmount(MobileParty.MainParty.GetMemberHeroes(), itemTrait, itemTrait.IngredientItem);
			}
			return num;
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000A7AA4 File Offset: 0x000A5CA4
		private void OnItemSelected(EnchantableItemVM item)
		{
			this.Traits.Clear();
			this.SelectedTraits.Clear();
			EnchantableItemVM selectedItem = this.SelectedItem;
			if (selectedItem != null)
			{
				selectedItem.DeselectItem();
			}
			this.SelectedItem = item;
			using (List<Hero>.Enumerator enumerator = MobileParty.MainParty.GetMemberHeroes().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Hero hero = enumerator.Current;
					List<string> knownEnchantmentBlueprints = hero.GetExtendedInfo().KnownEnchantmentBlueprints;
					foreach (string text in knownEnchantmentBlueprints)
					{
						foreach (ItemTrait itemTrait in ItemTrait.All)
						{
							bool flag = itemTrait.ItemTraitStringId == text;
							if (flag)
							{
								bool flag2 = hero.HasKnownEnchantmentBlueprint(itemTrait.ItemTraitStringId);
								bool flag3 = ItemTrait.IsValidFor(itemTrait, item.Item.Item.ItemType);
							}
						}
					}
					IEnumerable<ItemTrait> all = ItemTrait.All;
					Func<ItemTrait, bool> func;
					Func<ItemTrait, bool> <>9__0;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (ItemTrait x) => x.IsCraftable && hero.HasKnownEnchantmentBlueprint(x.ItemTraitStringId) && ItemTrait.IsValidFor(x, item.Item.Item.ItemType));
					}
					using (IEnumerator<ItemTrait> enumerator4 = (from y in all.Where(func)
						orderby y.ItemTraitName
						select y).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							ItemTrait trait = enumerator4.Current;
							bool flag4 = this.Traits.Any((EnchantableTraitVM x) => x.ItemTrait.ItemTraitStringId == trait.ItemTraitStringId);
							if (!flag4)
							{
								this.Traits.Add(new EnchantableTraitVM(trait, new Action<EnchantableTraitVM, bool>(this.OnTraitSelected)));
							}
						}
					}
				}
			}
			foreach (EnchantingIngredientVM enchantingIngredientVM in this.Ingredients)
			{
				enchantingIngredientVM.ResetPendingAmount();
			}
			TORArtisanDistrictCampaignBehavior instance = TORArtisanDistrictCampaignBehavior.Instance;
			TorItemBeingCraftedData torItemBeingCraftedData = new TorItemBeingCraftedData();
			torItemBeingCraftedData.EquipmentElement = item.Item;
			torItemBeingCraftedData.ItemTraits = this.SelectedTraits.Select((EnchantableTraitVM x) => x.ItemTrait).ToList<ItemTrait>();
			instance.ItemBeingCrafted = torItemBeingCraftedData;
			this.ItemTableau.FillFrom(item.Item);
			this.IsPreviewEnabled = true;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000A7E0C File Offset: 0x000A600C
		private void ExecuteEnchant()
		{
			bool flag = this.Traits.Count <= 0;
			if (flag)
			{
				InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_no_blueprints_text", "You don't know any enchantment blueprints.", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
			}
			else
			{
				bool flag2 = this.SelectedTraits.Count == 0;
				if (flag2)
				{
					InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_no_traits_selected_text", "No traits are selected.", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
				}
				else
				{
					bool flag3 = this.Ingredients.Any((EnchantingIngredientVM x) => Math.Abs(x.PendingAmount) > x.CurrentAmount);
					if (flag3)
					{
						InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_missing_ingredients_text", "Missing ingredients.", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
					}
					else
					{
						ItemObject item = this._selectedItem.Item.Item;
						ItemModifier modifier = this._selectedItem.Item.ItemModifier;
						InformationManager.ShowTextInquiry(new TextInquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_enter_name_text", "Enter name for your enchanted item", false), true, true, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), delegate(string name)
						{
							this.CreateNewItem(name, item, modifier);
						}, delegate
						{
							InformationManager.HideInquiry();
						}, false, null, "", ""), false, false);
					}
				}
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000A8038 File Offset: 0x000A6238
		private void CreateNewItem(string newItemName, ItemObject item, ItemModifier modifier)
		{
			List<string> list = this._selectedTraits.Select((EnchantableTraitVM x) => x.ItemTrait.ItemTraitStringId).ToList<string>();
			ItemObject itemObject = EnchantmentHelper.CreateEnchantedItem(item, list, newItemName, true, modifier);
			bool flag = itemObject == null;
			if (flag)
			{
				InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_failed_text", "Enchanting failed.", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
			}
			else
			{
				EquipmentElement equipmentElement = new EquipmentElement(item, modifier, null, false);
				EquipmentElement equipmentElement2 = new EquipmentElement(itemObject, modifier, null, false);
				MobileParty.MainParty.ItemRoster.AddToCounts(equipmentElement2, 1);
				InformationManager.ShowInquiry(new InquiryData(TORTextHelper.GetText("tor_enchanting_title_text", "Enchanting", false), TORTextHelper.GetText("tor_enchanting_success_text", "Enchanting successful. Item was added to inventory.", false), true, false, TORTextHelper.GetText("tor_inquiry_ok_text", "OK", false), null, null, null, "", 0f, null, null, null), true, false);
				MobileParty.MainParty.ItemRoster.AddToCounts(equipmentElement, -1);
				foreach (EnchantingIngredientVM enchantingIngredientVM in this.Ingredients.Where((EnchantingIngredientVM x) => x.PendingAmount != 0))
				{
					MobileParty.MainParty.ItemRoster.AddToCounts(enchantingIngredientVM.Item, enchantingIngredientVM.PendingAmount);
				}
				this.RefreshValues();
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000A81F8 File Offset: 0x000A63F8
		private void ExecuteClose()
		{
			TORArtisanDistrictCampaignBehavior.Instance.ItemBeingCrafted = null;
			this._closeAction();
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x000A8213 File Offset: 0x000A6413
		// (set) Token: 0x06001286 RID: 4742 RVA: 0x000A821C File Offset: 0x000A641C
		[DataSourceProperty]
		public MBBindingList<EnchantableItemVM> Items
		{
			get
			{
				return this._items;
			}
			set
			{
				bool flag = this._items != value;
				if (flag)
				{
					this._items = value;
					base.OnPropertyChangedWithValue<MBBindingList<EnchantableItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x000A8250 File Offset: 0x000A6450
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x000A8258 File Offset: 0x000A6458
		[DataSourceProperty]
		public MBBindingList<EnchantingIngredientVM> Ingredients
		{
			get
			{
				return this._ingredients;
			}
			set
			{
				bool flag = this._ingredients != value;
				if (flag)
				{
					this._ingredients = value;
					base.OnPropertyChangedWithValue<MBBindingList<EnchantingIngredientVM>>(value, "Ingredients");
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x000A828C File Offset: 0x000A648C
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x000A8294 File Offset: 0x000A6494
		[DataSourceProperty]
		public EnchantableItemVM SelectedItem
		{
			get
			{
				return this._selectedItem;
			}
			set
			{
				bool flag = this._selectedItem != value;
				if (flag)
				{
					this._selectedItem = value;
					base.OnPropertyChangedWithValue<EnchantableItemVM>(value, "SelectedItem");
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x000A82C8 File Offset: 0x000A64C8
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x000A82D0 File Offset: 0x000A64D0
		[DataSourceProperty]
		public EnchantingItemTableauVM ItemTableau
		{
			get
			{
				return this._itemTableau;
			}
			set
			{
				bool flag = this._itemTableau != value;
				if (flag)
				{
					this._itemTableau = value;
					base.OnPropertyChangedWithValue<EnchantingItemTableauVM>(value, "ItemTableau");
				}
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x000A8304 File Offset: 0x000A6504
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x000A830C File Offset: 0x000A650C
		[DataSourceProperty]
		public bool IsPreviewEnabled
		{
			get
			{
				return this._isPreviewEnabled;
			}
			set
			{
				bool flag = this._isPreviewEnabled != value;
				if (flag)
				{
					this._isPreviewEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsPreviewEnabled");
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000A8340 File Offset: 0x000A6540
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x000A8348 File Offset: 0x000A6548
		[DataSourceProperty]
		public MBBindingList<EnchantableTraitVM> Traits
		{
			get
			{
				return this._traits;
			}
			set
			{
				bool flag = this._traits != value;
				if (flag)
				{
					this._traits = value;
					base.OnPropertyChangedWithValue<MBBindingList<EnchantableTraitVM>>(value, "Traits");
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x000A837C File Offset: 0x000A657C
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x000A8384 File Offset: 0x000A6584
		[DataSourceProperty]
		public MBBindingList<EnchantableTraitVM> SelectedTraits
		{
			get
			{
				return this._selectedTraits;
			}
			set
			{
				bool flag = this._selectedTraits != value;
				if (flag)
				{
					this._selectedTraits = value;
					base.OnPropertyChangedWithValue<MBBindingList<EnchantableTraitVM>>(value, "SelectedTraits");
				}
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x000A83B8 File Offset: 0x000A65B8
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x000A83C0 File Offset: 0x000A65C0
		[DataSourceProperty]
		public string ScreenTitle
		{
			get
			{
				return this._screenTitle;
			}
			set
			{
				bool flag = this._screenTitle != value;
				if (flag)
				{
					this._screenTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "ScreenTitle");
				}
			}
		}

		// Token: 0x04000A65 RID: 2661
		private readonly Action _closeAction;

		// Token: 0x04000A66 RID: 2662
		private MBBindingList<EnchantableItemVM> _items = new MBBindingList<EnchantableItemVM>();

		// Token: 0x04000A67 RID: 2663
		private EnchantableItemVM _selectedItem;

		// Token: 0x04000A68 RID: 2664
		private EnchantingItemTableauVM _itemTableau;

		// Token: 0x04000A69 RID: 2665
		private bool _isPreviewEnabled;

		// Token: 0x04000A6A RID: 2666
		private string _screenTitle;

		// Token: 0x04000A6B RID: 2667
		private MBBindingList<EnchantableTraitVM> _traits = new MBBindingList<EnchantableTraitVM>();

		// Token: 0x04000A6C RID: 2668
		private MBBindingList<EnchantableTraitVM> _selectedTraits = new MBBindingList<EnchantableTraitVM>();

		// Token: 0x04000A6D RID: 2669
		private MBBindingList<EnchantingIngredientVM> _ingredients = new MBBindingList<EnchantingIngredientVM>();
	}
}
