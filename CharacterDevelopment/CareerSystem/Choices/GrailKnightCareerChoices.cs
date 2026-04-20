using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000145 RID: 325
	public class GrailKnightCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x00049C30 File Offset: 0x00047E30
		public GrailKnightCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00049C3C File Offset: 0x00047E3C
		protected override void RegisterAll()
		{
			this._grailKnightRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailKnightRoot"));
			this._errantryWarKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ErrantryWarKeystone"));
			this._errantryWarPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ErrantryWarPassive1"));
			this._errantryWarPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ErrantryWarPassive2"));
			this._errantryWarPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ErrantryWarPassive3"));
			this._errantryWarPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ErrantryWarPassive4"));
			this._enhancedHorseCombatKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnhancedHorseCombatKeystone"));
			this._enhancedHorseCombatPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnhancedHorseCombatPassive1"));
			this._enhancedHorseCombatPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnhancedHorseCombatPassive2"));
			this._enhancedHorseCombatPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnhancedHorseCombatPassive3"));
			this._enhancedHorseCombatPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnhancedHorseCombatPassive4"));
			this._questingVowKeyStone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("QuestingVowKeyStone"));
			this._questingVowPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("QuestingVowPassive1"));
			this._questingVowPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("QuestingVowPassive2"));
			this._questingVowPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("QuestingVowPassive3"));
			this._questingVowPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("QuestingVowPassive4"));
			this._monsterSlayerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MonsterSlayerKeystone"));
			this._monsterSlayerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MonsterSlayerPassive1"));
			this._monsterSlayerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MonsterSlayerPassive2"));
			this._monsterSlayerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MonsterSlayerPassive3"));
			this._monsterSlayerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MonsterSlayerPassive4"));
			this._masterHorsemanKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterHorsemanKeystone"));
			this._masterHorsemanPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterHorsemanPassive1"));
			this._masterHorsemanPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterHorsemanPassive2"));
			this._masterHorsemanPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterHorsemanPassive3"));
			this._masterHorsemanPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MasterHorsemanPassive4"));
			this._grailVowKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailVowKeystone"));
			this._grailVowPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailVowPassive1"));
			this._grailVowPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailVowPassive2"));
			this._grailVowPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailVowPassive3"));
			this._grailVowPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailVowPassive4"));
			this._holyCrusaderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyCrusaderKeystone"));
			this._holyCrusaderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyCrusaderPassive1"));
			this._holyCrusaderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyCrusaderPassive2"));
			this._holyCrusaderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyCrusaderPassive3"));
			this._holyCrusaderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HolyCrusaderPassive4"));
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0004A0A8 File Offset: 0x000482A8
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject grailKnightRoot = this._grailKnightRoot;
			CareerObject careerID = this.CareerID;
			string text = "Honour is all, Chivalry is all! Slay your foes with a Knightly Charge! For the next 6s while mounted, gain +20% movement speed and +20% chance for a couched lance to not reset after a hit. For every level of Riding, gain +0.1% chance to not reset a couched lance during Knightly Charge. (60s cooldown)";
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
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			grailKnightRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject errantryWarKeystone = this._errantryWarKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Knightly Charge also scales with One-Handed skill, and gains +10% 'Physical' melee damage.";
			string text4 = "ErrantryWar";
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
			errantryWarKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject enhancedHorseCombatKeystone = this._enhancedHorseCombatKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Knightly Charge also scales with Polearm skill, and can be used on battle start.";
			string text6 = "EnhancedHorseCombat";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			enhancedHorseCombatKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject questingVowKeyStone = this._questingVowKeyStone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Knightly Charge gains +20% personal 'Physical Resistance', mount doesn't rear during ability.";
			string text8 = "QuestingVow";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_phys_res" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_horse_steady" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			questingVowKeyStone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject monsterSlayerKeystone = this._monsterSlayerKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Knightly Charge duration scales with Polearm/Riding, its damage also scales with Two-Handed.";
			string text10 = "MonsterSlayer";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.025f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_phys_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Polearm }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			monsterSlayerKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject masterHorsemanKeystone = this._masterHorsemanKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Knightly Charge's cooldown is 30s shorter, and any healing recieved also affects your horse.";
			string text12 = "MasterHorseman";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "CoolDown";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -30;
			mutationObject.MutationType = OperationType.Add;
			list13.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_link" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list14.Add(mutationObject);
			masterHorsemanKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject grailVowKeystone = this._grailVowKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Knightly Charge also scales with Faith, gives regeneration, and gains +20% 'Holy' damage.";
			string text14 = "GrailVow";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list15 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_lsc";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list15.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list16 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_knightly_charge";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "knightly_charge_healing" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list16.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list17 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyCharge";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "apply_holy_grail_lance_trait" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list17.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list18 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list18.Add(mutationObject);
			grailVowKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject holyCrusaderKeystone = this._holyCrusaderKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "Knightly Charge also scales with Leadership, and applies to Companions within a 5m radius.";
			string text16 = "HolyCrusader";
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
			mutationObject.MutationTargetOriginalId = "knightly_charge_phys_res";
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
			holyCrusaderKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, null);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0004AA38 File Offset: 0x00048C38
		protected override void InitializePassives()
		{
			this._errantryWarPassive1.Initialize(this.CareerID, "+5% personal 'Physical' melee damage.", "ErrantryWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._errantryWarPassive2.Initialize(this.CareerID, "+15 personal Hitpoints.", "ErrantryWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			CareerChoiceObject errantryWarPassive = this._errantryWarPassive3;
			CareerObject careerID = this.CareerID;
			string text = "+20 One/Two-Handed skill for all 'Knight' troops.";
			string text2 = "ErrantryWar";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 20f;
			List<string> list2 = new List<string>();
			list2.Add("OneHanded");
			list2.Add("TwoHanded");
			errantryWarPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => characterObject.IsKnightUnit()));
			this._errantryWarPassive4.Initialize(this.CareerID, "+12 daily experience for all 'Melee' troops.", "ErrantryWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(12f, PassiveEffectType.Special, false, null, false));
			this._enhancedHorseCombatPassive1.Initialize(this.CareerID, "+50% Hitpoints for your mount.", "EnhancedHorseCombat", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseHealth, true, null, false));
			this._enhancedHorseCombatPassive2.Initialize(this.CareerID, "+5% personal 'Physical' melee damage while mounted.", "EnhancedHorseCombat", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && attacker.HasMount));
			this._enhancedHorseCombatPassive3.Initialize(this.CareerID, "-12% 'Chivalry' upgrade costs for all troops.", "EnhancedHorseCombat", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-12f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, null, false));
			this._enhancedHorseCombatPassive4.Initialize(this.CareerID, "+30 Polearm skill for all 'Knight' troops.", "EnhancedHorseCombat", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, "Polearm", (CharacterObject characterObject) => characterObject.IsKnightUnit()));
			this._questingVowPassive1.Initialize(this.CareerID, "+35 personal Hitpoints.", "QuestingVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(35f, PassiveEffectType.Health, false, null, false));
			this._questingVowPassive2.Initialize(this.CareerID, "+12% personal weapon swing speed.", "QuestingVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(12f, PassiveEffectType.SwingSpeed, true, null, false));
			this._questingVowPassive3.Initialize(this.CareerID, "+8% 'Physical Resistance' for all 'Knight' troops.", "QuestingVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 8f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => !victim.BelongsToMainParty() && !victim.IsHero && victim.Character.IsKnightUnit()));
			this._questingVowPassive4.Initialize(this.CareerID, "+2 'Chivalry' daily per 'Knight' Companion.", "QuestingVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.Special, false, null, false));
			this._monsterSlayerPassive1.Initialize(this.CareerID, "+5% personal 'Fire' melee damage.", "MonsterSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Fire, 5f), AttackTypeMask.Melee, null));
			this._monsterSlayerPassive2.Initialize(this.CareerID, "+20% personal 'Armour Penetration' for melee attacks.", "MonsterSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._monsterSlayerPassive3.Initialize(this.CareerID, "+20% personal 'Physical' melee damage against mounted enemies and monsters.", "MonsterSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && (victim.Character as CharacterObject).IsLargeTarget()));
			this._monsterSlayerPassive4.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "MonsterSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._masterHorsemanPassive1.Initialize(this.CareerID, "+40% charge damage bonus for your mount.", "MasterHorseman", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(40f, PassiveEffectType.HorseChargeDamage, true, null, false));
			this._masterHorsemanPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "MasterHorseman", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._masterHorsemanPassive3.Initialize(this.CareerID, "+8% personal 'Physical Resistance'.", "MasterHorseman", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 8f), AttackTypeMask.Ranged | AttackTypeMask.Melee, null));
			this._masterHorsemanPassive4.Initialize(this.CareerID, "-25% gold wages for 'Knight' troops.", "MasterHorseman", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => characterObject.IsKnightUnit(), false));
			this._grailVowPassive1.Initialize(this.CareerID, "-30% 'Chivalry' upgrade cost for 'Grail Knight' troops.", "GrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-30f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, (CharacterObject characterObject) => characterObject.StringId.ToLower().Contains("grail"), false));
			this._grailVowPassive2.Initialize(this.CareerID, "+15% 'Holy' melee damage for Battle Pilgrim troops.", "GrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && attacker.BelongsToMainParty() && attacker.Character.UnitBelongsToCult("cult_of_lady")));
			this._grailVowPassive3.Initialize(this.CareerID, "+10% personal 'Holy' melee damage.", "GrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 10f), AttackTypeMask.Melee, null));
			this._grailVowPassive4.Initialize(this.CareerID, "+15% personal 'Ward Save'.", "GrailVow", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 15f), AttackTypeMask.All, null));
			this._holyCrusaderPassive1.Initialize(this.CareerID, "+40 personal Hitpoints.", "HolyCrusader", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(40f, PassiveEffectType.Health, false, null, false));
			this._holyCrusaderPassive2.Initialize(this.CareerID, "'Knight' Companions gain +5 Hitpoints per 'Knight' Companion.", "HolyCrusader", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, false, null, false));
			this._holyCrusaderPassive3.Initialize(this.CareerID, "'Grail Knight' troops can be upgraded to Companions.", "HolyCrusader", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._holyCrusaderPassive4.Initialize(this.CareerID, "+7 Companion limit.", "HolyCrusader", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(7f, PassiveEffectType.CompanionLimit, false, null, false));
		}

		// Token: 0x040004EA RID: 1258
		private CareerChoiceObject _grailKnightRoot;

		// Token: 0x040004EB RID: 1259
		private CareerChoiceObject _errantryWarKeystone;

		// Token: 0x040004EC RID: 1260
		private CareerChoiceObject _errantryWarPassive1;

		// Token: 0x040004ED RID: 1261
		private CareerChoiceObject _errantryWarPassive2;

		// Token: 0x040004EE RID: 1262
		private CareerChoiceObject _errantryWarPassive3;

		// Token: 0x040004EF RID: 1263
		private CareerChoiceObject _errantryWarPassive4;

		// Token: 0x040004F0 RID: 1264
		private CareerChoiceObject _enhancedHorseCombatKeystone;

		// Token: 0x040004F1 RID: 1265
		private CareerChoiceObject _enhancedHorseCombatPassive1;

		// Token: 0x040004F2 RID: 1266
		private CareerChoiceObject _enhancedHorseCombatPassive2;

		// Token: 0x040004F3 RID: 1267
		private CareerChoiceObject _enhancedHorseCombatPassive3;

		// Token: 0x040004F4 RID: 1268
		private CareerChoiceObject _enhancedHorseCombatPassive4;

		// Token: 0x040004F5 RID: 1269
		private CareerChoiceObject _questingVowKeyStone;

		// Token: 0x040004F6 RID: 1270
		private CareerChoiceObject _questingVowPassive1;

		// Token: 0x040004F7 RID: 1271
		private CareerChoiceObject _questingVowPassive2;

		// Token: 0x040004F8 RID: 1272
		private CareerChoiceObject _questingVowPassive3;

		// Token: 0x040004F9 RID: 1273
		private CareerChoiceObject _questingVowPassive4;

		// Token: 0x040004FA RID: 1274
		private CareerChoiceObject _monsterSlayerKeystone;

		// Token: 0x040004FB RID: 1275
		private CareerChoiceObject _monsterSlayerPassive1;

		// Token: 0x040004FC RID: 1276
		private CareerChoiceObject _monsterSlayerPassive2;

		// Token: 0x040004FD RID: 1277
		private CareerChoiceObject _monsterSlayerPassive3;

		// Token: 0x040004FE RID: 1278
		private CareerChoiceObject _monsterSlayerPassive4;

		// Token: 0x040004FF RID: 1279
		private CareerChoiceObject _masterHorsemanKeystone;

		// Token: 0x04000500 RID: 1280
		private CareerChoiceObject _masterHorsemanPassive1;

		// Token: 0x04000501 RID: 1281
		private CareerChoiceObject _masterHorsemanPassive2;

		// Token: 0x04000502 RID: 1282
		private CareerChoiceObject _masterHorsemanPassive3;

		// Token: 0x04000503 RID: 1283
		private CareerChoiceObject _masterHorsemanPassive4;

		// Token: 0x04000504 RID: 1284
		private CareerChoiceObject _grailVowKeystone;

		// Token: 0x04000505 RID: 1285
		private CareerChoiceObject _grailVowPassive1;

		// Token: 0x04000506 RID: 1286
		private CareerChoiceObject _grailVowPassive2;

		// Token: 0x04000507 RID: 1287
		private CareerChoiceObject _grailVowPassive3;

		// Token: 0x04000508 RID: 1288
		private CareerChoiceObject _grailVowPassive4;

		// Token: 0x04000509 RID: 1289
		private CareerChoiceObject _holyCrusaderKeystone;

		// Token: 0x0400050A RID: 1290
		private CareerChoiceObject _holyCrusaderPassive1;

		// Token: 0x0400050B RID: 1291
		private CareerChoiceObject _holyCrusaderPassive2;

		// Token: 0x0400050C RID: 1292
		private CareerChoiceObject _holyCrusaderPassive3;

		// Token: 0x0400050D RID: 1293
		private CareerChoiceObject _holyCrusaderPassive4;
	}
}
