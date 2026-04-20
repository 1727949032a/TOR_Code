using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x02000133 RID: 307
	public class CareerAbilityEffectVM : ViewModel
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x00042537 File Offset: 0x00040737
		public CareerAbilityEffectVM(TextObject text)
		{
			this._text = text.ToString();
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00042550 File Offset: 0x00040750
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00042568 File Offset: 0x00040768
		[DataSourceProperty]
		public string LineText
		{
			get
			{
				return this._text;
			}
			set
			{
				bool flag = value != this._text;
				if (flag)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "LineText");
				}
			}
		}

		// Token: 0x04000406 RID: 1030
		private string _text;
	}
}
