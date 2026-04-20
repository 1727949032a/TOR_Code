using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200000E RID: 14
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class CollectionBuilderAttribute : Attribute
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00002833 File Offset: 0x00000A33
		public CollectionBuilderAttribute(Type builderType, string methodName)
		{
			this.BuilderType = builderType;
			this.MethodName = methodName;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000284B File Offset: 0x00000A4B
		public Type BuilderType { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002853 File Offset: 0x00000A53
		public string MethodName { get; }
	}
}
