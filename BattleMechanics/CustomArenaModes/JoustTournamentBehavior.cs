using System;
using SandBox.Tournaments;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;

namespace TOR_Core.BattleMechanics.CustomArenaModes
{
	// Token: 0x02000292 RID: 658
	public class JoustTournamentBehavior : TournamentBehavior
	{
		// Token: 0x060015EE RID: 5614 RVA: 0x000C2230 File Offset: 0x000C0430
		public JoustTournamentBehavior(TournamentGame tournamentGame, Settlement settlement, ITournamentGameBehavior gameBehavior, bool isPlayerParticipating)
			: base(tournamentGame, settlement, gameBehavior, isPlayerParticipating)
		{
		}
	}
}
