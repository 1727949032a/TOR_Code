using System;
using System.Collections.Generic;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200011B RID: 283
	[HarmonyPatch]
	public static class TableauRenderPatches
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x000396B8 File Offset: 0x000378B8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MapConversationTableau), "FirstTimeInit")]
		public static void PostfixMapConversationRender(ref Camera ____continuousRenderCamera, List<AgentVisuals> ____agentVisuals)
		{
			bool flag = ____continuousRenderCamera != null && ____agentVisuals != null && ____agentVisuals.Count > 0;
			if (flag)
			{
				Vec3 globalStableEyePoint = ____agentVisuals[0].GetGlobalStableEyePoint(true);
				MatrixFrame frame = ____continuousRenderCamera.Frame;
				frame.origin.z = globalStableEyePoint.z - 0.15f;
				____continuousRenderCamera.Frame = frame;
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0003971C File Offset: 0x0003791C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(CharacterThumbnailCache), "CreateCharacterBaseEntity")]
		public static void PostFixCreateCharacter(CharacterCode characterCode, Scene scene, ref Camera camera, bool isBig)
		{
			bool flag = FaceGen.GetRaceNames()[characterCode.Race] == "dwarf";
			if (flag)
			{
				MatrixFrame frame = camera.Frame;
				frame.origin.z = frame.origin.z - 0.22f;
				camera.Frame = frame;
			}
			bool flag2 = FaceGen.GetRaceNames()[characterCode.Race] == "goblin";
			if (flag2)
			{
				MatrixFrame frame2 = camera.Frame;
				frame2.origin.z = frame2.origin.z - 0.5f;
				camera.Frame = frame2;
			}
		}
	}
}
