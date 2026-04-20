using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x020000FD RID: 253
	[HarmonyPatch]
	public class CustomResourcePatches
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x00033790 File Offset: 0x00031990
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PartyCharacterVM), "InitializeUpgrades")]
		public static bool AdditionalUpgradeLogic(PartyCharacterVM __instance, PartyScreenLogic ____partyScreenLogic)
		{
			bool isUpgradableTroop = __instance.IsUpgradableTroop;
			if (isUpgradableTroop)
			{
				for (int i = 0; i < __instance.Character.UpgradeTargets.Length; i++)
				{
					CharacterObject character = __instance.Character;
					CharacterObject characterObject = character.UpgradeTargets[i];
					int upgradeGoldCost = character.GetUpgradeGoldCost(PartyBase.MainParty, i);
					int upgradeXpCost = character.GetUpgradeXpCost(PartyBase.MainParty, i);
					Tuple<CustomResource, int> customResourceRequiredForUpgrade = characterObject.GetCustomResourceRequiredForUpgrade(true);
					bool flag = characterObject.UpgradeRequiresItemFromCategory != null;
					bool flag2 = customResourceRequiredForUpgrade != null;
					PerkObject perkObject;
					bool flag3 = Campaign.Current.Models.PartyTroopUpgradeModel.DoesPartyHaveRequiredPerksForUpgrade(PartyBase.MainParty, character, characterObject, out perkObject);
					bool flag4 = !flag || __instance.GetNumOfCategoryItemPartyHas(____partyScreenLogic.RightOwnerParty.ItemRoster, characterObject.UpgradeRequiresItemFromCategory) > 0;
					bool flag5 = Hero.MainHero.Gold + ____partyScreenLogic.CurrentData.PartyGoldChangeAmount >= upgradeGoldCost;
					int num = (flag2 ? CustomResourceManager.GetPendingFor(customResourceRequiredForUpgrade.Item1.StringId) : 0);
					bool flag6 = !flag2 || Hero.MainHero.GetCustomResourceValue(customResourceRequiredForUpgrade.Item1.StringId) - (float)num >= (float)customResourceRequiredForUpgrade.Item2;
					bool flag7 = __instance.Troop.Xp >= upgradeXpCost;
					bool flag8 = !____partyScreenLogic.IsTroopUpgradesDisabled && characterObject.Level > character.Level && flag3 && flag4 && flag5 && flag6 && flag7;
					int num2 = ((upgradeGoldCost != 0) ? ((Hero.MainHero.Gold + ____partyScreenLogic.CurrentData.PartyGoldChangeAmount) / upgradeGoldCost) : __instance.Troop.Number);
					int num3 = (flag ? __instance.GetNumOfCategoryItemPartyHas(____partyScreenLogic.RightOwnerParty.ItemRoster, characterObject.UpgradeRequiresItemFromCategory) : __instance.Troop.Number);
					int num4 = __instance.Troop.Xp / upgradeXpCost;
					int num5 = (flag2 ? (((int)Hero.MainHero.GetCustomResourceValue(customResourceRequiredForUpgrade.Item1.StringId) - num) / customResourceRequiredForUpgrade.Item2) : __instance.Troop.Number);
					int num6 = MathF.Min(MathF.Min(num2, num3), MathF.Min(num4, num5));
					num6 = (flag8 ? num6 : 0);
					bool flag9 = !Campaign.Current.Models.PartyTroopUpgradeModel.CanPartyUpgradeTroopToTarget(PartyBase.MainParty, character, characterObject);
					string upgradeHint = CustomResourcePatches.GetUpgradeHint(i, flag ? __instance.GetNumOfCategoryItemPartyHas(____partyScreenLogic.RightOwnerParty.ItemRoster, characterObject.UpgradeRequiresItemFromCategory) : 0, num6, upgradeGoldCost, flag3, perkObject, character, __instance.Troop, ____partyScreenLogic.CurrentData.PartyGoldChangeAmount, ____partyScreenLogic.IsTroopUpgradesDisabled);
					__instance.Upgrades[i].Refresh(num6, flag8, flag9, flag4, flag3, upgradeHint, character.GetTraitLevel(DefaultTraits.NavalSoldier) != 0);
					bool flag10 = i == 0;
					if (flag10)
					{
						__instance.UpgradeCostText = upgradeGoldCost.ToString();
						__instance.HasEnoughGold = flag5;
						__instance.NumOfReadyToUpgradeTroops = num4;
						__instance.MaxXP = __instance.Character.GetUpgradeXpCost(PartyBase.MainParty, i);
						__instance.CurrentXP = ((__instance.Troop.Xp >= __instance.Troop.Number * __instance.MaxXP) ? __instance.MaxXP : (__instance.Troop.Xp % __instance.MaxXP));
					}
				}
				__instance.AnyUpgradeHasRequirement = __instance.Upgrades.Any((UpgradeTargetVM x) => x.Requirements.HasItemRequirement || x.Requirements.HasPerkRequirement);
			}
			int num7 = 0;
			foreach (UpgradeTargetVM upgradeTargetVM in __instance.Upgrades)
			{
				bool flag11 = upgradeTargetVM.AvailableUpgrades > num7;
				if (flag11)
				{
					num7 = upgradeTargetVM.AvailableUpgrades;
				}
			}
			__instance.NumOfUpgradeableTroops = num7;
			__instance.IsTroopUpgradable = __instance.NumOfUpgradeableTroops > 0 && !____partyScreenLogic.IsTroopUpgradesDisabled;
			GameTexts.SetVariable("LEFT", __instance.NumOfReadyToUpgradeTroops);
			GameTexts.SetVariable("RIGHT", __instance.Troop.Number);
			__instance.StrNumOfUpgradableTroop = GameTexts.FindText("str_LEFT_over_RIGHT", null).ToString();
			__instance.OnPropertyChanged("AmountOfUpgrades");
			return false;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00033C1C File Offset: 0x00031E1C
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PartyVM), "TransferAllCharacters")]
		private static void TransferAllCharactersPrefix(PartyVM __instance, PartyScreenLogic.PartyRosterSide rosterSide, PartyScreenLogic.TroopType type, out Dictionary<CharacterObject, int> __state)
		{
			PartyScreenLogic partyScreenLogic = __instance.PartyScreenLogic;
			TroopRoster troopRoster = ((type == PartyScreenLogic.TroopType.Prisoner) ? partyScreenLogic.PrisonerRosters[(int)rosterSide] : partyScreenLogic.MemberRosters[(int)rosterSide]);
			__state = troopRoster.GetTroopRoster().ToDictionary((TroopRosterElement element) => element.Character, (TroopRosterElement element) => element.Number);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00033C94 File Offset: 0x00031E94
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PartyVM), "TransferAllCharacters")]
		private static void TransferAllCharactersPostfix(PartyVM __instance, PartyScreenLogic.PartyRosterSide rosterSide, PartyScreenLogic.TroopType type, Dictionary<CharacterObject, int> __state)
		{
			bool flag = __state == null || __state.Count == 0;
			if (!flag)
			{
				PartyScreenLogic partyScreenLogic = __instance.PartyScreenLogic;
				TroopRoster troopRoster = ((type == PartyScreenLogic.TroopType.Prisoner) ? partyScreenLogic.PrisonerRosters[(int)rosterSide] : partyScreenLogic.MemberRosters[(int)rosterSide]);
				bool flag2 = type == PartyScreenLogic.TroopType.Prisoner;
				Dictionary<CharacterObject, int> dictionary = troopRoster.GetTroopRoster().ToDictionary((TroopRosterElement element) => element.Character, (TroopRosterElement element) => element.Number);
				foreach (KeyValuePair<CharacterObject, int> keyValuePair in __state)
				{
					int num;
					dictionary.TryGetValue(keyValuePair.Key, out num);
					int num2 = keyValuePair.Value - num;
					bool flag3 = num2 <= 0;
					if (!flag3)
					{
						CustomResourceManager.OnTroopTransferred(__instance, rosterSide, keyValuePair.Key, num2, flag2);
					}
				}
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00033DAC File Offset: 0x00031FAC
		[HarmonyPostfix]
		[HarmonyPatch(typeof(PartyVM), "OnTransferTroop")]
		public static void OnTransferTroopPostFix(PartyVM __instance, PartyCharacterVM troop, int newIndex, int transferAmount, PartyScreenLogic.PartyRosterSide fromSide)
		{
			CustomResourceManager.OnTroopTransferred(__instance, fromSide, troop.Character, transferAmount, troop.IsPrisoner);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00033DC8 File Offset: 0x00031FC8
		public static string GetUpgradeHint(int index, int numOfItems, int availableUpgrades, int upgradeCoinCost, bool hasRequiredPerk, PerkObject requiredPerk, CharacterObject character, TroopRosterElement troop, int partyGoldChangeAmount, bool areUpgradesDisabled)
		{
			string text;
			if (areUpgradesDisabled)
			{
				text = TORTextHelper.GetText("tor_upgrades_disabled", "Troop upgrades are currently disabled.", false);
			}
			else
			{
				string text2 = null;
				CharacterObject characterObject = character.UpgradeTargets[index];
				int level = characterObject.Level;
				bool flag = (character.Culture.IsBandit ? (level >= character.Level) : (level > character.Level));
				if (flag)
				{
					int upgradeXpCost = character.GetUpgradeXpCost(PartyBase.MainParty, index);
					GameTexts.SetVariable("newline", "\n");
					TextObject textObject = TORTextHelper.GetTextObject("tor_upgrade_to", "Upgrade to {UPGRADE_NAME}", false);
					textObject.SetTextVariable("UPGRADE_NAME", characterObject.Name);
					text2 = textObject.ToString();
					bool flag2 = troop.Xp < upgradeXpCost;
					if (flag2)
					{
						TextObject textObject2 = TORTextHelper.GetTextObject("tor_required_xp", "Required: {NEEDED_EXP_AMOUNT}xp (You have {CURRENT_EXP_AMOUNT})", false);
						textObject2.SetTextVariable("NEEDED_EXP_AMOUNT", upgradeXpCost);
						textObject2.SetTextVariable("CURRENT_EXP_AMOUNT", troop.Xp);
						GameTexts.SetVariable("STR1", text2);
						GameTexts.SetVariable("STR2", textObject2);
						text2 = GameTexts.FindText("str_string_newline_string", null).ToString();
					}
					bool flag3 = characterObject.UpgradeRequiresItemFromCategory != null;
					if (flag3)
					{
						TextObject textObject3 = ((numOfItems > 0) ? TORTextHelper.GetTextObject("tor_required_item", "Required: {UPGRADE_ITEM}", false) : TORTextHelper.GetTextObject("tor_required_item_none", "Required: {UPGRADE_ITEM} (You have none)", false));
						textObject3.SetTextVariable("UPGRADE_ITEM", characterObject.UpgradeRequiresItemFromCategory.GetName().ToString());
						GameTexts.SetVariable("STR1", text2);
						GameTexts.SetVariable("STR2", textObject3.ToString());
						text2 = GameTexts.FindText("str_string_newline_string", null).ToString();
					}
					Tuple<CustomResource, int> customResourceRequiredForUpgrade = characterObject.GetCustomResourceRequiredForUpgrade(true);
					bool flag4 = customResourceRequiredForUpgrade != null;
					if (flag4)
					{
						TextObject textObject4 = TORTextHelper.GetTextObject("partyscreen_resource_text", "Required: {NEEDED_AMOUNT} {RESOURCE_ICON}", false);
						textObject4.SetTextVariable("NEEDED_AMOUNT", customResourceRequiredForUpgrade.Item2);
						textObject4.SetTextVariable("RESOURCE_ICON", customResourceRequiredForUpgrade.Item1.GetCustomResourceIconAsText(false));
						GameTexts.SetVariable("STR1", text2);
						GameTexts.SetVariable("STR2", textObject4);
						text2 = GameTexts.FindText("str_string_newline_string", null).ToString();
					}
					TextObject textObject5 = ((Hero.MainHero.Gold + partyGoldChangeAmount < upgradeCoinCost) ? TORTextHelper.GetTextObject("tor_cost_not_enough", "Cost: {UPGRADE_COST} (You don't have)", false) : TORTextHelper.GetTextObject("tor_cost", "Cost: {UPGRADE_COST}", false));
					textObject5.SetTextVariable("UPGRADE_COST", upgradeCoinCost);
					GameTexts.SetVariable("STR1", textObject5);
					GameTexts.SetVariable("STR2", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
					string text3 = GameTexts.FindText("str_STR1_STR2", null).ToString();
					GameTexts.SetVariable("STR1", text2);
					GameTexts.SetVariable("STR2", text3);
					text2 = GameTexts.FindText("str_string_newline_string", null).ToString();
					bool flag5 = !hasRequiredPerk;
					if (flag5)
					{
						GameTexts.SetVariable("STR1", text2);
						TextObject textObject6 = TORTextHelper.GetTextObject("tor_perk_required", "You need to have {PERK_NAME} perk to upgrade a bandit troop to a normal troop.", false);
						textObject6.SetTextVariable("PERK_NAME", requiredPerk.Name);
						GameTexts.SetVariable("STR2", textObject6);
						text2 = GameTexts.FindText("str_string_newline_string", null).ToString();
					}
				}
				text = text2;
			}
			return text;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000340FC File Offset: 0x000322FC
		[HarmonyPrefix]
		[HarmonyPatch(typeof(PartyScreenLogic), "AddCommand")]
		public static bool ClampUpgradeInAdd_Prefix(ref PartyScreenLogic.PartyCommand command)
		{
			bool flag = command.Code != PartyScreenLogic.PartyCommandCode.UpgradeTroop;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				CharacterObject character = command.Character;
				CharacterObject characterObject = character.UpgradeTargets[command.UpgradeTarget];
				CustomResource customResource;
				int num;
				bool flag3 = !CustomResourcePatches.TryGetUpgradeRequirement(characterObject, out customResource, out num);
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					int totalNumber = CustomResourcePatches.GetTotalNumber(command);
					int num2 = CustomResourceManager.ClampMassUpgradeAndConsume(customResource.StringId, num, totalNumber);
					bool flag4 = num2 < totalNumber;
					if (flag4)
					{
						MBInformationManager.AddQuickInformation(new TextObject(string.Format("You only have enough {0} for {1} upgrade(s).", customResource.Name, num2), null), 0, null, null, "");
					}
					CustomResourcePatches.SetTotalNumber(ref command, num2);
					flag2 = num2 > 0;
				}
			}
			return flag2;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000341B8 File Offset: 0x000323B8
		private static bool TryGetUpgradeRequirement(CharacterObject target, out CustomResource resource, out int perUnit)
		{
			Tuple<CustomResource, int> customResourceRequiredForUpgrade = target.GetCustomResourceRequiredForUpgrade(true);
			bool flag = customResourceRequiredForUpgrade == null;
			bool flag2;
			if (flag)
			{
				resource = null;
				perUnit = 0;
				flag2 = false;
			}
			else
			{
				resource = customResourceRequiredForUpgrade.Item1;
				perUnit = customResourceRequiredForUpgrade.Item2;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000341F8 File Offset: 0x000323F8
		private static int GetTotalNumber(PartyScreenLogic.PartyCommand command)
		{
			Type typeFromHandle = typeof(PartyScreenLogic.PartyCommand);
			FieldInfo fieldInfo = typeFromHandle.GetField("TotalNumber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? typeFromHandle.GetField("<TotalNumber>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag = fieldInfo != null;
			int num;
			if (flag)
			{
				num = (int)fieldInfo.GetValue(command);
			}
			else
			{
				PropertyInfo property = typeFromHandle.GetProperty("TotalNumber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				bool flag2 = property != null;
				if (flag2)
				{
					num = (int)property.GetValue(command);
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00034280 File Offset: 0x00032480
		private static void SetTotalNumber(ref PartyScreenLogic.PartyCommand command, int value)
		{
			Type typeFromHandle = typeof(PartyScreenLogic.PartyCommand);
			object obj = command;
			FieldInfo fieldInfo = typeFromHandle.GetField("TotalNumber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? typeFromHandle.GetField("<TotalNumber>k__BackingField", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			bool flag = fieldInfo != null;
			if (flag)
			{
				fieldInfo.SetValue(obj, value);
				command = (PartyScreenLogic.PartyCommand)obj;
			}
			else
			{
				PropertyInfo property = typeFromHandle.GetProperty("TotalNumber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				bool flag2 = property != null && property.CanWrite;
				if (flag2)
				{
					property.SetValue(obj, value);
					command = (PartyScreenLogic.PartyCommand)obj;
				}
			}
		}
	}
}
