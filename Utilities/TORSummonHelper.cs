using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000052 RID: 82
	public static class TORSummonHelper
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00008C48 File Offset: 0x00006E48
		private static ActionIndexCache ActRaiseFromGround
		{
			get
			{
				bool flag = TORSummonHelper._actRaiseFromGround == null;
				if (flag)
				{
					TORSummonHelper._actRaiseFromGround = new ActionIndexCache?(ActionIndexCache.Create("act_raisefromground"));
				}
				return TORSummonHelper._actRaiseFromGround.Value;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00008C89 File Offset: 0x00006E89
		public static void ResetInitialSpawnedTroopCount()
		{
			TORSummonHelper._initialSpawnedTroopCount = 0;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00008C92 File Offset: 0x00006E92
		public static void RegisterInitialTroopsSpawned(int troopCount)
		{
			TORSummonHelper._initialSpawnedTroopCount += troopCount;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00008CA4 File Offset: 0x00006EA4
		public static int GetCurrentActiveAgentCount()
		{
			bool flag = Mission.Current == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				num = Mission.Current.Agents.CountQ((Agent a) => a.IsActive());
			}
			return num;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00008CF4 File Offset: 0x00006EF4
		public static int GetInitialSpawnBasedAgentLimit()
		{
			return MathF.Floor((float)TORSummonHelper._initialSpawnedTroopCount * 1.6f);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00008D18 File Offset: 0x00006F18
		public static int GetInitialSpawnBasedAvailableSummonSlots()
		{
			return Math.Max(0, TORSummonHelper.GetInitialSpawnBasedAgentLimit() - TORSummonHelper.GetCurrentActiveAgentCount());
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00008D3C File Offset: 0x00006F3C
		public static AgentBuildData GetAgentBuildData(Agent caster, string summonedUnitID)
		{
			BasicCharacterObject @object = MBObjectManager.Instance.GetObject<BasicCharacterObject>(summonedUnitID);
			bool flag = @object == null;
			AgentBuildData agentBuildData;
			if (flag)
			{
				agentBuildData = null;
			}
			else
			{
				IAgentOriginBase agentOriginBase = new SummonedAgentOrigin(caster, @object);
				Formation formation = caster.Team.GetFormation(FormationClass.Infantry);
				bool flag2 = formation == null;
				if (flag2)
				{
					formation = caster.Formation;
				}
				AgentBuildData agentBuildData2 = new AgentBuildData(@object).Team(caster.Team).Formation(formation).ClothingColor1(caster.Team.Color)
					.ClothingColor2(caster.Team.Color2)
					.Equipment(@object.FirstBattleEquipment)
					.TroopOrigin(agentOriginBase)
					.IsReinforcement(true)
					.InitialDirection(in Vec2.Forward);
				agentBuildData = agentBuildData2;
			}
			return agentBuildData;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00008DF0 File Offset: 0x00006FF0
		public static int GetCurrentAgentCount()
		{
			bool flag = Mission.Current == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				num = Mission.Current.AllAgents.Count;
			}
			return num;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00008E24 File Offset: 0x00007024
		public static int GetMissionAgentLimit()
		{
			return Math.Max(0, MissionAgentSpawnLogic.MaxNumberOfAgentsForMission - 150);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00008E48 File Offset: 0x00007048
		public static int GetAvailableSummonSlots()
		{
			int num = Math.Max(0, TORSummonHelper.GetMissionAgentLimit() - TORSummonHelper.GetCurrentAgentCount());
			bool flag = TORSummonHelper._initialSpawnedTroopCount < 200;
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				int initialSpawnBasedAvailableSummonSlots = TORSummonHelper.GetInitialSpawnBasedAvailableSummonSlots();
				num2 = Math.Min(num, initialSpawnBasedAvailableSummonSlots);
			}
			return num2;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00008E90 File Offset: 0x00007090
		public static bool CanSummon()
		{
			return TORSummonHelper.GetAvailableSummonSlots() >= 5;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00008EB0 File Offset: 0x000070B0
		public static bool CanSummonCount(int count)
		{
			return TORSummonHelper.GetAvailableSummonSlots() >= count;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00008ED0 File Offset: 0x000070D0
		public static int GetClampedSummonCount(int desiredCount)
		{
			return Math.Min(desiredCount, TORSummonHelper.GetAvailableSummonSlots());
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00008EF0 File Offset: 0x000070F0
		public static Agent SpawnAgent(AgentBuildData buildData, Vec3 position, bool withAnimation = false)
		{
			Agent agent = Mission.Current.SpawnAgent(buildData, false);
			Vec3 vec = position;
			Mission.Current.Scene.GetNavigationMeshForPosition(in position);
			bool flag = Mission.Current.Scene.GetNavigationMeshForPosition(in position) == UIntPtr.Zero;
			if (flag)
			{
				vec = Mission.Current.GetRandomPositionAroundPoint(position, 0.05f, 5f, true);
			}
			agent.TeleportToPosition(vec);
			agent.FadeIn();
			agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
			agent.SetWatchState(Agent.WatchState.Alarmed);
			if (withAnimation)
			{
				Agent agent2 = agent;
				int num = 0;
				ActionIndexCache actRaiseFromGround = TORSummonHelper.ActRaiseFromGround;
				agent2.SetActionChannel(num, in actRaiseFromGround, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				agent.SetCurrentActionProgress(0, 0f);
				agent.SetCurrentActionSpeed(0, 1f);
			}
			return agent;
		}

		// Token: 0x04000099 RID: 153
		public const int AgentSafetyBuffer = 150;

		// Token: 0x0400009A RID: 154
		public const int MinSlotsForSummoning = 5;

		// Token: 0x0400009B RID: 155
		public const float InitialSpawnAgentCapMultiplier = 1.6f;

		// Token: 0x0400009C RID: 156
		public const int SoftCapThreshold = 200;

		// Token: 0x0400009D RID: 157
		private static int _initialSpawnedTroopCount;

		// Token: 0x0400009E RID: 158
		private static ActionIndexCache? _actRaiseFromGround;
	}
}
