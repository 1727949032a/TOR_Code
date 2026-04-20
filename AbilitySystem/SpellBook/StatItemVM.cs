using System;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F5 RID: 757
	public class StatItemVM : ViewModel
	{
		// Token: 0x060019A4 RID: 6564 RVA: 0x000D72F8 File Offset: 0x000D54F8
		public StatItemVM(string labeltxt, string valuetxt)
		{
			this._lbl = labeltxt;
			this._value = valuetxt;
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000D7310 File Offset: 0x000D5510
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x000D7328 File Offset: 0x000D5528
		[DataSourceProperty]
		public string Label
		{
			get
			{
				return this._lbl;
			}
			set
			{
				bool flag = value != this._lbl;
				if (flag)
				{
					this._lbl = value;
					base.OnPropertyChangedWithValue<string>(value, "Label");
				}
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x000D735C File Offset: 0x000D555C
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x000D7374 File Offset: 0x000D5574
		[DataSourceProperty]
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				bool flag = value != this._value;
				if (flag)
				{
					this._value = value;
					base.OnPropertyChangedWithValue<string>(value, "Value");
				}
			}
		}

		// Token: 0x04000DD8 RID: 3544
		private string _lbl;

		// Token: 0x04000DD9 RID: 3545
		private string _value;
	}
}
