using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TOR_Core.HarmonyPatches
{
	// Token: 0x02000109 RID: 265
	[HarmonyPatch]
	public static class InventoryResetPatch
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x00035CD4 File Offset: 0x00033ED4
		[HarmonyTargetMethod]
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method(InventoryResetPatch.PartyEquipmentType, "InitializeCopyFrom", new Type[] { typeof(MobileParty) }, null);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00035D0C File Offset: 0x00033F0C
		private static bool Prefix(object __instance, MobileParty party)
		{
			Dictionary<CharacterObject, Equipment[]> dictionary = new Dictionary<CharacterObject, Equipment[]>();
			for (int i = 0; i < party.MemberRoster.Count; i++)
			{
				CharacterObject character = party.MemberRoster.GetElementCopyAtIndex(i).Character;
				bool flag = !character.IsHero;
				if (!flag)
				{
					Hero heroObject = character.HeroObject;
					Equipment equipment = new Equipment(character.FirstBattleEquipment);
					equipment.FillFrom(heroObject.BattleEquipment, true);
					Equipment equipment2 = new Equipment(character.FirstCivilianEquipment);
					equipment2.FillFrom(heroObject.CivilianEquipment, true);
					Equipment equipment3 = new Equipment(character.FirstStealthEquipment);
					dictionary.Add(character, new Equipment[] { equipment, equipment2, equipment3 });
				}
			}
			InventoryResetPatch.CharacterEquipmentsBackingField.SetValue(__instance, dictionary);
			return false;
		}

		// Token: 0x040002BC RID: 700
		private static readonly Type PartyEquipmentType = AccessTools.Inner(typeof(InventoryLogic), "PartyEquipment");

		// Token: 0x040002BD RID: 701
		private static readonly FieldInfo CharacterEquipmentsBackingField = AccessTools.Field(InventoryResetPatch.PartyEquipmentType, "<CharacterEquipments>k__BackingField");

		// Token: 0x020003CD RID: 973
		[HarmonyPatch]
		public static class InventoryLogicPartyEquipmentResetEquipmentPatch
		{
			// Token: 0x06001CF3 RID: 7411 RVA: 0x000E2D48 File Offset: 0x000E0F48
			[HarmonyTargetMethod]
			private static MethodBase TargetMethod()
			{
				return AccessTools.Method(InventoryResetPatch.InventoryLogicPartyEquipmentResetEquipmentPatch.PartyEquipmentType, "ResetEquipment", new Type[] { typeof(MobileParty) }, null);
			}

			// Token: 0x06001CF4 RID: 7412 RVA: 0x000E2D80 File Offset: 0x000E0F80
			private static bool Prefix(object __instance, MobileParty ownerParty)
			{
				Dictionary<CharacterObject, Equipment[]> dictionary = (Dictionary<CharacterObject, Equipment[]>)InventoryResetPatch.InventoryLogicPartyEquipmentResetEquipmentPatch.CharacterEquipmentsBackingField.GetValue(__instance);
				foreach (KeyValuePair<CharacterObject, Equipment[]> keyValuePair in dictionary)
				{
					CharacterObject key = keyValuePair.Key;
					Equipment[] value = keyValuePair.Value;
					Hero heroObject = key.HeroObject;
					heroObject.BattleEquipment.FillFrom(value[0], true);
					heroObject.CivilianEquipment.FillFrom(value[1], true);
					key.FirstBattleEquipment.FillFrom(value[0], true);
					key.FirstCivilianEquipment.FillFrom(value[1], true);
					key.FirstStealthEquipment.FillFrom(value[2], true);
				}
				return false;
			}

			// Token: 0x04001063 RID: 4195
			private const bool IsLoggingEnabled = false;

			// Token: 0x04001064 RID: 4196
			private static readonly Type PartyEquipmentType = AccessTools.Inner(typeof(InventoryLogic), "PartyEquipment");

			// Token: 0x04001065 RID: 4197
			private static readonly FieldInfo CharacterEquipmentsBackingField = AccessTools.Field(InventoryResetPatch.InventoryLogicPartyEquipmentResetEquipmentPatch.PartyEquipmentType, "<CharacterEquipments>k__BackingField");
		}
	}
}
