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
	// Token: 0x02000295 RID: 661
	public class JoustTournamentGame : FightTournamentGame
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x000C2363 File Offset: 0x000C0563
		public override int MaxTeamSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x000C2366 File Offset: 0x000C0566
		public override int MaxTeamNumberPerMatch
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000C2369 File Offset: 0x000C0569
		public JoustTournamentGame(Town town)
			: base(town)
		{
			base.Mode = TournamentGame.QualificationMode.IndividualScore;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000C237C File Offset: 0x000C057C
		public override bool CanBeAParticipant(CharacterObject character, bool considerSkills)
		{
			bool flag;
			if (character.Race != FaceGen.GetRaceOrDefault("large_humanoid_monster") && character.Race != FaceGen.GetRaceOrDefault("medium_humanoid_monster") && !character.HasAttribute("HasAnimationTriggeredEffects"))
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

		// Token: 0x060015F9 RID: 5625 RVA: 0x000C23F0 File Offset: 0x000C05F0
		public override void OpenMission(Settlement settlement, bool isPlayerParticipating)
		{
			int num = (settlement.IsTown ? settlement.Town.GetWallLevel() : 1);
			TorMissionManager.OpenJoustingFightMission(LocationComplex.Current.GetScene("arena", num), this, settlement, settlement.OriginalCulture(), isPlayerParticipating);
		}
	}
}
