using System;
using System.Collections.Generic;
using System.Linq;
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
	// Token: 0x02000155 RID: 341
	public class WarriorPriestUlricCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x0005AA68 File Offset: 0x00058C68
		public WarriorPriestUlricCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0005AA74 File Offset: 0x00058C74
		protected override void RegisterAll()
		{
			this._warriorPriestUlricRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_warriorPriestUlricRoot".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeakKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_crusherOfTheWeakKeystone".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeakPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_crusherOfTheWeakPassive1".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeakPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_crusherOfTheWeakPassive2".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeakPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_crusherOfTheWeakPassive3".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeakPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_crusherOfTheWeakPassive4".UnderscoreFirstCharToUpper()));
			this._wildPackKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wildPackKeystone".UnderscoreFirstCharToUpper()));
			this._wildPackPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wildPackPassive1".UnderscoreFirstCharToUpper()));
			this._wildPackPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wildPackPassive2".UnderscoreFirstCharToUpper()));
			this._wildPackPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wildPackPassive3".UnderscoreFirstCharToUpper()));
			this._wildPackPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_wildPackPassive4".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFatherKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfTheWinterFatherKeystone".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFatherPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfTheWinterFatherPassive1".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFatherPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfTheWinterFatherPassive2".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFatherPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfTheWinterFatherPassive3".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFatherPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_teachingsOfTheWinterFatherPassive4".UnderscoreFirstCharToUpper()));
			this._frostsBiteKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_frostsBiteKeystone".UnderscoreFirstCharToUpper()));
			this._frostsBitePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_frostsBitePassive1".UnderscoreFirstCharToUpper()));
			this._frostsBitePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_frostsBitePassive2".UnderscoreFirstCharToUpper()));
			this._frostsBitePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_frostsBitePassive3".UnderscoreFirstCharToUpper()));
			this._frostsBitePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_frostsBitePassive4".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolfKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runesOfTheWhiteWolfKeystone".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolfPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runesOfTheWhiteWolfPassive1".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolfPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runesOfTheWhiteWolfPassive2".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolfPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runesOfTheWhiteWolfPassive3".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolfPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_runesOfTheWhiteWolfPassive4".UnderscoreFirstCharToUpper()));
			this._furyOfWarKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_furyOfWarKeystone".UnderscoreFirstCharToUpper()));
			this._furyOfWarPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_furyOfWarPassive1".UnderscoreFirstCharToUpper()));
			this._furyOfWarPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_furyOfWarPassive2".UnderscoreFirstCharToUpper()));
			this._furyOfWarPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_furyOfWarPassive3".UnderscoreFirstCharToUpper()));
			this._furyOfWarPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_furyOfWarPassive4".UnderscoreFirstCharToUpper()));
			this._flameOfUlricKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_flameOfUlricKeystone".UnderscoreFirstCharToUpper()));
			this._flameOfUlricPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_flameOfUlricPassive1".UnderscoreFirstCharToUpper()));
			this._flameOfUlricPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_flameOfUlricPassive2".UnderscoreFirstCharToUpper()));
			this._flameOfUlricPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_flameOfUlricPassive3".UnderscoreFirstCharToUpper()));
			this._flameOfUlricPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_flameOfUlricPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0005AF94 File Offset: 0x00059194
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject warriorPriestUlricRoot = this._warriorPriestUlricRoot;
			CareerObject careerID = this.CareerID;
			string text = "Let all know the fury of the wolf god! Like Ulric and his axe Blitzbeil before you, slam your weapon into the earth, erupting the ground in a 2 meter radius. This attack cannot be parried. For every level in your highest melee weapon skill, increase Axe of Ulric's damage by 0.1%. (Ability charges by dealing melee 'Physical' damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.TwoHanded,
				DefaultSkills.OneHanded,
				DefaultSkills.Polearm
			}, 0.001f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			warriorPriestUlricRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject crusherOfTheWeakKeystone = this._crusherOfTheWeakKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Axe of Ulric knocks foes down.";
			string text4 = "CrusherOfTheWeak";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "AxeOfUlric";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "ulric_smash_knockdown" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			crusherOfTheWeakKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject wildPackKeystone = this._wildPackKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Axe of Ulric also scales with Leadership.";
			string text6 = "WildPack";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Leadership }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			wildPackKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject teachingsOfTheWinterFatherKeystone = this._teachingsOfTheWinterFatherKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Axe of Ulric also scales with Faith, and has its radius increased by 1 meter.";
			string text8 = "TeachingsOfTheWinterFather";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 1;
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			teachingsOfTheWinterFatherKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject frostsBiteKeystone = this._frostsBiteKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Axe of Ulric now deals 'Frost' damage, and enemies are slowed for 6s when hit.";
			string text10 = "FrostsBite";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "DamageType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => DamageType.Frost;
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "frost_bite_mov_90" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			frostsBiteKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject runesOfTheWhiteWolfKeystone = this._runesOfTheWhiteWolfKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Axe of Ulric now applies a damage over time effect to the foe.";
			string text12 = "RunesOfTheWhiteWolf";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "ulric_smash";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "white_wolf_dot" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			runesOfTheWhiteWolfKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			this._furyOfWarKeystone.Initialize(this.CareerID, "Axe of Ulric now charges twice as fast.", "FuryOfWar", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._flameOfUlricKeystone.Initialize(this.CareerID, "When Axe of Ulric is used, a random prayer becomes fully charged.", "FlameOfUlric", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0005B400 File Offset: 0x00059600
		protected override void InitializePassives()
		{
			this._crusherOfTheWeakPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "CrusherOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._crusherOfTheWeakPassive2.Initialize(this.CareerID, "+5% personal 'Physical' melee damage.", "CrusherOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._crusherOfTheWeakPassive3.Initialize(this.CareerID, "Deal +10% more personal 'Physical' melee damage to foes less than tier 4.", "CrusherOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && victim != null && !victim.IsHero && victim.Character.Level < 16));
			this._crusherOfTheWeakPassive4.Initialize(this.CareerID, "Prayers now start charged on battle start.", "CrusherOfTheWeak", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, true, null, false));
			this._wildPackPassive1.Initialize(this.CareerID, "+10% personal melee 'Physical Resistance'.", "WildPack", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._wildPackPassive2.Initialize(this.CareerID, "+10 increased party size.", "WildPack", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.PartySize, false, null, false));
			this._wildPackPassive3.Initialize(this.CareerID, "Personal healing rate increased by +1.", "WildPack", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._wildPackPassive4.Initialize(this.CareerID, "+1 party move speed on campaign map.", "WildPack", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._teachingsOfTheWinterFatherPassive1.Initialize(this.CareerID, "Wounded troops heal faster.", "TeachingsOfTheWinterFather", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._teachingsOfTheWinterFatherPassive2.Initialize(this.CareerID, "Praying at a shrine of Ulric, fully restores personal Hitpoints. (5-day cooldown.)", "TeachingsOfTheWinterFather", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._teachingsOfTheWinterFatherPassive3.Initialize(this.CareerID, "Melee attacks deal increased damage to shields.", "TeachingsOfTheWinterFather", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.BonusDamageShield, AttackTypeMask.Melee));
			this._teachingsOfTheWinterFatherPassive4.Initialize(this.CareerID, "+20% ranged 'Physical Resistance' for 'Melee' troops.", "TeachingsOfTheWinterFather", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsMainAgent && !victim.IsHero && !victim.Character.IsRanged && mask == AttackTypeMask.Ranged));
			this._frostsBitePassive1.Initialize(this.CareerID, "+10% personal 'Frost' damage.", "FrostsBite", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Frost, 10f), AttackTypeMask.Melee, null));
			this._frostsBitePassive2.Initialize(this.CareerID, "+10% 'Frost' damage for 'Melee' troops.", "FrostsBite", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Frost, 10f), AttackTypeMask.Melee, null));
			this._frostsBitePassive3.Initialize(this.CareerID, "Party is no longer affected by snow penalties.", "FrostsBite", false, ChoiceType.Passive, null, null);
			this._frostsBitePassive4.Initialize(this.CareerID, "+20% duration for 'Hex' prayers.", "FrostsBite", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.DebuffDuration, true, null, false));
			this._runesOfTheWhiteWolfPassive1.Initialize(this.CareerID, "Wolf heads/pelts now provide +5% personal 'Ward Save'.", "RunesOfTheWhiteWolf", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, true, null, false));
			this._runesOfTheWhiteWolfPassive2.Initialize(this.CareerID, "+15 personal Hitpoints.", "RunesOfTheWhiteWolf", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._runesOfTheWhiteWolfPassive3.Initialize(this.CareerID, "+20% duration for prayers.", "RunesOfTheWhiteWolf", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.BuffDuration, true, null, false));
			this._runesOfTheWhiteWolfPassive4.Initialize(this.CareerID, "+20% 'Ward Save' for 'Ulrician' troops.", "RunesOfTheWhiteWolf", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 20f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsPlayerTroop && victim.Character.UnitBelongsToCult("ulric")));
			this._furyOfWarPassive1.Initialize(this.CareerID, "+5% personal 'Physical' melee damage per equipped melee weapon.", "FuryOfWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, true, null, false));
			this._furyOfWarPassive2.Initialize(this.CareerID, "+10% personal weapon swing speed.", "FuryOfWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SwingSpeed, true, null, false));
			this._furyOfWarPassive3.Initialize(this.CareerID, "Victory against a stronger force refreshes your blessing of Ulric.", "FuryOfWar", false, ChoiceType.Passive, null, null);
			this._furyOfWarPassive4.Initialize(this.CareerID, "Hits below 25 damage no longer stagger you.", "FuryOfWar", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.ShruggedOff, false, null, false));
			this._flameOfUlricPassive1.Initialize(this.CareerID, "Radius of prayers is increased by +25%.", "FlameOfUlric", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.SpellRadius, true, null, false));
			this._flameOfUlricPassive2.Initialize(this.CareerID, "+15% personal 'Armour Penetration' for melee attacks.", "FlameOfUlric", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._flameOfUlricPassive3.Initialize(this.CareerID, "Victory against a stronger force provide +100% prestige.", "FlameOfUlric", false, ChoiceType.Passive, null, null);
			this._flameOfUlricPassive4.Initialize(this.CareerID, "Kills done by you or 'Ulrician' troops cause 25% morale damage to enemies.", "FlameOfUlric", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.MoraleDamageToEnemyOnKill, new DamageProportionTuple(DamageType.All, 25f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && attacker.Character.UnitBelongsToCult("ulric")));
		}

		// Token: 0x0400072A RID: 1834
		private CareerChoiceObject _warriorPriestUlricRoot;

		// Token: 0x0400072B RID: 1835
		private CareerChoiceObject _crusherOfTheWeakKeystone;

		// Token: 0x0400072C RID: 1836
		private CareerChoiceObject _crusherOfTheWeakPassive1;

		// Token: 0x0400072D RID: 1837
		private CareerChoiceObject _crusherOfTheWeakPassive2;

		// Token: 0x0400072E RID: 1838
		private CareerChoiceObject _crusherOfTheWeakPassive3;

		// Token: 0x0400072F RID: 1839
		private CareerChoiceObject _crusherOfTheWeakPassive4;

		// Token: 0x04000730 RID: 1840
		private CareerChoiceObject _wildPackKeystone;

		// Token: 0x04000731 RID: 1841
		private CareerChoiceObject _wildPackPassive1;

		// Token: 0x04000732 RID: 1842
		private CareerChoiceObject _wildPackPassive2;

		// Token: 0x04000733 RID: 1843
		private CareerChoiceObject _wildPackPassive3;

		// Token: 0x04000734 RID: 1844
		private CareerChoiceObject _wildPackPassive4;

		// Token: 0x04000735 RID: 1845
		private CareerChoiceObject _teachingsOfTheWinterFatherKeystone;

		// Token: 0x04000736 RID: 1846
		private CareerChoiceObject _teachingsOfTheWinterFatherPassive1;

		// Token: 0x04000737 RID: 1847
		private CareerChoiceObject _teachingsOfTheWinterFatherPassive2;

		// Token: 0x04000738 RID: 1848
		private CareerChoiceObject _teachingsOfTheWinterFatherPassive3;

		// Token: 0x04000739 RID: 1849
		private CareerChoiceObject _teachingsOfTheWinterFatherPassive4;

		// Token: 0x0400073A RID: 1850
		private CareerChoiceObject _frostsBiteKeystone;

		// Token: 0x0400073B RID: 1851
		private CareerChoiceObject _frostsBitePassive1;

		// Token: 0x0400073C RID: 1852
		private CareerChoiceObject _frostsBitePassive2;

		// Token: 0x0400073D RID: 1853
		private CareerChoiceObject _frostsBitePassive3;

		// Token: 0x0400073E RID: 1854
		private CareerChoiceObject _frostsBitePassive4;

		// Token: 0x0400073F RID: 1855
		private CareerChoiceObject _runesOfTheWhiteWolfKeystone;

		// Token: 0x04000740 RID: 1856
		private CareerChoiceObject _runesOfTheWhiteWolfPassive1;

		// Token: 0x04000741 RID: 1857
		private CareerChoiceObject _runesOfTheWhiteWolfPassive2;

		// Token: 0x04000742 RID: 1858
		private CareerChoiceObject _runesOfTheWhiteWolfPassive3;

		// Token: 0x04000743 RID: 1859
		private CareerChoiceObject _runesOfTheWhiteWolfPassive4;

		// Token: 0x04000744 RID: 1860
		private CareerChoiceObject _furyOfWarKeystone;

		// Token: 0x04000745 RID: 1861
		private CareerChoiceObject _furyOfWarPassive1;

		// Token: 0x04000746 RID: 1862
		private CareerChoiceObject _furyOfWarPassive2;

		// Token: 0x04000747 RID: 1863
		private CareerChoiceObject _furyOfWarPassive3;

		// Token: 0x04000748 RID: 1864
		private CareerChoiceObject _furyOfWarPassive4;

		// Token: 0x04000749 RID: 1865
		private CareerChoiceObject _flameOfUlricKeystone;

		// Token: 0x0400074A RID: 1866
		private CareerChoiceObject _flameOfUlricPassive1;

		// Token: 0x0400074B RID: 1867
		private CareerChoiceObject _flameOfUlricPassive2;

		// Token: 0x0400074C RID: 1868
		private CareerChoiceObject _flameOfUlricPassive3;

		// Token: 0x0400074D RID: 1869
		private CareerChoiceObject _flameOfUlricPassive4;
	}
}
