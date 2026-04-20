using System;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x0200019D RID: 413
	public class ViewModelExtensionAttribute : Attribute
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00071A22 File Offset: 0x0006FC22
		public Type BaseType { get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00071A2A File Offset: 0x0006FC2A
		public string RefreshMethodName { get; }

		// Token: 0x06000C1C RID: 3100 RVA: 0x00071A32 File Offset: 0x0006FC32
		public ViewModelExtensionAttribute(Type type, string refreshMethodName = "RefreshValues")
		{
			this.BaseType = type;
			this.RefreshMethodName = refreshMethodName;
		}
	}
}
