using System;
using TaleWorlds.Library;
using TOR_Core.Extensions.UI;

namespace TOR_Core.Extensions
{
	// Token: 0x02000182 RID: 386
	public static class ViewModelExtensions
	{
		// Token: 0x06000B23 RID: 2851 RVA: 0x0006C524 File Offset: 0x0006A724
		public static bool HasExtensionType(this ViewModel model)
		{
			bool flag = model == null;
			return !flag && ViewModelExtensionManager.Instance.HasViewModelExtensionType(model);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0006C550 File Offset: 0x0006A750
		public static Type GetExtensionType(this ViewModel model)
		{
			bool flag = model == null;
			Type type;
			if (flag)
			{
				type = null;
			}
			else
			{
				type = ViewModelExtensionManager.Instance.GetExtensionType(model);
			}
			return type;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0006C57C File Offset: 0x0006A77C
		public static IViewModelExtension GetExtensionInstance(this ViewModel model)
		{
			return ViewModelExtensionManager.Instance.GetExtensionInstance(model);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0006C59C File Offset: 0x0006A79C
		public static bool HasExtensionInstance(this ViewModel model)
		{
			return ViewModelExtensionManager.Instance.HasViewModelExtensionInstance(model);
		}
	}
}
