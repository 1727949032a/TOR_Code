using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011D RID: 285
	[HarmonyPatch]
	public static class VeterinarianPatch
	{
		// Token: 0x0600073C RID: 1852 RVA: 0x00039974 File Offset: 0x00037B74
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CampaignBattleRecoveryBehavior), "RecoverMountWithChance")]
		private static bool Prefix(TroopRosterElement troopRosterElement, int count, PartyBase party)
		{
			ItemObject item = troopRosterElement.Character.Equipment[10].Item;
			bool flag = item == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float mountRecoveryChance = VeterinarianPatch.GetMountRecoveryChance(item);
				for (int i = 0; i < count; i++)
				{
					bool flag3 = MBRandom.RandomFloat < mountRecoveryChance;
					if (flag3)
					{
						party.ItemRoster.AddToCounts(item, 1);
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000399F0 File Offset: 0x00037BF0
		private static float GetMountRecoveryChance(ItemObject mountItem)
		{
			bool flag = mountItem.ItemCategory == DefaultItemCategories.WarHorse;
			float num;
			if (flag)
			{
				num = 0.25f;
			}
			else
			{
				bool flag2 = mountItem.ItemCategory == DefaultItemCategories.NobleHorse;
				if (flag2)
				{
					num = 0.1f;
				}
				else
				{
					num = 0.01f;
				}
			}
			return num;
		}

		// Token: 0x040002D6 RID: 726
		private const float NORMAL_MOUNT_RECOVERY_CHANCE = 0.01f;

		// Token: 0x040002D7 RID: 727
		private const float NOBLE_MOUNT_RECOVERY_CHANCE = 0.1f;

		// Token: 0x040002D8 RID: 728
		private const float WAR_MOUNT_RECOVERY_CHANCE = 0.25f;

		// Token: 0x020003E2 RID: 994
		[HarmonyPatch]
		internal static class VeterinarianPerkDescriptionPatch
		{
			// Token: 0x06001D24 RID: 7460 RVA: 0x000E34FC File Offset: 0x000E16FC
			private static MethodBase TargetMethod()
			{
				foreach (MethodInfo methodInfo in typeof(PerkObject).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
				{
					bool flag = methodInfo.Name != "Initialize";
					if (!flag)
					{
						ParameterInfo[] parameters = methodInfo.GetParameters();
						bool flag2 = parameters.Length < 9;
						if (!flag2)
						{
							bool flag3 = parameters[0].ParameterType == typeof(string) && parameters[1].ParameterType == typeof(SkillObject) && parameters[4].ParameterType == typeof(string) && parameters[8].ParameterType == typeof(string);
							bool flag4 = flag3;
							if (flag4)
							{
								return methodInfo;
							}
						}
					}
				}
				throw new MissingMethodException(typeof(PerkObject).FullName, "This shouldn't happen, see looksLikePerkInitialize in VeterinarianPatch.cs");
			}

			// Token: 0x06001D25 RID: 7461 RVA: 0x000E35FC File Offset: 0x000E17FC
			private static void Prefix(PerkObject __instance, ref string secondaryDescription)
			{
				bool flag = __instance.StringId != "MedicineVeterinarian";
				if (!flag)
				{
					secondaryDescription = "{=str_tor_veterinarian_description}A variable chance to recover a mount from lost cavalry after battles.";
				}
			}

			// Token: 0x04001089 RID: 4233
			private const string VETERINARIAN_PERK_ID = "MedicineVeterinarian";

			// Token: 0x0400108A RID: 4234
			private const string SECONDARY_DESCRIPTION_REPLACEMENT = "{=str_tor_veterinarian_description}A variable chance to recover a mount from lost cavalry after battles.";
		}
	}
}
