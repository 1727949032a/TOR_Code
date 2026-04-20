using System;
using System.Linq;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TOR_Core.Items
{
	// Token: 0x020000C3 RID: 195
	public class TorItemTraitVM : ViewModel
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x0002CEBC File Offset: 0x0002B0BC
		public TorItemTraitVM(string traitId)
		{
			ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait t) => t.ItemTraitStringId == traitId);
			bool flag = itemTrait == null;
			if (flag)
			{
				this._hintText = new HintViewModel(new TextObject("No itemtrait with id: " + traitId + " exists.", null), null);
				this._icon = "<img src=\"winds_icon_45\"/>";
			}
			else
			{
				this._hintText = new HintViewModel(new TextObject(itemTrait.ItemTraitDescription, null), null);
				this._icon = "<img src=\"" + itemTrait.IconName + "\"/>";
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002CF68 File Offset: 0x0002B168
		private TorItemTraitVM()
		{
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0002CF74 File Offset: 0x0002B174
		public static TorItemTraitVM CreateDamageOnlyTraitVM()
		{
			return new TorItemTraitVM
			{
				_hintText = new HintViewModel(new TextObject("{=str_tor_item_trait_default_elemental_damage}This item deals elemental damage.", null), null),
				_icon = "<img src=\"winds_icon_45\"/>"
			};
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0002CFB0 File Offset: 0x0002B1B0
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0002CFC8 File Offset: 0x0002B1C8
		[DataSourceProperty]
		public HintViewModel Hint
		{
			get
			{
				return this._hintText;
			}
			set
			{
				bool flag = value != this._hintText;
				if (flag)
				{
					this._hintText = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0002CFFC File Offset: 0x0002B1FC
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0002D014 File Offset: 0x0002B214
		[DataSourceProperty]
		public string Icon
		{
			get
			{
				return this._icon;
			}
			set
			{
				bool flag = value != this._icon;
				if (flag)
				{
					this._icon = value;
					base.OnPropertyChangedWithValue<string>(value, "Icon");
				}
			}
		}

		// Token: 0x04000284 RID: 644
		private HintViewModel _hintText;

		// Token: 0x04000285 RID: 645
		private string _icon;
	}
}
