using System;
using TaleWorlds.Library;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000190 RID: 400
	public class PendingResourceCostVM : ViewModel
	{
		// Token: 0x06000B9D RID: 2973 RVA: 0x0006EC35 File Offset: 0x0006CE35
		public PendingResourceCostVM(string text)
		{
			this._text = text;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0006EC48 File Offset: 0x0006CE48
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0006EC60 File Offset: 0x0006CE60
		[DataSourceProperty]
		public string PendingResourceText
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
					base.OnPropertyChangedWithValue<string>(value, "PendingResourceText");
				}
			}
		}

		// Token: 0x04000831 RID: 2097
		private string _text;
	}
}
