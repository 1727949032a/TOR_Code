using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using NLog;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CharacterCreation;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000F7 RID: 247
	[HarmonyPatch]
	public static class CharacterCreationPatches
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x0003269C File Offset: 0x0003089C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CharacterCreationCultureStageVM), "SortCultureList")]
		public static bool DoNotSortCultures()
		{
			return false;
		}

		// Token: 0x040002B7 RID: 695
		internal static readonly Dictionary<NarrativeMenuOptionArgs, TextObject> CustomPositiveEffects = new Dictionary<NarrativeMenuOptionArgs, TextObject>();

		// Token: 0x040002B8 RID: 696
		internal static bool ShouldJumpToProfessionStage = false;

		// Token: 0x020003C2 RID: 962
		[HarmonyPatch(typeof(NarrativeMenuOptionArgs), "PositiveEffectText", MethodType.Getter)]
		public class PositiveEffectTextPatch
		{
			// Token: 0x06001CCE RID: 7374 RVA: 0x000E2630 File Offset: 0x000E0830
			private static bool Prefix(NarrativeMenuOptionArgs __instance, ref TextObject __result)
			{
				TextObject textObject;
				bool flag = CharacterCreationPatches.CustomPositiveEffects.TryGetValue(__instance, out textObject);
				bool flag2;
				if (flag)
				{
					__result = textObject;
					flag2 = false;
				}
				else
				{
					__result = TextObject.GetEmpty();
					flag2 = false;
				}
				return flag2;
			}
		}

		// Token: 0x020003C3 RID: 963
		[HarmonyPatch(typeof(CharacterCreationManager), "StartNarrativeStage")]
		public class StartNarrativeStagePatch
		{
			// Token: 0x06001CD0 RID: 7376 RVA: 0x000E266C File Offset: 0x000E086C
			private static void Postfix(CharacterCreationManager __instance)
			{
				bool shouldJumpToProfessionStage = CharacterCreationPatches.ShouldJumpToProfessionStage;
				if (shouldJumpToProfessionStage)
				{
					TORCommon.Log("[TORCC] StartNarrativeStage called - jumping to profession menu (tor_profession_menu)", LogLevel.Info);
					NarrativeMenu narrativeMenuWithId = __instance.GetNarrativeMenuWithId("tor_profession_menu");
					bool flag = narrativeMenuWithId != null;
					if (flag)
					{
						try
						{
							PropertyInfo property = typeof(CharacterCreationManager).GetProperty("CurrentMenu");
							bool flag2 = property != null;
							if (flag2)
							{
								property.SetValue(__instance, narrativeMenuWithId);
								TORCommon.Log("[TORCC] Successfully set CurrentMenu to tor_profession_menu", LogLevel.Info);
							}
						}
						catch (Exception ex)
						{
							TORCommon.Log("[TORCC] Failed to set CurrentMenu: " + ex.Message, LogLevel.Error);
						}
					}
					else
					{
						TORCommon.Log("[TORCC] Could not find tor_profession_menu!", LogLevel.Error);
					}
					CharacterCreationPatches.ShouldJumpToProfessionStage = false;
				}
				else
				{
					List<NarrativeMenuCharacter> characters = __instance.CurrentMenu.Characters;
					NarrativeMenuCharacter narrativeMenuCharacter = characters.FirstOrDefault<NarrativeMenuCharacter>();
					if (narrativeMenuCharacter != null)
					{
						narrativeMenuCharacter.SetEquipment(new MBEquipmentRoster());
					}
				}
			}
		}

		// Token: 0x020003C4 RID: 964
		[HarmonyPatch(typeof(CharacterCreationGainedPropertiesVM), "PopulateGainedAttributeValues")]
		public class PopulateGainedAttributeValuesPatch
		{
			// Token: 0x06001CD2 RID: 7378 RVA: 0x000E2774 File Offset: 0x000E0974
			private static bool Prefix(CharacterCreationGainedPropertiesVM __instance)
			{
				bool flag2;
				try
				{
					FieldInfo field = typeof(CharacterCreationGainedPropertiesVM).GetField("_characterCreationManager", BindingFlags.Instance | BindingFlags.NonPublic);
					FieldInfo field2 = typeof(CharacterCreationGainedPropertiesVM).GetField("_affectedAttributesMap", BindingFlags.Instance | BindingFlags.NonPublic);
					FieldInfo field3 = typeof(CharacterCreationGainedPropertiesVM).GetField("_affectedSkillMap", BindingFlags.Instance | BindingFlags.NonPublic);
					bool flag = field == null || field2 == null || field3 == null;
					if (flag)
					{
						flag2 = true;
					}
					else
					{
						CharacterCreationManager characterCreationManager = (CharacterCreationManager)field.GetValue(__instance);
						IDictionary dictionary = (IDictionary)field2.GetValue(__instance);
						IDictionary dictionary2 = (IDictionary)field3.GetValue(__instance);
						bool flag3 = characterCreationManager == null;
						if (flag3)
						{
							flag2 = true;
						}
						else
						{
							List<string> list = new List<string> { "start", "tor_origin_menu", "tor_growth_menu", "tor_profession_menu" };
							List<string> list2 = list;
							NarrativeMenu currentMenu = characterCreationManager.CurrentMenu;
							int num = list2.IndexOf((currentMenu != null) ? currentMenu.StringId : null);
							NarrativeMenu currentMenu2 = characterCreationManager.CurrentMenu;
							string text = ((currentMenu2 != null) ? currentMenu2.StringId : null) ?? "null";
							bool isPastNarrativeStages = TORCharacterCreationContentHandler.IsPastNarrativeStages;
							TORCommon.Log(string.Format("[TORCC] PopulateGainedAttributeValues: CurrentMenu = '{0}', Index = {1}, IsPastNarrativeStages = {2}", text, num, isPastNarrativeStages), LogLevel.Info);
							foreach (KeyValuePair<NarrativeMenu, NarrativeMenuOption> keyValuePair in characterCreationManager.SelectedOptions)
							{
								NarrativeMenu key = keyValuePair.Key;
								NarrativeMenuOption value = keyValuePair.Value;
								int num2 = list.IndexOf(key.StringId);
								bool flag4 = !isPastNarrativeStages && num2 > num;
								if (!flag4)
								{
									int num3 = 0;
									int num4 = 0;
									int num5 = 0;
									int num6 = 0;
									bool flag5 = isPastNarrativeStages;
									if (flag5)
									{
										num4 += value.Args.AttributeLevelToAdd;
									}
									else
									{
										bool flag6 = key == characterCreationManager.CurrentMenu;
										if (flag6)
										{
											num3 = value.Args.AttributeLevelToAdd;
										}
										else
										{
											num4 += value.Args.AttributeLevelToAdd;
										}
									}
									bool flag7 = value.Args.EffectedAttribute != null;
									if (flag7)
									{
										Tuple<int, int> tuple = (dictionary.Contains(value.Args.EffectedAttribute) ? ((Tuple<int, int>)dictionary[value.Args.EffectedAttribute]) : new Tuple<int, int>(0, 0));
										dictionary[value.Args.EffectedAttribute] = new Tuple<int, int>(tuple.Item1 + num4, tuple.Item2 + num3);
									}
									bool flag8 = isPastNarrativeStages;
									if (flag8)
									{
										num6 += value.Args.FocusToAdd;
									}
									else
									{
										bool flag9 = key == characterCreationManager.CurrentMenu;
										if (flag9)
										{
											num5 = value.Args.FocusToAdd;
										}
										else
										{
											num6 += value.Args.FocusToAdd;
										}
									}
									foreach (SkillObject skillObject in value.Args.AffectedSkills)
									{
										Tuple<int, int> tuple2 = (dictionary2.Contains(skillObject) ? ((Tuple<int, int>)dictionary2[skillObject]) : new Tuple<int, int>(0, 0));
										dictionary2[skillObject] = new Tuple<int, int>(tuple2.Item1 + num6, tuple2.Item2 + num5);
									}
								}
							}
							flag2 = false;
						}
					}
				}
				catch (Exception ex)
				{
					TORCommon.Log("[TORCC] PopulateGainedAttributeValues patch failed: " + ex.Message, LogLevel.Error);
					flag2 = true;
				}
				return flag2;
			}
		}
	}
}
