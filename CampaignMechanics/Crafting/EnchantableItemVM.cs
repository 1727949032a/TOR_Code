using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021A RID: 538
	public class EnchantableItemVM : ViewModel
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000A6BA6 File Offset: 0x000A4DA6
		public EquipmentElement Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x000A6BB0 File Offset: 0x000A4DB0
		public EnchantableItemVM(EquipmentElement item, Action<EnchantableItemVM> onItemSelected)
		{
			this._item = item;
			this._onItemSelected = onItemSelected;
			this.ItemName = item.GetModifiedItemName().ToString();
			ItemObject item2 = item.Item;
			Clan playerClan = Clan.PlayerClan;
			this.ImageIdentifier = new ItemImageIdentifierVM(item2, (playerClan != null) ? playerClan.Banner.Serialize() : null);
			this.ImageIdentifier.RefreshValues();
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000A6C1C File Offset: 0x000A4E1C
		private void ExecuteSelectItem()
		{
			bool flag = !this.IsSelected;
			if (flag)
			{
				this.IsSelected = true;
				Action<EnchantableItemVM> onItemSelected = this._onItemSelected;
				if (onItemSelected != null)
				{
					onItemSelected(this);
				}
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000A6C54 File Offset: 0x000A4E54
		public void DeselectItem()
		{
			this.IsSelected = false;
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x000A6C5F File Offset: 0x000A4E5F
		public override void OnFinalize()
		{
			base.OnFinalize();
			this._item = default(EquipmentElement);
			this._imageIdentifier = null;
			this._onItemSelected = null;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x000A6C83 File Offset: 0x000A4E83
		// (set) Token: 0x0600123D RID: 4669 RVA: 0x000A6C8C File Offset: 0x000A4E8C
		[DataSourceProperty]
		public string ItemName
		{
			get
			{
				return this._itemName;
			}
			set
			{
				bool flag = this._itemName != value;
				if (flag)
				{
					this._itemName = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemName");
				}
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x000A6CC0 File Offset: 0x000A4EC0
		// (set) Token: 0x0600123F RID: 4671 RVA: 0x000A6CC8 File Offset: 0x000A4EC8
		[DataSourceProperty]
		public ImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				bool flag = this._imageIdentifier != value;
				if (flag)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x000A6CFC File Offset: 0x000A4EFC
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x000A6D04 File Offset: 0x000A4F04
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				bool flag = this._isSelected != value;
				if (flag)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x04000A48 RID: 2632
		private EquipmentElement _item;

		// Token: 0x04000A49 RID: 2633
		private string _itemName;

		// Token: 0x04000A4A RID: 2634
		private ImageIdentifierVM _imageIdentifier;

		// Token: 0x04000A4B RID: 2635
		private bool _isSelected;

		// Token: 0x04000A4C RID: 2636
		private Action<EnchantableItemVM> _onItemSelected;
	}
}
