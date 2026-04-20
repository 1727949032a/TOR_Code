using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator;
using TOR_Core.CampaignMechanics.CharacterCreation;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000104 RID: 260
	[HarmonyPatch]
	public static class FaceGenPatches
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x000351B8 File Offset: 0x000333B8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(FaceGenVM), "get_CanChangeRace")]
		public static void OverrideCanChangeRace(ref bool __result)
		{
			bool flag = !TORConfig.AllowFreeRaceSelection;
			if (flag)
			{
				__result = false;
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000351D8 File Offset: 0x000333D8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(FaceGenVM), "get_CanChangeGender")]
		public static void OverrideCanChangeGender(ref bool __result)
		{
			CharacterObject playerCharacter = CharacterObject.PlayerCharacter;
			bool flag = playerCharacter.IsOrc() || playerCharacter.IsDwarf();
			if (flag)
			{
				__result = false;
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00035208 File Offset: 0x00033408
		[HarmonyPrefix]
		[HarmonyPatch(typeof(FaceGenVM), "UpdateRaceAndGenderBasedResources")]
		public static void PreserveRace(FaceGenVM __instance, ref int ____selectedRace)
		{
			bool flag = !TORConfig.AllowFreeRaceSelection;
			if (flag)
			{
				____selectedRace = CharacterObject.PlayerCharacter.Race;
				bool flag2 = __instance.RaceSelector != null;
				if (flag2)
				{
					__instance.RaceSelector.SelectedIndex = CharacterObject.PlayerCharacter.Race;
				}
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00035254 File Offset: 0x00033454
		[HarmonyPostfix]
		[HarmonyPatch(typeof(FaceGenVM), "UpdateRaceAndGenderBasedResources")]
		public static void ReplaceImages(FaceGenVM __instance)
		{
			int num = ((__instance.RaceSelector == null) ? 0 : __instance.RaceSelector.SelectedIndex);
			foreach (FacegenListItemVM facegenListItemVM in __instance.BeardTypes)
			{
				string beardName = FaceGenHelper.GetBeardName(facegenListItemVM.Index, num, __instance.SelectedGender);
				bool flag = !string.IsNullOrEmpty(beardName);
				if (flag)
				{
					facegenListItemVM.ImagePath = "FaceGen\\Beard\\" + beardName;
				}
			}
			foreach (FacegenListItemVM facegenListItemVM2 in __instance.HairTypes)
			{
				string hairName = FaceGenHelper.GetHairName(facegenListItemVM2.Index, num, __instance.SelectedGender);
				bool flag2 = !string.IsNullOrEmpty(hairName);
				if (flag2)
				{
					string text = ((__instance.SelectedGender == 1) ? "Female" : "Male");
					string text2 = string.Concat(new object[] { "FaceGen\\Hair\\", text, "\\", hairName });
					facegenListItemVM2.ImagePath = text2;
				}
			}
		}
	}
}
