using System;
using System.Xml.Serialization;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002EA RID: 746
	[Serializable]
	public class SeekerParameters
	{
		// Token: 0x04000D8B RID: 3467
		[XmlAttribute]
		public float Proportional = 0.5f;

		// Token: 0x04000D8C RID: 3468
		[XmlAttribute]
		public float Derivative = 0f;

		// Token: 0x04000D8D RID: 3469
		[XmlAttribute]
		public float MaxDistance = float.MaxValue;

		// Token: 0x04000D8E RID: 3470
		[XmlAttribute]
		public float MinDistance = float.MinValue;

		// Token: 0x04000D8F RID: 3471
		[XmlAttribute]
		public float DisableDistance = float.MinValue;
	}
}
