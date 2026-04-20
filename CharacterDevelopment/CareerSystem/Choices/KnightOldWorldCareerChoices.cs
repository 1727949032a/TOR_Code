using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000149 RID: 329
	public class KnightOldWorldCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x0004E497 File Offset: 0x0004C697
		public KnightOldWorldCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0004E4A4 File Offset: 0x0004C6A4
		protected override void RegisterAll()
		{
			this._knightOldWorldRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("KnightOldWorldRoot"));
			this._secularOrdersKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secularOrdersKeystone".UnderscoreFirstCharToUpper()));
			this._secularOrdersPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secularOrdersPassive1".UnderscoreFirstCharToUpper()));
			this._secularOrdersPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secularOrdersPassive2".UnderscoreFirstCharToUpper()));
			this._secularOrdersPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secularOrdersPassive3".UnderscoreFirstCharToUpper()));
			this._secularOrdersPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_secularOrdersPassive4".UnderscoreFirstCharToUpper()));
			this._pathOfConquestKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfConquestKeystone".UnderscoreFirstCharToUpper()));
			this._pathOfConquestPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfConquestPassive1".UnderscoreFirstCharToUpper()));
			this._pathOfConquestPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfConquestPassive2".UnderscoreFirstCharToUpper()));
			this._pathOfConquestPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfConquestPassive3".UnderscoreFirstCharToUpper()));
			this._pathOfConquestPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfConquestPassive4".UnderscoreFirstCharToUpper()));
			this._squiresKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_squiresKeystone".UnderscoreFirstCharToUpper()));
			this._squiresPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_squiresPassive1".UnderscoreFirstCharToUpper()));
			this._squiresPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_squiresPassive2".UnderscoreFirstCharToUpper()));
			this._squiresPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_squiresPassive3".UnderscoreFirstCharToUpper()));
			this._squiresPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_squiresPassive4".UnderscoreFirstCharToUpper()));
			this._templarOrdersKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_templarOrdersKeystone".UnderscoreFirstCharToUpper()));
			this._templarOrdersPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_templarOrdersPassive1".UnderscoreFirstCharToUpper()));
			this._templarOrdersPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_templarOrdersPassive2".UnderscoreFirstCharToUpper()));
			this._templarOrdersPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_templarOrdersPassive3".UnderscoreFirstCharToUpper()));
			this._templarOrdersPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_templarOrdersPassive4".UnderscoreFirstCharToUpper()));
			this._pathOfVigilanceKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfVigilanceKeystone".UnderscoreFirstCharToUpper()));
			this._pathOfVigilancePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfVigilancePassive1".UnderscoreFirstCharToUpper()));
			this._pathOfVigilancePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfVigilancePassive2".UnderscoreFirstCharToUpper()));
			this._pathOfVigilancePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfVigilancePassive3".UnderscoreFirstCharToUpper()));
			this._pathOfVigilancePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfVigilancePassive4".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaosKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wrathAgainstChaosKeystone".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaosPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wrathAgainstChaosPassive1".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaosPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wrathAgainstChaosPassive2".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaosPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wrathAgainstChaosPassive3".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaosPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wrathAgainstChaosPassive4".UnderscoreFirstCharToUpper()));
			this._pathOfGloryKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfGloryKeystone".UnderscoreFirstCharToUpper()));
			this._pathOfGloryPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfGloryPassive1".UnderscoreFirstCharToUpper()));
			this._pathOfGloryPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfGloryPassive2".UnderscoreFirstCharToUpper()));
			this._pathOfGloryPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfGloryPassive3".UnderscoreFirstCharToUpper()));
			this._pathOfGloryPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_pathOfGloryPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0004E9C0 File Offset: 0x0004CBC0
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject knightOldWorldRoot = this._knightOldWorldRoot;
			CareerObject careerID = this.CareerID;
			string text = "Slay the Empire's foes with a Knightly Strike! Gain +20% personal 'Physical' melee damage on the next enemy hit within 15s. Every 'Keystone' career talent unlocked provides +1 charge of Knightly Strike. Each level in the One Handed skill increases the damage of Knightly Strike by 1%. (Ability charges by dealing 'Physical' melee damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyStrike";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			knightOldWorldRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._secularOrdersKeystone.Initialize(this.CareerID, "Knightly Strike gains a charge every 100 points in a melee weapon skill up to a max of 15.", "SecularOrders", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject pathOfConquestKeystone = this._pathOfConquestKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Knightly Strike now cleaves, and can be used at battle start.";
			string text4 = "PathOfConquest";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyStrike";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.TwoHanded }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			pathOfConquestKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject squiresKeystone = this._squiresKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Knightly Strike lasts +1s longer per 50 Riding, and grants +10% personal 'Physical' melee damage.";
			string text6 = "Squires";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyStrike";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.02f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			squiresKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			CareerChoiceObject templarOrdersKeystone = this._templarOrdersKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Knightly Strike also scales with Faith, and gains +1 charge.";
			string text8 = "TemplarOrders";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "KnightlyStrike";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.01f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			templarOrdersKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			this._pathOfVigilanceKeystone.Initialize(this.CareerID, "+20% personal attack speed during Knightly Strike, and it charges twice as fast.", "PathOfVigilance", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._wrathAgainstChaosKeystone.Initialize(this.CareerID, "Knightly Strike gains +25% 'Armour Penetration'.", "WrathAgainstChaos", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._pathOfGloryKeystone.Initialize(this.CareerID, "Your patron deity blesses your weapon. If no patron, +20% personal 'Physical' weapon damage.", "PathOfGlory", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0004ECC0 File Offset: 0x0004CEC0
		protected override void InitializePassives()
		{
			this._secularOrdersPassive1.Initialize(this.CareerID, "-25% 'Prestige' cost for upgrading 'Knight' troops.", "SecularOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, (CharacterObject characterObject) => characterObject.HasAttribute("Knightly"), false));
			CareerChoiceObject secularOrdersPassive = this._secularOrdersPassive2;
			CareerObject careerID = this.CareerID;
			string text = "+20 One/Two-handed skill for all 'Knight' troops.";
			string text2 = "SecularOrders";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 20f;
			List<string> list2 = new List<string>();
			list2.Add("TwoHanded");
			list2.Add("OneHanded");
			secularOrdersPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => characterObject.HasAttribute("Knightly")));
			this._secularOrdersPassive3.Initialize(this.CareerID, "-25% 'Gold' cost for upgrading 'Knight' troops.", "SecularOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.TroopUpgradeCost, true, (CharacterObject characterObject) => characterObject.HasAttribute("Knightly"), false));
			this._secularOrdersPassive4.Initialize(this.CareerID, "Can apply 'Secular Seals' to 'Templar Knights' and 'Templar Seals' to 'Secular Knights'.", "SecularOrders", false, ChoiceType.Passive, null, null);
			this._pathOfConquestPassive1.Initialize(this.CareerID, "+5% personal 'Physical' melee damage.", "PathOfConquest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._pathOfConquestPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "PathOfConquest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._pathOfConquestPassive3.Initialize(this.CareerID, "+40% charge damage bonus for your personal mount.", "PathOfConquest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(40f, PassiveEffectType.HorseChargeDamage, true, null, false));
			this._pathOfConquestPassive4.Initialize(this.CareerID, "+30 Polearm weapon skill for 'Knight' troops.", "PathOfConquest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, "Polearm", (CharacterObject characterObject) => characterObject.HasAttribute("Knightly")));
			this._squiresPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "Squires", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._squiresPassive2.Initialize(this.CareerID, "-25% wages for 'Knight' troops.", "Squires", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => characterObject.HasAttribute("Knightly"), false));
			this._squiresPassive3.Initialize(this.CareerID, "Wounded troops heal faster.", "Squires", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._squiresPassive4.Initialize(this.CareerID, "Victories against 'Non-Human' enemies give +100% 'Prestige'.", "Squires", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.Special, false, null, false));
			this._templarOrdersPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "TemplarOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._templarOrdersPassive2.Initialize(this.CareerID, "Gain Faith experience for slaying the forces of 'Undead' or 'Chaos'.", "TemplarOrders", false, ChoiceType.Passive, null, null);
			this._templarOrdersPassive3.Initialize(this.CareerID, "'Knight' troops that follow your patron deity gain +15% 'Physical' melee damage.", "TemplarOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.Character.HasAttribute("Knightly") && attacker.BelongsToMainParty() && mask == AttackTypeMask.Melee && Hero.MainHero.GetDominantReligion().ReligiousTroops.Contains((CharacterObject)attacker.Character)));
			this._templarOrdersPassive4.Initialize(this.CareerID, "+20% personal 'Physical' melee damage against the forces of 'Undead'.", "TemplarOrders", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsUndead() && attacker.IsMainAgent && mask == AttackTypeMask.Melee));
			this._pathOfVigilancePassive1.Initialize(this.CareerID, "+50% personal mount Hitpoints.", "PathOfVigilance", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseHealth, true, null, false));
			this._pathOfVigilancePassive2.Initialize(this.CareerID, "+6% personal 'Physical Resistance'.", "PathOfVigilance", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 6f), AttackTypeMask.Ranged | AttackTypeMask.Melee, null));
			this._pathOfVigilancePassive3.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "PathOfVigilance", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._pathOfVigilancePassive4.Initialize(this.CareerID, "+15% personal 'Ward Save' when using a shield.", "PathOfVigilance", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsMainAgent && victim.WieldedOffhandWeapon.IsShield()));
			this._wrathAgainstChaosPassive1.Initialize(this.CareerID, "Your party deals increased 'Holy' damage when facing the forces of 'Chaos'.", "WrathAgainstChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Holy, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.Character.Race != 0));
			this._wrathAgainstChaosPassive2.Initialize(this.CareerID, "+15% personal 'Magic Resistance'.", "WrathAgainstChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 15f), AttackTypeMask.Spell, null));
			this._wrathAgainstChaosPassive3.Initialize(this.CareerID, "+10% personal weapon swing speed.", "WrathAgainstChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SwingSpeed, true, null, false));
			this._wrathAgainstChaosPassive4.Initialize(this.CareerID, "+10% personal 'Armour Penetration' of melee attacks.", "WrathAgainstChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._pathOfGloryPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "PathOfGlory", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._pathOfGloryPassive2.Initialize(this.CareerID, "+10% 'Ward Save' for all 'Knight' troops.", "PathOfGlory", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsHero && victim.Character.IsKnightUnit()));
			this._pathOfGloryPassive3.Initialize(this.CareerID, "+6% personal 'Ward Save'.", "PathOfGlory", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 6f), AttackTypeMask.All, null));
			this._pathOfGloryPassive4.Initialize(this.CareerID, "'Knight' troops can now be given an additional 'Templar or Secular seal'.", "PathOfGlory", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x0400057A RID: 1402
		private CareerChoiceObject _knightOldWorldRoot;

		// Token: 0x0400057B RID: 1403
		private CareerChoiceObject _secularOrdersPassive1;

		// Token: 0x0400057C RID: 1404
		private CareerChoiceObject _secularOrdersPassive2;

		// Token: 0x0400057D RID: 1405
		private CareerChoiceObject _secularOrdersPassive3;

		// Token: 0x0400057E RID: 1406
		private CareerChoiceObject _secularOrdersPassive4;

		// Token: 0x0400057F RID: 1407
		private CareerChoiceObject _secularOrdersKeystone;

		// Token: 0x04000580 RID: 1408
		private CareerChoiceObject _pathOfConquestPassive1;

		// Token: 0x04000581 RID: 1409
		private CareerChoiceObject _pathOfConquestPassive2;

		// Token: 0x04000582 RID: 1410
		private CareerChoiceObject _pathOfConquestPassive3;

		// Token: 0x04000583 RID: 1411
		private CareerChoiceObject _pathOfConquestPassive4;

		// Token: 0x04000584 RID: 1412
		private CareerChoiceObject _pathOfConquestKeystone;

		// Token: 0x04000585 RID: 1413
		private CareerChoiceObject _squiresPassive1;

		// Token: 0x04000586 RID: 1414
		private CareerChoiceObject _squiresPassive2;

		// Token: 0x04000587 RID: 1415
		private CareerChoiceObject _squiresPassive3;

		// Token: 0x04000588 RID: 1416
		private CareerChoiceObject _squiresPassive4;

		// Token: 0x04000589 RID: 1417
		private CareerChoiceObject _squiresKeystone;

		// Token: 0x0400058A RID: 1418
		private CareerChoiceObject _templarOrdersKeystone;

		// Token: 0x0400058B RID: 1419
		private CareerChoiceObject _templarOrdersPassive1;

		// Token: 0x0400058C RID: 1420
		private CareerChoiceObject _templarOrdersPassive2;

		// Token: 0x0400058D RID: 1421
		private CareerChoiceObject _templarOrdersPassive3;

		// Token: 0x0400058E RID: 1422
		private CareerChoiceObject _templarOrdersPassive4;

		// Token: 0x0400058F RID: 1423
		private CareerChoiceObject _pathOfVigilanceKeystone;

		// Token: 0x04000590 RID: 1424
		private CareerChoiceObject _pathOfVigilancePassive1;

		// Token: 0x04000591 RID: 1425
		private CareerChoiceObject _pathOfVigilancePassive2;

		// Token: 0x04000592 RID: 1426
		private CareerChoiceObject _pathOfVigilancePassive3;

		// Token: 0x04000593 RID: 1427
		private CareerChoiceObject _pathOfVigilancePassive4;

		// Token: 0x04000594 RID: 1428
		private CareerChoiceObject _wrathAgainstChaosKeystone;

		// Token: 0x04000595 RID: 1429
		private CareerChoiceObject _wrathAgainstChaosPassive1;

		// Token: 0x04000596 RID: 1430
		private CareerChoiceObject _wrathAgainstChaosPassive2;

		// Token: 0x04000597 RID: 1431
		private CareerChoiceObject _wrathAgainstChaosPassive3;

		// Token: 0x04000598 RID: 1432
		private CareerChoiceObject _wrathAgainstChaosPassive4;

		// Token: 0x04000599 RID: 1433
		private CareerChoiceObject _pathOfGloryKeystone;

		// Token: 0x0400059A RID: 1434
		private CareerChoiceObject _pathOfGloryPassive1;

		// Token: 0x0400059B RID: 1435
		private CareerChoiceObject _pathOfGloryPassive2;

		// Token: 0x0400059C RID: 1436
		private CareerChoiceObject _pathOfGloryPassive3;

		// Token: 0x0400059D RID: 1437
		private CareerChoiceObject _pathOfGloryPassive4;
	}
}
