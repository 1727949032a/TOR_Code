using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x0200001E RID: 30
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class ExperimentalAttribute : Attribute
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002965 File Offset: 0x00000B65
		public ExperimentalAttribute(string diagnosticId)
		{
			this.DiagnosticId = diagnosticId;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002976 File Offset: 0x00000B76
		public string DiagnosticId { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000297E File Offset: 0x00000B7E
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002986 File Offset: 0x00000B86
		[Nullable(2)]
		public string UrlFormat
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}
	}
}
