using System;
using System.Xml.Serialization;

namespace TOR_Core.CampaignMechanics.RegimentsOfRenown
{
	// Token: 0x020001DC RID: 476
	[Serializable]
	public class RORSettlementTemplate
	{
		// Token: 0x04000951 RID: 2385
		[XmlAttribute]
		public string SettlementId = "invalid";

		// Token: 0x04000952 RID: 2386
		[XmlAttribute]
		public string BaseTroopId = "invalid";

		// Token: 0x04000953 RID: 2387
		[XmlAttribute]
		public string MenuHeaderText = "invalid";

		// Token: 0x04000954 RID: 2388
		[XmlAttribute]
		public string MenuBackgroundImageId = "invalid";

		// Token: 0x04000955 RID: 2389
		[XmlAttribute]
		public string RegimentName = "invalid";

		// Token: 0x04000956 RID: 2390
		[XmlAttribute]
		public string RegimentHQName = "invalid";
	}
}
