using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TOR_Core.Utilities
{
	// Token: 0x02000033 RID: 51
	public class OnUseInventoryScriptActivatedEventArgs : EventArgs
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00004205 File Offset: 0x00002405
		public OnUseInventoryScriptActivatedEventArgs(ItemObject item, string scriptType, MobileParty user, string[] arguments)
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000422B File Offset: 0x0000242B
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00004233 File Offset: 0x00002433
		public ItemObject Item { get; private set; } = item;

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000423C File Offset: 0x0000243C
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00004244 File Offset: 0x00002444
		public MobileParty Party { get; private set; } = user;

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000424D File Offset: 0x0000244D
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00004255 File Offset: 0x00002455
		public string ScriptType { get; private set; } = scriptType;

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000425E File Offset: 0x0000245E
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00004266 File Offset: 0x00002466
		public string[] Arguments { get; private set; } = arguments;
	}
}
