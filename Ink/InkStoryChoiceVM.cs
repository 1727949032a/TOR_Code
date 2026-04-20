using System;
using TaleWorlds.Library;

namespace TOR_Core.Ink
{
	// Token: 0x020000EF RID: 239
	public class InkStoryChoiceVM : ViewModel
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x000318A0 File Offset: 0x0002FAA0
		public InkStoryChoiceVM(int choiceIndex, string choiceText, Action<int> onSelected)
		{
			this._index = choiceIndex;
			this._text = choiceText;
			this._onSelected = onSelected;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000318D4 File Offset: 0x0002FAD4
		private void ExecuteSelect()
		{
			bool flag = this._onSelected != null;
			if (flag)
			{
				this._onSelected(this._index);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00031904 File Offset: 0x0002FB04
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0003191C File Offset: 0x0002FB1C
		[DataSourceProperty]
		public string ChoiceText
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
					base.OnPropertyChangedWithValue<string>(value, "ChoiceText");
				}
			}
		}

		// Token: 0x040002A9 RID: 681
		private string _text = string.Empty;

		// Token: 0x040002AA RID: 682
		private int _index = 0;

		// Token: 0x040002AB RID: 683
		private Action<int> _onSelected;
	}
}
