using System;
using System.Xml.Serialization;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022B RID: 555
	[Serializable]
	public class SpecializationOption
	{
		// Token: 0x04000A85 RID: 2693
		[XmlAttribute]
		public string Id;

		// Token: 0x04000A86 RID: 2694
		[XmlAttribute]
		public string ProfessionRequirement;

		// Token: 0x04000A87 RID: 2695
		[XmlAttribute]
		public string EquipmentSetId;

		// Token: 0x04000A88 RID: 2696
		[XmlAttribute]
		public string IconSprite;

		// Token: 0x04000A89 RID: 2697
		[XmlAttribute]
		public string RaceId;

		// Token: 0x04000A8A RID: 2698
		public string Name;

		// Token: 0x04000A8B RID: 2699
		public string Description;

		// Token: 0x04000A8C RID: 2700
		public string PositiveEffect = "";

		// Token: 0x04000A8D RID: 2701
		public string NegativeEffect = "";

		// Token: 0x04000A8E RID: 2702
		public string[] SkillsToIncrease;

		// Token: 0x04000A8F RID: 2703
		[XmlElement("AttributeToIncrease")]
		public string[] AttributesToIncrease;
	}
}
