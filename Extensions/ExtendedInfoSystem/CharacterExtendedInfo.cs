using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x02000184 RID: 388
	public class CharacterExtendedInfo
	{
		// Token: 0x040007FA RID: 2042
		[XmlAttribute("id")]
		public string CharacterStringId;

		// Token: 0x040007FB RID: 2043
		[XmlArray("Abilities")]
		public List<string> Abilities = new List<string>();

		// Token: 0x040007FC RID: 2044
		[XmlArray("Attributes")]
		public List<string> CharacterAttributes = new List<string>();

		// Token: 0x040007FD RID: 2045
		[XmlArray("DamageProportions")]
		public List<DamageProportionTuple> DamageProportions = new List<DamageProportionTuple>();

		// Token: 0x040007FE RID: 2046
		[XmlArray("Resistances")]
		public List<ResistanceTuple> Resistances = new List<ResistanceTuple>();

		// Token: 0x040007FF RID: 2047
		[XmlArray("DamageAmplifiers")]
		public List<AmplifierTuple> DamageAmplifiers = new List<AmplifierTuple>();

		// Token: 0x04000800 RID: 2048
		[XmlElement("ResourceCost")]
		public ResourceCostTuple ResourceCost = null;
	}
}
