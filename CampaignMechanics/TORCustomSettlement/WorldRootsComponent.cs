using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001C1 RID: 449
	public class WorldRootsComponent : TORBaseSettlementComponent
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}
	}
}
