using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using TaleWorlds.Core;

namespace TOR_Core.BattleMechanics.Banners
{
	// Token: 0x02000297 RID: 663
	[Serializable]
	public class FactionBannerOverride
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x000C26B2 File Offset: 0x000C08B2
		// (set) Token: 0x060015FE RID: 5630 RVA: 0x000C26BA File Offset: 0x000C08BA
		[XmlAttribute]
		public string CultureOrFactionId { get; set; } = string.Empty;

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x000C26C3 File Offset: 0x000C08C3
		// (set) Token: 0x06001600 RID: 5632 RVA: 0x000C26CB File Offset: 0x000C08CB
		[XmlElement(ElementName = "BannerCode")]
		public List<string> BannerCodes { get; set; } = new List<string>();

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x000C26D4 File Offset: 0x000C08D4
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x000C26DC File Offset: 0x000C08DC
		[XmlIgnore]
		public List<Banner> Banners { get; set; } = new List<Banner>();
	}
}
