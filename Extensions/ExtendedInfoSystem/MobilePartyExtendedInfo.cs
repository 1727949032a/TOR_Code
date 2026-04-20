using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x0200018E RID: 398
	public class MobilePartyExtendedInfo
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x0006E7B4 File Offset: 0x0006C9B4
		public void AddTroopAttribute(CharacterObject troop, string attribute)
		{
			if (this.TroopAttributes == null)
			{
				this.TroopAttributes = new Dictionary<string, List<string>>();
			}
			List<string> list;
			bool flag = !this.TroopAttributes.TryGetValue(troop.StringId, out list);
			if (flag)
			{
				List<string> list2 = new List<string> { attribute };
				this.TroopAttributes.Add(troop.StringId, list2);
			}
			else
			{
				list.Add(attribute);
				this.TroopAttributes[troop.StringId] = list;
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0006E834 File Offset: 0x0006CA34
		public void RemoveTroopAttribute(string troopId, string attribute)
		{
			bool flag = this.TroopAttributes == null;
			if (!flag)
			{
				List<string> list;
				bool flag2 = !this.TroopAttributes.TryGetValue(troopId, out list);
				if (!flag2)
				{
					bool flag3 = list.Contains(attribute);
					if (flag3)
					{
						list.Remove(attribute);
					}
					this.TroopAttributes[troopId] = list;
				}
			}
		}

		// Token: 0x04000828 RID: 2088
		[SaveableField(0)]
		public string CurrentBlessingStringId = null;

		// Token: 0x04000829 RID: 2089
		[SaveableField(1)]
		public int CurrentBlessingRemainingDuration = -1;

		// Token: 0x0400082A RID: 2090
		[SaveableField(2)]
		public Dictionary<string, List<string>> TroopAttributes = new Dictionary<string, List<string>>();
	}
}
