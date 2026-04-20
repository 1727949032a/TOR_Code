using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200000F RID: 15
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class CompilerFeatureRequiredAttribute : Attribute
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000285B File Offset: 0x00000A5B
		public CompilerFeatureRequiredAttribute(string featureName)
		{
			this.FeatureName = featureName;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000286C File Offset: 0x00000A6C
		public string FeatureName { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002874 File Offset: 0x00000A74
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000287C File Offset: 0x00000A7C
		public bool IsOptional { get; set; }

		// Token: 0x04000013 RID: 19
		public const string RefStructs = "RefStructs";

		// Token: 0x04000014 RID: 20
		public const string RequiredMembers = "RequiredMembers";
	}
}
