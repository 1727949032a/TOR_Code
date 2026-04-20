using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x02000169 RID: 361
	public class RunelordCareerButtonBehavior : CareerButtonBehaviorBase
	{
		// Token: 0x0600097B RID: 2427 RVA: 0x00061794 File Offset: 0x0005F994
		public RunelordCareerButtonBehavior(CareerObject career)
			: base(career)
		{
			MBTextManager.SetTextVariable("RUNE_EMPTY_ICON", string.Format("<img src=\"{0}\"/>", this._runeEmptyIcon), false);
			MBTextManager.SetTextVariable("RUNE_BATTLE_ICON", string.Format("<img src=\"{0}\"/>", this._runeBattleIcon), false);
			MBTextManager.SetTextVariable("RUNE_GUARDING_ICON", string.Format("<img src=\"{0}\"/>", this._runeGuardingIcon), false);
			MBTextManager.SetTextVariable("RUNE_RAPID_FIRE_ICON", string.Format("<img src=\"{0}\"/>", this._runeRapidFireIcon), false);
			MBTextManager.SetTextVariable("RUNE_SANCTUARY_ICON", string.Format("<img src=\"{0}\"/>", this._runeSanctuaryIcon), false);
			MBTextManager.SetTextVariable("RUNE_STROLLAZ_ICON", string.Format("<img src=\"{0}\"/>", this._runeStrollazIcon), false);
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0006189B File Offset: 0x0005FA9B
		public static List<string> GetRuneIds
		{
			get
			{
				return RunelordCareerButtonBehavior.UnitRunes.SelectQ((UnitRune x) => x.EffectId).ToListQ<string>();
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000618CC File Offset: 0x0005FACC
		private static int GetMaxRunesPerUnit()
		{
			return Hero.MainHero.HasCareerChoice("AnvilOfDoomPassive4") ? 2 : 1;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x000618F4 File Offset: 0x0005FAF4
		public override string CareerButtonIcon
		{
			get
			{
				List<UnitRune> currentActiveRunes = this.GetCurrentActiveRunes(this._setCharacter);
				bool flag = currentActiveRunes == null || !currentActiveRunes.Any<UnitRune>();
				string text;
				if (flag)
				{
					text = "CareerSystem\\rune_empty";
				}
				else
				{
					string effectId = currentActiveRunes.First<UnitRune>().EffectId;
					if (!true)
					{
					}
					string text2;
					if (!(effectId == "unit_rune_guarding"))
					{
						if (!(effectId == "unit_rune_sanctuary"))
						{
							if (!(effectId == "unit_rune_battle"))
							{
								if (!(effectId == "unit_rune_rapid_fire"))
								{
									if (!(effectId == "unit_rune_strollaz"))
									{
										text2 = "CareerSystem\\rune_empty";
									}
									else
									{
										text2 = "CareerSystem\\strollaz_rune";
									}
								}
								else
								{
									text2 = "CareerSystem\\rune_rapid_fire";
								}
							}
							else
							{
								text2 = "CareerSystem\\rune_battle";
							}
						}
						else
						{
							text2 = "CareerSystem\\rune_sanctuary";
						}
					}
					else
					{
						text2 = "CareerSystem\\rune_guarding";
					}
					if (!true)
					{
					}
					text = text2;
				}
				return text;
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x000619C4 File Offset: 0x0005FBC4
		public override void ButtonClickedEvent(CharacterObject characterObject, bool isPrisoner, bool shiftClick)
		{
			this._currentCharacter = characterObject;
			int num = 0;
			for (int i = 1; i < 4; i++)
			{
				bool flag = !Hero.MainHero.HasUnlockedCareerChoiceTier(i);
				if (flag)
				{
					break;
				}
				num = i;
			}
			this.PromptUnitRunes(num);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00061A0C File Offset: 0x0005FC0C
		private string GetRuneIcon(string runeEffectId)
		{
			if (!true)
			{
			}
			string text;
			if (!(runeEffectId == "unit_rune_guarding"))
			{
				if (!(runeEffectId == "unit_rune_sanctuary"))
				{
					if (!(runeEffectId == "unit_rune_battle"))
					{
						if (!(runeEffectId == "unit_rune_rapid_fire"))
						{
							if (!(runeEffectId == "unit_rune_strollaz"))
							{
								text = "RUNE_EMPTY_ICON";
							}
							else
							{
								text = "RUNE_STROLLAZ_ICON";
							}
						}
						else
						{
							text = "RUNE_RAPID_FIRE_ICON";
						}
					}
					else
					{
						text = "RUNE_BATTLE_ICON";
					}
				}
				else
				{
					text = "RUNE_SANCTUARY_ICON";
				}
			}
			else
			{
				text = "RUNE_GUARDING_ICON";
			}
			if (!true)
			{
			}
			return text;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00061A9C File Offset: 0x0005FC9C
		private void PromptUnitRunes(int tier)
		{
			List<UnitRune> list = (from x in RunelordCareerButtonBehavior.UnitRunes
				where x.CareerTier <= tier
				where x.EnchantmentBluePrintIdList.All((string blueprintId) => ItemTrait.All.Any((ItemTrait trait) => trait.ItemTraitStringId == blueprintId))
				select x).ToList<UnitRune>();
			List<InquiryElement> list2 = new List<InquiryElement>();
			List<UnitRune> currentActiveRunes = this.GetCurrentActiveRunes(this._currentCharacter);
			List<string> list3;
			if (currentActiveRunes == null)
			{
				list3 = null;
			}
			else
			{
				list3 = currentActiveRunes.Select((UnitRune r) => r.EffectId).ToList<string>();
			}
			List<string> list4 = list3 ?? new List<string>();
			bool flag = currentActiveRunes != null && currentActiveRunes.Any<UnitRune>();
			TextObject textObject = new TextObject("", null);
			bool flag2 = flag;
			if (flag2)
			{
				string text = string.Join(", ", currentActiveRunes.Select((UnitRune r) => r.RuneName.ToString()));
				textObject = TORTextHelper.GetTextObject("tor_unit_rune_warning_text", "WARNING : Current {CURRENT_RUNE} will be removed without compensation.", false);
				textObject.SetTextVariable("CURRENT_RUNE", text);
			}
			foreach (UnitRune unitRune in list)
			{
				bool flag3 = list4.Contains(unitRune.EffectId);
				if (!flag3)
				{
					List<string> blueprintList = unitRune.EnchantmentBluePrintIdList;
					TextObject textObject2 = unitRune.HintText;
					List<ValueTuple<string, ItemObject, int, int, bool>> list5;
					bool flag4 = this.HasIngredientsForUse(blueprintList, out list5);
					string runeIcon = this.GetRuneIcon(unitRune.EffectId);
					string text2 = string.Format("{{{0}}}{1}", runeIcon, unitRune.RuneName);
					bool flag5 = list5.Any(([TupleElementNames(new string[] { "Id", "ingredient", "cost", "available", "notKnown" })] ValueTuple<string, ItemObject, int, int, bool> x) => x.Item5);
					if (flag5)
					{
						StringBuilder stringBuilder = new StringBuilder();
						using (List<ValueTuple<string, ItemObject, int, int, bool>>.Enumerator enumerator2 = list5.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								ValueTuple<string, ItemObject, int, int, bool> entry = enumerator2.Current;
								ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == entry.Item1);
								stringBuilder.Append("{newline}" + itemTrait.ItemTraitName);
							}
						}
						GameTexts.SetVariable("UNKNOWN_RUNES_LIST", stringBuilder.ToString());
						textObject2 = TORTextHelper.GetTextObject("tor_unit_rune_unknown_runes_text", "You do not know the required runes: {REQUIRED_RUNES_LIST}", false);
						list2.Add(new InquiryElement(unitRune, new TextObject(text2, null).ToString(), null, false, textObject2.ToString()));
					}
					else
					{
						List<ItemTrait> list6 = ItemTrait.All.WhereQ((ItemTrait x) => blueprintList.Contains(x.ItemTraitStringId)).ToList<ItemTrait>();
						StringBuilder stringBuilder2 = new StringBuilder();
						foreach (ItemTrait itemTrait2 in list6)
						{
							stringBuilder2.Append(itemTrait2.ItemTraitName + "{newline}");
						}
						StringBuilder stringBuilder3 = new StringBuilder();
						ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.Party.ItemRoster;
						Dictionary<ItemObject, int> dictionary = new Dictionary<ItemObject, int>();
						foreach (ItemTrait itemTrait3 in list6)
						{
							int ingredientCost = this.GetIngredientCost(itemTrait3);
							ItemObject itemObjectForIngredient = TorEnchantingIngredients.GetItemObjectForIngredient(itemTrait3.IngredientItem);
							bool flag6 = itemObjectForIngredient != null;
							if (flag6)
							{
								bool flag7 = dictionary.ContainsKey(itemObjectForIngredient);
								if (flag7)
								{
									Dictionary<ItemObject, int> dictionary2 = dictionary;
									ItemObject itemObject = itemObjectForIngredient;
									dictionary2[itemObject] += ingredientCost;
								}
								else
								{
									dictionary[itemObjectForIngredient] = ingredientCost;
								}
							}
						}
						foreach (KeyValuePair<ItemObject, int> keyValuePair in dictionary)
						{
							int itemNumber = itemRoster.GetItemNumber(keyValuePair.Key);
							StringBuilder stringBuilder4 = stringBuilder3;
							string[] array = new string[6];
							array[0] = keyValuePair.Value.ToString();
							array[1] = " (";
							array[2] = itemNumber.ToString();
							array[3] = ") ";
							int num = 4;
							TextObject name = keyValuePair.Key.Name;
							array[num] = ((name != null) ? name.ToString() : null);
							array[5] = "{newline}";
							stringBuilder4.Append(string.Concat(array));
						}
						GameTexts.SetVariable("RUNE_COST_LIST", stringBuilder3.ToString());
						GameTexts.SetVariable("RUNE_DESCRIPTION", textObject2.ToString());
						bool flag8 = !flag4;
						if (flag8)
						{
							textObject2 = TORTextHelper.GetTextObject("tor_unit_rune_cost_insufficient", "{RUNE_DESCRIPTION}{newline}Required ingredients:{newline}{RUNE_COST_LIST}{newline}You do not have enough ingredients!", false);
						}
						else
						{
							textObject2 = TORTextHelper.GetTextObject("tor_unit_rune_cost_display", "{RUNE_DESCRIPTION}{newline}{newline}Required ingredients:{newline}{RUNE_COST_LIST}", false);
						}
						list2.Add(new InquiryElement(unitRune, new TextObject(text2, null).ToString(), null, flag4, textObject2.ToString()));
					}
				}
			}
			bool flag9 = flag;
			if (flag9)
			{
				string text3 = string.Join(", ", currentActiveRunes.Select((UnitRune r) => r.RuneName.ToString()));
				list2.Add(CareerButtonHelper.CreateRemoveOption(text3, "tor_unit_rune_remove_hint", "Remove all runes from this unit without compensation."));
			}
			int maxRunesPerUnit = RunelordCareerButtonBehavior.GetMaxRunesPerUnit();
			TextObject textObject3 = TORTextHelper.GetTextObject("tor_unit_rune_title", "Unit runes", false);
			TextObject textObject4 = TORTextHelper.GetTextObject("tor_unit_rune_description", "Choose a rune to add to the equipment of your units. {RUNE_WARNING_TEXT}", false);
			textObject4.SetTextVariable("RUNE_WARNING_TEXT", textObject);
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(textObject3.ToString(), textObject4.ToString(), list2, true, 1, maxRunesPerUnit, TORTextHelper.GetText("tor_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("tor_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.SelectedRunes), null, "", false);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00062100 File Offset: 0x00060300
		private List<UnitRune> GetCurrentActiveRunes(CharacterObject character)
		{
			return CareerButtonHelper.GetCurrentActiveItems<UnitRune>(character, RunelordCareerButtonBehavior.UnitRunes, (UnitRune r) => r.EffectId);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0006213C File Offset: 0x0006033C
		private void SelectedRunes(List<InquiryElement> inquiryElements)
		{
			List<UnitRune> currentActiveRunes = this.GetCurrentActiveRunes(this._currentCharacter);
			CareerButtonHelper.ProcessSelection<UnitRune>(this._currentCharacter, inquiryElements, currentActiveRunes, (UnitRune rune) => rune.EffectId, delegate(UnitRune rune)
			{
				this.DeductRuneCost(rune);
			}, null);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00062194 File Offset: 0x00060394
		private void DeductRuneCost(UnitRune rune)
		{
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.ItemRoster;
			Dictionary<ItemObject, int> dictionary = new Dictionary<ItemObject, int>();
			using (List<string>.Enumerator enumerator = rune.EnchantmentBluePrintIdList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string traitId = enumerator.Current;
					ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == traitId);
					bool flag = itemTrait == null;
					if (!flag)
					{
						int ingredientCost = this.GetIngredientCost(itemTrait);
						ItemObject itemObjectForIngredient = TorEnchantingIngredients.GetItemObjectForIngredient(itemTrait.IngredientItem);
						bool flag2 = itemObjectForIngredient == null;
						if (!flag2)
						{
							bool flag3 = dictionary.ContainsKey(itemObjectForIngredient);
							if (flag3)
							{
								Dictionary<ItemObject, int> dictionary2 = dictionary;
								ItemObject itemObject = itemObjectForIngredient;
								dictionary2[itemObject] += ingredientCost;
							}
							else
							{
								dictionary[itemObjectForIngredient] = ingredientCost;
							}
						}
					}
				}
			}
			foreach (KeyValuePair<ItemObject, int> keyValuePair in dictionary)
			{
				itemRoster.AddToCounts(keyValuePair.Key, -keyValuePair.Value);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000622E8 File Offset: 0x000604E8
		private int GetIngredientCost(ItemTrait itemTrait)
		{
			bool flag = itemTrait == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				int num2 = 3;
				bool flag2 = Hero.MainHero.HasCareerChoice("LegacyOfGrungniPassive3");
				if (flag2)
				{
					num2 = 2;
				}
				num = num2 * itemTrait.IngredientAmount;
			}
			return num;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0006232C File Offset: 0x0006052C
		private bool HasIngredientsForUse(List<string> blueprintList, [TupleElementNames(new string[] { "Id", "ingredient", "cost", "available", "notKnown" })] out List<ValueTuple<string, ItemObject, int, int, bool>> failed)
		{
			failed = new List<ValueTuple<string, ItemObject, int, int, bool>>();
			IEnumerable<ItemTrait> enumerable = ItemTrait.All.WhereQ((ItemTrait x) => blueprintList.Contains(x.ItemTraitStringId));
			ItemRoster itemRoster = Hero.MainHero.PartyBelongedTo.Party.ItemRoster;
			foreach (ItemTrait itemTrait in enumerable)
			{
				bool flag = !Hero.MainHero.HasKnownEnchantmentBlueprint(itemTrait.ItemTraitStringId);
				bool flag2 = flag;
				if (flag2)
				{
					int ingredientCost = this.GetIngredientCost(itemTrait);
					ItemObject itemObjectForIngredient = TorEnchantingIngredients.GetItemObjectForIngredient(itemTrait.IngredientItem);
					int itemNumber = itemRoster.GetItemNumber(itemObjectForIngredient);
					failed.Add(new ValueTuple<string, ItemObject, int, int, bool>(itemTrait.ItemTraitStringId, itemObjectForIngredient, ingredientCost, itemNumber, flag));
				}
			}
			bool flag3 = failed.Any<ValueTuple<string, ItemObject, int, int, bool>>();
			bool flag4;
			if (flag3)
			{
				flag4 = false;
			}
			else
			{
				Dictionary<ItemObject, int> dictionary = new Dictionary<ItemObject, int>();
				foreach (ItemTrait itemTrait2 in enumerable)
				{
					int ingredientCost2 = this.GetIngredientCost(itemTrait2);
					ItemObject itemObjectForIngredient2 = TorEnchantingIngredients.GetItemObjectForIngredient(itemTrait2.IngredientItem);
					bool flag5 = itemObjectForIngredient2 != null;
					if (flag5)
					{
						bool flag6 = dictionary.ContainsKey(itemObjectForIngredient2);
						if (flag6)
						{
							Dictionary<ItemObject, int> dictionary2 = dictionary;
							ItemObject itemObject = itemObjectForIngredient2;
							dictionary2[itemObject] += ingredientCost2;
						}
						else
						{
							dictionary[itemObjectForIngredient2] = ingredientCost2;
						}
					}
				}
				foreach (KeyValuePair<ItemObject, int> keyValuePair in dictionary)
				{
					ItemObject key = keyValuePair.Key;
					int value = keyValuePair.Value;
					int itemNumber2 = itemRoster.GetItemNumber(key);
					bool flag7 = itemNumber2 < value;
					if (flag7)
					{
						failed.Add(new ValueTuple<string, ItemObject, int, int, bool>("", key, value, itemNumber2, false));
					}
				}
				flag4 = !failed.Any<ValueTuple<string, ItemObject, int, int, bool>>();
			}
			return flag4;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0006255C File Offset: 0x0006075C
		public override bool ShouldButtonBeVisible(CharacterObject characterObject, bool isPrisoner)
		{
			this._setCharacter = characterObject;
			bool flag = !Hero.MainHero.HasAttribute("PlayerRunesmith");
			return !flag && !isPrisoner && characterObject.Culture.StringId == "sturgia";
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x000625AC File Offset: 0x000607AC
		public override bool ShouldButtonBeActive(CharacterObject characterObject, out TextObject displayText, bool isPrisoner)
		{
			displayText = null;
			List<UnitRune> currentActiveRunes = this.GetCurrentActiveRunes(characterObject);
			bool flag = currentActiveRunes != null && currentActiveRunes.Any<UnitRune>();
			bool isHero = characterObject.IsHero;
			bool flag2;
			if (isHero)
			{
				displayText = TORTextHelper.GetTextObject("tor_unit_rune_not_for_heroes_text", "Doesnt work for heroes", false);
				flag2 = false;
			}
			else
			{
				bool flag3 = flag;
				if (flag3)
				{
					displayText = CareerButtonHelper.BuildCurrentItemsDisplayText<UnitRune>(currentActiveRunes, (UnitRune r) => r.RuneName.ToString(), (UnitRune r) => r.HintText.ToString());
				}
				HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
				bool flag4 = !extendedInfo.KnownEnchantmentBlueprints.AnyQ<string>();
				if (flag4)
				{
					displayText = TORTextHelper.GetTextObject("tor_unit_rune_no_runes_known_text", "Hero doesn't know any Runes yet", false);
					flag2 = false;
				}
				else
				{
					bool flag5 = Hero.MainHero.CurrentSettlement == null || (Hero.MainHero.CurrentSettlement != null && !Hero.MainHero.CurrentSettlement.IsDwarfKarak());
					if (flag5)
					{
						bool flag6 = !flag;
						if (flag6)
						{
							displayText = TORTextHelper.GetTextObject("tor_unit_rune_only_in_karak_text", "Only possible inside a dwarf Karak. Visit a Dwarf Karak", false);
						}
						flag2 = false;
					}
					else
					{
						bool flag7 = !flag;
						if (flag7)
						{
							displayText = TORTextHelper.GetTextObject("tor_unit_rune_add_rune_text", "add a Rune for Units", false);
						}
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x040007CE RID: 1998
		private string _runeEmptyIcon = "CareerSystem\\rune_empty";

		// Token: 0x040007CF RID: 1999
		private string _runeBattleIcon = "CareerSystem\\rune_battle";

		// Token: 0x040007D0 RID: 2000
		private string _runeGuardingIcon = "CareerSystem\\rune_guarding";

		// Token: 0x040007D1 RID: 2001
		private string _runeRapidFireIcon = "CareerSystem\\rune_rapid_fire";

		// Token: 0x040007D2 RID: 2002
		private string _runeSanctuaryIcon = "CareerSystem\\rune_sanctuary";

		// Token: 0x040007D3 RID: 2003
		private string _runeStrollazIcon = "CareerSystem\\strollaz_rune";

		// Token: 0x040007D4 RID: 2004
		private static readonly List<UnitRune> UnitRunes = new List<UnitRune>(9)
		{
			new UnitRune("unit_rune_guarding", TORTextHelper.GetTextObject("tor_unit_rune_guarding_name", "Rune of Guarding", false), TORTextHelper.GetTextObject("tor_unit_rune_guarding_desc", "15% extra physical resistance.", false), "unit_rune_guarding", new List<string> { "dw_rune_stone", "dw_rune_protection", "dw_rune_shielding" }, 1),
			new UnitRune("unit_rune_sanctuary", TORTextHelper.GetTextObject("tor_unit_rune_sanctuary_name", "Rune of Sanctuary", false), TORTextHelper.GetTextObject("tor_unit_rune_sanctuary_desc", "30% extra magic resistance.", false), "unit_rune_sanctuary", new List<string> { "dw_rune_vigour", "dw_rune_parrying", "dw_rune_protection" }, 1),
			new UnitRune("unit_rune_battle", TORTextHelper.GetTextObject("tor_unit_rune_battle_name", "Rune of Battle", false), TORTextHelper.GetTextObject("tor_unit_rune_battle_desc", "30% extra physical damage.", false), "unit_rune_battle", new List<string> { "dw_rune_striking", "dw_rune_might", "dw_rune_fire" }, 1),
			new UnitRune("unit_rune_retribution", TORTextHelper.GetTextObject("tor_unit_rune_retribution_name", "Rune of Retribution", false), TORTextHelper.GetTextObject("tor_unit_rune_retribution_desc", "25% extra fire resistance, 35% extra fire damage.", false), "unit_rune_retribution", new List<string> { "dw_rune_spell_eating", "dw_rune_preservation", "dw_rune_fortitude" }, 2),
			new UnitRune("unit_rune_rapid_fire", TORTextHelper.GetTextObject("tor_unit_rune_rapid_fire_name", "Rune of Rapid Fire", false), TORTextHelper.GetTextObject("tor_unit_rune_rapid_fire_desc", "60% extra reload speed.", false), "unit_rune_rapid_fire", new List<string> { "dw_rune_head_wrecking", "dw_rune_beastslaying", "dw_rune_reloading" }, 2),
			new UnitRune("unit_rune_strollaz", TORTextHelper.GetTextObject("tor_unit_rune_strollaz_name", "Strollaz' Rune", false), TORTextHelper.GetTextObject("tor_unit_rune_strollaz_desc", "35% extra movement speed.", false), "unit_rune_strollaz", new List<string> { "dw_rune_speed", "dw_rune_striking", "dw_rune_impact" }, 2),
			new UnitRune("unit_rune_valaya", TORTextHelper.GetTextObject("tor_unit_rune_valaya_name", "Master Rune of Valaya", false), TORTextHelper.GetTextObject("tor_unit_rune_valaya_desc", "30% extra Ward Save.", false), "unit_rune_valaya", new List<string> { "dw_master_rune_adamant", "dw_master_rune_gromril", "dw_master_rune_skaldour" }, 3),
			new UnitRune("unit_rune_grungni", TORTextHelper.GetTextObject("tor_unit_rune_grungni_name", "Master Rune of Grungni", false), TORTextHelper.GetTextObject("tor_unit_rune_grungni_desc", "Reduce incoming ranged damage by 75%.", false), "unit_rune_grungni", new List<string> { "dw_master_rune_steel", "dw_master_rune_gromril", "dw_master_rune_preservation" }, 3),
			new UnitRune("unit_rune_grimnir", TORTextHelper.GetTextObject("tor_unit_rune_grimnir_name", "Master Rune of Grimnir", false), TORTextHelper.GetTextObject("tor_unit_rune_grimnir_desc", "20% extra attack speed, 35% extra physical and fire damage.", false), "unit_rune_grimnir", new List<string> { "dw_master_rune_swiftness", "dw_master_rune_breaking", "dw_rune_fury" }, 3)
		};

		// Token: 0x040007D5 RID: 2005
		private CharacterObject _currentCharacter = null;

		// Token: 0x040007D6 RID: 2006
		private CharacterObject _setCharacter;
	}
}
