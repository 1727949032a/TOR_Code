using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.Voice;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F2 RID: 242
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class AgentPatches
	{
		// Token: 0x0600065F RID: 1631 RVA: 0x00031FCC File Offset: 0x000301CC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Agent), "MakeVoice")]
		public static bool MakeVoicePatch(Agent __instance, SkinVoiceManager.SkinVoiceType voiceType)
		{
			bool flag = __instance.IsFemale || !TORConfig.UseAlternativeVoiceManager;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				AgentVoiceComponent component = __instance.GetComponent<AgentVoiceComponent>();
				bool flag3 = component != null;
				if (flag3)
				{
					component.PlayVoiceNonVanilla(voiceType);
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00032014 File Offset: 0x00030214
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Agent), "GetBattleImportance")]
		public static void BattleImportancePatch(ref float __result, Agent __instance)
		{
			bool flag = __instance.IsExpendable();
			if (flag)
			{
				__result = 0f;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00032038 File Offset: 0x00030238
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Agent), "CombatActionsEnabled", MethodType.Getter)]
		public static void CombatActionsEnabledPatch(ref bool __result, Agent __instance)
		{
			bool flag = __instance.IsMainAgent & __result;
			if (flag)
			{
				AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
				bool flag2 = missionBehavior != null && missionBehavior.ShouldSuppressCombatActions;
				if (flag2)
				{
					__result = false;
				}
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00032074 File Offset: 0x00030274
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Agent), "GetMissileRange")]
		public static void AdjustHandgunMaxRange(ref float __result, Agent __instance)
		{
			bool flag = !__instance.Equipment.ContainsNonConsumableRangedWeaponWithAmmo();
			if (!flag)
			{
				for (int i = 0; i < 5; i++)
				{
					MissionWeapon missionWeapon = __instance.Equipment[i];
					bool flag2;
					if (missionWeapon.HasAnyUsageWithWeaponClass(WeaponClass.Musket))
					{
						WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
						flag2 = ((currentUsageItem != null) ? new bool?(currentUsageItem.IsRangedWeapon) : null).Value;
					}
					else
					{
						flag2 = false;
					}
					bool flag3 = flag2;
					if (flag3)
					{
						ItemObject item = missionWeapon.Item;
						bool flag4 = item.IsGunPowderWeapon() && !item.IsSpecialAmmunitionItem() && !item.IsFlameThrowerItem();
						if (flag4)
						{
							__result = Math.Min(100f, __result);
						}
					}
				}
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0003213C File Offset: 0x0003033C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(Formation), "GetMedianAgent")]
		public static void MedianAgentPatch(ref Agent __result, Formation __instance)
		{
			bool flag = __result == null;
			if (flag)
			{
				List<Agent> list = new List<Agent>();
				foreach (IFormationUnit formationUnit in __instance.Arrangement.GetAllUnits())
				{
					Agent agent = formationUnit as Agent;
					bool flag2 = agent != null && agent.IsActive();
					if (flag2)
					{
						list.Add(agent);
					}
				}
				__result = list.FirstOrDefault<Agent>();
			}
		}
	}
}
