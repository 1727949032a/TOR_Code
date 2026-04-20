using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x0200001D RID: 29
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class DoesNotReturnIfAttribute : Attribute
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000294D File Offset: 0x00000B4D
		public DoesNotReturnIfAttribute(bool parameterValue)
		{
			this.ParameterValue = parameterValue;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000295D File Offset: 0x00000B5D
		public bool ParameterValue { get; }
	}
}
