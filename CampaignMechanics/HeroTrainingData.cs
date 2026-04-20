using System;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A4 RID: 420
	public class HeroTrainingData
	{
		// Token: 0x04000883 RID: 2179
		[SaveableField(0)]
		public string skillId;

		// Token: 0x04000884 RID: 2180
		[SaveableField(1)]
		public float timeStampTrainingBegin;

		// Token: 0x04000885 RID: 2181
		[SaveableField(2)]
		public float duration;

		// Token: 0x04000886 RID: 2182
		[SaveableField(3)]
		public string SettlementId;
	}
}
