using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017B RID: 379
	public static class ItemObjectExtensions
	{
		// Token: 0x06000AB7 RID: 2743 RVA: 0x00069E54 File Offset: 0x00068054
		private static ItemTrait GetItemTraitByStringId(string itemTraitStringId)
		{
			bool flag = ItemObjectExtensions._itemTraitByStringId == null;
			if (flag)
			{
				ItemObjectExtensions._itemTraitByStringId = new Dictionary<string, ItemTrait>(StringComparer.Ordinal);
				foreach (ItemTrait itemTrait in ItemTrait.All)
				{
					bool flag2 = !string.IsNullOrWhiteSpace((itemTrait != null) ? itemTrait.ItemTraitStringId : null);
					if (flag2)
					{
						ItemObjectExtensions._itemTraitByStringId[itemTrait.ItemTraitStringId] = itemTrait;
					}
				}
			}
			ItemTrait itemTrait2;
			ItemObjectExtensions._itemTraitByStringId.TryGetValue(itemTraitStringId, out itemTrait2);
			return itemTrait2;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00069F04 File Offset: 0x00068104
		public static bool IsMeleeWeapon(this ItemObject item)
		{
			return item.ItemType == ItemObject.ItemTypeEnum.OneHandedWeapon || item.ItemType == ItemObject.ItemTypeEnum.TwoHandedWeapon || item.ItemType == ItemObject.ItemTypeEnum.Polearm;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00069F34 File Offset: 0x00068134
		public static bool IsWeapon(this ItemObject item)
		{
			ItemObject.ItemTypeEnum itemType = item.ItemType;
			return itemType == ItemObject.ItemTypeEnum.OneHandedWeapon || itemType == ItemObject.ItemTypeEnum.TwoHandedWeapon || itemType == ItemObject.ItemTypeEnum.Thrown || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Crossbow || itemType == ItemObject.ItemTypeEnum.Polearm || itemType == ItemObject.ItemTypeEnum.Musket || itemType == ItemObject.ItemTypeEnum.Pistol || itemType == ItemObject.ItemTypeEnum.Sling;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00069F7C File Offset: 0x0006817C
		public static bool IsArmor(this ItemObject item)
		{
			ItemObject.ItemTypeEnum itemType = item.ItemType;
			return itemType == ItemObject.ItemTypeEnum.BodyArmor || itemType == ItemObject.ItemTypeEnum.Cape || itemType == ItemObject.ItemTypeEnum.ChestArmor || itemType == ItemObject.ItemTypeEnum.HandArmor || itemType == ItemObject.ItemTypeEnum.HeadArmor || itemType == ItemObject.ItemTypeEnum.LegArmor;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00069FB8 File Offset: 0x000681B8
		public static bool IsShield(this ItemObject item)
		{
			ItemObject.ItemTypeEnum itemType = item.ItemType;
			return itemType == ItemObject.ItemTypeEnum.Shield;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00069FD8 File Offset: 0x000681D8
		public static bool IsBannerItem(this ItemObject item)
		{
			return item != null && item.HasWeaponComponent && item.PrimaryWeapon != null && item.PrimaryWeapon.WeaponClass == WeaponClass.Banner;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0006A010 File Offset: 0x00068210
		public static bool IsEnchantable(this ItemObject item)
		{
			bool flag = item.StringId == "tor_dw_weapon_gun_drakegun" || item.StringId == "tor_dw_weapon_gun_trollhammer";
			return !flag && (item.HasArmorComponent || item.HasWeaponComponent) && !item.IsMagicalItem();
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0006A06C File Offset: 0x0006826C
		public static bool IsInventoryUsable(this ItemObject item)
		{
			bool flag = item == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ExtendedItemObjectProperties torSpecificDataReadOnly = item.GetTorSpecificDataReadOnly();
				bool flag3 = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.ItemTraits : null) == null || torSpecificDataReadOnly.ItemTraits.Count == 0;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					foreach (string text in torSpecificDataReadOnly.ItemTraits)
					{
						ItemTrait itemTraitByStringId = ItemObjectExtensions.GetItemTraitByStringId(text);
						bool flag4 = ((itemTraitByStringId != null) ? itemTraitByStringId.OnInventoryUseScript : null) != null && !string.IsNullOrWhiteSpace(itemTraitByStringId.OnInventoryUseScript.InventoryScriptName);
						if (flag4)
						{
							return true;
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0006A144 File Offset: 0x00068344
		public static List<ItemTrait> GetTraits(this ItemObject item)
		{
			bool flag = item == null;
			List<ItemTrait> list;
			if (flag)
			{
				list = new List<ItemTrait>();
			}
			else
			{
				ExtendedItemObjectProperties torSpecificDataReadOnly = item.GetTorSpecificDataReadOnly();
				bool flag2 = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.ItemTraits : null) == null || torSpecificDataReadOnly.ItemTraits.Count == 0;
				if (flag2)
				{
					list = new List<ItemTrait>();
				}
				else
				{
					List<ItemTrait> list2 = new List<ItemTrait>(torSpecificDataReadOnly.ItemTraits.Count);
					using (List<string>.Enumerator enumerator = torSpecificDataReadOnly.ItemTraits.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string traitId = enumerator.Current;
							ItemTrait itemTrait = ItemTrait.All.FirstOrDefault((ItemTrait x) => x.ItemTraitStringId == traitId);
							bool flag3 = itemTrait != null;
							if (flag3)
							{
								list2.Add(itemTrait);
							}
						}
					}
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0006A238 File Offset: 0x00068438
		public static List<ItemTrait> GetTraits(this ItemObject item, Agent agent)
		{
			List<ItemTrait> list = item.GetTraits();
			ItemTraitAgentComponent component = agent.GetComponent<ItemTraitAgentComponent>();
			bool flag = component != null;
			if (flag)
			{
				bool flag2 = list == null;
				if (flag2)
				{
					list = new List<ItemTrait>();
				}
				list.AddRange(component.GetDynamicTraits(item));
			}
			return list;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0006A284 File Offset: 0x00068484
		public static ExtendedItemObjectProperties GetTorSpecificDataReadOnly(this ItemObject item)
		{
			return (item == null) ? null : ExtendedItemObjectManager.GetAdditionalPropertiesReadOnly(item.StringId);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0006A2A8 File Offset: 0x000684A8
		public static ExtendedItemObjectProperties GetTorSpecificData(this ItemObject item)
		{
			ExtendedItemObjectProperties extendedItemObjectProperties = ExtendedItemObjectManager.GetAdditionalProperties(item.StringId);
			bool flag = extendedItemObjectProperties == null;
			if (flag)
			{
				extendedItemObjectProperties = ExtendedItemObjectProperties.CreateDefault(item.StringId);
			}
			return extendedItemObjectProperties;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0006A2DC File Offset: 0x000684DC
		public static ExtendedItemObjectProperties GetTorSpecificData(this ItemObject item, Agent agent)
		{
			ExtendedItemObjectProperties extendedItemObjectProperties = item.GetTorSpecificData();
			bool flag = extendedItemObjectProperties == null;
			if (flag)
			{
				extendedItemObjectProperties = ExtendedItemObjectProperties.CreateDefault(item.StringId);
			}
			ItemTraitAgentComponent component = agent.GetComponent<ItemTraitAgentComponent>();
			bool flag2 = component != null;
			if (flag2)
			{
				extendedItemObjectProperties.ItemTraits.AddRange(component.GetDynamicTraitIds(item));
			}
			return extendedItemObjectProperties;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0006A330 File Offset: 0x00068530
		public static bool HasAnyTrait(this ItemObject item)
		{
			bool flag = item == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ExtendedItemObjectProperties torSpecificDataReadOnly = item.GetTorSpecificDataReadOnly();
				flag2 = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.ItemTraits : null) != null && torSpecificDataReadOnly.ItemTraits.Count > 0;
			}
			return flag2;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0006A374 File Offset: 0x00068574
		public static bool HasAnyLootTraits(this ItemObject item)
		{
			List<ItemTrait> traits = item.GetTraits();
			bool flag = !traits.Any<ItemTrait>();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				using (List<ItemTrait>.Enumerator enumerator = traits.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						ItemTrait itemTrait = enumerator.Current;
						return itemTrait.ItemTraitStringId.Contains("lesser_loot");
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0006A3F4 File Offset: 0x000685F4
		public static bool HasAnyTrait(this ItemObject item, Agent agent)
		{
			bool flag = item == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				ExtendedItemObjectProperties torSpecificDataReadOnly = item.GetTorSpecificDataReadOnly();
				bool flag3 = ((torSpecificDataReadOnly != null) ? torSpecificDataReadOnly.ItemTraits : null) != null && torSpecificDataReadOnly.ItemTraits.Count > 0;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					ItemTraitAgentComponent component = agent.GetComponent<ItemTraitAgentComponent>();
					flag2 = component != null && component.HasDynamicTraits(item);
				}
			}
			return flag2;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0006A458 File Offset: 0x00068658
		public static bool IsTorItem(this ItemObject item)
		{
			return item.StringId.StartsWith("tor_");
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0006A47C File Offset: 0x0006867C
		public static bool IsMagicalItem(this ItemObject item)
		{
			ExtendedItemObjectProperties torSpecificDataReadOnly = item.GetTorSpecificDataReadOnly();
			bool flag = torSpecificDataReadOnly == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				flag2 = torSpecificDataReadOnly.DamageProportions.Any((DamageProportionTuple x) => x.DamageType != DamageType.Physical) || (torSpecificDataReadOnly.ItemTraits != null && torSpecificDataReadOnly.ItemTraits.Count > 0);
			}
			return flag2;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0006A4EC File Offset: 0x000686EC
		public static bool IsExplosiveAmmunition(this ItemObject itemObject)
		{
			bool flag;
			if (!itemObject.IsAmmunitionItem() || !itemObject.StringId.Contains("grenade"))
			{
				WeaponComponent weaponComponent = itemObject.WeaponComponent;
				flag = weaponComponent != null && weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.Boulder;
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0006A538 File Offset: 0x00068738
		public static bool IsAreaAffectingAmmunition(this ItemObject itemObject)
		{
			return itemObject.IsAmmunitionItem() && itemObject.WeaponComponent.PrimaryWeapon.WeaponFlags.HasAnyFlag(WeaponFlags.AffectsArea | WeaponFlags.AffectsAreaBig);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0006A570 File Offset: 0x00068770
		public static bool IsSmallArmsAmmunition(this ItemObject itemObject)
		{
			return itemObject.WeaponComponent.PrimaryWeapon.IsSmallArmsAmmunition() && !itemObject.IsAreaAffectingAmmunition();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0006A5A0 File Offset: 0x000687A0
		private static bool IsSmallArmsAmmunition(this WeaponComponentData weapon)
		{
			bool flag = false;
			WeaponClass weaponClass = weapon.WeaponClass;
			WeaponClass weaponClass2 = weaponClass;
			if (weaponClass2 - WeaponClass.Arrow <= 3)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0006A5D0 File Offset: 0x000687D0
		public static bool IsMagicalStaff(this ItemObject itemObject)
		{
			bool flag = itemObject == null;
			return !flag && itemObject.StringId.Contains("staff") && itemObject.WeaponComponent.PrimaryWeapon.IsMeleeWeapon;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0006A614 File Offset: 0x00068814
		public static bool IsGunPowderWeapon(this ItemObject itemObject)
		{
			bool flag = itemObject == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				WeaponComponent weaponComponent = itemObject.WeaponComponent;
				bool flag3 = ((weaponComponent != null) ? weaponComponent.PrimaryWeapon : null) != null;
				flag2 = flag3 && itemObject.WeaponComponent.PrimaryWeapon.IsGunPowderWeapon();
			}
			return flag2;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0006A660 File Offset: 0x00068860
		public static bool IsGunPowderWeapon(this WeaponComponentData weapon)
		{
			bool flag = weapon == null || !weapon.IsRangedWeapon;
			return !flag && (weapon.WeaponClass == WeaponClass.Cartridge || weapon.AmmoClass == WeaponClass.Cartridge);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0006A6A0 File Offset: 0x000688A0
		public static bool IsSpecialAmmunitionItem(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = itemObject.ToString().Contains("blunderbuss");
				flag2 = flag3 || itemObject.StringId.Contains("grenade") || itemObject.StringId.Contains("scatter");
			}
			return flag2;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0006A704 File Offset: 0x00068904
		public static bool IsDrakeGunWeapon(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("weapon_gun_drakegun");
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0006A738 File Offset: 0x00068938
		public static bool IsTrollhammerWeapon(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("weapon_gun_trollhammer");
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0006A76C File Offset: 0x0006896C
		public static bool IsBlunderbussWeapon(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("blunderbuss");
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0006A7A0 File Offset: 0x000689A0
		public static bool IsDrakeGunCanister(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && (itemObject.StringId.Contains("canister") || itemObject.StringId.Contains("drakefire"));
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0006A7E8 File Offset: 0x000689E8
		public static bool IsTrollhammerTorpedo(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("trollhammer_torpedo");
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0006A81C File Offset: 0x00068A1C
		public static bool IsScatterShot(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("scatter");
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0006A850 File Offset: 0x00068A50
		public static bool IsGrenadeAmmo(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("grenade");
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0006A884 File Offset: 0x00068A84
		public static bool IsDrakeGunCompatible(this ItemObject itemObject)
		{
			return itemObject.IsDrakeGunWeapon() || itemObject.IsDrakeGunCanister();
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0006A8A8 File Offset: 0x00068AA8
		public static bool IsTrollhammerCompatible(this ItemObject itemObject)
		{
			return itemObject.IsTrollhammerWeapon() || itemObject.IsTrollhammerTorpedo();
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0006A8CC File Offset: 0x00068ACC
		public static bool IsBlunderbussCompatible(this ItemObject itemObject)
		{
			return itemObject.IsBlunderbussWeapon() || itemObject.IsScatterShot() || itemObject.IsGrenadeAmmo();
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0006A8F8 File Offset: 0x00068AF8
		public static bool IsDwarfShotgunWeapon(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && (itemObject.StringId.Contains("grudge_raker") || itemObject.StringId.Contains("dronazgrund"));
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0006A940 File Offset: 0x00068B40
		public static bool IsDwarfBuckshot(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && itemObject.StringId.Contains("tor_dw_weapon_ammo_buckshot");
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0006A974 File Offset: 0x00068B74
		public static bool IsDwarfShotgunCompatible(this ItemObject itemObject)
		{
			return itemObject.IsDwarfShotgunWeapon() || itemObject.IsDwarfBuckshot();
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0006A998 File Offset: 0x00068B98
		public static bool IsFlameThrowerItem(this ItemObject itemObject)
		{
			bool flag = !itemObject.IsAmmunitionItem();
			return !flag && (itemObject.IsDrakeGunWeapon() || itemObject.IsDrakeGunCanister());
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0006A9CC File Offset: 0x00068BCC
		public static bool IsAmmunitionItem(this ItemObject itemObject)
		{
			object obj;
			if (itemObject == null)
			{
				obj = null;
			}
			else
			{
				WeaponComponent weaponComponent = itemObject.WeaponComponent;
				obj = ((weaponComponent != null) ? weaponComponent.PrimaryWeapon : null);
			}
			bool flag = obj == null;
			return !flag && (itemObject.WeaponComponent.PrimaryWeapon.IsRangedWeapon || itemObject.WeaponComponent.PrimaryWeapon.IsAmmo);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0006AA28 File Offset: 0x00068C28
		public static void CopyPropertiesFrom(this ItemObject item, ItemObject other)
		{
			AccessTools.Property(typeof(ItemObject), "Culture").SetValue(item, other.Culture);
			AccessTools.Property(typeof(ItemObject), "ItemComponent").SetValue(item, other.ItemComponent);
			AccessTools.Property(typeof(ItemObject), "MultiMeshName").SetValue(item, other.MultiMeshName);
			AccessTools.Property(typeof(ItemObject), "HolsterMeshName").SetValue(item, other.HolsterMeshName);
			AccessTools.Property(typeof(ItemObject), "HolsterWithWeaponMeshName").SetValue(item, other.HolsterWithWeaponMeshName);
			AccessTools.Property(typeof(ItemObject), "ItemHolsters").SetValue(item, other.ItemHolsters);
			AccessTools.Property(typeof(ItemObject), "HolsterPositionShift").SetValue(item, other.HolsterPositionShift);
			AccessTools.Property(typeof(ItemObject), "FlyingMeshName").SetValue(item, other.FlyingMeshName);
			AccessTools.Property(typeof(ItemObject), "BodyName").SetValue(item, other.BodyName);
			AccessTools.Property(typeof(ItemObject), "SkeletonName").SetValue(item, other.SkeletonName);
			AccessTools.Property(typeof(ItemObject), "StaticAnimationName").SetValue(item, other.StaticAnimationName);
			AccessTools.Property(typeof(ItemObject), "HolsterBodyName").SetValue(item, other.HolsterBodyName);
			AccessTools.Property(typeof(ItemObject), "CollisionBodyName").SetValue(item, other.CollisionBodyName);
			AccessTools.Property(typeof(ItemObject), "RecalculateBody").SetValue(item, other.RecalculateBody);
			AccessTools.Property(typeof(ItemObject), "PrefabName").SetValue(item, other.PrefabName);
			AccessTools.Property(typeof(ItemObject), "Name").SetValue(item, other.Name);
			AccessTools.Property(typeof(ItemObject), "ItemFlags").SetValue(item, other.ItemFlags);
			AccessTools.Property(typeof(ItemObject), "Value").SetValue(item, other.Value);
			AccessTools.Property(typeof(ItemObject), "Weight").SetValue(item, other.Weight);
			AccessTools.Property(typeof(ItemObject), "Difficulty").SetValue(item, other.Difficulty);
			AccessTools.Property(typeof(ItemObject), "ArmBandMeshName").SetValue(item, other.ArmBandMeshName);
			AccessTools.Property(typeof(ItemObject), "IsFood").SetValue(item, other.IsFood);
			AccessTools.Property(typeof(ItemObject), "ScaleFactor").SetValue(item, other.ScaleFactor);
			AccessTools.Property(typeof(ItemObject), "WeaponDesign").SetValue(item, other.WeaponDesign);
			item.Type = other.Type;
		}

		// Token: 0x040007F7 RID: 2039
		private static Dictionary<string, ItemTrait> _itemTraitByStringId;
	}
}
