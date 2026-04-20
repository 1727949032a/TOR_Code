using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.GauntletUI.Encyclopedia;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000103 RID: 259
	[HarmonyPatch]
	public static class EncyclopediaPatches
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x00034C4C File Offset: 0x00032E4C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(EncyclopediaPage), MethodType.Constructor)]
		public static bool PatchEncyclopediaPageCtor(EncyclopediaPage __instance, ref Type[] ____identifierTypes, ref Dictionary<Type, string> ____identifiers, ref IEnumerable<EncyclopediaFilterGroup> ____filters, ref IEnumerable<EncyclopediaListItem> ____items, ref IEnumerable<EncyclopediaSortController> ____sortControllers)
		{
			bool flag = !__instance.GetType().GetCustomAttributes(typeof(TorEncyclopediaModel), true).Any<object>();
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = !(__instance is IPublicEncyclopediaPage);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					IPublicEncyclopediaPage publicEncyclopediaPage = __instance as IPublicEncyclopediaPage;
					____filters = publicEncyclopediaPage.PublicInitializeFilterItems();
					____items = publicEncyclopediaPage.PublicInitializeListItems();
					____sortControllers = new List<EncyclopediaSortController>
					{
						new EncyclopediaSortController(TORTextHelper.GetTextObject("tor_encyclopedia_sort_none", "None", false), new TorEncyclopediaListItemNameComparer())
					};
					((List<EncyclopediaSortController>)____sortControllers).AddRange(publicEncyclopediaPage.PublicInitializeSortControllers());
					foreach (object obj in __instance.GetType().GetCustomAttributes(typeof(TorEncyclopediaModel), true))
					{
						bool flag4 = obj is TorEncyclopediaModel;
						if (flag4)
						{
							____identifierTypes = (obj as TorEncyclopediaModel).PageTargetTypes;
							break;
						}
					}
					____identifiers = new Dictionary<Type, string>();
					foreach (Type type in ____identifierTypes)
					{
						bool flag5 = Game.Current.ObjectManager.HasType(type);
						if (flag5)
						{
							____identifiers.Add(type, Game.Current.ObjectManager.FindRegisteredClassPrefix(type));
						}
						else
						{
							string text = type.Name.ToString();
							____identifiers.Add(type, text);
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00034DC8 File Offset: 0x00032FC8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(EncyclopediaData), "GetEncyclopediaPageInstance")]
		public static bool AssemblyForPageInstance(ref EncyclopediaPageVM __result, EncyclopediaPage page, object o)
		{
			bool flag = o == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				EncyclopediaPageArgs encyclopediaPageArgs = new EncyclopediaPageArgs(o);
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					foreach (Type type in assembly.GetTypes())
					{
						bool flag3 = typeof(EncyclopediaPageVM).IsAssignableFrom(type);
						if (flag3)
						{
							object[] customAttributes = type.GetCustomAttributes(typeof(EncyclopediaViewModel), false);
							for (int k = 0; k < customAttributes.Length; k++)
							{
								EncyclopediaViewModel encyclopediaViewModel;
								bool flag4 = (encyclopediaViewModel = customAttributes[k] as EncyclopediaViewModel) != null && page.HasIdentifierType(encyclopediaViewModel.PageTargetType);
								if (flag4)
								{
									__result = Activator.CreateInstance(type, new object[] { encyclopediaPageArgs }) as EncyclopediaPageVM;
									return false;
								}
							}
						}
					}
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00034EDC File Offset: 0x000330DC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(EncyclopediaHomeVM), MethodType.Constructor, new Type[] { typeof(EncyclopediaPageArgs) })]
		public static void DontAddReligionToHomePage(EncyclopediaHomeVM __instance)
		{
			List<ListTypeVM> list = __instance.Lists.Where((ListTypeVM x) => x.Order > 600).ToList<ListTypeVM>();
			foreach (ListTypeVM listTypeVM in list)
			{
				__instance.Lists.Remove(listTypeVM);
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00034F68 File Offset: 0x00033168
		[HarmonyPostfix]
		[HarmonyPatch(typeof(DefaultEncyclopediaConceptPage), "InitializeFilterItems")]
		public static void EncyclopediaPatch(ref IEnumerable<EncyclopediaFilterGroup> __result)
		{
			List<EncyclopediaFilterItem> list = new List<EncyclopediaFilterItem>();
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_characters", "Characters", false), (object c) => Concept.IsGroupMember("Characters", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_kingdoms", "Kingdoms", false), (object c) => Concept.IsGroupMember("Kingdoms", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_clans", "Clans", false), (object c) => Concept.IsGroupMember("Clans", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_parties", "Parties", false), (object c) => Concept.IsGroupMember("Parties", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_armies", "Armies", false), (object c) => Concept.IsGroupMember("Armies", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_troops", "Troops", false), (object c) => Concept.IsGroupMember("Troops", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_items", "Items", false), (object c) => Concept.IsGroupMember("Items", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_old_realms", "The Old Realms", false), (object c) => Concept.IsGroupMember("The Old Realms", (Concept)c)));
			list.Add(new EncyclopediaFilterItem(TORTextHelper.GetTextObject("tor_encyclopedia_filter_campaign_issues", "Campaign Issues", false), (object c) => Concept.IsGroupMember("CampaignIssues", (Concept)c)));
			EncyclopediaFilterGroup encyclopediaFilterGroup = new EncyclopediaFilterGroup(list, TORTextHelper.GetTextObject("tor_encyclopedia_filter_types", "Types", false));
			__result = new List<EncyclopediaFilterGroup> { encyclopediaFilterGroup };
		}
	}
}
