using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox;
using SandBox.Missions.MissionLogics.Hideout;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000112 RID: 274
	[HarmonyPatch]
	public static class MissionPatches
	{
		// Token: 0x06000702 RID: 1794 RVA: 0x00037A80 File Offset: 0x00035C80
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CampaignAgentComponent), "OwnerParty", MethodType.Getter)]
		public static bool PatchOwnerPartyForSummons(Agent ___Agent, ref PartyBase __result)
		{
			bool flag = ___Agent.Origin is SummonedAgentOrigin;
			bool flag2;
			if (flag)
			{
				SummonedAgentOrigin summonedAgentOrigin = ___Agent.Origin as SummonedAgentOrigin;
				__result = summonedAgentOrigin.OwnerParty;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00037AC0 File Offset: 0x00035CC0
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Mission), "FallDamageCallback")]
		public static bool FallDamageCallbackPrefix(Agent victim)
		{
			bool flag = victim.IsVampire();
			return !flag;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00037AE4 File Offset: 0x00035CE4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Mission), "SetPlayerCanTakeControlOfAnotherAgentWhenDead")]
		public static bool DisableDeadPlayerAgentTakeover()
		{
			return false;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00037AF8 File Offset: 0x00035CF8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(HideoutCinematicController), "StartCinematic")]
		public static bool PostOnInitialFadeOutOver()
		{
			AbilityManagerMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			if (missionBehavior != null)
			{
				missionBehavior.InitHideOutBossFight();
			}
			return true;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00037B24 File Offset: 0x00035D24
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MissionAgentSpawnLogic), "IsSideDepleted")]
		public static void IsSideDepletedPostfix(BattleSideEnum side, ref bool __result)
		{
			bool flag = __result;
			if (flag)
			{
				List<Team> list = Mission.Current.Teams.Where((Team x) => x.Side == side).ToList<Team>();
				foreach (Team team in list)
				{
					bool flag2 = team.ActiveAgents.Any((Agent x) => x.Origin is SummonedAgentOrigin);
					if (flag2)
					{
						__result = false;
						break;
					}
				}
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00037BE4 File Offset: 0x00035DE4
		[HarmonyPrefix]
		[HarmonyPatch("ScriptingInterfaceOfIMBMission", "InitializeMission", MethodType.Normal)]
		public static void SetSceneAtmosphere(ref MissionInitializerRecord rec)
		{
			bool flag = rec.SceneName.Contains("atmo_w_night");
			if (flag)
			{
				rec.PlayingInCampaignMode = false;
				rec.AtmosphereOnCampaign = default(AtmosphereInfo);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00037C1C File Offset: 0x00035E1C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SandBoxMissions), "OpenSiegeMissionWithDeployment")]
		public static bool CreateExceptionForAsrai(ref Mission __result, string scene, float[] wallHitPointPercentages, bool hasAnySiegeTower, List<MissionSiegeWeapon> siegeWeaponsOfAttackers, List<MissionSiegeWeapon> siegeWeaponsOfDefenders, bool isPlayerAttacker, int sceneUpgradeLevel = 0, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			bool flag = PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.OriginalCulture().StringId == "battania";
			bool flag2;
			if (flag)
			{
				__result = SandBoxMissions.OpenBattleMission(scene, true);
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00037C68 File Offset: 0x00035E68
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SandBoxMissions), "OpenSiegeMissionNoDeployment")]
		public static bool CreateExceptionForAsrai2(ref Mission __result, string scene, bool isSallyOut = false, bool isReliefForceAttack = false)
		{
			bool flag = PlayerSiege.BesiegedSettlement != null && PlayerSiege.BesiegedSettlement.OriginalCulture().StringId == "battania";
			bool flag2;
			if (flag)
			{
				__result = SandBoxMissions.OpenBattleMission(scene, true);
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00037CB4 File Offset: 0x00035EB4
		private static string GetBattleSceneForAsraiSiege()
		{
			MBList<SingleplayerBattleSceneData> mblist = GameSceneDataManager.Instance.SingleplayerBattleScenes.Where(delegate(SingleplayerBattleSceneData scene)
			{
				SingleplayerBattleSceneData singleplayerBattleSceneData = scene;
				return singleplayerBattleSceneData.MapIndices.Any((int i) => i >= 90 && i <= 93);
			}).ToMBList<SingleplayerBattleSceneData>();
			bool flag = mblist.IsEmpty<SingleplayerBattleSceneData>();
			string text;
			if (flag)
			{
				Debug.ShowWarning("Failed to get a battle scene for asrai siege map replacement. Reverting to random map.");
				text = GameSceneDataManager.Instance.SingleplayerBattleScenes.GetRandomElement<SingleplayerBattleSceneData>().SceneID;
			}
			else
			{
				bool flag2 = mblist.Count > 1;
				if (flag2)
				{
					text = mblist.GetRandomElement<SingleplayerBattleSceneData>().SceneID;
				}
				else
				{
					text = mblist[0].SceneID;
				}
			}
			return text;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00037D64 File Offset: 0x00035F64
		[HarmonyPatch(typeof(Mission), "AddMissileSingleUsageAux")]
		[HarmonyPrefix]
		public static void AddMissileSingleUsageAux_Prefix(Agent shooterAgent, ref float damageBonus)
		{
			bool flag = MissionPatches.UseWeaponDamageForCustomMissile && damageBonus == 0f;
			if (flag)
			{
				damageBonus = TORAgentApplyDamageModel.CalculateCustomMissileDamage(shooterAgent);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00037D94 File Offset: 0x00035F94
		[HarmonyPatch(typeof(Mission), "AddMissileAux")]
		[HarmonyPrefix]
		public static void AddMissileAux_Prefix(Agent shooterAgent, ref float damageBonus)
		{
			bool flag = MissionPatches.UseWeaponDamageForCustomMissile && damageBonus == 0f;
			if (flag)
			{
				damageBonus = TORAgentApplyDamageModel.CalculateCustomMissileDamage(shooterAgent);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00037DC4 File Offset: 0x00035FC4
		[HarmonyPatch(typeof(BehaviorHorseArcherSkirmish), "CalculateCurrentOrder")]
		[HarmonyPrefix]
		public static bool BehaviorHorseArcherSkirmish_CalculateCurrentOrder_Prefix(BehaviorHorseArcherSkirmish __instance)
		{
			bool flag = __instance.Formation.CachedClosestEnemyFormation == null;
			if (flag)
			{
				MovementOrder movementOrder = MovementOrder.MovementOrderMove(__instance.Formation.CachedMedianPosition);
				Traverse.Create(__instance).Property("CurrentOrder", null).SetValue(movementOrder);
			}
			return true;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00037E1C File Offset: 0x0003601C
		[HarmonyPatch(typeof(Mission), "RetreatMission")]
		[HarmonyPrefix]
		public static bool RetreatMission_Prefix(Mission __instance)
		{
			bool flag = !(Game.Current.GameType is Campaign);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = Hero.MainHero != null && Hero.MainHero.HasCareer(TORCareers.Necromancer);
				if (flag3)
				{
					bool flag4 = __instance.Agents.AnyQ((Agent x) => x.HasAttribute("NecromancerChampion"));
					if (flag4)
					{
						InformationManager.DisplayMessage(new InformationMessage("Cannot retreat while your Champion is still active.", Colors.Red));
						return false;
					}
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00037EB4 File Offset: 0x000360B4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionEquipment), "SelectWeaponPickUpSlot")]
		public static bool BlockTrollLockedGroundPickup(ref EquipmentIndex __result, MissionWeapon weaponBeingPickedUp)
		{
			ExtendedItemObjectProperties torSpecificDataReadOnly = weaponBeingPickedUp.Item.GetTorSpecificDataReadOnly();
			string text = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.RaceLock : null);
			bool flag = text != "troll";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				__result = EquipmentIndex.None;
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x040002D2 RID: 722
		public static bool UseWeaponDamageForCustomMissile;
	}
}
