using System;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200023C RID: 572
	public class FocusIconVM : ViewModel
	{
		// Token: 0x060013A0 RID: 5024 RVA: 0x000B1D48 File Offset: 0x000AFF48
		public FocusIconVM(bool isOld, bool isNew)
		{
			this._isOld = isOld;
			this._isNew = isNew;
			this._isRemoved = false;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x000B1D67 File Offset: 0x000AFF67
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x000B1D70 File Offset: 0x000AFF70
		[DataSourceProperty]
		public bool IsOld
		{
			get
			{
				return this._isOld;
			}
			set
			{
				bool flag = this._isOld != value;
				if (flag)
				{
					this._isOld = value;
					base.OnPropertyChangedWithValue(value, "IsOld");
				}
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x000B1DA4 File Offset: 0x000AFFA4
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x000B1DAC File Offset: 0x000AFFAC
		[DataSourceProperty]
		public bool IsNew
		{
			get
			{
				return this._isNew;
			}
			set
			{
				bool flag = this._isNew != value;
				if (flag)
				{
					this._isNew = value;
					base.OnPropertyChangedWithValue(value, "IsNew");
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x000B1DE0 File Offset: 0x000AFFE0
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x000B1DE8 File Offset: 0x000AFFE8
		[DataSourceProperty]
		public bool IsRemoved
		{
			get
			{
				return this._isRemoved;
			}
			set
			{
				bool flag = this._isRemoved != value;
				if (flag)
				{
					this._isRemoved = value;
					base.OnPropertyChangedWithValue(value, "IsRemoved");
				}
			}
		}

		// Token: 0x04000AE2 RID: 2786
		private bool _isOld;

		// Token: 0x04000AE3 RID: 2787
		private bool _isNew;

		// Token: 0x04000AE4 RID: 2788
		private bool _isRemoved;
	}
}
