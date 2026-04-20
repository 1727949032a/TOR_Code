using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.Missions.MissionLogics.Arena;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.HarmonyPatches;
using TOR_Core.Missions;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017D RID: 381
	public static class MissionExtensions
	{
		// Token: 0x06000AF4 RID: 2804 RVA: 0x0006B308 File Offset: 0x00069508
		public static void AddMissionLogicAtIndexOf(this Mission mission, MissionLogic missionCombatantsLogic, MissionLogic torMissionCombatantsLogic)
		{
			int num = mission.MissionBehaviors.FindIndex((MissionBehavior item) => item.GetType() == missionCombatantsLogic.GetType());
			int num2 = mission.MissionLogics.FindIndex((MissionLogic item) => item.GetType() == missionCombatantsLogic.GetType());
			mission.RemoveMissionBehavior(missionCombatantsLogic);
			mission.AddMissionBehavior(torMissionCombatantsLogic);
			mission.MissionBehaviors.Remove(torMissionCombatantsLogic);
			mission.MissionLogics.Remove(torMissionCombatantsLogic);
			mission.MissionBehaviors.Insert(num, torMissionCombatantsLogic);
			mission.MissionLogics.Insert(num2, torMissionCombatantsLogic);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0006B3A0 File Offset: 0x000695A0
		public static void RemoveMissionBehaviourIfNotNull(this Mission mission, MissionBehavior behavior)
		{
			bool flag = behavior != null;
			if (flag)
			{
				mission.RemoveMissionBehavior(behavior);
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0006B3C0 File Offset: 0x000695C0
		public static bool IsArenaMission(this Mission mission)
		{
			return mission.GetMissionBehavior<ArenaPracticeFightMissionController>() != null || mission.CombatType == Mission.MissionCombatType.ArenaCombat || mission.Scene.GetName().ToLowerInvariant().Contains("arena");
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0006B400 File Offset: 0x00069600
		public static bool IsDuelMission(this Mission mission)
		{
			return mission.GetMissionBehavior<DuelFightMissionController>() != null;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0006B41C File Offset: 0x0006961C
		public static bool IsJoustMission(this Mission mission)
		{
			return mission.GetMissionBehavior<JoustFightMissionController>() != null;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0006B438 File Offset: 0x00069638
		public static int GetArtillerySlotsLeftForTeam(this Mission mission, Team team)
		{
			int num = 0;
			AbilityManagerMissionLogic missionBehavior = mission.GetMissionBehavior<AbilityManagerMissionLogic>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				num = missionBehavior.GetArtillerySlotsLeftForTeam(team);
			}
			return num;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0006B468 File Offset: 0x00069668
		public static List<Team> GetEnemyTeamsOf(this Mission mission, Team team)
		{
			return mission.Teams.Where((Team x) => x.IsEnemyOf(team)).ToList<Team>();
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0006B4A4 File Offset: 0x000696A4
		public static List<Team> GetAllyTeamsOf(this Mission mission, Team team)
		{
			return mission.Teams.Where((Team x) => x.IsFriendOf(team)).ToList<Team>();
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0006B4E0 File Offset: 0x000696E0
		public static Mission.Missile AddCustomMissileWithWeaponDamage(this Mission mission, Agent shooterAgent, MissionWeapon missileWeapon, Vec3 position, Vec3 direction, Mat3 orientation, float baseSpeed, float speed, bool addRigidBody, MissionObject missionObjectToIgnore = null, int forcedMissileIndex = -1)
		{
			MissionPatches.UseWeaponDamageForCustomMissile = true;
			Mission.Missile missile;
			try
			{
				missile = mission.AddCustomMissile(shooterAgent, missileWeapon, position, direction, orientation, baseSpeed, speed, addRigidBody, missionObjectToIgnore, forcedMissileIndex);
			}
			finally
			{
				MissionPatches.UseWeaponDamageForCustomMissile = false;
			}
			return missile;
		}
	}
}
