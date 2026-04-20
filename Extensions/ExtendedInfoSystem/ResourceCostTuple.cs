using System;
using System.Xml.Serialization;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000185 RID: 389
	[Serializable]
	public class ResourceCostTuple : IEquatable<ResourceCostTuple>
	{
		// Token: 0x06000B2F RID: 2863 RVA: 0x0006C860 File Offset: 0x0006AA60
		public bool Equals(ResourceCostTuple other)
		{
			bool flag = other == null;
			return !flag && (this.ResourceType == other.ResourceType && this.UpkeepCost == other.UpkeepCost) && this.UpgradeCost == other.UpgradeCost;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0006C8B4 File Offset: 0x0006AAB4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ResourceCostTuple);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0006C8D4 File Offset: 0x0006AAD4
		public override int GetHashCode()
		{
			return new ValueTuple<string, int, int>(this.ResourceType, this.UpkeepCost, this.UpgradeCost).GetHashCode();
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0006C90C File Offset: 0x0006AB0C
		public static bool operator ==(ResourceCostTuple left, ResourceCostTuple right)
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

		// Token: 0x06000B33 RID: 2867 RVA: 0x0006C944 File Offset: 0x0006AB44
		public static bool operator !=(ResourceCostTuple left, ResourceCostTuple right)
		{
			return !(left == right);
		}

		// Token: 0x04000801 RID: 2049
		[XmlAttribute]
		public string ResourceType = string.Empty;

		// Token: 0x04000802 RID: 2050
		[XmlAttribute]
		public int UpkeepCost = 0;

		// Token: 0x04000803 RID: 2051
		[XmlAttribute]
		public int UpgradeCost = 0;
	}
}
