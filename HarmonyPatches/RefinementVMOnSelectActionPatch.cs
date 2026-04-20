using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.Refinement;
using TOR_Core.Extensions;
using TOR_Core.Extensions.UI;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000120 RID: 288
	[HarmonyPatch(typeof(RefinementVM), "OnSelectAction")]
	public static class RefinementVMOnSelectActionPatch
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x00039E14 File Offset: 0x00038014
		[HarmonyPostfix]
		public static void Postfix(RefinementVM __instance)
		{
			RefinementVMExtension refinementVMExtension = __instance.GetExtensionInstance() as RefinementVMExtension;
			if (refinementVMExtension != null)
			{
				refinementVMExtension.RefreshValues();
			}
		}
	}
}
