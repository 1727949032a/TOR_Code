using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem.Scripts;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.CharacterDevelopment.CareerSystem.CareerButton;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x0200012D RID: 301
	public class TORCareers
	{
		// Token: 0x0600078F RID: 1935 RVA: 0x0004025A File Offset: 0x0003E45A
		public TORCareers()
		{
			TORCareers.Instance = this;
			this.RegisterAll();
			this.InitializeAll();
			this.AssignCareerButtons();
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00040280 File Offset: 0x0003E480
		private void AssignCareerButtons()
		{
			foreach (CareerObject careerObject in TORCareers.All)
			{
				CareerButtons.Instance.GetCareerButton(careerObject);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x000402DC File Offset: 0x0003E4DC
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x000402E3 File Offset: 0x0003E4E3
		public static TORCareers Instance { get; private set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x000402EB File Offset: 0x0003E4EB
		public static CareerObject Necromancer
		{
			get
			{
				return TORCareers.Instance._necromancer;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x000402F7 File Offset: 0x0003E4F7
		public static CareerObject WitchHunter
		{
			get
			{
				return TORCareers.Instance._witchHunter;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00040303 File Offset: 0x0003E503
		public static CareerObject GrailDamsel
		{
			get
			{
				return TORCareers.Instance._grailDamsel;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0004030F File Offset: 0x0003E50F
		public static CareerObject GrailKnight
		{
			get
			{
				return TORCareers.Instance._grailKnight;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0004031B File Offset: 0x0003E51B
		public static CareerObject MinorVampire
		{
			get
			{
				return TORCareers.Instance._minorVampire;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00040327 File Offset: 0x0003E527
		public static CareerObject WarriorPriest
		{
			get
			{
				return TORCareers.Instance._warriorPriest;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00040333 File Offset: 0x0003E533
		public static CareerObject Mercenary
		{
			get
			{
				return TORCareers.Instance._mercenary;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0004033F File Offset: 0x0003E53F
		public static CareerObject BloodKnight
		{
			get
			{
				return TORCareers.Instance._bloodKnight;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0004034B File Offset: 0x0003E54B
		public static CareerObject BlackGrailKnight
		{
			get
			{
				return TORCareers.Instance._blackGrailKnight;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00040357 File Offset: 0x0003E557
		public static CareerObject Necrarch
		{
			get
			{
				return TORCareers.Instance._necrarch;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00040363 File Offset: 0x0003E563
		public static MBReadOnlyList<CareerObject> All
		{
			get
			{
				return TORCareers.Instance._allCareers;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0004036F File Offset: 0x0003E56F
		public static CareerObject WarriorPriestUlric
		{
			get
			{
				return TORCareers.Instance._warriorPriestUlric;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0004037B File Offset: 0x0003E57B
		public static CareerObject ImperialMagister
		{
			get
			{
				return TORCareers.Instance._imperialMagister;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00040387 File Offset: 0x0003E587
		public static CareerObject Waywatcher
		{
			get
			{
				return TORCareers.Instance._waywatcher;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00040393 File Offset: 0x0003E593
		public static CareerObject Spellsinger
		{
			get
			{
				return TORCareers.Instance._spellsinger;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0004039F File Offset: 0x0003E59F
		public static CareerObject GreyLord
		{
			get
			{
				return TORCareers.Instance._greyLord;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x000403AB File Offset: 0x0003E5AB
		public static CareerObject KnightOldWorld
		{
			get
			{
				return TORCareers.Instance._knightOldWorld;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x000403B7 File Offset: 0x0003E5B7
		public static CareerObject Ironbreaker
		{
			get
			{
				return TORCareers.Instance._ironbreaker;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000403C3 File Offset: 0x0003E5C3
		public static CareerObject Slayer
		{
			get
			{
				return TORCareers.Instance._slayer;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x000403CF File Offset: 0x0003E5CF
		public static CareerObject Warden
		{
			get
			{
				return TORCareers.Instance._warden;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000403DB File Offset: 0x0003E5DB
		public static CareerObject Runelord
		{
			get
			{
				return TORCareers.Instance._runelord;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000403E7 File Offset: 0x0003E5E7
		public static CareerObject OrcBoss
		{
			get
			{
				return TORCareers.Instance._orcBoss;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x000403F3 File Offset: 0x0003E5F3
		public static CareerObject OrcShaman
		{
			get
			{
				return TORCareers.Instance._orcShaman;
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00040400 File Offset: 0x0003E600
		private void RegisterAll()
		{
			this._grailDamsel = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("GrailDamsel"));
			this._grailKnight = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("GrailKnight"));
			this._minorVampire = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("MinorVampire"));
			this._warriorPriest = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("WarriorPriest"));
			this._bloodKnight = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("BloodKnight"));
			this._mercenary = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Mercenary"));
			this._witchHunter = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("WitchHunter"));
			this._necromancer = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Necromancer"));
			this._blackGrailKnight = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("BlackGrailKnight"));
			this._necrarch = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Necrarch"));
			this._warriorPriestUlric = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("WarriorPriestUlric"));
			this._imperialMagister = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("ImperialMagister"));
			this._waywatcher = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Waywatcher"));
			this._spellsinger = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Spellsinger"));
			this._greyLord = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("GreyLord"));
			this._knightOldWorld = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("KnightOldWorld"));
			this._ironbreaker = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Ironbreaker"));
			this._slayer = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Slayer"));
			this._warden = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Warden"));
			this._runelord = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("Runelord"));
			this._orcBoss = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("OrcBoss"));
			this._orcShaman = Game.Current.ObjectManager.RegisterPresumedObject<CareerObject>(new CareerObject("OrcShaman"));
			this._allCareers = new MBReadOnlyList<CareerObject>
			{
				this._grailKnight, this._warriorPriest, this._minorVampire, this._bloodKnight, this._mercenary, this._grailDamsel, this._necromancer, this._witchHunter, this._blackGrailKnight, this._necrarch,
				this._warriorPriestUlric, this._imperialMagister, this._waywatcher, this._spellsinger, this._greyLord, this._knightOldWorld, this._ironbreaker, this._slayer, this._warden, this._runelord,
				this._orcBoss, this._orcShaman
			};
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000407E4 File Offset: 0x0003E9E4
		private void InitializeAll()
		{
			CareerObject grailDamsel = this._grailDamsel;
			string text = "Damsel of the Lady";
			Predicate<Hero> predicate = null;
			string text2 = "FeyPaths";
			CareerObject.ChargeFunction chargeFunction;
			if ((chargeFunction = TORCareers.<>O.<0>__GrailDamselCareerCharge) == null)
			{
				chargeFunction = (TORCareers.<>O.<0>__GrailDamselCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.GrailDamselCareerCharge));
			}
			grailDamsel.Initialize(text, predicate, text2, chargeFunction, 2500, typeof(DamselTeleportScript));
			this._grailKnight.Initialize("Grail Knight", null, "KnightlyCharge", null, 100, typeof(KnightlyChargeScript));
			CareerObject bloodKnight = this._bloodKnight;
			string text3 = "Blood Knight";
			Predicate<Hero> predicate2 = null;
			string text4 = "RedFury";
			CareerObject.ChargeFunction chargeFunction2;
			if ((chargeFunction2 = TORCareers.<>O.<1>__BloodKnightCareerCharge) == null)
			{
				chargeFunction2 = (TORCareers.<>O.<1>__BloodKnightCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.BloodKnightCareerCharge));
			}
			bloodKnight.Initialize(text3, predicate2, text4, chargeFunction2, 10, typeof(RedFuryScript));
			CareerObject minorVampire = this._minorVampire;
			string text5 = "Vampire Count";
			Predicate<Hero> predicate3 = null;
			string text6 = "ShadowStep";
			CareerObject.ChargeFunction chargeFunction3;
			if ((chargeFunction3 = TORCareers.<>O.<2>__MinorVampireCareerCharge) == null)
			{
				chargeFunction3 = (TORCareers.<>O.<2>__MinorVampireCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.MinorVampireCareerCharge));
			}
			minorVampire.Initialize(text5, predicate3, text6, chargeFunction3, 800, typeof(ShadowStepScript));
			CareerObject warriorPriest = this._warriorPriest;
			string text7 = "Warrior Priest of Sigmar";
			Predicate<Hero> predicate4 = (Hero hero) => hero.Culture == MBObjectManager.Instance.GetObject<CultureObject>("empire") && hero.Clan.Tier >= 1;
			string text8 = "RighteousFury";
			CareerObject.ChargeFunction chargeFunction4;
			if ((chargeFunction4 = TORCareers.<>O.<3>__WarriorPriestCareerCharge) == null)
			{
				chargeFunction4 = (TORCareers.<>O.<3>__WarriorPriestCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.WarriorPriestCareerCharge));
			}
			warriorPriest.Initialize(text7, predicate4, text8, chargeFunction4, 300, null);
			this._mercenary.Initialize("Mercenary", null, "LetThemHaveIt", null, 100, null);
			CareerObject witchHunter = this._witchHunter;
			string text9 = "Witch Hunter";
			Predicate<Hero> predicate5 = null;
			string text10 = "Accusation";
			CareerObject.ChargeFunction chargeFunction5;
			if ((chargeFunction5 = TORCareers.<>O.<4>__WitchHunterCareerCharge) == null)
			{
				chargeFunction5 = (TORCareers.<>O.<4>__WitchHunterCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.WitchHunterCareerCharge));
			}
			witchHunter.Initialize(text9, predicate5, text10, chargeFunction5, 200, typeof(AccusationScript));
			CareerObject necromancer = this._necromancer;
			string text11 = "Necromancer";
			Predicate<Hero> predicate6 = null;
			string text12 = "GreaterHarbinger";
			CareerObject.ChargeFunction chargeFunction6;
			if ((chargeFunction6 = TORCareers.<>O.<5>__NecromancerCareerCharge) == null)
			{
				chargeFunction6 = (TORCareers.<>O.<5>__NecromancerCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.NecromancerCareerCharge));
			}
			necromancer.Initialize(text11, predicate6, text12, chargeFunction6, 2000, typeof(SummonChampionScript));
			this._blackGrailKnight.Initialize("Knight of the Black Grail", null, "KnightlyCharge", null, 100, typeof(KnightlyChargeScript));
			CareerObject necrarch = this._necrarch;
			string text13 = "Necrarch";
			Predicate<Hero> predicate7 = null;
			string text14 = "BlastOfAgony";
			CareerObject.ChargeFunction chargeFunction7;
			if ((chargeFunction7 = TORCareers.<>O.<6>__NecrarchCareerCharge) == null)
			{
				chargeFunction7 = (TORCareers.<>O.<6>__NecrarchCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.NecrarchCareerCharge));
			}
			necrarch.Initialize(text13, predicate7, text14, chargeFunction7, 1500, typeof(BlastOfAgonyScript));
			CareerObject warriorPriestUlric = this._warriorPriestUlric;
			string text15 = "Warrior Priest of Ulric";
			Predicate<Hero> predicate8 = null;
			string text16 = "AxeOfUlric";
			CareerObject.ChargeFunction chargeFunction8;
			if ((chargeFunction8 = TORCareers.<>O.<7>__WarriorPriestUlricCharge) == null)
			{
				chargeFunction8 = (TORCareers.<>O.<7>__WarriorPriestUlricCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.WarriorPriestUlricCharge));
			}
			warriorPriestUlric.Initialize(text15, predicate8, text16, chargeFunction8, 400, typeof(AxeOfUlricScript));
			this._imperialMagister.Initialize("Imperial Magister", null, "ArcaneConduit", null, 120, typeof(ArcaneConduit));
			CareerObject waywatcher = this._waywatcher;
			string text17 = "Waywatcher";
			Predicate<Hero> predicate9 = null;
			string text18 = "LethalShot";
			CareerObject.ChargeFunction chargeFunction9;
			if ((chargeFunction9 = TORCareers.<>O.<8>__WaywatcherCareerCharge) == null)
			{
				chargeFunction9 = (TORCareers.<>O.<8>__WaywatcherCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.WaywatcherCareerCharge));
			}
			waywatcher.Initialize(text17, predicate9, text18, chargeFunction9, 1200, typeof(LethalShotScript));
			CareerObject spellsinger = this._spellsinger;
			string text19 = "Spellsinger";
			Predicate<Hero> predicate10 = null;
			string text20 = "WrathOfTheWood";
			CareerObject.ChargeFunction chargeFunction10;
			if ((chargeFunction10 = TORCareers.<>O.<9>__SpellsingerCareerCharge) == null)
			{
				chargeFunction10 = (TORCareers.<>O.<9>__SpellsingerCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.SpellsingerCareerCharge));
			}
			spellsinger.Initialize(text19, predicate10, text20, chargeFunction10, 1500, typeof(WrathOfTheWoodScript));
			CareerObject greyLord = this._greyLord;
			string text21 = "Grey Lord Wizard";
			Predicate<Hero> predicate11 = null;
			string text22 = "MindControl";
			CareerObject.ChargeFunction chargeFunction11;
			if ((chargeFunction11 = TORCareers.<>O.<10>__GreyLordCareerCharge) == null)
			{
				chargeFunction11 = (TORCareers.<>O.<10>__GreyLordCareerCharge = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.GreyLordCareerCharge));
			}
			greyLord.Initialize(text21, predicate11, text22, chargeFunction11, 1000, typeof(MindControlScript));
			CareerObject knightOldWorld = this._knightOldWorld;
			string text23 = "Knight of the Old World";
			Predicate<Hero> predicate12 = null;
			string text24 = "KnightlyStrike";
			CareerObject.ChargeFunction chargeFunction12;
			if ((chargeFunction12 = TORCareers.<>O.<11>__KnightOldWorldChargeSupplier) == null)
			{
				chargeFunction12 = (TORCareers.<>O.<11>__KnightOldWorldChargeSupplier = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.KnightOldWorldChargeSupplier));
			}
			knightOldWorld.Initialize(text23, predicate12, text24, chargeFunction12, 1200, typeof(KnightlyStrike));
			CareerObject ironbreaker = this._ironbreaker;
			string text25 = "Ironbreaker";
			Predicate<Hero> predicate13 = null;
			string text26 = "Impenetrable";
			CareerObject.ChargeFunction chargeFunction13;
			if ((chargeFunction13 = TORCareers.<>O.<12>__IronbreakerChargeSupplier) == null)
			{
				chargeFunction13 = (TORCareers.<>O.<12>__IronbreakerChargeSupplier = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.IronbreakerChargeSupplier));
			}
			ironbreaker.Initialize(text25, predicate13, text26, chargeFunction13, 50, typeof(ImpenetrableScript));
			CareerObject slayer = this._slayer;
			string text27 = "Slayer";
			Predicate<Hero> predicate14 = null;
			string text28 = "DoomSeeking";
			CareerObject.ChargeFunction chargeFunction14;
			if ((chargeFunction14 = TORCareers.<>O.<13>__SlayerChargeSupplier) == null)
			{
				chargeFunction14 = (TORCareers.<>O.<13>__SlayerChargeSupplier = new CareerObject.ChargeFunction(CareerAbilityChargeSupplier.SlayerChargeSupplier));
			}
			slayer.Initialize(text27, predicate14, text28, chargeFunction14, 500, typeof(DoomSeekingScript));
			this._warden.Initialize("Warden", null, "HawkEye", null, 100, typeof(HawkEyeScript));
			this._runelord.Initialize("Runelord", null, "WisdomOfThungni", null, 100, typeof(WisdomOfThungniScript));
			this._orcBoss.Initialize("Orc Boss", null, "ArmedToDaTeef", null, 100, typeof(ArmedToDaTeef));
			this._orcShaman.Initialize("Orc Shaman", null, "CallOfDaGreen", null, 100, typeof(CallOfDaGreen));
		}

		// Token: 0x040003B0 RID: 944
		private MBReadOnlyList<CareerObject> _allCareers;

		// Token: 0x040003B1 RID: 945
		private CareerObject _bloodKnight;

		// Token: 0x040003B2 RID: 946
		private CareerObject _grailDamsel;

		// Token: 0x040003B3 RID: 947
		private CareerObject _grailKnight;

		// Token: 0x040003B4 RID: 948
		private CareerObject _mercenary;

		// Token: 0x040003B5 RID: 949
		private CareerObject _minorVampire;

		// Token: 0x040003B6 RID: 950
		private CareerObject _necromancer;

		// Token: 0x040003B7 RID: 951
		private CareerObject _warriorPriest;

		// Token: 0x040003B8 RID: 952
		private CareerObject _witchHunter;

		// Token: 0x040003B9 RID: 953
		private CareerObject _blackGrailKnight;

		// Token: 0x040003BA RID: 954
		private CareerObject _necrarch;

		// Token: 0x040003BB RID: 955
		private CareerObject _warriorPriestUlric;

		// Token: 0x040003BC RID: 956
		private CareerObject _imperialMagister;

		// Token: 0x040003BD RID: 957
		private CareerObject _waywatcher;

		// Token: 0x040003BE RID: 958
		private CareerObject _spellsinger;

		// Token: 0x040003BF RID: 959
		private CareerObject _warden;

		// Token: 0x040003C0 RID: 960
		private CareerObject _greyLord;

		// Token: 0x040003C1 RID: 961
		private CareerObject _knightOldWorld;

		// Token: 0x040003C2 RID: 962
		private CareerObject _ironbreaker;

		// Token: 0x040003C3 RID: 963
		private CareerObject _slayer;

		// Token: 0x040003C4 RID: 964
		private CareerObject _runelord;

		// Token: 0x040003C5 RID: 965
		private CareerObject _orcBoss;

		// Token: 0x040003C6 RID: 966
		private CareerObject _orcShaman;

		// Token: 0x020003F8 RID: 1016
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001157 RID: 4439
			public static CareerObject.ChargeFunction <0>__GrailDamselCareerCharge;

			// Token: 0x04001158 RID: 4440
			public static CareerObject.ChargeFunction <1>__BloodKnightCareerCharge;

			// Token: 0x04001159 RID: 4441
			public static CareerObject.ChargeFunction <2>__MinorVampireCareerCharge;

			// Token: 0x0400115A RID: 4442
			public static CareerObject.ChargeFunction <3>__WarriorPriestCareerCharge;

			// Token: 0x0400115B RID: 4443
			public static CareerObject.ChargeFunction <4>__WitchHunterCareerCharge;

			// Token: 0x0400115C RID: 4444
			public static CareerObject.ChargeFunction <5>__NecromancerCareerCharge;

			// Token: 0x0400115D RID: 4445
			public static CareerObject.ChargeFunction <6>__NecrarchCareerCharge;

			// Token: 0x0400115E RID: 4446
			public static CareerObject.ChargeFunction <7>__WarriorPriestUlricCharge;

			// Token: 0x0400115F RID: 4447
			public static CareerObject.ChargeFunction <8>__WaywatcherCareerCharge;

			// Token: 0x04001160 RID: 4448
			public static CareerObject.ChargeFunction <9>__SpellsingerCareerCharge;

			// Token: 0x04001161 RID: 4449
			public static CareerObject.ChargeFunction <10>__GreyLordCareerCharge;

			// Token: 0x04001162 RID: 4450
			public static CareerObject.ChargeFunction <11>__KnightOldWorldChargeSupplier;

			// Token: 0x04001163 RID: 4451
			public static CareerObject.ChargeFunction <12>__IronbreakerChargeSupplier;

			// Token: 0x04001164 RID: 4452
			public static CareerObject.ChargeFunction <13>__SlayerChargeSupplier;
		}
	}
}
