using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200000A RID: 10
	[ExcludeFromCodeCoverage]
	internal readonly struct Range : IEquatable<Range>
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000025EE File Offset: 0x000007EE
		public Index Start { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000025F6 File Offset: 0x000007F6
		public Index End { get; }

		// Token: 0x0600005D RID: 93 RVA: 0x000025FE File Offset: 0x000007FE
		public Range(Index start, Index end)
		{
			this.Start = start;
			this.End = end;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002610 File Offset: 0x00000810
		[NullableContext(2)]
		public override bool Equals([NotNullWhen(true)] object value)
		{
			if (value is Range)
			{
				Range range = (Range)value;
				if (range.Start.Equals(this.Start))
				{
					return range.End.Equals(this.End);
				}
			}
			return false;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000265C File Offset: 0x0000085C
		public bool Equals(Range other)
		{
			return other.Start.Equals(this.Start) && other.End.Equals(this.End);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002698 File Offset: 0x00000898
		public override int GetHashCode()
		{
			return Range.HashHelpers.Combine(this.Start.GetHashCode(), this.End.GetHashCode());
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000026D8 File Offset: 0x000008D8
		[NullableContext(1)]
		public override string ToString()
		{
			return this.Start.ToString() + ".." + this.End.ToString();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000271C File Offset: 0x0000091C
		public static Range StartAt(Index start)
		{
			return new Range(start, Index.End);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002729 File Offset: 0x00000929
		public static Range EndAt(Index end)
		{
			return new Range(Index.Start, end);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002736 File Offset: 0x00000936
		public static Range All
		{
			get
			{
				return new Range(Index.Start, Index.End);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002748 File Offset: 0x00000948
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: TupleElementNames(new string[] { "Offset", "Length" })]
		public ValueTuple<int, int> GetOffsetAndLength(int length)
		{
			Index start = this.Start;
			bool isFromEnd = start.IsFromEnd;
			int num;
			if (isFromEnd)
			{
				num = length - start.Value;
			}
			else
			{
				num = start.Value;
			}
			Index end = this.End;
			bool isFromEnd2 = end.IsFromEnd;
			int num2;
			if (isFromEnd2)
			{
				num2 = length - end.Value;
			}
			else
			{
				num2 = end.Value;
			}
			bool flag = num2 > length || num > num2;
			if (flag)
			{
				Range.ThrowHelper.ThrowArgumentOutOfRangeException();
			}
			return new ValueTuple<int, int>(num, num2 - num);
		}

		// Token: 0x02000332 RID: 818
		private static class HashHelpers
		{
			// Token: 0x06001AC6 RID: 6854 RVA: 0x000DE738 File Offset: 0x000DC938
			public static int Combine(int h1, int h2)
			{
				uint num = (uint)((h1 << 5) | (int)((uint)h1 >> 27));
				return (int)((num + (uint)h1) ^ (uint)h2);
			}
		}

		// Token: 0x02000333 RID: 819
		private static class ThrowHelper
		{
			// Token: 0x06001AC7 RID: 6855 RVA: 0x000DE758 File Offset: 0x000DC958
			[DoesNotReturn]
			public static void ThrowArgumentOutOfRangeException()
			{
				throw new ArgumentOutOfRangeException("length");
			}
		}
	}
}
