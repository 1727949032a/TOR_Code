using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.BodyGenerator;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000119 RID: 281
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public class RaceFixPatches
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x00038630 File Offset: 0x00036830
		public static MBActionSet GetActionSet(BodyGeneratorView bodyGeneratorView)
		{
			string text = TaleWorlds.Core.FaceGen.GetRaceNames()[bodyGeneratorView.BodyGen.Race];
			Monster monster = TaleWorlds.Core.FaceGen.GetMonster(text);
			string text2 = (bodyGeneratorView.BodyGen.IsFemale ? "_female_" : "");
			return MBGlobals.GetActionSet("as_" + text + text2 + "_facegen");
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0003868C File Offset: 0x0003688C
		public static MBActionSet GetActionSetTableau(int raceId, bool isFemale)
		{
			string text = TaleWorlds.Core.FaceGen.GetRaceNames()[raceId];
			Monster monster = TaleWorlds.Core.FaceGen.GetMonster(text);
			string text2 = (isFemale ? "_female_" : "");
			return MBGlobals.GetActionSet("as_" + text + text2 + "_warrior");
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000386D4 File Offset: 0x000368D4
		private static bool IsSafeMissionFaceCacheRace(int race)
		{
			string text = TaleWorlds.Core.FaceGen.GetRaceNames()[race];
			return text == "human" || text == "bretonnian";
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0003870C File Offset: 0x0003690C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MissionFaceCacheView), "CheckForSimilarFacesFromCache")]
		public static bool DisableMissionFaceReuseForCustomRaces(FaceGenerationParams newFaceGen, ref int __result)
		{
			bool flag = !RaceFixPatches.IsSafeMissionFaceCacheRace(newFaceGen.CurrentRace);
			bool flag2;
			if (flag)
			{
				__result = -1;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0003873C File Offset: 0x0003693C
		private static bool CanReuseMissionFaceCache(FaceGenerationParams firstFace, FaceGenerationParams secondFace)
		{
			bool flag = firstFace.CurrentRace == secondFace.CurrentRace;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
				string text = raceNames[firstFace.CurrentRace];
				string text2 = raceNames[secondFace.CurrentRace];
				flag2 = (text == "human" && text2 == "bretonnian") || (text == "bretonnian" && text2 == "human");
			}
			return flag2;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000387B8 File Offset: 0x000369B8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MissionFaceCacheView), "ComputeSimilarityOfFace")]
		public static void BlockCrossRaceMissionFaceReuse(FaceGenerationParams f0, FaceGenerationParams f1, ref float __result)
		{
			bool flag = !RaceFixPatches.CanReuseMissionFaceCache(f0, f1);
			if (flag)
			{
				__result = 1E+09f;
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x000387E0 File Offset: 0x000369E0
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Agent), "EquipItemsFromSpawnEquipment")]
		public static void DisableNativeMissionFaceCacheForCustomRaces(Agent __instance, ref bool useFaceCache)
		{
			bool flag = !useFaceCache;
			if (!flag)
			{
				BasicCharacterObject character = __instance.Character;
				bool flag2 = character == null;
				if (!flag2)
				{
					bool flag3 = !RaceFixPatches.IsSafeMissionFaceCacheRace(character.Race);
					if (flag3)
					{
						useFaceCache = false;
					}
				}
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00038824 File Offset: 0x00036A24
		[HarmonyTranspiler]
		[HarmonyPatch(typeof(BodyGeneratorView), "RefreshCharacterEntityAux")]
		public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilGen)
		{
			List<CodeInstruction> list = new List<CodeInstruction>(instructions);
			int num = -1;
			for (int i = 0; i < list.Count - 1; i++)
			{
				CodeInstruction codeInstruction = list[i];
				bool flag = codeInstruction.opcode == OpCodes.Newobj && codeInstruction.operand == AccessTools.Constructor(typeof(AgentVisualsData), null, false);
				if (flag)
				{
					num = i + 1;
					break;
				}
			}
			bool flag2 = num < 0;
			if (flag2)
			{
				throw new ArgumentException("Cannot find instruction. Patch: RefreshCharacterEntityAuxPatch");
			}
			MethodInfo method = typeof(AgentVisualsData).GetMethod("ActionSet");
			List<CodeInstruction> list2 = new List<CodeInstruction>
			{
				new CodeInstruction(OpCodes.Ldarg_0, null),
				new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(RaceFixPatches), "GetActionSet", null, null)),
				new CodeInstruction(OpCodes.Callvirt, method)
			};
			list.InsertRange(num, list2);
			return list.AsEnumerable<CodeInstruction>();
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00038938 File Offset: 0x00036B38
		[HarmonyPrefix]
		[HarmonyPatch(typeof(ActionSetCode), "GenerateActionSetNameWithSuffix")]
		public static bool OverrideForActionSet(ref string __result, Monster monster, bool isFemale, string suffix)
		{
			bool flag = monster == null;
			if (flag)
			{
				__result = "as_human" + (isFemale ? "_female" : "") + suffix;
			}
			string text = monster.StringId;
			bool flag2 = monster.ActionSetCode == null;
			if (flag2)
			{
			}
			bool flag3 = text.Contains("_");
			if (flag3)
			{
				text = RaceFixPatches.TrimSettlementFromMonsterId(text);
			}
			__result = "as_" + text + (isFemale ? "_female" : "") + suffix;
			return false;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x000389C4 File Offset: 0x00036BC4
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CharacterTableau), "RefreshCharacterTableau")]
		public static void SetEarlyActionSet(ref AgentVisuals ____oldAgentVisuals, ref AgentVisuals ____agentVisuals, int ____race)
		{
			AgentVisualsData copyAgentVisualsData = ____oldAgentVisuals.GetCopyAgentVisualsData();
			string text = TaleWorlds.Core.FaceGen.GetRaceNames()[____race];
			copyAgentVisualsData.ActionSet(RaceFixPatches.GetActionSetTableau(____race, false)).Race(____race).Monster(TaleWorlds.Core.FaceGen.GetMonster(text));
			____oldAgentVisuals.Refresh(false, copyAgentVisualsData, false);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00038A0C File Offset: 0x00036C0C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CharacterThumbnailCache), "OnCreateTexture")]
		public static void MarkCharacterThumbnailRenderStart()
		{
			RaceFixPatches._characterThumbnailRenderDepth++;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00038A1C File Offset: 0x00036C1C
		[HarmonyFinalizer]
		[HarmonyPatch(typeof(CharacterThumbnailCache), "OnCreateTexture")]
		public static Exception MarkCharacterThumbnailRenderEnd(Exception __exception)
		{
			RaceFixPatches._characterThumbnailRenderDepth--;
			return __exception;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00038A3C File Offset: 0x00036C3C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MetaMesh), "UseHeadBoneFaceGenScaling")]
		public static bool ModifyHeadBoneScalingForCustomSkeletons(Skeleton skeleton, sbyte headLookDirectionBoneIndex, ref MatrixFrame frame)
		{
			string name = skeleton.GetName();
			bool flag = name == "orc_skeleton2";
			bool flag2;
			if (flag)
			{
				frame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				flag2 = true;
			}
			else
			{
				bool flag3 = name != "goblin_skeleton";
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = RaceFixPatches._characterThumbnailRenderDepth > 0;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						frame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00038AAC File Offset: 0x00036CAC
		public static string TrimSettlementFromMonsterId(string monsterId)
		{
			bool flag = monsterId.Contains("_settlement");
			string text3;
			if (flag)
			{
				string text = "";
				foreach (string text2 in monsterId.Split(new char[] { '_' }))
				{
					bool flag2 = text2.Contains("settlement");
					if (flag2)
					{
						break;
					}
					text = text.Add(text2, false);
				}
				text3 = text;
			}
			else
			{
				text3 = monsterId;
			}
			return text3;
		}

		// Token: 0x040002D5 RID: 725
		[ThreadStatic]
		private static int _characterThumbnailRenderDepth;
	}
}
