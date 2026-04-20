using System;
using SandBox.Tournaments;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;

namespace TOR_Core.BattleMechanics.CustomArenaModes
{
	// Token: 0x02000293 RID: 659
	public class ArcheryContestTournamentBehavior : TournamentBehavior
	{
		// Token: 0x060015EF RID: 5615 RVA: 0x000C223E File Offset: 0x000C043E
		public ArcheryContestTournamentBehavior(TournamentGame tournamentGame, Settlement settlement, ITournamentGameBehavior gameBehavior, bool isPlayerParticipating)
			: base(tournamentGame, settlement, gameBehavior, isPlayerParticipating)
		{
		}
	}
}
