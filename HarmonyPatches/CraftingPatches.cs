using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FB RID: 251
	[HarmonyPatch]
	public static class CraftingPatches
	{
		// Token: 0x06000682 RID: 1666 RVA: 0x0003303C File Offset: 0x0003123C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(WeaponClassSelectionPopupVM), MethodType.Constructor, new Type[]
		{
			typeof(ICraftingCampaignBehavior),
			typeof(List<CraftingTemplate>),
			typeof(Action<int>),
			typeof(Func<CraftingTemplate, int>)
		})]
		public static void FilterCategories(ICraftingCampaignBehavior craftingBehavior, List<CraftingTemplate> templatesList, Action<int> onSelect, Func<CraftingTemplate, int> getUnlockedPiecesCount)
		{
			List<CraftingTemplate> list = templatesList.ToList<CraftingTemplate>();
			templatesList.Clear();
			bool flag = TORSmithingModel.ValidPlayerCraftingTemplates.Count > 0;
			if (flag)
			{
				templatesList.AddRange(TORSmithingModel.ValidPlayerCraftingTemplates);
			}
			else
			{
				templatesList.AddRange(list.Where((CraftingTemplate x) => !TORSmithingModel.HiddenCraftingTemplateIds.Contains(x.StringId)));
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000330A8 File Offset: 0x000312A8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(CampaignGameStarter), "UnregisterNonReadyObjects")]
		public static void BeforeUnregisterNonReadyObjects()
		{
			TORArtisanDistrictCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORArtisanDistrictCampaignBehavior>();
			if (campaignBehavior != null)
			{
				campaignBehavior.InitializeSavedCraftedItems();
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x000330D0 File Offset: 0x000312D0
		[HarmonyPatch(typeof(CraftingCampaignBehavior), "CreateTownOrder")]
		[HarmonyTranspiler]
		public static IEnumerable<CodeInstruction> CreateTownOrderPatch(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
		{
			List<CodeInstruction> list = new List<CodeInstruction>(instructions);
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				bool flag = list[i].opcode == OpCodes.Div;
				if (flag)
				{
					num = i + 2;
					break;
				}
			}
			bool flag2 = num < 0;
			if (flag2)
			{
				throw new ArgumentException("Didn't find CreateTownOrder division instruction for removing problematic crafting orders.");
			}
			list.RemoveRange(num, 2);
			list.Insert(num, new CodeInstruction(OpCodes.Ldarg_1, null));
			list.Insert(num + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(CraftingPatches), "ValidTemplate", new Type[] { typeof(Hero) }, null)));
			return list.AsEnumerable<CodeInstruction>();
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x000331A0 File Offset: 0x000313A0
		public static CraftingTemplate ValidTemplate()
		{
			bool flag = !TORSmithingModel.templatesValidated;
			if (flag)
			{
				Campaign.Current.Models.GetSmithingModel().ValidateHiddenCraftingTemplates();
			}
			return TORSmithingModel.ValidPlayerCraftingTemplates.GetRandomElement<CraftingTemplate>();
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000331E0 File Offset: 0x000313E0
		public static CraftingTemplate ValidTemplate(Hero orderOwner)
		{
			CraftingPatches.<>c__DisplayClass4_0 CS$<>8__locals1 = new CraftingPatches.<>c__DisplayClass4_0();
			bool flag = !TORSmithingModel.templatesValidated;
			if (flag)
			{
				Campaign.Current.Models.GetSmithingModel().ValidateHiddenCraftingTemplates();
			}
			CraftingPatches.<>c__DisplayClass4_0 CS$<>8__locals2 = CS$<>8__locals1;
			string text;
			if (orderOwner == null)
			{
				text = null;
			}
			else
			{
				Settlement currentSettlement = orderOwner.CurrentSettlement;
				if (currentSettlement == null)
				{
					text = null;
				}
				else
				{
					Town town = currentSettlement.Town;
					if (town == null)
					{
						text = null;
					}
					else
					{
						CultureObject culture = town.Culture;
						text = ((culture != null) ? culture.StringId : null);
					}
				}
			}
			CS$<>8__locals2.cultureId = text ?? "empire";
			CS$<>8__locals1.smithingModel = Campaign.Current.Models.GetSmithingModel();
			List<CraftingTemplate> list = TORSmithingModel.ValidPlayerCraftingTemplates.Where(delegate(CraftingTemplate t)
			{
				TORSmithingModel smithingModel = CS$<>8__locals1.smithingModel;
				return smithingModel == null || smithingModel.IsCultureAppropriateOrder(t.StringId, CS$<>8__locals1.cultureId);
			}).ToList<CraftingTemplate>();
			return (list.Count > 0) ? list.GetRandomElement<CraftingTemplate>() : TORSmithingModel.ValidPlayerCraftingTemplates.GetRandomElement<CraftingTemplate>();
		}
	}
}
