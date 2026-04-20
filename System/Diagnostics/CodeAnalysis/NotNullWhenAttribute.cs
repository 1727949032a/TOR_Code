using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x02000025 RID: 37
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class NotNullWhenAttribute : Attribute
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00002A4C File Offset: 0x00000C4C
		public NotNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002A5D File Offset: 0x00000C5D
		public bool ReturnValue { get; }
	}
}
