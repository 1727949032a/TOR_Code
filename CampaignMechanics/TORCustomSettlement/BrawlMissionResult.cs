using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001B8 RID: 440
	public class BrawlMissionResult : MissionResult
	{
		// Token: 0x06000D3F RID: 3391 RVA: 0x0007C0F0 File Offset: 0x0007A2F0
		public BrawlMissionResult(MissionResult missionResult, Dictionary<Hero, int> scores, List<Hero> losses)
			: base(missionResult.BattleState, missionResult.PlayerVictory, missionResult.PlayerDefeated, missionResult.EnemyRetreated)
		{
		}

		// Token: 0x040008CB RID: 2251
		public Dictionary<Hero, int> Scores = scores;

		// Token: 0x040008CC RID: 2252
		public List<Hero> Losses = losses;
	}
}
