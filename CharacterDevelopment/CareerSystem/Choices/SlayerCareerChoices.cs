using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000150 RID: 336
	public class SlayerCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008E4 RID: 2276 RVA: 0x000552F0 File Offset: 0x000534F0
		public SlayerCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000552FC File Offset: 0x000534FC
		protected override void RegisterAll()
		{
			this._slayerRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SlayerRoot"));
			this._axeOfGrimnirPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_axeOfGrimnirPassive1".UnderscoreFirstCharToUpper()));
			this._axeOfGrimnirPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_axeOfGrimnirPassive2".UnderscoreFirstCharToUpper()));
			this._axeOfGrimnirPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_axeOfGrimnirPassive3".UnderscoreFirstCharToUpper()));
			this._axeOfGrimnirPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_axeOfGrimnirPassive4".UnderscoreFirstCharToUpper()));
			this._axeOfGrimnirKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_axeOfGrimnirKeystone".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestorsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shameOfTheAncestorsPassive1".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestorsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shameOfTheAncestorsPassive2".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestorsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shameOfTheAncestorsPassive3".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestorsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shameOfTheAncestorsPassive4".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestorsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_shameOfTheAncestorsKeystone".UnderscoreFirstCharToUpper()));
			this._deadlyDeterminationPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_deadlyDeterminationPassive1".UnderscoreFirstCharToUpper()));
			this._deadlyDeterminationPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_deadlyDeterminationPassive2".UnderscoreFirstCharToUpper()));
			this._deadlyDeterminationPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_deadlyDeterminationPassive3".UnderscoreFirstCharToUpper()));
			this._deadlyDeterminationPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_deadlyDeterminationPassive4".UnderscoreFirstCharToUpper()));
			this._deadlyDeterminationKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_deadlyDeterminationKeystone".UnderscoreFirstCharToUpper()));
			this._urkSlayerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_urkSlayerPassive1".UnderscoreFirstCharToUpper()));
			this._urkSlayerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_urkSlayerPassive2".UnderscoreFirstCharToUpper()));
			this._urkSlayerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_urkSlayerPassive3".UnderscoreFirstCharToUpper()));
			this._urkSlayerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_urkSlayerPassive4".UnderscoreFirstCharToUpper()));
			this._urkSlayerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_urkSlayerKeystone".UnderscoreFirstCharToUpper()));
			this._giantSlayerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giantSlayerPassive1".UnderscoreFirstCharToUpper()));
			this._giantSlayerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giantSlayerPassive2".UnderscoreFirstCharToUpper()));
			this._giantSlayerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giantSlayerPassive3".UnderscoreFirstCharToUpper()));
			this._giantSlayerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giantSlayerPassive4".UnderscoreFirstCharToUpper()));
			this._giantSlayerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giantSlayerKeystone".UnderscoreFirstCharToUpper()));
			this._baneOfChaosPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_baneOfChaosPassive1".UnderscoreFirstCharToUpper()));
			this._baneOfChaosPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_baneOfChaosPassive2".UnderscoreFirstCharToUpper()));
			this._baneOfChaosPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_baneOfChaosPassive3".UnderscoreFirstCharToUpper()));
			this._baneOfChaosPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_baneOfChaosPassive4".UnderscoreFirstCharToUpper()));
			this._baneOfChaosKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_baneOfChaosKeystone".UnderscoreFirstCharToUpper()));
			this._theLastJourneyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_theLastJourneyPassive1".UnderscoreFirstCharToUpper()));
			this._theLastJourneyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_theLastJourneyPassive2".UnderscoreFirstCharToUpper()));
			this._theLastJourneyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_theLastJourneyPassive3".UnderscoreFirstCharToUpper()));
			this._theLastJourneyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_theLastJourneyPassive4".UnderscoreFirstCharToUpper()));
			this._theLastJourneyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_theLastJourneyKeystone".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00055818 File Offset: 0x00053A18
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject slayerRoot = this._slayerRoot;
			CareerObject careerID = this.CareerID;
			string text = "By Grimnir's axe, we shall have vengeance! Every slayer must attone for their crimes by Doom Seeking. When Doom Seeking, gain +20% running and weapon swing speed for 20s. For every kill made when Doom Seeking, gain a stack of Doom Seeker. Increasing your melee 'Physical' damage by +1% until the end of the battle. For every level of Athletics gain +0.02s of Doom Seeking. (Ability is charged by dealing damage and a bonus for killing enemies. Keystone perks increase required damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.02f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			slayerRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject axeOfGrimnirKeystone = this._axeOfGrimnirKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Doom Seeking also scales with Faith.";
			string text4 = "AxeOfGrimnir";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.02f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			axeOfGrimnirKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			this._shameOfTheAncestorsKeystone.Initialize(this.CareerID, "When a 'Slayer' troop dies, gain a stack of Doom Seeker.", "ShameOfTheAncestors", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject deadlyDeterminationKeystone = this._deadlyDeterminationKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Doom Seeking also scales with One-Handed.";
			string text6 = "DeadlyDetermination";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.OneHanded }, 0.02f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			deadlyDeterminationKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject urkSlayerKeystone = this._urkSlayerKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "When Doom Seeking, gain +50% melee 'Physical' damage.";
			string text8 = "UrkSlayer";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "doom_seeking_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			urkSlayerKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject giantSlayerKeystone = this._giantSlayerKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Doom Seeking also scales with Two-Handed, and begins battle charged.";
			string text10 = "GiantSlayer";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.2f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.TwoHanded }, 0.02f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			giantSlayerKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			this._baneOfChaosKeystone.Initialize(this.CareerID, "+0.1% 'Physical Resistance', for every kill made when Doom Seeking.", "BaneOfChaos", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject theLastJourneyKeystone = this._theLastJourneyKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "When Doom Seeking, your attacks become unparryable.";
			string text12 = "LastJourney";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_doom_seeking";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "doom_seeking_unblockable" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list7.Add(mutationObject);
			theLastJourneyKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00055BAC File Offset: 0x00053DAC
		protected override void InitializePassives()
		{
			this._axeOfGrimnirPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "AxeOfGrimnir", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._axeOfGrimnirPassive2.Initialize(this.CareerID, "+10% personal melee 'Physical' damage.", "AxeOfGrimnir", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._axeOfGrimnirPassive3.Initialize(this.CareerID, "Slaying a foe in melee provides Faith experience.", "AxeOfGrimnir", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._axeOfGrimnirPassive4.Initialize(this.CareerID, "Praying at Shrines of Grimnir provides twice the amount of 'Slayer' troops.", "AxeOfGrimnir", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._shameOfTheAncestorsPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "ShameOfTheAncestors", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._shameOfTheAncestorsPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "ShameOfTheAncestors", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._shameOfTheAncestorsPassive3.Initialize(this.CareerID, "+1.5 personal healing rate.", "ShameOfTheAncestors", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1.5f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._shameOfTheAncestorsPassive4.Initialize(this.CareerID, "Allow troops to take the slayer oath, converting them into a 'Slayer' troop.", "ShameOfTheAncestors", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._deadlyDeterminationPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "DeadlyDetermination", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			CareerChoiceObject deadlyDeterminationPassive = this._deadlyDeterminationPassive2;
			CareerObject careerID = this.CareerID;
			string text = "+50 One-Handed skill for all 'Slayer' troops.";
			string text2 = "DeadlyDetermination";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 50f;
			List<string> list2 = new List<string>();
			list2.Add("OneHanded");
			deadlyDeterminationPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.StringId.Contains("slayer")));
			this._deadlyDeterminationPassive3.Initialize(this.CareerID, "+15% personal weapon swing speed.", "DeadlyDetermination", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.SwingSpeed, true, null, false));
			this._deadlyDeterminationPassive4.Initialize(this.CareerID, "If armour weight is less than 9, gain +10% 'Physical' damage when losing 50 Hitpoints.", "DeadlyDetermination", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 9f, true) && CareerChoicesHelper.HealthLostCheck(attacker, 50f)));
			this._urkSlayerPassive1.Initialize(this.CareerID, "+15% personal movement speed.", "UrkSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.MovementSpeed, true, null, false));
			this._urkSlayerPassive2.Initialize(this.CareerID, "If armour weight is less than 9, gain +15% personal 'Physical' damage to Greenskin forces.", "UrkSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 9f, true) && (victim.Character as CharacterObject).IsGreenskin()));
			this._urkSlayerPassive3.Initialize(this.CareerID, "+40% personal ranged 'Physical Resistance'.", "UrkSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 40f), AttackTypeMask.Ranged, null));
			this._urkSlayerPassive4.Initialize(this.CareerID, "Deal double melee damage to shields.", "UrkSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(200f, PassiveEffectType.BonusDamageShield, true, null, false));
			this._giantSlayerPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "GiantSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._giantSlayerPassive2.Initialize(this.CareerID, "If armour weight is less than 9, +25% personal melee damage to mounted/monsterous troops.", "GiantSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 25f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 9f, true) && (victim.Character as CharacterObject).IsLargeTarget()));
			CareerChoiceObject giantSlayerPassive = this._giantSlayerPassive3;
			CareerObject careerID2 = this.CareerID;
			string text3 = "+50 Two-Handed skill for all 'Slayer' troops.";
			string text4 = "GiantSlayer";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list3 = null;
			float num2 = 50f;
			List<string> list4 = new List<string>();
			list4.Add("TwoHanded");
			giantSlayerPassive.Initialize(careerID2, text3, text4, flag2, choiceType2, list3, new CareerChoiceObject.PassiveEffect(num2, list4, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.StringId.Contains("slayer")));
			this._giantSlayerPassive4.Initialize(this.CareerID, "You can no longer be staggered by damage.", "GiantSlayer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1000f, PassiveEffectType.ShruggedOff, false, null, false));
			this._baneOfChaosPassive1.Initialize(this.CareerID, "If armour weight is less than 9, gain +20% 'Spell Resistance'.", "BaneOfChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 20f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Spell && victim.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(victim, 9f, true)));
			this._baneOfChaosPassive2.Initialize(this.CareerID, "+2 personal healing rate.", "BaneOfChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._baneOfChaosPassive3.Initialize(this.CareerID, "+25% personal 'Armor Penetration' for melee attacks.", "BaneOfChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._baneOfChaosPassive4.Initialize(this.CareerID, "If armour weight is less than 9, gain +20% personal melee damage against the forces of Chaos.", "BaneOfChaos", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 9f, true) && (victim.Character.Culture.StringId == "chaos_culture" || victim.Character.Culture.StringId == "steppe_bandits" || (victim.Character as CharacterObject).IsBeastman())));
			this._theLastJourneyPassive1.Initialize(this.CareerID, "+15 personal Hitpoints.", "LastJourney", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Health, false, null, false));
			this._theLastJourneyPassive2.Initialize(this.CareerID, "If armour weight is less than 9, gain +25% personal melee 'Physical Resistance'.", "LastJourney", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 25f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && victim.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(victim, 9f, true)));
			this._theLastJourneyPassive3.Initialize(this.CareerID, "+15% melee 'Physical Resistance' for all 'Slayer' troops.", "LastJourney", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Melee && !victim.IsHero && victim.Character.StringId.Contains("slayer")));
			this._theLastJourneyPassive4.Initialize(this.CareerID, "+40% ranged 'Physical Resistance' for all 'Slayer' troops and companions.", "LastJourney", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 40f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => mask == AttackTypeMask.Ranged && !victim.IsHero && victim.Character.StringId.Contains("slayer")));
		}

		// Token: 0x04000676 RID: 1654
		private CareerChoiceObject _slayerRoot;

		// Token: 0x04000677 RID: 1655
		private CareerChoiceObject _axeOfGrimnirPassive1;

		// Token: 0x04000678 RID: 1656
		private CareerChoiceObject _axeOfGrimnirPassive2;

		// Token: 0x04000679 RID: 1657
		private CareerChoiceObject _axeOfGrimnirPassive3;

		// Token: 0x0400067A RID: 1658
		private CareerChoiceObject _axeOfGrimnirPassive4;

		// Token: 0x0400067B RID: 1659
		private CareerChoiceObject _axeOfGrimnirKeystone;

		// Token: 0x0400067C RID: 1660
		private CareerChoiceObject _shameOfTheAncestorsPassive1;

		// Token: 0x0400067D RID: 1661
		private CareerChoiceObject _shameOfTheAncestorsPassive2;

		// Token: 0x0400067E RID: 1662
		private CareerChoiceObject _shameOfTheAncestorsPassive3;

		// Token: 0x0400067F RID: 1663
		private CareerChoiceObject _shameOfTheAncestorsPassive4;

		// Token: 0x04000680 RID: 1664
		private CareerChoiceObject _shameOfTheAncestorsKeystone;

		// Token: 0x04000681 RID: 1665
		private CareerChoiceObject _deadlyDeterminationPassive1;

		// Token: 0x04000682 RID: 1666
		private CareerChoiceObject _deadlyDeterminationPassive2;

		// Token: 0x04000683 RID: 1667
		private CareerChoiceObject _deadlyDeterminationPassive3;

		// Token: 0x04000684 RID: 1668
		private CareerChoiceObject _deadlyDeterminationPassive4;

		// Token: 0x04000685 RID: 1669
		private CareerChoiceObject _deadlyDeterminationKeystone;

		// Token: 0x04000686 RID: 1670
		private CareerChoiceObject _urkSlayerPassive1;

		// Token: 0x04000687 RID: 1671
		private CareerChoiceObject _urkSlayerPassive2;

		// Token: 0x04000688 RID: 1672
		private CareerChoiceObject _urkSlayerPassive3;

		// Token: 0x04000689 RID: 1673
		private CareerChoiceObject _urkSlayerPassive4;

		// Token: 0x0400068A RID: 1674
		private CareerChoiceObject _urkSlayerKeystone;

		// Token: 0x0400068B RID: 1675
		private CareerChoiceObject _giantSlayerPassive1;

		// Token: 0x0400068C RID: 1676
		private CareerChoiceObject _giantSlayerPassive2;

		// Token: 0x0400068D RID: 1677
		private CareerChoiceObject _giantSlayerPassive3;

		// Token: 0x0400068E RID: 1678
		private CareerChoiceObject _giantSlayerPassive4;

		// Token: 0x0400068F RID: 1679
		private CareerChoiceObject _giantSlayerKeystone;

		// Token: 0x04000690 RID: 1680
		private CareerChoiceObject _baneOfChaosPassive1;

		// Token: 0x04000691 RID: 1681
		private CareerChoiceObject _baneOfChaosPassive2;

		// Token: 0x04000692 RID: 1682
		private CareerChoiceObject _baneOfChaosPassive3;

		// Token: 0x04000693 RID: 1683
		private CareerChoiceObject _baneOfChaosPassive4;

		// Token: 0x04000694 RID: 1684
		private CareerChoiceObject _baneOfChaosKeystone;

		// Token: 0x04000695 RID: 1685
		private CareerChoiceObject _theLastJourneyPassive1;

		// Token: 0x04000696 RID: 1686
		private CareerChoiceObject _theLastJourneyPassive2;

		// Token: 0x04000697 RID: 1687
		private CareerChoiceObject _theLastJourneyPassive3;

		// Token: 0x04000698 RID: 1688
		private CareerChoiceObject _theLastJourneyPassive4;

		// Token: 0x04000699 RID: 1689
		private CareerChoiceObject _theLastJourneyKeystone;
	}
}
