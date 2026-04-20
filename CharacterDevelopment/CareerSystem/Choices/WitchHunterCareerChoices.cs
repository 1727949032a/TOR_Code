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

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000157 RID: 343
	public class WitchHunterCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x06000909 RID: 2313 RVA: 0x0005C4D5 File Offset: 0x0005A6D5
		public WitchHunterCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0005C4E0 File Offset: 0x0005A6E0
		protected override void RegisterAll()
		{
			this._witchHunterRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("WitchHunterRoot"));
			this._huntTheWickedKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HuntTheWickedKeystone"));
			this._huntTheWickedPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HuntTheWickedPassive1"));
			this._huntTheWickedPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HuntTheWickedPassive2"));
			this._huntTheWickedPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HuntTheWickedPassive3"));
			this._huntTheWickedPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HuntTheWickedPassive4"));
			this._toolsOfJudgementKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ToolsOfJudgementKeystone"));
			this._toolsOfJudgementPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ToolsOfJudgementPassive1"));
			this._toolsOfJudgementPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ToolsOfJudgementPassive2"));
			this._toolsOfJudgementPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ToolsOfJudgementPassive3"));
			this._toolsOfJudgementPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ToolsOfJudgementPassive4"));
			this._silverHammerKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SilverHammerKeystone"));
			this._silverHammerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SilverHammerPassive1"));
			this._silverHammerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SilverHammerPassive2"));
			this._silverHammerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SilverHammerPassive3"));
			this._silverHammerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SilverHammerPassive4"));
			this._noRestAgainstEvilKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NoRestAgainstEvilKeystone"));
			this._noRestAgainstEvilPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NoRestAgainstEvilPassive1"));
			this._noRestAgainstEvilPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NoRestAgainstEvilPassive2"));
			this._noRestAgainstEvilPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NoRestAgainstEvilPassive3"));
			this._noRestAgainstEvilPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NoRestAgainstEvilPassive4"));
			this._swiftProcedureKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SwiftProcedureKeystone"));
			this._swiftProcedurePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SwiftProcedurePassive1"));
			this._swiftProcedurePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SwiftProcedurePassive2"));
			this._swiftProcedurePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SwiftProcedurePassive3"));
			this._swiftProcedurePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SwiftProcedurePassive4"));
			this._guiltyByAssociationKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GuiltyByAssociationKeystone"));
			this._guiltyByAssociationPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GuiltyByAssociationPassive1"));
			this._guiltyByAssociationPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GuiltyByAssociationPassive2"));
			this._guiltyByAssociationPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GuiltyByAssociationPassive3"));
			this._guiltyByAssociationPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GuiltyByAssociationPassive4"));
			this._endsJustifiesMeansKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EndsJustifiesMeansKeystone"));
			this._endsJustifiesMeansPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EndsJustifiesMeansPassive1"));
			this._endsJustifiesMeansPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EndsJustifiesMeansPassive2"));
			this._endsJustifiesMeansPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EndsJustifiesMeansPassive3"));
			this._endsJustifiesMeansPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EndsJustifiesMeansPassive4"));
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0005C94C File Offset: 0x0005AB4C
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject witchHunterRoot = this._witchHunterRoot;
			CareerObject careerID = this.CareerID;
			string text = "Accuse an enemy of Heresy! Place an Accusation Mark on an enemy for the next 8s, the first hit you inflict deals +20% 'Physical' damage. After a hit there is a 50% chance the foe stays marked. For every level of Gunpowder or Crossbow, increase Accusation Mark's chance to remain on the foe by 0.1%. (Ability charges by dealing ranged 'Physical' damage.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 0.1f + CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				TORSkills.GunPowder,
				DefaultSkills.Crossbow
			}, 0.001f, false, true);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			witchHunterRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject toolsOfJudgementKeystone = this._toolsOfJudgementKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Accusation also scales with the highest skill of either One/Two-handed and gains +6s.";
			string text4 = "ToolsOfJudgement";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_accusation";
			mutationObject.PropertyName = "ImbuedStatusEffectDuration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => 6;
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded
			}, 0.001f, true, false);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			toolsOfJudgementKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject huntTheWickedKeystone = this._huntTheWickedKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Accusation is now also charged by melee damage, and gains +40% 'Physical' damage.";
			string text6 = "HuntTheWicked";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_accusation";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "accusation_debuff_phy" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			huntTheWickedKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject silverHammerKeystone = this._silverHammerKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Accusation also scales with Faith, and gains +40% 'Holy' damage.";
			string text8 = "SilverHammer";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_accusation";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "accusation_debuff_holy" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			silverHammerKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject noRestAgainstEvilKeystone = this._noRestAgainstEvilKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Accusation now allows for 'Shield Penetration' and no longer risks losing its Mark on hit.";
			string text10 = "NoRestAgainstEvil";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "apply_accusation_selfbuff" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			noRestAgainstEvilKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject swiftProcedureKeystone = this._swiftProcedureKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Accusation also scales with Athletics and applies a swing/move speed decrease.";
			string text12 = "SwiftProcedure";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_accusation";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "accusation_debuff_mov", "accusation_debuff_ats" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			swiftProcedureKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			this._guiltyByAssociationKeystone.Initialize(this.CareerID, "Companions also charge Accusation. Companions/Retinue now benefit from your Mark.", "GuiltyByAssociation", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject endsJustifiesMeansKeystone = this._endsJustifiesMeansKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Accusation also scales with Rougery, overkilling an 'Accused' enemy spreads the Mark.";
			string text14 = "EndsJustifiesMeans";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "Accusation";
			mutationObject.PropertyName = "ScaleVariable1";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Roguery }, 0.001f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list11.Add(mutationObject);
			endsJustifiesMeansKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0005CE78 File Offset: 0x0005B078
		protected override void InitializePassives()
		{
			this._toolsOfJudgementPassive1.Initialize(this.CareerID, "+25 personal Hitpoints.", "ToolsOfJudgement", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			this._toolsOfJudgementPassive2.Initialize(this.CareerID, "+5 extra ammo per ammunition pouch you equip.", "ToolsOfJudgement", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Ammo, false, null, false));
			this._toolsOfJudgementPassive3.Initialize(this.CareerID, "+5% 'Physical' melee damage.", "ToolsOfJudgement", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._toolsOfJudgementPassive4.Initialize(this.CareerID, "Ranged headshot kills grant Roguery experience, twice for 'Accused' targets.", "ToolsOfJudgement", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, true, null, false));
			this._huntTheWickedPassive1.Initialize(this.CareerID, "Personal healing rate increased by +1.", "HuntTheWicked", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._huntTheWickedPassive2.Initialize(this.CareerID, "Gain 300% more 'Prestige' when fighting the forces of 'Chaos' or 'Undead'.", "HuntTheWicked", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(300f, PassiveEffectType.Special, false, null, false));
			this._huntTheWickedPassive3.Initialize(this.CareerID, "Gain +5% melee 'Physical' damage per equipped ranged weapon.", "HuntTheWicked", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, true, null, false));
			this._huntTheWickedPassive4.Initialize(this.CareerID, "+10% ranged 'Physical' damage for all 'Ranged' troops.", "HuntTheWicked", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsMainAgent && !attacker.IsHero && mask == AttackTypeMask.Ranged));
			this._silverHammerPassive1.Initialize(this.CareerID, "Gain Faith skill per kill when facing the forces of 'Chaos' or 'Undead'.", "SilverHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, false, null, false));
			this._silverHammerPassive2.Initialize(this.CareerID, "+10% 'Holy' damage for all units when facing the forces of 'Chaos' or 'Undead'.", "SilverHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Holy, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.Character.Race != 0));
			this._silverHammerPassive3.Initialize(this.CareerID, "'Sneak' attacks gain a 'Holy' damage boost based off Faith. (0.5% per level.)", "SilverHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0.005f, PassiveEffectType.Special, false, null, false));
			this._silverHammerPassive4.Initialize(this.CareerID, "Promote non 'Knight' tier 4+ troops to your personal Retinue.", "SilverHammer", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, true, null, false));
			this._noRestAgainstEvilPassive1.Initialize(this.CareerID, "+10% personal 'Holy' melee damage.", "NoRestAgainstEvil", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Holy, 10f), AttackTypeMask.Melee, null));
			CareerChoiceObject noRestAgainstEvilPassive = this._noRestAgainstEvilPassive2;
			CareerObject careerID = this.CareerID;
			string text = "'Ranged' troops recieve +50 to their ranged skills.";
			string text2 = "NoRestAgainstEvil";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 50f;
			List<string> list2 = new List<string>();
			list2.Add("Bow");
			list2.Add("Crossbow");
			list2.Add("Throwing");
			list2.Add("GunPowder");
			noRestAgainstEvilPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.IsRanged));
			this._noRestAgainstEvilPassive3.Initialize(this.CareerID, "Personal ranged weapons recieve +15% accuracy.", "NoRestAgainstEvil", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.AccuracyPenalty, true, null, false));
			this._noRestAgainstEvilPassive4.Initialize(this.CareerID, "+5 Companion limit.", "NoRestAgainstEvil", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._swiftProcedurePassive1.Initialize(this.CareerID, "+8 extra ammo per ammunition pouch you equip.", "SwiftProcedure", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(8f, PassiveEffectType.Ammo, false, null, false));
			this._swiftProcedurePassive2.Initialize(this.CareerID, "Personal accuracy movement penalty reduced by -10%.", "SwiftProcedure", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.RangedMovementPenalty, true, null, false));
			this._swiftProcedurePassive3.Initialize(this.CareerID, "+1 party move speed on campaign map.", "SwiftProcedure", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._swiftProcedurePassive4.Initialize(this.CareerID, "+10% personal weapon swing speed.", "SwiftProcedure", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SwingSpeed, true, null, false));
			this._endsJustifiesMeansPassive1.Initialize(this.CareerID, "+10% personal ranged 'Physical' damage.", "EndsJustifiesMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, null));
			this._endsJustifiesMeansPassive2.Initialize(this.CareerID, "+15% personal ranged 'Physical Resistance'.", "EndsJustifiesMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Ranged, null));
			this._endsJustifiesMeansPassive3.Initialize(this.CareerID, "+15% 'Armour Penetration' for personal melee attacks.", "EndsJustifiesMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-15f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._endsJustifiesMeansPassive4.Initialize(this.CareerID, "+20% 'Armour Penetration' for personal ranged attacks.", "EndsJustifiesMeans", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Ranged));
			this._guiltyByAssociationPassive1.Initialize(this.CareerID, "+25 personal Hitpoints.", "GuiltyByAssociation", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			this._guiltyByAssociationPassive2.Initialize(this.CareerID, "'Ranged' troops recieve +15% 'Holy' 'Ranged' damage.", "GuiltyByAssociation", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Holy, 15f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsMainAgent && mask == AttackTypeMask.Ranged));
			this._guiltyByAssociationPassive3.Initialize(this.CareerID, "Companions gain +25 Hitpoints.", "GuiltyByAssociation", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, false, null, false));
			this._guiltyByAssociationPassive4.Initialize(this.CareerID, "Headshot kills provide a temporary increase to reload/swing speed.", "GuiltyByAssociation", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x04000772 RID: 1906
		private CareerChoiceObject _witchHunterRoot;

		// Token: 0x04000773 RID: 1907
		private CareerChoiceObject _toolsOfJudgementKeystone;

		// Token: 0x04000774 RID: 1908
		private CareerChoiceObject _toolsOfJudgementPassive1;

		// Token: 0x04000775 RID: 1909
		private CareerChoiceObject _toolsOfJudgementPassive2;

		// Token: 0x04000776 RID: 1910
		private CareerChoiceObject _toolsOfJudgementPassive3;

		// Token: 0x04000777 RID: 1911
		private CareerChoiceObject _toolsOfJudgementPassive4;

		// Token: 0x04000778 RID: 1912
		private CareerChoiceObject _huntTheWickedKeystone;

		// Token: 0x04000779 RID: 1913
		private CareerChoiceObject _huntTheWickedPassive1;

		// Token: 0x0400077A RID: 1914
		private CareerChoiceObject _huntTheWickedPassive2;

		// Token: 0x0400077B RID: 1915
		private CareerChoiceObject _huntTheWickedPassive3;

		// Token: 0x0400077C RID: 1916
		private CareerChoiceObject _huntTheWickedPassive4;

		// Token: 0x0400077D RID: 1917
		private CareerChoiceObject _silverHammerKeystone;

		// Token: 0x0400077E RID: 1918
		private CareerChoiceObject _silverHammerPassive1;

		// Token: 0x0400077F RID: 1919
		private CareerChoiceObject _silverHammerPassive2;

		// Token: 0x04000780 RID: 1920
		private CareerChoiceObject _silverHammerPassive3;

		// Token: 0x04000781 RID: 1921
		private CareerChoiceObject _silverHammerPassive4;

		// Token: 0x04000782 RID: 1922
		private CareerChoiceObject _noRestAgainstEvilKeystone;

		// Token: 0x04000783 RID: 1923
		private CareerChoiceObject _noRestAgainstEvilPassive1;

		// Token: 0x04000784 RID: 1924
		private CareerChoiceObject _noRestAgainstEvilPassive2;

		// Token: 0x04000785 RID: 1925
		private CareerChoiceObject _noRestAgainstEvilPassive3;

		// Token: 0x04000786 RID: 1926
		private CareerChoiceObject _noRestAgainstEvilPassive4;

		// Token: 0x04000787 RID: 1927
		private CareerChoiceObject _swiftProcedureKeystone;

		// Token: 0x04000788 RID: 1928
		private CareerChoiceObject _swiftProcedurePassive1;

		// Token: 0x04000789 RID: 1929
		private CareerChoiceObject _swiftProcedurePassive2;

		// Token: 0x0400078A RID: 1930
		private CareerChoiceObject _swiftProcedurePassive3;

		// Token: 0x0400078B RID: 1931
		private CareerChoiceObject _swiftProcedurePassive4;

		// Token: 0x0400078C RID: 1932
		private CareerChoiceObject _guiltyByAssociationKeystone;

		// Token: 0x0400078D RID: 1933
		private CareerChoiceObject _guiltyByAssociationPassive1;

		// Token: 0x0400078E RID: 1934
		private CareerChoiceObject _guiltyByAssociationPassive2;

		// Token: 0x0400078F RID: 1935
		private CareerChoiceObject _guiltyByAssociationPassive3;

		// Token: 0x04000790 RID: 1936
		private CareerChoiceObject _guiltyByAssociationPassive4;

		// Token: 0x04000791 RID: 1937
		private CareerChoiceObject _endsJustifiesMeansKeystone;

		// Token: 0x04000792 RID: 1938
		private CareerChoiceObject _endsJustifiesMeansPassive1;

		// Token: 0x04000793 RID: 1939
		private CareerChoiceObject _endsJustifiesMeansPassive2;

		// Token: 0x04000794 RID: 1940
		private CareerChoiceObject _endsJustifiesMeansPassive3;

		// Token: 0x04000795 RID: 1941
		private CareerChoiceObject _endsJustifiesMeansPassive4;
	}
}
