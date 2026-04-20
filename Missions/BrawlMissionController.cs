using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;

namespace TOR_Core.Missions
{
	// Token: 0x020000A3 RID: 163
	public class BrawlMissionController : MissionLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00024604 File Offset: 0x00022804
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0002460C File Offset: 0x0002280C
		public bool PlayerCanLeave { get; set; } = false;

		// Token: 0x06000451 RID: 1105 RVA: 0x00024618 File Offset: 0x00022818
		public BrawlMissionController(TroopRoster playerSideTroops, TroopRoster enemyRoster, int enemyPartySize, Action<BrawlMissionResult> onMissionEnd = null)
		{
			base.OnBehaviorInitialize();
			this._enemyPartySize = enemyPartySize;
			this._enemyRoster = enemyRoster;
			this._onMissionEnd = onMissionEnd;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00024670 File Offset: 0x00022870
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.StartUp, true);
			base.Mission.IsInventoryAccessible = false;
			base.Mission.IsQuestScreenAccessible = true;
			base.Mission.DoesMissionRequireCivilianEquipment = false;
			this.CollectSpawnFrames();
			this.SetupBrawlTeams();
			this.SpawnPlayer();
			this.SpawnPlayerHeroes();
			this.SpawnEnemies();
			this._scores = new Dictionary<Hero, int>();
			this._losses = new List<Hero>();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000246EC File Offset: 0x000228EC
		private void SetupBrawlTeams()
		{
			this._brawlTeams.Clear();
			uint[] array = new uint[] { 4278190335U, 4278255360U, 4294901760U, 4294967040U };
			Team team = base.Mission.Teams.Add(BattleSideEnum.Defender, array[0], array[0], null, true, false, true);
			this._brawlTeams.Add(team);
			for (int i = 1; i < 4; i++)
			{
				Team team2 = base.Mission.Teams.Add(BattleSideEnum.Attacker, array[i], array[i], null, true, false, true);
				this._brawlTeams.Add(team2);
			}
			for (int j = 0; j < this._brawlTeams.Count; j++)
			{
				for (int k = j + 1; k < this._brawlTeams.Count; k++)
				{
					this._brawlTeams[j].SetIsEnemyOf(this._brawlTeams[k], true);
				}
			}
			base.Mission.PlayerTeam = this._brawlTeams[0];
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00024800 File Offset: 0x00022A00
		private List<Team> GetEnemyTeams()
		{
			return this._brawlTeams.Skip(1).ToList<Team>();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00024824 File Offset: 0x00022A24
		private void CollectSpawnFrames()
		{
			this._spawnFrames.Clear();
			List<GameEntity> list = base.Mission.Scene.FindEntitiesWithTag("sp_arena").ToList<GameEntity>();
			bool flag = list.Count == 0;
			if (flag)
			{
				list = base.Mission.Scene.FindEntitiesWithTag("npc_common").ToList<GameEntity>();
			}
			bool flag2 = list.Count == 0;
			if (flag2)
			{
				list = base.Mission.Scene.FindEntitiesWithTag("spawnpoint_player").ToList<GameEntity>();
			}
			foreach (GameEntity gameEntity in list)
			{
				MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
				globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				this._spawnFrames.Add(globalFrame);
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00024910 File Offset: 0x00022B10
		private MatrixFrame GetNextSpawnFrame()
		{
			bool flag = this._spawnFrames.Count == 0;
			MatrixFrame matrixFrame;
			if (flag)
			{
				matrixFrame = MatrixFrame.Identity;
			}
			else
			{
				MatrixFrame matrixFrame2 = this._spawnFrames[this._spawnFrameIndex % this._spawnFrames.Count];
				this._spawnFrameIndex++;
				matrixFrame = matrixFrame2;
			}
			return matrixFrame;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0002496C File Offset: 0x00022B6C
		private void SpawnPlayer()
		{
			MatrixFrame matrixFrame = MatrixFrame.Identity;
			GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("spawnpoint_player");
			bool flag = gameEntity != null;
			if (flag)
			{
				matrixFrame = gameEntity.GetGlobalFrame();
				matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			else
			{
				matrixFrame = this.GetNextSpawnFrame();
			}
			CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
			AgentBuildData agentBuildData = new AgentBuildData(playerCharacter).Team(base.Mission.PlayerTeam).InitialPosition(in matrixFrame.origin);
			Vec2 vec = matrixFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).CivilianEquipment(false).NoHorses(true)
				.NoWeapons(false)
				.ClothingColor1(base.Mission.PlayerTeam.Color)
				.ClothingColor2(base.Mission.PlayerTeam.Color2)
				.TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, playerCharacter, -1, default(UniqueTroopDescriptor), false, false))
				.MountKey(MountCreationKey.GetRandomMountKeyString(playerCharacter.Equipment[EquipmentIndex.ArmorItemEndSlot].Item, playerCharacter.GetMountKeySeed()))
				.Controller(AgentControllerType.Player);
			Hero heroObject = playerCharacter.HeroObject;
			bool flag2 = ((heroObject != null) ? heroObject.ClanBanner : null) != null;
			if (flag2)
			{
				agentBuildData2.Banner(playerCharacter.HeroObject.ClanBanner);
			}
			Agent agent = base.Mission.SpawnAgent(agentBuildData2, false);
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			for (int i = 0; i < 3; i++)
			{
				Agent.Main.AgentVisuals.GetSkeleton().TickAnimations(0.1f, Agent.Main.AgentVisuals.GetGlobalFrame(), true);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00024B20 File Offset: 0x00022D20
		private void SpawnPlayerHeroes()
		{
			bool flag = MobileParty.MainParty == null;
			if (!flag)
			{
				List<CharacterObject> list = (from t in MobileParty.MainParty.MemberRoster.GetTroopRoster()
					where t.Character.IsHero && t.Character.HeroObject != Hero.MainHero
					select t.Character).ToList<CharacterObject>();
				foreach (CharacterObject characterObject in list)
				{
					this.SpawnBrawlAgent(characterObject, base.Mission.PlayerTeam);
				}
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00024BF0 File Offset: 0x00022DF0
		private void SpawnEnemies()
		{
			bool flag = this._enemyRoster == null;
			if (!flag)
			{
				List<CharacterObject> list = (from e in this._enemyRoster.ToFlattenedRoster()
					select e.Troop).ToList<CharacterObject>();
				bool flag2 = list.Count == 0;
				if (!flag2)
				{
					List<Team> enemyTeams = this.GetEnemyTeams();
					int num = 0;
					for (int i = 0; i < this._enemyPartySize; i++)
					{
						Team team = enemyTeams[num % enemyTeams.Count];
						CharacterObject characterObject = list[i % list.Count];
						this.SpawnBrawlAgent(characterObject, team);
						num++;
					}
				}
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00024CAC File Offset: 0x00022EAC
		private Agent SpawnBrawlAgent(CharacterObject character, Team team)
		{
			MatrixFrame nextSpawnFrame = this.GetNextSpawnFrame();
			MatrixFrame identity = MatrixFrame.Identity;
			bool flag = (in nextSpawnFrame) == (in identity);
			Agent agent;
			if (flag)
			{
				agent = null;
			}
			else
			{
				using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
				{
					nextSpawnFrame.origin.z = base.Mission.Scene.GetGroundHeightAtPosition(nextSpawnFrame.origin, BodyFlags.CommonCollisionExcludeFlags);
				}
				IAgentOriginBase agentOriginBase = new SimpleAgentOrigin(character, -1, null, default(UniqueTroopDescriptor));
				AgentBuildData agentBuildData = new AgentBuildData(character).Team(team).Equipment(character.FirstBattleEquipment).TroopOrigin(agentOriginBase)
					.InitialPosition(in nextSpawnFrame.origin);
				Vec2 vec = nextSpawnFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(in vec).NoHorses(true).CivilianEquipment(false)
					.ClothingColor1(team.Color)
					.ClothingColor2(team.Color2);
				Agent agent2 = base.Mission.SpawnAgent(agentBuildData2, false);
				agent2.FadeIn();
				bool isAIControlled = agent2.IsAIControlled;
				if (isAIControlled)
				{
					agent2.SetWatchState(Agent.WatchState.Alarmed);
				}
				agent = agent2;
			}
			return agent;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00024DEC File Offset: 0x00022FEC
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			MissionResult missionResult = base.Mission.MissionResult;
			canLeave = (missionResult != null && missionResult.BattleResolved && missionResult.PlayerVictory) || this.PlayerCanLeave;
			bool flag = !canLeave;
			if (flag)
			{
				MBInformationManager.AddQuickInformation(TORTextHelper.GetTextObject("tor_brawl_cannot_leave", "You may not leave until finishing the brawl.", false), 0, null, null, "");
			}
			else
			{
				Mission.Current.EndMission();
			}
			return null;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00024E64 File Offset: 0x00023064
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			bool flag = affectorAgent != null && affectorAgent == Agent.Main && affectedAgent.IsHuman;
			if (flag)
			{
				Hero hero = Agent.Main.GetHero();
				bool flag2 = hero != null;
				if (flag2)
				{
					bool flag3 = !this._scores.ContainsKey(hero);
					if (flag3)
					{
						this._scores.Add(hero, 1);
					}
					else
					{
						Dictionary<Hero, int> scores = this._scores;
						Hero hero2 = hero;
						int num = scores[hero2];
						scores[hero2] = num + 1;
					}
				}
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00024EE8 File Offset: 0x000230E8
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			bool playerDefeated = missionResult.PlayerDefeated;
			if (playerDefeated)
			{
				this.PlayerCanLeave = true;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00024F0C File Offset: 0x0002310C
		private int GetTotalEnemyCount()
		{
			int num = 0;
			foreach (Agent agent in base.Mission.Agents)
			{
				bool flag = agent.IsHuman && agent.IsActive() && agent.Team != base.Mission.PlayerTeam;
				if (flag)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00024FA0 File Offset: 0x000231A0
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool flag = Agent.Main == null || !Agent.Main.IsActive();
			bool flag2;
			if (flag)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				BrawlMissionResult brawlMissionResult = new BrawlMissionResult(missionResult, this._scores, this._losses);
				Action<BrawlMissionResult> onMissionEnd = this._onMissionEnd;
				if (onMissionEnd != null)
				{
					onMissionEnd(brawlMissionResult);
				}
				flag2 = true;
			}
			else
			{
				bool flag3 = this.GetTotalEnemyCount() == 0;
				if (flag3)
				{
					missionResult = MissionResult.CreateSuccessful(base.Mission, false);
					BrawlMissionResult brawlMissionResult2 = new BrawlMissionResult(missionResult, this._scores, this._losses);
					Action<BrawlMissionResult> onMissionEnd2 = this._onMissionEnd;
					if (onMissionEnd2 != null)
					{
						onMissionEnd2(brawlMissionResult2);
					}
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00025050 File Offset: 0x00023250
		public void StartSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00025053 File Offset: 0x00023253
		public void StopSpawner(BattleSideEnum side)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00025056 File Offset: 0x00023256
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00025059 File Offset: 0x00023259
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return true;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0002505C File Offset: 0x0002325C
		public float GetReinforcementInterval()
		{
			return 1f;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00025063 File Offset: 0x00023263
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return Enumerable.Empty<IAgentOriginBase>();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0002506A File Offset: 0x0002326A
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return false;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0002506D File Offset: 0x0002326D
		public int GetNumberOfPlayerControllableTroops()
		{
			return 0;
		}

		// Token: 0x040001D9 RID: 473
		private TroopRoster _enemyRoster;

		// Token: 0x040001DA RID: 474
		private int _enemyPartySize;

		// Token: 0x040001DB RID: 475
		private readonly Action<BrawlMissionResult> _onMissionEnd;

		// Token: 0x040001DD RID: 477
		private Dictionary<Hero, int> _scores;

		// Token: 0x040001DE RID: 478
		private List<Hero> _losses;

		// Token: 0x040001DF RID: 479
		private const int NumberOfTeams = 4;

		// Token: 0x040001E0 RID: 480
		private List<Team> _brawlTeams = new List<Team>();

		// Token: 0x040001E1 RID: 481
		private List<MatrixFrame> _spawnFrames = new List<MatrixFrame>();

		// Token: 0x040001E2 RID: 482
		private int _spawnFrameIndex = 0;
	}
}
