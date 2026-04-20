using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000009 RID: 9
	[ExcludeFromCodeCoverage]
	internal readonly struct Index : IEquatable<Index>
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002444 File Offset: 0x00000644
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Index(int value, bool fromEnd = false)
		{
			bool flag = value < 0;
			if (flag)
			{
				Index.ThrowHelper.ThrowValueArgumentOutOfRange_NeedNonNegNumException();
			}
			if (fromEnd)
			{
				this._value = ~value;
			}
			else
			{
				this._value = value;
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002478 File Offset: 0x00000678
		private Index(int value)
		{
			this._value = value;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002482 File Offset: 0x00000682
		public static Index Start
		{
			get
			{
				return new Index(0);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000248A File Offset: 0x0000068A
		public static Index End
		{
			get
			{
				return new Index(-1);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002494 File Offset: 0x00000694
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Index FromStart(int value)
		{
			bool flag = value < 0;
			if (flag)
			{
				Index.ThrowHelper.ThrowValueArgumentOutOfRange_NeedNonNegNumException();
			}
			return new Index(value);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000024BC File Offset: 0x000006BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Index FromEnd(int value)
		{
			bool flag = value < 0;
			if (flag)
			{
				Index.ThrowHelper.ThrowValueArgumentOutOfRange_NeedNonNegNumException();
			}
			return new Index(~value);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000024E8 File Offset: 0x000006E8
		public int Value
		{
			get
			{
				bool flag = this._value < 0;
				int num;
				if (flag)
				{
					num = ~this._value;
				}
				else
				{
					num = this._value;
				}
				return num;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002517 File Offset: 0x00000717
		public bool IsFromEnd
		{
			get
			{
				return this._value < 0;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002524 File Offset: 0x00000724
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetOffset(int length)
		{
			int num = this._value;
			bool isFromEnd = this.IsFromEnd;
			if (isFromEnd)
			{
				num += length + 1;
			}
			return num;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002550 File Offset: 0x00000750
		[NullableContext(2)]
		public override bool Equals([NotNullWhen(true)] object value)
		{
			return value is Index && this._value == ((Index)value)._value;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002570 File Offset: 0x00000770
		public bool Equals(Index other)
		{
			return this._value == other._value;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002580 File Offset: 0x00000780
		public override int GetHashCode()
		{
			return this._value;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002588 File Offset: 0x00000788
		public static implicit operator Index(int value)
		{
			return Index.FromStart(value);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002590 File Offset: 0x00000790
		[NullableContext(1)]
		public override string ToString()
		{
			bool isFromEnd = this.IsFromEnd;
			string text;
			if (isFromEnd)
			{
				text = this.ToStringFromEnd();
			}
			else
			{
				text = ((uint)this.Value).ToString();
			}
			return text;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000025C4 File Offset: 0x000007C4
		[NullableContext(1)]
		private string ToStringFromEnd()
		{
			return "^" + this.Value.ToString();
		}

		// Token: 0x04000008 RID: 8
		private readonly int _value;

		// Token: 0x02000331 RID: 817
		private static class ThrowHelper
		{
			// Token: 0x06001AC5 RID: 6853 RVA: 0x000DE725 File Offset: 0x000DC925
			[DoesNotReturn]
			public static void ThrowValueArgumentOutOfRange_NeedNonNegNumException()
			{
				throw new ArgumentOutOfRangeException("value", "Non-negative number required.");
			}
		}
	}
}
