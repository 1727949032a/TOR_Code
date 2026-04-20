using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TOR_Core.Ink
{
	// Token: 0x020000EA RID: 234
	public class InkFakeMarketData : IMarketData
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x0002F6E0 File Offset: 0x0002D8E0
		public int GetPrice(ItemObject item, MobileParty tradingParty, bool isSelling, PartyBase merchantParty)
		{
			return item.Value;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0002F6F8 File Offset: 0x0002D8F8
		public int GetPrice(EquipmentElement itemRosterElement, MobileParty tradingParty, bool isSelling, PartyBase merchantParty)
		{
			return itemRosterElement.ItemValue;
		}
	}
}
