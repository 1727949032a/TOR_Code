using System;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002DC RID: 732
	public interface ITemplate
	{
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600187F RID: 6271
		string StringID { get; }

		// Token: 0x06001880 RID: 6272
		ITemplate Clone(string newId);
	}
}
