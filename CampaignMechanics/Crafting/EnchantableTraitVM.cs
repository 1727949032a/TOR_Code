using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.Items;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021B RID: 539
	public class EnchantableTraitVM : ViewModel
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x000A6D38 File Offset: 0x000A4F38
		public ItemTrait ItemTrait
		{
			get
			{
				return this._trait;
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x000A6D40 File Offset: 0x000A4F40
		public EnchantableTraitVM(ItemTrait trait, Action<EnchantableTraitVM, bool> onSelected)
		{
			this._trait = trait;
			this._onSelected = onSelected;
			this.IsSelected = false;
			this.TraitName = trait.ItemTraitName;
			this.IconName = trait.IconName;
			this.ItemTraitDescriptionHint = new BasicTooltipViewModel(new Func<string>(this.GetHintText));
			this.ItemTraitDescription = new TextObject(trait.ItemTraitDescription, null).ToString();
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x000A6DB5 File Offset: 0x000A4FB5
		private string GetHintText()
		{
			return string.IsNullOrEmpty(this._trait.ItemTraitDescription) ? "No description available." : this._trait.ItemTraitDescription;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000A6DDB File Offset: 0x000A4FDB
		private void ExecuteSelectTrait()
		{
			this.IsSelected = !this.IsSelected;
			Action<EnchantableTraitVM, bool> onSelected = this._onSelected;
			if (onSelected != null)
			{
				onSelected(this, this.IsSelected);
			}
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000A6E07 File Offset: 0x000A5007
		public void DeselectTrait()
		{
			this.IsSelected = false;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x000A6E12 File Offset: 0x000A5012
		public override void OnFinalize()
		{
			base.OnFinalize();
			this._trait = null;
			this._onSelected = null;
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x000A6E2A File Offset: 0x000A502A
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x000A6E34 File Offset: 0x000A5034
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

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x000A6E68 File Offset: 0x000A5068
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x000A6E70 File Offset: 0x000A5070
		[DataSourceProperty]
		public string TraitName
		{
			get
			{
				return this._traitName;
			}
			set
			{
				bool flag = this._traitName != value;
				if (flag)
				{
					this._traitName = value;
					base.OnPropertyChangedWithValue<string>(value, "TraitName");
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x000A6EA4 File Offset: 0x000A50A4
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x000A6EAC File Offset: 0x000A50AC
		[DataSourceProperty]
		public string IconName
		{
			get
			{
				return this._iconName;
			}
			set
			{
				bool flag = this._iconName != value;
				if (flag)
				{
					this._iconName = value;
					base.OnPropertyChangedWithValue<string>(value, "IconName");
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x000A6EE0 File Offset: 0x000A50E0
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x000A6EE8 File Offset: 0x000A50E8
		[DataSourceProperty]
		public BasicTooltipViewModel ItemTraitDescriptionHint
		{
			get
			{
				return this._itemTraitDescriptionHint;
			}
			set
			{
				bool flag = this._itemTraitDescriptionHint != value;
				if (flag)
				{
					this._itemTraitDescriptionHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "ItemTraitDescriptionHint");
				}
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x000A6F1C File Offset: 0x000A511C
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x000A6F24 File Offset: 0x000A5124
		[DataSourceProperty]
		public string ItemTraitDescription
		{
			get
			{
				return this._itemTraitDescription;
			}
			set
			{
				bool flag = this._itemTraitDescription != value;
				if (flag)
				{
					this._itemTraitDescription = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemTraitDescription");
				}
			}
		}

		// Token: 0x04000A4D RID: 2637
		private bool _isSelected;

		// Token: 0x04000A4E RID: 2638
		private ItemTrait _trait;

		// Token: 0x04000A4F RID: 2639
		private string _traitName;

		// Token: 0x04000A50 RID: 2640
		private BasicTooltipViewModel _itemTraitDescriptionHint;

		// Token: 0x04000A51 RID: 2641
		private string _itemTraitDescription;

		// Token: 0x04000A52 RID: 2642
		private Action<EnchantableTraitVM, bool> _onSelected;

		// Token: 0x04000A53 RID: 2643
		private string _iconName;
	}
}
