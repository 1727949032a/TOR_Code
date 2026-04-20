using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000151 RID: 337
	public class SpellsingerCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x00056226 File Offset: 0x00054426
		public SpellsingerCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00056230 File Offset: 0x00054430
		protected override void RegisterAll()
		{
			this._spellSingerRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SpellSingerRoot"));
			this._pathShapingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PathShapingKeystone"));
			this._pathShapingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PathShapingPassive1"));
			this._pathShapingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PathShapingPassive2"));
			this._pathShapingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PathShapingPassive3"));
			this._pathShapingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PathShapingPassive4"));
			this._treeSingingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TreeSingingKeystone"));
			this._treeSingingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TreeSingingPassive1"));
			this._treeSingingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TreeSingingPassive2"));
			this._treeSingingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TreeSingingPassive3"));
			this._treeSingingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TreeSingingPassive4"));
			this._vitalSurgeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VitalSurgeKeystone"));
			this._vitalSurgePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VitalSurgePassive1"));
			this._vitalSurgePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VitalSurgePassive2"));
			this._vitalSurgePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VitalSurgePassive3"));
			this._vitalSurgePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VitalSurgePassive4"));
			this._heartOfTheTreeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeartOfTheTreeKeystone"));
			this._heartOfTheTreePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeartOfTheTreePassive1"));
			this._heartOfTheTreePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeartOfTheTreePassive2"));
			this._heartOfTheTreePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeartOfTheTreePassive3"));
			this._heartOfTheTreePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeartOfTheTreePassive4"));
			this._arielsBlessingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArielsBlessingKeystone"));
			this._arielsBlessingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArielsBlessingPassive1"));
			this._arielsBlessingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArielsBlessingPassive2"));
			this._arielsBlessingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArielsBlessingPassive3"));
			this._arielsBlessingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArielsBlessingPassive4"));
			this._magicOfAthelLorenKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MagicOfAthelLorenKeystone"));
			this._magicOfAthelLorenPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MagicOfAthelLorenPassive1"));
			this._magicOfAthelLorenPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MagicOfAthelLorenPassive2"));
			this._magicOfAthelLorenPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MagicOfAthelLorenPassive3"));
			this._magicOfAthelLorenPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MagicOfAthelLorenPassive4"));
			this._furyOfTheForestKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FuryOfTheForestKeystone"));
			this._furyOfTheForestPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FuryOfTheForestPassive1"));
			this._furyOfTheForestPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FuryOfTheForestPassive2"));
			this._furyOfTheForestPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FuryOfTheForestPassive3"));
			this._furyOfTheForestPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FuryOfTheForestPassive4"));
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0005669C File Offset: 0x0005489C
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject spellSingerRoot = this._spellSingerRoot;
			CareerObject careerID = this.CareerID;
			string text = "The forests are restless! Chant an ancient litany, to bring forth the Wrath of the Wood, summoning Dryads to your aid! For every level of Spellcraft, gain 0.05% chance of an additional Dryad being summoned. (Ability is charged by dealing 'Spell' damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			spellSingerRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject pathShapingKeystone = this._pathShapingKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Wrath of the Wood also scales with Scouting, and buffs 'Forest Spirits' move speed by +10%.";
			string text4 = "PathShaping";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Scouting }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			pathShapingKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._treeSingingKeystone.Initialize(this.CareerID, "Wrath of the Wood charges twice as fast, and summons +2 more Dryads.", "TreeSinging", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject vitalSurgeKeystone = this._vitalSurgeKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Wrath of the Wood also scales with Medicine. Companions heal per summoned Dryad.";
			string text6 = "VitalSurge";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Medicine }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			vitalSurgeKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject heartOfTheTreeKeystone = this._heartOfTheTreeKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Wrath of the Wood also scales with Leadership, and 'Tree Spirit' troops charge ability.";
			string text8 = "HeartOfTheTree";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			heartOfTheTreeKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject arielsBlessingKeystone = this._arielsBlessingKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Wrath of the Woods also scales with Faith, and can be cast immediately on battle start.";
			string text10 = "ArielsBlessing";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			arielsBlessingKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			this._magicOfAthelLorenKeystone.Initialize(this.CareerID, "Wrath of the Woods Lets kills made by Dryads to recharge 0.5 of your 'Winds of Magic' for 10s.", "MagicOfAthelLoren", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject furyOfTheForestKeystone = this._furyOfTheForestKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Wrath of the Woods summons +1 Treeman. 10 Dryads instead if used during a mission.";
			string text12 = "FuryOfTheForest";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "WrathOfTheWood";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "summon_treeman" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			furyOfTheForestKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00056A64 File Offset: 0x00054C64
		protected override void InitializePassives()
		{
			this._pathShapingPassive1.Initialize(this.CareerID, "+1 party move speed on campaign map.", "PathShaping", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._pathShapingPassive2.Initialize(this.CareerID, "-10% gold wages for 'Elven' troops.", "PathShaping", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => characterObject.IsElf(), false));
			this._pathShapingPassive3.Initialize(this.CareerID, "+20% spotting range of party on campaign map.", "PathShaping", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartySpottingRange, true, null, false));
			this._pathShapingPassive4.Initialize(this.CareerID, "+15% personal 'Ward Save' if armour weight does not exceed 15.", "PathShaping", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 15f), AttackTypeMask.All, null));
			this._treeSingingPassive1.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "TreeSinging", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._treeSingingPassive2.Initialize(this.CareerID, "+15 'Harmony' daily.", "TreeSinging", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.CustomResourceGain, false, null, false));
			this._treeSingingPassive3.Initialize(this.CareerID, "-10% 'Harmony' upkeep for Dryads.", "TreeSinging", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => characterObject.StringId == "tor_we_dryad", false));
			this._treeSingingPassive4.Initialize(this.CareerID, "Increase party size by +3 per known spell.", "TreeSinging", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Special, false, null, false));
			this._vitalSurgePassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "VitalSurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._vitalSurgePassive2.Initialize(this.CareerID, "Wounded troops heal faster.", "VitalSurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._vitalSurgePassive3.Initialize(this.CareerID, "+20% duration for 'Augment' and 'Healing' spells.", "VitalSurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.BuffDuration, true, null, false));
			this._vitalSurgePassive4.Initialize(this.CareerID, "Personal healing rate increased by +2.", "VitalSurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._heartOfTheTreePassive1.Initialize(this.CareerID, "+15% 'Physical' melee damage for 'Tree Spirit' troops.", "HeartOfTheTree", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.Character.Culture.StringId == "battania" && !(attacker.Character as CharacterObject).IsElf()));
			this._heartOfTheTreePassive2.Initialize(this.CareerID, "+15% 'Ward Save' for Dryads.", "HeartOfTheTree", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && victim.Character.StringId == "tor_we_dryad"));
			this._heartOfTheTreePassive3.Initialize(this.CareerID, "-15% 'Harmony' upkeep for 'Tree Spirit' troops.", "HeartOfTheTree", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => characterObject.Culture.StringId == "battania" && !characterObject.IsElf(), false));
			this._heartOfTheTreePassive4.Initialize(this.CareerID, "+0.5 personal 'Winds of Magic' capacity, per 'Tree Spirit' troop.", "HeartOfTheTree", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.Special, false, null, false));
			this._arielsBlessingPassive1.Initialize(this.CareerID, "+10% personal 'Magic' melee damage.", "ArielsBlessing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Melee, null));
			this._arielsBlessingPassive2.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "ArielsBlessing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._arielsBlessingPassive3.Initialize(this.CareerID, "+15 'Forest Harmony' daily when under 'Isha's Blessing'.", "ArielsBlessing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			this._arielsBlessingPassive4.Initialize(this.CareerID, "+15% personal radius for spells.", "ArielsBlessing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SpellRadius, true, null, false));
			this._magicOfAthelLorenPassive1.Initialize(this.CareerID, "+5% personal 'Spell' damage.", "MagicOfAthelLoren", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, null));
			this._magicOfAthelLorenPassive2.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "MagicOfAthelLoren", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._magicOfAthelLorenPassive3.Initialize(this.CareerID, "'Tree Spirit' troops are not affected by friendly fire.", "MagicOfAthelLoren", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 100f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Spell && attacker.Character.Culture.StringId == "battania" && !(attacker.Character as CharacterObject).IsElf()));
			this._magicOfAthelLorenPassive4.Initialize(this.CareerID, "+20% duration for 'Hex' spells.", "MagicOfAthelLoren", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.DebuffDuration, true, null, false));
			this._furyOfTheForestPassive1.Initialize(this.CareerID, "+10% 'Spell' damage for all Companions if one of them is a Darkweaver.", "FuryOfTheForest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, true, null, false));
			this._furyOfTheForestPassive2.Initialize(this.CareerID, "+15% 'Ward Save' for all Companions if one of them is a Highweaver.", "FuryOfTheForest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, true, null, false));
			this._furyOfTheForestPassive3.Initialize(this.CareerID, "-20% 'Harmony' upkeep for Treemen.", "FuryOfTheForest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => characterObject.StringId.Contains("treeman"), false));
			this._furyOfTheForestPassive4.Initialize(this.CareerID, "+25% personal spell cooldown reduction.", "FuryOfTheForest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.WindsCooldownReduction, true, null, false));
		}

		// Token: 0x0400069A RID: 1690
		private CareerChoiceObject _spellSingerRoot;

		// Token: 0x0400069B RID: 1691
		private CareerChoiceObject _pathShapingKeystone;

		// Token: 0x0400069C RID: 1692
		private CareerChoiceObject _pathShapingPassive1;

		// Token: 0x0400069D RID: 1693
		private CareerChoiceObject _pathShapingPassive2;

		// Token: 0x0400069E RID: 1694
		private CareerChoiceObject _pathShapingPassive3;

		// Token: 0x0400069F RID: 1695
		private CareerChoiceObject _pathShapingPassive4;

		// Token: 0x040006A0 RID: 1696
		private CareerChoiceObject _treeSingingKeystone;

		// Token: 0x040006A1 RID: 1697
		private CareerChoiceObject _treeSingingPassive1;

		// Token: 0x040006A2 RID: 1698
		private CareerChoiceObject _treeSingingPassive2;

		// Token: 0x040006A3 RID: 1699
		private CareerChoiceObject _treeSingingPassive3;

		// Token: 0x040006A4 RID: 1700
		private CareerChoiceObject _treeSingingPassive4;

		// Token: 0x040006A5 RID: 1701
		private CareerChoiceObject _vitalSurgeKeystone;

		// Token: 0x040006A6 RID: 1702
		private CareerChoiceObject _vitalSurgePassive1;

		// Token: 0x040006A7 RID: 1703
		private CareerChoiceObject _vitalSurgePassive2;

		// Token: 0x040006A8 RID: 1704
		private CareerChoiceObject _vitalSurgePassive3;

		// Token: 0x040006A9 RID: 1705
		private CareerChoiceObject _vitalSurgePassive4;

		// Token: 0x040006AA RID: 1706
		private CareerChoiceObject _heartOfTheTreeKeystone;

		// Token: 0x040006AB RID: 1707
		private CareerChoiceObject _heartOfTheTreePassive1;

		// Token: 0x040006AC RID: 1708
		private CareerChoiceObject _heartOfTheTreePassive2;

		// Token: 0x040006AD RID: 1709
		private CareerChoiceObject _heartOfTheTreePassive3;

		// Token: 0x040006AE RID: 1710
		private CareerChoiceObject _heartOfTheTreePassive4;

		// Token: 0x040006AF RID: 1711
		private CareerChoiceObject _arielsBlessingKeystone;

		// Token: 0x040006B0 RID: 1712
		private CareerChoiceObject _arielsBlessingPassive1;

		// Token: 0x040006B1 RID: 1713
		private CareerChoiceObject _arielsBlessingPassive2;

		// Token: 0x040006B2 RID: 1714
		private CareerChoiceObject _arielsBlessingPassive3;

		// Token: 0x040006B3 RID: 1715
		private CareerChoiceObject _arielsBlessingPassive4;

		// Token: 0x040006B4 RID: 1716
		private CareerChoiceObject _magicOfAthelLorenKeystone;

		// Token: 0x040006B5 RID: 1717
		private CareerChoiceObject _magicOfAthelLorenPassive1;

		// Token: 0x040006B6 RID: 1718
		private CareerChoiceObject _magicOfAthelLorenPassive2;

		// Token: 0x040006B7 RID: 1719
		private CareerChoiceObject _magicOfAthelLorenPassive3;

		// Token: 0x040006B8 RID: 1720
		private CareerChoiceObject _magicOfAthelLorenPassive4;

		// Token: 0x040006B9 RID: 1721
		private CareerChoiceObject _furyOfTheForestKeystone;

		// Token: 0x040006BA RID: 1722
		private CareerChoiceObject _furyOfTheForestPassive1;

		// Token: 0x040006BB RID: 1723
		private CareerChoiceObject _furyOfTheForestPassive2;

		// Token: 0x040006BC RID: 1724
		private CareerChoiceObject _furyOfTheForestPassive3;

		// Token: 0x040006BD RID: 1725
		private CareerChoiceObject _furyOfTheForestPassive4;
	}
}
