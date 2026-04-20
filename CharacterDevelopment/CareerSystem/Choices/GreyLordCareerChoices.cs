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
	// Token: 0x02000146 RID: 326
	public class GreyLordCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x0004B073 File Offset: 0x00049273
		public GreyLordCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0004B080 File Offset: 0x00049280
		protected override void RegisterAll()
		{
			this._greyLordRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GreyLordRoot"));
			this._caelithsWisdomPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_caelithsWisdomPassive1".UnderscoreFirstCharToUpper()));
			this._caelithsWisdomPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_caelithsWisdomPassive2".UnderscoreFirstCharToUpper()));
			this._caelithsWisdomPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_caelithsWisdomPassive3".UnderscoreFirstCharToUpper()));
			this._caelithsWisdomPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_caelithsWisdomPassive4".UnderscoreFirstCharToUpper()));
			this._caelithsWisdomKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_caelithsWisdomKeystone".UnderscoreFirstCharToUpper()));
			this._soulBindingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_soulBindingPassive1".UnderscoreFirstCharToUpper()));
			this._soulBindingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_soulBindingPassive2".UnderscoreFirstCharToUpper()));
			this._soulBindingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_soulBindingPassive3".UnderscoreFirstCharToUpper()));
			this._soulBindingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_soulBindingPassive4".UnderscoreFirstCharToUpper()));
			this._soulBindingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_soulBindingKeystone".UnderscoreFirstCharToUpper()));
			this._legendsOfMalokPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legendsOfMalokPassive1".UnderscoreFirstCharToUpper()));
			this._legendsOfMalokPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legendsOfMalokPassive2".UnderscoreFirstCharToUpper()));
			this._legendsOfMalokPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legendsOfMalokPassive3".UnderscoreFirstCharToUpper()));
			this._legendsOfMalokPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legendsOfMalokPassive4".UnderscoreFirstCharToUpper()));
			this._legendsOfMalokKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_legendsOfMalokKeystone".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagicPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unrestrictedMagicPassive1".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagicPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unrestrictedMagicPassive2".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagicPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unrestrictedMagicPassive3".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagicPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unrestrictedMagicPassive4".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagicKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unrestrictedMagicKeystone".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSapheryPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forbiddenScrollsOfSapheryPassive1".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSapheryPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forbiddenScrollsOfSapheryPassive2".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSapheryPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forbiddenScrollsOfSapheryPassive3".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSapheryPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forbiddenScrollsOfSapheryPassive4".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSapheryKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_forbiddenScrollsOfSapheryKeystone".UnderscoreFirstCharToUpper()));
			this._byAllMeansPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_byAllMeansPassive1".UnderscoreFirstCharToUpper()));
			this._byAllMeansPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_byAllMeansPassive2".UnderscoreFirstCharToUpper()));
			this._byAllMeansPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_byAllMeansPassive3".UnderscoreFirstCharToUpper()));
			this._byAllMeansPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_byAllMeansPassive4".UnderscoreFirstCharToUpper()));
			this._byAllMeansKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_byAllMeansKeystone".UnderscoreFirstCharToUpper()));
			this._secretOfFellfangPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secretOfFellfangPassive1".UnderscoreFirstCharToUpper()));
			this._secretOfFellfangPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secretOfFellfangPassive2".UnderscoreFirstCharToUpper()));
			this._secretOfFellfangPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secretOfFellfangPassive3".UnderscoreFirstCharToUpper()));
			this._secretOfFellfangPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secretOfFellfangPassive4".UnderscoreFirstCharToUpper()));
			this._secretOfFellfangKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secretOfFellfangKeystone".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0004B59C File Offset: 0x0004979C
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject greyLordRoot = this._greyLordRoot;
			CareerObject careerID = this.CareerID;
			string text = "These feeble-minded rabble can be put to good use! Call upon the forbidden arts of magical manipulation, to seep into the psyche of your lessers. Providing a 10% chance to turn them against one another with the ancient art of Mind Control! For every level of Spellcraft gain 0.06% success chance. (Ability is charged by dealing spell damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.000625f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			greyLordRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject caelithsWisdomKeystone = this._caelithsWisdomKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Mind control also scales with Leadership, gains +2 targets, can be charged by melee damage.";
			string text4 = "CaelithsWisdom";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.000625f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			caelithsWisdomKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject soulBindingKeystone = this._soulBindingKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Mind Control also scales with Medicine, and heals affected targets.";
			string text6 = "SoulBinding";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Medicine }, 0.000625f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			soulBindingKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject legendsOfMalokKeystone = this._legendsOfMalokKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Mind Control begins battle charged, and gains +15% success chance.";
			string text8 = "LegendsOfMalok";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.15f;
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			legendsOfMalokKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._unrestrictedMagicKeystone.Initialize(this.CareerID, "Mind Controled troops explode on death. Failing to control a troop now hurts them.", "UnrestrictedMagic", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject forbiddenScrollsOfSapheryKeystone = this._forbiddenScrollsOfSapheryKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Mind Control also scales with Charm, has its range doubled, and Companions help charge.";
			string text10 = "ForbiddenScrollsOfSaphery";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "MaxDistance";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Charm }, 0.000625f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			forbiddenScrollsOfSapheryKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject byAllMeansKeystone = this._byAllMeansKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Mind Control also scales with Roguery, and gains +10% success chance.";
			string text12 = "ByAllMeans";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "MindControl";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.000625f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			byAllMeansKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._secretOfFellfangKeystone.Initialize(this.CareerID, "Mind Control recharges +1 'Winds of Magic' per succesful target.", "SecretOfFellfang", false, ChoiceType.Passive, null, null);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0004B9E0 File Offset: 0x00049BE0
		protected override void InitializePassives()
		{
			this._caelithsWisdomPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "CaelithsWisdom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._caelithsWisdomPassive2.Initialize(this.CareerID, "+10% personal 'Fire Resistance'.", "CaelithsWisdom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Fire, 10f), AttackTypeMask.All, null));
			this._caelithsWisdomPassive3.Initialize(this.CareerID, "-25% wages for 'Cityborn' troops.", "CaelithsWisdom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => characterObject.IsEliteTroop() && characterObject.Culture.StringId == "eonir", false));
			this._caelithsWisdomPassive4.Initialize(this.CareerID, "+25% 'Fire Resistance' for 'Cityborn' troops.", "CaelithsWisdom", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Fire, 25f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsHero && victim.Character.Culture.StringId == "eonir"));
			this._soulBindingPassive1.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "SoulBinding", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._soulBindingPassive2.Initialize(this.CareerID, "+15% personal 'Spell' resistance.", "SoulBinding", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 15f), AttackTypeMask.All, null));
			this._soulBindingPassive3.Initialize(this.CareerID, "Wounded troops heal faster.", "SoulBinding", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._soulBindingPassive4.Initialize(this.CareerID, "+35% personal duration of 'Healing' spells if no 'Projectile' spells are equipped.", "SoulBinding", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.35f, PassiveEffectType.Special, false, null, false));
			this._legendsOfMalokPassive1.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "LegendsOfMalok", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._legendsOfMalokPassive2.Initialize(this.CareerID, "-20% 'Favor' cost for 'Cityborn' troop upgrades.", "LegendsOfMalok", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, (CharacterObject characterObject) => characterObject.IsEliteTroop(), false));
			this._legendsOfMalokPassive3.Initialize(this.CareerID, "+15% 'Fire' damage for all troops.", "LegendsOfMalok", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Fire, 15f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsHero && attacker.Character.IsEliteTroop() && attacker.Character.Culture.StringId == "eonir"));
			this._legendsOfMalokPassive4.Initialize(this.CareerID, "+50% personal spell radius if no 'Hex' spells are equipped.", "LegendsOfMalok", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.Special, false, null, false));
			this._unrestrictedMagicPassive1.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "UnrestrictedMagic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._unrestrictedMagicPassive2.Initialize(this.CareerID, "+20% personal spell radius.", "UnrestrictedMagic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.SpellRadius, true, null, false));
			this._unrestrictedMagicPassive3.Initialize(this.CareerID, "+20% 'Favor' gained from battles.", "UnrestrictedMagic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._unrestrictedMagicPassive4.Initialize(this.CareerID, "+150% damage for 'Projectile' spells if no 'Area of Effect' spell is equipped.", "UnrestrictedMagic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1.5f, PassiveEffectType.Special, false, null, false));
			this._forbiddenScrollsOfSapheryPassive1.Initialize(this.CareerID, "+0.5 personal 'Winds of Magic' recharge rate.", "ForbiddenScrollsOfSaphery", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.WindsRegeneration, false, null, false));
			this._forbiddenScrollsOfSapheryPassive2.Initialize(this.CareerID, "+20% duration of 'Hex' spells.", "ForbiddenScrollsOfSaphery", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.DebuffDuration, true, null, false));
			this._forbiddenScrollsOfSapheryPassive3.Initialize(this.CareerID, "-1% cost for 'Enchantments' per known spell.", "ForbiddenScrollsOfSaphery", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-1f, PassiveEffectType.Special, false, null, false));
			this._forbiddenScrollsOfSapheryPassive4.Initialize(this.CareerID, "+50% duration of 'Hex' spells if no 'Healing' spells are equipped.", "ForbiddenScrollsOfSaphery", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.Special, false, null, false));
			this._byAllMeansPassive1.Initialize(this.CareerID, "+20% personal 'Ward Save' if armour weight does not exceed 11.", "ByAllMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 20f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackmask) => victim.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(victim, 11f, true)));
			this._byAllMeansPassive2.Initialize(this.CareerID, "+5% personal 'Lightning' spell damage.", "ByAllMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Lightning, 5f), AttackTypeMask.Spell, null));
			this._byAllMeansPassive3.Initialize(this.CareerID, "+5% personal 'Magic' spell damage.", "ByAllMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, null));
			this._byAllMeansPassive4.Initialize(this.CareerID, "+100% duration of 'Vortex' and 'Area of Effect' spells if no 'Augment' spells are equipped.", "ByAllMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
			this._secretOfFellfangPassive1.Initialize(this.CareerID, "+50% personal spell cooldown reduction if less than 11 spells are equipped.", "SecretOfFellfang", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(11f, PassiveEffectType.Special, false, null, false));
			this._secretOfFellfangPassive2.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "SecretOfFellfang", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._secretOfFellfangPassive3.Initialize(this.CareerID, "30% of your max 'Winds of Magic' capacity is restored after battle.", "SecretOfFellfang", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
			this._secretOfFellfangPassive4.Initialize(this.CareerID, "+10% personal 'Fire' spell damage.", "SecretOfFellfang", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Fire, 10f), AttackTypeMask.Spell, null));
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0004BFA3 File Offset: 0x0004A1A3
		protected override void UnlockCareerBenefitsTier2()
		{
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0004BFA6 File Offset: 0x0004A1A6
		protected override void UnlockCareerBenefitsTier3()
		{
			Hero.MainHero.AddKnownLore("DarkMagic");
		}

		// Token: 0x0400050E RID: 1294
		private CareerChoiceObject _greyLordRoot;

		// Token: 0x0400050F RID: 1295
		private CareerChoiceObject _caelithsWisdomPassive1;

		// Token: 0x04000510 RID: 1296
		private CareerChoiceObject _caelithsWisdomPassive2;

		// Token: 0x04000511 RID: 1297
		private CareerChoiceObject _caelithsWisdomPassive3;

		// Token: 0x04000512 RID: 1298
		private CareerChoiceObject _caelithsWisdomPassive4;

		// Token: 0x04000513 RID: 1299
		private CareerChoiceObject _caelithsWisdomKeystone;

		// Token: 0x04000514 RID: 1300
		private CareerChoiceObject _soulBindingPassive1;

		// Token: 0x04000515 RID: 1301
		private CareerChoiceObject _soulBindingPassive2;

		// Token: 0x04000516 RID: 1302
		private CareerChoiceObject _soulBindingPassive3;

		// Token: 0x04000517 RID: 1303
		private CareerChoiceObject _soulBindingPassive4;

		// Token: 0x04000518 RID: 1304
		private CareerChoiceObject _soulBindingKeystone;

		// Token: 0x04000519 RID: 1305
		private CareerChoiceObject _legendsOfMalokPassive1;

		// Token: 0x0400051A RID: 1306
		private CareerChoiceObject _legendsOfMalokPassive2;

		// Token: 0x0400051B RID: 1307
		private CareerChoiceObject _legendsOfMalokPassive3;

		// Token: 0x0400051C RID: 1308
		private CareerChoiceObject _legendsOfMalokPassive4;

		// Token: 0x0400051D RID: 1309
		private CareerChoiceObject _legendsOfMalokKeystone;

		// Token: 0x0400051E RID: 1310
		private CareerChoiceObject _unrestrictedMagicPassive1;

		// Token: 0x0400051F RID: 1311
		private CareerChoiceObject _unrestrictedMagicPassive2;

		// Token: 0x04000520 RID: 1312
		private CareerChoiceObject _unrestrictedMagicPassive3;

		// Token: 0x04000521 RID: 1313
		private CareerChoiceObject _unrestrictedMagicPassive4;

		// Token: 0x04000522 RID: 1314
		private CareerChoiceObject _unrestrictedMagicKeystone;

		// Token: 0x04000523 RID: 1315
		private CareerChoiceObject _forbiddenScrollsOfSapheryPassive1;

		// Token: 0x04000524 RID: 1316
		private CareerChoiceObject _forbiddenScrollsOfSapheryPassive2;

		// Token: 0x04000525 RID: 1317
		private CareerChoiceObject _forbiddenScrollsOfSapheryPassive3;

		// Token: 0x04000526 RID: 1318
		private CareerChoiceObject _forbiddenScrollsOfSapheryPassive4;

		// Token: 0x04000527 RID: 1319
		private CareerChoiceObject _forbiddenScrollsOfSapheryKeystone;

		// Token: 0x04000528 RID: 1320
		private CareerChoiceObject _byAllMeansPassive1;

		// Token: 0x04000529 RID: 1321
		private CareerChoiceObject _byAllMeansPassive2;

		// Token: 0x0400052A RID: 1322
		private CareerChoiceObject _byAllMeansPassive3;

		// Token: 0x0400052B RID: 1323
		private CareerChoiceObject _byAllMeansPassive4;

		// Token: 0x0400052C RID: 1324
		private CareerChoiceObject _byAllMeansKeystone;

		// Token: 0x0400052D RID: 1325
		private CareerChoiceObject _secretOfFellfangPassive1;

		// Token: 0x0400052E RID: 1326
		private CareerChoiceObject _secretOfFellfangPassive2;

		// Token: 0x0400052F RID: 1327
		private CareerChoiceObject _secretOfFellfangPassive3;

		// Token: 0x04000530 RID: 1328
		private CareerChoiceObject _secretOfFellfangPassive4;

		// Token: 0x04000531 RID: 1329
		private CareerChoiceObject _secretOfFellfangKeystone;
	}
}
