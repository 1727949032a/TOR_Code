using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200019C RID: 412
	[ViewModelExtension(typeof(EncyclopediaUnitPageVM), "RefreshValues")]
	public class UnitEncyclopediaVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000C15 RID: 3093 RVA: 0x00071928 File Offset: 0x0006FB28
		public UnitEncyclopediaVMExtension(ViewModel vm)
			: base(vm)
		{
			this.RefreshValues();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0007193C File Offset: 0x0006FB3C
		public override void RefreshValues()
		{
			EncyclopediaUnitPageVM encyclopediaUnitPageVM = this._vm as EncyclopediaUnitPageVM;
			bool flag = this._characterObject == null;
			if (flag)
			{
				this._characterObject = encyclopediaUnitPageVM.Obj as CharacterObject;
			}
			bool flag2 = this._characterObject == null;
			if (!flag2)
			{
				List<TooltipProperty> extendedInfoList = this._characterObject.GetExtendedInfoToolTipText();
				bool flag3 = !extendedInfoList.IsEmpty<TooltipProperty>();
				if (flag3)
				{
					this.ExtendedInfoHint = new BasicTooltipViewModel(() => extendedInfoList);
				}
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000719C8 File Offset: 0x0006FBC8
		public CharacterObject GetCharacterObject()
		{
			return this._characterObject;
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x000719E0 File Offset: 0x0006FBE0
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x000719E8 File Offset: 0x0006FBE8
		[DataSourceProperty]
		public BasicTooltipViewModel ExtendedInfoHint
		{
			get
			{
				return this._extendedInfoHint;
			}
			set
			{
				bool flag = value == this._extendedInfoHint;
				if (!flag)
				{
					this._extendedInfoHint = value;
					this._vm.OnPropertyChangedWithValue<string>("ExtendedInfoHint", "ExtendedInfoHint");
				}
			}
		}

		// Token: 0x04000869 RID: 2153
		private CharacterObject _characterObject;

		// Token: 0x0400086A RID: 2154
		private BasicTooltipViewModel _extendedInfoHint;
	}
}
