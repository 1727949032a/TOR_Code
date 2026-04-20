using System;
using TaleWorlds.Library;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002DA RID: 730
	public class AbilityRadialSelectionItem_VM : ViewModel
	{
		// Token: 0x0600186B RID: 6251 RVA: 0x000D3A39 File Offset: 0x000D1C39
		public AbilityRadialSelectionItem_VM(Ability ability, Action<Ability> onSelected)
		{
			this._ability = ability;
			this._spriteName = this._ability.Template.SpriteName;
			this._onSelected = onSelected;
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x000D3A68 File Offset: 0x000D1C68
		// (set) Token: 0x0600186D RID: 6253 RVA: 0x000D3A80 File Offset: 0x000D1C80
		[DataSourceProperty]
		public string SpriteName
		{
			get
			{
				return this._spriteName;
			}
			set
			{
				bool flag = value != this._spriteName;
				if (flag)
				{
					this._spriteName = value;
					base.OnPropertyChangedWithValue<string>(value, "SpriteName");
				}
			}
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x000D3AB4 File Offset: 0x000D1CB4
		public void OnSelected()
		{
			this._onSelected(this._ability);
		}

		// Token: 0x04000D0E RID: 3342
		private Ability _ability;

		// Token: 0x04000D0F RID: 3343
		private string _spriteName;

		// Token: 0x04000D10 RID: 3344
		private Action<Ability> _onSelected;
	}
}
