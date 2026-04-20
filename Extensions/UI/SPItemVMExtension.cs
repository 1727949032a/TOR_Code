using System;
using Helpers;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TOR_Core.Items;
using TOR_Core.Items.InventoryUseScripts;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000191 RID: 401
	[ViewModelExtension(typeof(SPItemVM), "UpdateCanBeSlaughtered")]
	public class SPItemVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x0006EC94 File Offset: 0x0006CE94
		public SPItemVMExtension(ViewModel vm)
			: base(vm)
		{
			if (SPItemVMExtension._sharedUseHint == null)
			{
				SPItemVMExtension._sharedUseHint = new HintViewModel(TORTextHelper.GetTextObject("tor_item_hint_use", "Use Item", false), null);
			}
			this._useHint = SPItemVMExtension._sharedUseHint;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0006ECCC File Offset: 0x0006CECC
		public override void RefreshValues()
		{
			ItemObject item = ((SPItemVM)this._vm).ItemRosterElement.EquipmentElement.Item;
			this.IsUsableItem = item.IsInventoryUsable() && InventoryScreenHelper.GetActiveInventoryState().InventoryMode == InventoryScreenHelper.InventoryMode.Default;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0006ED18 File Offset: 0x0006CF18
		private void ExecuteUseItem()
		{
			ItemObject item = ((SPItemVM)this._vm).ItemRosterElement.EquipmentElement.Item;
			foreach (ItemTrait itemTrait in item.GetTraits())
			{
				bool flag = itemTrait.OnInventoryUseScript != null && !string.IsNullOrWhiteSpace(itemTrait.OnInventoryUseScript.InventoryScriptName) && itemTrait.OnInventoryUseScript.InventoryScriptName != "invalid";
				if (flag)
				{
					bool flag2 = itemTrait.OnInventoryUseScript.InventoryScriptArguments != null && itemTrait.OnInventoryUseScript.InventoryScriptArguments.Count > 0;
					object obj;
					if (flag2)
					{
						obj = Activator.CreateInstance(Type.GetType(itemTrait.OnInventoryUseScript.InventoryScriptName), new object[] { itemTrait.OnInventoryUseScript.InventoryScriptArguments.ToArray() });
					}
					else
					{
						obj = Activator.CreateInstance(Type.GetType(itemTrait.OnInventoryUseScript.InventoryScriptName));
					}
					BaseInventoryUseScript baseInventoryUseScript = obj as BaseInventoryUseScript;
					bool flag3 = baseInventoryUseScript != null;
					if (flag3)
					{
						baseInventoryUseScript.UseScript(MobileParty.MainParty, item);
					}
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0006EE6C File Offset: 0x0006D06C
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0006EE84 File Offset: 0x0006D084
		[DataSourceProperty]
		public HintViewModel UseHint
		{
			get
			{
				return this._useHint;
			}
			set
			{
				bool flag = value != this._useHint;
				if (flag)
				{
					this._useHint = value;
					this._vm.OnPropertyChangedWithValue<HintViewModel>(value, "UseHint");
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0006EEC0 File Offset: 0x0006D0C0
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0006EED8 File Offset: 0x0006D0D8
		[DataSourceProperty]
		public bool IsUsableItem
		{
			get
			{
				return this._isUsableItem;
			}
			set
			{
				bool flag = value != this._isUsableItem;
				if (flag)
				{
					this._isUsableItem = value;
					this._vm.OnPropertyChangedWithValue(value, "IsUsableItem");
				}
			}
		}

		// Token: 0x04000832 RID: 2098
		private static HintViewModel _sharedUseHint;

		// Token: 0x04000833 RID: 2099
		private HintViewModel _useHint;

		// Token: 0x04000834 RID: 2100
		private bool _isUsableItem;
	}
}
