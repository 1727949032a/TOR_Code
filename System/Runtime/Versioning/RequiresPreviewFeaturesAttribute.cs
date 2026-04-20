using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Runtime.Versioning
{
	// Token: 0x0200000B RID: 11
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class RequiresPreviewFeaturesAttribute : Attribute
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000027CE File Offset: 0x000009CE
		public RequiresPreviewFeaturesAttribute()
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000027D8 File Offset: 0x000009D8
		public RequiresPreviewFeaturesAttribute(string message)
		{
			this.Message = message;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000027E9 File Offset: 0x000009E9
		public string Message { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000027F1 File Offset: 0x000009F1
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000027F9 File Offset: 0x000009F9
		public string Url { get; set; }
	}
}
