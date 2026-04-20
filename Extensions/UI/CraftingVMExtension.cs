using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.Refinement;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000197 RID: 407
	[ViewModelExtension(typeof(CraftingVM), "RefreshValues")]
	public class CraftingVMExtension : BaseViewModelExtension
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00070C8D File Offset: 0x0006EE8D
		public static CraftingVMExtension CurrentInstance
		{
			get
			{
				return CraftingVMExtension._currentInstance;
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00070CB2 File Offset: 0x0006EEB2
		public CraftingVMExtension(ViewModel vm)
			: base(vm)
		{
			CraftingVMExtension._currentInstance = this;
			this._refineAllHint = new BasicTooltipViewModel(() => TORTextHelper.GetText("tor_refine_all_hint", "Refine repeatedly until stamina or materials are exhausted", false).ToString());
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00070CF0 File Offset: 0x0006EEF0
		public override void OnFinalize()
		{
			bool flag = CraftingVMExtension._currentInstance == this;
			if (flag)
			{
				CraftingVMExtension._currentInstance = null;
			}
			base.OnFinalize();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00070D17 File Offset: 0x0006EF17
		public void TriggerUpdateAll()
		{
			MethodInfo updateAllMethod = CraftingVMExtension._updateAllMethod;
			if (updateAllMethod != null)
			{
				updateAllMethod.Invoke(this._vm, null);
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00070D34 File Offset: 0x0006EF34
		private RefinementVMExtension GetRefinementExtension()
		{
			CraftingVM craftingVM = (CraftingVM)this._vm;
			RefinementVM refinement = craftingVM.Refinement;
			return ((refinement != null) ? refinement.GetExtensionInstance() : null) as RefinementVMExtension;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00070D6A File Offset: 0x0006EF6A
		public void NotifyRefineAllPropertiesChanged()
		{
			this._vm.OnPropertyChanged("CanRefineAll");
			this._vm.OnPropertyChanged("RefineAllText");
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00070D8F File Offset: 0x0006EF8F
		private void ExecuteRefineAll()
		{
			RefinementVMExtension refinementExtension = this.GetRefinementExtension();
			if (refinementExtension != null)
			{
				refinementExtension.ExecuteRefineAllFromParent();
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00070DA4 File Offset: 0x0006EFA4
		[DataSourceProperty]
		public bool CanRefineAll
		{
			get
			{
				RefinementVMExtension refinementExtension = this.GetRefinementExtension();
				return refinementExtension != null && refinementExtension.CanRefineAll;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x00070DB8 File Offset: 0x0006EFB8
		[DataSourceProperty]
		public string RefineAllText
		{
			get
			{
				RefinementVMExtension refinementExtension = this.GetRefinementExtension();
				return ((refinementExtension != null) ? refinementExtension.RefineAllText : null) ?? "Refine All";
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00070DD5 File Offset: 0x0006EFD5
		[DataSourceProperty]
		public BasicTooltipViewModel RefineAllHint
		{
			get
			{
				return this._refineAllHint;
			}
		}

		// Token: 0x04000856 RID: 2134
		private static CraftingVMExtension _currentInstance;

		// Token: 0x04000857 RID: 2135
		private static readonly MethodInfo _updateAllMethod = typeof(CraftingVM).GetMethod("UpdateAll", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000858 RID: 2136
		private readonly BasicTooltipViewModel _refineAllHint;
	}
}
