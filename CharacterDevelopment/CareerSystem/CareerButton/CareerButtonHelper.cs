using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Extensions.UI;

namespace TOR_Core.CharacterDevelopment.CareerSystem.CareerButton
{
	// Token: 0x0200015B RID: 347
	public static class CareerButtonHelper
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x0005DAF0 File Offset: 0x0005BCF0
		public static int GetMaximumExchangeTroops(CharacterObject originalTroop, bool isPrisoner, int upperBoundNumberTroops, int goldCost, int customResourceCost)
		{
			int num = 1;
			int num2 = (isPrisoner ? Hero.MainHero.PartyBelongedTo.PrisonRoster.GetElementNumber(originalTroop) : Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementNumber(originalTroop));
			int num3 = num2;
			bool flag = customResourceCost > 0;
			if (flag)
			{
				int num4 = CustomResourceManager.GetPendingResources().Values.ToList<int>().Sum();
				float num5 = Hero.MainHero.GetCultureSpecificCustomResourceValue() - (float)num4;
				num = (int)((num5 / (float)customResourceCost >= (float)upperBoundNumberTroops) ? ((float)upperBoundNumberTroops) : (num5 / (float)customResourceCost));
			}
			bool flag2 = goldCost > 0;
			if (flag2)
			{
				int partyGoldChangeAmount = PartyScreenHelper.GetActivePartyState().PartyScreenLogic.CurrentData.PartyGoldChangeAmount;
				int num6 = Hero.MainHero.Gold - partyGoldChangeAmount;
				num3 = ((num6 / goldCost >= upperBoundNumberTroops) ? upperBoundNumberTroops : (num6 / goldCost));
			}
			bool flag3 = goldCost <= 0 && customResourceCost <= 0;
			int num7;
			if (flag3)
			{
				num7 = MathF.Min(num2, upperBoundNumberTroops);
			}
			else
			{
				num = MathF.Min(num, num3);
				num = MathF.Min(num, num2);
				num7 = num;
			}
			return num7;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0005DBF3 File Offset: 0x0005BDF3
		public static void RemoveUnit(CharacterObject targetCharacterObject, bool updateScreen, bool isPrisoner = false)
		{
			CareerButtonHelper.ExchangeUnitForNewUnit(targetCharacterObject, null, updateScreen, isPrisoner);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0005DC00 File Offset: 0x0005BE00
		public static void ExchangeUnitForNewUnit(CharacterObject targetCharacterObject, CharacterObject newUnit, bool updateScreen, bool isPrisoner = false)
		{
			PartyScreenLogic partyScreenLogic = PartyScreenHelper.GetActivePartyState().PartyScreenLogic;
			PartyScreenLogic.PresentationUpdate updateDelegate = partyScreenLogic.UpdateDelegate;
			PartyScreenLogic.PartyCommand partyCommand = new PartyScreenLogic.PartyCommand();
			TroopRoster troopRoster = (isPrisoner ? Hero.MainHero.PartyBelongedTo.PrisonRoster : Hero.MainHero.PartyBelongedTo.MemberRoster);
			int num = troopRoster.FindIndexOfTroop(targetCharacterObject);
			troopRoster.AddToCounts(targetCharacterObject, -1, false, 0, 0, true, -1);
			TroopRosterElement troopRosterElement = default(TroopRosterElement);
			bool flag = num != -1;
			if (flag)
			{
				troopRosterElement = troopRoster.GetElementCopyAtIndex(num);
			}
			PartyScreenLogic.TroopType troopType = (isPrisoner ? PartyScreenLogic.TroopType.Prisoner : PartyScreenLogic.TroopType.Member);
			int num2 = partyScreenLogic.GetIndexToInsertTroop(PartyScreenLogic.PartyRosterSide.Right, troopType, new TroopRosterElement(targetCharacterObject));
			int num3 = (isPrisoner ? Hero.MainHero.PartyBelongedTo.PrisonRoster.GetElementNumber(targetCharacterObject) : Hero.MainHero.PartyBelongedTo.MemberRoster.GetElementNumber(targetCharacterObject));
			if (updateScreen)
			{
				partyCommand.FillForRecruitTroop(PartyScreenLogic.PartyRosterSide.Right, troopType, targetCharacterObject, -1, num2);
				partyScreenLogic.AddCommand(partyCommand);
				bool flag2 = num3 <= 0;
				if (flag2)
				{
					MBInformationManager.HideInformations();
					MBBindingList<PartyCharacterVM> mbbindingList = (isPrisoner ? PartyVMExtension.ViewModelInstance.MainPartyPrisoners : PartyVMExtension.ViewModelInstance.MainPartyTroops);
					PartyCharacterVM partyCharacterVM = mbbindingList.FirstOrDefault((PartyCharacterVM x) => x.Character == targetCharacterObject);
					mbbindingList.Remove(partyCharacterVM);
					PartyVMExtension.ViewModelInstance.ExecuteRemoveZeroCounts();
				}
				PartyVMExtension.ViewModelInstance.RefreshValues();
			}
			bool flag3 = newUnit != null;
			if (flag3)
			{
				Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(newUnit, 1, false, 0, 0, true, -1);
				num2 = partyScreenLogic.GetIndexToInsertTroop(PartyScreenLogic.PartyRosterSide.Right, PartyScreenLogic.TroopType.Member, new TroopRosterElement(newUnit));
				if (updateScreen)
				{
					partyCommand.FillForRecruitTroop(PartyScreenLogic.PartyRosterSide.Right, PartyScreenLogic.TroopType.Member, newUnit, 1, num2);
					updateDelegate(partyCommand);
				}
				bool flag4 = num3 > 0;
				if (flag4)
				{
					MBBindingList<PartyCharacterVM> mbbindingList2 = (isPrisoner ? PartyVMExtension.ViewModelInstance.MainPartyPrisoners : PartyVMExtension.ViewModelInstance.MainPartyTroops);
					PartyCharacterVM partyCharacterVM2 = mbbindingList2.FirstOrDefault((PartyCharacterVM x) => x.Character == targetCharacterObject);
					int num4 = num;
					bool flag5 = partyCharacterVM2 == null;
					if (flag5)
					{
						partyCharacterVM2 = new PartyCharacterVM(partyScreenLogic, PartyVMExtension.ViewModelInstance, troopRoster, num, troopType, PartyScreenLogic.PartyRosterSide.Right, true);
					}
					else
					{
						num4 = mbbindingList2.IndexOf(partyCharacterVM2);
						mbbindingList2.Remove(partyCharacterVM2);
					}
					partyCharacterVM2.Troop = troopRosterElement;
					mbbindingList2.Insert(num4, partyCharacterVM2);
				}
			}
			PartyVMExtension.ViewModelInstance.RefreshValues();
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0005DE80 File Offset: 0x0005C080
		public static MobilePartyExtendedInfo GetPartyExtendedInfo()
		{
			Hero mainHero = Hero.MainHero;
			bool flag = ((mainHero != null) ? mainHero.PartyBelongedTo : null) == null;
			MobilePartyExtendedInfo mobilePartyExtendedInfo;
			if (flag)
			{
				mobilePartyExtendedInfo = null;
			}
			else
			{
				mobilePartyExtendedInfo = ExtendedInfoManager.Instance.GetPartyInfoFor(Hero.MainHero.PartyBelongedTo.StringId);
			}
			return mobilePartyExtendedInfo;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0005DEC8 File Offset: 0x0005C0C8
		public static List<string> GetTroopAttributeIds(CharacterObject character)
		{
			bool flag = character == null;
			List<string> list;
			if (flag)
			{
				list = new List<string>();
			}
			else
			{
				MobilePartyExtendedInfo partyExtendedInfo = CareerButtonHelper.GetPartyExtendedInfo();
				bool flag2 = partyExtendedInfo == null;
				if (flag2)
				{
					list = new List<string>();
				}
				else
				{
					List<string> list2;
					bool flag3 = partyExtendedInfo.TroopAttributes.TryGetValue(character.StringId, out list2);
					if (flag3)
					{
						list = list2.ToList<string>();
					}
					else
					{
						list = new List<string>();
					}
				}
			}
			return list;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0005DF2C File Offset: 0x0005C12C
		public static List<T> GetCurrentActiveItems<T>(CharacterObject character, IEnumerable<T> allItems, Func<T, string> idSelector) where T : class
		{
			bool flag = character == null;
			List<T> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				List<string> troopAttributeIds = CareerButtonHelper.GetTroopAttributeIds(character);
				bool flag2 = !troopAttributeIds.Any<string>();
				if (flag2)
				{
					list = null;
				}
				else
				{
					List<T> list2 = new List<T>();
					foreach (T t in allItems)
					{
						bool flag3 = troopAttributeIds.Contains(idSelector(t));
						if (flag3)
						{
							list2.Add(t);
						}
					}
					list = (list2.Any<T>() ? list2 : null);
				}
			}
			return list;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0005DFD4 File Offset: 0x0005C1D4
		public static void RemoveTroopAttributes(CharacterObject character, IEnumerable<string> attributeIds)
		{
			bool flag = character == null;
			if (!flag)
			{
				MobilePartyExtendedInfo partyExtendedInfo = CareerButtonHelper.GetPartyExtendedInfo();
				bool flag2 = partyExtendedInfo == null;
				if (!flag2)
				{
					foreach (string text in attributeIds)
					{
						partyExtendedInfo.RemoveTroopAttribute(character.StringId, text);
					}
				}
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0005E044 File Offset: 0x0005C244
		public static void RemoveAllCurrentItems<T>(CharacterObject character, List<T> currentItems, Func<T, string> idSelector) where T : class
		{
			bool flag = currentItems == null || !currentItems.Any<T>();
			if (!flag)
			{
				IEnumerable<string> enumerable = currentItems.Select(idSelector);
				CareerButtonHelper.RemoveTroopAttributes(character, enumerable);
			}
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0005E078 File Offset: 0x0005C278
		public static void AddTroopAttribute(CharacterObject character, string attributeId)
		{
			bool flag = character == null || string.IsNullOrEmpty(attributeId);
			if (!flag)
			{
				MobilePartyExtendedInfo partyExtendedInfo = CareerButtonHelper.GetPartyExtendedInfo();
				if (partyExtendedInfo != null)
				{
					partyExtendedInfo.AddTroopAttribute(character, attributeId);
				}
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0005E0AC File Offset: 0x0005C2AC
		public static void RefreshPartyAttributesUI()
		{
			ExtendedInfoManager.Instance.ValidatePartyInfos(MobileParty.MainParty);
			bool flag = PartyVMExtension.ViewModelInstance != null;
			if (flag)
			{
				PartyVMExtension.ViewModelInstance.RefreshValues();
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0005E0E4 File Offset: 0x0005C2E4
		public static bool IsRemoveSelected(List<InquiryElement> elements)
		{
			return elements.Any((InquiryElement e) => e.Identifier as string == "remove");
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0005E11C File Offset: 0x0005C31C
		public static InquiryElement CreateRemoveOption(string currentItemNames, string hintTextId = "tor_career_button_remove_hint", string hintTextDefault = "Remove all applied effects without compensation.")
		{
			string text = TORTextHelper.GetText(hintTextId, hintTextDefault, false);
			string text2 = TORTextHelper.GetText("tor_career_button_remove_option", "Remove", false) + " (" + currentItemNames + ")";
			return new InquiryElement("remove", text2, null, true, text);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0005E168 File Offset: 0x0005C368
		public static TextObject BuildCurrentItemsDisplayText<T>(List<T> currentItems, Func<T, string> nameSelector, Func<T, string> descriptionSelector = null) where T : class
		{
			bool flag = currentItems == null || !currentItems.Any<T>();
			TextObject textObject;
			if (flag)
			{
				textObject = null;
			}
			else
			{
				TextObject textObject2 = TextObject.GetEmpty();
				foreach (T t in currentItems)
				{
					string text = textObject2.ToString();
					bool flag2 = descriptionSelector != null;
					if (flag2)
					{
						text = text + nameSelector(t) + ": " + descriptionSelector(t);
					}
					else
					{
						text += nameSelector(t);
					}
					text += "\n";
					textObject2 = new TextObject(text, null);
				}
				textObject = textObject2;
			}
			return textObject;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0005E238 File Offset: 0x0005C438
		public static List<T> GetSelectedItems<T>(List<InquiryElement> elements) where T : class
		{
			List<T> list = new List<T>();
			foreach (InquiryElement inquiryElement in elements)
			{
				bool flag = inquiryElement.Identifier as string == "remove";
				if (!flag)
				{
					T t = inquiryElement.Identifier as T;
					bool flag2 = t != null;
					if (flag2)
					{
						list.Add(t);
					}
				}
			}
			return list;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0005E2D8 File Offset: 0x0005C4D8
		public static bool ProcessSelection<T>(CharacterObject character, List<InquiryElement> elements, List<T> currentItems, Func<T, string> idSelector, Action<T> onBeforeAdd = null, Action<List<T>> onRemove = null) where T : class
		{
			bool flag = CareerButtonHelper.IsRemoveSelected(elements);
			bool flag3;
			if (flag)
			{
				bool flag2 = currentItems != null && currentItems.Any<T>();
				if (flag2)
				{
					if (onRemove != null)
					{
						onRemove(currentItems);
					}
					CareerButtonHelper.RemoveAllCurrentItems<T>(character, currentItems, idSelector);
				}
				CareerButtonHelper.RefreshPartyAttributesUI();
				flag3 = false;
			}
			else
			{
				List<T> selectedItems = CareerButtonHelper.GetSelectedItems<T>(elements);
				bool flag4 = currentItems != null && currentItems.Any<T>();
				if (flag4)
				{
					CareerButtonHelper.RemoveAllCurrentItems<T>(character, currentItems, idSelector);
				}
				foreach (T t in selectedItems)
				{
					if (onBeforeAdd != null)
					{
						onBeforeAdd(t);
					}
					CareerButtonHelper.AddTroopAttribute(character, idSelector(t));
				}
				CareerButtonHelper.RefreshPartyAttributesUI();
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x0400079B RID: 1947
		public const string REMOVE_IDENTIFIER = "remove";
	}
}
