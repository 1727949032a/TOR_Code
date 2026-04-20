using System;
using System.Xml.Serialization;
using TOR_Core.BattleMechanics.DamageSystem;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000187 RID: 391
	[Serializable]
	public class AmplifierTuple : IEquatable<AmplifierTuple>
	{
		// Token: 0x06000B3B RID: 2875 RVA: 0x0006CA88 File Offset: 0x0006AC88
		public bool Equals(AmplifierTuple other)
		{
			bool flag = other == null;
			return !flag && this.AmplifiedDamageType == other.AmplifiedDamageType && this.DamageAmplifier == other.DamageAmplifier;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0006CAC8 File Offset: 0x0006ACC8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as AmplifierTuple);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0006CAE8 File Offset: 0x0006ACE8
		public override int GetHashCode()
		{
			return new ValueTuple<DamageType, float>(this.AmplifiedDamageType, this.DamageAmplifier).GetHashCode();
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0006CB1C File Offset: 0x0006AD1C
		public static bool operator ==(AmplifierTuple left, AmplifierTuple right)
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

		// Token: 0x06000B3F RID: 2879 RVA: 0x0006CB54 File Offset: 0x0006AD54
		public static bool operator !=(AmplifierTuple left, AmplifierTuple right)
		{
			return !(left == right);
		}

		// Token: 0x04000806 RID: 2054
		[XmlAttribute]
		public DamageType AmplifiedDamageType = DamageType.Invalid;

		// Token: 0x04000807 RID: 2055
		[XmlAttribute]
		public float DamageAmplifier = 0f;
	}
}
