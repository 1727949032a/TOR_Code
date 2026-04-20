using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Tournaments;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.CustomArenaModes;

namespace TOR_Core.Missions
{
	// Token: 0x020000A2 RID: 162
	public class ArcheryContestMissionController : MissionLogic, ITournamentGameBehavior
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x000239EB File Offset: 0x00021BEB
		public ArcheryContestMissionController(CultureObject culture)
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x000239FC File Offset: 0x00021BFC
		public override void AfterStart()
		{
			this._leftTimer = new BasicMissionTimer();
			this._rightTimer = new BasicMissionTimer();
			this._leftParticipantSpawn = base.Mission.Scene.FindEntityWithTag("sp_tp_left");
			this._rightParticipantSpawn = base.Mission.Scene.FindEntityWithTag("sp_tp_right");
			this._leftSideTargets = (from x in base.Mission.ActiveMissionObjects.FindAllWithType<DestructableComponent>()
				where x.GameEntity.HasTag("archery_target_left")
				select x).ToList<DestructableComponent>();
			this._rightSideTargets = (from x in base.Mission.ActiveMissionObjects.FindAllWithType<DestructableComponent>()
				where x.GameEntity.HasTag("archery_target_right")
				select x).ToList<DestructableComponent>();
			base.Mission.SetMissionMode(MissionMode.Battle, true);
			foreach (DestructableComponent destructableComponent in this._leftSideTargets)
			{
				destructableComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnLeftTargetDestroyed);
			}
			foreach (DestructableComponent destructableComponent2 in this._rightSideTargets)
			{
				destructableComponent2.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnRightTargetDestroyed);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00023B8C File Offset: 0x00021D8C
		private void OnRightTargetDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			ArcheryContestAgentController controller = this._rightParticipantAgent.GetController<ArcheryContestAgentController>();
			controller.OnTargetHit(this._rightParticipantAgent, target);
			this._match.GetParticipant(this._rightParticipantAgent.Origin.UniqueSeed).AddScore(this.CalculateScore(target, this._rightParticipantAgent, this._rightTimer.ElapsedTime));
			this._rightTimer.Reset();
			bool isPlayerControlled = attackerAgent.IsPlayerControlled;
			if (isPlayerControlled)
			{
				Hero.MainHero.AddSkillXp(DefaultSkills.Bow, 50f);
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00023C1C File Offset: 0x00021E1C
		private void OnLeftTargetDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			ArcheryContestAgentController controller = this._leftParticipantAgent.GetController<ArcheryContestAgentController>();
			controller.OnTargetHit(this._leftParticipantAgent, target);
			this._match.GetParticipant(this._leftParticipantAgent.Origin.UniqueSeed).AddScore(this.CalculateScore(target, this._leftParticipantAgent, this._leftTimer.ElapsedTime));
			this._leftTimer.Reset();
			bool isPlayerControlled = attackerAgent.IsPlayerControlled;
			if (isPlayerControlled)
			{
				Hero.MainHero.AddSkillXp(DefaultSkills.Bow, 50f);
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00023CAC File Offset: 0x00021EAC
		private int CalculateScore(DestructableComponent target, Agent agent, float elapsedTime)
		{
			float num = ((elapsedTime < 0.2f) ? 1.9f : elapsedTime);
			float num2 = target.GameEntity.GlobalPosition.Distance(agent.GetEyeGlobalPosition());
			float num3 = 1.9f / num;
			return (int)(num2 * num3);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00023CFC File Offset: 0x00021EFC
		public void StartMatch(TournamentMatch match, bool isLastRound)
		{
			this._match = match;
			this._isLastRound = isLastRound;
			this._leftParticipantAgent = null;
			this._rightParticipantAgent = null;
			this._leftTimer.Reset();
			this._rightTimer.Reset();
			this.ResetTargets();
			this.PrepareForMatch();
			bool flag = this._match.Teams.Count<TournamentTeam>() != 2;
			if (flag)
			{
				throw new ArgumentException("The number of teams in an archery tournament match is other than 2.");
			}
			int num = 0;
			foreach (TournamentTeam tournamentTeam in this._match.Teams)
			{
				Team team = base.Mission.Teams.Add(BattleSideEnum.None, tournamentTeam.TeamColor, uint.MaxValue, tournamentTeam.TeamBanner, true, false, true);
				GameEntity gameEntity = ((num == 0) ? this._leftParticipantSpawn : this._rightParticipantSpawn);
				ArcheryContestMissionController.ArcherySide archerySide = ((num == 0) ? ArcheryContestMissionController.ArcherySide.Left : ArcheryContestMissionController.ArcherySide.Right);
				foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
				{
					this.SpawnTournamentParticipant(gameEntity, tournamentParticipant, team, archerySide);
				}
				num++;
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00023E50 File Offset: 0x00022050
		private void SpawnTournamentParticipant(GameEntity spawnPoint, TournamentParticipant participant, Team team, ArcheryContestMissionController.ArcherySide side)
		{
			MatrixFrame globalFrame = spawnPoint.GetGlobalFrame();
			globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			this.SpawnParticipantAgent(participant, team, globalFrame, side);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00023E80 File Offset: 0x00022080
		private void SpawnParticipantAgent(TournamentParticipant participant, Team team, MatrixFrame frame, ArcheryContestMissionController.ArcherySide side)
		{
			CharacterObject character = participant.Character;
			AgentBuildData agentBuildData = new AgentBuildData(new SimpleAgentOrigin(character, -1, null, participant.Descriptor)).Team(team).InitialPosition(in frame.origin);
			Vec2 vec = frame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).Equipment(participant.MatchEquipment).ClothingColor1(team.Color)
				.Banner(team.Banner)
				.Controller(character.IsPlayerCharacter ? AgentControllerType.Player : AgentControllerType.AI);
			Agent agent = base.Mission.SpawnAgent(agentBuildData2, false);
			ArcheryContestAgentController archeryContestAgentController = agent.AddController(typeof(ArcheryContestAgentController)) as ArcheryContestAgentController;
			archeryContestAgentController.SetTargets((team.TeamIndex == 0) ? this._leftSideTargets : this._rightSideTargets);
			bool isPlayerCharacter = character.IsPlayerCharacter;
			if (isPlayerCharacter)
			{
				agent.Health = (float)character.HeroObject.HitPoints;
				base.Mission.PlayerTeam = team;
			}
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.RangedForMainHand);
			agent.SetWatchState(Agent.WatchState.Alarmed);
			agent.ToggleInvulnerable();
			bool flag = side == ArcheryContestMissionController.ArcherySide.Left;
			if (flag)
			{
				this._leftParticipantAgent = agent;
			}
			else
			{
				this._rightParticipantAgent = agent;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00023FC0 File Offset: 0x000221C0
		public void SkipMatch(TournamentMatch match)
		{
			this._match = match;
			this.PrepareForMatch();
			this.Simulate();
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00023FD8 File Offset: 0x000221D8
		private void PrepareForMatch()
		{
			List<Equipment> participantWeaponEquipmentList = this.GetParticipantWeaponEquipmentList();
			foreach (TournamentTeam tournamentTeam in this._match.Teams)
			{
				int num = 0;
				foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
				{
					tournamentParticipant.MatchEquipment = participantWeaponEquipmentList[num].Clone(false);
					this.AddParticipantArmor(tournamentParticipant);
					num++;
				}
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00024094 File Offset: 0x00022294
		private void AddParticipantArmor(TournamentParticipant participant)
		{
			Equipment participantArmor = Campaign.Current.Models.TournamentModel.GetParticipantArmor(participant.Character);
			for (int i = 5; i < 10; i++)
			{
				EquipmentElement equipmentFromSlot = participantArmor.GetEquipmentFromSlot((EquipmentIndex)i);
				bool flag = equipmentFromSlot.Item != null;
				if (flag)
				{
					participant.MatchEquipment.AddEquipmentToSlotWithoutAgent((EquipmentIndex)i, equipmentFromSlot);
				}
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000240F8 File Offset: 0x000222F8
		private List<Equipment> GetParticipantWeaponEquipmentList()
		{
			List<Equipment> list = new List<Equipment>();
			CharacterObject characterObject = this._culture.TournamentTeamTemplatesForOneParticipant.FirstOrDefault<CharacterObject>();
			foreach (Equipment equipment in characterObject.BattleEquipments)
			{
				Equipment equipment2 = new Equipment();
				equipment2.FillFrom(equipment, true);
				list.Add(equipment2);
			}
			return list;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0002417C File Offset: 0x0002237C
		private void Simulate()
		{
			this._isSimulated = false;
			List<TournamentParticipant> list = this._match.Participants.ToList<TournamentParticipant>();
			int i = this._leftSideTargets.Count;
			while (i > 0)
			{
				foreach (TournamentParticipant tournamentParticipant in list)
				{
					bool flag = i == 0;
					if (flag)
					{
						break;
					}
					bool flag2 = MBRandom.RandomFloat < this.GetDeadliness(tournamentParticipant);
					if (flag2)
					{
						tournamentParticipant.AddScore(MBRandom.RandomInt(10, 30));
						i--;
					}
				}
			}
			this._isSimulated = true;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00024238 File Offset: 0x00022438
		private float GetDeadliness(TournamentParticipant tournamentParticipant)
		{
			return 0.01f + (float)tournamentParticipant.Character.GetSkillValue(DefaultSkills.Bow) / 300f * 0.19f;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00024270 File Offset: 0x00022470
		public bool IsMatchEnded()
		{
			bool flag = this._isSimulated || this._match == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = this._endTimer != null && this._endTimer.ElapsedTime > 3f;
				if (flag3)
				{
					this._endTimer = null;
					flag2 = true;
				}
				else
				{
					bool flag4 = this._endTimer == null && this.IsLeftSideFinished() && this.IsRightSideFinished();
					if (flag4)
					{
						this._endTimer = new BasicMissionTimer();
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000242F8 File Offset: 0x000224F8
		private bool IsLeftSideFinished()
		{
			return this._leftSideTargets.All((DestructableComponent x) => x.IsDestroyed) || this._leftParticipantAgent.Equipment.GetAmmoAmount(EquipmentIndex.WeaponItemBeginSlot) <= 0;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00024350 File Offset: 0x00022550
		private bool IsRightSideFinished()
		{
			return this._rightSideTargets.All((DestructableComponent x) => x.IsDestroyed) || this._rightParticipantAgent.Equipment.GetAmmoAmount(EquipmentIndex.WeaponItemBeginSlot) <= 0;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000243A8 File Offset: 0x000225A8
		private bool IsThereAnyTargetLeft()
		{
			bool flag;
			if (!this._leftSideTargets.Any((DestructableComponent x) => !x.IsDestroyed))
			{
				flag = this._rightSideTargets.Any((DestructableComponent x) => !x.IsDestroyed);
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00024414 File Offset: 0x00022614
		private bool IsThereAnyArrowLeft()
		{
			return base.Mission.Agents.Any((Agent agent) => agent.Equipment.GetAmmoAmount(EquipmentIndex.WeaponItemBeginSlot) > 0);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00024458 File Offset: 0x00022658
		public void OnMatchEnded()
		{
			bool flag = this._leftParticipantAgent != null;
			if (flag)
			{
				SandBoxHelpers.MissionHelper.FadeOutAgents(new <>z__ReadOnlySingleElementList<Agent>(this._leftParticipantAgent), false, false);
			}
			bool flag2 = this._rightParticipantAgent != null;
			if (flag2)
			{
				SandBoxHelpers.MissionHelper.FadeOutAgents(new <>z__ReadOnlySingleElementList<Agent>(this._rightParticipantAgent), false, false);
			}
			base.Mission.ClearCorpses(false);
			base.Mission.Teams.Clear();
			base.Mission.RemoveSpawnedItemsAndMissiles();
			this._match = null;
			this._endTimer = null;
			this._isSimulated = false;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000244EC File Offset: 0x000226EC
		public override void OnMissionTick(float dt)
		{
			bool flag = !this.IsMatchEnded();
			if (flag)
			{
				foreach (Agent agent in base.Mission.Agents)
				{
					ArcheryContestAgentController controller = agent.GetController<ArcheryContestAgentController>();
					if (controller != null)
					{
						controller.OnTick();
					}
				}
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00024564 File Offset: 0x00022764
		private void ResetTargets()
		{
			foreach (DestructableComponent destructableComponent in this._leftSideTargets)
			{
				destructableComponent.Reset();
			}
			foreach (DestructableComponent destructableComponent2 in this._rightSideTargets)
			{
				destructableComponent2.Reset();
			}
		}

		// Token: 0x040001CB RID: 459
		private readonly CultureObject _culture = culture;

		// Token: 0x040001CC RID: 460
		private const float EXPECTED_TIME_TO_AIM = 1.9f;

		// Token: 0x040001CD RID: 461
		private TournamentMatch _match;

		// Token: 0x040001CE RID: 462
		private BasicMissionTimer _endTimer;

		// Token: 0x040001CF RID: 463
		private bool _isSimulated;

		// Token: 0x040001D0 RID: 464
		private bool _isLastRound;

		// Token: 0x040001D1 RID: 465
		private List<DestructableComponent> _leftSideTargets;

		// Token: 0x040001D2 RID: 466
		private List<DestructableComponent> _rightSideTargets;

		// Token: 0x040001D3 RID: 467
		private GameEntity _leftParticipantSpawn;

		// Token: 0x040001D4 RID: 468
		private GameEntity _rightParticipantSpawn;

		// Token: 0x040001D5 RID: 469
		private Agent _leftParticipantAgent;

		// Token: 0x040001D6 RID: 470
		private Agent _rightParticipantAgent;

		// Token: 0x040001D7 RID: 471
		private BasicMissionTimer _leftTimer;

		// Token: 0x040001D8 RID: 472
		private BasicMissionTimer _rightTimer;

		// Token: 0x02000393 RID: 915
		private enum ArcherySide
		{
			// Token: 0x04000FC3 RID: 4035
			Left,
			// Token: 0x04000FC4 RID: 4036
			Right
		}
	}
}
