using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000035 RID: 53
	public class AbilitylearnedEventArgs : EventArgs
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000042A8 File Offset: 0x000024A8
		public AbilitylearnedEventArgs(Hero hero, string abilityId)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000042BF File Offset: 0x000024BF
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000042C7 File Offset: 0x000024C7
		public Hero Hero { get; set; } = hero;

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000042D0 File Offset: 0x000024D0
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000042D8 File Offset: 0x000024D8
		public string AbilityId { get; set; } = abilityId;
	}
}
