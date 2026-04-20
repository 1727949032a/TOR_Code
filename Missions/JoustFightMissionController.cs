using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Tournaments;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TOR_Core.BattleMechanics.CustomArenaModes;
using TOR_Core.Extensions;

namespace TOR_Core.Missions
{
	// Token: 0x020000A6 RID: 166
	public class JoustFightMissionController : MissionLogic, ITournamentGameBehavior
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x0002542F File Offset: 0x0002362F
		public JoustFightMissionController(CultureObject culture)
		{
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0002546A File Offset: 0x0002366A
		public JoustFightMissionController.JoustFightState CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00025472 File Offset: 0x00023672
		public bool CanAgentRout(Agent agent)
		{
			return false;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00025475 File Offset: 0x00023675
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.Mission.CanAgentRout_AdditionalCondition += this.CanAgentRout;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00025498 File Offset: 0x00023698
		public override void AfterStart()
		{
			this._team0MountedSpawn = base.Mission.Scene.FindEntityWithTag("team0_mounted_spawn");
			this._team1MountedSpawn = base.Mission.Scene.FindEntityWithTag("team1_mounted_spawn");
			this._team0FootSpawn = base.Mission.Scene.FindEntityWithTag("team0_foot_spawn");
			this._team1FootSpawn = base.Mission.Scene.FindEntityWithTag("team1_foot_spawn");
			this._cameraView = base.Mission.GetMissionBehavior<MissionCameraFadeView>();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00025524 File Offset: 0x00023724
		public override void OnMissionTick(float dt)
		{
			bool flag = this._currentState == JoustFightMissionController.JoustFightState.Transition;
			if (flag)
			{
				bool flag2 = this.IsThereAnyPlayerAgent() && this.GetPlayerAgent().HasMount;
				if (flag2)
				{
					bool flag3 = this._dismountNotificationTimer == null;
					if (flag3)
					{
						this._dismountNotificationTimer = new BasicMissionTimer();
					}
					else
					{
						bool flag4 = this._dismountNotificationTimer.ElapsedTime > 5f;
						if (flag4)
						{
							MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_joust_dismount", "You must dismount to continue with combat on foot.", false), 0, null, null, "");
							this._dismountNotificationTimer.Reset();
						}
					}
				}
				int num = 0;
				foreach (Agent agent in this._currentTournamentAgents)
				{
					bool flag5 = agent.GetCurrentAction(0).GetName().Contains("act_dismount_");
					if (flag5)
					{
						float currentActionProgress = agent.GetCurrentActionProgress(0);
						bool flag6 = currentActionProgress >= 0.95f;
						if (flag6)
						{
							SandBoxHelpers.MissionHelper.FadeOutAgents(this._currentTournamentMountAgents.Where((Agent x) => x.IsActive()), true, false);
						}
					}
					GameEntity spawnPointForTeam = this.GetSpawnPointForTeam(agent.Team.TeamIndex, false);
					bool flag7 = agent.IsPlayerControlled && !agent.HasMount;
					if (flag7)
					{
						num++;
					}
					else
					{
						bool flag8 = agent.Position.DistanceSquared(spawnPointForTeam.GlobalPosition) < 5f && !agent.HasMount;
						if (flag8)
						{
							num++;
						}
					}
				}
				bool flag9 = num == 2;
				if (flag9)
				{
					foreach (Agent agent2 in this._currentTournamentAgents)
					{
						bool flag10 = !agent2.IsPlayerControlled;
						if (flag10)
						{
							agent2.DisableScriptedMovement();
							agent2.ToggleInvulnerable();
						}
					}
					this._currentState = JoustFightMissionController.JoustFightState.FootCombat;
					foreach (KeyValuePair<Agent, MissionTime> keyValuePair in base.Mission.MountsWithoutRiders.ToList<KeyValuePair<Agent, MissionTime>>())
					{
						keyValuePair.Key.FadeOut(false, false);
					}
				}
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000257C0 File Offset: 0x000239C0
		public void PrepareForMatch()
		{
			List<Equipment> participantWeaponEquipmentList = this.GetParticipantWeaponEquipmentList();
			foreach (TournamentTeam tournamentTeam in this._match.Teams)
			{
				int num = 0;
				foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
				{
					tournamentParticipant.MatchEquipment = participantWeaponEquipmentList[num].Clone(false);
					this.AddRandomClothes(this._culture, tournamentParticipant);
					num++;
				}
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00025880 File Offset: 0x00023A80
		public void StartMatch(TournamentMatch match, bool isLastRound)
		{
			this._cheerStarted = false;
			this._currentState = JoustFightMissionController.JoustFightState.MountedCombat;
			this._match = match;
			this._isLastRound = isLastRound;
			this.PrepareForMatch();
			base.Mission.SetMissionMode(MissionMode.Battle, true);
			bool flag = this._match.Teams.Count<TournamentTeam>() != 2;
			if (flag)
			{
				throw new ArgumentException("The number of teams in a jousting tournament match is other than 2.");
			}
			List<Team> list = new List<Team>();
			int num = 0;
			foreach (TournamentTeam tournamentTeam in this._match.Teams)
			{
				BattleSideEnum battleSideEnum = (tournamentTeam.IsPlayerTeam ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
				Team team = base.Mission.Teams.Add(battleSideEnum, tournamentTeam.TeamColor, uint.MaxValue, tournamentTeam.TeamBanner, true, false, true);
				GameEntity spawnPointForTeam = this.GetSpawnPointForTeam(num, true);
				foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
				{
					this.SpawnTournamentParticipant(spawnPointForTeam, tournamentParticipant, team);
				}
				num++;
				list.Add(team);
			}
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					list[i].SetIsEnemyOf(list[j], true);
				}
			}
			this._aliveParticipants = this._match.Participants.ToList<TournamentParticipant>();
			this._aliveTeams = this._match.Teams.ToList<TournamentTeam>();
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00025A50 File Offset: 0x00023C50
		private GameEntity GetSpawnPointForTeam(int teamIndex, bool isMounted)
		{
			bool flag = teamIndex == 0;
			GameEntity gameEntity;
			if (flag)
			{
				if (isMounted)
				{
					gameEntity = this._team0MountedSpawn;
				}
				else
				{
					gameEntity = this._team0FootSpawn;
				}
			}
			else
			{
				bool flag2 = teamIndex == 1;
				if (flag2)
				{
					if (isMounted)
					{
						gameEntity = this._team1MountedSpawn;
					}
					else
					{
						gameEntity = this._team1FootSpawn;
					}
				}
				else
				{
					gameEntity = null;
				}
			}
			return gameEntity;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00025AA8 File Offset: 0x00023CA8
		public void RestartMatch()
		{
			bool flag = !this.IsMatchEnded() && this._endTimer == null;
			if (flag)
			{
				bool flag2 = this._cameraView != null;
				if (flag2)
				{
					this._cameraView.BeginFadeOutAndIn(0.1f, 0.1f, 0.5f);
					foreach (Agent agent in this._currentTournamentAgents)
					{
						bool flag3 = agent.Team.TeamIndex == 0;
						if (flag3)
						{
							agent.TeleportToPosition(this._team0MountedSpawn.GlobalPosition);
							agent.LookDirection = this._team0MountedSpawn.GetFrame().rotation.f;
						}
						else
						{
							bool flag4 = agent.Team.TeamIndex == 1;
							if (flag4)
							{
								agent.TeleportToPosition(this._team1MountedSpawn.GlobalPosition);
								agent.LookDirection = this._team1MountedSpawn.GetFrame().rotation.f;
							}
						}
						bool isMainAgent = agent.IsMainAgent;
						if (isMainAgent)
						{
							agent.ApplyStatusEffect("ArenaImpairment", agent, 1f, true, false, false, -1);
						}
					}
				}
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00025BF8 File Offset: 0x00023DF8
		protected override void OnEndMission()
		{
			base.Mission.CanAgentRout_AdditionalCondition -= this.CanAgentRout;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00025C14 File Offset: 0x00023E14
		private void SpawnTournamentParticipant(GameEntity spawnPoint, TournamentParticipant participant, Team team)
		{
			MatrixFrame globalFrame = spawnPoint.GetGlobalFrame();
			globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			this.SpawnParticipantAgent(participant, team, globalFrame);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00025C40 File Offset: 0x00023E40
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

		// Token: 0x0600047F RID: 1151 RVA: 0x00025CC4 File Offset: 0x00023EC4
		public void SkipMatch(TournamentMatch match)
		{
			this._match = match;
			this.PrepareForMatch();
			this.Simulate();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00025CDC File Offset: 0x00023EDC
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
				bool flag3 = (this._endTimer != null && this._endTimer.ElapsedTime > 6f) || this._forceEndMatch;
				if (flag3)
				{
					this._forceEndMatch = false;
					this._endTimer = null;
					flag2 = true;
				}
				else
				{
					bool flag4 = this._cheerTimer != null && !this._cheerStarted && this._cheerTimer.ElapsedTime > 1f;
					if (flag4)
					{
						this.OnMatchResultsReady();
						this._cheerTimer = null;
						this._cheerStarted = true;
						AgentVictoryLogic missionBehavior = base.Mission.GetMissionBehavior<AgentVictoryLogic>();
						foreach (Agent agent in this._currentTournamentAgents)
						{
							bool isAIControlled = agent.IsAIControlled;
							if (isAIControlled)
							{
								missionBehavior.SetTimersOfVictoryReactionsOnTournamentVictoryForAgent(agent, 1f, 3f);
							}
						}
						flag2 = false;
					}
					else
					{
						bool flag5 = this._endTimer == null && !this.CheckIfIsThereAnyEnemies();
						if (flag5)
						{
							this._endTimer = new BasicMissionTimer();
							bool flag6 = !this._cheerStarted;
							if (flag6)
							{
								this._cheerTimer = new BasicMissionTimer();
							}
						}
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00025E48 File Offset: 0x00024048
		public void OnMatchResultsReady()
		{
			bool flag = !this._match.IsPlayerParticipating();
			if (flag)
			{
				MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_joust_match_over", "Match is over", false), 0, null, null, "");
			}
			else
			{
				bool flag2 = this._match.IsPlayerWinner();
				if (flag2)
				{
					bool isLastRound = this._isLastRound;
					if (isLastRound)
					{
						MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_joust_final_round", "Round is over, you survived the final round of the tournament.", false), 0, null, null, "");
					}
					else
					{
						MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_joust_qualified", "Round is over, you are qualified for the next stage of the tournament.", false), 0, null, null, "");
					}
				}
				else
				{
					MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_joust_disqualified", "Round is over, you are disqualified from the tournament.", false), 0, null, null, "");
				}
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00025F08 File Offset: 0x00024108
		public void OnMatchEnded()
		{
			SandBoxHelpers.MissionHelper.FadeOutAgents(this._currentTournamentAgents.Where((Agent x) => x.IsActive()), true, false);
			SandBoxHelpers.MissionHelper.FadeOutAgents(this._currentTournamentMountAgents.Where((Agent x) => x.IsActive()), true, false);
			base.Mission.ClearCorpses(false);
			base.Mission.Teams.Clear();
			base.Mission.RemoveSpawnedItemsAndMissiles();
			this._match = null;
			this._endTimer = null;
			this._cheerTimer = null;
			this._dismountNotificationTimer = null;
			this._isSimulated = false;
			this._currentTournamentAgents.Clear();
			this._currentTournamentMountAgents.Clear();
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00025FE0 File Offset: 0x000241E0
		private void SpawnParticipantAgent(TournamentParticipant participant, Team team, MatrixFrame frame)
		{
			CharacterObject character = participant.Character;
			AgentBuildData agentBuildData = new AgentBuildData(new SimpleAgentOrigin(character, -1, null, participant.Descriptor)).Team(team).InitialPosition(in frame.origin);
			Vec2 vec = frame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).Equipment(participant.MatchEquipment).ClothingColor1(team.Color)
				.Banner(team.Banner)
				.Controller(character.IsPlayerCharacter ? AgentControllerType.Player : AgentControllerType.AI);
			Agent agent = base.Mission.SpawnAgent(agentBuildData2, false);
			bool isPlayerCharacter = character.IsPlayerCharacter;
			if (isPlayerCharacter)
			{
				agent.Health = (float)character.HeroObject.HitPoints;
				base.Mission.PlayerTeam = team;
				agent.ApplyStatusEffect("initialArenaImpairment", agent, 2f, true, false, false, -1);
			}
			else
			{
				agent.SetWatchState(Agent.WatchState.Alarmed);
				OrderController masterOrderController = agent.Team.MasterOrderController;
				if (masterOrderController != null)
				{
					masterOrderController.SetOrder(OrderType.Charge);
				}
			}
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			this._currentTournamentAgents.Add(agent);
			bool hasMount = agent.HasMount;
			if (hasMount)
			{
				this._currentTournamentMountAgents.Add(agent.MountAgent);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00026128 File Offset: 0x00024328
		private void AddRandomClothes(CultureObject culture, TournamentParticipant participant)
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

		// Token: 0x06000485 RID: 1157 RVA: 0x0002618C File Offset: 0x0002438C
		private bool CheckIfTeamIsDead(TournamentTeam affectedParticipantTeam)
		{
			bool flag = true;
			foreach (TournamentParticipant tournamentParticipant in this._aliveParticipants)
			{
				bool flag2 = tournamentParticipant.Team == affectedParticipantTeam;
				if (flag2)
				{
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000261FC File Offset: 0x000243FC
		private void AddScoreToRemainingTeams()
		{
			foreach (TournamentTeam tournamentTeam in this._aliveTeams)
			{
				foreach (TournamentParticipant tournamentParticipant in tournamentTeam.Participants)
				{
					tournamentParticipant.AddScore(1);
				}
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00026290 File Offset: 0x00024490
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			bool flag = !this.IsMatchEnded() && affectorAgent != null && affectedAgent != affectorAgent && affectedAgent.IsHuman && affectorAgent.IsHuman;
			if (flag)
			{
				TournamentParticipant participant = this._match.GetParticipant(affectedAgent.Origin.UniqueSeed);
				this._aliveParticipants.Remove(participant);
				this._currentTournamentAgents.Remove(affectedAgent);
				bool flag2 = this.CheckIfTeamIsDead(participant.Team);
				if (flag2)
				{
					this._aliveTeams.Remove(participant.Team);
					this.AddScoreToRemainingTeams();
				}
			}
			else
			{
				bool flag3 = !this.IsMatchEnded() && affectorAgent != null && affectedAgent != affectorAgent && affectedAgent.IsMount && affectorAgent.IsHuman && this._currentState == JoustFightMissionController.JoustFightState.MountedCombat;
				if (flag3)
				{
					this._currentState = JoustFightMissionController.JoustFightState.Transition;
					foreach (Agent agent in this._currentTournamentAgents)
					{
						bool flag4 = agent.GetPrimaryWieldedItemIndex() == EquipmentIndex.WeaponItemBeginSlot && !agent.WieldedWeapon.IsEmpty && agent.WieldedWeapon.Item != null && agent.WieldedWeapon.Item.StringId.Contains("lance");
						if (flag4)
						{
							agent.DropItem(EquipmentIndex.WeaponItemBeginSlot, WeaponClass.Undefined);
						}
						bool flag5 = !agent.IsPlayerControlled;
						if (flag5)
						{
							GameEntity spawnPointForTeam = this.GetSpawnPointForTeam(agent.Team.TeamIndex, false);
							WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, spawnPointForTeam.GlobalPosition);
							agent.SetScriptedPosition(ref worldPosition, true, Agent.AIScriptedFrameFlags.NoAttack | Agent.AIScriptedFrameFlags.GoWithoutMount);
							agent.ToggleInvulnerable();
						}
					}
				}
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00026460 File Offset: 0x00024660
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			bool flag = affectorAgent == null;
			if (!flag)
			{
				bool flag2 = affectorAgent.IsMount && affectorAgent.RiderAgent != null;
				if (flag2)
				{
					affectorAgent = affectorAgent.RiderAgent;
				}
				bool flag3 = affectorAgent.Character == null || affectedAgent.Character == null;
				if (!flag3)
				{
					float num = (float)blow.InflictedDamage;
					bool flag4 = num > affectedAgent.HealthLimit;
					if (flag4)
					{
						num = affectedAgent.HealthLimit;
					}
					float num2 = num / affectedAgent.HealthLimit;
					this.EnemyHitReward(affectedAgent, affectorAgent, blow.MovementSpeedDamageModifier, shotDifficulty, attackerWeapon, blow.AttackType, 0.5f * num2, num);
				}
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00026508 File Offset: 0x00024708
		private void EnemyHitReward(Agent affectedAgent, Agent affectorAgent, float lastSpeedBonus, float lastShotDifficulty, WeaponComponentData lastAttackerWeapon, AgentAttackType attackType, float hitpointRatio, float damageAmount)
		{
			CharacterObject characterObject = (CharacterObject)affectedAgent.Character;
			CharacterObject characterObject2 = (CharacterObject)affectorAgent.Character;
			bool flag = affectedAgent.Origin != null && affectorAgent != null && affectorAgent.Origin != null;
			if (flag)
			{
				bool flag2 = affectorAgent.MountAgent != null && attackType == AgentAttackType.Collision;
				SkillLevelingManager.OnCombatHit(characterObject2, characterObject, null, null, lastSpeedBonus, lastShotDifficulty, lastAttackerWeapon, hitpointRatio, CombatXpModel.MissionTypeEnum.Tournament, affectorAgent.MountAgent != null, affectorAgent.Team == affectedAgent.Team, false, damageAmount, affectedAgent.Health < 1f, false, flag2, false);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00026598 File Offset: 0x00024798
		public bool CheckIfIsThereAnyEnemies()
		{
			Team team = null;
			foreach (Agent agent in this._currentTournamentAgents)
			{
				bool flag = agent.IsHuman && agent.IsActive() && agent.Team != null;
				if (flag)
				{
					bool flag2 = team == null;
					if (flag2)
					{
						team = agent.Team;
					}
					else
					{
						bool flag3 = team != agent.Team;
						if (flag3)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00026644 File Offset: 0x00024844
		private void Simulate()
		{
			this._isSimulated = false;
			bool flag = this._currentTournamentAgents.Count == 0;
			if (flag)
			{
				this._aliveParticipants = this._match.Participants.ToList<TournamentParticipant>();
				this._aliveTeams = this._match.Teams.ToList<TournamentTeam>();
			}
			TournamentParticipant tournamentParticipant = this._aliveParticipants.FirstOrDefault((TournamentParticipant x) => x.Character == CharacterObject.PlayerCharacter);
			bool flag2 = tournamentParticipant != null;
			if (flag2)
			{
				TournamentTeam team = tournamentParticipant.Team;
				foreach (TournamentParticipant tournamentParticipant2 in team.Participants)
				{
					tournamentParticipant2.ResetScore();
					this._aliveParticipants.Remove(tournamentParticipant2);
				}
				this._aliveTeams.Remove(team);
				this.AddScoreToRemainingTeams();
			}
			Dictionary<TournamentParticipant, Tuple<float, float>> dictionary = new Dictionary<TournamentParticipant, Tuple<float, float>>();
			foreach (TournamentParticipant tournamentParticipant3 in this._aliveParticipants)
			{
				float num;
				float num2;
				tournamentParticipant3.Character.GetSimulationAttackPower(out num, out num2, tournamentParticipant3.MatchEquipment);
				dictionary.Add(tournamentParticipant3, new Tuple<float, float>(num, num2));
			}
			int num3 = 0;
			while (this._aliveParticipants.Count > 1 && this._aliveTeams.Count > 1)
			{
				num3++;
				num3 %= this._aliveParticipants.Count;
				TournamentParticipant tournamentParticipant4 = this._aliveParticipants[num3];
				int num4;
				TournamentParticipant tournamentParticipant5;
				do
				{
					num4 = MBRandom.RandomInt(this._aliveParticipants.Count);
					tournamentParticipant5 = this._aliveParticipants[num4];
				}
				while (tournamentParticipant4 == tournamentParticipant5 || tournamentParticipant4.Team == tournamentParticipant5.Team);
				bool flag3 = dictionary[tournamentParticipant5].Item2 - dictionary[tournamentParticipant4].Item1 > 0f;
				if (flag3)
				{
					dictionary[tournamentParticipant5] = new Tuple<float, float>(dictionary[tournamentParticipant5].Item1, dictionary[tournamentParticipant5].Item2 - dictionary[tournamentParticipant4].Item1);
				}
				else
				{
					dictionary.Remove(tournamentParticipant5);
					this._aliveParticipants.Remove(tournamentParticipant5);
					bool flag4 = this.CheckIfTeamIsDead(tournamentParticipant5.Team);
					if (flag4)
					{
						this._aliveTeams.Remove(tournamentParticipant5.Team);
						this.AddScoreToRemainingTeams();
					}
					bool flag5 = num4 < num3;
					if (flag5)
					{
						num3--;
					}
				}
			}
			this._isSimulated = true;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00026910 File Offset: 0x00024B10
		private bool IsThereAnyPlayerAgent()
		{
			bool flag = base.Mission.MainAgent != null && base.Mission.MainAgent.IsActive();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				flag2 = this._currentTournamentAgents.Any((Agent agent) => agent.IsPlayerControlled);
			}
			return flag2;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00026978 File Offset: 0x00024B78
		private Agent GetPlayerAgent()
		{
			bool flag = base.Mission.MainAgent != null && base.Mission.MainAgent.IsActive();
			Agent agent2;
			if (flag)
			{
				agent2 = base.Mission.MainAgent;
			}
			else
			{
				agent2 = this._currentTournamentAgents.FirstOrDefault((Agent agent) => agent.IsPlayerControlled);
			}
			return agent2;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000269E7 File Offset: 0x00024BE7
		private void SkipMatch()
		{
			Mission.Current.GetMissionBehavior<JoustTournamentBehavior>().SkipMatch(false);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000269FC File Offset: 0x00024BFC
		public override InquiryData OnEndMissionRequest(out bool canPlayerLeave)
		{
			InquiryData inquiryData = null;
			canPlayerLeave = true;
			bool flag = this._match != null;
			if (flag)
			{
				bool flag2 = this._match.IsPlayerParticipating();
				if (flag2)
				{
					MBTextManager.SetTextVariable("SETTLEMENT_NAME", Hero.MainHero.CurrentSettlement.EncyclopediaLinkWithName, false);
					bool flag3 = this.IsThereAnyPlayerAgent();
					if (flag3)
					{
						bool flag4 = base.Mission.IsPlayerCloseToAnEnemy(5f);
						if (flag4)
						{
							canPlayerLeave = false;
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_can_not_retreat", null), 0, null, null, "");
						}
						else
						{
							bool flag5 = this.CheckIfIsThereAnyEnemies();
							if (flag5)
							{
								inquiryData = new InquiryData(GameTexts.FindText("str_tournament", null).ToString(), GameTexts.FindText("str_tournament_forfeit_game", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.SkipMatch), null, "", 0f, null, null, null);
							}
							else
							{
								this._forceEndMatch = true;
								canPlayerLeave = false;
							}
						}
					}
					else
					{
						bool flag6 = this.CheckIfIsThereAnyEnemies();
						if (flag6)
						{
							inquiryData = new InquiryData(GameTexts.FindText("str_tournament", null).ToString(), GameTexts.FindText("str_tournament_skip", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.SkipMatch), null, "", 0f, null, null, null);
						}
						else
						{
							this._forceEndMatch = true;
							canPlayerLeave = false;
						}
					}
				}
				else
				{
					bool flag7 = this.CheckIfIsThereAnyEnemies();
					if (flag7)
					{
						inquiryData = new InquiryData(GameTexts.FindText("str_tournament", null).ToString(), GameTexts.FindText("str_tournament_skip", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.SkipMatch), null, "", 0f, null, null, null);
					}
					else
					{
						this._forceEndMatch = true;
						canPlayerLeave = false;
					}
				}
			}
			return inquiryData;
		}

		// Token: 0x040001EB RID: 491
		private TournamentMatch _match = null;

		// Token: 0x040001EC RID: 492
		private bool _isLastRound;

		// Token: 0x040001ED RID: 493
		private BasicMissionTimer _endTimer;

		// Token: 0x040001EE RID: 494
		private BasicMissionTimer _cheerTimer;

		// Token: 0x040001EF RID: 495
		private BasicMissionTimer _dismountNotificationTimer;

		// Token: 0x040001F0 RID: 496
		private GameEntity _team0MountedSpawn;

		// Token: 0x040001F1 RID: 497
		private GameEntity _team1MountedSpawn;

		// Token: 0x040001F2 RID: 498
		private GameEntity _team0FootSpawn;

		// Token: 0x040001F3 RID: 499
		private GameEntity _team1FootSpawn;

		// Token: 0x040001F4 RID: 500
		private bool _isSimulated;

		// Token: 0x040001F5 RID: 501
		private bool _forceEndMatch;

		// Token: 0x040001F6 RID: 502
		private bool _cheerStarted = false;

		// Token: 0x040001F7 RID: 503
		private readonly CultureObject _culture = culture;

		// Token: 0x040001F8 RID: 504
		private List<TournamentParticipant> _aliveParticipants;

		// Token: 0x040001F9 RID: 505
		private List<TournamentTeam> _aliveTeams;

		// Token: 0x040001FA RID: 506
		private readonly List<Agent> _currentTournamentAgents = new List<Agent>();

		// Token: 0x040001FB RID: 507
		private readonly List<Agent> _currentTournamentMountAgents = new List<Agent>();

		// Token: 0x040001FC RID: 508
		private MissionCameraFadeView _cameraView;

		// Token: 0x040001FD RID: 509
		private JoustFightMissionController.JoustFightState _currentState = JoustFightMissionController.JoustFightState.MountedCombat;

		// Token: 0x02000396 RID: 918
		public enum JoustFightState
		{
			// Token: 0x04000FD2 RID: 4050
			MountedCombat,
			// Token: 0x04000FD3 RID: 4051
			Transition,
			// Token: 0x04000FD4 RID: 4052
			FootCombat
		}
	}
}
