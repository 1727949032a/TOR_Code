using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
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
	// Token: 0x02000141 RID: 321
	public class BlackGrailKnightCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x0600088D RID: 2189 RVA: 0x00045CC4 File Offset: 0x00043EC4
		public BlackGrailKnightCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00045CD0 File Offset: 0x00043ED0
		protected override void RegisterAll()
		{
			this._blackGrailKnightRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BlackGrailKnightRoot"));
			this._curseOfMousillonKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_curseOfMousillonKeystone".UnderscoreFirstCharToUpper()));
			this._curseOfMousillonPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_curseOfMousillonPassive1".UnderscoreFirstCharToUpper()));
			this._curseOfMousillonPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_curseOfMousillonPassive2".UnderscoreFirstCharToUpper()));
			this._curseOfMousillonPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_curseOfMousillonPassive3".UnderscoreFirstCharToUpper()));
			this._curseOfMousillonPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_curseOfMousillonPassive4".UnderscoreFirstCharToUpper()));
			this._swampRiderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_swampRiderKeystone".UnderscoreFirstCharToUpper()));
			this._swampRiderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_swampRiderPassive1".UnderscoreFirstCharToUpper()));
			this._swampRiderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_swampRiderPassive2".UnderscoreFirstCharToUpper()));
			this._swampRiderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_swampRiderPassive3".UnderscoreFirstCharToUpper()));
			this._swampRiderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_swampRiderPassive4".UnderscoreFirstCharToUpper()));
			this._unbreakableArmyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unbreakableArmyKeystone".UnderscoreFirstCharToUpper()));
			this._unbreakableArmyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unbreakableArmyPassive1".UnderscoreFirstCharToUpper()));
			this._unbreakableArmyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unbreakableArmyPassive2".UnderscoreFirstCharToUpper()));
			this._unbreakableArmyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unbreakableArmyPassive3".UnderscoreFirstCharToUpper()));
			this._unbreakableArmyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unbreakableArmyPassive4".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonniaKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_scourgeOfBretonniaKeystone".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonniaPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_scourgeOfBretonniaPassive1".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonniaPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_scourgeOfBretonniaPassive2".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonniaPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_scourgeOfBretonniaPassive3".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonniaPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_scourgeOfBretonniaPassive4".UnderscoreFirstCharToUpper()));
			this._robberKnightKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_robberKnightKeystone".UnderscoreFirstCharToUpper()));
			this._robberKnightPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_robberKnightPassive1".UnderscoreFirstCharToUpper()));
			this._robberKnightPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_robberKnightPassive2".UnderscoreFirstCharToUpper()));
			this._robberKnightPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_robberKnightPassive3".UnderscoreFirstCharToUpper()));
			this._robberKnightPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_robberKnightPassive4".UnderscoreFirstCharToUpper()));
			this._lieOfLadyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_lieOfLadyKeystone".UnderscoreFirstCharToUpper()));
			this._lieOfLadyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_lieOfLadyPassive1".UnderscoreFirstCharToUpper()));
			this._lieOfLadyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_lieOfLadyPassive2".UnderscoreFirstCharToUpper()));
			this._lieOfLadyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_lieOfLadyPassive3".UnderscoreFirstCharToUpper()));
			this._lieOfLadyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_lieOfLadyPassive4".UnderscoreFirstCharToUpper()));
			this._blackGrailVowKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_blackGrailVowKeystone".UnderscoreFirstCharToUpper()));
			this._blackGrailVowPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_blackGrailVowPassive1".UnderscoreFirstCharToUpper()));
			this._blackGrailVowPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_blackGrailVowPassive2".UnderscoreFirstCharToUpper()));
			this._blackGrailVowPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_blackGrailVowPassive3".UnderscoreFirstCharToUpper()));
			this._blackGrailVowPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_blackGrailVowPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000461EC File Offset: 0x000443EC
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject blackGrailKnightRoot = this._blackGrailKnightRoot;
			CareerObject careerID = this.CareerID;
			string text = "The lies of the Lady shall blind us no more! Slay your foes with a Knightly Charge! For the next 6s while mounted, gain +20% movement speed and +20% chance for a couched lance to not reset after a hit. For every level of Riding, gain +0.1% chance to not reset a couched lance during Knightly Charge. (60s cooldown)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_speed" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "black_knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			blackGrailKnightRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject curseOfMousillonKeystone = this._curseOfMousillonKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Knightly Charge also scales with One-Handed skill, and gains +10% 'Physical' melee damage.";
			string text4 = "CurseOfMousillon";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_phys_dmg", "knightly_charge_speed_bonus" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			curseOfMousillonKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject swampRiderKeystone = this._swampRiderKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Knightly Charge also scales with Polearm skill, gains +20% speed, can be used on battle start.";
			string text6 = "SwampRider";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_speed" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "black_knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			swampRiderKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject unbreakableArmyKeystone = this._unbreakableArmyKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Knightly Charge gains +20% personal 'Physical Resistance', mount doesn't rear during ability.";
			string text8 = "UnbreakableArmy";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "black_knightly_charge_phys_res" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_horse_steady" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list10.Add(mutationObject);
			unbreakableArmyKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject scourgeOfBretonniaKeystone = this._scourgeOfBretonniaKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Knightly Charge duration scales with Polearm/Riding, its damage also scales with Two-Handed.";
			string text10 = "ScourgeOfBretonnia";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.025f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_phys_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list12.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list13.Add(mutationObject);
			scourgeOfBretonniaKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject robberKnightKeystone = this._robberKnightKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Knightly Charge's cooldown is 30s shorter, and any healing recieved also affects your horse.";
			string text12 = "RobberKnight";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "CoolDown";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -30;
			mutationObject.MutationType = OperationType.Add;
			list14.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list15 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_link" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list15.Add(mutationObject);
			robberKnightKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject lieOfLadyKeystone = this._lieOfLadyKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Knightly Charge also scales with Roguery, gives regeneration, and gains +20% 'Magic' damage.";
			string text14 = "LieOfLady";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list16 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list16.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list17 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_healing_dark", "knightly_charge_magic_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list17.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list18 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "black_knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list18.Add(mutationObject);
			lieOfLadyKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject blackGrailVowKeystone = this._blackGrailVowKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "Knightly Charge also scales with Leadership, and applies to Companions within a 5m radius.";
			string text16 = "BlackGrailVow";
			bool flag8 = false;
			ChoiceType choiceType8 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list19 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list19.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list20 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "black_knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list20.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list21 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "AbilityTargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => AbilityTargetType.AlliesInAOE;
			mutationObject.MutationType = OperationType.Replace;
			list21.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list22 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "TargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => TargetType.Friendly;
			mutationObject.MutationType = OperationType.Replace;
			list22.Add(mutationObject);
			blackGrailVowKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, null);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00046B7C File Offset: 0x00044D7C
		protected override void InitializePassives()
		{
			this._curseOfMousillonPassive1.Initialize(this.CareerID, "+30 personal Hitpoints.", "CurseOfMousillon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Health, false, null, false));
			this._curseOfMousillonPassive2.Initialize(this.CareerID, "+20 Polearm skill for Mousillon 'Knight' troops.", "CurseOfMousillon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, "Polearm", (CharacterObject characterObject) => characterObject.IsKnightUnit()));
			this._curseOfMousillonPassive3.Initialize(this.CareerID, "+15% ranged 'Physical' damage for Mousillon troops.", "CurseOfMousillon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsHero && mask == AttackTypeMask.Ranged && attacker.Character.Culture.StringId == "mousillon" && attacker.Character.IsRanged));
			this._curseOfMousillonPassive4.Initialize(this.CareerID, "Ill-Fated Knight companions slowly convert Bretonnian peasants to Mousillon Peasents.", "CurseOfMousillon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, false, null, false));
			this._swampRiderPassive1.Initialize(this.CareerID, "+50% personal mount Hitpoints.", "SwampRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseHealth, true, null, false));
			this._swampRiderPassive2.Initialize(this.CareerID, "+10% personal melee 'Physical' damage while mounted.", "SwampRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && attacker.HasMount));
			this._swampRiderPassive3.Initialize(this.CareerID, "Melee kills grant Roguery experience.", "SwampRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject swampRiderPassive = this._swampRiderPassive4;
			CareerObject careerID = this.CareerID;
			string text = "+20 One-Handed and Two-Handed skill for all 'Knight' troops.";
			string text2 = "SwampRider";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 20f;
			List<string> list2 = new List<string>();
			list2.Add("OneHanded");
			list2.Add("TwoHanded");
			swampRiderPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => characterObject.IsKnightUnit()));
			this._unbreakableArmyPassive1.Initialize(this.CareerID, "-40% wages for all Mousillon peasant troops.", "UnbreakableArmy", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-40f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => !characterObject.IsKnightUnit() && characterObject.Culture.StringId == "mousillon", false));
			this._unbreakableArmyPassive2.Initialize(this.CareerID, "+1 increased party size per 3 Mousillon peasant troops.", "UnbreakableArmy", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.33f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => !characterObject.IsKnightUnit() && characterObject.Culture.StringId == "mousillon", false));
			this._unbreakableArmyPassive3.Initialize(this.CareerID, "+10% personal 'Physical Resistance'.", "UnbreakableArmy", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged | AttackTypeMask.Melee, null));
			this._unbreakableArmyPassive4.Initialize(this.CareerID, "+1 increased party size per 2 'Undead' troops.", "UnbreakableArmy", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead(), false));
			this._scourgeOfBretonniaPassive1.Initialize(this.CareerID, "+30 personal Hitpoints.", "ScourgeOfBretonnia", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Health, false, null, false));
			this._scourgeOfBretonniaPassive2.Initialize(this.CareerID, "+15 daily 'Dark Energy'.", "ScourgeOfBretonnia", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.CustomResourceGain, false, null, false));
			this._scourgeOfBretonniaPassive3.Initialize(this.CareerID, "+8% melee 'Physical' damage for Mousillon 'Knight' troops.", "ScourgeOfBretonnia", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 8f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && this.isMousillonKnight(attacker.Character as CharacterObject) && victim.Character.IsInfantry));
			this._scourgeOfBretonniaPassive4.Initialize(this.CareerID, "Ill-Fated Knight companions slowly convert Bretonnian Knights to Mousillon Knights.", "ScourgeOfBretonnia", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, true, null, false));
			this._robberKnightPassive1.Initialize(this.CareerID, "+50% personal mount charge damage.", "RobberKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseChargeDamage, true, null, false));
			this._robberKnightPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "RobberKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._robberKnightPassive3.Initialize(this.CareerID, "+10% 'Physical Resistance' for Mousillon 'Knight' troops.", "RobberKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && this.isMousillonKnight(victim.Character as CharacterObject)));
			this._robberKnightPassive4.Initialize(this.CareerID, "Pillaging provides 'Dark Energy' and is +50% faster.", "RobberKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-50f, PassiveEffectType.Special, true, (CharacterObject characterObject) => this.isMousillonKnight(characterObject), false));
			this._lieOfLadyPassive1.Initialize(this.CareerID, "+10% personal melee 'Magic' damage.", "LieOfLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Melee, null));
			this._lieOfLadyPassive2.Initialize(this.CareerID, "+10 'Winds of Magic' for Necromancer companions.", "LieOfLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, false, null, false));
			this._lieOfLadyPassive3.Initialize(this.CareerID, "-12% 'Dark Energy' upkeep for Mousillon 'Knight' troops.", "LieOfLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-12f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => characterObject.StringId.Contains("tor_m_knight_of_the_black_grail"), false));
			this._lieOfLadyPassive4.Initialize(this.CareerID, "+8% melee 'Magic' damage for Mousillon 'Knight' troops.", "LieOfLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Magical, 8f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && attacker.Character.StringId == "tor_m_knight_of_the_black_grail"));
			this._blackGrailVowPassive1.Initialize(this.CareerID, "+7 Companion limit.", "BlackGrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(7f, PassiveEffectType.CompanionLimit, false, null, false));
			this._blackGrailVowPassive2.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "BlackGrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._blackGrailVowPassive3.Initialize(this.CareerID, "+8% 'Ward Save' for Mousillon 'Knight' troops.", "BlackGrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 8f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && this.isMousillonKnight(victim.Character as CharacterObject)));
			this._blackGrailVowPassive4.Initialize(this.CareerID, "+5 daily 'Dark Energy' per Necromancer and Vampire companion.", "BlackGrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00047204 File Offset: 0x00045404
		public override void InitialCareerSetup()
		{
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_lady");
			bool flag = religionObject != null;
			if (flag)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject, -100, false);
			}
			ReligionObject religionObject2 = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash");
			bool flag2 = religionObject2 != null;
			if (flag2)
			{
				Hero.MainHero.AddReligiousInfluence(religionObject2, 25, true);
			}
			int num = Hero.MainHero.GetAttributeValue(TORAttributes.Discipline) - 1;
			Hero.MainHero.HeroDeveloper.RemoveAttribute(TORAttributes.Discipline, num);
			Hero.MainHero.HeroDeveloper.UnspentAttributePoints += num;
			CultureObject @object = MBObjectManager.Instance.GetObject<CultureObject>("mousillon");
			Hero.MainHero.Culture = @object;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000472F8 File Offset: 0x000454F8
		private bool isMousillonKnight(CharacterObject characterObject)
		{
			return (characterObject.IsKnightUnit() && characterObject.Culture.StringId == "mousillon") || (characterObject.IsVampire() && Hero.MainHero.HasCareerChoice("BlackGrailVowPassive2"));
		}

		// Token: 0x0400047E RID: 1150
		private CareerChoiceObject _blackGrailKnightRoot;

		// Token: 0x0400047F RID: 1151
		private CareerChoiceObject _curseOfMousillonKeystone;

		// Token: 0x04000480 RID: 1152
		private CareerChoiceObject _curseOfMousillonPassive1;

		// Token: 0x04000481 RID: 1153
		private CareerChoiceObject _curseOfMousillonPassive2;

		// Token: 0x04000482 RID: 1154
		private CareerChoiceObject _curseOfMousillonPassive3;

		// Token: 0x04000483 RID: 1155
		private CareerChoiceObject _curseOfMousillonPassive4;

		// Token: 0x04000484 RID: 1156
		private CareerChoiceObject _swampRiderKeystone;

		// Token: 0x04000485 RID: 1157
		private CareerChoiceObject _swampRiderPassive1;

		// Token: 0x04000486 RID: 1158
		private CareerChoiceObject _swampRiderPassive2;

		// Token: 0x04000487 RID: 1159
		private CareerChoiceObject _swampRiderPassive3;

		// Token: 0x04000488 RID: 1160
		private CareerChoiceObject _swampRiderPassive4;

		// Token: 0x04000489 RID: 1161
		private CareerChoiceObject _unbreakableArmyKeystone;

		// Token: 0x0400048A RID: 1162
		private CareerChoiceObject _unbreakableArmyPassive1;

		// Token: 0x0400048B RID: 1163
		private CareerChoiceObject _unbreakableArmyPassive2;

		// Token: 0x0400048C RID: 1164
		private CareerChoiceObject _unbreakableArmyPassive3;

		// Token: 0x0400048D RID: 1165
		private CareerChoiceObject _unbreakableArmyPassive4;

		// Token: 0x0400048E RID: 1166
		private CareerChoiceObject _scourgeOfBretonniaKeystone;

		// Token: 0x0400048F RID: 1167
		private CareerChoiceObject _scourgeOfBretonniaPassive1;

		// Token: 0x04000490 RID: 1168
		private CareerChoiceObject _scourgeOfBretonniaPassive2;

		// Token: 0x04000491 RID: 1169
		private CareerChoiceObject _scourgeOfBretonniaPassive3;

		// Token: 0x04000492 RID: 1170
		private CareerChoiceObject _scourgeOfBretonniaPassive4;

		// Token: 0x04000493 RID: 1171
		private CareerChoiceObject _robberKnightKeystone;

		// Token: 0x04000494 RID: 1172
		private CareerChoiceObject _robberKnightPassive1;

		// Token: 0x04000495 RID: 1173
		private CareerChoiceObject _robberKnightPassive2;

		// Token: 0x04000496 RID: 1174
		private CareerChoiceObject _robberKnightPassive3;

		// Token: 0x04000497 RID: 1175
		private CareerChoiceObject _robberKnightPassive4;

		// Token: 0x04000498 RID: 1176
		private CareerChoiceObject _lieOfLadyKeystone;

		// Token: 0x04000499 RID: 1177
		private CareerChoiceObject _lieOfLadyPassive1;

		// Token: 0x0400049A RID: 1178
		private CareerChoiceObject _lieOfLadyPassive2;

		// Token: 0x0400049B RID: 1179
		private CareerChoiceObject _lieOfLadyPassive3;

		// Token: 0x0400049C RID: 1180
		private CareerChoiceObject _lieOfLadyPassive4;

		// Token: 0x0400049D RID: 1181
		private CareerChoiceObject _blackGrailVowKeystone;

		// Token: 0x0400049E RID: 1182
		private CareerChoiceObject _blackGrailVowPassive1;

		// Token: 0x0400049F RID: 1183
		private CareerChoiceObject _blackGrailVowPassive2;

		// Token: 0x040004A0 RID: 1184
		private CareerChoiceObject _blackGrailVowPassive3;

		// Token: 0x040004A1 RID: 1185
		private CareerChoiceObject _blackGrailVowPassive4;
	}
}
