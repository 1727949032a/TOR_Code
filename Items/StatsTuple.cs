using System;
using System.Xml.Serialization;

namespace TOR_Core.Items
{
	// Token: 0x020000B8 RID: 184
	[Serializable]
	public class StatsTuple : IEquatable<StatsTuple>
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0002A6F4 File Offset: 0x000288F4
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0002A6FC File Offset: 0x000288FC
		[XmlAttribute]
		public ItemTraitStatType StatType { get; set; } = ItemTraitStatType.Invalid;

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0002A705 File Offset: 0x00028905
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0002A70D File Offset: 0x0002890D
		[XmlAttribute]
		public string SkillId { get; set; } = "none";

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0002A716 File Offset: 0x00028916
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0002A71E File Offset: 0x0002891E
		[XmlAttribute]
		public float Value { get; set; } = 0f;

		// Token: 0x06000540 RID: 1344 RVA: 0x0002A728 File Offset: 0x00028928
		public bool Equals(StatsTuple other)
		{
			bool flag = other == null;
			return !flag && (this.StatType == other.StatType && this.SkillId == other.SkillId) && this.Value.Equals(other.Value);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0002A784 File Offset: 0x00028984
		public override bool Equals(object obj)
		{
			return this.Equals(obj as StatsTuple);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0002A7A4 File Offset: 0x000289A4
		public override int GetHashCode()
		{
			return new ValueTuple<ItemTraitStatType, string, float>(this.StatType, this.SkillId, this.Value).GetHashCode();
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002A7DC File Offset: 0x000289DC
		public static bool operator ==(StatsTuple left, StatsTuple right)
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

		// Token: 0x06000544 RID: 1348 RVA: 0x0002A814 File Offset: 0x00028A14
		public static bool operator !=(StatsTuple left, StatsTuple right)
		{
			return !(left == right);
		}
	}
}
