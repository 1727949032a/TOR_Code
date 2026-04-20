using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BA RID: 442
	public abstract class BaseRaiderSpawnerComponent : TORBaseSettlementComponent
	{
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0007C292 File Offset: 0x0007A492
		public virtual int BattlePartySize
		{
			get
			{
				return 250;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0007C299 File Offset: 0x0007A499
		public int RaidingPartyCount
		{
			get
			{
				return MobileParty.All.Where((MobileParty x) => x.IsRaidingParty() && x.HomeSettlement == base.Settlement).Count<MobileParty>();
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000D4E RID: 3406
		public abstract string BattleSceneName { get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0007C2B6 File Offset: 0x0007A4B6
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0007C2BE File Offset: 0x0007A4BE
		public bool IsBattleUnderway { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000D51 RID: 3409
		public abstract List<string> RewardItemIds { get; }

		// Token: 0x06000D52 RID: 3410
		public abstract void SpawnNewParty(out MobileParty party, Settlement initialTarget);
	}
}
