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
	// Token: 0x02000148 RID: 328
	public class IronbreakerCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008B8 RID: 2232 RVA: 0x0004D2BF File Offset: 0x0004B4BF
		public IronbreakerCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0004D2CC File Offset: 0x0004B4CC
		protected override void RegisterAll()
		{
			this._ironbreakerRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("IronbreakerRoot"));
			this._nestCleansingPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_nestCleansingPassive1".UnderscoreFirstCharToUpper()));
			this._nestCleansingPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_nestCleansingPassive2".UnderscoreFirstCharToUpper()));
			this._nestCleansingPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_nestCleansingPassive3".UnderscoreFirstCharToUpper()));
			this._nestCleansingPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_nestCleansingPassive4".UnderscoreFirstCharToUpper()));
			this._nestCleansingKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_nestCleansingKeystone".UnderscoreFirstCharToUpper()));
			this._tunnelWatchPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tunnelWatchPassive1".UnderscoreFirstCharToUpper()));
			this._tunnelWatchPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tunnelWatchPassive2".UnderscoreFirstCharToUpper()));
			this._tunnelWatchPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tunnelWatchPassive3".UnderscoreFirstCharToUpper()));
			this._tunnelWatchPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tunnelWatchPassive4".UnderscoreFirstCharToUpper()));
			this._tunnelWatchKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tunnelWatchKeystone".UnderscoreFirstCharToUpper()));
			this._ironPricePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironPricePassive1".UnderscoreFirstCharToUpper()));
			this._ironPricePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironPricePassive2".UnderscoreFirstCharToUpper()));
			this._ironPricePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironPricePassive3".UnderscoreFirstCharToUpper()));
			this._ironPricePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironPricePassive4".UnderscoreFirstCharToUpper()));
			this._ironPriceKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironPriceKeystone".UnderscoreFirstCharToUpper()));
			this._shieldwallPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shieldwallPassive1".UnderscoreFirstCharToUpper()));
			this._shieldwallPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shieldwallPassive2".UnderscoreFirstCharToUpper()));
			this._shieldwallPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shieldwallPassive3".UnderscoreFirstCharToUpper()));
			this._shieldwallPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shieldwallPassive4".UnderscoreFirstCharToUpper()));
			this._shieldwallKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shieldwallKeystone".UnderscoreFirstCharToUpper()));
			this._ironDrakesPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironDrakesPassive1".UnderscoreFirstCharToUpper()));
			this._ironDrakesPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironDrakesPassive2".UnderscoreFirstCharToUpper()));
			this._ironDrakesPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironDrakesPassive3".UnderscoreFirstCharToUpper()));
			this._ironDrakesPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironDrakesPassive4".UnderscoreFirstCharToUpper()));
			this._ironDrakesKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_ironDrakesKeystone".UnderscoreFirstCharToUpper()));
			this._gromrilArmorPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gromrilArmorPassive1".UnderscoreFirstCharToUpper()));
			this._gromrilArmorPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gromrilArmorPassive2".UnderscoreFirstCharToUpper()));
			this._gromrilArmorPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gromrilArmorPassive3".UnderscoreFirstCharToUpper()));
			this._gromrilArmorPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gromrilArmorPassive4".UnderscoreFirstCharToUpper()));
			this._gromrilArmorKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gromrilArmorKeystone".UnderscoreFirstCharToUpper()));
			this._runeWeaponsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runeWeaponsPassive1".UnderscoreFirstCharToUpper()));
			this._runeWeaponsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runeWeaponsPassive2".UnderscoreFirstCharToUpper()));
			this._runeWeaponsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runeWeaponsPassive3".UnderscoreFirstCharToUpper()));
			this._runeWeaponsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runeWeaponsPassive4".UnderscoreFirstCharToUpper()));
			this._runeWeaponsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runeWeaponsKeystone".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0004D7E8 File Offset: 0x0004B9E8
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject ironbreakerRoot = this._ironbreakerRoot;
			CareerObject careerID = this.CareerID;
			string text = "Khazukan Kazakit-ha! For a brief period become Impenetrable. Gain +95% personal 'Ward Save', but move 25% slower. For every level of Athletics, gain 0.004s of Impenetrable. (Ability is charged by receiving and blocking damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			ironbreakerRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject nestCleansingKeystone = this._nestCleansingKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Impenetrable provides fire, explosive, and knockback resistance.";
			string text4 = "NestCleansing";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "impenetrable_fire_res" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			nestCleansingKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject tunnelWatchKeystone = this._tunnelWatchKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Impenetrable also scales with Scouting, and begins battle charged.";
			string text6 = "TunnelWatch";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Scouting }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			tunnelWatchKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject ironPriceKeystone = this._ironPriceKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Impenetrable also scales with Leadership and can be charged by dealing damage.";
			string text8 = "IronPrice";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Scouting }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			ironPriceKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject shieldwallKeystone = this._shieldwallKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Impenetrable also scales with One-Handed and applies to nearby Dawi.";
			string text10 = "ShieldWall";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.OneHanded }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Impenetrable";
			mutationObject.PropertyName = "AbilityTargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => AbilityTargetType.AlliesInAOE;
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "TargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => TargetType.Friendly;
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			shieldwallKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject ironDrakesKeystone = this._ironDrakesKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Impenetrable also scales with Gunpowder, and provides increased reload speed.";
			string text12 = "IronDrakes";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "impenetrable_rls" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.GunPowder }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			ironDrakesKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject gromrilArmorKeystone = this._gromrilArmorKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Impenetrable increases personal 'Physical Resistance' by 0.5% when a hit is taken, lasts 10s.";
			string text14 = "GromrilArmor";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "impenetrable_rls" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.GunPowder }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			gromrilArmorKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject runeWeaponsKeystone = this._runeWeaponsKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "Impenetrable increases personal 'Physical' damage by 0.5% when a hit is taken, lasts 10s.";
			string text16 = "RuneWeapons";
			bool flag8 = false;
			ChoiceType choiceType8 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "impenetrable_rls" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list13.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_impenetrable";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.GunPowder }, 0.004f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list14.Add(mutationObject);
			runeWeaponsKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, null);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0004DE44 File Offset: 0x0004C044
		protected override void InitializePassives()
		{
			this._nestCleansingPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "NestCleansing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._nestCleansingPassive2.Initialize(this.CareerID, "+20% personal 'Fire Resistance'.", "NestCleansing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Fire, 20f), AttackTypeMask.All, null));
			this._nestCleansingPassive3.Initialize(this.CareerID, "Explosive charges gain +2 ammunition.", "NestCleansing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._nestCleansingPassive4.Initialize(this.CareerID, "+50% chance of an 'Ironbreaker' troop to not consume an explosive charge when used.", "NestCleansing", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._tunnelWatchPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "TunnelWatch", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._tunnelWatchPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "TunnelWatch", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._tunnelWatchPassive3.Initialize(this.CareerID, "+15% personal 'Physical' damage when facing Greenskins.", "TunnelWatch", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && (victim.Character as CharacterObject).IsGreenskin()));
			this._tunnelWatchPassive4.Initialize(this.CareerID, "+5% personal melee 'Physical' damage.", "TunnelWatch", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._ironPricePassive1.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "IronPrice", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._ironPricePassive2.Initialize(this.CareerID, "Personal attacks against shields deal increased 'Physical' damage.", "IronPrice", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.BonusDamageShield, AttackTypeMask.Melee));
			this._ironPricePassive3.Initialize(this.CareerID, "-25% gold cost when upgrading 'Ironbreaker' troops.", "IronPrice", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.TroopUpgradeCost, true, (CharacterObject characterObject) => characterObject.HasAttribute("Ironbreaker"), false));
			this._ironPricePassive4.Initialize(this.CareerID, "+10 personal Hitpoints.", "IronPrice", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._shieldwallPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "ShieldWall", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._shieldwallPassive2.Initialize(this.CareerID, "+20 One-Handed skill for all Dawi troops.", "ShieldWall", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, "OneHanded", (CharacterObject characterObject) => characterObject.Culture.StringId == "sturgia"));
			this._shieldwallPassive3.Initialize(this.CareerID, "+10% personal 'Physical Resistance' when a shield is equipped.", "ShieldWall", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && victim.IsMainAgent && victim.WieldedOffhandWeapon.IsShield()));
			this._shieldwallPassive4.Initialize(this.CareerID, "Smithing levels increase your shields Hitpoints by 0.5%.", "ShieldWall", false, ChoiceType.Passive, null, null);
			this._ironDrakesPassive1.Initialize(this.CareerID, "+20% Fire damage for 'Irondrake' troops.", "IronDrakes", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Fire, 20f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsPlayerUnit && !attacker.IsHero && mask == AttackTypeMask.Ranged && attacker.Character.StringId.Contains("IronDrake")));
			this._ironDrakesPassive2.Initialize(this.CareerID, "-25% 'Oathgold' cost for 'Irondrake' troops.", "IronDrakes", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, (CharacterObject characterObject) => characterObject.HasAttribute("Ironbreaker"), false));
			this._ironDrakesPassive3.Initialize(this.CareerID, "+12 ammunition for Drakefire canisters.", "IronDrakes", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._ironDrakesPassive4.Initialize(this.CareerID, "+10% ammunition for 'Ironbreaker' troops per Ironbeard companion.", "IronDrakes", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._gromrilArmorPassive1.Initialize(this.CareerID, "+20% 'Physical Resistance' for 'Ironbreaker' troops.", "GromrilArmor", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.Team == victim.Team && attacker.Character.StringId.Contains("ironbreaker")));
			this._gromrilArmorPassive2.Initialize(this.CareerID, "+15 personal Hitpoints.", "GromrilArmor", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._gromrilArmorPassive3.Initialize(this.CareerID, "+5% personal 'Ward Save' if armour weight exceeds 25.", "GromrilArmor", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 5f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackmask) => victim.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(victim, 25f, false)));
			this._gromrilArmorPassive4.Initialize(this.CareerID, "-50% damage from friendly fire for 'Ironbreaker' troops.", "GromrilArmor", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 50f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.Team == victim.Team && attacker.Character.StringId.Contains("ironbreaker")));
			this._runeWeaponsPassive1.Initialize(this.CareerID, "+10% 'Physical' damage for 'Ironbreaker' troops.", "RuneWeapons", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && mask == AttackTypeMask.Melee && attacker.Character.StringId == "ironbreaker"));
			this._runeWeaponsPassive2.Initialize(this.CareerID, "+5% personal 'Magic' damage.", "RuneWeapons", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Melee, null));
			this._runeWeaponsPassive3.Initialize(this.CareerID, "+20% personal 'Armour Penetration' for melee attacks.", "RuneWeapons", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._runeWeaponsPassive4.Initialize(this.CareerID, "+15% personal weapon swing speed.", "RuneWeapons", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SwingSpeed, true, null, false));
		}

		// Token: 0x04000556 RID: 1366
		private CareerChoiceObject _ironbreakerRoot;

		// Token: 0x04000557 RID: 1367
		private CareerChoiceObject _nestCleansingPassive1;

		// Token: 0x04000558 RID: 1368
		private CareerChoiceObject _nestCleansingPassive2;

		// Token: 0x04000559 RID: 1369
		private CareerChoiceObject _nestCleansingPassive3;

		// Token: 0x0400055A RID: 1370
		private CareerChoiceObject _nestCleansingPassive4;

		// Token: 0x0400055B RID: 1371
		private CareerChoiceObject _nestCleansingKeystone;

		// Token: 0x0400055C RID: 1372
		private CareerChoiceObject _tunnelWatchPassive1;

		// Token: 0x0400055D RID: 1373
		private CareerChoiceObject _tunnelWatchPassive2;

		// Token: 0x0400055E RID: 1374
		private CareerChoiceObject _tunnelWatchPassive3;

		// Token: 0x0400055F RID: 1375
		private CareerChoiceObject _tunnelWatchPassive4;

		// Token: 0x04000560 RID: 1376
		private CareerChoiceObject _tunnelWatchKeystone;

		// Token: 0x04000561 RID: 1377
		private CareerChoiceObject _ironPricePassive1;

		// Token: 0x04000562 RID: 1378
		private CareerChoiceObject _ironPricePassive2;

		// Token: 0x04000563 RID: 1379
		private CareerChoiceObject _ironPricePassive3;

		// Token: 0x04000564 RID: 1380
		private CareerChoiceObject _ironPricePassive4;

		// Token: 0x04000565 RID: 1381
		private CareerChoiceObject _ironPriceKeystone;

		// Token: 0x04000566 RID: 1382
		private CareerChoiceObject _shieldwallPassive1;

		// Token: 0x04000567 RID: 1383
		private CareerChoiceObject _shieldwallPassive2;

		// Token: 0x04000568 RID: 1384
		private CareerChoiceObject _shieldwallPassive3;

		// Token: 0x04000569 RID: 1385
		private CareerChoiceObject _shieldwallPassive4;

		// Token: 0x0400056A RID: 1386
		private CareerChoiceObject _shieldwallKeystone;

		// Token: 0x0400056B RID: 1387
		private CareerChoiceObject _ironDrakesPassive1;

		// Token: 0x0400056C RID: 1388
		private CareerChoiceObject _ironDrakesPassive2;

		// Token: 0x0400056D RID: 1389
		private CareerChoiceObject _ironDrakesPassive3;

		// Token: 0x0400056E RID: 1390
		private CareerChoiceObject _ironDrakesPassive4;

		// Token: 0x0400056F RID: 1391
		private CareerChoiceObject _ironDrakesKeystone;

		// Token: 0x04000570 RID: 1392
		private CareerChoiceObject _gromrilArmorPassive1;

		// Token: 0x04000571 RID: 1393
		private CareerChoiceObject _gromrilArmorPassive2;

		// Token: 0x04000572 RID: 1394
		private CareerChoiceObject _gromrilArmorPassive3;

		// Token: 0x04000573 RID: 1395
		private CareerChoiceObject _gromrilArmorPassive4;

		// Token: 0x04000574 RID: 1396
		private CareerChoiceObject _gromrilArmorKeystone;

		// Token: 0x04000575 RID: 1397
		private CareerChoiceObject _runeWeaponsPassive1;

		// Token: 0x04000576 RID: 1398
		private CareerChoiceObject _runeWeaponsPassive2;

		// Token: 0x04000577 RID: 1399
		private CareerChoiceObject _runeWeaponsPassive3;

		// Token: 0x04000578 RID: 1400
		private CareerChoiceObject _runeWeaponsPassive4;

		// Token: 0x04000579 RID: 1401
		private CareerChoiceObject _runeWeaponsKeystone;
	}
}
