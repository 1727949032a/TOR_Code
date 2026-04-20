using System;
using System.Collections.Generic;
using System.Linq;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.Missions
{
	// Token: 0x020000A8 RID: 168
	public class TrollCaveMissionController : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x0002720A File Offset: 0x0002540A
		public TrollCaveMissionController(TroopRoster selectedTroops, int trollCount, MobileParty defenderParty, bool stealthMode = false)
		{
			this._selectedTroops = selectedTroops;
			this._trollCount = trollCount;
			this._defenderParty = defenderParty;
			this._stealthMode = stealthMode;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0002723C File Offset: 0x0002543C
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._battleEndLogic = base.Mission.GetMissionBehavior<BattleEndLogic>();
			BattleEndLogic battleEndLogic = this._battleEndLogic;
			if (battleEndLogic != null)
			{
				battleEndLogic.ChangeCanCheckForEndCondition(false);
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0002726C File Offset: 0x0002546C
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.Battle, true);
			base.Mission.IsFriendlyMission = false;
			base.Mission.IsInventoryAccessible = false;
			base.Mission.IsQuestScreenAccessible = false;
			base.Mission.DoesMissionRequireCivilianEquipment = false;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000272BC File Offset: 0x000254BC
		public override void OnMissionTick(float dt)
		{
			bool flag = !this._isMissionInitialized;
			if (flag)
			{
				this.InitializeMission();
				this._isMissionInitialized = true;
			}
			else
			{
				bool flag2 = !this._battleResolved;
				if (flag2)
				{
					this.CheckBattleResolved();
				}
				bool flag3 = this._isPlayerDefeated && base.Mission.CurrentTime - this._defeatStartTime >= 3f;
				if (flag3)
				{
					this.HandleForcedDefeatEnd();
				}
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00027334 File Offset: 0x00025534
		private void CheckBattleResolved()
		{
			bool flag = Agent.Main == null || !Agent.Main.IsActive();
			if (flag)
			{
				bool flag2 = !this._isPlayerDefeated;
				if (flag2)
				{
					this._battleResolved = true;
					this._isPlayerDefeated = true;
					this._defeatStartTime = base.Mission.CurrentTime;
				}
			}
			else
			{
				bool flag3 = this.GetActiveTrollCount() == 0;
				if (flag3)
				{
					this._battleResolved = true;
					this._playerCanLeave = true;
					BattleEndLogic battleEndLogic = this._battleEndLogic;
					if (battleEndLogic != null)
					{
						battleEndLogic.ChangeCanCheckForEndCondition(true);
					}
					MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
					if (playerMapEvent != null)
					{
						playerMapEvent.SetOverrideWinner(BattleSideEnum.Attacker);
					}
				}
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000273D4 File Offset: 0x000255D4
		private void HandleForcedDefeatEnd()
		{
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.Finish(true);
			}
			GameMenu.ActivateGameMenu("trollcave_defeat");
			base.Mission.EndMission();
			this._isPlayerDefeated = false;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00027418 File Offset: 0x00025618
		private void InitializeMission()
		{
			bool flag = base.Mission.PlayerTeam == null;
			if (flag)
			{
				base.Mission.PlayerTeam = base.Mission.AttackerTeam;
			}
			base.Mission.DeploymentPlan.MakeDefaultDeploymentPlans();
			this.CollectSpawnFrames();
			this.SpawnPlayer();
			this.SpawnPlayerTroops();
			this.SpawnTrolls();
			base.Mission.OnDeploymentFinished();
			this.SetupFormationOrders();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00027494 File Offset: 0x00025694
		private void CollectSpawnFrames()
		{
			this._enemySpawnFrames.Clear();
			foreach (string text in TrollCaveMissionController.NpcSpawnTags)
			{
				List<GameEntity> list = base.Mission.Scene.FindEntitiesWithTag(text).ToList<GameEntity>();
				foreach (GameEntity gameEntity in list)
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					this._enemySpawnFrames.Add(globalFrame);
				}
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00027544 File Offset: 0x00025744
		private MatrixFrame GetPlayerSpawnFrame()
		{
			foreach (string text in TrollCaveMissionController.PlayerSpawnTags)
			{
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag(text);
				bool flag = gameEntity != null;
				if (flag)
				{
					MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
					globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
					return globalFrame;
				}
			}
			return MatrixFrame.Identity;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000275B4 File Offset: 0x000257B4
		private MatrixFrame GetNextEnemySpawnFrame()
		{
			bool flag = this._enemySpawnFrames.Count == 0;
			MatrixFrame matrixFrame;
			if (flag)
			{
				matrixFrame = MatrixFrame.Identity;
			}
			else
			{
				MatrixFrame matrixFrame2 = this._enemySpawnFrames[this._enemySpawnIndex % this._enemySpawnFrames.Count];
				this._enemySpawnIndex++;
				matrixFrame = matrixFrame2;
			}
			return matrixFrame;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00027610 File Offset: 0x00025810
		private void SpawnPlayer()
		{
			bool flag = Agent.Main != null;
			if (!flag)
			{
				MatrixFrame playerSpawnFrame = this.GetPlayerSpawnFrame();
				MatrixFrame identity = MatrixFrame.Identity;
				bool flag2 = (in playerSpawnFrame) == (in identity);
				if (flag2)
				{
					playerSpawnFrame.origin = new Vec3(0f, 0f, 0f, -1f);
					playerSpawnFrame.rotation = Mat3.Identity;
				}
				using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
				{
					playerSpawnFrame.origin.z = base.Mission.Scene.GetGroundHeightAtPosition(playerSpawnFrame.origin, BodyFlags.CommonCollisionExcludeFlags);
				}
				CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
				AgentBuildData agentBuildData = new AgentBuildData(playerCharacter).Team(base.Mission.PlayerTeam).InitialPosition(in playerSpawnFrame.origin);
				Vec2 vec = playerSpawnFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).NoHorses(true).ClothingColor1(base.Mission.PlayerTeam.Color)
					.ClothingColor2(base.Mission.PlayerTeam.Color2)
					.TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, playerCharacter, -1, default(UniqueTroopDescriptor), false, false))
					.Controller(AgentControllerType.Player);
				Hero heroObject = playerCharacter.HeroObject;
				bool flag3 = ((heroObject != null) ? heroObject.ClanBanner : null) != null;
				if (flag3)
				{
					agentBuildData2.Banner(heroObject.ClanBanner);
				}
				Agent agent = base.Mission.SpawnAgent(agentBuildData2, false);
				agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000277B8 File Offset: 0x000259B8
		private void SpawnPlayerTroops()
		{
			bool flag = this._selectedTroops == null || this._selectedTroops.TotalManCount == 0;
			if (!flag)
			{
				MatrixFrame playerSpawnFrame = this.GetPlayerSpawnFrame();
				foreach (TroopRosterElement troopRosterElement in this._selectedTroops.GetTroopRoster())
				{
					bool isPlayerCharacter = troopRosterElement.Character.IsPlayerCharacter;
					if (!isPlayerCharacter)
					{
						for (int i = 0; i < troopRosterElement.Number; i++)
						{
							Vec3 vec = new Vec3(MBRandom.RandomFloat * 4f - 2f, MBRandom.RandomFloat * 4f - 2f, 0f, -1f);
							Vec3 vec2 = playerSpawnFrame.origin + vec;
							using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
							{
								vec2.z = base.Mission.Scene.GetGroundHeightAtPosition(vec2, BodyFlags.CommonCollisionExcludeFlags);
							}
							PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(PartyBase.MainParty, troopRosterElement.Character, -1, default(UniqueTroopDescriptor), false, false);
							base.Mission.SpawnTroop(partyAgentOrigin, true, true, false, false, 0, 0, true, true, true, new Vec3?(vec2), new Vec2?(playerSpawnFrame.rotation.f.AsVec2.Normalized()), null, null, FormationClass.NumberOfAllFormations, false);
							this._spawnedPlayerTroopCount++;
						}
					}
				}
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0002798C File Offset: 0x00025B8C
		private void SpawnTrolls()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_trolls");
			bool flag = @object == null;
			if (!flag)
			{
				int i = 0;
				while (i < this._trollCount)
				{
					MatrixFrame nextEnemySpawnFrame = this.GetNextEnemySpawnFrame();
					MatrixFrame identity = MatrixFrame.Identity;
					bool flag2 = (in nextEnemySpawnFrame) != (in identity);
					Vec3 vec;
					Vec2 vec2;
					if (flag2)
					{
						vec = nextEnemySpawnFrame.origin;
						vec2 = nextEnemySpawnFrame.rotation.f.AsVec2.Normalized();
						goto IL_00CC;
					}
					bool flag3 = Agent.Main != null;
					if (flag3)
					{
						vec = Agent.Main.Position + new Vec3(MBRandom.RandomFloat * 20f - 10f, MBRandom.RandomFloat * 20f - 10f, 0f, -1f);
						vec2 = Vec2.Forward;
						goto IL_00CC;
					}
					IL_01CE:
					i++;
					continue;
					IL_00CC:
					using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
					{
						vec.z = base.Mission.Scene.GetGroundHeightAtPosition(vec, BodyFlags.CommonCollisionExcludeFlags);
					}
					PartyAgentOrigin partyAgentOrigin = new PartyAgentOrigin(this._defenderParty.Party, @object, -1, default(UniqueTroopDescriptor), false, false);
					Agent agent = base.Mission.SpawnTroop(partyAgentOrigin, false, true, false, false, 0, 0, true, true, false, new Vec3?(vec), new Vec2?(vec2), null, null, FormationClass.NumberOfAllFormations, false);
					agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
					AgentFlag agentFlags = agent.GetAgentFlags();
					agent.SetAgentFlags((agentFlags | AgentFlag.CanGetAlarmed) & ~AgentFlag.CanRetreat);
					bool stealthMode = this._stealthMode;
					if (stealthMode)
					{
						agent.SetWatchState(Agent.WatchState.Patrolling);
						CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
						bool flag4 = component != null;
						if (flag4)
						{
							AgentNavigator agentNavigator = component.CreateAgentNavigator();
							agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>().AddBehavior<CautiousBehavior>();
						}
					}
					else
					{
						agent.SetWatchState(Agent.WatchState.Alarmed);
					}
					goto IL_01CE;
				}
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00027B90 File Offset: 0x00025D90
		private void SetupFormationOrders()
		{
			foreach (Formation formation in base.Mission.PlayerTeam.FormationsIncludingEmpty)
			{
				bool flag = formation.CountOfUnits > 0;
				if (flag)
				{
					formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
				}
				formation.PlayerOwner = Agent.Main;
			}
			base.Mission.PlayerTeam.PlayerOrderController.Owner = Agent.Main;
			base.Mission.PlayerTeam.PlayerOrderController.SelectAllFormations(false);
			foreach (Formation formation2 in base.Mission.DefenderTeam.FormationsIncludingEmpty)
			{
				bool flag2 = formation2.CountOfUnits > 0;
				if (flag2)
				{
					formation2.SetMovementOrder(MovementOrder.MovementOrderCharge);
					formation2.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
				}
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00027CBC File Offset: 0x00025EBC
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = true;
			return null;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00027CD4 File Offset: 0x00025ED4
		public override void OnRetreatMission()
		{
			bool flag = PlayerEncounter.Current != null;
			if (flag)
			{
				PlayerEncounter.Finish(true);
			}
			bool flag2 = this.GetActiveTrollCount() > 0;
			if (flag2)
			{
				GameMenu.ActivateGameMenu("trollcave_retreat");
			}
			base.OnRetreatMission();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00027D18 File Offset: 0x00025F18
		private int GetActiveTrollCount()
		{
			int num = 0;
			foreach (Agent agent in base.Mission.Agents)
			{
				bool flag = agent.IsHuman && agent.IsActive() && agent.Team == base.Mission.DefenderTeam;
				if (flag)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00027DA8 File Offset: 0x00025FA8
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool flag = !this._isMissionInitialized;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.GetActiveTrollCount() == 0;
				if (flag3)
				{
					missionResult = MissionResult.CreateSuccessful(base.Mission, false);
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00027DEC File Offset: 0x00025FEC
		public void StartSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00027DEF File Offset: 0x00025FEF
		public void StopSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00027DF2 File Offset: 0x00025FF2
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00027DF5 File Offset: 0x00025FF5
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return side == BattleSideEnum.Defender && this.GetActiveTrollCount() == 0;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00027E06 File Offset: 0x00026006
		public float GetReinforcementInterval()
		{
			return 0f;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00027E0D File Offset: 0x0002600D
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00027E10 File Offset: 0x00026010
		public int GetNumberOfPlayerControllableTroops()
		{
			return this._spawnedPlayerTroopCount;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00027E18 File Offset: 0x00026018
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return Enumerable.Empty<IAgentOriginBase>();
		}

		// Token: 0x04000207 RID: 519
		private const string TrollTroopId = "tor_gs_trolls";

		// Token: 0x04000208 RID: 520
		private static readonly string[] PlayerSpawnTags = new string[] { "sp_player", "spawnpoint_player" };

		// Token: 0x04000209 RID: 521
		private static readonly string[] NpcSpawnTags = new string[] { "sp_npc_idle", "sp_npc_wait", "sp_npc_sleep", "npc_common" };

		// Token: 0x0400020A RID: 522
		private readonly TroopRoster _selectedTroops;

		// Token: 0x0400020B RID: 523
		private readonly int _trollCount;

		// Token: 0x0400020C RID: 524
		private readonly bool _stealthMode;

		// Token: 0x0400020D RID: 525
		private readonly MobileParty _defenderParty;

		// Token: 0x0400020E RID: 526
		private const float DefeatDelaySeconds = 3f;

		// Token: 0x0400020F RID: 527
		private List<MatrixFrame> _enemySpawnFrames = new List<MatrixFrame>();

		// Token: 0x04000210 RID: 528
		private int _enemySpawnIndex;

		// Token: 0x04000211 RID: 529
		private bool _isMissionInitialized;

		// Token: 0x04000212 RID: 530
		private int _spawnedPlayerTroopCount;

		// Token: 0x04000213 RID: 531
		private bool _playerCanLeave;

		// Token: 0x04000214 RID: 532
		private bool _battleResolved;

		// Token: 0x04000215 RID: 533
		private BattleEndLogic _battleEndLogic;

		// Token: 0x04000216 RID: 534
		private bool _isPlayerDefeated;

		// Token: 0x04000217 RID: 535
		private float _defeatStartTime;
	}
}
