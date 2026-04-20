using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace TOR_Core.Items
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class InventoryScriptTuple : IEquatable<InventoryScriptTuple>
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0002A590 File Offset: 0x00028790
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0002A598 File Offset: 0x00028798
		[XmlAttribute]
		public string InventoryScriptName { get; set; } = "invalid";

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0002A5A1 File Offset: 0x000287A1
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0002A5A9 File Offset: 0x000287A9
		[XmlArray("InventoryScriptArguments")]
		[XmlArrayItem("InventoryScriptArgument")]
		public List<string> InventoryScriptArguments { get; set; } = new List<string>();

		// Token: 0x06000535 RID: 1333 RVA: 0x0002A5D4 File Offset: 0x000287D4
		public bool Equals(InventoryScriptTuple other)
		{
			bool flag = other == null;
			return !flag && this.InventoryScriptName == other.InventoryScriptName && this.InventoryScriptArguments.SequenceEqual(other.InventoryScriptArguments);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0002A61C File Offset: 0x0002881C
		public override bool Equals(object obj)
		{
			return this.Equals(obj as InventoryScriptTuple);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0002A63C File Offset: 0x0002883C
		public override int GetHashCode()
		{
			string inventoryScriptName = this.InventoryScriptName;
			int num;
			if (this.InventoryScriptArguments == null)
			{
				num = 0;
			}
			else
			{
				num = this.InventoryScriptArguments.Aggregate(0, (int hash, string arg) => hash ^ ((arg != null) ? arg.GetHashCode() : 0));
			}
			return new ValueTuple<string, int>(inventoryScriptName, num).GetHashCode();
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002A6A0 File Offset: 0x000288A0
		public static bool operator ==(InventoryScriptTuple left, InventoryScriptTuple right)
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

		// Token: 0x06000539 RID: 1337 RVA: 0x0002A6D8 File Offset: 0x000288D8
		public static bool operator !=(InventoryScriptTuple left, InventoryScriptTuple right)
		{
			return !(left == right);
		}
	}
}
