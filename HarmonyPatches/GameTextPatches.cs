using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000107 RID: 263
	[HarmonyPatch]
	public static class GameTextPatches
	{
		// Token: 0x060006BD RID: 1725 RVA: 0x00035564 File Offset: 0x00033764
		[HarmonyPrefix]
		[HarmonyPatch(typeof(GameText), "AddVariationWithId")]
		public static void LoadXmlWithOverride(List<GameText.GameTextVariation> ____variationList, string variationId)
		{
			bool flag = variationId == "" || string.IsNullOrEmpty(variationId);
			if (!flag)
			{
				List<GameText.GameTextVariation> list = ____variationList.Where((GameText.GameTextVariation x) => x.Id == variationId).ToList<GameText.GameTextVariation>();
				bool flag2 = list.Count<GameText.GameTextVariation>() > 0;
				if (flag2)
				{
					foreach (GameText.GameTextVariation gameTextVariation in list)
					{
						____variationList.Remove(gameTextVariation);
					}
				}
			}
		}
	}
}
