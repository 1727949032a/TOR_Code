using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TOR_Core.Items;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021C RID: 540
	public class EnchantingIngredientVM : ViewModel
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x000A6F58 File Offset: 0x000A5158
		public ItemObject Item
		{
			get
			{
				return this._ingredient;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x000A6F60 File Offset: 0x000A5160
		public TorTradeGoodType IngredientType
		{
			get
			{
				return this._torTradeGoodType;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x000A6F68 File Offset: 0x000A5168
		public int CurrentAmount
		{
			get
			{
				return this._currentAmount;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x000A6F70 File Offset: 0x000A5170
		public int PendingAmount
		{
			get
			{
				return this._pendingAmount;
			}
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000A6F78 File Offset: 0x000A5178
		public EnchantingIngredientVM(TorTradeGoodType ingredientType, ItemObject itemObject, int amount)
		{
			this._ingredient = itemObject;
			this._torTradeGoodType = ingredientType;
			this.IngredientName = this.Item.Name.ToString();
			this.IngredientId = this.Item.StringId;
			this._currentAmount = amount;
			this.CurrentAmountText = this._currentAmount.ToString();
			this._pendingAmount = 0;
			this.PendingAmountText = this._pendingAmount.ToString();
			this.IngredientTooltip = new BasicTooltipViewModel(new Func<string>(this.GetHintText));
			this.RefreshValues();
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x000A7028 File Offset: 0x000A5228
		public override void RefreshValues()
		{
			bool flag = this._currentAmount <= 0;
			if (flag)
			{
				this.CurrentAmountText = " ";
			}
			bool flag2 = this._pendingAmount >= 0;
			if (flag2)
			{
				this.PendingAmountText = " ";
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x000A706E File Offset: 0x000A526E
		public void AddCurrentAmount(int amount)
		{
			this._currentAmount += amount;
			this.CurrentAmountText = this._currentAmount.ToString();
			this.RefreshValues();
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000A7098 File Offset: 0x000A5298
		public void AddPendingAmount(int amount)
		{
			this._pendingAmount += amount;
			this.PendingAmountText = this._pendingAmount.ToString();
			this.RefreshValues();
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x000A70C2 File Offset: 0x000A52C2
		private string GetHintText()
		{
			return this.Item.Name.ToString();
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000A70D4 File Offset: 0x000A52D4
		internal void ResetPendingAmount()
		{
			this._pendingAmount = 0;
			this.PendingAmountText = this._pendingAmount.ToString();
			this.RefreshValues();
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x000A70F7 File Offset: 0x000A52F7
		// (set) Token: 0x0600125D RID: 4701 RVA: 0x000A7100 File Offset: 0x000A5300
		[DataSourceProperty]
		public string TextureProviderName
		{
			get
			{
				return this._itemImageTextureProviderName;
			}
			set
			{
				bool flag = this._itemImageTextureProviderName != value;
				if (flag)
				{
					this._itemImageTextureProviderName = value;
					base.OnPropertyChangedWithValue<string>(value, "TextureProviderName");
				}
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x000A7134 File Offset: 0x000A5334
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x000A713C File Offset: 0x000A533C
		[DataSourceProperty]
		public string IngredientName
		{
			get
			{
				return this._ingredientName;
			}
			set
			{
				bool flag = this._ingredientName != value;
				if (flag)
				{
					this._ingredientName = value;
					base.OnPropertyChangedWithValue<string>(value, "IngredientName");
				}
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x000A7170 File Offset: 0x000A5370
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x000A7178 File Offset: 0x000A5378
		[DataSourceProperty]
		public string IngredientId
		{
			get
			{
				return this._ingredientId;
			}
			set
			{
				bool flag = this._ingredientId != value;
				if (flag)
				{
					this._ingredientId = value;
					base.OnPropertyChangedWithValue<string>(value, "IngredientId");
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x000A71AC File Offset: 0x000A53AC
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x000A71B4 File Offset: 0x000A53B4
		[DataSourceProperty]
		public string CurrentAmountText
		{
			get
			{
				return this._currentAmountString;
			}
			set
			{
				bool flag = this._currentAmountString != value;
				if (flag)
				{
					this._currentAmountString = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentAmountText");
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x000A71E8 File Offset: 0x000A53E8
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x000A71F0 File Offset: 0x000A53F0
		[DataSourceProperty]
		public string PendingAmountText
		{
			get
			{
				return this._pendingAmountString;
			}
			set
			{
				bool flag = this._pendingAmountString != value;
				if (flag)
				{
					this._pendingAmountString = value;
					base.OnPropertyChangedWithValue<string>(value, "PendingAmountText");
				}
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x000A7224 File Offset: 0x000A5424
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x000A722C File Offset: 0x000A542C
		[DataSourceProperty]
		public BasicTooltipViewModel IngredientTooltip
		{
			get
			{
				return this._ingredientTooltip;
			}
			set
			{
				bool flag = this._ingredientTooltip != value;
				if (flag)
				{
					this._ingredientTooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "IngredientTooltip");
				}
			}
		}

		// Token: 0x04000A54 RID: 2644
		private readonly ItemObject _ingredient;

		// Token: 0x04000A55 RID: 2645
		private string _ingredientName;

		// Token: 0x04000A56 RID: 2646
		private string _ingredientId;

		// Token: 0x04000A57 RID: 2647
		private int _currentAmount;

		// Token: 0x04000A58 RID: 2648
		private int _pendingAmount;

		// Token: 0x04000A59 RID: 2649
		private string _currentAmountString;

		// Token: 0x04000A5A RID: 2650
		private string _pendingAmountString;

		// Token: 0x04000A5B RID: 2651
		private BasicTooltipViewModel _ingredientTooltip;

		// Token: 0x04000A5C RID: 2652
		private readonly TorTradeGoodType _torTradeGoodType = TorTradeGoodType.Invalid;

		// Token: 0x04000A5D RID: 2653
		private string _itemImageTextureProviderName = "ItemImageTextureProvider";
	}
}
