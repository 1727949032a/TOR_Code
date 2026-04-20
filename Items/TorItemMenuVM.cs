using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Items
{
	// Token: 0x020000C2 RID: 194
	public class TorItemMenuVM : ItemMenuVM
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0002BE13 File Offset: 0x0002A013
		public BasicCharacterObject CurrentCharacter
		{
			get
			{
				return AccessTools.Field(typeof(ItemMenuVM), "_character").GetValue(this) as BasicCharacterObject;
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0002BE34 File Offset: 0x0002A034
		public TorItemMenuVM(Action<ItemVM, int> resetComparedItems, InventoryLogic inventoryLogic, Func<WeaponComponentData, ItemObject.ItemUsageSetFlags> getItemUsageSetFlags, Func<EquipmentIndex, SPItemVM> getEquipmentAtIndex)
			: base(resetComparedItems, inventoryLogic, getItemUsageSetFlags, getEquipmentAtIndex)
		{
			this._itemTraitList = new MBBindingList<TorItemTraitVM>();
			inventoryLogic.AfterTransfer += this.CheckItem;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0002BEDC File Offset: 0x0002A0DC
		private void CheckItem(InventoryLogic inventoryLogic, List<TransferCommandResult> results)
		{
			using (List<TransferCommandResult>.Enumerator enumerator = results.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TransferCommandResult result = enumerator.Current;
					bool flag = result.ResultSide != InventoryLogic.InventorySide.BattleEquipment;
					if (!flag)
					{
						ItemObject movedItem = result.EffectedItemRosterElement.EquipmentElement.Item;
						List<ItemObject> characterEquipment = result.TransferCharacter.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.NumAllWeaponSlots);
						bool flag2 = movedItem.IsShield();
						bool flag3 = (movedItem.ItemFlags & ItemFlags.HeldInOffHand) != (ItemFlags)0U && movedItem.StringId.IndexOf("staff", StringComparison.OrdinalIgnoreCase) >= 0;
						bool flag4 = flag2 || flag3;
						if (flag4)
						{
							bool flag5 = false;
							bool flag6 = false;
							IEnumerable<ItemObject> enumerable = characterEquipment;
							Func<ItemObject, bool> func;
							Func<ItemObject, bool> <>9__0;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = (ItemObject x) => x != null && x != movedItem);
							}
							foreach (ItemObject itemObject in enumerable.Where(func))
							{
								bool flag7 = itemObject.IsShield();
								if (flag7)
								{
									flag5 = true;
								}
								bool flag8 = (itemObject.ItemFlags & ItemFlags.HeldInOffHand) != (ItemFlags)0U && itemObject.StringId.IndexOf("staff", StringComparison.OrdinalIgnoreCase) >= 0;
								if (flag8)
								{
									flag6 = true;
								}
							}
							bool flag9 = (flag2 && flag6) || (flag3 && flag5);
							if (flag9)
							{
								TransferCommand transferCommand = TransferCommand.Transfer(1, InventoryLogic.InventorySide.BattleEquipment, InventoryLogic.InventorySide.PlayerInventory, result.EffectedItemRosterElement, result.EffectedEquipmentIndex, EquipmentIndex.None, result.TransferCharacter);
								inventoryLogic.AddTransferCommand(transferCommand);
								break;
							}
						}
						bool flag10 = !movedItem.IsAmmunitionItem();
						if (!flag10)
						{
							IEnumerable<ItemObject> enumerable2 = characterEquipment;
							Func<ItemObject, bool> func2;
							Func<ItemObject, bool> <>9__1;
							if ((func2 = <>9__1) == null)
							{
								func2 = (<>9__1 = (ItemObject x) => x.ToString() != result.EffectedItemRosterElement.EquipmentElement.Item.ToString());
							}
							foreach (ItemObject itemObject2 in enumerable2.Where(func2))
							{
								bool flag11 = !itemObject2.IsAmmunitionItem();
								if (!flag11)
								{
									bool flag12 = (movedItem.PrimaryWeapon.WeaponClass != WeaponClass.Musket && movedItem.PrimaryWeapon.WeaponClass != WeaponClass.Cartridge) || (movedItem.PrimaryWeapon.AmmoClass != WeaponClass.Undefined && movedItem.PrimaryWeapon.AmmoClass != WeaponClass.Cartridge);
									if (!flag12)
									{
										bool flag13 = false;
										bool flag14 = movedItem.IsDrakeGunCompatible() || movedItem.IsTrollhammerCompatible() || movedItem.IsBlunderbussCompatible() || movedItem.IsDwarfShotgunCompatible();
										bool flag15 = itemObject2.IsDrakeGunCompatible() || itemObject2.IsTrollhammerCompatible() || itemObject2.IsBlunderbussCompatible() || itemObject2.IsDwarfShotgunCompatible();
										bool flag16 = flag14 != flag15;
										if (flag16)
										{
											flag13 = true;
										}
										else
										{
											bool flag17 = flag14 && flag15;
											if (flag17)
											{
												bool flag18 = movedItem.IsDrakeGunCompatible();
												bool flag19 = movedItem.IsTrollhammerCompatible();
												bool flag20 = movedItem.IsBlunderbussCompatible();
												bool flag21 = movedItem.IsDwarfShotgunCompatible();
												bool flag22 = itemObject2.IsDrakeGunCompatible();
												bool flag23 = itemObject2.IsTrollhammerCompatible();
												bool flag24 = itemObject2.IsBlunderbussCompatible();
												bool flag25 = itemObject2.IsDwarfShotgunCompatible();
												bool flag26 = flag18 != flag22 || flag19 != flag23 || flag20 != flag24 || flag21 != flag25;
												if (flag26)
												{
													flag13 = true;
												}
											}
										}
										bool flag27 = !flag13;
										if (!flag27)
										{
											TransferCommand transferCommand2 = TransferCommand.Transfer(1, InventoryLogic.InventorySide.BattleEquipment, InventoryLogic.InventorySide.PlayerInventory, result.EffectedItemRosterElement, result.EffectedEquipmentIndex, EquipmentIndex.None, result.TransferCharacter);
											inventoryLogic.AddTransferCommand(transferCommand2);
											break;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0002C348 File Offset: 0x0002A548
		public void SetItemExtra(SPItemVM item, ItemVM comparedItem = null, BasicCharacterObject character = null, int alternativeUsageIndex = 0)
		{
			this.AddTooltipForGunpowderWeapons(item, comparedItem);
			this.AddTooltipForRaceLock(item, comparedItem);
			this.ItemTraitList.Clear();
			this.IsMagicItem = false;
			this._lastSetItem = item.ItemRosterElement.EquipmentElement.Item;
			ExtendedItemObjectProperties torSpecificDataReadOnly = this._lastSetItem.GetTorSpecificDataReadOnly();
			this.ItemDescription = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.Description : null) ?? "";
			this.HasDescription = !this.ItemDescription.IsEmpty<char>();
			item.UpdateCanBeSlaughtered();
			bool flag = this._lastSetItem != null && torSpecificDataReadOnly != null;
			if (flag)
			{
				bool flag2 = this._lastSetItem.IsMagicalItem();
				if (flag2)
				{
					this.IsMagicItem = true;
					bool flag3 = torSpecificDataReadOnly.ItemTraits.Count > 0;
					if (flag3)
					{
						foreach (string text in torSpecificDataReadOnly.ItemTraits)
						{
							this.ItemTraitList.Add(new TorItemTraitVM(text));
						}
					}
					else
					{
						bool hasWeaponComponent = this._lastSetItem.HasWeaponComponent;
						if (hasWeaponComponent)
						{
							this.ItemTraitList.Add(TorItemTraitVM.CreateDamageOnlyTraitVM());
						}
					}
				}
				bool hasWeaponComponent2 = this._lastSetItem.HasWeaponComponent;
				if (hasWeaponComponent2)
				{
					IEnumerable<ItemMenuTooltipPropertyVM> enumerable = base.TargetItemProperties.Where((ItemMenuTooltipPropertyVM x) => x.DefinitionLabel.Contains(this.damageText.ToString()));
					foreach (ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM in enumerable)
					{
						string text2 = itemMenuTooltipPropertyVM.ValueLabel.Split(new char[] { ' ' })[0];
						int num;
						bool flag4 = int.TryParse(itemMenuTooltipPropertyVM.ValueLabel.Split(new char[] { ' ' })[0], out num);
						bool flag5 = !flag4;
						if (flag5)
						{
							flag4 = int.TryParse(itemMenuTooltipPropertyVM.ValueLabel.Split(new char[] { ' ' })[1], out num);
						}
						bool flag6 = flag4;
						if (flag6)
						{
							itemMenuTooltipPropertyVM.ValueLabel = "";
							bool flag7 = torSpecificDataReadOnly != null && torSpecificDataReadOnly.DamageProportions.Count > 1;
							if (flag7)
							{
								ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM2 = itemMenuTooltipPropertyVM;
								itemMenuTooltipPropertyVM2.ValueLabel = itemMenuTooltipPropertyVM2.ValueLabel + num.ToString() + " (";
								for (int i = 0; i < torSpecificDataReadOnly.DamageProportions.Count; i++)
								{
									DamageProportionTuple damageProportionTuple = torSpecificDataReadOnly.DamageProportions[i];
									ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM3 = itemMenuTooltipPropertyVM;
									TooltipProperty tooltipProperty = itemMenuTooltipPropertyVM3;
									string[] array = new string[5];
									array[0] = itemMenuTooltipPropertyVM3.ValueLabel;
									array[1] = ((int)(damageProportionTuple.Percent * (float)num)).ToString();
									array[2] = " ";
									int num2 = 3;
									TextObject textObject = GameTexts.FindText("tor_damagetype", damageProportionTuple.DamageType.ToString());
									array[num2] = ((textObject != null) ? textObject.ToString() : null);
									array[4] = ((i == torSpecificDataReadOnly.DamageProportions.Count - 1) ? "" : "+");
									tooltipProperty.ValueLabel = string.Concat(array);
								}
								ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM4 = itemMenuTooltipPropertyVM;
								itemMenuTooltipPropertyVM4.ValueLabel += ")";
							}
							else
							{
								bool flag8 = torSpecificDataReadOnly != null && torSpecificDataReadOnly.DamageProportions.Count == 1;
								if (flag8)
								{
									TooltipProperty tooltipProperty2 = itemMenuTooltipPropertyVM;
									string text3 = num.ToString();
									string text4 = " ";
									TextObject textObject2 = GameTexts.FindText("tor_damagetype", DamageType.Physical.ToString());
									tooltipProperty2.ValueLabel = text3 + text4 + ((textObject2 != null) ? textObject2.ToString() : null);
								}
							}
							bool flag9 = itemMenuTooltipPropertyVM.ValueLabel == "";
							if (flag9)
							{
								TooltipProperty tooltipProperty3 = itemMenuTooltipPropertyVM;
								string text5 = num.ToString();
								string text6 = " ";
								TextObject textObject3 = GameTexts.FindText("tor_damagetype", DamageType.Physical.ToString());
								tooltipProperty3.ValueLabel = text5 + text6 + ((textObject3 != null) ? textObject3.ToString() : null);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0002C780 File Offset: 0x0002A980
		private void AddTooltipForGunpowderWeapons(SPItemVM item, ItemVM comparedItem)
		{
			EquipmentElement equipmentElement = item.ItemRosterElement.EquipmentElement;
			bool flag = !equipmentElement.Item.HasWeaponComponent;
			if (!flag)
			{
				EquipmentElement equipmentElement2 = ((comparedItem == null) ? EquipmentElement.Invalid : comparedItem.ItemRosterElement.EquipmentElement);
				WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(base.AlternativeUsageIndex);
				int num = -1;
				bool flag2 = !equipmentElement2.IsEmpty;
				if (flag2)
				{
					ItemHelper.IsWeaponComparableWithUsage(equipmentElement2.Item, weaponWithUsageIndex.WeaponDescriptionId, out num);
				}
				ItemObject item2 = equipmentElement2.Item;
				WeaponComponentData weaponComponentData = ((item2 != null) ? item2.GetWeaponWithUsageIndex(num) : null);
				WeaponClass weaponClass = weaponWithUsageIndex.WeaponClass;
				bool flag3 = weaponClass != WeaponClass.Musket && weaponClass != WeaponClass.Pistol;
				if (!flag3)
				{
					this.AddIntProperty(this.speedText, equipmentElement.GetModifiedSwingSpeedForUsage(base.AlternativeUsageIndex), equipmentElement2.IsEmpty ? null : new int?(equipmentElement2.GetModifiedSwingSpeedForUsage(base.AlternativeUsageIndex)));
					this.AddThrustDamageProperty(this.damageText, in equipmentElement, base.AlternativeUsageIndex, in equipmentElement2, base.AlternativeUsageIndex);
					this.AddIntProperty(this.accuracyText, weaponWithUsageIndex.Accuracy, (weaponComponentData != null) ? new int?(weaponComponentData.Accuracy) : null);
					this.AddIntProperty(this.missileSpeedText, equipmentElement.GetModifiedMissileSpeedForUsage(base.AlternativeUsageIndex), equipmentElement2.IsEmpty ? null : new int?(equipmentElement2.GetModifiedMissileSpeedForUsage(base.AlternativeUsageIndex)));
					short? num2 = ((weaponComponentData != null) ? new short?(weaponComponentData.MaxDataValue) : null);
					this.AddIntProperty(this.ammoLimitText, (int)weaponWithUsageIndex.MaxDataValue, (num2 != null) ? new int?((int)num2.GetValueOrDefault()) : null);
				}
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0002C960 File Offset: 0x0002AB60
		private void AddTooltipForRaceLock(SPItemVM item, ItemVM comparedItem)
		{
			EquipmentElement equipmentElement = item.ItemRosterElement.EquipmentElement;
			bool flag = !equipmentElement.Item.HasArmorComponent || equipmentElement.Item.ItemType == ItemObject.ItemTypeEnum.HorseHarness;
			if (!flag)
			{
				EquipmentElement equipmentElement2 = ((comparedItem == null) ? EquipmentElement.Invalid : comparedItem.ItemRosterElement.EquipmentElement);
				ExtendedItemObjectProperties torSpecificDataReadOnly = equipmentElement.Item.GetTorSpecificDataReadOnly();
				string text = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.RaceLock : null) ?? "human";
				string text2 = TORTextHelper.GetTextObject("tor_race_name", text, text, true).ToString();
				this.CreateColoredProperty(base.TargetItemProperties, GameTexts.FindText("str_inventory_race_lock", null).ToString(), text2, this.GetColorFromBool(ExtendedItemObjectManager.CanCharacterUseItemBasedOnRace(equipmentElement.Item, this.CurrentCharacter)), 0, null, TooltipProperty.TooltipPropertyFlags.None);
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0002CA2C File Offset: 0x0002AC2C
		private Color GetColorFromBool(bool value)
		{
			Color color;
			if (value)
			{
				color = UIColors.PositiveIndicator;
			}
			else
			{
				color = UIColors.NegativeIndicator;
			}
			return color;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0002CA54 File Offset: 0x0002AC54
		private void AddThrustDamageProperty(TextObject description, in EquipmentElement targetWeapon, int targetWeaponUsageIndex, in EquipmentElement comparedWeapon, int comparedWeaponUsageIndex)
		{
			EquipmentElement equipmentElement = targetWeapon;
			int modifiedThrustDamageForUsage = equipmentElement.GetModifiedThrustDamageForUsage(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			WeaponComponentData weaponWithUsageIndex = equipmentElement.Item.GetWeaponWithUsageIndex(targetWeaponUsageIndex);
			equipmentElement = targetWeapon;
			string text = ItemHelper.GetThrustDamageText(weaponWithUsageIndex, equipmentElement.ItemModifier).ToString();
			bool isComparing = base.IsComparing;
			if (isComparing)
			{
				equipmentElement = comparedWeapon;
				bool flag = !equipmentElement.IsEmpty;
				if (flag)
				{
					equipmentElement = comparedWeapon;
					int modifiedThrustDamageForUsage2 = equipmentElement.GetModifiedThrustDamageForUsage(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					WeaponComponentData weaponWithUsageIndex2 = equipmentElement.Item.GetWeaponWithUsageIndex(comparedWeaponUsageIndex);
					equipmentElement = comparedWeapon;
					string text2 = ItemHelper.GetThrustDamageText(weaponWithUsageIndex2, equipmentElement.ItemModifier).ToString();
					int num = this.CompareValues((float)modifiedThrustDamageForUsage, (float)modifiedThrustDamageForUsage2);
					this.CreateColoredProperty(base.TargetItemProperties, description.ToString(), text, this.GetColorFromComparison(num, false), 0, null, TooltipProperty.TooltipPropertyFlags.None);
					this.CreateColoredProperty(base.ComparedItemProperties, " ", text2, this.GetColorFromComparison(num, true), 0, null, TooltipProperty.TooltipPropertyFlags.None);
					return;
				}
			}
			this.CreateColoredProperty(base.TargetItemProperties, description.ToString(), text, this.GetColorFromComparison(0, true), 0, null, TooltipProperty.TooltipPropertyFlags.None);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0002CB84 File Offset: 0x0002AD84
		private void AddIntProperty(TextObject description, int targetValue, int? comparedValue)
		{
			string text = targetValue.ToString();
			bool flag = base.IsComparing && comparedValue != null;
			if (flag)
			{
				string text2 = comparedValue.Value.ToString();
				int num = this.CompareValues((float)targetValue, (float)comparedValue.Value);
				this.CreateColoredProperty(base.TargetItemProperties, description.ToString(), text, this.GetColorFromComparison(num, false), 0, null, TooltipProperty.TooltipPropertyFlags.None);
				this.CreateColoredProperty(base.ComparedItemProperties, " ", text2, this.GetColorFromComparison(num, true), 0, null, TooltipProperty.TooltipPropertyFlags.None);
			}
			else
			{
				this.CreateColoredProperty(base.TargetItemProperties, description.ToString(), text, this.GetColorFromComparison(0, false), 0, null, TooltipProperty.TooltipPropertyFlags.None);
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0002CC34 File Offset: 0x0002AE34
		private ItemMenuTooltipPropertyVM CreateColoredProperty(MBBindingList<ItemMenuTooltipPropertyVM> targetList, string definition, string value, Color color, int textHeight = 0, HintViewModel hint = null, TooltipProperty.TooltipPropertyFlags propertyFlags = TooltipProperty.TooltipPropertyFlags.None)
		{
			bool flag = color == Colors.Black;
			ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM;
			if (flag)
			{
				this.CreateProperty(targetList, definition, value, textHeight, hint);
				itemMenuTooltipPropertyVM = null;
			}
			else
			{
				ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM2 = new ItemMenuTooltipPropertyVM(definition, value, textHeight, color, false, hint, propertyFlags);
				targetList.Add(itemMenuTooltipPropertyVM2);
				itemMenuTooltipPropertyVM = itemMenuTooltipPropertyVM2;
			}
			return itemMenuTooltipPropertyVM;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0002CC84 File Offset: 0x0002AE84
		private ItemMenuTooltipPropertyVM CreateProperty(MBBindingList<ItemMenuTooltipPropertyVM> targetList, string definition, string value, int textHeight = 0, HintViewModel hint = null)
		{
			ItemMenuTooltipPropertyVM itemMenuTooltipPropertyVM = new ItemMenuTooltipPropertyVM(definition, value, textHeight, false, hint);
			targetList.Add(itemMenuTooltipPropertyVM);
			return itemMenuTooltipPropertyVM;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0002CCAC File Offset: 0x0002AEAC
		private int CompareValues(float currentValue, float comparedValue)
		{
			int num = (int)(currentValue * 10000f);
			int num2 = (int)(comparedValue * 10000f);
			bool flag = (num != 0 && (float)MathF.Abs(num) <= MathF.Abs(currentValue)) || (num2 != 0 && (float)MathF.Abs(num2) <= MathF.Abs(currentValue));
			int num3;
			if (flag)
			{
				num3 = 0;
			}
			else
			{
				num3 = this.CompareValues((float)num, (float)num2);
			}
			return num3;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0002CD10 File Offset: 0x0002AF10
		private Color GetColorFromComparison(int result, bool isCompared)
		{
			bool flag = result != -1;
			Color color;
			if (flag)
			{
				bool flag2 = result != 1;
				if (flag2)
				{
					color = Colors.Black;
				}
				else
				{
					bool flag3 = !isCompared;
					if (flag3)
					{
						color = UIColors.PositiveIndicator;
					}
					else
					{
						color = UIColors.NegativeIndicator;
					}
				}
			}
			else
			{
				bool flag4 = !isCompared;
				if (flag4)
				{
					color = UIColors.NegativeIndicator;
				}
				else
				{
					color = UIColors.PositiveIndicator;
				}
			}
			return color;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0002CD74 File Offset: 0x0002AF74
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0002CD8C File Offset: 0x0002AF8C
		[DataSourceProperty]
		public bool IsMagicItem
		{
			get
			{
				return this._isMagicItem;
			}
			set
			{
				bool flag = value != this._isMagicItem;
				if (flag)
				{
					this._isMagicItem = value;
					base.OnPropertyChangedWithValue(value, "IsMagicItem");
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0002CDD8 File Offset: 0x0002AFD8
		[DataSourceProperty]
		public string ItemDescription
		{
			get
			{
				return this._itemDescription;
			}
			set
			{
				bool flag = value != this._itemDescription;
				if (flag)
				{
					this._itemDescription = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemDescription");
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0002CE0C File Offset: 0x0002B00C
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0002CE24 File Offset: 0x0002B024
		[DataSourceProperty]
		public bool HasDescription
		{
			get
			{
				return this._hasDescription;
			}
			set
			{
				bool flag = value != this._hasDescription;
				if (flag)
				{
					this._hasDescription = value;
					base.OnPropertyChangedWithValue(value, "HasDescription");
				}
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0002CE58 File Offset: 0x0002B058
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0002CE70 File Offset: 0x0002B070
		[DataSourceProperty]
		public MBBindingList<TorItemTraitVM> ItemTraitList
		{
			get
			{
				return this._itemTraitList;
			}
			set
			{
				bool flag = value != this._itemTraitList;
				if (flag)
				{
					this._itemTraitList = value;
					base.OnPropertyChangedWithValue<MBBindingList<TorItemTraitVM>>(value, "ItemTraitList");
				}
			}
		}

		// Token: 0x0400027A RID: 634
		private ItemObject _lastSetItem;

		// Token: 0x0400027B RID: 635
		private bool _isMagicItem = false;

		// Token: 0x0400027C RID: 636
		private MBBindingList<TorItemTraitVM> _itemTraitList;

		// Token: 0x0400027D RID: 637
		private readonly TextObject speedText = new TextObject("{=74dc1908cb0b990e80fb977b5a0ef10d}Speed: ", null);

		// Token: 0x0400027E RID: 638
		private readonly TextObject damageText = new TextObject("{=c9c5dfed2ca6bcb7a73d905004c97b23}Damage: ", null);

		// Token: 0x0400027F RID: 639
		private readonly TextObject accuracyText = new TextObject("{=5dec16fa0be433ade3c4cb0074ef366d}Accuracy: ", null);

		// Token: 0x04000280 RID: 640
		private readonly TextObject missileSpeedText = GameTexts.FindText("str_missile_speed", null);

		// Token: 0x04000281 RID: 641
		private readonly TextObject ammoLimitText = new TextObject("{=6adabc1f82216992571c3e22abc164d7}Ammo Limit: ", null);

		// Token: 0x04000282 RID: 642
		private string _itemDescription = "";

		// Token: 0x04000283 RID: 643
		private bool _hasDescription = false;
	}
}
