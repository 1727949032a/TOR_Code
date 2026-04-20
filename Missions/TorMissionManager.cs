using System;
using System.Collections.Generic;
using SandBox;
using SandBox.Conversation.MissionLogics;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Arena;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.TroopSuppliers;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers.Logic;
using TOR_Core.BattleMechanics.CustomArenaModes;
using TOR_Core.CampaignMechanics.TORCustomSettlement;

namespace TOR_Core.Missions
{
	// Token: 0x020000AA RID: 170
	[MissionManager]
	public static class TorMissionManager
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x000289B8 File Offset: 0x00026BB8
		[MissionMethod]
		public static Mission OpenArcheryContestMission(string scene, ArcheryContestTournamentGame tournamentGame, Settlement settlement, CultureObject culture, bool isPlayerParticipating)
		{
			return MissionState.OpenNew("ArcheryContestFight", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "", false, DecalAtlasGroup.Town), delegate(Mission missionController)
			{
				ArcheryContestMissionController archeryContestMissionController = new ArcheryContestMissionController(culture);
				return new <>z__ReadOnlyArray<MissionBehavior>(new MissionBehavior[]
				{
					new CampaignMissionComponent(),
					new EquipmentControllerLeaveLogic(),
					archeryContestMissionController,
					new ArcheryContestTournamentBehavior(tournamentGame, settlement, archeryContestMissionController, isPlayerParticipating),
					new AgentVictoryLogic(),
					new MissionAgentPanicHandler(),
					new AgentHumanAILogic(),
					new ArenaAgentStateDeciderLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionOptionsComponent(),
					new HighlightsController(),
					new SandboxHighlightsController()
				});
			}, true, true);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00028A14 File Offset: 0x00026C14
		[MissionMethod]
		public static Mission OpenJoustingFightMission(string scene, JoustTournamentGame tournamentGame, Settlement settlement, CultureObject culture, bool isPlayerParticipating)
		{
			return MissionState.OpenNew("JoustFight", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "", false, DecalAtlasGroup.Town), delegate(Mission missionController)
			{
				JoustFightMissionController joustFightMissionController = new JoustFightMissionController(culture);
				return new <>z__ReadOnlyArray<MissionBehavior>(new MissionBehavior[]
				{
					new CampaignMissionComponent(),
					new EquipmentControllerLeaveLogic(),
					joustFightMissionController,
					new JoustTournamentBehavior(tournamentGame, settlement, joustFightMissionController, isPlayerParticipating),
					new AgentVictoryLogic(),
					new MissionAgentPanicHandler(),
					new AgentHumanAILogic(),
					new ArenaAgentStateDeciderLogic(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionOptionsComponent(),
					new HighlightsController(),
					new SandboxHighlightsController()
				});
			}, true, true);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00028A70 File Offset: 0x00026C70
		[MissionMethod]
		public static Mission OpenDuelMission(Action<bool> onMissionEnd, Hero duelHero = null, string scene = "TOR_duel_001", bool useRapier = true)
		{
			return MissionState.OpenNew("InkDuelFight", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "", false, DecalAtlasGroup.All), (Mission mission) => new MissionBehavior[]
			{
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new MissionBasicTeamLogic(),
				new MissionAgentLookHandler(),
				new BasicLeaveMissionLogic(false),
				new LeaveMissionLogic("settlement_player_unconscious"),
				new AgentHumanAILogic(),
				new MissionConversationLogic(),
				new DuelFightMissionController(onMissionEnd, duelHero, useRapier),
				new TORMissionAgentHandler(null),
				new HeroSkillHandler(),
				new MissionFightHandler(),
				new MissionFacialAnimationHandler(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(10f),
				new EquipmentControllerLeaveLogic()
			}, true, true);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00028AC4 File Offset: 0x00026CC4
		[MissionMethod]
		public static Mission OpenQuestMission(string scene, PartyTemplateObject enemyPartyTemplate, int enemyCount = 8, Action<bool> onMissionEnd = null, bool forceUsableMachineActivation = false)
		{
			return MissionState.OpenNew("QuestFight", SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "", false, DecalAtlasGroup.All), (Mission mission) => new <>z__ReadOnlyArray<MissionBehavior>(new MissionBehavior[]
			{
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new MissionBasicTeamLogic(),
				new MissionAgentLookHandler(),
				new BasicLeaveMissionLogic(false),
				new LeaveMissionLogic("settlement_player_unconscious"),
				new AgentHumanAILogic(),
				new MissionConversationLogic(),
				new QuestFightMissionController(enemyPartyTemplate, enemyCount, onMissionEnd, forceUsableMachineActivation),
				new TORMissionAgentHandler(null),
				new HeroSkillHandler(),
				new MissionFightHandler(),
				new MissionFacialAnimationHandler(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(10f),
				new EquipmentControllerLeaveLogic()
			}), true, true);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00028B20 File Offset: 0x00026D20
		[MissionMethod]
		public static Mission OpenGraveyardMission()
		{
			MissionInitializerRecord missionInitializerRecord = SandBoxMissions.CreateSandBoxMissionInitializerRecord("TOR_graveyard_01_atmo_w_night", "", false, DecalAtlasGroup.All);
			return MissionState.OpenNew("Battle", missionInitializerRecord, delegate(Mission mission)
			{
				IMissionTroopSupplier[] array = new IMissionTroopSupplier[]
				{
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, BattleSideEnum.Defender, null, null),
					new PartyGroupTroopSupplier(MapEvent.PlayerMapEvent, BattleSideEnum.Attacker, null, null)
				};
				List<MissionBehavior> list = new List<MissionBehavior>(18)
				{
					new MissionAgentSpawnLogic(array, BattleSideEnum.Defender, Mission.BattleSizeType.Battle),
					new BattlePowerCalculationLogic(),
					new BattleSpawnLogic("battle_set"),
					new GraveyardFightMissionController(),
					new CampaignMissionComponent(),
					new BattleAgentLogic(),
					new MountAgentLogic(),
					new MissionOptionsComponent(),
					new BattleEndLogic(),
					new MissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Defender), MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Attacker), Mission.MissionTeamAITypeEnum.FieldBattle, false),
					new BattleObserverMissionLogic(),
					new AgentHumanAILogic(),
					new AgentVictoryLogic(),
					new MissionAgentPanicHandler(),
					new BattleMissionAgentInteractionLogic(),
					new AgentMoraleInteractionLogic(),
					new AssignPlayerRoleInTeamMissionController(true, false, false, null),
					new BannerBearerLogic()
				};
				Hero leaderHero = MapEvent.PlayerMapEvent.AttackerSide.LeaderParty.LeaderHero;
				TextObject textObject = ((leaderHero != null) ? leaderHero.Name : null);
				Hero leaderHero2 = MapEvent.PlayerMapEvent.DefenderSide.LeaderParty.LeaderHero;
				list.Add(new SandboxGeneralsAndCaptainsAssignmentLogic(textObject, (leaderHero2 != null) ? leaderHero2.Name : null, null, null, false));
				list.Add(new EquipmentControllerLeaveLogic());
				list.Add(new MissionHardBorderPlacer());
				list.Add(new MissionBoundaryPlacer());
				list.Add(new MissionBoundaryCrossingHandler(10f));
				list.Add(new HighlightsController());
				list.Add(new BattleHighlightsController());
				list.Add(new BattleDeploymentMissionController(false));
				list.Add(new BattleDeploymentHandler(false));
				return list.ToArray();
			}, true, true);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00028B70 File Offset: 0x00026D70
		[MissionMethod]
		public static Mission OpenBrawlFightMission(Location location, TroopRoster playerSideTroops, TroopRoster enemyPartyRoster, int enemyPartySize, Action<BrawlMissionResult> onMissionEnd = null)
		{
			return MissionState.OpenNew("BrawlFight", SandBoxMissions.CreateSandBoxMissionInitializerRecord(location.GetSceneName(3), "", false, DecalAtlasGroup.All), (Mission mission) => new <>z__ReadOnlyArray<MissionBehavior>(new MissionBehavior[]
			{
				new MissionOptionsComponent(),
				new CampaignMissionComponent(),
				new MissionAgentLookHandler(),
				new BattleSpawnLogic("battle_set"),
				new AgentHumanAILogic(),
				new BrawlMissionController(playerSideTroops, enemyPartyRoster, enemyPartySize, onMissionEnd),
				new HeroSkillHandler(),
				new MissionFightHandler(),
				new MissionFacialAnimationHandler(),
				new MissionHardBorderPlacer(),
				new MissionBoundaryPlacer(),
				new MissionBoundaryCrossingHandler(10f),
				new EquipmentControllerLeaveLogic()
			}), true, true);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00028BD0 File Offset: 0x00026DD0
		[MissionMethod]
		public static Mission OpenTrollCaveMission(TroopRoster selectedTroops, int trollCount, MobileParty defenderParty, bool stealthMode = false, string scene = "TOR_troll_hideout_01")
		{
			MissionInitializerRecord missionInitializerRecord = SandBoxMissions.CreateSandBoxMissionInitializerRecord(scene, "", false, DecalAtlasGroup.All);
			return MissionState.OpenNew("TrollCaveFight", missionInitializerRecord, delegate(Mission mission)
			{
				List<MissionBehavior> list = new List<MissionBehavior>(19)
				{
					new MissionOptionsComponent(),
					new CampaignMissionComponent(),
					new BattleEndLogic(),
					new MissionCombatantsLogic(MobileParty.MainParty.MapEvent.InvolvedParties, PartyBase.MainParty, MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Defender), MobileParty.MainParty.MapEvent.GetLeaderParty(BattleSideEnum.Attacker), Mission.MissionTeamAITypeEnum.NoTeamAI, false),
					new BattleObserverMissionLogic(),
					new BattleAgentLogic(),
					new AgentVictoryLogic(),
					new MissionAgentLookHandler(),
					new AgentHumanAILogic(),
					new MissionAgentPanicHandler(),
					new AgentMoraleInteractionLogic(),
					new TrollCaveMissionController(selectedTroops, trollCount, defenderParty, stealthMode),
					new HeroSkillHandler(),
					new MissionFightHandler(),
					new MissionFacialAnimationHandler(),
					new MissionHardBorderPlacer(),
					new MissionBoundaryPlacer(),
					new MissionBoundaryCrossingHandler(10f),
					new EquipmentControllerLeaveLogic()
				};
				return list.ToArray();
			}, true, true);
		}
	}
}
