using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000154 RID: 340
	public class WarriorPriestCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008F9 RID: 2297 RVA: 0x00059682 File Offset: 0x00057882
		public WarriorPriestCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00059690 File Offset: 0x00057890
		protected override void RegisterAll()
		{
			this._warriorPriestRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("WarriorPriestRoot"));
			this._bookOfSigmarKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookOfSigmarKeyStone"));
			this._bookOfSigmarPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookOfSigmarPassive1"));
			this._bookOfSigmarPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookOfSigmarPassive2"));
			this._bookOfSigmarPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookOfSigmarPassive3"));
			this._bookOfSigmarPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BookOfSigmarPassive4"));
			this._sigmarsProclaimerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_sigmarsProclaimerKeystone".UnderscoreFirstCharToUpper()));
			this._sigmarsProclaimerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_sigmarsProclaimerPassive1".UnderscoreFirstCharToUpper()));
			this._sigmarsProclaimerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_sigmarsProclaimerPassive2".UnderscoreFirstCharToUpper()));
			this._sigmarsProclaimerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_sigmarsProclaimerPassive3".UnderscoreFirstCharToUpper()));
			this._sigmarsProclaimerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_sigmarsProclaimerPassive4".UnderscoreFirstCharToUpper()));
			this._relentlessFanaticKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RelentlessFanaticKeyStone"));
			this._relentlessFanaticPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RelentlessFanaticPassive1"));
			this._relentlessFanaticPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RelentlessFanaticPassive2"));
			this._relentlessFanaticPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RelentlessFanaticPassive3"));
			this._relentlessFanaticPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("RelentlessFanaticPassive4"));
			this._protectorOfTheWeakKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ProtectorOfTheWeakKeyStone"));
			this._protectorOfTheWeakPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ProtectorOfTheWeakPassive1"));
			this._protectorOfTheWeakPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ProtectorOfTheWeakPassive2"));
			this._protectorOfTheWeakPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ProtectorOfTheWeakPassive3"));
			this._protectorOfTheWeakPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ProtectorOfTheWeakPassive4"));
			this._holyPurgeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyPurgeKeyStone"));
			this._holyPurgePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyPurgePassive1"));
			this._holyPurgePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyPurgePassive2"));
			this._holyPurgePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyPurgePassive3"));
			this._holyPurgePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyPurgePassive4"));
			this._archLectorKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArchLectorKeyStone"));
			this._archLectorPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArchLectorPassive1"));
			this._archLectorPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArchLectorPassive2"));
			this._archLectorPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArchLectorPassive3"));
			this._archLectorPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ArchLectorPassive4"));
			this._twinTailedCometPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TwinTailedCometPassive1"));
			this._twinTailedCometPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TwinTailedCometPassive2"));
			this._twinTailedCometPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TwinTailedCometPassive3"));
			this._twinTailedCometPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TwinTailedCometPassive4"));
			this._twinTailedCometKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TwinTailedCometKeystone"));
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00059B14 File Offset: 0x00057D14
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject warriorPriestRoot = this._warriorPriestRoot;
			CareerObject careerID = this.CareerID;
			string text = "Unleash Sigmar's wrath with your Righteous Fury! Empower both you and nearby allies with +20% melee damage for 8s. For every level of Faith, increase effect damage by 0.05% and duration by 0.05s. (Ability charges by taking damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "righteous_fury_effect";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			warriorPriestRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._bookOfSigmarKeystone.Initialize(this.CareerID, "Righteous Fury is now also charged by melee attacks.", "BookOfSigmar", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject sigmarsProclaimerKeystone = this._sigmarsProclaimerKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Double the aura size of Righteous Fury.";
			string text4 = "SigmarsProclaimer";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury_pulse";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			sigmarsProclaimerKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject relentlessFanaticKeystone = this._relentlessFanaticKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Righteous Fury also scales with Leadership and applies 'Unbreakable'.";
			string text6 = "RelentlessFanatic";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "righteous_fury_effect";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury_pulse";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "righteous_fury_effect";
			mutationObject.PropertyName = "TemporaryAttributes";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => new List<string> { "Unstoppable", "Unbreakable" };
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			relentlessFanaticKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject protectorOfTheWeakKeystone = this._protectorOfTheWeakKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Righteous Fury also scales with highest melee weapon skill and applies +20% 'Physical Resist'.";
			string text8 = "ProtectorOfTheWeak";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.05f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "righteous_fury_effect";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury_pulse";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury_pulse";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.05f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list13.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "physical_resistance_20" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list14.Add(mutationObject);
			protectorOfTheWeakKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject holyPurgeKeystone = this._holyPurgeKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Righteous Fury now applies 'Burning Weapon' to all allies in range.";
			string text10 = "HolyPurge";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list15 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "apply_fury_sword_trait" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list15.Add(mutationObject);
			holyPurgeKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject archLectorKeystone = this._archLectorKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Righteous Fury now restores +3 Hitpoints per second.";
			string text12 = "ArchLector";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list16 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "righteous_fury_regeneration" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list16.Add(mutationObject);
			archLectorKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject twinTailedCometKeystone = this._twinTailedCometKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Righteous Fury's aura now damages enemies.";
			string text14 = "TwinTailedComet";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list17 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "apply_righteous_fury_pulse" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list17.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list18 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_righteous_fury_pulse";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list18.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list19 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RighteousFury";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list19.Add(mutationObject);
			twinTailedCometKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0005A374 File Offset: 0x00058574
		protected override void InitializePassives()
		{
			this._bookOfSigmarPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "BookOfSigmar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._bookOfSigmarPassive2.Initialize(this.CareerID, "+10 'Morale' for all troops.", "BookOfSigmar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.TroopMorale, false, null, true));
			this._bookOfSigmarPassive3.Initialize(this.CareerID, "After battle, wounded Companions heal +20 Hitpoints.", "BookOfSigmar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, false, null, false));
			this._bookOfSigmarPassive4.Initialize(this.CareerID, "Wounded troops heal faster.", "BookOfSigmar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._sigmarsProclaimerPassive1.Initialize(this.CareerID, "+5% personal 'Holy' melee damage.", "SigmarsProclaimer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 5f), AttackTypeMask.Melee, null));
			this._sigmarsProclaimerPassive2.Initialize(this.CareerID, "Reduce wages of 'Sigmarite' troops by 20%.", "SigmarsProclaimer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => !characterObject.IsHero && WarriorPriestCareerChoices.IsSigmariteTroop(characterObject), false));
			this._sigmarsProclaimerPassive3.Initialize(this.CareerID, "+25% ranged 'Physical Resistance' for 'Sigmarite' troops.", "SigmarsProclaimer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 25f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Ranged && victim.BelongsToMainParty() && WarriorPriestCareerChoices.IsSigmariteTroop(victim.Character as CharacterObject)));
			this._sigmarsProclaimerPassive4.Initialize(this.CareerID, "Praying at Shrines of Sigmar, restore +50 Hitpoints to all characters. (5 day cooldown)", "SigmarsProclaimer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, false, null, false));
			this._relentlessFanaticPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "RelentlessFanatic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._relentlessFanaticPassive2.Initialize(this.CareerID, "+5% personal 'Holy' melee damage.", "RelentlessFanatic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 5f), AttackTypeMask.Melee, null));
			this._relentlessFanaticPassive3.Initialize(this.CareerID, "+1 party move speed on campaign map.", "RelentlessFanatic", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._relentlessFanaticPassive4.Initialize(this.CareerID, "Prayers no longer share a cooldown.", "RelentlessFanatic", false, ChoiceType.Passive, null, null);
			this._protectorOfTheWeakPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "ProtectorOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._protectorOfTheWeakPassive2.Initialize(this.CareerID, "+5% personal 'Physical Resistance'.", "ProtectorOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._protectorOfTheWeakPassive3.Initialize(this.CareerID, "+10% personal 'Spell Resistance''.", "ProtectorOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			this._protectorOfTheWeakPassive4.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "ProtectorOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._holyPurgePassive1.Initialize(this.CareerID, "+5% personal 'Holy' melee damage.", "HolyPurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 5f), AttackTypeMask.Melee, null));
			this._holyPurgePassive2.Initialize(this.CareerID, "Earn +20% more 'Prestige' when facing the forces of 'Chaos' or 'Undead'.", "HolyPurge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject holyPurgePassive = this._holyPurgePassive3;
			CareerObject careerID = this.CareerID;
			string text = "+10% melee damage for all troops when facing 'Non-Human' enemies.";
			string text2 = "HolyPurge";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			PassiveEffectType passiveEffectType = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple = new DamageProportionTuple(DamageType.Physical, 10f);
			AttackTypeMask attackTypeMask = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction;
			if ((specialCombatInteractionFunction = WarriorPriestCareerChoices.<>O.<0>__HolyPurgePassive3) == null)
			{
				specialCombatInteractionFunction = (WarriorPriestCareerChoices.<>O.<0>__HolyPurgePassive3 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(WarriorPriestCareerChoices.HolyPurgePassive3));
			}
			holyPurgePassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(passiveEffectType, damageProportionTuple, attackTypeMask, specialCombatInteractionFunction));
			CareerChoiceObject holyPurgePassive2 = this._holyPurgePassive4;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+10% 'Holy' damage for 'Sigmarite' troops.";
			string text4 = "HolyPurge";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list2 = null;
			PassiveEffectType passiveEffectType2 = PassiveEffectType.TroopDamage;
			DamageProportionTuple damageProportionTuple2 = new DamageProportionTuple(DamageType.Holy, 10f);
			AttackTypeMask attackTypeMask2 = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction2;
			if ((specialCombatInteractionFunction2 = WarriorPriestCareerChoices.<>O.<1>__HolyPurgePassive4) == null)
			{
				specialCombatInteractionFunction2 = (WarriorPriestCareerChoices.<>O.<1>__HolyPurgePassive4 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(WarriorPriestCareerChoices.HolyPurgePassive4));
			}
			holyPurgePassive2.Initialize(careerID2, text3, text4, flag2, choiceType2, list2, new CareerChoiceObject.PassiveEffect(passiveEffectType2, damageProportionTuple2, attackTypeMask2, specialCombatInteractionFunction2));
			this._archLectorPassive1.Initialize(this.CareerID, "All prayers begin charged on battle start.", "ArchLector", false, ChoiceType.Passive, null, null);
			this._archLectorPassive2.Initialize(this.CareerID, "Neutral Empire troops are now 'Sigmarite' troops.", "ArchLector", false, ChoiceType.Passive, null, null);
			this._archLectorPassive3.Initialize(this.CareerID, "+5% personal 'Ward Save'.", "ArchLector", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 5f), AttackTypeMask.All, null));
			CareerChoiceObject archLectorPassive = this._archLectorPassive4;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+10% 'Ward Save' for 'Sigmarite' troops.";
			string text6 = "ArchLector";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list3 = null;
			PassiveEffectType passiveEffectType3 = PassiveEffectType.TroopResistance;
			DamageProportionTuple damageProportionTuple3 = new DamageProportionTuple(DamageType.All, 10f);
			AttackTypeMask attackTypeMask3 = AttackTypeMask.Melee;
			CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction specialCombatInteractionFunction3;
			if ((specialCombatInteractionFunction3 = WarriorPriestCareerChoices.<>O.<2>__HolyPurgePassive2) == null)
			{
				specialCombatInteractionFunction3 = (WarriorPriestCareerChoices.<>O.<2>__HolyPurgePassive2 = new CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction(WarriorPriestCareerChoices.HolyPurgePassive2));
			}
			archLectorPassive.Initialize(careerID3, text5, text6, flag3, choiceType3, list3, new CareerChoiceObject.PassiveEffect(passiveEffectType3, damageProportionTuple3, attackTypeMask3, specialCombatInteractionFunction3));
			this._twinTailedCometPassive1.Initialize(this.CareerID, "+5% personal 'Holy' melee damage.", "TwinTailedComet", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 5f), AttackTypeMask.Melee, null));
			this._twinTailedCometPassive2.Initialize(this.CareerID, "+5 Companion limit.", "TwinTailedComet", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._twinTailedCometPassive3.Initialize(this.CareerID, "+20% personal melee 'Armour Penetration'.", "TwinTailedComet", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._twinTailedCometPassive4.Initialize(this.CareerID, "+20 personal Hitpoints.", "TwinTailedComet", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Health, false, null, false));
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0005A914 File Offset: 0x00058B14
		private static bool IsSigmariteTroop(CharacterObject troop)
		{
			ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
			return troop.UnitBelongsToCult("cult_of_sigmar") || dominantReligion.EliteUnits.Contains(troop.OriginalCharacter) || (!troop.IsReligiousUnit() && Hero.MainHero.HasCareerChoice("ArchLectorPassive2"));
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0005A970 File Offset: 0x00058B70
		private static bool HolyPurgePassive2(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			bool flag = !victim.BelongsToMainParty();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isMainAgent = victim.IsMainAgent;
				flag2 = !isMainAgent && WarriorPriestCareerChoices.IsSigmariteTroop(victim.Character as CharacterObject);
			}
			return flag2;
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0005A9B4 File Offset: 0x00058BB4
		private static bool HolyPurgePassive3(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			return victim.Character.Race != 0;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0005A9D4 File Offset: 0x00058BD4
		private static bool HolyPurgePassive4(Agent attacker, Agent victim, AttackTypeMask mask)
		{
			bool flag = mask != AttackTypeMask.Melee;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isMainAgent = attacker.IsMainAgent;
				if (isMainAgent)
				{
					flag2 = false;
				}
				else
				{
					bool flag3 = !attacker.BelongsToMainParty();
					if (flag3)
					{
						flag2 = false;
					}
					else
					{
						ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
						flag2 = attacker.Character.UnitBelongsToCult("cult_of_sigmar") || dominantReligion.EliteUnits.Contains(attacker.Character) || (!victim.Character.IsReligiousUnit() && Hero.MainHero.HasCareerChoice("ArchLector2"));
					}
				}
			}
			return flag2;
		}

		// Token: 0x04000706 RID: 1798
		private CareerChoiceObject _warriorPriestRoot;

		// Token: 0x04000707 RID: 1799
		private CareerChoiceObject _bookOfSigmarKeystone;

		// Token: 0x04000708 RID: 1800
		private CareerChoiceObject _bookOfSigmarPassive1;

		// Token: 0x04000709 RID: 1801
		private CareerChoiceObject _bookOfSigmarPassive2;

		// Token: 0x0400070A RID: 1802
		private CareerChoiceObject _bookOfSigmarPassive3;

		// Token: 0x0400070B RID: 1803
		private CareerChoiceObject _bookOfSigmarPassive4;

		// Token: 0x0400070C RID: 1804
		private CareerChoiceObject _sigmarsProclaimerKeystone;

		// Token: 0x0400070D RID: 1805
		private CareerChoiceObject _sigmarsProclaimerPassive1;

		// Token: 0x0400070E RID: 1806
		private CareerChoiceObject _sigmarsProclaimerPassive2;

		// Token: 0x0400070F RID: 1807
		private CareerChoiceObject _sigmarsProclaimerPassive3;

		// Token: 0x04000710 RID: 1808
		private CareerChoiceObject _sigmarsProclaimerPassive4;

		// Token: 0x04000711 RID: 1809
		private CareerChoiceObject _relentlessFanaticKeystone;

		// Token: 0x04000712 RID: 1810
		private CareerChoiceObject _relentlessFanaticPassive1;

		// Token: 0x04000713 RID: 1811
		private CareerChoiceObject _relentlessFanaticPassive2;

		// Token: 0x04000714 RID: 1812
		private CareerChoiceObject _relentlessFanaticPassive3;

		// Token: 0x04000715 RID: 1813
		private CareerChoiceObject _relentlessFanaticPassive4;

		// Token: 0x04000716 RID: 1814
		private CareerChoiceObject _protectorOfTheWeakKeystone;

		// Token: 0x04000717 RID: 1815
		private CareerChoiceObject _protectorOfTheWeakPassive1;

		// Token: 0x04000718 RID: 1816
		private CareerChoiceObject _protectorOfTheWeakPassive2;

		// Token: 0x04000719 RID: 1817
		private CareerChoiceObject _protectorOfTheWeakPassive3;

		// Token: 0x0400071A RID: 1818
		private CareerChoiceObject _protectorOfTheWeakPassive4;

		// Token: 0x0400071B RID: 1819
		private CareerChoiceObject _holyPurgeKeystone;

		// Token: 0x0400071C RID: 1820
		private CareerChoiceObject _holyPurgePassive1;

		// Token: 0x0400071D RID: 1821
		private CareerChoiceObject _holyPurgePassive2;

		// Token: 0x0400071E RID: 1822
		private CareerChoiceObject _holyPurgePassive3;

		// Token: 0x0400071F RID: 1823
		private CareerChoiceObject _holyPurgePassive4;

		// Token: 0x04000720 RID: 1824
		private CareerChoiceObject _archLectorKeystone;

		// Token: 0x04000721 RID: 1825
		private CareerChoiceObject _archLectorPassive1;

		// Token: 0x04000722 RID: 1826
		private CareerChoiceObject _archLectorPassive2;

		// Token: 0x04000723 RID: 1827
		private CareerChoiceObject _archLectorPassive3;

		// Token: 0x04000724 RID: 1828
		private CareerChoiceObject _archLectorPassive4;

		// Token: 0x04000725 RID: 1829
		private CareerChoiceObject _twinTailedCometKeystone;

		// Token: 0x04000726 RID: 1830
		private CareerChoiceObject _twinTailedCometPassive1;

		// Token: 0x04000727 RID: 1831
		private CareerChoiceObject _twinTailedCometPassive2;

		// Token: 0x04000728 RID: 1832
		private CareerChoiceObject _twinTailedCometPassive3;

		// Token: 0x04000729 RID: 1833
		private CareerChoiceObject _twinTailedCometPassive4;

		// Token: 0x02000424 RID: 1060
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040012EE RID: 4846
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <0>__HolyPurgePassive3;

			// Token: 0x040012EF RID: 4847
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <1>__HolyPurgePassive4;

			// Token: 0x040012F0 RID: 4848
			public static CareerChoiceObject.PassiveEffect.SpecialCombatInteractionFunction <2>__HolyPurgePassive2;
		}
	}
}
