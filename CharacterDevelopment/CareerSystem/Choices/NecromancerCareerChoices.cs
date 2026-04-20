using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x0200014C RID: 332
	public class NecromancerCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x000517C1 File Offset: 0x0004F9C1
		public NecromancerCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x000517CC File Offset: 0x0004F9CC
		protected override void RegisterAll()
		{
			this._necromancerRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NecromancerRoot"));
			this._liberNecrisKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberNecrisKeystone"));
			this._liberNecrisPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberNecrisPassive1"));
			this._liberNecrisPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberNecrisPassive2"));
			this._liberNecrisPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberNecrisPassive3"));
			this._liberNecrisPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberNecrisPassive4"));
			this._deArcanisKadonKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DeArcanisKadonKeystone"));
			this._deArcanisKadonPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DeArcanisKadonPassive1"));
			this._deArcanisKadonPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DeArcanisKadonPassive2"));
			this._deArcanisKadonPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DeArcanisKadonPassive3"));
			this._deArcanisKadonPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DeArcanisKadonPassive4"));
			this._codexMortificaKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CodexMortificaKeystone"));
			this._codexMortificaPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CodexMortificaPassive1"));
			this._codexMortificaPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CodexMortificaPassive2"));
			this._codexMortificaPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CodexMortificaPassive3"));
			this._codexMortificaPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CodexMortificaPassive4"));
			this._liberMortisKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberMortisKeystone"));
			this._liberMortisPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberMortisPassive1"));
			this._liberMortisPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberMortisPassive2"));
			this._liberMortisPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberMortisPassive3"));
			this._liberMortisPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LiberMortisPassive4"));
			this._bookofWsoranKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookofWsoranKeystone"));
			this._bookofWsoranPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookofWsoranPassive1"));
			this._bookofWsoranPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookofWsoranPassive2"));
			this._bookofWsoranPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookofWsoranPassive3"));
			this._bookofWsoranPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookofWsoranPassive4"));
			this._grimoireNecrisKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrimoireNecrisKeystone"));
			this._grimoireNecrisPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrimoireNecrisPassive1"));
			this._grimoireNecrisPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrimoireNecrisPassive2"));
			this._grimoireNecrisPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrimoireNecrisPassive3"));
			this._grimoireNecrisPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrimoireNecrisPassive4"));
			this._booksOfNagashKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BooksOfNagashKeystone"));
			this._booksOfNagashPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BooksOfNagashPassive1"));
			this._booksOfNagashPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BooksOfNagashPassive2"));
			this._booksOfNagashPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BooksOfNagashPassive3"));
			this._booksOfNagashPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BooksOfNagashPassive4"));
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00051C38 File Offset: 0x0004FE38
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject necromancerRoot = this._necromancerRoot;
			CareerObject careerID = this.CareerID;
			string text = "What is death but an obstacle to overcome? Summon and possess an ancient Harbinger of an old age, to slay your foes! Every 2s, the Harbinger loses -5 Hitpoints. For every 3 levels in Spellcraft, the Harbinger gains 1 Hitpoint. (Ability charges by dealing 'Spell' damage, healing, summoning 'Lesser Undead' troops, or by 'Lesser Undead' troop damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "GreaterHarbinger";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.33f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			necromancerRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject liberNecrisKeystone = this._liberNecrisKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Harbinger also scales with Roguery and gains a Two-Handed weapon.";
			string text4 = "LiberNecris";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "summon_champion";
			mutationObject.PropertyName = "TroopIdToSummon";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((originalValue != null) ? originalValue.ToString() : null) + "_two_handed";
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "GreaterHarbinger";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.33f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			liberNecrisKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._deArcanisKadonKeystone.Initialize(this.CareerID, "Harbinger can be un-possessed. (Re-use ability to swap between caster and Harbinger).", "DeArcanisKadon", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject codexMortificaKeystone = this._codexMortificaKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Harbinger also scales with Medicine. Caster gains +90% 'Ward Save' when possessing.";
			string text6 = "CodexMortifica";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "GreaterHarbinger";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Medicine }, 0.33f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			codexMortificaKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._liberMortisKeystone.Initialize(this.CareerID, "Harbinger can be summoned on battle start and gains +25% 'Physical' melee damage.", "LiberMortis", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._bookofWsoranKeystone.Initialize(this.CareerID, "Harbinger gains +25% 'Ward Save' and can no longer be staggered.", "BookOfWsoran", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			CareerChoiceObject grimoireNecrisKeystone = this._grimoireNecrisKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Harbinger kills restore 2 Hitpoints to you and Harbinger. It also gains a set of ancient armour.";
			string text8 = "GrimoireNecris";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "summon_champion";
			mutationObject.PropertyName = "TroopIdToSummon";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((originalValue != null) ? originalValue.ToString() : null) + "_plate";
			mutationObject.MutationType = OperationType.Replace;
			list6.Add(mutationObject);
			grimoireNecrisKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._booksOfNagashKeystone.Initialize(this.CareerID, "+20% 'Magic' melee damage for Harbinger, kills it makes restores 1 of your 'Winds of Magic'.", "BooksOfNagash", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00051FC0 File Offset: 0x000501C0
		protected override void InitializePassives()
		{
			this._liberNecrisPassive1.Initialize(this.CareerID, "-20% party weight of 'Lesser Undead' troops.", "LiberNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.2f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead(), false));
			this._liberNecrisPassive2.Initialize(this.CareerID, "Harbinger kills grant Rougery experience.", "LiberNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._liberNecrisPassive3.Initialize(this.CareerID, "+10 personal Hitpoints.", "LiberNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._liberNecrisPassive4.Initialize(this.CareerID, "+10% personal 'Magic' spell damage.", "LiberNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			CareerChoiceObject deArcanisKadonPassive = this._deArcanisKadonPassive1;
			CareerObject careerID = this.CareerID;
			string text = "+10% 'Physical' melee damage for 'Lesser Undead' troops.";
			string text2 = "DeArcanisKadon";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			PassiveEffectType passiveEffectType = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple = new DamageProportionTuple(DamageType.Physical, 10f);
			AttackTypeMask attackTypeMask = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction;
			if ((specialCombatInteractionFunction = NecromancerCareerChoices.<>O.<0>__DeArcanisKadonPassive1) == null)
			{
				specialCombatInteractionFunction = (NecromancerCareerChoices.<>O.<0>__DeArcanisKadonPassive1 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(NecromancerCareerChoices.DeArcanisKadonPassive1));
			}
			deArcanisKadonPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(passiveEffectType, damageProportionTuple, attackTypeMask, specialCombatInteractionFunction));
			this._deArcanisKadonPassive2.Initialize(this.CareerID, "-20% party weight of 'Lesser Undead' troops.", "DeArcanisKadon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.2f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead(), false));
			this._deArcanisKadonPassive3.Initialize(this.CareerID, "-15% personal 'Winds of Magic' cost for spells.", "DeArcanisKadon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.WindsCostReduction, true, null, false));
			this._deArcanisKadonPassive4.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "DeArcanisKadon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._codexMortificaPassive1.Initialize(this.CareerID, "-20% party weight of 'Lesser Undead' troops.", "CodexMortifica", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.2f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead(), false));
			this._codexMortificaPassive2.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "CodexMortifica", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._codexMortificaPassive3.Initialize(this.CareerID, "Wounded troops heal faster.", "CodexMortifica", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._codexMortificaPassive4.Initialize(this.CareerID, "+20% chance tier 4+ 'Lesser Undead' troops will be wounded instead of killed.", "CodexMortifica", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.Special, true, null, false));
			this._liberMortisPassive1.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "LiberMortis", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._liberMortisPassive2.Initialize(this.CareerID, "+15% 'Armour Penetration' for 'Lesser Undead' troops.", "LiberMortis", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject liberMortisPassive = this._liberMortisPassive3;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+10% 'Physical' melee damage for 'Lesser Undead' troops.";
			string text4 = "LiberMortis";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list2 = null;
			PassiveEffectType passiveEffectType2 = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple2 = new DamageProportionTuple(DamageType.Physical, 10f);
			AttackTypeMask attackTypeMask2 = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction2;
			if ((specialCombatInteractionFunction2 = NecromancerCareerChoices.<>O.<1>__LiberMortisPassive3) == null)
			{
				specialCombatInteractionFunction2 = (NecromancerCareerChoices.<>O.<1>__LiberMortisPassive3 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(NecromancerCareerChoices.LiberMortisPassive3));
			}
			liberMortisPassive.Initialize(careerID2, text3, text4, flag2, choiceType2, list2, new CareerChoiceObject.PassiveEffect(passiveEffectType2, damageProportionTuple2, attackTypeMask2, specialCombatInteractionFunction2));
			this._liberMortisPassive4.Initialize(this.CareerID, "+20% personal spell cooldown reduction.", "LiberMortis", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.WindsCooldownReduction, true, null, false));
			this._bookofWsoranPassive1.Initialize(this.CareerID, "+50 increased party size.", "BookOfWsoran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.PartySize, false, null, false));
			this._bookofWsoranPassive2.Initialize(this.CareerID, "+50% duration of 'Hex' spells.", "BookOfWsoran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.DebuffDuration, true, null, false));
			CareerChoiceObject bookofWsoranPassive = this._bookofWsoranPassive3;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+25% 'Ward Save' for 'Lesser Undead' troops.";
			string text6 = "BookOfWsoran";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list3 = null;
			PassiveEffectType passiveEffectType3 = PassiveEffectType.TroopResistance;
			DamageProportionTuple damageProportionTuple3 = new DamageProportionTuple(DamageType.All, 25f);
			AttackTypeMask attackTypeMask3 = AttackTypeMask.All;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction3;
			if ((specialCombatInteractionFunction3 = NecromancerCareerChoices.<>O.<2>__BookofWsoranPassive3) == null)
			{
				specialCombatInteractionFunction3 = (NecromancerCareerChoices.<>O.<2>__BookofWsoranPassive3 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(NecromancerCareerChoices.BookofWsoranPassive3));
			}
			bookofWsoranPassive.Initialize(careerID3, text5, text6, flag3, choiceType3, list3, new CareerChoiceObject.PassiveEffect(passiveEffectType3, damageProportionTuple3, attackTypeMask3, specialCombatInteractionFunction3));
			this._bookofWsoranPassive4.Initialize(this.CareerID, "+0.5 daily 'Dark Energy' per Grave Guard troop.", "BookOfWsoran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject grimoireNecrisPassive = this._grimoireNecrisPassive1;
			CareerObject careerID4 = this.CareerID;
			string text7 = "+10% 'Magic' melee damage for 'Lesser Undead' troops.";
			string text8 = "GrimoireNecris";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list4 = null;
			PassiveEffectType passiveEffectType4 = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple4 = new DamageProportionTuple(DamageType.Magical, 10f);
			AttackTypeMask attackTypeMask4 = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction4;
			if ((specialCombatInteractionFunction4 = NecromancerCareerChoices.<>O.<1>__LiberMortisPassive3) == null)
			{
				specialCombatInteractionFunction4 = (NecromancerCareerChoices.<>O.<1>__LiberMortisPassive3 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(NecromancerCareerChoices.LiberMortisPassive3));
			}
			grimoireNecrisPassive.Initialize(careerID4, text7, text8, flag4, choiceType4, list4, new CareerChoiceObject.PassiveEffect(passiveEffectType4, damageProportionTuple4, attackTypeMask4, specialCombatInteractionFunction4));
			this._grimoireNecrisPassive2.Initialize(this.CareerID, "-25% 'Dark Energy' upkeep cost for troops.", "GrimoireNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.CustomResourceUpkeepModifier, true, null, false));
			this._grimoireNecrisPassive3.Initialize(this.CareerID, "+50% duration for 'Augment' and 'Healing' spells.", "GrimoireNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.BuffDuration, true, null, false));
			this._grimoireNecrisPassive4.Initialize(this.CareerID, "'Summon' spells raise 1 more troop per cast for every 'Enchantment' on worn equipment.", "GrimoireNecris", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._booksOfNagashPassive1.Initialize(this.CareerID, "+15 'Dark Energy' daily.", "BooksOfNagash", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.CustomResourceGain, false, null, false));
			this._booksOfNagashPassive2.Initialize(this.CareerID, "+50 increased party size.", "BooksOfNagash", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.PartySize, false, null, false));
			this._booksOfNagashPassive3.Initialize(this.CareerID, "+25 personal 'Winds of Magic' capacity.", "BooksOfNagash", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._booksOfNagashPassive4.Initialize(this.CareerID, "-50% 'Dark Energy' cost for upgrading troops.", "BooksOfNagash", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-50f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, null, false));
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x000525A8 File Offset: 0x000507A8
		public override void InitialCareerSetup()
		{
			List<ReligionObject> list = ReligionObject.All.FindAll((ReligionObject x) => x.Pantheon == Pantheon.Human);
			foreach (ReligionObject religionObject in list)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject, -100, true);
			}
			ReligionObject religionObject2 = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash");
			bool flag = religionObject2 != null;
			if (flag)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject2, 25, true);
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00052674 File Offset: 0x00050874
		private static bool isUndeadTroop(Agent agent)
		{
			bool flag = !agent.BelongsToMainParty();
			return !flag && !agent.IsHero && agent.IsUndead();
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000526A8 File Offset: 0x000508A8
		private static bool DeArcanisKadonPassive1(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			return NecromancerCareerChoices.isUndeadTroop(attacker);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000526C0 File Offset: 0x000508C0
		private static bool LiberMortisPassive3(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			return NecromancerCareerChoices.isUndeadTroop(attacker);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x000526D8 File Offset: 0x000508D8
		private static bool BookofWsoranPassive3(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			return NecromancerCareerChoices.isUndeadTroop(victim);
		}

		// Token: 0x040005E6 RID: 1510
		private CareerChoiceObject _necromancerRoot;

		// Token: 0x040005E7 RID: 1511
		private CareerChoiceObject _liberNecrisKeystone;

		// Token: 0x040005E8 RID: 1512
		private CareerChoiceObject _liberNecrisPassive1;

		// Token: 0x040005E9 RID: 1513
		private CareerChoiceObject _liberNecrisPassive2;

		// Token: 0x040005EA RID: 1514
		private CareerChoiceObject _liberNecrisPassive3;

		// Token: 0x040005EB RID: 1515
		private CareerChoiceObject _liberNecrisPassive4;

		// Token: 0x040005EC RID: 1516
		private CareerChoiceObject _deArcanisKadonKeystone;

		// Token: 0x040005ED RID: 1517
		private CareerChoiceObject _deArcanisKadonPassive1;

		// Token: 0x040005EE RID: 1518
		private CareerChoiceObject _deArcanisKadonPassive2;

		// Token: 0x040005EF RID: 1519
		private CareerChoiceObject _deArcanisKadonPassive3;

		// Token: 0x040005F0 RID: 1520
		private CareerChoiceObject _deArcanisKadonPassive4;

		// Token: 0x040005F1 RID: 1521
		private CareerChoiceObject _codexMortificaKeystone;

		// Token: 0x040005F2 RID: 1522
		private CareerChoiceObject _codexMortificaPassive1;

		// Token: 0x040005F3 RID: 1523
		private CareerChoiceObject _codexMortificaPassive2;

		// Token: 0x040005F4 RID: 1524
		private CareerChoiceObject _codexMortificaPassive3;

		// Token: 0x040005F5 RID: 1525
		private CareerChoiceObject _codexMortificaPassive4;

		// Token: 0x040005F6 RID: 1526
		private CareerChoiceObject _liberMortisKeystone;

		// Token: 0x040005F7 RID: 1527
		private CareerChoiceObject _liberMortisPassive1;

		// Token: 0x040005F8 RID: 1528
		private CareerChoiceObject _liberMortisPassive2;

		// Token: 0x040005F9 RID: 1529
		private CareerChoiceObject _liberMortisPassive3;

		// Token: 0x040005FA RID: 1530
		private CareerChoiceObject _liberMortisPassive4;

		// Token: 0x040005FB RID: 1531
		private CareerChoiceObject _bookofWsoranKeystone;

		// Token: 0x040005FC RID: 1532
		private CareerChoiceObject _bookofWsoranPassive1;

		// Token: 0x040005FD RID: 1533
		private CareerChoiceObject _bookofWsoranPassive2;

		// Token: 0x040005FE RID: 1534
		private CareerChoiceObject _bookofWsoranPassive3;

		// Token: 0x040005FF RID: 1535
		private CareerChoiceObject _bookofWsoranPassive4;

		// Token: 0x04000600 RID: 1536
		private CareerChoiceObject _grimoireNecrisKeystone;

		// Token: 0x04000601 RID: 1537
		private CareerChoiceObject _grimoireNecrisPassive1;

		// Token: 0x04000602 RID: 1538
		private CareerChoiceObject _grimoireNecrisPassive2;

		// Token: 0x04000603 RID: 1539
		private CareerChoiceObject _grimoireNecrisPassive3;

		// Token: 0x04000604 RID: 1540
		private CareerChoiceObject _grimoireNecrisPassive4;

		// Token: 0x04000605 RID: 1541
		private CareerChoiceObject _booksOfNagashKeystone;

		// Token: 0x04000606 RID: 1542
		private CareerChoiceObject _booksOfNagashPassive1;

		// Token: 0x04000607 RID: 1543
		private CareerChoiceObject _booksOfNagashPassive2;

		// Token: 0x04000608 RID: 1544
		private CareerChoiceObject _booksOfNagashPassive3;

		// Token: 0x04000609 RID: 1545
		private CareerChoiceObject _booksOfNagashPassive4;

		// Token: 0x0200041A RID: 1050
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04001271 RID: 4721
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <0>__DeArcanisKadonPassive1;

			// Token: 0x04001272 RID: 4722
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <1>__LiberMortisPassive3;

			// Token: 0x04001273 RID: 4723
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <2>__BookofWsoranPassive3;
		}
	}
}
