using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Engine;
using TaleWorlds.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x0200010C RID: 268
	[HarmonyPatch]
	[HarmonyPatchCategory("LatePatches")]
	public static class ItemPatches
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x00036B78 File Offset: 0x00034D78
		private static float GetWorkshopProductionWeight(ItemObject item)
		{
			bool flag = item == null;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				bool flag2 = !item.NotMerchandise && item.StringId.Contains("staff") && item.IsMeleeWeapon() && item.IsMagicalItem();
				if (flag2)
				{
					num = 0.15f;
				}
				else
				{
					num = 1f;
				}
			}
			return num;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00036BD8 File Offset: 0x00034DD8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(WeaponComponentData), "GetRelevantSkillFromWeaponClass")]
		public static bool AddGunpowderRelevantSkill(ref SkillObject __result, WeaponClass weaponClass)
		{
			bool flag = weaponClass == WeaponClass.Cartridge || weaponClass == WeaponClass.Musket || weaponClass == WeaponClass.Pistol;
			bool flag2;
			if (flag)
			{
				__result = TORSkills.GunPowder;
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00036C10 File Offset: 0x00034E10
		[HarmonyPostfix]
		[HarmonyPatch(typeof(WorkshopsCampaignBehavior), "IsItemPreferredForTown")]
		public static void OnlyProduceTorItems(ref bool __result, ItemObject item, Town townComponent)
		{
			bool flag = __result && item.Culture == townComponent.Culture;
			if (flag)
			{
				__result = item.IsTorItem();
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00036C40 File Offset: 0x00034E40
		[HarmonyPrefix]
		[HarmonyPatch(typeof(WorkshopsCampaignBehavior), "GetRandomItemAux")]
		public static bool OnlyProduceCultureMatchingItems(ref EquipmentElement __result, ItemCategory itemGroupBase, Town townComponent, Dictionary<ItemCategory, List<ItemObject>> ____itemsInCategory)
		{
			List<ItemObject> list;
			bool flag = ____itemsInCategory.TryGetValue(itemGroupBase, out list);
			bool flag4;
			if (flag)
			{
				List<ValueTuple<ItemObject, float>> list2 = new List<ValueTuple<ItemObject, float>>();
				foreach (ItemObject itemObject in list)
				{
					bool flag2 = townComponent != null && itemObject.Culture == townComponent.Culture && itemObject.ItemCategory == itemGroupBase;
					if (flag2)
					{
						list2.Add(new ValueTuple<ItemObject, float>(itemObject, ItemPatches.GetWorkshopProductionWeight(itemObject)));
					}
				}
				bool flag3 = list2.Count < 1;
				if (flag3)
				{
					flag4 = true;
				}
				else
				{
					ItemObject itemObject2 = MBRandom.ChooseWeighted<ItemObject>(list2);
					ItemModifierGroup itemModifierGroup = null;
					bool flag5 = itemObject2 != null;
					if (flag5)
					{
						ItemComponent itemComponent = itemObject2.ItemComponent;
						itemModifierGroup = ((itemComponent != null) ? itemComponent.ItemModifierGroup : null);
					}
					ItemModifier itemModifier = null;
					bool flag6 = itemModifierGroup != null;
					if (flag6)
					{
						itemModifier = itemModifierGroup.GetRandomItemModifierProductionScoreBased();
					}
					__result = new EquipmentElement(itemObject2, itemModifier, null, false);
					flag4 = false;
				}
			}
			else
			{
				flag4 = true;
			}
			return flag4;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00036D5C File Offset: 0x00034F5C
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ItemTableau), "RefreshItemTableau")]
		public static void AddParticlesToItemIfNeeded(ItemTableau __instance, ItemRosterElement ____itemRosterElement, GameEntity ____itemTableauEntity)
		{
			TORArtisanDistrictCampaignBehavior instance = TORArtisanDistrictCampaignBehavior.Instance;
			ItemObject itemObject;
			if (instance == null)
			{
				itemObject = null;
			}
			else
			{
				TorItemBeingCraftedData itemBeingCrafted = instance.ItemBeingCrafted;
				itemObject = ((itemBeingCrafted != null) ? itemBeingCrafted.EquipmentElement.Item : null);
			}
			bool flag = itemObject == ____itemRosterElement.EquipmentElement.Item;
			if (flag)
			{
				bool flag2 = ____itemRosterElement.EquipmentElement.Item != null && ____itemTableauEntity != null && ____itemRosterElement.EquipmentElement.Item.IsMeleeWeapon();
				if (flag2)
				{
					____itemTableauEntity.RemoveAllParticleSystems();
					TORArtisanDistrictCampaignBehavior instance2 = TORArtisanDistrictCampaignBehavior.Instance;
					bool flag3;
					if (instance2 == null)
					{
						flag3 = false;
					}
					else
					{
						TorItemBeingCraftedData itemBeingCrafted2 = instance2.ItemBeingCrafted;
						int? num;
						if (itemBeingCrafted2 == null)
						{
							num = null;
						}
						else
						{
							List<ItemTrait> itemTraits = itemBeingCrafted2.ItemTraits;
							if (itemTraits == null)
							{
								num = null;
							}
							else
							{
								num = new int?(itemTraits.Where((ItemTrait x) => x.WeaponParticlePreset != null).Count<ItemTrait>());
							}
						}
						int? num2 = num;
						int num3 = 0;
						flag3 = (num2.GetValueOrDefault() > num3) & (num2 != null);
					}
					bool flag4 = flag3;
					if (flag4)
					{
						ItemObject item = ____itemRosterElement.EquipmentElement.Item;
						bool flag5 = item.PrimaryWeapon != null;
						if (flag5)
						{
							float realWeaponLength = item.PrimaryWeapon.GetRealWeaponLength();
							WeaponClass weaponClass = item.PrimaryWeapon.WeaponClass;
							WeaponClass weaponClass2 = weaponClass;
							float num4;
							if (weaponClass2 - WeaponClass.OneHandedSword > 1)
							{
								if (weaponClass2 - WeaponClass.OneHandedPolearm > 2)
								{
									num4 = 0.85f;
								}
								else
								{
									num4 = 0.7f;
								}
							}
							else
							{
								num4 = 0.3f;
							}
							float num5 = realWeaponLength * num4;
							float num6 = realWeaponLength - num5;
							int num7 = (int)(num6 / 0.1f);
							bool flag6 = num7 <= 0;
							if (flag6)
							{
								num7 = 1;
							}
							foreach (ItemTrait itemTrait in TORArtisanDistrictCampaignBehavior.Instance.ItemBeingCrafted.ItemTraits)
							{
								bool flag7 = itemTrait != null && itemTrait.WeaponParticlePreset != null;
								if (flag7)
								{
									bool flag8 = !itemTrait.WeaponParticlePreset.IsUniqueSingleCopy;
									if (flag8)
									{
										for (int i = 0; i < num7; i++)
										{
											Mat3 identity = Mat3.Identity;
											Vec3 vec = new Vec3(0f, 0f, 0f, -1f);
											MatrixFrame matrixFrame = new MatrixFrame(in identity, in vec);
											matrixFrame.Elevate(num5 + (float)i * 0.1f);
											ParticleSystem particleSystem = ParticleSystem.CreateParticleSystemAttachedToEntity(itemTrait.WeaponParticlePreset.ParticlePrefab, ____itemTableauEntity, ref matrixFrame);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00037014 File Offset: 0x00035214
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ItemTableauWidget), "StringId", MethodType.Setter)]
		public static void ForceUpdateRender(ItemTableauWidget __instance, string ____stringId)
		{
			TextureProvider textureProvider = __instance.TextureProvider;
			if (textureProvider != null)
			{
				textureProvider.SetProperty("StringId", ____stringId);
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00037030 File Offset: 0x00035230
		[HarmonyPostfix]
		[HarmonyPatch(typeof(ItemImageIdentifierVM), MethodType.Constructor, new Type[]
		{
			typeof(ItemObject),
			typeof(string)
		})]
		public static void ForceUpdateRender2(ItemImageIdentifierVM __instance)
		{
			ImageIdentifier imageIdentifier = (ImageIdentifier)AccessTools.Property(typeof(ItemImageIdentifierVM), "ImageIdentifier").GetValue(__instance);
			AccessTools.Property(typeof(ItemImageIdentifierVM), "Id").SetValue(__instance, imageIdentifier.Id, null);
			__instance.OnPropertyChangedWithValue<string>(imageIdentifier.Id, "Id");
		}

		// Token: 0x040002C3 RID: 707
		private const float MERCHANDISE_STAFF_PRODUCTION_WEIGHT = 0.15f;
	}
}
