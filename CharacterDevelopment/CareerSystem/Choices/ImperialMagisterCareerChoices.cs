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
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000147 RID: 327
	public class ImperialMagisterCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x0004BFB9 File Offset: 0x0004A1B9
		public ImperialMagisterCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0004BFC4 File Offset: 0x0004A1C4
		protected override void RegisterAll()
		{
			this._imperialMagisterRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ImperialMagisterRoot"));
			this._studyAndPractiseKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_studyAndPractiseKeystone".UnderscoreFirstCharToUpper()));
			this._studyAndPractisePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_studyAndPractisePassive1".UnderscoreFirstCharToUpper()));
			this._studyAndPractisePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_studyAndPractisePassive2".UnderscoreFirstCharToUpper()));
			this._studyAndPractisePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_studyAndPractisePassive3".UnderscoreFirstCharToUpper()));
			this._studyAndPractisePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_studyAndPractisePassive4".UnderscoreFirstCharToUpper()));
			this._teclisTeachingsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teclisTeachingsKeystone".UnderscoreFirstCharToUpper()));
			this._teclisTeachingsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teclisTeachingsPassive1".UnderscoreFirstCharToUpper()));
			this._teclisTeachingsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teclisTeachingsPassive2".UnderscoreFirstCharToUpper()));
			this._teclisTeachingsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teclisTeachingsPassive3".UnderscoreFirstCharToUpper()));
			this._teclisTeachingsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teclisTeachingsPassive4".UnderscoreFirstCharToUpper()));
			this._imperialEnchantmentKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_imperialEnchantmentKeystone".UnderscoreFirstCharToUpper()));
			this._imperialEnchantmentPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_imperialEnchantmentPassive1".UnderscoreFirstCharToUpper()));
			this._imperialEnchantmentPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_imperialEnchantmentPassive2".UnderscoreFirstCharToUpper()));
			this._imperialEnchantmentPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_imperialEnchantmentPassive3".UnderscoreFirstCharToUpper()));
			this._imperialEnchantmentPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_imperialEnchantmentPassive4".UnderscoreFirstCharToUpper()));
			this._collegeOrdersKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_collegeOrdersKeystone".UnderscoreFirstCharToUpper()));
			this._collegeOrdersPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_collegeOrdersPassive1".UnderscoreFirstCharToUpper()));
			this._collegeOrdersPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_collegeOrdersPassive2".UnderscoreFirstCharToUpper()));
			this._collegeOrdersPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_collegeOrdersPassive3".UnderscoreFirstCharToUpper()));
			this._collegeOrdersPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_collegeOrdersPassive4".UnderscoreFirstCharToUpper()));
			this._magicCombatTrainingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_magicCombatTrainingKeystone".UnderscoreFirstCharToUpper()));
			this._magicCombatTrainingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_magicCombatTrainingPassive1".UnderscoreFirstCharToUpper()));
			this._magicCombatTrainingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_magicCombatTrainingPassive2".UnderscoreFirstCharToUpper()));
			this._magicCombatTrainingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_magicCombatTrainingPassive3".UnderscoreFirstCharToUpper()));
			this._magicCombatTrainingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_magicCombatTrainingPassive4".UnderscoreFirstCharToUpper()));
			this._ancientScrollsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ancientScrollsKeystone".UnderscoreFirstCharToUpper()));
			this._ancientScrollsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ancientScrollsPassive1".UnderscoreFirstCharToUpper()));
			this._ancientScrollsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ancientScrollsPassive2".UnderscoreFirstCharToUpper()));
			this._ancientScrollsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ancientScrollsPassive3".UnderscoreFirstCharToUpper()));
			this._ancientScrollsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ancientScrollsPassive4".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledgeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_arcaneKnowledgeKeystone".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledgePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_arcaneKnowledgePassive1".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledgePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_arcaneKnowledgePassive2".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledgePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_arcaneKnowledgePassive3".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledgePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_arcaneKnowledgePassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0004C4E0 File Offset: 0x0004A6E0
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject imperialMagisterRoot = this._imperialMagisterRoot;
			CareerObject careerID = this.CareerID;
			string text = "Channel the 'Winds of Magic' into a wondrous gale! Every second up to 10, regain 2% of your total 'Winds of Magic' pool. While channeling, you are more vulnerable to damage, and your movements become sluggish. Every second 'Keystone' career talent unlocked provides +1 charge of Arcane Conduit. For every 50 levels in Spellcraft, Arcane Conduit's duration increases by +1s. (Ability charges by dealing spell damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 1f;
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "arcane_conduit_winds_reg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				Hero hero = ((agent != null) ? agent.GetHero() : null);
				bool flag9 = hero != null;
				object obj;
				if (flag9)
				{
					HeroExtendedInfo extendedInfo = hero.GetExtendedInfo();
					float num = ((extendedInfo != null) ? extendedInfo.MaxWindsOfMagic : 50f);
					obj = Math.Max(1f, num * 0.02f);
				}
				else
				{
					obj = 1f;
				}
				return obj;
			};
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			imperialMagisterRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject studyAndPractiseKeystone = this._studyAndPractiseKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+1 charge of Arcane Conduit, and +50% 'Physical Resistance' while channeling.";
			string text4 = "StudyAndPractise";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 1.5f;
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_arcaneconduit";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "arcane_conduit_res_buff" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "arcane_conduit_res_buff";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.5f;
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			studyAndPractiseKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject teclisTeachingsKeystone = this._teclisTeachingsKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+1 charge of Arcane Conduit, and gain +25% max channel time.";
			string text6 = "TeclisTeachings";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 1.5f;
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_arcaneconduit";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 0.25f;
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			teclisTeachingsKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject imperialEnchantmentKeystone = this._imperialEnchantmentKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Channeling Arcane Conduit now affects your speed less.";
			string text8 = "ImperialEnchantment";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.5f;
			mutationObject.MutationType = OperationType.Add;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_arcaneconduit";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				List<string> list19 = originalValue as List<string>;
				list19.Add("arcane_conduit_slow_light");
				return list19.FindAll((string x) => x != "arcane_conduit_slow");
			};
			mutationObject.MutationType = OperationType.Replace;
			list10.Add(mutationObject);
			imperialEnchantmentKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject collegeOrdersKeystone = this._collegeOrdersKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Arcane Conduit also applies to Companions.";
			string text10 = "CollegeOrders";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.5f;
			mutationObject.MutationType = OperationType.Add;
			list11.Add(mutationObject);
			collegeOrdersKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject magicCombatTrainingKeystone = this._magicCombatTrainingKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "+30% personal damage for all spells while channeling Arcane Conduit.";
			string text12 = "MagicCombatTraining";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.5f;
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_arcaneconduit";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "arcane_conduit_dmg_buff" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list13.Add(mutationObject);
			magicCombatTrainingKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject ancientScrollsKeystone = this._ancientScrollsKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "+1 charge of Arcane Conduit, and Arcane Conduit recharges 50% faster.";
			string text14 = "AncientScrolls";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 1.5f;
			mutationObject.MutationType = OperationType.Add;
			list14.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list15 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "CoolDown";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -((float)((int)originalValue) * 0.5f);
			mutationObject.MutationType = OperationType.Add;
			list15.Add(mutationObject);
			ancientScrollsKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject arcaneKnowledgeKeystone = this._arcaneKnowledgeKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "+1 charge of Arcane Conduit. Half its duration, double its regen. Resets spell cooldown on use.";
			string text16 = "ArcaneKnowledge";
			bool flag8 = false;
			ChoiceType choiceType8 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list16 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "ArcaneConduit";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.5f;
			mutationObject.MutationType = OperationType.Add;
			list16.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list17 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_arcaneconduit";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -0.5f;
			mutationObject.MutationType = OperationType.Multiply;
			list17.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list18 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "arcane_conduit_winds_reg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				Hero hero2 = ((agent != null) ? agent.GetHero() : null);
				bool flag10 = hero2 != null;
				object obj2;
				if (flag10)
				{
					HeroExtendedInfo extendedInfo2 = hero2.GetExtendedInfo();
					float num2 = ((extendedInfo2 != null) ? extendedInfo2.MaxWindsOfMagic : 50f);
					obj2 = Math.Max(2f, num2 * 0.04f);
				}
				else
				{
					obj2 = 2f;
				}
				return obj2;
			};
			mutationObject.MutationType = OperationType.Replace;
			list18.Add(mutationObject);
			arcaneKnowledgeKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, null);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0004CCDC File Offset: 0x0004AEDC
		protected override void InitializePassives()
		{
			this._studyAndPractisePassive1.Initialize(this.CareerID, "+3 personal max 'Winds of Magic' capacity.", "StudyAndPractise", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._studyAndPractisePassive2.Initialize(this.CareerID, "+10% personal 'Ward Save' if armour weight does not exceed 11.", "StudyAndPractise", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackmask) => victim == Agent.Main && CareerChoicesHelper.ArmorWeightCheck(victim, 11f, true)));
			this._studyAndPractisePassive3.Initialize(this.CareerID, "+5% personal 'Magic' spell damage.", "StudyAndPractise", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, null));
			this._studyAndPractisePassive4.Initialize(this.CareerID, "+10% personal 'Magic Resistance'.", "StudyAndPractise", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			this._teclisTeachingsPassive1.Initialize(this.CareerID, "+5% personal 'Fire' spell damage.", "TeclisTeachings", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Fire, 5f), AttackTypeMask.Spell, null));
			this._teclisTeachingsPassive2.Initialize(this.CareerID, "+5% personal 'Lightning' spell damage.", "TeclisTeachings", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Lightning, 5f), AttackTypeMask.Spell, null));
			this._teclisTeachingsPassive3.Initialize(this.CareerID, "+3 personal max 'Winds of Magic' capacity.", "TeclisTeachings", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._teclisTeachingsPassive4.Initialize(this.CareerID, "'Power Stones' cost -35% less 'Prestige'.", "TeclisTeachings", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._imperialEnchantmentPassive1.Initialize(this.CareerID, "Every week, gain up to 2 Arcane Scrolls per Imperial Wizard in your party.", "ImperialEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.Special, false, null, false));
			this._imperialEnchantmentPassive2.Initialize(this.CareerID, "-30% friendly damage done by spells.", "ImperialEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-30f, PassiveEffectType.Special, true, null, false));
			this._imperialEnchantmentPassive3.Initialize(this.CareerID, "-25% cost for enchantments.", "ImperialEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.EnchantmentCostReduction, true, null, false));
			this._imperialEnchantmentPassive4.Initialize(this.CareerID, "-25% 'Winds of Magic' cost for 'Power Stones'.", "ImperialEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._collegeOrdersPassive1.Initialize(this.CareerID, "+5 Companion limit.", "CollegeOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._collegeOrdersPassive2.Initialize(this.CareerID, "+10 max 'Winds of Magic' for Imperial Wizard Companions.", "CollegeOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, false, null, false));
			this._collegeOrdersPassive3.Initialize(this.CareerID, "+10% more 'Prestige' from battles per different type of Imperial Wizard Companion.", "CollegeOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._collegeOrdersPassive4.Initialize(this.CareerID, "Gain access to the 'Power Stones' of other Imperial College Orders.", "CollegeOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._magicCombatTrainingPassive1.Initialize(this.CareerID, "+5 personal max 'Winds of Magic' capacity.", "MagicCombatTraining", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._magicCombatTrainingPassive2.Initialize(this.CareerID, "+25% spell cooldown reduction.", "MagicCombatTraining", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.WindsCooldownReduction, true, null, false));
			this._magicCombatTrainingPassive3.Initialize(this.CareerID, "+15% spell power when wielding an off-hand staff.", "MagicCombatTraining", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SpellEffectiveness, true, (CharacterObject character) => this.HasMagicStaff(), false));
			this._magicCombatTrainingPassive4.Initialize(this.CareerID, "+20% 'Ward Save' if armour weight does not exceed 11.", "MagicCombatTraining", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 20f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackmask) => victim.IsHero && victim.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(victim, 11f, true)));
			this._ancientScrollsPassive1.Initialize(this.CareerID, "+25% duration increase for 'Hex' spells.", "AncientScrolls", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.DebuffDuration, true, null, false));
			this._ancientScrollsPassive2.Initialize(this.CareerID, "'Winds of Magic' regeneration increased by +1.", "AncientScrolls", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.WindsRegeneration, false, null, false));
			this._ancientScrollsPassive3.Initialize(this.CareerID, "80% 'Prestige' is recovered from used 'Power Stones'.", "AncientScrolls", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._ancientScrollsPassive4.Initialize(this.CareerID, "-5% 'Power Stone' upkeep per unique Imperial Wizard they gain +20% spell damage.", "AncientScrolls", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, true, null, false));
			this._arcaneKnowledgePassive1.Initialize(this.CareerID, "+10% spell damage of Imperial Wizard Companions.", "ArcaneKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._arcaneKnowledgePassive2.Initialize(this.CareerID, "+10% personal spell effect radius.", "ArcaneKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SpellRadius, true, null, false));
			this._arcaneKnowledgePassive3.Initialize(this.CareerID, "+10% spell power if armour weight does not exceed 11.", "ArcaneKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SpellEffectiveness, true, (CharacterObject characterObject) => characterObject.IsHero && characterObject.HeroObject == Hero.MainHero && CareerChoicesHelper.ArmorWeightCheck(Agent.Main, 11f, true), false));
			this._arcaneKnowledgePassive4.Initialize(this.CareerID, "+2 personal max 'Winds of Magic' per Imperial Wizard Companion.", "ArcaneKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0004D264 File Offset: 0x0004B464
		private bool HasMagicStaff()
		{
			List<ItemObject> characterEquipment = Hero.MainHero.CharacterObject.GetCharacterEquipment(EquipmentIndex.WeaponItemBeginSlot, EquipmentIndex.Weapon3);
			return characterEquipment.Any((ItemObject x) => x.IsMagicalStaff());
		}

		// Token: 0x04000532 RID: 1330
		private CareerChoiceObject _imperialMagisterRoot;

		// Token: 0x04000533 RID: 1331
		private CareerChoiceObject _studyAndPractiseKeystone;

		// Token: 0x04000534 RID: 1332
		private CareerChoiceObject _studyAndPractisePassive1;

		// Token: 0x04000535 RID: 1333
		private CareerChoiceObject _studyAndPractisePassive2;

		// Token: 0x04000536 RID: 1334
		private CareerChoiceObject _studyAndPractisePassive3;

		// Token: 0x04000537 RID: 1335
		private CareerChoiceObject _studyAndPractisePassive4;

		// Token: 0x04000538 RID: 1336
		private CareerChoiceObject _teclisTeachingsKeystone;

		// Token: 0x04000539 RID: 1337
		private CareerChoiceObject _teclisTeachingsPassive1;

		// Token: 0x0400053A RID: 1338
		private CareerChoiceObject _teclisTeachingsPassive2;

		// Token: 0x0400053B RID: 1339
		private CareerChoiceObject _teclisTeachingsPassive3;

		// Token: 0x0400053C RID: 1340
		private CareerChoiceObject _teclisTeachingsPassive4;

		// Token: 0x0400053D RID: 1341
		private CareerChoiceObject _imperialEnchantmentKeystone;

		// Token: 0x0400053E RID: 1342
		private CareerChoiceObject _imperialEnchantmentPassive1;

		// Token: 0x0400053F RID: 1343
		private CareerChoiceObject _imperialEnchantmentPassive2;

		// Token: 0x04000540 RID: 1344
		private CareerChoiceObject _imperialEnchantmentPassive3;

		// Token: 0x04000541 RID: 1345
		private CareerChoiceObject _imperialEnchantmentPassive4;

		// Token: 0x04000542 RID: 1346
		private CareerChoiceObject _collegeOrdersKeystone;

		// Token: 0x04000543 RID: 1347
		private CareerChoiceObject _collegeOrdersPassive1;

		// Token: 0x04000544 RID: 1348
		private CareerChoiceObject _collegeOrdersPassive2;

		// Token: 0x04000545 RID: 1349
		private CareerChoiceObject _collegeOrdersPassive3;

		// Token: 0x04000546 RID: 1350
		private CareerChoiceObject _collegeOrdersPassive4;

		// Token: 0x04000547 RID: 1351
		private CareerChoiceObject _magicCombatTrainingKeystone;

		// Token: 0x04000548 RID: 1352
		private CareerChoiceObject _magicCombatTrainingPassive1;

		// Token: 0x04000549 RID: 1353
		private CareerChoiceObject _magicCombatTrainingPassive2;

		// Token: 0x0400054A RID: 1354
		private CareerChoiceObject _magicCombatTrainingPassive3;

		// Token: 0x0400054B RID: 1355
		private CareerChoiceObject _magicCombatTrainingPassive4;

		// Token: 0x0400054C RID: 1356
		private CareerChoiceObject _ancientScrollsKeystone;

		// Token: 0x0400054D RID: 1357
		private CareerChoiceObject _ancientScrollsPassive1;

		// Token: 0x0400054E RID: 1358
		private CareerChoiceObject _ancientScrollsPassive2;

		// Token: 0x0400054F RID: 1359
		private CareerChoiceObject _ancientScrollsPassive3;

		// Token: 0x04000550 RID: 1360
		private CareerChoiceObject _ancientScrollsPassive4;

		// Token: 0x04000551 RID: 1361
		private CareerChoiceObject _arcaneKnowledgeKeystone;

		// Token: 0x04000552 RID: 1362
		private CareerChoiceObject _arcaneKnowledgePassive1;

		// Token: 0x04000553 RID: 1363
		private CareerChoiceObject _arcaneKnowledgePassive2;

		// Token: 0x04000554 RID: 1364
		private CareerChoiceObject _arcaneKnowledgePassive3;

		// Token: 0x04000555 RID: 1365
		private CareerChoiceObject _arcaneKnowledgePassive4;
	}
}
