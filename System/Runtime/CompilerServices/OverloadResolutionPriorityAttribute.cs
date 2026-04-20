using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000014 RID: 20
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class OverloadResolutionPriorityAttribute : Attribute
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000028CA File Offset: 0x00000ACA
		public OverloadResolutionPriorityAttribute(int priority)
		{
			this.Priority = priority;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000028DB File Offset: 0x00000ADB
		public int Priority { get; }
	}
}
