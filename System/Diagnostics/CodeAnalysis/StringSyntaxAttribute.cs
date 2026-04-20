using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x02000027 RID: 39
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	[ExcludeFromCodeCoverage]
	internal sealed class StringSyntaxAttribute : Attribute
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00002A6E File Offset: 0x00000C6E
		public StringSyntaxAttribute(string syntax)
		{
			this.Syntax = syntax;
			this.Arguments = new object[0];
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002A8B File Offset: 0x00000C8B
		public StringSyntaxAttribute(string syntax, [Nullable(new byte[] { 1, 2 })] params object[] arguments)
		{
			this.Syntax = syntax;
			this.Arguments = arguments;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public string Syntax { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002AAB File Offset: 0x00000CAB
		[Nullable(new byte[] { 1, 2 })]
		public object[] Arguments
		{
			[return: Nullable(new byte[] { 1, 2 })]
			get;
		}

		// Token: 0x04000024 RID: 36
		public const string CompositeFormat = "CompositeFormat";

		// Token: 0x04000025 RID: 37
		public const string DateOnlyFormat = "DateOnlyFormat";

		// Token: 0x04000026 RID: 38
		public const string DateTimeFormat = "DateTimeFormat";

		// Token: 0x04000027 RID: 39
		public const string EnumFormat = "EnumFormat";

		// Token: 0x04000028 RID: 40
		public const string GuidFormat = "GuidFormat";

		// Token: 0x04000029 RID: 41
		public const string Json = "Json";

		// Token: 0x0400002A RID: 42
		public const string NumericFormat = "NumericFormat";

		// Token: 0x0400002B RID: 43
		public const string Regex = "Regex";

		// Token: 0x0400002C RID: 44
		public const string TimeOnlyFormat = "TimeOnlyFormat";

		// Token: 0x0400002D RID: 45
		public const string TimeSpanFormat = "TimeSpanFormat";

		// Token: 0x0400002E RID: 46
		public const string Uri = "Uri";

		// Token: 0x0400002F RID: 47
		public const string Xml = "Xml";
	}
}
