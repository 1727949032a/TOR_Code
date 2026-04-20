using System;
using TaleWorlds.Library;
using TOR_Core.Utilities;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002E6 RID: 742
	public class CareerAbilityHUD_VM : ViewModel
	{
		// Token: 0x060018F3 RID: 6387 RVA: 0x000D5274 File Offset: 0x000D3474
		public override void RefreshValues()
		{
			this.IsVisible = true;
			float num = this.CareerAbility.ChargeLevel;
			num *= 100f;
			this.ChargeLevel = Convert.ToInt32(num);
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x000D52AB File Offset: 0x000D34AB
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x000D52B3 File Offset: 0x000D34B3
		public CareerAbility CareerAbility { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x000D52BC File Offset: 0x000D34BC
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x000D52D4 File Offset: 0x000D34D4
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				bool flag = value != this._isVisible;
				if (flag)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000D5308 File Offset: 0x000D3508
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x000D5320 File Offset: 0x000D3520
		[DataSourceProperty]
		public int ChargeLevel
		{
			get
			{
				return this._chargeLevel;
			}
			set
			{
				bool flag = value != this._chargeLevel;
				if (flag)
				{
					this._chargeLevel = value;
					TORCommon.Say(this._chargeLevel.ToString() + "%");
					base.OnPropertyChangedWithValue(value, "ChargeLevel");
				}
			}
		}

		// Token: 0x04000D83 RID: 3459
		private bool _isVisible;

		// Token: 0x04000D84 RID: 3460
		private int _chargeLevel;
	}
}
