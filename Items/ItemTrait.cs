using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using TaleWorlds.Core;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Items
{
	// Token: 0x020000B4 RID: 180
	[XmlInclude(typeof(ItemTrait))]
	[Serializable]
	public class ItemTrait : IEquatable<ItemTrait>
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00029D22 File Offset: 0x00027F22
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00029D2A File Offset: 0x00027F2A
		[XmlAttribute]
		public string ItemTraitStringId { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00029D33 File Offset: 0x00027F33
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00029D3B File Offset: 0x00027F3B
		[XmlAttribute]
		public string ItemTraitName { get; set; } = "Invalid ItemTrait";

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00029D44 File Offset: 0x00027F44
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00029D4C File Offset: 0x00027F4C
		[XmlElement]
		public string ItemTraitDescription { get; set; } = "invalid";

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00029D55 File Offset: 0x00027F55
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00029D5D File Offset: 0x00027F5D
		[XmlElement]
		public ResistanceTuple ResistanceTuple { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00029D66 File Offset: 0x00027F66
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00029D6E File Offset: 0x00027F6E
		[XmlElement]
		public AmplifierTuple AmplifierTuple { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00029D77 File Offset: 0x00027F77
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00029D7F File Offset: 0x00027F7F
		[XmlElement]
		public DamageProportionTuple AdditionalDamageTuple { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00029D88 File Offset: 0x00027F88
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00029D90 File Offset: 0x00027F90
		[XmlElement("OnWeaponHitScript")]
		public WeaponScriptTuple OnWeaponHitScript { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00029D99 File Offset: 0x00027F99
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x00029DA1 File Offset: 0x00027FA1
		[XmlElement("OnInventoryUseScript")]
		public InventoryScriptTuple OnInventoryUseScript { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00029DAA File Offset: 0x00027FAA
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00029DB2 File Offset: 0x00027FB2
		[XmlAttribute]
		public string ImbuedStatusEffectId { get; set; } = "none";

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00029DBB File Offset: 0x00027FBB
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00029DC3 File Offset: 0x00027FC3
		[XmlAttribute]
		public float ImbuedEffectChance { get; set; } = 0.25f;

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00029DCC File Offset: 0x00027FCC
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00029DD4 File Offset: 0x00027FD4
		[XmlAttribute]
		public string IconName { get; set; } = "none";

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00029DDD File Offset: 0x00027FDD
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00029DE5 File Offset: 0x00027FE5
		[XmlElement("WeaponParticlePreset")]
		public WeaponParticlePreset WeaponParticlePreset { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00029DEE File Offset: 0x00027FEE
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00029DF6 File Offset: 0x00027FF6
		[XmlAttribute]
		public bool IsCraftable { get; set; } = false;

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00029DFF File Offset: 0x00027FFF
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00029E07 File Offset: 0x00028007
		[XmlElement]
		public ItemTraitItemType ValidItemType { get; set; } = ItemTraitItemType.Invalid;

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00029E10 File Offset: 0x00028010
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00029E18 File Offset: 0x00028018
		[XmlElement]
		public TorTradeGoodType IngredientItem { get; set; } = TorTradeGoodType.Invalid;

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00029E21 File Offset: 0x00028021
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00029E29 File Offset: 0x00028029
		[XmlElement]
		public int IngredientAmount { get; set; } = 1;

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00029E32 File Offset: 0x00028032
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x00029E3A File Offset: 0x0002803A
		[XmlElement]
		public StatsTuple StatsTuple { get; set; }

		// Token: 0x06000513 RID: 1299 RVA: 0x00029E44 File Offset: 0x00028044
		private ItemTrait()
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00029EAC File Offset: 0x000280AC
		public static List<ItemTrait> All
		{
			get
			{
				return ItemTraitManager.Instance.GetItemTraits();
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00029EB8 File Offset: 0x000280B8
		public static bool IsValidFor(ItemTrait itemTrait, ItemObject.ItemTypeEnum itemType)
		{
			bool flag = false;
			switch (itemTrait.ValidItemType)
			{
			case ItemTraitItemType.Weapon:
				flag = itemType == ItemObject.ItemTypeEnum.OneHandedWeapon || itemType == ItemObject.ItemTypeEnum.TwoHandedWeapon || itemType == ItemObject.ItemTypeEnum.Thrown || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Crossbow || itemType == ItemObject.ItemTypeEnum.Polearm || itemType == ItemObject.ItemTypeEnum.Musket || itemType == ItemObject.ItemTypeEnum.Pistol;
				break;
			case ItemTraitItemType.Armor:
				flag = itemType == ItemObject.ItemTypeEnum.BodyArmor || itemType == ItemObject.ItemTypeEnum.Cape || itemType == ItemObject.ItemTypeEnum.ChestArmor || itemType == ItemObject.ItemTypeEnum.HandArmor || itemType == ItemObject.ItemTypeEnum.HeadArmor || itemType == ItemObject.ItemTypeEnum.LegArmor;
				break;
			case ItemTraitItemType.Ammo:
				flag = itemType == ItemObject.ItemTypeEnum.Bullets || itemType == ItemObject.ItemTypeEnum.Bolts || itemType == ItemObject.ItemTypeEnum.Arrows || itemType == ItemObject.ItemTypeEnum.Thrown;
				break;
			case ItemTraitItemType.Shield:
				flag = itemType == ItemObject.ItemTypeEnum.Shield;
				break;
			case ItemTraitItemType.Ranged:
				flag = itemType == ItemObject.ItemTypeEnum.Thrown || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Crossbow || itemType == ItemObject.ItemTypeEnum.Musket || itemType == ItemObject.ItemTypeEnum.Pistol;
				break;
			case ItemTraitItemType.Thrown:
				flag = itemType == ItemObject.ItemTypeEnum.Thrown;
				break;
			case ItemTraitItemType.Melee:
				flag = itemType == ItemObject.ItemTypeEnum.OneHandedWeapon || itemType == ItemObject.ItemTypeEnum.TwoHandedWeapon || itemType == ItemObject.ItemTypeEnum.Polearm;
				break;
			}
			return flag;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00029FAC File Offset: 0x000281AC
		public static ItemTrait Invalid
		{
			get
			{
				bool flag = ItemTrait._invalid == null;
				if (flag)
				{
					ItemTrait._invalid = new ItemTrait
					{
						ItemTraitStringId = "invalid",
						ItemTraitName = "Invalid ItemTrait",
						ItemTraitDescription = "Invalid ItemTrait",
						ResistanceTuple = new ResistanceTuple(),
						AmplifierTuple = new AmplifierTuple(),
						AdditionalDamageTuple = new DamageProportionTuple(),
						OnWeaponHitScript = new WeaponScriptTuple(),
						OnInventoryUseScript = new InventoryScriptTuple(),
						ImbuedStatusEffectId = "none",
						ImbuedEffectChance = 0.25f,
						IconName = "none",
						WeaponParticlePreset = new WeaponParticlePreset(),
						IsCraftable = false
					};
				}
				return ItemTrait._invalid;
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0002A07C File Offset: 0x0002827C
		public bool Equals(ItemTrait other)
		{
			bool flag = other == null;
			return !flag && (this.ItemTraitStringId == other.ItemTraitStringId && this.ItemTraitName == other.ItemTraitName && this.ItemTraitDescription == other.ItemTraitDescription && object.Equals(this.ResistanceTuple, other.ResistanceTuple) && object.Equals(this.AmplifierTuple, other.AmplifierTuple) && object.Equals(this.AdditionalDamageTuple, other.AdditionalDamageTuple) && object.Equals(this.OnWeaponHitScript, other.OnWeaponHitScript) && object.Equals(this.OnInventoryUseScript, other.OnInventoryUseScript) && this.ImbuedStatusEffectId == other.ImbuedStatusEffectId && this.ImbuedEffectChance.Equals(other.ImbuedEffectChance) && this.IconName == other.IconName && object.Equals(this.WeaponParticlePreset, other.WeaponParticlePreset) && this.IsCraftable == other.IsCraftable && this.ValidItemType == other.ValidItemType && this.IngredientItem == other.IngredientItem && this.IngredientAmount == other.IngredientAmount) && object.Equals(this.StatsTuple, other.StatsTuple);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0002A1F0 File Offset: 0x000283F0
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ItemTrait);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0002A210 File Offset: 0x00028410
		public override int GetHashCode()
		{
			return new ValueTuple<string, string, string, ResistanceTuple, AmplifierTuple, DamageProportionTuple, WeaponScriptTuple, ValueTuple<InventoryScriptTuple, string, float, string, WeaponParticlePreset, bool, ItemTraitItemType, ValueTuple<TorTradeGoodType, int, StatsTuple>>>(this.ItemTraitStringId, this.ItemTraitName, this.ItemTraitDescription, this.ResistanceTuple, this.AmplifierTuple, this.AdditionalDamageTuple, this.OnWeaponHitScript, new ValueTuple<InventoryScriptTuple, string, float, string, WeaponParticlePreset, bool, ItemTraitItemType, ValueTuple<TorTradeGoodType, int, StatsTuple>>(this.OnInventoryUseScript, this.ImbuedStatusEffectId, this.ImbuedEffectChance, this.IconName, this.WeaponParticlePreset, this.IsCraftable, this.ValidItemType, new ValueTuple<TorTradeGoodType, int, StatsTuple>(this.IngredientItem, this.IngredientAmount, this.StatsTuple))).GetHashCode();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0002A2A8 File Offset: 0x000284A8
		public static bool operator ==(ItemTrait left, ItemTrait right)
		{
			bool flag = left == right;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = left == null || right == null;
				flag2 = !flag3 && left.Equals(right);
			}
			return flag2;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0002A2E0 File Offset: 0x000284E0
		public static bool operator !=(ItemTrait left, ItemTrait right)
		{
			return !(left == right);
		}

		// Token: 0x04000226 RID: 550
		private static ItemTrait _invalid;
	}
}
