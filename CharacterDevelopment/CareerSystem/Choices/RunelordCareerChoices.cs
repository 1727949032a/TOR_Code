using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x0200014F RID: 335
	public class RunelordCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008DD RID: 2269 RVA: 0x00054561 File Offset: 0x00052761
		public RunelordCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0005456C File Offset: 0x0005276C
		protected override void RegisterAll()
		{
			this._runelorddRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RunelordRoot"));
			this._forgefireBurningKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forgefireBurningKeystone".UnderscoreFirstCharToUpper()));
			this._forgefireBurningPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forgefireBurningPassive1".UnderscoreFirstCharToUpper()));
			this._forgefireBurningPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forgefireBurningPassive2".UnderscoreFirstCharToUpper()));
			this._forgefireBurningPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forgefireBurningPassive3".UnderscoreFirstCharToUpper()));
			this._forgefireBurningPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forgefireBurningPassive4".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungniKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfThungniKeystone".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungniPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfThungniPassive1".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungniPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfThungniPassive2".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungniPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfThungniPassive3".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungniPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfThungniPassive4".UnderscoreFirstCharToUpper()));
			this._chiselAndHammerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_chiselAndHammerKeystone".UnderscoreFirstCharToUpper()));
			this._chiselAndHammerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_chiselAndHammerPassive1".UnderscoreFirstCharToUpper()));
			this._chiselAndHammerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_chiselAndHammerPassive2".UnderscoreFirstCharToUpper()));
			this._chiselAndHammerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_chiselAndHammerPassive3".UnderscoreFirstCharToUpper()));
			this._chiselAndHammerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_chiselAndHammerPassive4".UnderscoreFirstCharToUpper()));
			this._forHearthAndHomeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forHearthAndHomeKeystone".UnderscoreFirstCharToUpper()));
			this._forHearthAndHomePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forHearthAndHomePassive1".UnderscoreFirstCharToUpper()));
			this._forHearthAndHomePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forHearthAndHomePassive2".UnderscoreFirstCharToUpper()));
			this._forHearthAndHomePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forHearthAndHomePassive3".UnderscoreFirstCharToUpper()));
			this._forHearthAndHomePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forHearthAndHomePassive4".UnderscoreFirstCharToUpper()));
			this._stoneAndSteelKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_stoneAndSteelKeystone".UnderscoreFirstCharToUpper()));
			this._stoneAndSteelPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_stoneAndSteelPassive1".UnderscoreFirstCharToUpper()));
			this._stoneAndSteelPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_stoneAndSteelPassive2".UnderscoreFirstCharToUpper()));
			this._stoneAndSteelPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_stoneAndSteelPassive3".UnderscoreFirstCharToUpper()));
			this._stoneAndSteelPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_stoneAndSteelPassive4".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungniKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legacyOfGrungniKeystone".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungniPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legacyOfGrungniPassive1".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungniPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legacyOfGrungniPassive2".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungniPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legacyOfGrungniPassive3".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungniPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legacyOfGrungniPassive4".UnderscoreFirstCharToUpper()));
			this._anvilOfDoomKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_anvilOfDoomKeystone".UnderscoreFirstCharToUpper()));
			this._anvilOfDoomPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_anvilOfDoomPassive1".UnderscoreFirstCharToUpper()));
			this._anvilOfDoomPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_anvilOfDoomPassive2".UnderscoreFirstCharToUpper()));
			this._anvilOfDoomPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_anvilOfDoomPassive3".UnderscoreFirstCharToUpper()));
			this._anvilOfDoomPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_anvilOfDoomPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00054A88 File Offset: 0x00052C88
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject runelorddRoot = this._runelorddRoot;
			CareerObject careerID = this.CareerID;
			string text = "The runes are cast! By the Wisdom of Thungni, reduce the cooldown of the next 'Rune' ability by 15s, and empower all 'Rune' abilities for 5s. For every level of Smithing, Wisdom of Thungni's cooldown is reduced by 0.1s. (60s cooldown.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WisdomOfThungni";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Crafting }, 0.009f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			runelorddRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._forgefireBurningKeystone.Initialize(this.CareerID, "Wisdom of Thungi now applies to the next 'Rune' in the sequence at half efficency as well.", "ForgefireBurning", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject teachingsOfThungniKeystone = this._teachingsOfThungniKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Wisdom of Thungi also scales with Faith. Kills made by troops with a 'Rune' reduce its cooldown.";
			string text4 = "TeachingsOfThungni";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WisdomOfThungni";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.009f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			teachingsOfThungniKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject chiselAndHammerKeystone = this._chiselAndHammerKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Wisdom of Thungi also scales with Spellcraft. Radius of 'Rune' abilities is increased.";
			string text6 = "ChiselAndHammer";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WisdomOfThungni";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.009f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			chiselAndHammerKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			this._forHearthAndHomeKeystone.Initialize(this.CareerID, "The 'Rune' Heart and Home also provides +25% 'Physical' ranged damage.", "ForHearthAndHome", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject stoneAndSteelKeystone = this._stoneAndSteelKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "The 'Rune' Spellbreaker drains +50% more 'Winds of Magic'.";
			string text8 = "StoneAndSteel";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WisdomOfThungni";
			mutationObject.PropertyName = "CoolDown";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -((float)((int)originalValue) * 0.35f);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			stoneAndSteelKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			this._legacyOfGrungniKeystone.Initialize(this.CareerID, "The 'Rune' Oath and Steel applies 'Fire' damage to troops.", "LegacyOfGrungni", false, ChoiceType.Keystone, null, null);
			this._anvilOfDoomKeystone.Initialize(this.CareerID, "The 'Rune' Wrath and Ruin's damage increased by 0.05% per point in Spellcraft.", "AnvilOfDoom", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00054D64 File Offset: 0x00052F64
		protected override void InitializePassives()
		{
			this._forgefireBurningPassive1.Initialize(this.CareerID, "+1 charcoal from burning wood.", "ForgefireBurning", false, ChoiceType.Passive, null, null);
			this._forgefireBurningPassive2.Initialize(this.CareerID, "+1 ingot when forging metal.", "ForgefireBurning", false, ChoiceType.Passive, null, null);
			this._forgefireBurningPassive3.Initialize(this.CareerID, "-40% stamina cost for smithing. Stamina now regenerates while traveling.", "ForgefireBurning", false, ChoiceType.Passive, null, null);
			this._forgefireBurningPassive4.Initialize(this.CareerID, "Gain Faith experience when smelting/smithing.", "ForgefireBurning", false, ChoiceType.Passive, null, null);
			this._teachingsOfThungniPassive1.Initialize(this.CareerID, "-25% cost for 'Enchantments'.", "TeachingsOfThungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.EnchantmentCostReduction, true, null, false));
			this._teachingsOfThungniPassive2.Initialize(this.CareerID, "Crafting an equipment 'Rune' provides Smithing/Spellcraft experience.", "TeachingsOfThungni", false, ChoiceType.Passive, null, null);
			this._teachingsOfThungniPassive3.Initialize(this.CareerID, "+10% 'Ward Save' for troops affected by a 'Rune'.", "TeachingsOfThungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsHero && victim.Character.HasUnitRune()));
			this._teachingsOfThungniPassive4.Initialize(this.CareerID, "+25% party carrying capacity.", "TeachingsOfThungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.InventoryCapacity, true, null, false));
			this._chiselAndHammerPassive1.Initialize(this.CareerID, "+15% 'Physical' damage for troops affected by a 'Rune'.", "ChiselAndHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.Character.HasUnitRune() && victim.Character.Race != 0));
			this._chiselAndHammerPassive2.Initialize(this.CareerID, "Kills made with 'Rune' weapons provide Spellcraft experience.", "ChiselAndHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._chiselAndHammerPassive3.Initialize(this.CareerID, "+20% personal 'Rune' ability affect radius.", "ChiselAndHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.SpellRadius, true, null, false));
			this._chiselAndHammerPassive4.Initialize(this.CareerID, "-25% 'Oathgold' cost to upgrade 'Elite' troops.", "ChiselAndHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, (CharacterObject characterObject) => characterObject.IsEliteTroop(), false));
			this._forHearthAndHomePassive1.Initialize(this.CareerID, "+10% 'Ward Save' for troops affected by a 'Rune'.", "ForHearthAndHome", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => !victim.BelongsToMainParty() && victim.IsHero && victim.GetHero().CharacterObject.IsRunesmith()));
			this._forHearthAndHomePassive2.Initialize(this.CareerID, "+3 Hitpoints for every equipment 'Rune' to the wearer.", "ForHearthAndHome", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Special, false, null, false));
			this._forHearthAndHomePassive3.Initialize(this.CareerID, "For every troop affected by a 'Rune', the party gains +0.05 healing.", "ForHearthAndHome", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.05f, PassiveEffectType.Special, false, null, false));
			this._forHearthAndHomePassive4.Initialize(this.CareerID, "+10% duration of 'Rune' abilities. Points in Faith increases duration by 0.1%.", "ForHearthAndHome", false, ChoiceType.Passive, new List<CareerChoiceObject.MutationObject>(), null);
			this._stoneAndSteelPassive1.Initialize(this.CareerID, "+10% personal 'Magic Resistance'.", "StoneAndSteel", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			this._stoneAndSteelPassive2.Initialize(this.CareerID, "+10% 'Magic Resistance' for all troops.", "StoneAndSteel", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && victim.Character.Culture.StringId == "sturgia"));
			this._stoneAndSteelPassive3.Initialize(this.CareerID, "+25 personal Hitpoints.", "StoneAndSteel", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			this._stoneAndSteelPassive4.Initialize(this.CareerID, "When a 'Rune' ability is refreshed, gain +50% 'Magic' damage for 15s.", "StoneAndSteel", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			this._legacyOfGrungniPassive1.Initialize(this.CareerID, "Runesmith Guild provides more 'Oathgold' from delivered steel.", "LegacyOfGrungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._legacyOfGrungniPassive2.Initialize(this.CareerID, "Ironsmelters within Karaks provide +2 'Oathgold' daily.", "LegacyOfGrungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._legacyOfGrungniPassive3.Initialize(this.CareerID, "-33% cost to apply a 'Rune' to troops.", "LegacyOfGrungni", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._legacyOfGrungniPassive4.Initialize(this.CareerID, "Smithing levels increase personal range/radius of 'Rune' abilities by 0.005%.", "LegacyOfGrungni", false, ChoiceType.Passive, new List<CareerChoiceObject.MutationObject>(), null);
			this._anvilOfDoomPassive1.Initialize(this.CareerID, "+15% personal 'Magic' damage.", "AnvilOfDoom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 15f), AttackTypeMask.Spell, null));
			this._anvilOfDoomPassive2.Initialize(this.CareerID, "+5 'Oathgold' daily when an 'Anvil of Doom' is present.", "AnvilOfDoom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CustomResourceGain, false, delegate(CharacterObject x)
			{
				Hero heroObject = x.HeroObject;
				return heroObject != null && heroObject.PartyBelongedTo != null && x.HeroObject.PartyBelongedTo.HasAnvilOfDoom();
			}, false));
			this._anvilOfDoomPassive3.Initialize(this.CareerID, "-2% cooldown to your runes per Runesmith companion.", "AnvilOfDoom", false, ChoiceType.Passive, null, null);
			this._anvilOfDoomPassive4.Initialize(this.CareerID, "You can now place 2 Unit Runes per unit.", "AnvilOfDoom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000552D7 File Offset: 0x000534D7
		protected override void UnlockCareerBenefitsTier1()
		{
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x000552DA File Offset: 0x000534DA
		protected override void UnlockCareerBenefitsTier2()
		{
			Hero.MainHero.AddAttribute("Spellcaster");
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000552ED File Offset: 0x000534ED
		protected override void UnlockCareerBenefitsTier3()
		{
		}

		// Token: 0x04000652 RID: 1618
		private CareerChoiceObject _runelorddRoot;

		// Token: 0x04000653 RID: 1619
		private CareerChoiceObject _forgefireBurningPassive1;

		// Token: 0x04000654 RID: 1620
		private CareerChoiceObject _forgefireBurningPassive2;

		// Token: 0x04000655 RID: 1621
		private CareerChoiceObject _forgefireBurningPassive3;

		// Token: 0x04000656 RID: 1622
		private CareerChoiceObject _forgefireBurningPassive4;

		// Token: 0x04000657 RID: 1623
		private CareerChoiceObject _forgefireBurningKeystone;

		// Token: 0x04000658 RID: 1624
		private CareerChoiceObject _teachingsOfThungniPassive1;

		// Token: 0x04000659 RID: 1625
		private CareerChoiceObject _teachingsOfThungniPassive2;

		// Token: 0x0400065A RID: 1626
		private CareerChoiceObject _teachingsOfThungniPassive3;

		// Token: 0x0400065B RID: 1627
		private CareerChoiceObject _teachingsOfThungniPassive4;

		// Token: 0x0400065C RID: 1628
		private CareerChoiceObject _teachingsOfThungniKeystone;

		// Token: 0x0400065D RID: 1629
		private CareerChoiceObject _chiselAndHammerPassive1;

		// Token: 0x0400065E RID: 1630
		private CareerChoiceObject _chiselAndHammerPassive2;

		// Token: 0x0400065F RID: 1631
		private CareerChoiceObject _chiselAndHammerPassive3;

		// Token: 0x04000660 RID: 1632
		private CareerChoiceObject _chiselAndHammerPassive4;

		// Token: 0x04000661 RID: 1633
		private CareerChoiceObject _chiselAndHammerKeystone;

		// Token: 0x04000662 RID: 1634
		private CareerChoiceObject _forHearthAndHomeKeystone;

		// Token: 0x04000663 RID: 1635
		private CareerChoiceObject _forHearthAndHomePassive1;

		// Token: 0x04000664 RID: 1636
		private CareerChoiceObject _forHearthAndHomePassive2;

		// Token: 0x04000665 RID: 1637
		private CareerChoiceObject _forHearthAndHomePassive3;

		// Token: 0x04000666 RID: 1638
		private CareerChoiceObject _forHearthAndHomePassive4;

		// Token: 0x04000667 RID: 1639
		private CareerChoiceObject _stoneAndSteelKeystone;

		// Token: 0x04000668 RID: 1640
		private CareerChoiceObject _stoneAndSteelPassive1;

		// Token: 0x04000669 RID: 1641
		private CareerChoiceObject _stoneAndSteelPassive2;

		// Token: 0x0400066A RID: 1642
		private CareerChoiceObject _stoneAndSteelPassive3;

		// Token: 0x0400066B RID: 1643
		private CareerChoiceObject _stoneAndSteelPassive4;

		// Token: 0x0400066C RID: 1644
		private CareerChoiceObject _legacyOfGrungniKeystone;

		// Token: 0x0400066D RID: 1645
		private CareerChoiceObject _legacyOfGrungniPassive1;

		// Token: 0x0400066E RID: 1646
		private CareerChoiceObject _legacyOfGrungniPassive2;

		// Token: 0x0400066F RID: 1647
		private CareerChoiceObject _legacyOfGrungniPassive3;

		// Token: 0x04000670 RID: 1648
		private CareerChoiceObject _legacyOfGrungniPassive4;

		// Token: 0x04000671 RID: 1649
		private CareerChoiceObject _anvilOfDoomKeystone;

		// Token: 0x04000672 RID: 1650
		private CareerChoiceObject _anvilOfDoomPassive1;

		// Token: 0x04000673 RID: 1651
		private CareerChoiceObject _anvilOfDoomPassive2;

		// Token: 0x04000674 RID: 1652
		private CareerChoiceObject _anvilOfDoomPassive3;

		// Token: 0x04000675 RID: 1653
		private CareerChoiceObject _anvilOfDoomPassive4;
	}
}
