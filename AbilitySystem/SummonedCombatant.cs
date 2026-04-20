using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002EC RID: 748
	public class SummonedCombatant : IBattleCombatant
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x000D58EE File Offset: 0x000D3AEE
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x000D58F6 File Offset: 0x000D3AF6
		public TextObject Name { get; private set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x000D58FF File Offset: 0x000D3AFF
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x000D5907 File Offset: 0x000D3B07
		public BattleSideEnum Side { get; private set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x000D5910 File Offset: 0x000D3B10
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x000D5918 File Offset: 0x000D3B18
		public BasicCultureObject BasicCulture { get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x000D5921 File Offset: 0x000D3B21
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x000D5929 File Offset: 0x000D3B29
		public BasicCharacterObject General { get; private set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x000D5932 File Offset: 0x000D3B32
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x000D593A File Offset: 0x000D3B3A
		public Tuple<uint, uint> PrimaryColorPair { get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x000D5943 File Offset: 0x000D3B43
		// (set) Token: 0x0600192A RID: 6442 RVA: 0x000D594B File Offset: 0x000D3B4B
		public Tuple<uint, uint> AlternativeColorPair { get; private set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x000D5954 File Offset: 0x000D3B54
		// (set) Token: 0x0600192C RID: 6444 RVA: 0x000D595C File Offset: 0x000D3B5C
		public Banner Banner { get; private set; }

		// Token: 0x0600192D RID: 6445 RVA: 0x000D5968 File Offset: 0x000D3B68
		public SummonedCombatant(Team team, BasicCultureObject culture)
		{
			this.Name = new TextObject("Summoned", null);
			this.Side = team.Side;
			this.BasicCulture = culture;
			this.General = ((team.GeneralAgent == null) ? null : team.GeneralAgent.Character);
			this.PrimaryColorPair = new Tuple<uint, uint>(team.Color, team.Color2);
			this.AlternativeColorPair = new Tuple<uint, uint>(team.Color, team.Color2);
			this.Banner = team.Banner;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000D59FE File Offset: 0x000D3BFE
		public int GetTacticsSkillAmount()
		{
			return 30;
		}
	}
}
