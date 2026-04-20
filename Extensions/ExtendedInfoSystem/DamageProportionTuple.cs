using System;
using System.Xml.Serialization;
using TOR_Core.BattleMechanics.DamageSystem;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000188 RID: 392
	[Serializable]
	public class DamageProportionTuple : IEquatable<DamageProportionTuple>
	{
		// Token: 0x06000B41 RID: 2881 RVA: 0x0006CB8B File Offset: 0x0006AD8B
		public DamageProportionTuple()
		{
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0006CBA7 File Offset: 0x0006ADA7
		public DamageProportionTuple(DamageType damageType, float percent)
		{
			this.DamageType = damageType;
			this.Percent = percent;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0006CBD4 File Offset: 0x0006ADD4
		public bool Equals(DamageProportionTuple other)
		{
			bool flag = other == null;
			return !flag && this.DamageType == other.DamageType && this.Percent == other.Percent;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0006CC14 File Offset: 0x0006AE14
		public override bool Equals(object obj)
		{
			return this.Equals(obj as DamageProportionTuple);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0006CC34 File Offset: 0x0006AE34
		public override int GetHashCode()
		{
			return new ValueTuple<DamageType, float>(this.DamageType, this.Percent).GetHashCode();
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0006CC68 File Offset: 0x0006AE68
		public static bool operator ==(DamageProportionTuple left, DamageProportionTuple right)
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

		// Token: 0x06000B47 RID: 2887 RVA: 0x0006CCA0 File Offset: 0x0006AEA0
		public static bool operator !=(DamageProportionTuple left, DamageProportionTuple right)
		{
			return !(left == right);
		}

		// Token: 0x04000808 RID: 2056
		[XmlAttribute]
		public DamageType DamageType = DamageType.Invalid;

		// Token: 0x04000809 RID: 2057
		[XmlAttribute]
		public float Percent = 0f;
	}
}
