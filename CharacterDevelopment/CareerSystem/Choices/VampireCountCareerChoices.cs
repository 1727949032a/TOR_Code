using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000152 RID: 338
	public class VampireCountCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008EC RID: 2284 RVA: 0x0005705C File Offset: 0x0005525C
		public VampireCountCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00057068 File Offset: 0x00055268
		protected override void RegisterAll()
		{
			this._vampireRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VampireCountRoot"));
			this._newBloodKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NewBloodKeystone"));
			this._newBloodPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NewBloodPassive1"));
			this._newBloodPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NewBloodPassive2"));
			this._newBloodPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NewBloodPassive3"));
			this._newBloodPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NewBloodPassive4"));
			this._feralKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeralKeystone"));
			this._feralPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeralPassive1"));
			this._feralPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeralPassive2"));
			this._feralPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeralPassive3"));
			this._feralPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeralPassive4"));
			this._arkayneKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArkayneKeystone"));
			this._arkaynePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArkaynePassive1"));
			this._arkaynePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArkaynePassive2"));
			this._arkaynePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArkaynePassive3"));
			this._arkaynePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArkaynePassive4"));
			this._courtleyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CourtleyKeystone"));
			this._courtleyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CourtleyPassive1"));
			this._courtleyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CourtleyPassive2"));
			this._courtleyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CourtleyPassive3"));
			this._courtleyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CourtleyPassive4"));
			this._lordlyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LordlyKeystone"));
			this._lordlyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LordlyPassive1"));
			this._lordlyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LordlyPassive2"));
			this._lordlyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LordlyPassive3"));
			this._lordlyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("LordlyPassive4"));
			this._martialleKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MartialleKeystone"));
			this._martiallePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MartiallePassive1"));
			this._martiallePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MartiallePassive2"));
			this._martiallePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MartiallePassive3"));
			this._martiallePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MartiallePassive4"));
			this._masterOfDeadKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterOfDeadKeystone"));
			this._masterOfDeadPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterOfDeadPassive1"));
			this._masterOfDeadPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterOfDeadPassive2"));
			this._masterOfDeadPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterOfDeadPassive3"));
			this._masterOfDeadPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterOfDeadPassive4"));
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000574D4 File Offset: 0x000556D4
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject vampireRoot = this._vampireRoot;
			CareerObject careerID = this.CareerID;
			string text = "The Empire shall soon belong to the Midnight Aristocracy! Disappear and take flight into a swarm of bats and fog for up to 5s. For every level in Athletics, Mist Form's duration increases by +0.03s. (Ability is charged by dealing any form of damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ShadowStep";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.03f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "mistwalk_base" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			vampireRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._newBloodKeystone.Initialize(this.CareerID, "Mist Form charges 20% faster.", "NewBlood", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._feralKeystone.Initialize(this.CareerID, "+20% speed when in Mist Form.", "Feral", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			CareerChoiceObject lordlyKeystone = this._lordlyKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Mist Form also scales with currently equipped weapon skill, and restores 1 Hitpoint per second.";
			string text4 = "Lordly";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "mistwalk_healing" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.03f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ShadowStep";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.03f, false, true);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			lordlyKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			CareerChoiceObject arkayneKeystone = this._arkayneKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Mist Form also scales with Spellcraft, and can now be charged by dealing 'Spell' damage.";
			string text6 = "Arkayne";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ShadowStep";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.03f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			arkayneKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject courtleyKeystone = this._courtleyKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Mist Form also scales with Roguery, and can be cast on battle start.";
			string text8 = "Courtley";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ShadowStep";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.03f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			courtleyKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject martialleKeystone = this._martialleKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "+30% charge time for Mist Form, but its buffs remain briefly after ability, +20% swing speed.";
			string text10 = "Martialle";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "mistwalk_swingspeed" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 10f;
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			martialleKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, new CareerChoiceObject.PassiveEffect(-30f, PassiveEffectType.Special, true, null, false));
			CareerChoiceObject masterOfDeadKeystone = this._masterOfDeadKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "+30% longer charge time for Mist Form, but now spreads its benefits to nearby troops.";
			string text12 = "MasterOfDead";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ShadowStep";
			mutationObject.PropertyName = "AbilityTargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => AbilityTargetType.AlliesInAOE;
			mutationObject.MutationType = OperationType.Replace;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_mistwalk";
			mutationObject.PropertyName = "TargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => TargetType.Friendly;
			mutationObject.MutationType = OperationType.Replace;
			list12.Add(mutationObject);
			masterOfDeadKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, new CareerChoiceObject.PassiveEffect(-30f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00057ABC File Offset: 0x00055CBC
		protected override void InitializePassives()
		{
			this._newBloodPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "NewBlood", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._newBloodPassive2.Initialize(this.CareerID, "+15 increased party size.", "NewBlood", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.PartySize, false, null, false));
			this._newBloodPassive3.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "NewBlood", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._newBloodPassive4.Initialize(this.CareerID, "Sunlight no longer weakens you.", "NewBlood", false, ChoiceType.Passive, null, null);
			this._feralPassive1.Initialize(this.CareerID, "+10% personal 'Physical' melee damage.", "Feral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._feralPassive2.Initialize(this.CareerID, "Personal healing rate is increased by +2.", "Feral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._feralPassive3.Initialize(this.CareerID, "+1 party move speed on the campaign map.", "Feral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._feralPassive4.Initialize(this.CareerID, "+15 personal Hitpoints.", "Feral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._arkaynePassive1.Initialize(this.CareerID, "Personal armour weight no longer impedes your 'Winds of Magic' recharge rate.", "Arkayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._arkaynePassive2.Initialize(this.CareerID, "+3% personal 'Magic' damage.", "Arkayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 3f), AttackTypeMask.Spell, null));
			this._arkaynePassive3.Initialize(this.CareerID, "+5% personal 'Magic' melee damage.", "Arkayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Melee, null));
			this._arkaynePassive4.Initialize(this.CareerID, "-5% personal 'Winds of Magic' cost for spells.", "Arkayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-5f, PassiveEffectType.WindsCostReduction, true, null, false));
			this._courtleyPassive1.Initialize(this.CareerID, "+20% relation gains with 'Notables'.", "Courtley", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._courtleyPassive2.Initialize(this.CareerID, "+15 personal Hitpoints.", "Courtley", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._courtleyPassive3.Initialize(this.CareerID, "+3% personal 'Magic' and 'Ranged' damage.", "Courtley", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 3f), AttackTypeMask.Ranged | AttackTypeMask.Spell, null));
			this._courtleyPassive4.Initialize(this.CareerID, "Slaying foes with a headstrike (melee) restores +2 personal 'Winds of Magic'.", "Courtley", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.Special, false, null, false));
			this._lordlyPassive1.Initialize(this.CareerID, "+5 Companion limit.", "Lordly", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._lordlyPassive2.Initialize(this.CareerID, "+20 increased party size.", "Lordly", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartySize, false, null, false));
			CareerChoiceObject lordlyPassive = this._lordlyPassive3;
			CareerObject careerID = this.CareerID;
			string text = "-15% 'Dark Energy' upkeep for 'Vampire' troops.";
			string text2 = "Lordly";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = -15f;
			PassiveEffectType passiveEffectType = PassiveEffectType.TroopWages;
			bool flag2 = true;
			CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction specialCharacterEvaluationFunction;
			if ((specialCharacterEvaluationFunction = VampireCountCareerChoices.<>O.<0>__LordlyPassive3) == null)
			{
				specialCharacterEvaluationFunction = (VampireCountCareerChoices.<>O.<0>__LordlyPassive3 = new CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction(VampireCountCareerChoices.LordlyPassive3));
			}
			lordlyPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, passiveEffectType, flag2, specialCharacterEvaluationFunction, false));
			this._lordlyPassive4.Initialize(this.CareerID, "For every 2 'Lesser Undead' increase party size by 1.", "Lordly", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead(), false));
			this._martiallePassive1.Initialize(this.CareerID, "+5% personal 'Physical' melee damage.", "Martialle", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._martiallePassive2.Initialize(this.CareerID, "+35 personal Hitpoints.", "Martialle", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(35f, PassiveEffectType.Health, false, null, false));
			CareerChoiceObject martiallePassive = this._martiallePassive3;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+10% 'Physical' melee damage for all troops when facing forces of 'Humans'.";
			string text4 = "Martialle";
			bool flag3 = false;
			ChoiceType choiceType2 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list2 = null;
			PassiveEffectType passiveEffectType2 = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple = new DamageProportionTuple(DamageType.Physical, 10f);
			AttackTypeMask attackTypeMask = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction;
			if ((specialCombatInteractionFunction = VampireCountCareerChoices.<>O.<1>__MartiallePassive3) == null)
			{
				specialCombatInteractionFunction = (VampireCountCareerChoices.<>O.<1>__MartiallePassive3 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(VampireCountCareerChoices.MartiallePassive3));
			}
			martiallePassive.Initialize(careerID2, text3, text4, flag3, choiceType2, list2, new CareerChoiceObject.PassiveEffect(passiveEffectType2, damageProportionTuple, attackTypeMask, specialCombatInteractionFunction));
			this._martiallePassive4.Initialize(this.CareerID, "Personal damage against shields is increased.", "Martialle", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.BonusDamageShield, AttackTypeMask.Melee));
			this._masterOfDeadPassive1.Initialize(this.CareerID, "+5 'Dark Energy' daily.", "MasterOfDead", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CustomResourceGain, false, null, false));
			CareerChoiceObject masterOfDeadPassive = this._masterOfDeadPassive2;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+10% 'Ward Save' for 'Lesser Undead'.";
			string text6 = "MasterOfDead";
			bool flag4 = false;
			ChoiceType choiceType3 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list3 = null;
			PassiveEffectType passiveEffectType3 = PassiveEffectType.TroopResistance;
			DamageProportionTuple damageProportionTuple2 = new DamageProportionTuple(DamageType.All, 10f);
			AttackTypeMask attackTypeMask2 = AttackTypeMask.All;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction2;
			if ((specialCombatInteractionFunction2 = VampireCountCareerChoices.<>O.<2>__MasterOfDeadPassive2) == null)
			{
				specialCombatInteractionFunction2 = (VampireCountCareerChoices.<>O.<2>__MasterOfDeadPassive2 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(VampireCountCareerChoices.MasterOfDeadPassive2));
			}
			masterOfDeadPassive.Initialize(careerID3, text5, text6, flag4, choiceType3, list3, new CareerChoiceObject.PassiveEffect(passiveEffectType3, damageProportionTuple2, attackTypeMask2, specialCombatInteractionFunction2));
			this._masterOfDeadPassive3.Initialize(this.CareerID, "+20% higher chance to 'Raise Dead' after a battle.", "MasterOfDead", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._masterOfDeadPassive4.Initialize(this.CareerID, "+20% chance tier 4+ 'Lesser Undead' troops will be wounded instead of killed.", "MasterOfDead", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00058044 File Offset: 0x00056244
		private static bool LordlyPassive3(CharacterObject characterObject)
		{
			bool isHero = characterObject.IsHero;
			return !isHero && characterObject.IsVampire();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0005806C File Offset: 0x0005626C
		private static bool MasterOfDeadPassive2(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			bool flag = !victim.BelongsToMainParty();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = victim.IsHero;
				flag2 = !isHero && victim.IsUndead();
			}
			return flag2;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000580A4 File Offset: 0x000562A4
		private static bool MartiallePassive3(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			return victim.Character.Race == 0 || victim.Character.IsCultist();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000580D4 File Offset: 0x000562D4
		public override void InitialCareerSetup()
		{
			Hero mainHero = Hero.MainHero;
			mainHero.ClearPerks();
			mainHero.SetSkillValue(TORSkills.Faith, 0);
			int focus = Hero.MainHero.HeroDeveloper.GetFocus(TORSkills.Faith);
			Hero.MainHero.HeroDeveloper.RemoveFocus(TORSkills.Faith, focus);
			mainHero.HeroDeveloper.UnspentFocusPoints += focus;
			bool flag = mainHero.HasAttribute("Priest");
			if (flag)
			{
				CareerHelper.RemovePriestAttributes(mainHero);
				mainHero.GetExtendedInfo().RemoveAllPrayers();
			}
			bool flag2 = mainHero.Culture.StringId == "vlandia";
			if (flag2)
			{
				CultureObject @object = MBObjectManager.Instance.GetObject<CultureObject>("mousillon");
				Hero.MainHero.Culture = @object;
			}
			bool flag3 = mainHero.Culture.StringId == "empire";
			if (flag3)
			{
				CultureObject object2 = MBObjectManager.Instance.GetObject<CultureObject>("khuzait");
				Hero.MainHero.Culture = object2;
			}
			List<ReligionObject> list = ReligionObject.All.FindAll((ReligionObject x) => x.Pantheon == Pantheon.Human);
			foreach (ReligionObject religionObject in list)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject, -100, true);
			}
			ReligionObject religionObject2 = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash");
			bool flag4 = religionObject2 != null;
			if (flag4)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject2, 25, true);
			}
			List<string> list2 = new List<string> { "MinorMagic", "Necromancy", "DarkMagic" };
			foreach (LoreObject loreObject in LoreObject.GetAll())
			{
				bool flag5 = list2.Contains(loreObject.ID);
				if (!flag5)
				{
					Hero.MainHero.GetExtendedInfo().RemoveKnownLore(loreObject.ID);
				}
			}
			Hero.MainHero.GetExtendedInfo().RemoveAllSpells();
			int raceOrDefault = TaleWorlds.Core.FaceGen.GetRaceOrDefault("vampire");
			Hero.MainHero.CharacterObject.Race = raceOrDefault;
			int skillValue = Hero.MainHero.GetSkillValue(TORSkills.Spellcraft);
			Hero.MainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue, 25));
			Hero.MainHero.AddKnownLore("Necromancy");
			Hero.MainHero.AddAbility("SummonSkeleton");
			Hero.MainHero.AddKnownLore("MinorMagic");
			Hero.MainHero.AddAbility("Dart");
			Hero.MainHero.AddAttribute("Necromancer");
			Hero.MainHero.AddAttribute("SpellCaster");
			TextObject textObject = TORTextHelper.GetTextObject("tor_became_vampire_text", "{HERO_NAME} became a Vampire", false);
			textObject.SetTextVariable("HERO_NAME", Hero.MainHero.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, CharacterObject.PlayerCharacter, null, "");
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00058428 File Offset: 0x00056628
		protected override void UnlockCareerBenefitsTier2()
		{
		}

		// Token: 0x040006BE RID: 1726
		private CareerChoiceObject _vampireRoot;

		// Token: 0x040006BF RID: 1727
		private CareerChoiceObject _newBloodKeystone;

		// Token: 0x040006C0 RID: 1728
		private CareerChoiceObject _newBloodPassive1;

		// Token: 0x040006C1 RID: 1729
		private CareerChoiceObject _newBloodPassive2;

		// Token: 0x040006C2 RID: 1730
		private CareerChoiceObject _newBloodPassive3;

		// Token: 0x040006C3 RID: 1731
		private CareerChoiceObject _newBloodPassive4;

		// Token: 0x040006C4 RID: 1732
		private CareerChoiceObject _feralKeystone;

		// Token: 0x040006C5 RID: 1733
		private CareerChoiceObject _feralPassive1;

		// Token: 0x040006C6 RID: 1734
		private CareerChoiceObject _feralPassive2;

		// Token: 0x040006C7 RID: 1735
		private CareerChoiceObject _feralPassive3;

		// Token: 0x040006C8 RID: 1736
		private CareerChoiceObject _feralPassive4;

		// Token: 0x040006C9 RID: 1737
		private CareerChoiceObject _arkayneKeystone;

		// Token: 0x040006CA RID: 1738
		private CareerChoiceObject _arkaynePassive1;

		// Token: 0x040006CB RID: 1739
		private CareerChoiceObject _arkaynePassive2;

		// Token: 0x040006CC RID: 1740
		private CareerChoiceObject _arkaynePassive3;

		// Token: 0x040006CD RID: 1741
		private CareerChoiceObject _arkaynePassive4;

		// Token: 0x040006CE RID: 1742
		private CareerChoiceObject _courtleyKeystone;

		// Token: 0x040006CF RID: 1743
		private CareerChoiceObject _courtleyPassive1;

		// Token: 0x040006D0 RID: 1744
		private CareerChoiceObject _courtleyPassive2;

		// Token: 0x040006D1 RID: 1745
		private CareerChoiceObject _courtleyPassive3;

		// Token: 0x040006D2 RID: 1746
		private CareerChoiceObject _courtleyPassive4;

		// Token: 0x040006D3 RID: 1747
		private CareerChoiceObject _lordlyKeystone;

		// Token: 0x040006D4 RID: 1748
		private CareerChoiceObject _lordlyPassive1;

		// Token: 0x040006D5 RID: 1749
		private CareerChoiceObject _lordlyPassive2;

		// Token: 0x040006D6 RID: 1750
		private CareerChoiceObject _lordlyPassive3;

		// Token: 0x040006D7 RID: 1751
		private CareerChoiceObject _lordlyPassive4;

		// Token: 0x040006D8 RID: 1752
		private CareerChoiceObject _martialleKeystone;

		// Token: 0x040006D9 RID: 1753
		private CareerChoiceObject _martiallePassive1;

		// Token: 0x040006DA RID: 1754
		private CareerChoiceObject _martiallePassive2;

		// Token: 0x040006DB RID: 1755
		private CareerChoiceObject _martiallePassive3;

		// Token: 0x040006DC RID: 1756
		private CareerChoiceObject _martiallePassive4;

		// Token: 0x040006DD RID: 1757
		private CareerChoiceObject _masterOfDeadKeystone;

		// Token: 0x040006DE RID: 1758
		private CareerChoiceObject _masterOfDeadPassive1;

		// Token: 0x040006DF RID: 1759
		private CareerChoiceObject _masterOfDeadPassive2;

		// Token: 0x040006E0 RID: 1760
		private CareerChoiceObject _masterOfDeadPassive3;

		// Token: 0x040006E1 RID: 1761
		private CareerChoiceObject _masterOfDeadPassive4;

		// Token: 0x02000421 RID: 1057
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040012C2 RID: 4802
			public static CareerChoiceObject.PassiveEffect.SpecialCharacterEvaluationFunction <0>__LordlyPassive3;

			// Token: 0x040012C3 RID: 4803
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <1>__MartiallePassive3;

			// Token: 0x040012C4 RID: 4804
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <2>__MasterOfDeadPassive2;
		}
	}
}
