using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Items
{
	// Token: 0x020000B1 RID: 177
	public static class ExtendedItemObjectManager
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x00029338 File Offset: 0x00027538
		internal static ExtendedItemObjectProperties GetAdditionalProperties(string itemId)
		{
			ExtendedItemObjectProperties extendedItemObjectProperties = null;
			ExtendedItemObjectManager._itemToInfoMap.TryGetValue(itemId, out extendedItemObjectProperties);
			bool flag = extendedItemObjectProperties != null;
			if (flag)
			{
				extendedItemObjectProperties = extendedItemObjectProperties.Clone();
			}
			return extendedItemObjectProperties;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0002936C File Offset: 0x0002756C
		internal static ExtendedItemObjectProperties GetAdditionalPropertiesReadOnly(string itemId)
		{
			ExtendedItemObjectProperties extendedItemObjectProperties;
			ExtendedItemObjectManager._itemToInfoMap.TryGetValue(itemId, out extendedItemObjectProperties);
			return extendedItemObjectProperties;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00029390 File Offset: 0x00027590
		public static bool HasMagicItemId(string uiStringID)
		{
			ItemModifier modifier = MBObjectManager.Instance.GetObjectTypeList<ItemModifier>().FirstOrDefaultQ((ItemModifier x) => uiStringID.EndsWith(x.StringId));
			bool flag = modifier == null;
			bool flag3;
			if (flag)
			{
				KeyValuePair<string, ExtendedItemObjectProperties> keyValuePair = ExtendedItemObjectManager._itemToInfoMap.FirstOrDefaultQ((KeyValuePair<string, ExtendedItemObjectProperties> x) => uiStringID == x.Key);
				bool flag2 = keyValuePair.Key != null && keyValuePair.Value.ItemTraits.AnyQ<string>();
				flag3 = flag2;
			}
			else
			{
				IEnumerable<KeyValuePair<string, ExtendedItemObjectProperties>> enumerable = ExtendedItemObjectManager._itemToInfoMap.Where((KeyValuePair<string, ExtendedItemObjectProperties> x) => uiStringID.Contains(x.Key));
				flag3 = enumerable.AnyQ((KeyValuePair<string, ExtendedItemObjectProperties> entry) => entry.Key.EndsWith(modifier.StringId));
			}
			return flag3;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00029454 File Offset: 0x00027654
		public static bool IsRuntimeDuplicatedItem(ItemObject item)
		{
			return item != null && ExtendedItemObjectManager._runtimeDuplicatedItemIds.Contains(item.StringId);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0002947C File Offset: 0x0002767C
		public static void AddCraftedItem(string oldId, string newId, List<string> traits)
		{
			ExtendedItemObjectManager._runtimeDuplicatedItemIds.Add(newId);
			bool flag = ExtendedItemObjectManager._itemToInfoMap.ContainsKey(newId);
			if (flag)
			{
				ExtendedItemObjectManager._itemToInfoMap[newId].ItemTraits = traits ?? new List<string>();
			}
			else
			{
				ExtendedItemObjectProperties extendedItemObjectProperties;
				bool flag2 = ExtendedItemObjectManager._itemToInfoMap.TryGetValue(oldId, out extendedItemObjectProperties);
				if (flag2)
				{
					ExtendedItemObjectProperties extendedItemObjectProperties2 = extendedItemObjectProperties.Clone();
					extendedItemObjectProperties2.ItemStringId = newId;
					extendedItemObjectProperties2.Description = "Crafted " + extendedItemObjectProperties.Description;
					extendedItemObjectProperties2.ItemTraits = traits ?? new List<string>();
					ExtendedItemObjectManager._itemToInfoMap.Add(newId, extendedItemObjectProperties2);
				}
				else
				{
					ExtendedItemObjectProperties extendedItemObjectProperties3 = ExtendedItemObjectProperties.CreateDefault(newId);
					extendedItemObjectProperties3.ItemStringId = newId;
					extendedItemObjectProperties3.Description = "Crafted " + extendedItemObjectProperties3.Description;
					extendedItemObjectProperties3.ItemTraits = traits ?? new List<string>();
					ExtendedItemObjectManager._itemToInfoMap.Add(newId, extendedItemObjectProperties3);
				}
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00029564 File Offset: 0x00027764
		public static bool CanCharacterUseItem(ItemObject item, CharacterObject character)
		{
			bool flag = character.IsDwarf() && item.IsMountable;
			return !flag && ExtendedItemObjectManager.CanCharacterUseItemBasedOnRace(item, character);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00029598 File Offset: 0x00027798
		public static bool CanCharacterUseItemBasedOnRace(ItemObject item, BasicCharacterObject character)
		{
			bool flag = !item.HasArmorComponent || item.ItemType == ItemObject.ItemTypeEnum.HorseHarness;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				ExtendedItemObjectProperties torSpecificData = item.GetTorSpecificData();
				bool flag3 = torSpecificData.RaceLock == "human";
				if (flag3)
				{
					string text = FaceGen.GetRaceNames()[character.Race];
					flag2 = ExtendedItemObjectManager._humanCompatibleRaces.Contains(text);
				}
				else
				{
					flag2 = character.Race == FaceGen.GetRaceOrDefault(torSpecificData.RaceLock);
				}
			}
			return flag2;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00029614 File Offset: 0x00027814
		public static void LoadXML()
		{
			ExtendedItemObjectManager._itemToInfoMap.Clear();
			ExtendedItemObjectManager._runtimeDuplicatedItemIds.Clear();
			bool flag = File.Exists(ExtendedItemObjectManager.XMLPath);
			if (flag)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<ExtendedItemObjectProperties>));
				using (FileStream fileStream = File.OpenRead(ExtendedItemObjectManager.XMLPath))
				{
					List<ExtendedItemObjectProperties> list = xmlSerializer.Deserialize(fileStream) as List<ExtendedItemObjectProperties>;
					bool flag2 = list != null && list.Count > 0;
					if (flag2)
					{
						foreach (ExtendedItemObjectProperties extendedItemObjectProperties in list)
						{
							ExtendedItemObjectManager._itemToInfoMap[extendedItemObjectProperties.ItemStringId] = extendedItemObjectProperties;
						}
					}
				}
			}
		}

		// Token: 0x0400021A RID: 538
		private static Dictionary<string, ExtendedItemObjectProperties> _itemToInfoMap = new Dictionary<string, ExtendedItemObjectProperties>();

		// Token: 0x0400021B RID: 539
		private static string XMLPath = TORPaths.TORCoreModuleExtendedDataPath + "tor_extendeditemproperties.xml";

		// Token: 0x0400021C RID: 540
		private static HashSet<string> _runtimeDuplicatedItemIds = new HashSet<string>();

		// Token: 0x0400021D RID: 541
		private static List<string> _humanCompatibleRaces = new List<string> { "human", "vampire", "chaos_ud_cultist", "elf", "necrarch", "bretonnian" };
	}
}
