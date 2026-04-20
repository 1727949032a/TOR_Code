using System;
using TaleWorlds.Core;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F2 RID: 754
	public class SpellBookState : GameState
	{
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x000D675A File Offset: 0x000D495A
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x000D675D File Offset: 0x000D495D
		// (set) Token: 0x06001986 RID: 6534 RVA: 0x000D6765 File Offset: 0x000D4965
		public bool IsTrainerMode { get; internal set; } = false;

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x000D676E File Offset: 0x000D496E
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x000D6776 File Offset: 0x000D4976
		public string TrainerCulture { get; internal set; } = "empire";
	}
}
