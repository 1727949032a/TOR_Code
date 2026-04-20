using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A2 RID: 418
	public class TORVillageTypes : DefaultVillageTypes
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0007326C File Offset: 0x0007146C
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x00073273 File Offset: 0x00071473
		public static TORVillageTypes Instance { get; private set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0007327B File Offset: 0x0007147B
		public static VillageType GreenskinSwineFarm
		{
			get
			{
				return TORVillageTypes.Instance._greenskinSwineFarm;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00073287 File Offset: 0x00071487
		public static VillageType GreenskinWolfFarm
		{
			get
			{
				return TORVillageTypes.Instance._greenskinWolfFarm;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00073293 File Offset: 0x00071493
		public static VillageType DawiWheatFarm
		{
			get
			{
				return TORVillageTypes.Instance._dawiWheatFarm;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0007329F File Offset: 0x0007149F
		public static VillageType EmpireHorseFarm
		{
			get
			{
				return TORVillageTypes.Instance._empireHorseFarm;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x000732AB File Offset: 0x000714AB
		public static VillageType BretonnianHorseFarm
		{
			get
			{
				return TORVillageTypes.Instance._bretonnianHorseFarm;
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x000732B7 File Offset: 0x000714B7
		public TORVillageTypes()
		{
			TORVillageTypes.Instance = this;
			this.RegisterAll();
			this.InitializeAll();
			this.AddProductions();
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x000732E0 File Offset: 0x000714E0
		private void RegisterAll()
		{
			this._greenskinSwineFarm = this.RegisterVillageTypeObject("greenskin_swine_farm");
			this._greenskinWolfFarm = this.RegisterVillageTypeObject("greenskin_wolf_farm");
			this._dawiWheatFarm = this.RegisterVillageTypeObject("dawi_wheat_farm");
			this._empireHorseFarm = this.RegisterVillageTypeObject("empire_horse_farm");
			this._bretonnianHorseFarm = this.RegisterVillageTypeObject("bretonnian_horse_farm");
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00073344 File Offset: 0x00071544
		private void InitializeAll()
		{
			this._greenskinSwineFarm.Initialize(new TextObject("{=vqSHB7mJ}Swine Farm", null), "swine_farm", "swine_farm_ucon", "swine_farm_burned", Array.Empty<ValueTuple<ItemObject, float>>());
			this._greenskinWolfFarm.Initialize(TORTextHelper.GetTextObject("tor_villagetype_wolffarm", "Wolf Farm", false), "trapper", "trapper_ucon", "trapper_burned", Array.Empty<ValueTuple<ItemObject, float>>());
			this._dawiWheatFarm.Initialize(new TextObject("{=BPPG2XF7}Wheat Farm", null), "wheat_farm", "wheat_farm_ucon", "wheat_farm_burned", Array.Empty<ValueTuple<ItemObject, float>>());
			this._empireHorseFarm.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "europe_horse_ranch", "ranch_ucon", "europe_horse_ranch_burned", Array.Empty<ValueTuple<ItemObject, float>>());
			this._bretonnianHorseFarm.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "vlandian_horse_ranch", "ranch_ucon", "desert_horse_ranch_burned", Array.Empty<ValueTuple<ItemObject, float>>());
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00073430 File Offset: 0x00071630
		private void AddProductions()
		{
			this.AddVillageProductions(this._greenskinSwineFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grain", 3f),
				new ValueTuple<string, float>("hog", 8f),
				new ValueTuple<string, float>("hides", 2f),
				new ValueTuple<string, float>("tor_greenskin_mount_boar_001", 0.4f),
				new ValueTuple<string, float>("butter", 2f),
				new ValueTuple<string, float>("cheese", 2f)
			});
			this.AddVillageProductions(this._greenskinWolfFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grain", 3f),
				new ValueTuple<string, float>("meat", 6f),
				new ValueTuple<string, float>("hides", 1f),
				new ValueTuple<string, float>("fur", 1f),
				new ValueTuple<string, float>("tor_greenskin_mount_wolf_001", 0.2f),
				new ValueTuple<string, float>("tor_greenskin_mount_wolf_004", 0.2f)
			});
			this.AddVillageProductions(this._dawiWheatFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grain", 40f),
				new ValueTuple<string, float>("beer", 5f)
			});
			this.AddVillageProductions(this._empireHorseFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grain", 3f),
				new ValueTuple<string, float>("tor_empire_mount_horse_001", 2.1f),
				new ValueTuple<string, float>("tor_empire_mount_horse_002", 0.4f),
				new ValueTuple<string, float>("tor_empire_mount_horse_003", 0.08f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f)
			});
			this.AddVillageProductions(this._bretonnianHorseFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grain", 3f),
				new ValueTuple<string, float>("tor_bretonnia_mount_horse_001", 2.1f),
				new ValueTuple<string, float>("tor_bretonnia_mount_horse_002", 0.4f),
				new ValueTuple<string, float>("tor_bretonnia_mount_horse_003", 0.08f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f)
			});
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00073734 File Offset: 0x00071934
		private VillageType RegisterVillageTypeObject(string id)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<VillageType>(new VillageType(id));
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0007375B File Offset: 0x0007195B
		public void AddVillageProductions(VillageType villageType, ValueTuple<string, float>[] productions)
		{
			villageType.AddProductions(productions.Select((ValueTuple<string, float> p) => new ValueTuple<ItemObject, float>(Game.Current.ObjectManager.GetObject<ItemObject>(p.Item1), p.Item2)));
		}

		// Token: 0x04000878 RID: 2168
		private VillageType _greenskinSwineFarm;

		// Token: 0x04000879 RID: 2169
		private VillageType _greenskinWolfFarm;

		// Token: 0x0400087A RID: 2170
		private VillageType _dawiWheatFarm;

		// Token: 0x0400087B RID: 2171
		private VillageType _empireHorseFarm;

		// Token: 0x0400087C RID: 2172
		private VillageType _bretonnianHorseFarm;
	}
}
