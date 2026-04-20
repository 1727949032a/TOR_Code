using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TOR_Core.Extensions;
using TOR_Core.Missions;

namespace TOR_Core.BattleMechanics.CustomArenaModes
{
	// Token: 0x02000291 RID: 657
	public class ArcheryContestTournamentGame : FightTournamentGame
	{
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x000C216D File Offset: 0x000C036D
		public override int MaxTeamSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x000C2170 File Offset: 0x000C0370
		public override int MaxTeamNumberPerMatch
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000C2173 File Offset: 0x000C0373
		public ArcheryContestTournamentGame(Town town)
			: base(town)
		{
			base.Mode = TournamentGame.QualificationMode.IndividualScore;
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000C2188 File Offset: 0x000C0388
		public override bool CanBeAParticipant(CharacterObject character, bool considerSkills)
		{
			bool flag;
			if (character.Race != FaceGen.GetRaceOrDefault("large_humanoid_monster") && !character.HasAttribute("HasAnimationTriggeredEffects"))
			{
				CultureObject culture = character.Culture;
				flag = ((culture != null) ? culture.StringId : null) == "chaos_culture";
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			return !flag2 && base.CanBeAParticipant(character, considerSkills);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000C21EC File Offset: 0x000C03EC
		public override void OpenMission(Settlement settlement, bool isPlayerParticipating)
		{
			int num = (settlement.IsTown ? settlement.Town.GetWallLevel() : 1);
			TorMissionManager.OpenArcheryContestMission(LocationComplex.Current.GetScene("arena", num), this, settlement, settlement.OriginalCulture(), isPlayerParticipating);
		}
	}
}
