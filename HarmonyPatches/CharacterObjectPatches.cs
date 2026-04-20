using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Helpers;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F8 RID: 248
	[HarmonyPatch]
	public static class CharacterObjectPatches
	{
		// Token: 0x06000671 RID: 1649 RVA: 0x000326C4 File Offset: 0x000308C4
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CharacterHelper), "GetTroopTree")]
		public static void TroopTreePatch(ref IEnumerable<CharacterObject> __result, CharacterObject baseTroop)
		{
			bool flag = !__result.ToList<CharacterObject>().Any<CharacterObject>();
			if (flag)
			{
				__result = CharacterHelper.GetTroopTree(baseTroop, -1f, float.MaxValue);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000326F9 File Offset: 0x000308F9
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CharacterObject), "CreateFrom")]
		public static void TroopTreePatch(ref CharacterObject __result, CharacterObject character)
		{
			__result.Race = character.Race;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003270C File Offset: 0x0003090C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "CreateMaleChild")]
		public static bool PreventMaleChild(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Tuple<string, Monster> randomTownsManActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsManActionSetAndMonster(townsman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsManActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsManActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000327B4 File Offset: 0x000309B4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "CreateMaleTeenager")]
		public static bool PreventMaleTeenager(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townsman = culture.Townsman;
			Tuple<string, Monster> randomTownsManActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsManActionSetAndMonster(townsman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townsman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(townsman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsManActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsManActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0003285C File Offset: 0x00030A5C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "CreateFemaleChild")]
		public static bool PreventFemaleChild(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townswoman = culture.Townswoman;
			Tuple<string, Monster> randomTownsWomanActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsWomanActionSetAndMonster(townswoman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townswoman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(townswoman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsWomanActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsWomanActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00032904 File Offset: 0x00030B04
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "CreateFemaleTeenager")]
		public static bool PreventFemaleTeenager(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject townswoman = culture.Townswoman;
			Tuple<string, Monster> randomTownsWomanActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsWomanActionSetAndMonster(townswoman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(townswoman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(townswoman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsWomanActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsWomanActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x000329AC File Offset: 0x00030BAC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonVillagersCampaignBehavior), "CreateMaleChild")]
		public static bool PreventMaleChild2(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject villager = culture.Villager;
			Tuple<string, Monster> randomTownsManActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsManActionSetAndMonster(villager.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(villager, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(villager, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsManActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsManActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00032A54 File Offset: 0x00030C54
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonVillagersCampaignBehavior), "CreateMaleTeenager")]
		public static bool PreventMaleTeenager2(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject villager = culture.Villager;
			Tuple<string, Monster> randomTownsManActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsManActionSetAndMonster(villager.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(villager, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(villager, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsManActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsManActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00032AFC File Offset: 0x00030CFC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonVillagersCampaignBehavior), "CreateFemaleChild")]
		public static bool PreventFemaleChild2(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject villageWoman = culture.VillageWoman;
			Tuple<string, Monster> randomTownsWomanActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsWomanActionSetAndMonster(villageWoman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(villageWoman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(villageWoman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsWomanActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsWomanActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00032BA4 File Offset: 0x00030DA4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CommonVillagersCampaignBehavior), "CreateFemaleTeenager")]
		public static bool PreventFemaleTeenager2(ref LocationCharacter __result, CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			CharacterObject villageWoman = culture.VillageWoman;
			Tuple<string, Monster> randomTownsWomanActionSetAndMonster = CommonTownsfolkCampaignBehavior.GetRandomTownsWomanActionSetAndMonster(villageWoman.Race);
			int num;
			int num2;
			Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(villageWoman, out num, out num2, "");
			__result = new LocationCharacter(new AgentData(new SimpleAgentOrigin(villageWoman, -1, null, default(UniqueTroopDescriptor))).Monster(randomTownsWomanActionSetAndMonster.Item2).Age(MBRandom.RandomInt(num, num2)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddOutdoorWandererBehaviors), "npc_common_limited", false, relation, randomTownsWomanActionSetAndMonster.Item1, true, false, null, false, false, true, null, false);
			return false;
		}

		// Token: 0x020003C5 RID: 965
		[HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "GetSpawnRate")]
		public static class CommonTownsfolkCampaignBehavior_GetSpawnRate_Patch
		{
			// Token: 0x06001CD4 RID: 7380 RVA: 0x000E2B6D File Offset: 0x000E0D6D
			private static void Postfix(ref float __result)
			{
				__result *= 2f;
			}
		}

		// Token: 0x020003C6 RID: 966
		[HarmonyPatch(typeof(CommonVillagersCampaignBehavior), "GetSpawnRate")]
		public static class CommonVillagersCampaignBehavior_GetSpawnRate_Patch
		{
			// Token: 0x06001CD5 RID: 7381 RVA: 0x000E2B7A File Offset: 0x000E0D7A
			private static void Postfix(ref float __result)
			{
				__result *= 2f;
			}
		}
	}
}
