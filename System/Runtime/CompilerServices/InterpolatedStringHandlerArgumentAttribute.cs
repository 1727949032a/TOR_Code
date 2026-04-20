using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000010 RID: 16
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class InterpolatedStringHandlerArgumentAttribute : Attribute
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002885 File Offset: 0x00000A85
		public InterpolatedStringHandlerArgumentAttribute(string argument)
		{
			this.Arguments = new string[] { argument };
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000289F File Offset: 0x00000A9F
		public InterpolatedStringHandlerArgumentAttribute(params string[] arguments)
		{
			this.Arguments = arguments;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000028B0 File Offset: 0x00000AB0
		public string[] Arguments { get; }
	}
}
