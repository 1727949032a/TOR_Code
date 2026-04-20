using System;
using System.Xml.Serialization;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x02000256 RID: 598
	[Serializable]
	public class AnimationTrigger
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000B982C File Offset: 0x000B7A2C
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x000B9834 File Offset: 0x000B7A34
		[XmlAttribute("action_name")]
		public string ActionName { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x000B983D File Offset: 0x000B7A3D
		// (set) Token: 0x0600148F RID: 5263 RVA: 0x000B9845 File Offset: 0x000B7A45
		[XmlAttribute("animation_percent_to_trigger")]
		public float AnimationPercent { get; set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x000B984E File Offset: 0x000B7A4E
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x000B9856 File Offset: 0x000B7A56
		[XmlAttribute("bone_index")]
		public sbyte BoneIndex { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000B985F File Offset: 0x000B7A5F
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x000B9867 File Offset: 0x000B7A67
		[XmlAttribute("triggered_effect")]
		public string TriggeredEffectId { get; set; }
	}
}
