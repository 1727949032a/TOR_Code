using System;
using System.Xml.Serialization;
using TOR_Core.BattleMechanics.DamageSystem;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	public class ResistanceTuple : IEquatable<ResistanceTuple>
	{
		// Token: 0x06000B35 RID: 2869 RVA: 0x0006C984 File Offset: 0x0006AB84
		public bool Equals(ResistanceTuple other)
		{
			bool flag = other == null;
			return !flag && this.ResistedDamageType == other.ResistedDamageType && this.ReductionPercent == other.ReductionPercent;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0006C9C4 File Offset: 0x0006ABC4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ResistanceTuple);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0006C9E4 File Offset: 0x0006ABE4
		public override int GetHashCode()
		{
			return new ValueTuple<DamageType, float>(this.ResistedDamageType, this.ReductionPercent).GetHashCode();
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0006CA18 File Offset: 0x0006AC18
		public static bool operator ==(ResistanceTuple left, ResistanceTuple right)
		{
			bool flag = left == right;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = left == null || right == null;
				flag2 = !flag3 && left.Equals(right);
			}
			return flag2;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0006CA50 File Offset: 0x0006AC50
		public static bool operator !=(ResistanceTuple left, ResistanceTuple right)
		{
			return !(left == right);
		}

		// Token: 0x04000804 RID: 2052
		[XmlAttribute]
		public DamageType ResistedDamageType = DamageType.Invalid;

		// Token: 0x04000805 RID: 2053
		[XmlAttribute]
		public float ReductionPercent = 0f;
	}
}
