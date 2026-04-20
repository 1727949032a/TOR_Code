using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000156 RID: 342
	public class WaywatcherCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x06000905 RID: 2309 RVA: 0x0005B97D File Offset: 0x00059B7D
		public WaywatcherCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0005B988 File Offset: 0x00059B88
		protected override void RegisterAll()
		{
			this._wayWatcherRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wayWatcherRoot".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoodsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_protectorOfTheWoodsKeystone".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoodsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_protectorOfTheWoodsPassive1".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoodsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_protectorOfTheWoodsPassive2".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoodsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_protectorOfTheWoodsPassive3".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoodsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_protectorOfTheWoodsPassive4".UnderscoreFirstCharToUpper()));
			this._pathfinderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathfinderKeystone".UnderscoreFirstCharToUpper()));
			this._pathfinderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathfinderPassive1".UnderscoreFirstCharToUpper()));
			this._pathfinderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathfinderPassive2".UnderscoreFirstCharToUpper()));
			this._pathfinderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathfinderPassive3".UnderscoreFirstCharToUpper()));
			this._pathfinderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathfinderPassive4".UnderscoreFirstCharToUpper()));
			this._forestStalkerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forestStalkerKeystone".UnderscoreFirstCharToUpper()));
			this._forestStalkerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forestStalkerPassive1".UnderscoreFirstCharToUpper()));
			this._forestStalkerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forestStalkerPassive2".UnderscoreFirstCharToUpper()));
			this._forestStalkerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forestStalkerPassive3".UnderscoreFirstCharToUpper()));
			this._forestStalkerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forestStalkerPassive4".UnderscoreFirstCharToUpper()));
			this._hailOfArrowsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hailOfArrowsKeystone".UnderscoreFirstCharToUpper()));
			this._hailOfArrowsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hailOfArrowsPassive1".UnderscoreFirstCharToUpper()));
			this._hailOfArrowsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hailOfArrowsPassive2".UnderscoreFirstCharToUpper()));
			this._hailOfArrowsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hailOfArrowsPassive3".UnderscoreFirstCharToUpper()));
			this._hailOfArrowsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hailOfArrowsPassive4".UnderscoreFirstCharToUpper()));
			this._hawkeyedKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hawkeyedKeystone".UnderscoreFirstCharToUpper()));
			this._hawkeyedPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hawkeyedPassive1".UnderscoreFirstCharToUpper()));
			this._hawkeyedPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hawkeyedPassive2".UnderscoreFirstCharToUpper()));
			this._hawkeyedPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hawkeyedPassive3".UnderscoreFirstCharToUpper()));
			this._hawkeyedPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hawkeyedPassive4".UnderscoreFirstCharToUpper()));
			this._starfireEssenceKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_starfireEssenceKeystone".UnderscoreFirstCharToUpper()));
			this._starfireEssencePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_starfireEssencePassive1".UnderscoreFirstCharToUpper()));
			this._starfireEssencePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_starfireEssencePassive2".UnderscoreFirstCharToUpper()));
			this._starfireEssencePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_starfireEssencePassive3".UnderscoreFirstCharToUpper()));
			this._starfireEssencePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_starfireEssencePassive4".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunterKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_eyeOfTheHunterKeystone".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunterPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_eyeOfTheHunterPassive1".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunterPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_eyeOfTheHunterPassive2".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunterPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_eyeOfTheHunterPassive3".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunterPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_eyeOfTheHunterPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0005BEA8 File Offset: 0x0005A0A8
		protected override void InitializeKeyStones()
		{
			this._wayWatcherRoot.Initialize(this.CareerID, "Soon, the Lumberfoots shall regret their trespass! Fire a Lethal Shot, with deadly precision! +50% 'Physical' damage to your next shot. Every 'Keystone' career perk unlocked increases arrows affected by Lethal Shot by +1, but decreases its recharge rate. (Ability is charged by dealing 'Physical' damage with bows.)", null, true, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._protectorOfTheWoodsKeystone.Initialize(this.CareerID, "Lethal Shot can be used on battle start, reduces required damage to use, and affects +1 shot.", "ProtectorOfTheWoods", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._pathfinderKeystone.Initialize(this.CareerID, "Lethal Shot applies 'Hagbane' poison that slows enemies. Melee attacks also charge ability.", "Pathfinder", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._forestStalkerKeystone.Initialize(this.CareerID, "+50% 'Physical' damage to Lethal Shot when in stealth. Troop damage also charge ability.", "ForestStalker", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._hailOfArrowsKeystone.Initialize(this.CareerID, "Lethal Shot splits into 5 arrows, and gives +25% reload speed.", "HailOfArrows", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._hawkeyedKeystone.Initialize(this.CareerID, "Lethal Shot pierces through enemies, gains +20% missile speed, and +15% 'Magic' damage.", "Hawkeyed", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._starfireEssenceKeystone.Initialize(this.CareerID, "Lethal Shot pierces shields and gains +25 'Armour Penetration'.", "StarfireEssence", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._eyeOfTheHunterKeystone.Initialize(this.CareerID, "-2 arrows affected by Lethal Shot. Remaining arrows become imbued with 'Moonfire Explosion'.", "EyeOfTheHunter", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0005BFD4 File Offset: 0x0005A1D4
		protected override void InitializePassives()
		{
			this._protectorOfTheWoodsPassive1.Initialize(this.CareerID, "+10% personal ranged 'Physical' damage.", "ProtectorOfTheWoods", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, null));
			this._protectorOfTheWoodsPassive2.Initialize(this.CareerID, "+3 arrows per quiver you have equipped.", "ProtectorOfTheWoods", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Ammo, false, null, false));
			this._protectorOfTheWoodsPassive3.Initialize(this.CareerID, "-20% gold wages for 'Ranged' troops.", "ProtectorOfTheWoods", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.IsRanged, false));
			this._protectorOfTheWoodsPassive4.Initialize(this.CareerID, "-15% personal accuracy penalty when moving.", "ProtectorOfTheWoods", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.RangedMovementPenalty, true, null, false));
			this._pathfinderPassive1.Initialize(this.CareerID, "+20% spotting range of party on campaign map.", "Pathfinder", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartySpottingRange, true, null, false));
			this._pathfinderPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "Pathfinder", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._pathfinderPassive3.Initialize(this.CareerID, "Party is no longer affected by snow movement penalties.", "Pathfinder", false, ChoiceType.Passive, null, null);
			this._pathfinderPassive4.Initialize(this.CareerID, "Once per day, go out on a hunt.", "Pathfinder", false, ChoiceType.Passive, null, null);
			this._forestStalkerPassive1.Initialize(this.CareerID, "Can now perform 'Stealth' attacks with bows.", "ForestStalker", false, ChoiceType.Passive, null, null);
			this._forestStalkerPassive2.Initialize(this.CareerID, "+20% personal 'Physical' ranged resistance.", "ForestStalker", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Ranged, null));
			this._forestStalkerPassive3.Initialize(this.CareerID, "{EFFECT_VALUE}% increased Stealth Bonus", "ForestStalker", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.StealthBonus, true, null, false));
			this._forestStalkerPassive4.Initialize(this.CareerID, "-20% weight of equipped gear.", "ForestStalker", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.EquipmentWeightReduction, true, null, false));
			this._hailOfArrowsPassive1.Initialize(this.CareerID, "+6 arrows per quiver you have equipped.", "HailOfArrows", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(6f, PassiveEffectType.Ammo, false, null, false));
			this._hailOfArrowsPassive2.Initialize(this.CareerID, "+25 experience daily for 'Ranged' troops.", "HailOfArrows", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._hailOfArrowsPassive3.Initialize(this.CareerID, "You are no longer staggered by ranged damage.", "HailOfArrows", false, ChoiceType.Passive, null, null);
			this._hailOfArrowsPassive4.Initialize(this.CareerID, "Troops affected by 'Swiftshiver Shards', gain +25% reload speed.", "HailOfArrows", false, ChoiceType.Passive, null, null);
			this._hawkeyedPassive1.Initialize(this.CareerID, "-20% weight of equipped gear.", "Hawkeyed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.EquipmentWeightReduction, true, null, false));
			this._hawkeyedPassive2.Initialize(this.CareerID, "Headshots charge Lethal Shot twice as fast as regular shots.", "Hawkeyed", false, ChoiceType.Passive, null, null);
			this._hawkeyedPassive3.Initialize(this.CareerID, "+20% personal ranged accuracy.", "Hawkeyed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.AccuracyPenalty, true, null, false));
			this._hawkeyedPassive4.Initialize(this.CareerID, "+20% personal ranged 'Physical' damage against mounted enemies and monsters.", "Hawkeyed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Ranged && (victim.Character as CharacterObject).IsLargeTarget()));
			this._starfireEssencePassive1.Initialize(this.CareerID, "+10% personal ranged 'Fire' damage.", "StarfireEssence", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Fire, 10f), AttackTypeMask.Ranged, null));
			this._starfireEssencePassive2.Initialize(this.CareerID, "+15% personal swing speed.", "StarfireEssence", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SwingSpeed, true, null, false));
			this._starfireEssencePassive3.Initialize(this.CareerID, "Troops equipped with 'Starfire Shafts', applies 'Fire Vulnerability' to enemies.", "StarfireEssence", false, ChoiceType.Passive, null, null);
			this._starfireEssencePassive4.Initialize(this.CareerID, "Your normal arrows now penetrate shields.", "StarfireEssence", false, ChoiceType.Passive, null, null);
			this._eyeOfTheHunterPassive1.Initialize(this.CareerID, "+3 arrows per quiver you have equipped.", "EyeOfTheHunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Ammo, false, null, false));
			this._eyeOfTheHunterPassive2.Initialize(this.CareerID, "-20% weight of equipped gear.", "EyeOfTheHunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.EquipmentWeightReduction, true, null, false));
			this._eyeOfTheHunterPassive3.Initialize(this.CareerID, "+50 Bow skill for 'Elven' ranged troops.", "EyeOfTheHunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, "Bow", (CharacterObject characterObject) => characterObject.IsElf() && characterObject.IsRanged));
			this._eyeOfTheHunterPassive4.Initialize(this.CareerID, "Roguery skill allows your attacks to reduce an enemies armour up to 60%.", "EyeOfTheHunter", false, ChoiceType.Passive, null, null);
		}

		// Token: 0x0400074E RID: 1870
		private CareerChoiceObject _wayWatcherRoot;

		// Token: 0x0400074F RID: 1871
		private CareerChoiceObject _protectorOfTheWoodsKeystone;

		// Token: 0x04000750 RID: 1872
		private CareerChoiceObject _protectorOfTheWoodsPassive1;

		// Token: 0x04000751 RID: 1873
		private CareerChoiceObject _protectorOfTheWoodsPassive2;

		// Token: 0x04000752 RID: 1874
		private CareerChoiceObject _protectorOfTheWoodsPassive3;

		// Token: 0x04000753 RID: 1875
		private CareerChoiceObject _protectorOfTheWoodsPassive4;

		// Token: 0x04000754 RID: 1876
		private CareerChoiceObject _pathfinderKeystone;

		// Token: 0x04000755 RID: 1877
		private CareerChoiceObject _pathfinderPassive1;

		// Token: 0x04000756 RID: 1878
		private CareerChoiceObject _pathfinderPassive2;

		// Token: 0x04000757 RID: 1879
		private CareerChoiceObject _pathfinderPassive3;

		// Token: 0x04000758 RID: 1880
		private CareerChoiceObject _pathfinderPassive4;

		// Token: 0x04000759 RID: 1881
		private CareerChoiceObject _forestStalkerKeystone;

		// Token: 0x0400075A RID: 1882
		private CareerChoiceObject _forestStalkerPassive1;

		// Token: 0x0400075B RID: 1883
		private CareerChoiceObject _forestStalkerPassive2;

		// Token: 0x0400075C RID: 1884
		private CareerChoiceObject _forestStalkerPassive3;

		// Token: 0x0400075D RID: 1885
		private CareerChoiceObject _forestStalkerPassive4;

		// Token: 0x0400075E RID: 1886
		private CareerChoiceObject _hailOfArrowsKeystone;

		// Token: 0x0400075F RID: 1887
		private CareerChoiceObject _hailOfArrowsPassive1;

		// Token: 0x04000760 RID: 1888
		private CareerChoiceObject _hailOfArrowsPassive2;

		// Token: 0x04000761 RID: 1889
		private CareerChoiceObject _hailOfArrowsPassive3;

		// Token: 0x04000762 RID: 1890
		private CareerChoiceObject _hailOfArrowsPassive4;

		// Token: 0x04000763 RID: 1891
		private CareerChoiceObject _hawkeyedKeystone;

		// Token: 0x04000764 RID: 1892
		private CareerChoiceObject _hawkeyedPassive1;

		// Token: 0x04000765 RID: 1893
		private CareerChoiceObject _hawkeyedPassive2;

		// Token: 0x04000766 RID: 1894
		private CareerChoiceObject _hawkeyedPassive3;

		// Token: 0x04000767 RID: 1895
		private CareerChoiceObject _hawkeyedPassive4;

		// Token: 0x04000768 RID: 1896
		private CareerChoiceObject _starfireEssenceKeystone;

		// Token: 0x04000769 RID: 1897
		private CareerChoiceObject _starfireEssencePassive1;

		// Token: 0x0400076A RID: 1898
		private CareerChoiceObject _starfireEssencePassive2;

		// Token: 0x0400076B RID: 1899
		private CareerChoiceObject _starfireEssencePassive3;

		// Token: 0x0400076C RID: 1900
		private CareerChoiceObject _starfireEssencePassive4;

		// Token: 0x0400076D RID: 1901
		private CareerChoiceObject _eyeOfTheHunterKeystone;

		// Token: 0x0400076E RID: 1902
		private CareerChoiceObject _eyeOfTheHunterPassive1;

		// Token: 0x0400076F RID: 1903
		private CareerChoiceObject _eyeOfTheHunterPassive2;

		// Token: 0x04000770 RID: 1904
		private CareerChoiceObject _eyeOfTheHunterPassive3;

		// Token: 0x04000771 RID: 1905
		private CareerChoiceObject _eyeOfTheHunterPassive4;
	}
}
