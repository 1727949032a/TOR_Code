using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class MaybeNullWhenAttribute : Attribute
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002998 File Offset: 0x00000B98
		public MaybeNullWhenAttribute(bool returnValue)
		{
			this.ReturnValue = returnValue;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000029A8 File Offset: 0x00000BA8
		public bool ReturnValue { get; }
	}
}
