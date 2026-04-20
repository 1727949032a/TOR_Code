using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BF RID: 447
	public class ShrineComponent : TORBaseSettlementComponent
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0007ED10 File Offset: 0x0007CF10
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}
	}
}
