using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.TeamAI.TeamBehavior;
using TOR_Core.BattleMechanics.AI.TeamAI.TeamBehavior.Tactics;

namespace TOR_Core.BattleMechanics.AI.TeamAI
{
	// Token: 0x020002A1 RID: 673
	public class TORMissionCombatantsLogic : MissionCombatantsLogic
	{
		// Token: 0x06001674 RID: 5748 RVA: 0x000C6564 File Offset: 0x000C4764
		public TORMissionCombatantsLogic(IEnumerable<IBattleCombatant> battleCombatants, IBattleCombatant playerBattleCombatant, IBattleCombatant defenderLeaderBattleCombatant, IBattleCombatant attackerLeaderBattleCombatant, Mission.MissionTeamAITypeEnum teamAIType, bool isPlayerSergeant)
			: base(battleCombatants, playerBattleCombatant, defenderLeaderBattleCombatant, attackerLeaderBattleCombatant, teamAIType, isPlayerSergeant)
		{
			bool flag = battleCombatants == null;
			if (flag)
			{
				battleCombatants = new IBattleCombatant[] { defenderLeaderBattleCombatant, attackerLeaderBattleCombatant };
			}
			this._battleCombatants = battleCombatants;
			this._teamAIType = teamAIType;
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x000C65AC File Offset: 0x000C47AC
		public override void EarlyStart()
		{
			Mission.Current.MissionTeamAIType = this._teamAIType;
			switch (this._teamAIType)
			{
			case Mission.MissionTeamAITypeEnum.FieldBattle:
			{
				using (IEnumerator<Team> enumerator = Mission.Current.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Team team = enumerator.Current;
						team.AddTeamAI(new TORTeamAIGeneral(base.Mission, team, 10f, 1f), false);
					}
					goto IL_01C4;
				}
				break;
			}
			case Mission.MissionTeamAITypeEnum.Siege:
				break;
			case Mission.MissionTeamAITypeEnum.SallyOut:
				goto IL_0132;
			default:
				goto IL_01C4;
			}
			using (IEnumerator<Team> enumerator2 = Mission.Current.Teams.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Team team2 = enumerator2.Current;
					bool flag = team2.Side == BattleSideEnum.Attacker;
					if (flag)
					{
						team2.AddTeamAI(new TeamAISiegeAttacker(base.Mission, team2, 5f, 1f), false);
					}
					bool flag2 = team2.Side == BattleSideEnum.Defender;
					if (flag2)
					{
						team2.AddTeamAI(new TeamAISiegeDefender(base.Mission, team2, 5f, 1f), false);
					}
				}
				goto IL_01C4;
			}
			IL_0132:
			foreach (Team team3 in Mission.Current.Teams)
			{
				bool flag3 = team3.Side == BattleSideEnum.Attacker;
				if (flag3)
				{
					team3.AddTeamAI(new TeamAISallyOutDefender(base.Mission, team3, 5f, 1f), false);
				}
				else
				{
					team3.AddTeamAI(new TeamAISallyOutAttacker(base.Mission, team3, 5f, 1f), false);
				}
			}
			IL_01C4:
			bool flag4 = !Mission.Current.Teams.Any<Team>();
			if (!flag4)
			{
				switch (Mission.Current.MissionTeamAIType)
				{
				case Mission.MissionTeamAITypeEnum.NoTeamAI:
				case Mission.MissionTeamAITypeEnum.FieldBattle:
				{
					using (IEnumerator<Team> enumerator4 = Mission.Current.Teams.Where((Team t) => t.HasTeamAi).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							Team team4 = enumerator4.Current;
							team4.AddTacticOption(new TacticCharge(team4));
							team4.AddTacticOption(new TacticFullScaleAttack(team4));
							bool flag5 = team4.Side == BattleSideEnum.Defender;
							if (flag5)
							{
								team4.AddTacticOption(new TacticDefensiveEngagement(team4));
								team4.AddTacticOption(new TacticDefensiveLine(team4));
								team4.AddTacticOption(new TacticDefensiveRing(team4));
								team4.AddTacticOption(new TacticHoldChokePoint(team4));
								team4.AddTacticOption(new TORTacticPositionalArtillery(team4));
							}
							bool flag6 = team4.Side == BattleSideEnum.Attacker;
							if (flag6)
							{
								team4.AddTacticOption(new TacticFrontalCavalryCharge(team4));
								team4.AddTacticOption(new TacticRangedHarrassmentOffensive(team4));
								team4.AddTacticOption(new TacticCoordinatedRetreat(team4));
							}
						}
						goto IL_047B;
					}
					break;
				}
				case Mission.MissionTeamAITypeEnum.Siege:
					break;
				case Mission.MissionTeamAITypeEnum.SallyOut:
					goto IL_03CF;
				default:
					goto IL_047B;
				}
				using (IEnumerator<Team> enumerator5 = Mission.Current.Teams.Where((Team t) => t.HasTeamAi).GetEnumerator())
				{
					while (enumerator5.MoveNext())
					{
						Team team5 = enumerator5.Current;
						bool flag7 = team5.Side == BattleSideEnum.Attacker;
						if (flag7)
						{
							team5.AddTacticOption(new TacticBreachWalls(team5));
						}
						bool flag8 = team5.Side == BattleSideEnum.Defender;
						if (flag8)
						{
							team5.AddTacticOption(new TacticDefendCastle(team5));
						}
					}
					goto IL_047B;
				}
				IL_03CF:
				foreach (Team team6 in Mission.Current.Teams.Where((Team t) => t.HasTeamAi))
				{
					bool flag9 = team6.Side == BattleSideEnum.Defender;
					if (flag9)
					{
						team6.AddTacticOption(new TacticSallyOutHitAndRun(team6));
					}
					bool flag10 = team6.Side == BattleSideEnum.Attacker;
					if (flag10)
					{
						team6.AddTacticOption(new TacticSallyOutDefense(team6));
					}
					team6.AddTacticOption(new TacticCharge(team6));
				}
				IL_047B:
				foreach (Team team7 in base.Mission.Teams)
				{
					team7.QuerySystem.Expire();
					team7.ResetTactic();
				}
			}
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x000C6ADC File Offset: 0x000C4CDC
		public static TORMissionCombatantsLogic CreateFromInstance(MissionCombatantsLogic missionCombatantsLogic)
		{
			return new TORMissionCombatantsLogic(Traverse.Create(missionCombatantsLogic).Field("BattleCombatants").GetValue() as IEnumerable<IBattleCombatant>, Traverse.Create(missionCombatantsLogic).Field("PlayerBattleCombatant").GetValue() as IBattleCombatant, Traverse.Create(missionCombatantsLogic).Field("DefenderLeaderBattleCombatant").GetValue() as IBattleCombatant, Traverse.Create(missionCombatantsLogic).Field("AttackerLeaderBattleCombatant").GetValue() as IBattleCombatant, (Traverse.Create(missionCombatantsLogic).Field("TeamAIType").GetValue() as Mission.MissionTeamAITypeEnum?).Value, (Traverse.Create(missionCombatantsLogic).Field("IsPlayerSergeant").GetValue() as bool?).Value);
		}

		// Token: 0x04000C3D RID: 3133
		private readonly IEnumerable<IBattleCombatant> _battleCombatants;

		// Token: 0x04000C3E RID: 3134
		private readonly Mission.MissionTeamAITypeEnum _teamAIType;
	}
}
