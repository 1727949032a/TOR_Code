using System;

namespace TOR_Core.Items
{
	// Token: 0x020000BD RID: 189
	public class TORInvalidItemTraitException : Exception
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x0002B950 File Offset: 0x00029B50
		public TORInvalidItemTraitException(string reason)
			: base(reason)
		{
		}
	}
}
