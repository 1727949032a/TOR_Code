using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Crosshairs;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x0200014B RID: 331
	public class NecrarchCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008C4 RID: 2244 RVA: 0x000503DF File Offset: 0x0004E5DF
		public NecrarchCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000503EC File Offset: 0x0004E5EC
		protected override void RegisterAll()
		{
			this._necrarchRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NecrarchRoot"));
			this._discipleOfAccursedKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_discipleOfAccursedKeystone".UnderscoreFirstCharToUpper()));
			this._discipleOfAccursedPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_discipleOfAccursedPassive1".UnderscoreFirstCharToUpper()));
			this._discipleOfAccursedPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_discipleOfAccursedPassive2".UnderscoreFirstCharToUpper()));
			this._discipleOfAccursedPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_discipleOfAccursedPassive3".UnderscoreFirstCharToUpper()));
			this._discipleOfAccursedPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_discipleOfAccursedPassive4".UnderscoreFirstCharToUpper()));
			this._witchSightKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_witchSightKeystone".UnderscoreFirstCharToUpper()));
			this._witchSightPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_witchSightPassive1".UnderscoreFirstCharToUpper()));
			this._witchSightPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_witchSightPassive2".UnderscoreFirstCharToUpper()));
			this._witchSightPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_witchSightPassive3".UnderscoreFirstCharToUpper()));
			this._witchSightPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_witchSightPassive4".UnderscoreFirstCharToUpper()));
			this._darkVisionKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_darkVisionKeystone".UnderscoreFirstCharToUpper()));
			this._darkVisionPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_darkVisionPassive1".UnderscoreFirstCharToUpper()));
			this._darkVisionPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_darkVisionPassive2".UnderscoreFirstCharToUpper()));
			this._darkVisionPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_darkVisionPassive3".UnderscoreFirstCharToUpper()));
			this._darkVisionPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_darkVisionPassive4".UnderscoreFirstCharToUpper()));
			this._unhallowedSoulKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unhallowedSoulKeystone".UnderscoreFirstCharToUpper()));
			this._unhallowedSoulPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unhallowedSoulPassive1".UnderscoreFirstCharToUpper()));
			this._unhallowedSoulPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unhallowedSoulPassive2".UnderscoreFirstCharToUpper()));
			this._unhallowedSoulPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unhallowedSoulPassive3".UnderscoreFirstCharToUpper()));
			this._unhallowedSoulPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_unhallowedSoulPassive4".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledgeKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hungerForKnowledgeKeystone".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledgePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hungerForKnowledgePassive1".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledgePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hungerForKnowledgePassive2".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledgePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hungerForKnowledgePassive3".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledgePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_hungerForKnowledgePassive4".UnderscoreFirstCharToUpper()));
			this._wellspringOfDharKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wellspringOfDharKeystone".UnderscoreFirstCharToUpper()));
			this._wellspringOfDharPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wellspringOfDharPassive1".UnderscoreFirstCharToUpper()));
			this._wellspringOfDharPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wellspringOfDharPassive2".UnderscoreFirstCharToUpper()));
			this._wellspringOfDharPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wellspringOfDharPassive3".UnderscoreFirstCharToUpper()));
			this._wellspringOfDharPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wellspringOfDharPassive4".UnderscoreFirstCharToUpper()));
			this._everlingsSecretKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_everlingsSecretKeystone".UnderscoreFirstCharToUpper()));
			this._everlingsSecretPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_everlingsSecretPassive1".UnderscoreFirstCharToUpper()));
			this._everlingsSecretPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_everlingsSecretPassive2".UnderscoreFirstCharToUpper()));
			this._everlingsSecretPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_everlingsSecretPassive3".UnderscoreFirstCharToUpper()));
			this._everlingsSecretPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_everlingsSecretPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00050908 File Offset: 0x0004EB08
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject necrarchRoot = this._necrarchRoot;
			CareerObject careerID = this.CareerID;
			string text = "Siphon the winds into a Blast of Agony! When used, Blast of Agony hurls a ball of condensed darkness, exploding on impact dealing 80 'Magic' damage. For every level of Spellcraft, increase Blast of Agony's radius by 0.01m. (Ability is charged by dealing 'Spell' damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_blastofagony";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			necrarchRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject discipleOfAccursedKeystone = this._discipleOfAccursedKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Blast of Agony also scales with Roguery and, 'Lesser Undead' troops charge Blast of Agony.";
			string text4 = "DiscipleOfAccursed";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_blastofagony";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			discipleOfAccursedKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject witchSightKeystone = this._witchSightKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+0.15% of personal max 'Winds of Magic' capacity restored, per foe hit with Blast of Agony.";
			string text6 = "WitchSight";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_blastofagony";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "netherball_dot" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			witchSightKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject darkVisionKeystone = this._darkVisionKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Blast of Agony summons a Wraith on impact and its cooldown is reduced by -25%.";
			string text8 = "DarkVision";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "BlastOfAgony";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "summon_wraith" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			darkVisionKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject unhallowedSoulKeystone = this._unhallowedSoulKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Blast of Agony is now 'Target Seeking', and its damage is increased by 25%.";
			string text10 = "UnhallowedSoul";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_blastofagony";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)((int)originalValue) * 1.25f;
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "BlastOfAgony";
			mutationObject.PropertyName = "SeekerParameters";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => new SeekerParameters
			{
				Derivative = 0f,
				Proportional = 0.5f,
				DisableDistance = 2f
			};
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "BlastOfAgony";
			mutationObject.PropertyName = "CrosshairType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CrosshairType.SingleTarget;
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "BlastOfAgony";
			mutationObject.PropertyName = "AbilityTargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => AbilityTargetType.EnemiesInAOE;
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			unhallowedSoulKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			this._hungerForKnowledgeKeystone.Initialize(this.CareerID, "Blast of Agony passively charges throughout the battle.", "HungerForKnowledge", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject wellspringOfDharKeystone = this._wellspringOfDharKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Blast of Agony also scales with Medicine, starts charged, and can be charged by Companions.";
			string text12 = "WellspringOfDhar";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_blastofagony";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Medicine }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			wellspringOfDharKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			this._everlingsSecretKeystone.Initialize(this.CareerID, "After the initial cast, Blast of Agony can be cast again for a short time.", "EverlingsSecret", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00050DCC File Offset: 0x0004EFCC
		protected override void InitializePassives()
		{
			this._discipleOfAccursedPassive1.Initialize(this.CareerID, "-50% party weight of 'Lesser Undead' troops.", "DiscipleOfAccursed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.5f, PassiveEffectType.UnitPartyWeight, false, (CharacterObject characterObject) => characterObject.IsUndead() && !characterObject.IsGhost(), false));
			this._discipleOfAccursedPassive2.Initialize(this.CareerID, "-10% personal 'Winds of Magic' cost for spells.", "DiscipleOfAccursed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.WindsCostReduction, true, null, false));
			this._discipleOfAccursedPassive3.Initialize(this.CareerID, "+7 'Dark Energy' daily.", "DiscipleOfAccursed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(7f, PassiveEffectType.CustomResourceGain, false, null, false));
			this._discipleOfAccursedPassive4.Initialize(this.CareerID, "+2 personal 'Winds of Magic' capacity per equipped 'Enchantment'.", "DiscipleOfAccursed", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.Special, false, null, false));
			this._witchSightPassive1.Initialize(this.CareerID, "+20% spotting range of party on campaign map.", "WitchSight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartySpottingRange, true, null, false));
			this._witchSightPassive2.Initialize(this.CareerID, "+5% personal 'Spell' damage.", "WitchSight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, null));
			this._witchSightPassive3.Initialize(this.CareerID, "+25% personal 'Spell Resistance'.", "WitchSight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 25f), AttackTypeMask.Spell, null));
			this._witchSightPassive4.Initialize(this.CareerID, "+20 personal 'Winds of Magic' if armour weight does not exceed 11.", "WitchSight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.WindsOfMagic, false, (CharacterObject characterObject) => Hero.MainHero.BattleEquipment.GetTotalWeightOfArmor(true) < 11f, false));
			this._darkVisionPassive1.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "DarkVision", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._darkVisionPassive2.Initialize(this.CareerID, "-35% 'Dark Energy' upkeep for 'Spectral' troops.", "DarkVision", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-35f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => characterObject.IsGhost(), false));
			this._darkVisionPassive3.Initialize(this.CareerID, "Dealing damage with spells now gives Roguery experience.", "DarkVision", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._darkVisionPassive4.Initialize(this.CareerID, "+1 personal 'Winds of Magic' capacity per known spell.", "DarkVision", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, false, null, false));
			this._unhallowedSoulPassive1.Initialize(this.CareerID, "+20% duration for 'Augment' spells.", "UnhallowedSoul", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.2f, PassiveEffectType.BuffDuration, true, null, false));
			this._unhallowedSoulPassive2.Initialize(this.CareerID, "Defiling a shrine yeilds increased 'Dark Energy', and can summon 'Spectral' troops.", "UnhallowedSoul", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._unhallowedSoulPassive3.Initialize(this.CareerID, "+15% personal 'Spell Power' if armour weight does not exceed 11.", "UnhallowedSoul", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SpellEffectiveness, true, (CharacterObject characterObject) => Hero.MainHero.BattleEquipment.GetTotalWeightOfArmor(true) < 11f, false));
			this._unhallowedSoulPassive4.Initialize(this.CareerID, "+5% personal 'Lighting' spell damage.", "UnhallowedSoul", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Lightning, 5f), AttackTypeMask.Spell, null));
			this._hungerForKnowledgePassive1.Initialize(this.CareerID, "+20% duration of 'Hex' spells.", "HungerForKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.2f, PassiveEffectType.DebuffDuration, true, null, false));
			this._hungerForKnowledgePassive2.Initialize(this.CareerID, "'Spectral' troops are immune to friendly 'Spell' damage.", "HungerForKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 100f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Spell && attacker.BelongsToMainParty() && victim.BelongsToMainParty() && victim.Character.IsGhost()));
			this._hungerForKnowledgePassive3.Initialize(this.CareerID, "-20% cost for 'Enchantments'.", "HungerForKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.EnchantmentCostReduction, true, null, false));
			this._hungerForKnowledgePassive4.Initialize(this.CareerID, "+5% personal 'Magic' damage for spells and melee.", "HungerForKnowledge", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => (attacker.IsMainAgent && mask == AttackTypeMask.Melee) || mask == AttackTypeMask.Spell));
			this._wellspringOfDharPassive1.Initialize(this.CareerID, "+5% personal 'Fire' spell damage.", "WellspringOfDhar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Fire, 5f), AttackTypeMask.Spell, null));
			this._wellspringOfDharPassive2.Initialize(this.CareerID, "+20% chance tier 4+ 'Lesser Undead' troops will be wounded instead of killed.", "WellspringOfDhar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.Special, true, null, false));
			this._wellspringOfDharPassive3.Initialize(this.CareerID, "+15 'Winds of Magic' capacity for Necromancer Companions.", "WellspringOfDhar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			this._wellspringOfDharPassive4.Initialize(this.CareerID, "+0.1 personal 'Winds of Magic' recharge rate per Companion that uses spells.", "WellspringOfDhar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.1f, PassiveEffectType.Special, false, null, false));
			this._everlingsSecretPassive1.Initialize(this.CareerID, "+1 personal 'Winds of Magic' regeneration.", "EverlingsSecret", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.WindsRegeneration, false, null, false));
			this._everlingsSecretPassive2.Initialize(this.CareerID, "+35% personal spell cooldown reduction.", "EverlingsSecret", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-35f, PassiveEffectType.WindsCooldownReduction, true, null, false));
			this._everlingsSecretPassive3.Initialize(this.CareerID, "When at max 'Winds of Magic', excess generated becomes 'Dark Energy'.", "EverlingsSecret", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._everlingsSecretPassive4.Initialize(this.CareerID, "All forms of 'Spell' damage buffs now applies to every lore of magic.", "EverlingsSecret", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000513A4 File Offset: 0x0004F5A4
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
			List<string> list2 = new List<string> { "MinorMagic", "Necromancy", "DarkMagic", "LoreOfMetal", "LoreOfHeavens", "LoreOfDeath", "LoreOfFire", "LoreOfBeasts" };
			foreach (LoreObject loreObject in LoreObject.GetAll())
			{
				bool flag5 = list2.Contains(loreObject.ID);
				if (!flag5)
				{
					Hero.MainHero.GetExtendedInfo().RemoveKnownLore(loreObject.ID);
				}
			}
			Hero.MainHero.GetExtendedInfo().RemoveAllSpells();
			Hero.MainHero.CharacterObject.Race = TaleWorlds.Core.FaceGen.GetRaceOrDefault("necrarch");
			Equipment equipment = Hero.MainHero.CharacterObject.Equipment;
			BodyProperties bodyProperties = Hero.MainHero.CharacterObject.GetBodyProperties(equipment, -1);
			Hero.MainHero.CharacterObject.UpdatePlayerCharacterBodyProperties(bodyProperties, TaleWorlds.Core.FaceGen.GetRaceOrDefault("necrarch"), false);
			int skillValue = Hero.MainHero.GetSkillValue(TORSkills.Spellcraft);
			Hero.MainHero.HeroDeveloper.SetInitialSkillLevel(TORSkills.Spellcraft, Math.Max(skillValue, 25));
			Hero.MainHero.AddKnownLore("Necromancy");
			Hero.MainHero.AddAbility("SummonSkeleton");
			Hero.MainHero.AddKnownLore("MinorMagic");
			Hero.MainHero.AddAbility("Dart");
			Hero.MainHero.AddAttribute("Necromancer");
			Hero.MainHero.AddAttribute("SpellCaster");
			TextObject textObject = TORTextHelper.GetTextObject("tor_became_necrarch_text", "{HERO_NAME} became a Necrarch", false);
			textObject.SetTextVariable("HERO_NAME", Hero.MainHero.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, CharacterObject.PlayerCharacter, null, "");
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00051770 File Offset: 0x0004F970
		private static bool HeroArmorWeightUndershootCheck(Agent agent)
		{
			bool flag = !agent.BelongsToMainParty();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !agent.IsMainAgent;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					float totalWeightOfArmor = agent.Character.Equipment.GetTotalWeightOfArmor(true);
					flag2 = totalWeightOfArmor <= 11f;
				}
			}
			return flag2;
		}

		// Token: 0x040005C2 RID: 1474
		private CareerChoiceObject _necrarchRoot;

		// Token: 0x040005C3 RID: 1475
		private CareerChoiceObject _discipleOfAccursedKeystone;

		// Token: 0x040005C4 RID: 1476
		private CareerChoiceObject _discipleOfAccursedPassive1;

		// Token: 0x040005C5 RID: 1477
		private CareerChoiceObject _discipleOfAccursedPassive2;

		// Token: 0x040005C6 RID: 1478
		private CareerChoiceObject _discipleOfAccursedPassive3;

		// Token: 0x040005C7 RID: 1479
		private CareerChoiceObject _discipleOfAccursedPassive4;

		// Token: 0x040005C8 RID: 1480
		private CareerChoiceObject _witchSightKeystone;

		// Token: 0x040005C9 RID: 1481
		private CareerChoiceObject _witchSightPassive1;

		// Token: 0x040005CA RID: 1482
		private CareerChoiceObject _witchSightPassive2;

		// Token: 0x040005CB RID: 1483
		private CareerChoiceObject _witchSightPassive3;

		// Token: 0x040005CC RID: 1484
		private CareerChoiceObject _witchSightPassive4;

		// Token: 0x040005CD RID: 1485
		private CareerChoiceObject _darkVisionKeystone;

		// Token: 0x040005CE RID: 1486
		private CareerChoiceObject _darkVisionPassive1;

		// Token: 0x040005CF RID: 1487
		private CareerChoiceObject _darkVisionPassive2;

		// Token: 0x040005D0 RID: 1488
		private CareerChoiceObject _darkVisionPassive3;

		// Token: 0x040005D1 RID: 1489
		private CareerChoiceObject _darkVisionPassive4;

		// Token: 0x040005D2 RID: 1490
		private CareerChoiceObject _unhallowedSoulKeystone;

		// Token: 0x040005D3 RID: 1491
		private CareerChoiceObject _unhallowedSoulPassive1;

		// Token: 0x040005D4 RID: 1492
		private CareerChoiceObject _unhallowedSoulPassive2;

		// Token: 0x040005D5 RID: 1493
		private CareerChoiceObject _unhallowedSoulPassive3;

		// Token: 0x040005D6 RID: 1494
		private CareerChoiceObject _unhallowedSoulPassive4;

		// Token: 0x040005D7 RID: 1495
		private CareerChoiceObject _hungerForKnowledgeKeystone;

		// Token: 0x040005D8 RID: 1496
		private CareerChoiceObject _hungerForKnowledgePassive1;

		// Token: 0x040005D9 RID: 1497
		private CareerChoiceObject _hungerForKnowledgePassive2;

		// Token: 0x040005DA RID: 1498
		private CareerChoiceObject _hungerForKnowledgePassive3;

		// Token: 0x040005DB RID: 1499
		private CareerChoiceObject _hungerForKnowledgePassive4;

		// Token: 0x040005DC RID: 1500
		private CareerChoiceObject _wellspringOfDharKeystone;

		// Token: 0x040005DD RID: 1501
		private CareerChoiceObject _wellspringOfDharPassive1;

		// Token: 0x040005DE RID: 1502
		private CareerChoiceObject _wellspringOfDharPassive2;

		// Token: 0x040005DF RID: 1503
		private CareerChoiceObject _wellspringOfDharPassive3;

		// Token: 0x040005E0 RID: 1504
		private CareerChoiceObject _wellspringOfDharPassive4;

		// Token: 0x040005E1 RID: 1505
		private CareerChoiceObject _everlingsSecretKeystone;

		// Token: 0x040005E2 RID: 1506
		private CareerChoiceObject _everlingsSecretPassive1;

		// Token: 0x040005E3 RID: 1507
		private CareerChoiceObject _everlingsSecretPassive2;

		// Token: 0x040005E4 RID: 1508
		private CareerChoiceObject _everlingsSecretPassive3;

		// Token: 0x040005E5 RID: 1509
		private CareerChoiceObject _everlingsSecretPassive4;
	}
}
