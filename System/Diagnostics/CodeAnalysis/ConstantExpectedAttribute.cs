using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x0200001A RID: 26
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class ConstantExpectedAttribute : Attribute
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002910 File Offset: 0x00000B10
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002918 File Offset: 0x00000B18
		public object Min { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002921 File Offset: 0x00000B21
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002929 File Offset: 0x00000B29
		public object Max { get; set; }
	}
}
