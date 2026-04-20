using System;
using System.Xml.Serialization;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200022A RID: 554
	[Serializable]
	public class CharacterCreationOption
	{
		// Token: 0x04000A7C RID: 2684
		[XmlAttribute]
		public string Id;

		// Token: 0x04000A7D RID: 2685
		[XmlAttribute]
		public string Culture;

		// Token: 0x04000A7E RID: 2686
		[XmlAttribute]
		public int StageNumber;

		// Token: 0x04000A7F RID: 2687
		public string[] SkillsToIncrease;

		// Token: 0x04000A80 RID: 2688
		public string AttributeToIncrease;

		// Token: 0x04000A81 RID: 2689
		public string OptionText;

		// Token: 0x04000A82 RID: 2690
		public string OptionFlavourText;

		// Token: 0x04000A83 RID: 2691
		public string PositiveEffectText = "";

		// Token: 0x04000A84 RID: 2692
		[XmlAttribute]
		public string EquipmentSetId;
	}
}
