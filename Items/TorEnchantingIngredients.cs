using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace TOR_Core.Items
{
	// Token: 0x020000BE RID: 190
	public static class TorEnchantingIngredients
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0002B95A File Offset: 0x00029B5A
		public static ItemObject ArcaneScroll
		{
			get
			{
				return TorEnchantingIngredients._arcaneScroll;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0002B961 File Offset: 0x00029B61
		public static ItemObject BlessedWater
		{
			get
			{
				return TorEnchantingIngredients._blessedWater;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0002B968 File Offset: 0x00029B68
		public static ItemObject DragonBlood
		{
			get
			{
				return TorEnchantingIngredients._dragonBlood;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0002B96F File Offset: 0x00029B6F
		public static ItemObject AmberCrystal
		{
			get
			{
				return TorEnchantingIngredients._amberCrystal;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0002B976 File Offset: 0x00029B76
		public static ItemObject WarpstoneDust
		{
			get
			{
				return TorEnchantingIngredients._warpstoneDust;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0002B97D File Offset: 0x00029B7D
		public static ItemObject GemStone
		{
			get
			{
				return TorEnchantingIngredients._gemStone;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0002B984 File Offset: 0x00029B84
		public static Dictionary<TorTradeGoodType, ItemObject> All
		{
			get
			{
				return TorEnchantingIngredients._ingredients;
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0002B98C File Offset: 0x00029B8C
		public static ItemObject GetItemObjectForIngredient(TorTradeGoodType ingredientType)
		{
			ItemObject itemObject;
			bool flag = TorEnchantingIngredients._ingredients.TryGetValue(ingredientType, out itemObject);
			ItemObject itemObject2;
			if (flag)
			{
				itemObject2 = itemObject;
			}
			else
			{
				itemObject2 = null;
			}
			return itemObject2;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002B9B8 File Offset: 0x00029BB8
		public static void LoadIngredients()
		{
			TorEnchantingIngredients._arcaneScroll = null;
			TorEnchantingIngredients._blessedWater = null;
			TorEnchantingIngredients._dragonBlood = null;
			TorEnchantingIngredients._amberCrystal = null;
			TorEnchantingIngredients._warpstoneDust = null;
			TorEnchantingIngredients._gemStone = null;
			TorEnchantingIngredients._ingredients.Clear();
			Campaign campaign = Campaign.Current;
			ItemObject itemObject;
			if (campaign == null)
			{
				itemObject = null;
			}
			else
			{
				itemObject = campaign.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_arcane_scroll");
			}
			TorEnchantingIngredients._arcaneScroll = itemObject;
			Campaign campaign2 = Campaign.Current;
			ItemObject itemObject2;
			if (campaign2 == null)
			{
				itemObject2 = null;
			}
			else
			{
				itemObject2 = campaign2.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_blessed_water");
			}
			TorEnchantingIngredients._blessedWater = itemObject2;
			Campaign campaign3 = Campaign.Current;
			ItemObject itemObject3;
			if (campaign3 == null)
			{
				itemObject3 = null;
			}
			else
			{
				itemObject3 = campaign3.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_dragonblood");
			}
			TorEnchantingIngredients._dragonBlood = itemObject3;
			Campaign campaign4 = Campaign.Current;
			ItemObject itemObject4;
			if (campaign4 == null)
			{
				itemObject4 = null;
			}
			else
			{
				itemObject4 = campaign4.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_amber_crystal");
			}
			TorEnchantingIngredients._amberCrystal = itemObject4;
			Campaign campaign5 = Campaign.Current;
			ItemObject itemObject5;
			if (campaign5 == null)
			{
				itemObject5 = null;
			}
			else
			{
				itemObject5 = campaign5.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_warpstone_dust");
			}
			TorEnchantingIngredients._warpstoneDust = itemObject5;
			Campaign campaign6 = Campaign.Current;
			ItemObject itemObject6;
			if (campaign6 == null)
			{
				itemObject6 = null;
			}
			else
			{
				itemObject6 = campaign6.ObjectManager.GetObject<ItemObject>((ItemObject x) => x.StringId == "tor_tradegood_gemstone");
			}
			TorEnchantingIngredients._gemStone = itemObject6;
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.ArcaneScroll, TorEnchantingIngredients._arcaneScroll);
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.BlessedWater, TorEnchantingIngredients._blessedWater);
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.DragonBlood, TorEnchantingIngredients._dragonBlood);
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.AmberCrystal, TorEnchantingIngredients._amberCrystal);
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.WarpstoneDust, TorEnchantingIngredients._warpstoneDust);
			TorEnchantingIngredients._ingredients.Add(TorTradeGoodType.GemStone, TorEnchantingIngredients._gemStone);
		}

		// Token: 0x04000268 RID: 616
		private static ItemObject _arcaneScroll = null;

		// Token: 0x04000269 RID: 617
		private static ItemObject _blessedWater = null;

		// Token: 0x0400026A RID: 618
		private static ItemObject _dragonBlood = null;

		// Token: 0x0400026B RID: 619
		private static ItemObject _amberCrystal = null;

		// Token: 0x0400026C RID: 620
		private static ItemObject _warpstoneDust = null;

		// Token: 0x0400026D RID: 621
		private static ItemObject _gemStone = null;

		// Token: 0x0400026E RID: 622
		private static readonly Dictionary<TorTradeGoodType, ItemObject> _ingredients = new Dictionary<TorTradeGoodType, ItemObject>();
	}
}
