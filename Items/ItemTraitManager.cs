using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using NLog;
using TaleWorlds.LinQuick;
using TOR_Core.Utilities;

namespace TOR_Core.Items
{
	// Token: 0x020000BC RID: 188
	public class ItemTraitManager
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0002B4E6 File Offset: 0x000296E6
		public static ItemTraitManager Instance
		{
			get
			{
				return ItemTraitManager._instance.Value;
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0002B4F2 File Offset: 0x000296F2
		private ItemTraitManager()
		{
			this._itemTraits = new List<ItemTrait>();
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0002B508 File Offset: 0x00029708
		public static void LoadItemTraits()
		{
			string text = TORPaths.TORCoreModuleExtendedDataPath + ItemTraitManager._fileName;
			bool flag = File.Exists(text);
			if (flag)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<ItemTrait>), new XmlRootAttribute("ItemTraits"));
				using (FileStream fileStream = new FileStream(text, FileMode.Open))
				{
					ItemTraitManager.Instance._itemTraits = (List<ItemTrait>)xmlSerializer.Deserialize(fileStream);
				}
				ItemTraitManager instance = ItemTraitManager.Instance;
				IEnumerable<ItemTrait> itemTraits = ItemTraitManager.Instance._itemTraits;
				Func<ItemTrait, bool> func;
				if ((func = ItemTraitManager.<>O.<0>__ValidateItemTrait) == null)
				{
					func = (ItemTraitManager.<>O.<0>__ValidateItemTrait = new Func<ItemTrait, bool>(ItemTraitManager.ValidateItemTrait));
				}
				instance._itemTraits = itemTraits.Where(func).ToListQ<ItemTrait>();
				return;
			}
			throw new FileNotFoundException("The file at path " + text + " does not exist.");
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0002B5DC File Offset: 0x000297DC
		public List<ItemTrait> GetItemTraits()
		{
			return this._itemTraits;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0002B5F4 File Offset: 0x000297F4
		private static bool ValidateItemTrait(ItemTrait itemTrait)
		{
			switch (itemTrait.ValidItemType)
			{
			case ItemTraitItemType.Weapon:
			case ItemTraitItemType.Ammo:
			case ItemTraitItemType.Shield:
			case ItemTraitItemType.Ranged:
			case ItemTraitItemType.Thrown:
			case ItemTraitItemType.Melee:
			{
				string text;
				bool flag = itemTrait.StatsTuple != null && !ItemTraitManager.IsValidForExchangableEquipmentItems(itemTrait, out text);
				if (flag)
				{
					TORCommon.Log(text, LogLevel.Error);
					return false;
				}
				break;
			}
			case ItemTraitItemType.Armor:
			{
				string text2;
				bool flag2 = itemTrait.StatsTuple != null && !ItemTraitManager.IsValidForArmor(itemTrait, out text2);
				if (flag2)
				{
					TORCommon.Log(text2, LogLevel.Error);
					return false;
				}
				break;
			}
			}
			return true;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002B6A8 File Offset: 0x000298A8
		private static bool IsValidForExchangableEquipmentItems(ItemTrait itemTrait, out string reason)
		{
			reason = "";
			bool flag = true;
			switch (itemTrait.StatsTuple.StatType)
			{
			case ItemTraitStatType.HealthMax:
			case ItemTraitStatType.HealthRegen:
			case ItemTraitStatType.WindsOfMagicMax:
			case ItemTraitStatType.WindsOfMagicRegen:
			case ItemTraitStatType.Skill:
			case ItemTraitStatType.SpellRadius:
			case ItemTraitStatType.MovementSpeed:
				flag = false;
				break;
			case ItemTraitStatType.ShieldHealth:
			{
				bool flag2 = itemTrait.ValidItemType != ItemTraitItemType.Shield;
				if (flag2)
				{
					reason = string.Concat(new string[]
					{
						itemTrait.ItemTraitStringId,
						" failed creation. Stat type ",
						itemTrait.StatsTuple.StatType.ToString(),
						" does not match",
						itemTrait.ValidItemType.ToString()
					});
					flag = false;
				}
				break;
			}
			case ItemTraitStatType.MissileSpeed:
			case ItemTraitStatType.MultiPenetration:
			case ItemTraitStatType.ShieldPenetration:
			{
				bool flag3 = itemTrait.ValidItemType != ItemTraitItemType.Ranged && itemTrait.ValidItemType != ItemTraitItemType.Thrown && itemTrait.ValidItemType != ItemTraitItemType.Ammo;
				if (flag3)
				{
					flag = false;
				}
				break;
			}
			case ItemTraitStatType.SwingSpeed:
			case ItemTraitStatType.Cleave:
			{
				bool flag4 = itemTrait.ValidItemType != ItemTraitItemType.Melee;
				if (flag4)
				{
					flag = false;
				}
				break;
			}
			case ItemTraitStatType.ReloadSpeed:
			{
				bool flag5 = itemTrait.ValidItemType != ItemTraitItemType.Ranged;
				if (flag5)
				{
					flag = false;
				}
				break;
			}
			case ItemTraitStatType.ShieldDamage:
			{
				bool flag6 = itemTrait.ValidItemType == ItemTraitItemType.Shield;
				if (flag6)
				{
					flag = false;
				}
				break;
			}
			}
			bool flag7 = !flag;
			bool flag8;
			if (flag7)
			{
				reason = string.Concat(new string[]
				{
					itemTrait.ItemTraitStringId,
					" failed creation. Stat type ",
					itemTrait.StatsTuple.StatType.ToString(),
					" does not match ",
					itemTrait.ValidItemType.ToString()
				});
				flag8 = false;
			}
			else
			{
				flag8 = true;
			}
			return flag8;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002B880 File Offset: 0x00029A80
		private static bool IsValidForArmor(ItemTrait itemTrait, out string reason)
		{
			reason = "";
			bool flag = true;
			ItemTraitStatType statType = itemTrait.StatsTuple.StatType;
			ItemTraitStatType itemTraitStatType = statType;
			if (itemTraitStatType - ItemTraitStatType.ShieldHealth <= 1 || itemTraitStatType - ItemTraitStatType.MissileSpeed <= 5)
			{
				flag = false;
			}
			bool flag2 = !flag;
			bool flag3;
			if (flag2)
			{
				reason = string.Concat(new string[]
				{
					itemTrait.ItemTraitStringId,
					" failed creation. Stat type ",
					itemTrait.StatsTuple.StatType.ToString(),
					" does not match",
					itemTrait.ValidItemType.ToString()
				});
				flag3 = false;
			}
			else
			{
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x04000265 RID: 613
		private static readonly Lazy<ItemTraitManager> _instance = new Lazy<ItemTraitManager>(() => new ItemTraitManager());

		// Token: 0x04000266 RID: 614
		private static readonly string _fileName = "tor_itemtraits.xml";

		// Token: 0x04000267 RID: 615
		private List<ItemTrait> _itemTraits;

		// Token: 0x020003AD RID: 941
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001012 RID: 4114
			public static Func<ItemTrait, bool> <0>__ValidateItemTrait;
		}
	}
}
