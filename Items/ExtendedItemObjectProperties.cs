using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Items
{
	// Token: 0x020000B2 RID: 178
	[Serializable]
	public class ExtendedItemObjectProperties
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x0002977F File Offset: 0x0002797F
		public ExtendedItemObjectProperties()
		{
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000297B8 File Offset: 0x000279B8
		private ExtendedItemObjectProperties(string id, DamageType defaultDamageType = DamageType.Physical)
		{
			this.ItemStringId = id;
			DamageProportionTuple damageProportionTuple = new DamageProportionTuple
			{
				DamageType = defaultDamageType,
				Percent = 1f
			};
			this.DamageProportions.Add(damageProportionTuple);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00029828 File Offset: 0x00027A28
		public static ExtendedItemObjectProperties CreateDefault(string id)
		{
			return new ExtendedItemObjectProperties(id, DamageType.Physical);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00029844 File Offset: 0x00027A44
		public ExtendedItemObjectProperties Clone()
		{
			ExtendedItemObjectProperties extendedItemObjectProperties = new ExtendedItemObjectProperties
			{
				ItemStringId = this.ItemStringId,
				Description = this.Description,
				RaceLock = this.RaceLock,
				ItemTraits = new List<string>()
			};
			foreach (string text in this.ItemTraits)
			{
				extendedItemObjectProperties.ItemTraits.Add(text);
			}
			extendedItemObjectProperties.DamageProportions = this.DamageProportions.ToList<DamageProportionTuple>();
			return extendedItemObjectProperties;
		}

		// Token: 0x0400021E RID: 542
		[XmlAttribute]
		public string ItemStringId;

		// Token: 0x0400021F RID: 543
		[XmlAttribute]
		public string RaceLock = "human";

		// Token: 0x04000220 RID: 544
		[XmlElement]
		public string Description = "";

		// Token: 0x04000221 RID: 545
		[XmlArray("DamageProportions")]
		public List<DamageProportionTuple> DamageProportions = new List<DamageProportionTuple>();

		// Token: 0x04000222 RID: 546
		[XmlArray("ItemTraits")]
		[XmlArrayItem("ItemTrait")]
		public List<string> ItemTraits = new List<string>();
	}
}
