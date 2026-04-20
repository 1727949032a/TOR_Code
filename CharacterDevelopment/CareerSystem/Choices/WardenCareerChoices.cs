using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000153 RID: 339
	public class WardenCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x0005842B File Offset: 0x0005662B
		public WardenCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00058438 File Offset: 0x00056638
		protected override void RegisterAll()
		{
			this._wardenRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenRoot".UnderscoreFirstCharToUpper()));
			this._wardenOfCavarocPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCavarocPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfCavarocPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCavarocPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfCavarocPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCavarocPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfCavarocPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCavarocPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfCavarocKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCavarocKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfCythralPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCythralPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfCythralPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCythralPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfCythralPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCythralPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfCythralPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCythralPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfCythralKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfCythralKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfWydriothPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfWydriothPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfWydriothPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfWydriothPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfWydriothPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfWydriothPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfWydriothPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfWydriothPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfWydriothKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfWydriothKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovannPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTorgovannPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovannPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTorgovannPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovannPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTorgovannPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovannPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTorgovannPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovannKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTorgovannKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwythPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfAtylwythPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwythPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfAtylwythPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwythPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfAtylwythPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwythPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfAtylwythPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwythKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfAtylwythKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsynPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTalsynPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsynPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTalsynPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsynPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTalsynPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsynPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTalsynPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsynKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfTalsynKeystone".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylonPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfArgwylonPassive1".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylonPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfArgwylonPassive2".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylonPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfArgwylonPassive3".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylonPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfArgwylonPassive4".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylonKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wardenOfArgwylonKeystone".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00058958 File Offset: 0x00056B58
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject wardenRoot = this._wardenRoot;
			CareerObject careerID = this.CareerID;
			string text = "The borders of Athel Loren must stand! Call upon your trusty bird companion Hawk Eye! Designate an area, reducing the 'Physical' melee damage of foes within. For every level of Scouting, gain 0.01% radius of Hawk Eye. (Ability has a 100s cooldown.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Scouting }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			wardenRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject wardenOfCavarocKeystone = this._wardenOfCavarocKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Hawk Eye also scales with Riding, and reduces enemy movement speed.";
			string text4 = "WardenOfCavaroc";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_hawk_eye";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "hawk_eye_debuff_mvs" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			wardenOfCavarocKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject wardenOfCythralKeystone = this._wardenOfCythralKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Hawk Eye also scales with Two-Handed weapon skill, and can be used on battle start.";
			string text6 = "WardenOfCythral";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.TwoHanded }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			wardenOfCythralKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject wardenOfWydriothKeystone = this._wardenOfWydriothKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Hawk Eye also scales with Archery, and applies a 25% ranged damage penalty to foes.";
			string text8 = "WardenOfWydrioth";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Bow }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_hawk_eye";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "hawk_eye_debuff_range" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			wardenOfWydriothKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject wardenOfTorgovannKeystone = this._wardenOfTorgovannKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Hawk Eye also scales with One-Handed weapon skill, and reduces enemy attack speed.";
			string text10 = "WardenOfTorgovann";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.OneHanded }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_hawk_eye";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "hawk_eye_debuff_ats" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			wardenOfTorgovannKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject wardenOfAtylwythKeystone = this._wardenOfAtylwythKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Hawk Eye buffs allies within radius with increased movement and swing speed.";
			string text12 = "WardenOfAtylwyth";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "apply_hawk_eye_buff" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list10.Add(mutationObject);
			wardenOfAtylwythKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject wardenOfTalsynKeystone = this._wardenOfTalsynKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Hawk Eye also scales with Leadership, and Throwing, its cooldown is 50% shorter.";
			string text14 = "WardenOfTalsyn";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.Leadership,
				DefaultSkills.Throwing
			}, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "HawkEye";
			mutationObject.PropertyName = "CoolDown";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (int)((float)((int)originalValue) * -0.5f);
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			wardenOfTalsynKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject wardenOfArgwylonKeystone = this._wardenOfArgwylonKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "Hawk Eye increases 'Magic' damage done to enemies, and causes 'Physical' damage to them.";
			string text16 = "WardenOfArgwylon";
			bool flag8 = false;
			ChoiceType choiceType8 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_hawk_eye";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 3;
			mutationObject.MutationType = OperationType.Replace;
			list13.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_hawk_eye";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "hawk_eye_debuff_mag" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list14.Add(mutationObject);
			wardenOfArgwylonKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, null);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00058FB4 File Offset: 0x000571B4
		protected override void InitializePassives()
		{
			this._wardenOfCavarocPassive1.Initialize(this.CareerID, "+1 party move speed on campaign map.", "WardenOfCavaroc", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._wardenOfCavarocPassive2.Initialize(this.CareerID, "+50% personal mount Hitpoints.", "WardenOfCavaroc", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseHealth, true, null, false));
			this._wardenOfCavarocPassive3.Initialize(this.CareerID, "+10% personal melee 'Physical' damage while mounted.", "WardenOfCavaroc", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged | AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && attacker.HasMount));
			this._wardenOfCavarocPassive4.Initialize(this.CareerID, "+50% charge damage bonus for your mount.", "WardenOfCavaroc", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseChargeDamage, true, null, false));
			CareerChoiceObject wardenOfCythralPassive = this._wardenOfCythralPassive1;
			CareerObject careerID = this.CareerID;
			string text = "+20 Two-Handed skill for all 'Elven' troops.";
			string text2 = "WardenOfCythral";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 20f;
			List<string> list2 = new List<string>();
			list2.Add("TwoHanded");
			wardenOfCythralPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => characterObject.IsElf()));
			this._wardenOfCythralPassive2.Initialize(this.CareerID, "+10% personal weapon swing speed.", "WardenOfCythral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SwingSpeed, true, null, false));
			this._wardenOfCythralPassive3.Initialize(this.CareerID, "+15 personal Hitpoints.", "WardenOfCythral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._wardenOfCythralPassive4.Initialize(this.CareerID, "+10% personal 'Physical' melee and ranged damage against the forces of 'Chaos'.", "WardenOfCythral", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged | AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => (victim.Character.Culture.StringId == "steppe_bandits" || victim.Character.Culture.StringId == "chaos_culture") && attacker.IsMainAgent && (mask == AttackTypeMask.Melee || mask == AttackTypeMask.Ranged)));
			this._wardenOfWydriothPassive1.Initialize(this.CareerID, "+3 arrows per quiver you have equipped.", "WardenOfWydrioth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Ammo, false, null, false));
			this._wardenOfWydriothPassive2.Initialize(this.CareerID, "+10% personal 'Physical' ranged damage.", "WardenOfWydrioth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Ranged));
			CareerChoiceObject wardenOfWydriothPassive = this._wardenOfWydriothPassive3;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+20 Bow skill for all 'Elven' troops.";
			string text4 = "WardenOfWydrioth";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list3 = null;
			float num2 = 20f;
			List<string> list4 = new List<string>();
			list4.Add("Bow");
			wardenOfWydriothPassive.Initialize(careerID2, text3, text4, flag2, choiceType2, list3, new CareerChoiceObject.PassiveEffect(num2, list4, (CharacterObject characterObject) => characterObject.IsElf()));
			this._wardenOfWydriothPassive4.Initialize(this.CareerID, "+10% 'Physical' ranged damage for all 'Elven' troops.", "WardenOfWydrioth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Ranged && attacker.Character.IsElf()));
			this._wardenOfTorgovannPassive1.Initialize(this.CareerID, "+10% personal 'Ward Save' when a shield is equipped.", "WardenOfTorgovann", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsMainAgent && victim.WieldedOffhandWeapon.IsShield()));
			CareerChoiceObject wardenOfTorgovannPassive = this._wardenOfTorgovannPassive2;
			CareerObject careerID3 = this.CareerID;
			string text5 = "+20 One-Handed weapon skill for all 'Elven' troops.";
			string text6 = "WardenOfTorgovann";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list5 = null;
			float num3 = 20f;
			List<string> list6 = new List<string>();
			list6.Add("OneHanded");
			wardenOfTorgovannPassive.Initialize(careerID3, text5, text6, flag3, choiceType3, list5, new CareerChoiceObject.PassiveEffect(num3, list6, (CharacterObject characterObject) => characterObject.IsElf()));
			this._wardenOfTorgovannPassive3.Initialize(this.CareerID, "+15 personal Hitpoints.", "WardenOfTorgovann", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._wardenOfTorgovannPassive4.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "WardenOfTorgovann", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._wardenOfAtylwythPassive1.Initialize(this.CareerID, "+10 increased party size.", "WardenOfAtylwyth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.PartySize, false, null, false));
			this._wardenOfAtylwythPassive2.Initialize(this.CareerID, "+15% 'Physical Resistance' for Eternal Guard.", "WardenOfAtylwyth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && victim.Character.IsElf() && victim.Character.StringId.Contains("eternal")));
			this._wardenOfAtylwythPassive3.Initialize(this.CareerID, "+5 increased party size per Glade Captain Companion.", "WardenOfAtylwyth", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject wardenOfAtylwythPassive = this._wardenOfAtylwythPassive4;
			CareerObject careerID4 = this.CareerID;
			string text7 = "+20 Polearm weapon skill for all 'Elven' troops.";
			string text8 = "WardenOfAtylwyth";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list7 = null;
			float num4 = 20f;
			List<string> list8 = new List<string>();
			list8.Add("Polearm");
			wardenOfAtylwythPassive.Initialize(careerID4, text7, text8, flag4, choiceType4, list7, new CareerChoiceObject.PassiveEffect(num4, list8, (CharacterObject characterObject) => characterObject.IsElf()));
			this._wardenOfTalsynPassive1.Initialize(this.CareerID, "Personal armour weight no longer impedes your 'Winds of Magic' recharge rate.", "WardenOfTalsyn", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, false, null, false));
			this._wardenOfTalsynPassive2.Initialize(this.CareerID, "+10% 'Physical' damage for all 'Elven' troops.", "WardenOfTalsyn", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.All && attacker.Character.IsElf()));
			this._wardenOfTalsynPassive3.Initialize(this.CareerID, "+5 Companion limit.", "WardenOfTalsyn", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._wardenOfTalsynPassive4.Initialize(this.CareerID, "Your thrown spears can hit multiple enemies.", "WardenOfTalsyn", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._wardenOfArgwylonPassive1.Initialize(this.CareerID, "+10% personal 'Magic' melee, and spell damage when below 25 weight.", "WardenOfArgwylon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Melee | AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && (mask == AttackTypeMask.Melee || mask == AttackTypeMask.Spell) && CareerChoicesHelper.ArmorWeightCheck(attacker, 25f, true)));
			this._wardenOfArgwylonPassive2.Initialize(this.CareerID, "+10 personal 'Winds of Magic' capacity.", "WardenOfArgwylon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._wardenOfArgwylonPassive3.Initialize(this.CareerID, "+10 'Harmony' daily.", "WardenOfArgwylon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.CustomResourceGain, false, null, false));
			this._wardenOfArgwylonPassive4.Initialize(this.CareerID, "+15 'Winds of Magic' capacity for all Spellsinger Companions.", "WardenOfArgwylon", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x040006E2 RID: 1762
		private CareerChoiceObject _wardenRoot;

		// Token: 0x040006E3 RID: 1763
		private CareerChoiceObject _wardenOfCavarocPassive1;

		// Token: 0x040006E4 RID: 1764
		private CareerChoiceObject _wardenOfCavarocPassive2;

		// Token: 0x040006E5 RID: 1765
		private CareerChoiceObject _wardenOfCavarocPassive3;

		// Token: 0x040006E6 RID: 1766
		private CareerChoiceObject _wardenOfCavarocPassive4;

		// Token: 0x040006E7 RID: 1767
		private CareerChoiceObject _wardenOfCavarocKeystone;

		// Token: 0x040006E8 RID: 1768
		private CareerChoiceObject _wardenOfCythralPassive1;

		// Token: 0x040006E9 RID: 1769
		private CareerChoiceObject _wardenOfCythralPassive2;

		// Token: 0x040006EA RID: 1770
		private CareerChoiceObject _wardenOfCythralPassive3;

		// Token: 0x040006EB RID: 1771
		private CareerChoiceObject _wardenOfCythralPassive4;

		// Token: 0x040006EC RID: 1772
		private CareerChoiceObject _wardenOfCythralKeystone;

		// Token: 0x040006ED RID: 1773
		private CareerChoiceObject _wardenOfWydriothPassive1;

		// Token: 0x040006EE RID: 1774
		private CareerChoiceObject _wardenOfWydriothPassive2;

		// Token: 0x040006EF RID: 1775
		private CareerChoiceObject _wardenOfWydriothPassive3;

		// Token: 0x040006F0 RID: 1776
		private CareerChoiceObject _wardenOfWydriothPassive4;

		// Token: 0x040006F1 RID: 1777
		private CareerChoiceObject _wardenOfWydriothKeystone;

		// Token: 0x040006F2 RID: 1778
		private CareerChoiceObject _wardenOfTorgovannPassive1;

		// Token: 0x040006F3 RID: 1779
		private CareerChoiceObject _wardenOfTorgovannPassive2;

		// Token: 0x040006F4 RID: 1780
		private CareerChoiceObject _wardenOfTorgovannPassive3;

		// Token: 0x040006F5 RID: 1781
		private CareerChoiceObject _wardenOfTorgovannPassive4;

		// Token: 0x040006F6 RID: 1782
		private CareerChoiceObject _wardenOfTorgovannKeystone;

		// Token: 0x040006F7 RID: 1783
		private CareerChoiceObject _wardenOfAtylwythPassive1;

		// Token: 0x040006F8 RID: 1784
		private CareerChoiceObject _wardenOfAtylwythPassive2;

		// Token: 0x040006F9 RID: 1785
		private CareerChoiceObject _wardenOfAtylwythPassive3;

		// Token: 0x040006FA RID: 1786
		private CareerChoiceObject _wardenOfAtylwythPassive4;

		// Token: 0x040006FB RID: 1787
		private CareerChoiceObject _wardenOfAtylwythKeystone;

		// Token: 0x040006FC RID: 1788
		private CareerChoiceObject _wardenOfTalsynPassive1;

		// Token: 0x040006FD RID: 1789
		private CareerChoiceObject _wardenOfTalsynPassive2;

		// Token: 0x040006FE RID: 1790
		private CareerChoiceObject _wardenOfTalsynPassive3;

		// Token: 0x040006FF RID: 1791
		private CareerChoiceObject _wardenOfTalsynPassive4;

		// Token: 0x04000700 RID: 1792
		private CareerChoiceObject _wardenOfTalsynKeystone;

		// Token: 0x04000701 RID: 1793
		private CareerChoiceObject _wardenOfArgwylonPassive1;

		// Token: 0x04000702 RID: 1794
		private CareerChoiceObject _wardenOfArgwylonPassive2;

		// Token: 0x04000703 RID: 1795
		private CareerChoiceObject _wardenOfArgwylonPassive3;

		// Token: 0x04000704 RID: 1796
		private CareerChoiceObject _wardenOfArgwylonPassive4;

		// Token: 0x04000705 RID: 1797
		private CareerChoiceObject _wardenOfArgwylonKeystone;
	}
}
