using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace TOR_Core.Items
{
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class WeaponScriptTuple : IEquatable<WeaponScriptTuple>
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0002A42C File Offset: 0x0002862C
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0002A434 File Offset: 0x00028634
		[XmlAttribute]
		public string WeaponScriptName { get; set; } = "invalid";

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0002A43D File Offset: 0x0002863D
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0002A445 File Offset: 0x00028645
		[XmlArray("WeaponScriptArguments")]
		[XmlArrayItem("WeaponScriptArgument")]
		public List<string> WeaponScriptArguments { get; set; } = new List<string>();

		// Token: 0x0600052B RID: 1323 RVA: 0x0002A470 File Offset: 0x00028670
		public bool Equals(WeaponScriptTuple other)
		{
			bool flag = other == null;
			return !flag && this.WeaponScriptName == other.WeaponScriptName && this.WeaponScriptArguments.SequenceEqual(other.WeaponScriptArguments);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0002A4B8 File Offset: 0x000286B8
		public override bool Equals(object obj)
		{
			return this.Equals(obj as WeaponScriptTuple);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0002A4D8 File Offset: 0x000286D8
		public override int GetHashCode()
		{
			string weaponScriptName = this.WeaponScriptName;
			int num;
			if (this.WeaponScriptArguments == null)
			{
				num = 0;
			}
			else
			{
				num = this.WeaponScriptArguments.Aggregate(0, (int hash, string arg) => hash ^ ((arg != null) ? arg.GetHashCode() : 0));
			}
			return new ValueTuple<string, int>(weaponScriptName, num).GetHashCode();
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0002A53C File Offset: 0x0002873C
		public static bool operator ==(WeaponScriptTuple left, WeaponScriptTuple right)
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

		// Token: 0x0600052F RID: 1327 RVA: 0x0002A574 File Offset: 0x00028774
		public static bool operator !=(WeaponScriptTuple left, WeaponScriptTuple right)
		{
			return !(left == right);
		}
	}
}
