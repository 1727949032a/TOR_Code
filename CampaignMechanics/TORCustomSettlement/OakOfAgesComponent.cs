using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001C0 RID: 448
	public class OakOfAgesComponent : TORBaseSettlementComponent
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0007ED2B File Offset: 0x0007CF2B
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}
	}
}
