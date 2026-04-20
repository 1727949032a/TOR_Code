using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000108 RID: 264
	[HarmonyPatch(typeof(SPInventoryVM))]
	internal static class FastTradeInventoryPatch
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x00035618 File Offset: 0x00033818
		[HarmonyPrefix]
		[HarmonyPatch("ExecuteSellAllItems")]
		private static bool ExecuteSellAllItemsPrefix(SPInventoryVM __instance, InventoryLogic ____inventoryLogic, CharacterObject ____currentCharacter)
		{
			bool isEntireStackModifierActive = __instance.IsEntireStackModifierActive;
			bool flag;
			if (isEntireStackModifierActive)
			{
				flag = true;
			}
			else
			{
				bool isTrading = __instance.IsTrading;
				if (isTrading)
				{
					bool flag2 = FastTradeInventoryPatch.TryQueueTradeSellAllUntilStuck(__instance, ____inventoryLogic, ____currentCharacter);
					flag = !flag2;
				}
				else
				{
					bool flag3 = !____inventoryLogic.IsDiscardDonating || !PerkHelper.PlayerHasAnyItemDonationPerk();
					if (flag3)
					{
						flag = true;
					}
					else
					{
						bool flag4 = FastTradeInventoryPatch.TryQueueDonationDiscardAllStopAtXpCap(__instance, ____inventoryLogic, ____currentCharacter);
						flag = !flag4;
					}
				}
			}
			return flag;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00035684 File Offset: 0x00033884
		[HarmonyPrefix]
		[HarmonyPatch("ExecuteBuyAllItems")]
		private static bool ExecuteBuyAllItemsPrefix(SPInventoryVM __instance, InventoryLogic ____inventoryLogic, CharacterObject ____currentCharacter)
		{
			bool isEntireStackModifierActive = __instance.IsEntireStackModifierActive;
			bool flag;
			if (isEntireStackModifierActive)
			{
				flag = true;
			}
			else
			{
				bool flag2 = !__instance.IsTrading;
				if (flag2)
				{
					flag = true;
				}
				else
				{
					bool flag3 = FastTradeInventoryPatch.TryQueueTradeBuyAllUntilStuck(__instance, ____inventoryLogic, ____currentCharacter);
					flag = !flag3;
				}
			}
			return flag;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000356C4 File Offset: 0x000338C4
		private static bool TryQueueTradeSellAllUntilStuck(SPInventoryVM inventoryVm, InventoryLogic inventoryLogic, CharacterObject currentCharacter)
		{
			inventoryVm.IsRefreshed = false;
			bool flag = false;
			bool flag4;
			do
			{
				int leftInventoryOwnerGold = FastTradeInventoryPatch.GetLeftInventoryOwnerGold(inventoryVm);
				bool flag2 = leftInventoryOwnerGold <= 0;
				if (flag2)
				{
					break;
				}
				int totalAmount = inventoryLogic.TotalAmount;
				List<TransferCommand> list = FastTradeInventoryPatch.BuildTradeSellCommandsInUiOrder(inventoryVm, currentCharacter, leftInventoryOwnerGold);
				bool flag3 = list.Count == 0;
				if (flag3)
				{
					break;
				}
				inventoryLogic.AddTransferCommands(list);
				flag = true;
				flag4 = inventoryLogic.TotalAmount == totalAmount;
			}
			while (!flag4);
			bool flag5 = !flag;
			bool flag6;
			if (flag5)
			{
				inventoryVm.IsRefreshed = true;
				flag6 = false;
			}
			else
			{
				FastTradeInventoryPatch.RefreshInformationValuesMethod.Invoke(inventoryVm, null);
				inventoryVm.ExecuteRemoveZeroCounts();
				inventoryVm.IsRefreshed = true;
				flag6 = true;
			}
			return flag6;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00035778 File Offset: 0x00033978
		private static bool TryQueueTradeBuyAllUntilStuck(SPInventoryVM inventoryVm, InventoryLogic ____inventorylogic, CharacterObject currentCharacter)
		{
			inventoryVm.IsRefreshed = false;
			bool flag = false;
			bool flag4;
			do
			{
				long num = (long)Hero.MainHero.Gold - (long)____inventorylogic.TotalAmount;
				bool flag2 = num <= 0L;
				if (flag2)
				{
					break;
				}
				int totalAmount = ____inventorylogic.TotalAmount;
				List<TransferCommand> list = FastTradeInventoryPatch.BuildTradeBuyCommandsInUiOrder(inventoryVm, currentCharacter, num);
				bool flag3 = list.Count == 0;
				if (flag3)
				{
					break;
				}
				____inventorylogic.AddTransferCommands(list);
				flag = true;
				flag4 = ____inventorylogic.TotalAmount == totalAmount;
			}
			while (!flag4);
			bool flag5 = !flag;
			bool flag6;
			if (flag5)
			{
				inventoryVm.IsRefreshed = true;
				flag6 = false;
			}
			else
			{
				FastTradeInventoryPatch.RefreshInformationValuesMethod.Invoke(inventoryVm, null);
				inventoryVm.ExecuteRemoveZeroCounts();
				inventoryVm.IsRefreshed = true;
				flag6 = true;
			}
			return flag6;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00035838 File Offset: 0x00033A38
		private static int GetLeftInventoryOwnerGold(SPInventoryVM inventoryVm)
		{
			return (int)FastTradeInventoryPatch.LeftInventoryOwnerGoldGetter.Invoke(inventoryVm, null);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0003585C File Offset: 0x00033A5C
		private static List<TransferCommand> BuildTradeSellCommandsInUiOrder(SPInventoryVM inventoryVm, CharacterObject currentCharacter, int remainingBuyerGold)
		{
			List<TransferCommand> list = new List<TransferCommand>();
			InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.PlayerInventory;
			InventoryLogic.InventorySide inventorySide2 = InventoryLogic.InventorySide.OtherInventory;
			long num = (long)remainingBuyerGold;
			MBBindingList<SPItemVM> rightItemListVM = inventoryVm.RightItemListVM;
			for (int i = 0; i < rightItemListVM.Count; i++)
			{
				SPItemVM spitemVM = rightItemListVM[i];
				bool flag = spitemVM == null || spitemVM.IsFiltered || spitemVM.IsLocked || !spitemVM.IsTransferable;
				if (!flag)
				{
					ItemRosterElement itemRosterElement = spitemVM.ItemRosterElement;
					int amount = itemRosterElement.Amount;
					bool flag2 = amount <= 0;
					if (!flag2)
					{
						int itemCost = spitemVM.ItemCost;
						bool flag3 = itemCost <= 0;
						if (flag3)
						{
							list.Add(TransferCommand.Transfer(amount, inventorySide, inventorySide2, itemRosterElement, EquipmentIndex.None, EquipmentIndex.None, currentCharacter));
						}
						else
						{
							bool flag4 = num <= 0L;
							if (!flag4)
							{
								int num2 = (int)Math.Min((long)amount, num / (long)itemCost);
								bool flag5 = num2 <= 0;
								if (!flag5)
								{
									list.Add(TransferCommand.Transfer(num2, inventorySide, inventorySide2, itemRosterElement, EquipmentIndex.None, EquipmentIndex.None, currentCharacter));
									num -= (long)itemCost * (long)num2;
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0003598C File Offset: 0x00033B8C
		private static List<TransferCommand> BuildTradeBuyCommandsInUiOrder(SPInventoryVM inventoryVm, CharacterObject currentCharacter, long remainingPlayerGold)
		{
			List<TransferCommand> list = new List<TransferCommand>();
			InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.OtherInventory;
			InventoryLogic.InventorySide inventorySide2 = InventoryLogic.InventorySide.PlayerInventory;
			long num = remainingPlayerGold;
			MBBindingList<SPItemVM> leftItemListVM = inventoryVm.LeftItemListVM;
			for (int i = 0; i < leftItemListVM.Count; i++)
			{
				SPItemVM spitemVM = leftItemListVM[i];
				bool flag = spitemVM == null || spitemVM.IsFiltered || spitemVM.IsLocked || !spitemVM.IsTransferable;
				if (!flag)
				{
					ItemRosterElement itemRosterElement = spitemVM.ItemRosterElement;
					int amount = itemRosterElement.Amount;
					bool flag2 = amount <= 0;
					if (!flag2)
					{
						int itemCost = spitemVM.ItemCost;
						bool flag3 = itemCost <= 0;
						if (flag3)
						{
							list.Add(TransferCommand.Transfer(amount, inventorySide, inventorySide2, itemRosterElement, EquipmentIndex.None, EquipmentIndex.None, currentCharacter));
						}
						else
						{
							bool flag4 = num <= 0L;
							if (!flag4)
							{
								int num2 = (int)Math.Min((long)amount, num / (long)itemCost);
								bool flag5 = num2 <= 0;
								if (!flag5)
								{
									list.Add(TransferCommand.Transfer(num2, inventorySide, inventorySide2, itemRosterElement, EquipmentIndex.None, EquipmentIndex.None, currentCharacter));
									num -= (long)itemCost * (long)num2;
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00035ABC File Offset: 0x00033CBC
		private static bool TryQueueDonationDiscardAllStopAtXpCap(SPInventoryVM inventoryVm, InventoryLogic inventoryLogic, CharacterObject currentCharacter)
		{
			int maximumXpAmountPartyCanGet = MobilePartyHelper.GetMaximumXpAmountPartyCanGet(MobileParty.MainParty);
			float num = (float)maximumXpAmountPartyCanGet - inventoryLogic.XpGainFromDonations;
			bool flag = num <= 0f;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				ItemDiscardModel itemDiscardModel = Campaign.Current.Models.ItemDiscardModel;
				List<TransferCommand> list = FastTradeInventoryPatch.BuildDonationCommandsInUiOrderNoWaste(inventoryVm, currentCharacter, itemDiscardModel, ref num);
				bool flag3 = list.Count == 0;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					inventoryVm.IsRefreshed = false;
					inventoryLogic.AddTransferCommands(list);
					FastTradeInventoryPatch.RefreshInformationValuesMethod.Invoke(inventoryVm, null);
					inventoryVm.ExecuteRemoveZeroCounts();
					inventoryVm.IsRefreshed = true;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00035B5C File Offset: 0x00033D5C
		private static List<TransferCommand> BuildDonationCommandsInUiOrderNoWaste(SPInventoryVM inventoryVm, CharacterObject currentCharacter, ItemDiscardModel itemDiscardModel, ref float remainingXpCapacity)
		{
			List<TransferCommand> list = new List<TransferCommand>();
			InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.PlayerInventory;
			InventoryLogic.InventorySide inventorySide2 = InventoryLogic.InventorySide.OtherInventory;
			MBBindingList<SPItemVM> rightItemListVM = inventoryVm.RightItemListVM;
			int num = 0;
			while (num < rightItemListVM.Count && remainingXpCapacity > 0f)
			{
				SPItemVM spitemVM = rightItemListVM[num];
				bool flag = spitemVM == null || spitemVM.IsFiltered || spitemVM.IsLocked || !spitemVM.IsTransferable;
				if (!flag)
				{
					ItemRosterElement itemRosterElement = spitemVM.ItemRosterElement;
					int amount = itemRosterElement.Amount;
					bool flag2 = amount <= 0;
					if (!flag2)
					{
						ItemObject item = itemRosterElement.EquipmentElement.Item;
						bool flag3 = !itemDiscardModel.PlayerCanDonateItem(item);
						if (!flag3)
						{
							int xpBonusForDiscardingItem = itemDiscardModel.GetXpBonusForDiscardingItem(item, 1);
							bool flag4 = xpBonusForDiscardingItem <= 0;
							if (!flag4)
							{
								int num2 = (int)Math.Floor((double)(remainingXpCapacity / (float)xpBonusForDiscardingItem));
								int num3 = Math.Min(amount, num2);
								bool flag5 = num3 <= 0;
								if (!flag5)
								{
									list.Add(TransferCommand.Transfer(num3, inventorySide, inventorySide2, itemRosterElement, EquipmentIndex.None, EquipmentIndex.None, currentCharacter));
									remainingXpCapacity -= (float)(xpBonusForDiscardingItem * num3);
								}
							}
						}
					}
				}
				num++;
			}
			return list;
		}

		// Token: 0x040002BA RID: 698
		private static readonly MethodInfo RefreshInformationValuesMethod = AccessTools.Method(typeof(SPInventoryVM), "RefreshInformationValues", null, null);

		// Token: 0x040002BB RID: 699
		private static readonly MethodInfo LeftInventoryOwnerGoldGetter = AccessTools.PropertyGetter(typeof(SPInventoryVM), "LeftInventoryOwnerGold");
	}
}
