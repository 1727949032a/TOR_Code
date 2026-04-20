using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x02000222 RID: 546
	public static class EnchantmentHelper
	{
		// Token: 0x06001295 RID: 4757 RVA: 0x000A83F4 File Offset: 0x000A65F4
		public static ItemObject CreateEnchantedItem(ItemObject original, List<string> traits = null, string newName = null, bool playerCrafted = false, ItemModifier itemModifier = null)
		{
			int num = MBRandom.RandomInt();
			bool flag = itemModifier != null;
			string text;
			if (flag)
			{
				text = original.StringId + num.ToString() + itemModifier.StringId;
			}
			else
			{
				text = original.StringId + num.ToString();
			}
			return EnchantmentHelper.CreateItemCopy(original, text, newName, playerCrafted, traits, itemModifier);
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000A845C File Offset: 0x000A665C
		private static ItemObject CreateItemCopy(ItemObject copyFrom, string newId, string newName, bool playerCrafted, List<string> traits = null, ItemModifier itemModifier = null)
		{
			ItemObject itemObject = new ItemObject();
			itemObject.CopyPropertiesFrom(copyFrom);
			itemObject.StringId = newId;
			AccessTools.Property(typeof(ItemObject), "Name").SetValue(itemObject, new TextObject(newName, null));
			itemObject.Initialize();
			if (playerCrafted)
			{
				ItemObject.InitAsPlayerCraftedItem(ref itemObject);
			}
			itemObject.DetermineItemCategoryForItem();
			MBObjectManager.Instance.RegisterObject<ItemObject>(itemObject);
			itemObject.AfterInitialized();
			TORCampaignEvents.Instance.OnItemDuplicated(itemObject, copyFrom, traits);
			return itemObject;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000A84E8 File Offset: 0x000A66E8
		private static List<ItemObject> GetBlueprintItems(List<string> prefixList)
		{
			Func<ItemTrait, bool> <>9__3;
			return MBObjectManager.Instance.GetObjectTypeList<ItemObject>().Where(delegate(ItemObject item)
			{
				bool flag;
				if (item.IsInventoryUsable())
				{
					flag = item.GetTraits().Any((ItemTrait trait) => trait.OnInventoryUseScript != null && trait.OnInventoryUseScript.InventoryScriptName.Contains("EnchantmentBlueprintScript"));
				}
				else
				{
					flag = false;
				}
				return flag;
			}).WhereQ(delegate(ItemObject item)
			{
				IEnumerable<ItemTrait> traits = item.GetTraits();
				Func<ItemTrait, bool> func;
				if ((func = <>9__3) == null)
				{
					func = (<>9__3 = (ItemTrait trait) => prefixList.Any((string prefix) => trait.ItemTraitStringId.Contains(prefix)));
				}
				return traits.Any(func);
			})
				.ToList<ItemObject>();
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000A854C File Offset: 0x000A674C
		private static bool TryGetBlueprintData(ItemObject item, out string blueprintId, out SkillObject requiredSkill, out int requiredSkillValue, out string restriction)
		{
			blueprintId = null;
			requiredSkill = null;
			requiredSkillValue = 0;
			restriction = null;
			ItemTrait itemTrait = item.GetTraits().FirstOrDefault<ItemTrait>();
			bool flag = ((itemTrait != null) ? itemTrait.OnInventoryUseScript : null) == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				List<string> arguments = itemTrait.OnInventoryUseScript.InventoryScriptArguments;
				bool flag3 = arguments == null || arguments.Count < 3;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					blueprintId = arguments[0];
					List<SkillObject> defaultSkills = Game.Current.DefaultSkills.GetDefaultSkills();
					defaultSkills.AddRange(TORSkills.Instance.GetTorSkills());
					requiredSkill = defaultSkills.FirstOrDefault((SkillObject x) => x.StringId == arguments[1]);
					bool flag4 = requiredSkill == null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = !int.TryParse(arguments[2], out requiredSkillValue);
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							restriction = ((arguments.Count > 3) ? arguments[3] : null);
							flag2 = true;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000A8670 File Offset: 0x000A6870
		private static bool IsBlueprintCurrentlyApplicableToParty(string blueprintId)
		{
			bool flag = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero hero) => hero.HasKnownEnchantmentBlueprint(blueprintId));
			return flag || Hero.MainHero.PartyBelongedTo.ItemRoster.Any(delegate(ItemRosterElement rosterElement)
			{
				string text;
				SkillObject skillObject;
				int num;
				string text2;
				return EnchantmentHelper.TryGetBlueprintData(rosterElement.EquipmentElement.Item, out text, out skillObject, out num, out text2) && text == blueprintId;
			});
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000A86D8 File Offset: 0x000A68D8
		private static List<Hero> GetEligibleHeroesForBlueprint(string blueprintId, SkillObject requiredSkill, int requiredSkillValue, string restriction, bool requireRequiredSkill)
		{
			List<Hero> list = new List<Hero>();
			Func<LoreObject, bool> <>9__0;
			foreach (Hero hero in Hero.MainHero.PartyBelongedTo.GetMemberHeroes())
			{
				bool flag = hero.HasKnownEnchantmentBlueprint(blueprintId);
				if (!flag)
				{
					bool flag2 = restriction != null;
					if (flag2)
					{
						HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
						bool flag3;
						if (extendedInfo != null)
						{
							IEnumerable<LoreObject> knownLores = extendedInfo.KnownLores;
							Func<LoreObject, bool> func;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = (LoreObject lore) => lore != null && lore.ID == restriction);
							}
							flag3 = knownLores.Any(func);
						}
						else
						{
							flag3 = false;
						}
						bool flag4 = !flag3 && !hero.HasAttribute(restriction);
						if (flag4)
						{
							continue;
						}
					}
					bool flag5 = requireRequiredSkill && hero.GetSkillValue(requiredSkill) < requiredSkillValue;
					if (!flag5)
					{
						list.Add(hero);
					}
				}
			}
			return list;
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000A87F8 File Offset: 0x000A69F8
		public static bool HasAnyLearnableEnchantmentRecipe(List<string> prefixList)
		{
			foreach (ItemObject itemObject in EnchantmentHelper.GetBlueprintItems(prefixList))
			{
				string text;
				SkillObject skillObject;
				int num;
				string text2;
				bool flag = !EnchantmentHelper.TryGetBlueprintData(itemObject, out text, out skillObject, out num, out text2);
				if (!flag)
				{
					bool flag2 = EnchantmentHelper.IsBlueprintCurrentlyApplicableToParty(text);
					if (!flag2)
					{
						bool flag3 = EnchantmentHelper.GetEligibleHeroesForBlueprint(text, skillObject, num, text2, false).Any<Hero>();
						if (flag3)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000A8898 File Offset: 0x000A6A98
		public static void OpenEnchantmentRecipeShop(List<string> prefixList, string culture, bool blessings = false)
		{
			List<ItemObject> blueprintItems = EnchantmentHelper.GetBlueprintItems(prefixList);
			List<ItemObject> list = new List<ItemObject>();
			foreach (ItemObject itemObject in blueprintItems)
			{
				string text;
				SkillObject skillObject;
				int num;
				string text2;
				bool flag = !EnchantmentHelper.TryGetBlueprintData(itemObject, out text, out skillObject, out num, out text2);
				if (!flag)
				{
					bool flag2 = EnchantmentHelper.IsBlueprintCurrentlyApplicableToParty(text);
					if (!flag2)
					{
						bool flag3 = EnchantmentHelper.GetEligibleHeroesForBlueprint(text, skillObject, num, text2, false).Any<Hero>();
						if (flag3)
						{
							list.Add(itemObject);
						}
					}
				}
			}
			List<InquiryElement> list2 = new List<InquiryElement>();
			foreach (ItemObject itemObject2 in list)
			{
				ItemTrait itemTrait = itemObject2.GetTraits().FirstOrDefault<ItemTrait>();
				bool flag4 = itemTrait == null;
				if (flag4)
				{
					TORCommon.Log("Enchantment blueprint " + itemObject2.StringId + " has no traits. Skipping this item.", LogLevel.Error);
				}
				else
				{
					bool flag5 = itemTrait.OnInventoryUseScript == null;
					if (flag5)
					{
						TORCommon.Log("Enchantment blueprint " + itemObject2.StringId + " has no inventory use script. Skipping this item.", LogLevel.Error);
					}
					else
					{
						List<string> inventoryScriptArguments = itemTrait.OnInventoryUseScript.InventoryScriptArguments;
						bool flag6 = inventoryScriptArguments == null || inventoryScriptArguments.Count < 3;
						if (flag6)
						{
							int num2 = ((inventoryScriptArguments != null) ? inventoryScriptArguments.Count : 0);
							TORCommon.Log(string.Format("Enchantment blueprint {0} has insufficient arguments (expected at least 3, got {1})", itemObject2.StringId, num2), LogLevel.Error);
						}
						else
						{
							TextObject textObject = new TextObject("{TRAIT_EFFECT}\n\n{REQUIREMENT_TEXT}\n\n{COMPLETE_COST}", null);
							SkillObject skill;
							int skillValue;
							string restriction;
							string id;
							bool flag7 = !EnchantmentHelper.TryGetBlueprintData(itemObject2, out id, out skill, out skillValue, out restriction);
							if (!flag7)
							{
								List<Hero> eligibleHeroesForBlueprint = EnchantmentHelper.GetEligibleHeroesForBlueprint(id, skill, skillValue, restriction, false);
								bool flag8 = !eligibleHeroesForBlueprint.Any<Hero>();
								if (!flag8)
								{
									List<Hero> list3 = eligibleHeroesForBlueprint.Where((Hero hero) => hero.GetSkillValue(skill) >= skillValue).ToList<Hero>();
									bool flag9 = list3.Any<Hero>();
									string text3 = "";
									bool flag10 = !string.IsNullOrEmpty(restriction);
									if (flag10)
									{
										LoreObject loreObject = LoreObject.GetAll().FirstOrDefault((LoreObject x) => x.ID == restriction);
										bool flag11 = loreObject != null;
										if (flag11)
										{
											text3 = "This enchantment is bound to the Lore of " + loreObject.Name + ". ";
										}
										else
										{
											text3 = "This enchantment requires " + restriction + ". ";
										}
									}
									bool flag12 = !flag9;
									if (flag12)
									{
										bool flag13 = eligibleHeroesForBlueprint.Count == 1;
										if (flag13)
										{
											Hero hero2 = eligibleHeroesForBlueprint[0];
											bool flag14 = hero2 == Hero.MainHero;
											if (flag14)
											{
												TextObject textObject2 = textObject;
												string text4 = "REQUIREMENT_TEXT";
												string[] array = new string[6];
												array[0] = text3;
												array[1] = "You don't have enough ";
												int num3 = 2;
												TextObject name = skill.Name;
												array[num3] = ((name != null) ? name.ToString() : null);
												array[3] = ". Requires ";
												array[4] = skillValue.ToString();
												array[5] = ".";
												textObject2.SetTextVariable(text4, string.Concat(array));
											}
											else
											{
												TextObject textObject3 = textObject;
												string text5 = "REQUIREMENT_TEXT";
												string[] array2 = new string[7];
												array2[0] = text3;
												int num4 = 1;
												TextObject name2 = hero2.Name;
												array2[num4] = ((name2 != null) ? name2.ToString() : null);
												array2[2] = " doesn't have enough ";
												int num5 = 3;
												TextObject name3 = skill.Name;
												array2[num5] = ((name3 != null) ? name3.ToString() : null);
												array2[4] = ". Requires ";
												array2[5] = skillValue.ToString();
												array2[6] = ".";
												textObject3.SetTextVariable(text5, string.Concat(array2));
											}
										}
										else
										{
											TextObject textObject4 = textObject;
											string text6 = "REQUIREMENT_TEXT";
											string[] array3 = new string[6];
											array3[0] = text3;
											array3[1] = "None of your eligible characters have enough ";
											int num6 = 2;
											TextObject name4 = skill.Name;
											array3[num6] = ((name4 != null) ? name4.ToString() : null);
											array3[3] = ". Requires ";
											array3[4] = skillValue.ToString();
											array3[5] = ".";
											textObject4.SetTextVariable(text6, string.Concat(array3));
										}
									}
									else
									{
										textObject.SetTextVariable("REQUIREMENT_TEXT", "");
									}
									CustomResource cultureSpecificCustomResource = Hero.MainHero.GetCultureSpecificCustomResource();
									float customResourceGeneralizedFactor = cultureSpecificCustomResource.GetCustomResourceGeneralizedFactor();
									int num7 = (int)customResourceGeneralizedFactor * skillValue;
									int value = itemObject2.Value;
									bool flag15 = flag9;
									if (flag15)
									{
										TextObject textObject5;
										bool flag16 = !textObject.GetVariableValue("REQUIREMENT_TEXT", out textObject5) || (textObject5 != null && textObject5.ToString().IsEmpty<char>());
										if (flag16)
										{
											bool flag17 = (float)num7 >= Hero.MainHero.GetCultureSpecificCustomResourceValue();
											if (flag17)
											{
												flag9 = false;
												textObject.SetTextVariable("REQUIREMENT_TEXT", "Not enough {CUSTOMRESOURCE}");
											}
											bool flag18 = value >= Hero.MainHero.Gold;
											if (flag18)
											{
												flag9 = false;
												textObject.SetTextVariable("REQUIREMENT_TEXT", "Not enough {GOLD_ICON}.");
											}
										}
									}
									ItemTrait itemTrait2 = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == id);
									bool flag19 = itemTrait2 != null;
									if (flag19)
									{
										string text7 = GameTexts.FindText("tor_enchantmentshop_restriction", itemTrait2.ValidItemType.ToString()).ToString();
										GameTexts.SetVariable("VALIDTYPE_RESTRICTION", text7);
									}
									bool flag20 = flag9;
									if (flag20)
									{
										textObject = new TextObject(itemTrait.ItemTraitDescription + "\n {GOLD_VALUE}{GOLD_ICON} , {CR_VALUE}{CUSTOMRESOURCE},\n {VALIDTYPE_RESTRICTION}", null);
									}
									textObject.SetTextVariable("TRAIT_EFFECT", itemTrait.ItemTraitDescription);
									textObject.SetTextVariable("COMPLETE_COST", "{GOLD_VALUE}{GOLD_ICON} , {CR_VALUE}{CUSTOMRESOURCE}");
									GameTexts.SetVariable("CR_VALUE", num7);
									GameTexts.SetVariable("CUSTOMRESOURCE", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
									GameTexts.SetVariable("GOLD_VALUE", itemObject2.Value);
									list2.Add(new InquiryElement(new Tuple<List<Hero>, ItemObject>(eligibleHeroesForBlueprint, itemObject2), itemObject2.Name.ToString(), new ItemImageIdentifier(itemObject2, ""), flag9, textObject.ToString()));
								}
							}
						}
					}
				}
			}
			string text8;
			if (blessings)
			{
				text8 = "blessings";
			}
			else
			{
				text8 = culture;
			}
			string text9 = GameTexts.FindText("tor_enchantmentshop_title", text8).ToString();
			string text10 = GameTexts.FindText("tor_enchantmentshop_description", text8).ToString();
			string text11 = text9;
			string text12 = text10;
			List<InquiryElement> list4 = list2;
			bool flag21 = true;
			int num8 = 1;
			int num9 = 1;
			string text13 = "Accept";
			string text14 = "Cancel";
			Action<List<InquiryElement>> action;
			if ((action = EnchantmentHelper.<>O.<0>__AddEnchantment) == null)
			{
				action = (EnchantmentHelper.<>O.<0>__AddEnchantment = new Action<List<InquiryElement>>(EnchantmentHelper.AddEnchantment));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(text11, text12, list4, flag21, num8, num9, text13, text14, action, null, "", true);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000A8F98 File Offset: 0x000A7198
		private static void AddEnchantment(List<InquiryElement> inquiryElements)
		{
			InquiryElement inquiryElement = inquiryElements.FirstOrDefault<InquiryElement>();
			Tuple<List<Hero>, ItemObject> tuple = (Tuple<List<Hero>, ItemObject>)((inquiryElement != null) ? inquiryElement.Identifier : null);
			bool flag = tuple == null;
			if (!flag)
			{
				List<Hero> item = tuple.Item1;
				ItemObject item2 = tuple.Item2;
				ItemTrait itemTrait = item2.GetTraits().FirstOrDefault<ItemTrait>();
				List<string> inventoryScriptArguments = itemTrait.OnInventoryUseScript.InventoryScriptArguments;
				int num = 0;
				int.TryParse(inventoryScriptArguments[2], out num);
				Hero hero;
				if (item.Count != 1)
				{
					hero = item.FirstOrDefault((Hero x) => x == Hero.MainHero);
				}
				else
				{
					hero = item[0];
				}
				Hero hero2 = hero;
				bool flag2 = hero2 != null;
				if (flag2)
				{
					hero2.AddEnchantmentBlueprint(inventoryScriptArguments[0], true);
				}
				else
				{
					Hero.MainHero.PartyBelongedTo.ItemRoster.Add(new ItemRosterElement(item2, 1, null));
					TextObject textObject = TORTextHelper.GetTextObject("tor_item_added_to_inventory_text", "{ITEM_NAME} was added to the inventory", false);
					textObject.SetTextVariable("ITEM_NAME", item2.Name);
					MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
				}
				float num2 = (float)num * Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceGeneralizedFactor();
				Hero.MainHero.AddCultureSpecificCustomResource(-num2);
				Hero.MainHero.ChangeHeroGold(-item2.Value);
			}
		}

		// Token: 0x02000503 RID: 1283
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400162C RID: 5676
			public static Action<List<InquiryElement>> <0>__AddEnchantment;
		}
	}
}
