using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using HarmonyLib;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions;
using TOR_Core.Items;
using TOR_Core.Utilities;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010A RID: 266
	[HarmonyPatch]
	public static class InventoryPatches
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x00035E14 File Offset: 0x00034014
		[HarmonyPostfix]
		[HarmonyPatch(typeof(GauntletInventoryScreen), "OnFrameTick")]
		public static void Postfix(SPInventoryVM ____dataSource)
		{
			bool flag = InputKey.Tilde.IsPressed();
			if (flag)
			{
				TORCommon.CopyEquipmentToClipBoard(____dataSource);
			}
			else
			{
				bool flag2 = InputKey.Comma.IsPressed() && Clipboard.ContainsText() && Game.Current.CheatMode;
				if (flag2)
				{
					string text = string.Empty;
					Thread thread = new Thread(delegate
					{
						text = Clipboard.GetText();
					});
					thread.SetApartmentState(ApartmentState.STA);
					thread.Start();
					thread.Join();
					string[] array = text.Split(new char[] { ',' });
					InventoryLogic inventoryLogic = InventoryPatches.InventoryLogicField.GetValue(____dataSource) as InventoryLogic;
					List<Tuple<string, int>> list = new List<Tuple<string, int>>();
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(new Tuple<string, int>(array[i], i));
					}
					InventoryPatches.EquipItemsFromClipboard(list, inventoryLogic, ____dataSource);
				}
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00035F08 File Offset: 0x00034108
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SPInventoryVM), MethodType.Constructor, new Type[]
		{
			typeof(InventoryLogic),
			typeof(bool),
			typeof(Func<WeaponComponentData, ItemObject.ItemUsageSetFlags>)
		})]
		public static void Postfix2(ref SPInventoryVM __instance, InventoryLogic ____inventoryLogic, Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> ____getItemUsageSetFlags)
		{
			Delegate @delegate = Delegate.CreateDelegate(typeof(Action<ItemVM, int>), __instance, "ResetComparedItems");
			Delegate delegate2 = Delegate.CreateDelegate(typeof(Func<EquipmentIndex, SPItemVM>), __instance, "GetItemFromIndex");
			bool flag = @delegate != null && delegate2 != null && ____inventoryLogic != null && ____getItemUsageSetFlags != null;
			if (flag)
			{
				bool flag2 = __instance.ItemMenu != null;
				if (flag2)
				{
					__instance.ItemMenu.OnFinalize();
				}
				__instance.ItemMenu = new TorItemMenuVM((Action<ItemVM, int>)@delegate, ____inventoryLogic, ____getItemUsageSetFlags, (Func<EquipmentIndex, SPItemVM>)delegate2);
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00035F94 File Offset: 0x00034194
		[HarmonyPrefix]
		[HarmonyPatch(typeof(SPInventoryVM), "UpdateFilteredStatusOfItem")]
		public static bool SearchByStringId(SPItemVM item, SPInventoryVM __instance, Dictionary<SPInventoryVM.Filters, List<int>> ____filters, SPInventoryVM.Filters ____activeFilterIndex)
		{
			bool flag = !____filters[____activeFilterIndex].Contains(item.TypeId);
			bool flag2 = false;
			bool flag3 = __instance.IsSearchAvailable && (item.InventorySide == InventoryLogic.InventorySide.OtherInventory || item.InventorySide == InventoryLogic.InventorySide.PlayerInventory);
			if (flag3)
			{
				string text = ((item.InventorySide == InventoryLogic.InventorySide.OtherInventory) ? __instance.LeftSearchText : __instance.RightSearchText);
				bool flag4 = text.Length > 1;
				if (flag4)
				{
					bool flag5 = (!string.IsNullOrEmpty(item.StringId) && item.StringId.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(item.ItemDescription) && item.ItemDescription.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
					flag2 = !flag5;
				}
			}
			item.IsFiltered = flag || flag2;
			return false;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00036064 File Offset: 0x00034264
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ItemMenuVM), "SetItem")]
		public static void PostFix3(ref ItemMenuVM __instance, SPItemVM item, ItemVM comparedItem, BasicCharacterObject character, int alternativeUsageIndex)
		{
			TorItemMenuVM torItemMenuVM = __instance as TorItemMenuVM;
			bool flag = torItemMenuVM != null;
			if (flag)
			{
				torItemMenuVM.SetItemExtra(item, comparedItem, character, alternativeUsageIndex);
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00036090 File Offset: 0x00034290
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SPInventoryVM), "RefreshCharacterCanUseItem")]
		public static void PostFix4(ref SPInventoryVM __instance)
		{
			CharacterObject characterObject = InventoryPatches.CurrentCharacterField.GetValue(__instance) as CharacterObject;
			for (int i = 0; i < __instance.RightItemListVM.Count; i++)
			{
				__instance.RightItemListVM[i].CanCharacterUseItem = ExtendedItemObjectManager.CanCharacterUseItem(__instance.RightItemListVM[i].ItemRosterElement.EquipmentElement.Item, characterObject);
			}
			for (int j = 0; j < __instance.LeftItemListVM.Count; j++)
			{
				__instance.LeftItemListVM[j].CanCharacterUseItem = ExtendedItemObjectManager.CanCharacterUseItem(__instance.LeftItemListVM[j].ItemRosterElement.EquipmentElement.Item, characterObject);
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00036164 File Offset: 0x00034364
		[HarmonyPostfix]
		[HarmonyPatch(typeof(SPInventoryVM), "IsItemEquipmentPossible")]
		public static void PostFix5(ref SPInventoryVM __instance, ref bool __result, SPItemVM itemVM)
		{
			CharacterObject characterObject = InventoryPatches.CurrentCharacterField.GetValue(__instance) as CharacterObject;
			bool flag = __result;
			if (flag)
			{
				__result = ExtendedItemObjectManager.CanCharacterUseItem(itemVM.ItemRosterElement.EquipmentElement.Item, characterObject);
				bool flag2 = !__result;
				if (flag2)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_inventory_race_restriction", "You are not the correct race to equip this item.", false);
					MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
				}
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x000361D4 File Offset: 0x000343D4
		private static Color GetColorForDamageType(DamageType type)
		{
			Color color;
			switch (type)
			{
			case DamageType.Physical:
				color = new Color
				{
					Red = 63f,
					Green = 63f,
					Blue = 63f,
					Alpha = 1f
				};
				break;
			case DamageType.Magical:
				color = new Color
				{
					Red = 255f,
					Green = 165f,
					Blue = 90f,
					Alpha = 1f
				};
				break;
			case DamageType.Fire:
				color = new Color
				{
					Red = 1f,
					Green = 165f,
					Blue = 255f,
					Alpha = 1f
				};
				break;
			default:
				color = Color.White;
				break;
			}
			return color;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000362C0 File Offset: 0x000344C0
		private static void EquipItemsFromClipboard(List<Tuple<string, int>> itemList, InventoryLogic logic, SPInventoryVM inventoryVM)
		{
			List<TransferCommand> list = new List<TransferCommand>();
			IReadOnlyList<ItemRosterElement> elementsInRoster = logic.GetElementsInRoster(InventoryLogic.InventorySide.PlayerInventory);
			IReadOnlyList<ItemRosterElement> elementsInRoster2 = logic.GetElementsInRoster(InventoryLogic.InventorySide.OtherInventory);
			foreach (Tuple<string, int> tuple in itemList)
			{
				bool flag = tuple.Item1.StartsWith("Item.");
				if (flag)
				{
					string text = tuple.Item1.Split(new char[] { '.' }).Last<string>();
					ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(text);
					bool flag2 = itemObject != null;
					if (flag2)
					{
						ItemRosterElement itemRosterElement = elementsInRoster.FirstOrDefault((ItemRosterElement x) => x.EquipmentElement.Item.StringId == itemObject.StringId);
						InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.PlayerInventory;
						bool isEmpty = itemRosterElement.IsEmpty;
						if (isEmpty)
						{
							itemRosterElement = elementsInRoster2.FirstOrDefault((ItemRosterElement x) => x.EquipmentElement.Item.StringId == itemObject.StringId);
							inventorySide = InventoryLogic.InventorySide.OtherInventory;
						}
						bool flag3 = !itemRosterElement.IsEmpty;
						if (flag3)
						{
							TransferCommand transferCommand = TransferCommand.Transfer(1, inventorySide, InventoryLogic.InventorySide.BattleEquipment, itemRosterElement, EquipmentIndex.None, InventoryPatches.GetItemTypeWithIndex(tuple.Item2), inventoryVM.CharacterList.SelectedItem.Hero.CharacterObject);
							list.Add(transferCommand);
						}
					}
				}
				else
				{
					SPItemVM itemFromIndex = InventoryPatches.GetItemFromIndex(InventoryPatches.GetItemTypeWithIndex(tuple.Item2), inventoryVM);
					bool flag4 = itemFromIndex != null && !itemFromIndex.ItemRosterElement.IsEmpty;
					if (flag4)
					{
						TransferCommand transferCommand2 = TransferCommand.Transfer(1, InventoryLogic.InventorySide.BattleEquipment, InventoryLogic.InventorySide.PlayerInventory, itemFromIndex.ItemRosterElement, InventoryPatches.GetItemTypeWithIndex(tuple.Item2), EquipmentIndex.None, inventoryVM.CharacterList.SelectedItem.Hero.CharacterObject);
						list.Add(transferCommand2);
					}
				}
			}
			bool flag5 = list.Count > 0;
			if (flag5)
			{
				logic.AddTransferCommands(list);
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000364B0 File Offset: 0x000346B0
		public static EquipmentIndex GetItemTypeWithIndex(int index)
		{
			EquipmentIndex equipmentIndex;
			switch (index)
			{
			case 0:
				equipmentIndex = EquipmentIndex.WeaponItemBeginSlot;
				break;
			case 1:
				equipmentIndex = EquipmentIndex.Weapon1;
				break;
			case 2:
				equipmentIndex = EquipmentIndex.Weapon2;
				break;
			case 3:
				equipmentIndex = EquipmentIndex.Weapon3;
				break;
			case 4:
				equipmentIndex = EquipmentIndex.NumAllWeaponSlots;
				break;
			case 5:
				equipmentIndex = EquipmentIndex.Body;
				break;
			case 6:
				equipmentIndex = EquipmentIndex.Cape;
				break;
			case 7:
				equipmentIndex = EquipmentIndex.Gloves;
				break;
			case 8:
				equipmentIndex = EquipmentIndex.Leg;
				break;
			case 9:
				equipmentIndex = EquipmentIndex.ArmorItemEndSlot;
				break;
			case 10:
				equipmentIndex = EquipmentIndex.HorseHarness;
				break;
			default:
				equipmentIndex = EquipmentIndex.None;
				break;
			}
			return equipmentIndex;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0003652C File Offset: 0x0003472C
		private static SPItemVM GetItemFromIndex(EquipmentIndex itemType, SPInventoryVM inventoryVM)
		{
			SPItemVM spitemVM;
			switch (itemType)
			{
			case EquipmentIndex.WeaponItemBeginSlot:
				spitemVM = inventoryVM.CharacterWeapon1Slot;
				break;
			case EquipmentIndex.Weapon1:
				spitemVM = inventoryVM.CharacterWeapon2Slot;
				break;
			case EquipmentIndex.Weapon2:
				spitemVM = inventoryVM.CharacterWeapon3Slot;
				break;
			case EquipmentIndex.Weapon3:
				spitemVM = inventoryVM.CharacterWeapon4Slot;
				break;
			case EquipmentIndex.ExtraWeaponSlot:
				spitemVM = inventoryVM.CharacterBannerSlot;
				break;
			case EquipmentIndex.NumAllWeaponSlots:
				spitemVM = inventoryVM.CharacterHelmSlot;
				break;
			case EquipmentIndex.Body:
				spitemVM = inventoryVM.CharacterTorsoSlot;
				break;
			case EquipmentIndex.Leg:
				spitemVM = inventoryVM.CharacterBootSlot;
				break;
			case EquipmentIndex.Gloves:
				spitemVM = inventoryVM.CharacterGloveSlot;
				break;
			case EquipmentIndex.Cape:
				spitemVM = inventoryVM.CharacterCloakSlot;
				break;
			case EquipmentIndex.ArmorItemEndSlot:
				spitemVM = inventoryVM.CharacterMountSlot;
				break;
			case EquipmentIndex.HorseHarness:
				spitemVM = inventoryVM.CharacterMountArmorSlot;
				break;
			default:
				spitemVM = null;
				break;
			}
			return spitemVM;
		}

		// Token: 0x040002BE RID: 702
		private static readonly FieldInfo CurrentCharacterField = AccessTools.Field(typeof(SPInventoryVM), "_currentCharacter");

		// Token: 0x040002BF RID: 703
		private static readonly FieldInfo InventoryLogicField = AccessTools.Field(typeof(SPInventoryVM), "_inventoryLogic");
	}
}
