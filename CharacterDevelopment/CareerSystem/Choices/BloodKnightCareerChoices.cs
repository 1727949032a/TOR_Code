using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000142 RID: 322
	public class BloodKnightCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x06000897 RID: 2199 RVA: 0x000473B6 File Offset: 0x000455B6
		public BloodKnightCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000473C4 File Offset: 0x000455C4
		protected override void RegisterAll()
		{
			this._bloodKnightRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BloodKnightRoot"));
			this._peerlessWarriorKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PeerlessWarriorKeystone"));
			this._peerlessWarriorPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PeerlessWarriorPassive1"));
			this._peerlessWarriorPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PeerlessWarriorPassive2"));
			this._peerlessWarriorPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PeerlessWarriorPassive3"));
			this._peerlessWarriorPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PeerlessWarriorPassive4"));
			this._nightRiderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NightRiderKeystone"));
			this._nightRiderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NightRiderPassive1"));
			this._nightRiderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NightRiderPassive2"));
			this._nightRiderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NightRiderPassive3"));
			this._nightRiderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("NightRiderPassive4"));
			this._bladeMasterKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BladeMasterKeystone"));
			this._bladeMasterPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BladeMasterPassive1"));
			this._bladeMasterPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BladeMasterPassive2"));
			this._bladeMasterPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BladeMasterPassive3"));
			this._bladeMasterPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("BladeMasterPassive4"));
			this._doomRiderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DoomRiderKeystone"));
			this._doomRiderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DoomRiderPassive1"));
			this._doomRiderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DoomRiderPassive2"));
			this._doomRiderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DoomRiderPassive3"));
			this._doomRiderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DoomRiderPassive4"));
			this._controlledHungerKeyStone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ControlledHungerKeystone"));
			this._controlledHungerPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ControlledHungerPassive1"));
			this._controlledHungerPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ControlledHungerPassive2"));
			this._controlledHungerPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ControlledHungerPassive3"));
			this._controlledHungerPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("ControlledHungerPassive4"));
			this._avatarOfDeathKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("AvatarOfDeathKeystone"));
			this._avatarOfDeathPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("AvatarOfDeathPassive1"));
			this._avatarOfDeathPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("AvatarOfDeathPassive2"));
			this._avatarOfDeathPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("AvatarOfDeathPassive3"));
			this._avatarOfDeathPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("AvatarOfDeathPassive4"));
			this._dreadKnightKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DreadKnightKeystone"));
			this._dreadKnightPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DreadKnightPassive1"));
			this._dreadKnightPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DreadKnightPassive2"));
			this._dreadKnightPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DreadKnightPassive3"));
			this._dreadKnightPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DreadKnightPassive4"));
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00047830 File Offset: 0x00045A30
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject bloodKnightRoot = this._bloodKnightRoot;
			CareerObject careerID = this.CareerID;
			string text = "The Ordo Draconis shall rise once again! Channel your urges into a Red Fury towards the foe, and slay them in The Wanderer's name! For the next 6s, gain +45% 'Physical' melee damage and +20% 'Physical Resistance'. Red Fury's buffs increase by 0.05% per skill level of the currently equipped melee weapon. (Ability charges by killing enemies.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, true);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, true);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, true);
			mutationObject.MutationType = OperationType.Add;
			list4.Add(mutationObject);
			bloodKnightRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._nightRiderKeystone.Initialize(this.CareerID, "Red Fury can now be charged by your Companion's kills.", "NightRider", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			CareerChoiceObject bladeMasterKeystone = this._bladeMasterKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Red Fury now scales with every melee weapon skill regardless of equipped weapons.";
			string text4 = "BladeMaster";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list5.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => -CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject>
			{
				DefaultSkills.OneHanded,
				DefaultSkills.TwoHanded,
				DefaultSkills.Polearm
			}, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list10.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "ParticleId";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => "redfury_rage_2";
			mutationObject.MutationType = OperationType.Replace;
			list11.Add(mutationObject);
			bladeMasterKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject peerlessWarriorKeystone = this._peerlessWarriorKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Red Fury also scales with Athletics, and provides a +20% personal movement speed increase.";
			string text6 = "PeerlessWarrior";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list12.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list13.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Athletics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list14.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list15 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_red_fury";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "redfury_effect_mov" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list15.Add(mutationObject);
			peerlessWarriorKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject doomRiderKeystone = this._doomRiderKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Red Fury also scales with Tactics, and now applies to nearby troops.";
			string text8 = "DoomRider";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list16 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Tactics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list16.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list17 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Tactics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list17.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list18 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Tactics }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list18.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list19 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RedFury";
			mutationObject.PropertyName = "AbilityTargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => AbilityTargetType.AlliesInAOE;
			mutationObject.MutationType = OperationType.Replace;
			list19.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list20 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_red_fury";
			mutationObject.PropertyName = "TargetType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => TargetType.Friendly;
			mutationObject.MutationType = OperationType.Replace;
			list20.Add(mutationObject);
			doomRiderKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject controlledHungerKeyStone = this._controlledHungerKeyStone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Red Fury duration is doubled.";
			string text10 = "ControlledHunger";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list21 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "RedFury";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => originalValue;
			mutationObject.MutationType = OperationType.Add;
			list21.Add(mutationObject);
			controlledHungerKeyStone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject avatarOfDeathKeystone = this._avatarOfDeathKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Red Fury's 'Physical Resistance' turns into 'Ward Save', and provides weapon swing speed.";
			string text12 = "AvatarOfDeath";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list22 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_red_fury";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "redfury_effect_ats" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list22.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list23 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "DamageType";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => DamageType.All;
			mutationObject.MutationType = OperationType.Replace;
			list23.Add(mutationObject);
			avatarOfDeathKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject dreadKnightKeystone = this._dreadKnightKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Red Fury also scales with Riding. Kills made during Red Fury increase duration by +2s.";
			string text14 = "DreadKnight";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list24 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list24.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list25 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list25.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list26 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "redfury_effect_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { DefaultSkills.Riding }, 0.0005f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list26.Add(mutationObject);
			dreadKnightKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00048360 File Offset: 0x00046560
		protected override void InitializePassives()
		{
			this._peerlessWarriorPassive1.Initialize(this.CareerID, "+25 personal Hitpoints.", "PeerlessWarrior", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			this._peerlessWarriorPassive2.Initialize(this.CareerID, "+10% personal 'Physical' melee damage.", "PeerlessWarrior", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._peerlessWarriorPassive3.Initialize(this.CareerID, "+20% experience gains by tier 4+ troops.", "PeerlessWarrior", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._peerlessWarriorPassive4.Initialize(this.CareerID, "+100 experience daily in a random melee weapon skill.", "PeerlessWarrior", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.Special, false, null, false));
			this._nightRiderPassive1.Initialize(this.CareerID, "+25 personal Hitpoints.", "NightRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			CareerChoiceObject nightRiderPassive = this._nightRiderPassive2;
			CareerObject careerID = this.CareerID;
			string text = "+20 to all melee skills of 'Lesser Undead', and 'Vampire' troops.";
			string text2 = "NightRider";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Passive;
			List<CareerChoiceObject.MutationObject> list = null;
			float num = 20f;
			List<string> list2 = new List<string>();
			list2.Add("TwoHanded");
			list2.Add("OneHanded");
			nightRiderPassive.Initialize(careerID, text, text2, flag, choiceType, list, new CareerChoiceObject.PassiveEffect(num, list2, (CharacterObject characterObject) => !characterObject.IsHero && (characterObject.IsUndead() || characterObject.IsVampire())));
			this._nightRiderPassive3.Initialize(this.CareerID, "+50% faster raiding speed during the night.", "NightRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, true, null, false));
			this._nightRiderPassive4.Initialize(this.CareerID, "Personal damage against shields is increased.", "NightRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.BonusDamageShield, AttackTypeMask.Melee));
			this._bladeMasterPassive1.Initialize(this.CareerID, "+5% personal 'Physical' melee damage.", "BladeMaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._bladeMasterPassive2.Initialize(this.CareerID, "Personal healing rate increased by +3.", "BladeMaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._bladeMasterPassive3.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "BladeMaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._bladeMasterPassive4.Initialize(this.CareerID, "Raiding now provides personal weapon experience and troop experience.", "BladeMaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._doomRiderPassive1.Initialize(this.CareerID, "+15% personal 'Physical' melee damage.", "DoomRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Melee, null));
			this._doomRiderPassive2.Initialize(this.CareerID, "-10% 'Dark Energy' upkeep for 'Vampire' troops.", "DoomRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.IsVampire() && characterObject.IsKnightUnit(), false));
			this._doomRiderPassive3.Initialize(this.CareerID, "+2 party move speed on campaign map.", "DoomRider", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(2f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._doomRiderPassive4.Initialize(this.CareerID, "+5% chance defeated 'Humans' become 'Vampire' troops, 10% for tier 4+ troops.", "DoomRider", false, ChoiceType.Passive, null, null);
			this._controlledHungerPassive1.Initialize(this.CareerID, "Sunlight no longer weakens you.", "ControlledHunger", false, ChoiceType.Passive, null, null);
			this._controlledHungerPassive2.Initialize(this.CareerID, "+25 personal Hitpoints.", "ControlledHunger", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Health, false, null, false));
			this._controlledHungerPassive3.Initialize(this.CareerID, "+35% personal mount Hitpoints.", "ControlledHunger", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(35f, PassiveEffectType.HorseHealth, true, null, false));
			this._controlledHungerPassive4.Initialize(this.CareerID, "For every 200 damage you deal, restore 1 Hitpoint up to a max of 5 per hit.", "ControlledHunger", false, ChoiceType.Passive, null, null);
			this._avatarOfDeathPassive1.Initialize(this.CareerID, "+15% 'Physical Resistance'.", "AvatarOfDeath", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 15f), AttackTypeMask.Ranged | AttackTypeMask.Melee, null));
			this._avatarOfDeathPassive2.Initialize(this.CareerID, "-20% 'Dark Energy' upkeep costs for 'Vampire' troops.", "AvatarOfDeath", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.CustomResourceUpkeepModifier, true, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.IsVampire() && characterObject.IsKnightUnit(), false));
			this._avatarOfDeathPassive3.Initialize(this.CareerID, "+20% personal 'Spell Resistance'.", "AvatarOfDeath", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 20f), AttackTypeMask.Spell, null));
			this._avatarOfDeathPassive4.Initialize(this.CareerID, "+15% 'Ward Save' for 'Vampire' troops.", "AvatarOfDeath", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 15f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsHero && victim.Character.IsVampire()));
			this._dreadKnightPassive1.Initialize(this.CareerID, "+35 personal Hitpoints.", "DreadKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(35f, PassiveEffectType.Health, false, null, false));
			this._dreadKnightPassive2.Initialize(this.CareerID, "+50% charge damage bonus for your mount.", "DreadKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.HorseChargeDamage, true, null, false));
			this._dreadKnightPassive3.Initialize(this.CareerID, "+20% 'Physical' melee damage for 'Cavalry' troops.", "DreadKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 20f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsHero && attacker.HasMount && mask == AttackTypeMask.Melee));
			this._dreadKnightPassive4.Initialize(this.CareerID, "+20% personal 'Armour Penetration' for melee attacks.", "DreadKnight", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0004890C File Offset: 0x00046B0C
		public override void InitialCareerSetup()
		{
			Hero mainHero = Hero.MainHero;
			mainHero.ClearPerks();
			mainHero.SetSkillValue(TORSkills.Faith, 0);
			int focus = Hero.MainHero.HeroDeveloper.GetFocus(TORSkills.Faith);
			mainHero.HeroDeveloper.RemoveFocus(TORSkills.Faith, focus);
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
			mainHero.SetSkillValue(TORSkills.Spellcraft, 0);
			int focus2 = Hero.MainHero.HeroDeveloper.GetFocus(TORSkills.Spellcraft);
			mainHero.HeroDeveloper.RemoveFocus(TORSkills.Spellcraft, focus2);
			mainHero.HeroDeveloper.UnspentFocusPoints += focus2;
			int num = Hero.MainHero.GetAttributeValue(TORAttributes.Discipline) - 1;
			Hero.MainHero.HeroDeveloper.RemoveAttribute(TORAttributes.Discipline, num);
			Hero.MainHero.HeroDeveloper.UnspentAttributePoints += num;
			foreach (LoreObject loreObject in LoreObject.GetAll())
			{
				mainHero.GetExtendedInfo().RemoveKnownLore(loreObject.ID);
			}
			mainHero.GetExtendedInfo().RemoveAllSpells();
			int raceOrDefault = TaleWorlds.Core.FaceGen.GetRaceOrDefault("vampire");
			Hero.MainHero.CharacterObject.Race = raceOrDefault;
			Hero.MainHero.AddAttribute("Necromancer");
			mainHero.RemoveAttribute("SpellCaster");
			TextObject textObject = TORTextHelper.GetTextObject("tor_became_blood_knight_vampire_text", "{HERO_NAME} became a Blood Knight Vampire", false);
			textObject.SetTextVariable("HERO_NAME", Hero.MainHero.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, CharacterObject.PlayerCharacter, null, "");
		}

		// Token: 0x040004A2 RID: 1186
		private CareerChoiceObject _bloodKnightRoot;

		// Token: 0x040004A3 RID: 1187
		private CareerChoiceObject _peerlessWarriorKeystone;

		// Token: 0x040004A4 RID: 1188
		private CareerChoiceObject _peerlessWarriorPassive1;

		// Token: 0x040004A5 RID: 1189
		private CareerChoiceObject _peerlessWarriorPassive2;

		// Token: 0x040004A6 RID: 1190
		private CareerChoiceObject _peerlessWarriorPassive3;

		// Token: 0x040004A7 RID: 1191
		private CareerChoiceObject _peerlessWarriorPassive4;

		// Token: 0x040004A8 RID: 1192
		private CareerChoiceObject _nightRiderKeystone;

		// Token: 0x040004A9 RID: 1193
		private CareerChoiceObject _nightRiderPassive1;

		// Token: 0x040004AA RID: 1194
		private CareerChoiceObject _nightRiderPassive2;

		// Token: 0x040004AB RID: 1195
		private CareerChoiceObject _nightRiderPassive3;

		// Token: 0x040004AC RID: 1196
		private CareerChoiceObject _nightRiderPassive4;

		// Token: 0x040004AD RID: 1197
		private CareerChoiceObject _bladeMasterKeystone;

		// Token: 0x040004AE RID: 1198
		private CareerChoiceObject _bladeMasterPassive1;

		// Token: 0x040004AF RID: 1199
		private CareerChoiceObject _bladeMasterPassive2;

		// Token: 0x040004B0 RID: 1200
		private CareerChoiceObject _bladeMasterPassive3;

		// Token: 0x040004B1 RID: 1201
		private CareerChoiceObject _bladeMasterPassive4;

		// Token: 0x040004B2 RID: 1202
		private CareerChoiceObject _doomRiderKeystone;

		// Token: 0x040004B3 RID: 1203
		private CareerChoiceObject _doomRiderPassive1;

		// Token: 0x040004B4 RID: 1204
		private CareerChoiceObject _doomRiderPassive2;

		// Token: 0x040004B5 RID: 1205
		private CareerChoiceObject _doomRiderPassive3;

		// Token: 0x040004B6 RID: 1206
		private CareerChoiceObject _doomRiderPassive4;

		// Token: 0x040004B7 RID: 1207
		private CareerChoiceObject _controlledHungerKeyStone;

		// Token: 0x040004B8 RID: 1208
		private CareerChoiceObject _controlledHungerPassive1;

		// Token: 0x040004B9 RID: 1209
		private CareerChoiceObject _controlledHungerPassive2;

		// Token: 0x040004BA RID: 1210
		private CareerChoiceObject _controlledHungerPassive3;

		// Token: 0x040004BB RID: 1211
		private CareerChoiceObject _controlledHungerPassive4;

		// Token: 0x040004BC RID: 1212
		private CareerChoiceObject _avatarOfDeathKeystone;

		// Token: 0x040004BD RID: 1213
		private CareerChoiceObject _avatarOfDeathPassive1;

		// Token: 0x040004BE RID: 1214
		private CareerChoiceObject _avatarOfDeathPassive2;

		// Token: 0x040004BF RID: 1215
		private CareerChoiceObject _avatarOfDeathPassive3;

		// Token: 0x040004C0 RID: 1216
		private CareerChoiceObject _avatarOfDeathPassive4;

		// Token: 0x040004C1 RID: 1217
		private CareerChoiceObject _dreadKnightKeystone;

		// Token: 0x040004C2 RID: 1218
		private CareerChoiceObject _dreadKnightPassive1;

		// Token: 0x040004C3 RID: 1219
		private CareerChoiceObject _dreadKnightPassive2;

		// Token: 0x040004C4 RID: 1220
		private CareerChoiceObject _dreadKnightPassive3;

		// Token: 0x040004C5 RID: 1221
		private CareerChoiceObject _dreadKnightPassive4;
	}
}
