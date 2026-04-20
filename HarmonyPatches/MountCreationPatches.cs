using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000115 RID: 277
	[HarmonyPatch]
	public static class MountCreationPatches
	{
		// Token: 0x06000715 RID: 1813 RVA: 0x00038010 File Offset: 0x00036210
		[HarmonyPrefix]
		[HarmonyPatch(typeof(MountVisualCreator), "SetHorseColors")]
		public static bool Prefix(MetaMesh horseMesh, MountCreationKey mountCreationKey)
		{
			bool flag = true;
			for (int i = 0; i < horseMesh.MeshCount; i++)
			{
				Mesh meshAtIndex = horseMesh.GetMeshAtIndex(i);
				bool flag2 = meshAtIndex.HasTag("DoNotOverrideVectorArguments");
				if (flag2)
				{
					flag = false;
					break;
				}
			}
			return flag;
		}
	}
}
