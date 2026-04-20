using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x0200014A RID: 330
	public class MercenaryCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x0004F31E File Offset: 0x0004D51E
		public MercenaryCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0004F32C File Offset: 0x0004D52C
		protected override void RegisterAll()
		{
			this._mercenaryRootNode = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryRoot"));
			this._survivalistPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SurvivalistPassive1"));
			this._survivalistPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SurvivalistPassive2"));
			this._survivalistPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SurvivalistPassive3"));
			this._survivalistPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SurvivalistPassive4"));
			this._survivalistKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SurvivalistKeystone"));
			this._duelistPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DuelistPassive1"));
			this._duelistPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DuelistPassive2"));
			this._duelistPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DuelistPassive3"));
			this._duelistPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DuelistPassive4"));
			this._duelistKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("DuelistKeystone"));
			this._headhunterPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeadhunterPassive1"));
			this._headhunterPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeadhunterPassive2"));
			this._headhunterPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeadhunterPassive3"));
			this._headhunterPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeadhunterPassive4"));
			this._headhunterKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("HeadhunterKeystone"));
			this._veteranPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_veteranPassive1".UnderscoreFirstCharToUpper()));
			this._veteranPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_veteranPassive2".UnderscoreFirstCharToUpper()));
			this._veteranPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_veteranPassive3".UnderscoreFirstCharToUpper()));
			this._veteranPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_veteranPassive4".UnderscoreFirstCharToUpper()));
			this._veteranKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_veteranKeystone".UnderscoreFirstCharToUpper()));
			this._paymasterPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PaymasterPassive1"));
			this._paymasterPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PaymasterPassive2"));
			this._paymasterPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PaymasterPassive3"));
			this._paymasterPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PaymasterPassive4"));
			this._paymasterKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("PaymasterKeystone"));
			this._mercenaryLordPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryLordPassive1"));
			this._mercenaryLordPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryLordPassive2"));
			this._mercenaryLordPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryLordPassive3"));
			this._mercenaryLordPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryLordPassive4"));
			this._mercenaryLordKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("MercenaryLordKeystone"));
			this._commanderPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CommanderPassive1"));
			this._commanderPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CommanderPassive2"));
			this._commanderPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CommanderPassive3"));
			this._commanderPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CommanderPassive4"));
			this._commanderKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("CommanderKeystone"));
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0004F7B0 File Offset: 0x0004D9B0
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject mercenaryRootNode = this._mercenaryRootNode;
			CareerObject careerID = this.CareerID;
			string text = "Never retreat! Never surrender! Inspire nearby troops with a rallying cry! Making them 'Unbreakable' and 'Unstoppable' for 15s. (60s cooldown.)";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "righteous_fury_effect";
			mutationObject.PropertyName = "TemporaryAttributes";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => new List<string> { "Unstoppable", "Unbreakable" };
			mutationObject.MutationType = OperationType.Replace;
			list2.Add(mutationObject);
			mercenaryRootNode.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject survivalistKeystone = this._survivalistKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Let Them Have It! also provides +15% 'Physical Resistance'.";
			string text4 = "Survivalist";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "let_them_have_it_melee_res", "let_them_have_it_range_res" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			survivalistKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject duelistKeystone = this._duelistKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Let Them Have It! also provides +15% swing speed.";
			string text6 = "Duelist";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "let_them_have_it_melee_ats" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			duelistKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject headhunterKeystone = this._headhunterKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Let Them Have It! also provides +15% 'Physical' ranged damage.";
			string text8 = "Headhunter";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "let_them_have_it_range_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			headhunterKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject veteranKeystone = this._veteranKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Let Them Have It! also provides +15% melee 'Physical' damage.";
			string text10 = "Veteran";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "let_them_have_it_melee_dmg" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list6.Add(mutationObject);
			veteranKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			CareerChoiceObject paymasterKeystone = this._paymasterKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "The effects of Let Them Have It! are doubled.";
			string text12 = "Paymaster";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_melee_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list7.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_range_dmg";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list8.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_melee_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list9.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list10 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_range_res";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list10.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list11 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_melee_ats";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list11.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list12 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(StatusEffectTemplate);
			mutationObject.MutationTargetOriginalId = "let_them_have_it_melee_rls";
			mutationObject.PropertyName = "BaseEffectValue";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Multiply;
			list12.Add(mutationObject);
			paymasterKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject mercenaryLordKeystone = this._mercenaryLordKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Let Them Have It! has its cooldown reduced by 15%";
			string text14 = "MercenaryLord";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list13 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "let_them_have_it_melee_rls" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list13.Add(mutationObject);
			mercenaryLordKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
			CareerChoiceObject commanderKeystone = this._commanderKeystone;
			CareerObject careerID8 = this.CareerID;
			string text15 = "The radius of Let Them Have It! is doubled.";
			string text16 = "Commander";
			bool flag8 = false;
			ChoiceType choiceType8 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list14 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "apply_let_them_have_it";
			mutationObject.PropertyName = "Radius";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => (float)originalValue * 2f;
			mutationObject.MutationType = OperationType.Replace;
			list14.Add(mutationObject);
			commanderKeystone.Initialize(careerID8, text15, text16, flag8, choiceType8, list, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0004FE18 File Offset: 0x0004E018
		protected override void InitializePassives()
		{
			this._survivalistPassive1.Initialize(this.CareerID, "+3 extra ammo per ammunition pouch, or quiver you equip.", "Survivalist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Ammo, false, null, false));
			this._survivalistPassive2.Initialize(this.CareerID, "+5% personal ranged 'Physical' damage.", "Survivalist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Ranged, null));
			this._survivalistPassive3.Initialize(this.CareerID, "+20% party move speed on campaign map when in Forest, Mountain, or Swamp terrain.", "Survivalist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartyMovementSpeed, true, delegate(CharacterObject characterObject)
			{
				bool flag = characterObject.HeroObject != Hero.MainHero;
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					MobileParty partyBelongedTo = characterObject.HeroObject.PartyBelongedTo;
					TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(partyBelongedTo.CurrentNavigationFace);
					flag2 = faceTerrainType == TerrainType.Forest || faceTerrainType == TerrainType.Mountain || faceTerrainType == TerrainType.Swamp;
				}
				return flag2;
			}, true));
			this._survivalistPassive4.Initialize(this.CareerID, "Once per day, go out on a hunt.", "Survivalist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
			this._duelistPassive1.Initialize(this.CareerID, "+10 personal Hitpoints.", "Duelist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Health, false, null, false));
			this._duelistPassive2.Initialize(this.CareerID, "+5% 'Physical Resistance' for melee troops.", "Duelist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsMainAgent && !victim.IsHero && mask == AttackTypeMask.Melee));
			this._duelistPassive3.Initialize(this.CareerID, "+5% personal melee 'Physical' damage.", "Duelist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Melee, null));
			this._duelistPassive4.Initialize(this.CareerID, "Personal healing rate increased by +1.", "Duelist", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._headhunterPassive1.Initialize(this.CareerID, "+5 personal ammunition.", "Headhunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Ammo, false, null, false));
			this._headhunterPassive2.Initialize(this.CareerID, "+5% personal ranged 'Physical' damage.", "Headhunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 5f), AttackTypeMask.Ranged, null));
			this._headhunterPassive3.Initialize(this.CareerID, "+5 Companion limit.", "Headhunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._headhunterPassive4.Initialize(this.CareerID, "+10% personal ranged 'Physical Resistance'", "Headhunter", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, null));
			this._veteranPassive1.Initialize(this.CareerID, "+10% personal melee 'Physical' damage.", "Veteran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._veteranPassive2.Initialize(this.CareerID, "+10% personal melee 'Physical Resistance'.", "Veteran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._veteranPassive3.Initialize(this.CareerID, "+20 personal Hitpoints.", "Veteran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Health, false, null, false));
			this._veteranPassive4.Initialize(this.CareerID, "+8% personal 'Armour Penetration' of melee attacks.", "Veteran", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-8f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._paymasterPassive1.Initialize(this.CareerID, "Wounded troops heal faster.", "Paymaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.TroopRegeneration, false, null, false));
			this._paymasterPassive2.Initialize(this.CareerID, "+40% chance to recruit 2 troops instead of 1.", "Paymaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(40f, PassiveEffectType.Special, true, null, false));
			this._paymasterPassive3.Initialize(this.CareerID, "-10% Gold upkeep for tier 4+ troops.", "Paymaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.Tier >= 4, false));
			this._paymasterPassive4.Initialize(this.CareerID, "Promote 'Basic' troops of your culture into Companions.", "Paymaster", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.Special, true, null, false));
			this._mercenaryLordPassive1.Initialize(this.CareerID, "+3 extra ammo per pouch of Grenades or Buckshot.", "MercenaryLord", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.Special, false, null, false));
			this._mercenaryLordPassive2.Initialize(this.CareerID, "+10% 'Physical' damage for ranged troops.", "MercenaryLord", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsMainAgent && !attacker.IsHero && mask == AttackTypeMask.Ranged));
			this._mercenaryLordPassive3.Initialize(this.CareerID, "Mercenary contracts 'Influence' cost, and payout scale with your Trade skill.", "MercenaryLord", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, true, null, false));
			this._mercenaryLordPassive4.Initialize(this.CareerID, "+100% 'Prestige' from battles. Gain another 100% if Leadership reaches 300.", "MercenaryLord", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, true, null, false));
			this._commanderPassive1.Initialize(this.CareerID, "+5 Companion limit.", "Commander", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._commanderPassive2.Initialize(this.CareerID, "+10% 'Physical' damage of 'Melee' troops.", "Commander", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsMainAgent && !attacker.IsHero && mask == AttackTypeMask.Melee));
			this._commanderPassive3.Initialize(this.CareerID, "Hits below 15 damage no longer stagger you.", "Commander", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.ShruggedOff, false, null, false));
			this._commanderPassive4.Initialize(this.CareerID, "+15 Hitpoints for Companions.", "Commander", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x0400059E RID: 1438
		private CareerChoiceObject _mercenaryRootNode;

		// Token: 0x0400059F RID: 1439
		private CareerChoiceObject _survivalistPassive1;

		// Token: 0x040005A0 RID: 1440
		private CareerChoiceObject _survivalistPassive2;

		// Token: 0x040005A1 RID: 1441
		private CareerChoiceObject _survivalistPassive3;

		// Token: 0x040005A2 RID: 1442
		private CareerChoiceObject _survivalistPassive4;

		// Token: 0x040005A3 RID: 1443
		private CareerChoiceObject _survivalistKeystone;

		// Token: 0x040005A4 RID: 1444
		private CareerChoiceObject _duelistPassive1;

		// Token: 0x040005A5 RID: 1445
		private CareerChoiceObject _duelistPassive2;

		// Token: 0x040005A6 RID: 1446
		private CareerChoiceObject _duelistPassive3;

		// Token: 0x040005A7 RID: 1447
		private CareerChoiceObject _duelistPassive4;

		// Token: 0x040005A8 RID: 1448
		private CareerChoiceObject _duelistKeystone;

		// Token: 0x040005A9 RID: 1449
		private CareerChoiceObject _headhunterPassive1;

		// Token: 0x040005AA RID: 1450
		private CareerChoiceObject _headhunterPassive2;

		// Token: 0x040005AB RID: 1451
		private CareerChoiceObject _headhunterPassive3;

		// Token: 0x040005AC RID: 1452
		private CareerChoiceObject _headhunterPassive4;

		// Token: 0x040005AD RID: 1453
		private CareerChoiceObject _headhunterKeystone;

		// Token: 0x040005AE RID: 1454
		private CareerChoiceObject _veteranPassive1;

		// Token: 0x040005AF RID: 1455
		private CareerChoiceObject _veteranPassive2;

		// Token: 0x040005B0 RID: 1456
		private CareerChoiceObject _veteranPassive3;

		// Token: 0x040005B1 RID: 1457
		private CareerChoiceObject _veteranPassive4;

		// Token: 0x040005B2 RID: 1458
		private CareerChoiceObject _veteranKeystone;

		// Token: 0x040005B3 RID: 1459
		private CareerChoiceObject _mercenaryLordPassive1;

		// Token: 0x040005B4 RID: 1460
		private CareerChoiceObject _mercenaryLordPassive2;

		// Token: 0x040005B5 RID: 1461
		private CareerChoiceObject _mercenaryLordPassive3;

		// Token: 0x040005B6 RID: 1462
		private CareerChoiceObject _mercenaryLordPassive4;

		// Token: 0x040005B7 RID: 1463
		private CareerChoiceObject _mercenaryLordKeystone;

		// Token: 0x040005B8 RID: 1464
		private CareerChoiceObject _commanderPassive1;

		// Token: 0x040005B9 RID: 1465
		private CareerChoiceObject _commanderPassive2;

		// Token: 0x040005BA RID: 1466
		private CareerChoiceObject _commanderPassive3;

		// Token: 0x040005BB RID: 1467
		private CareerChoiceObject _commanderPassive4;

		// Token: 0x040005BC RID: 1468
		private CareerChoiceObject _commanderKeystone;

		// Token: 0x040005BD RID: 1469
		private CareerChoiceObject _paymasterPassive1;

		// Token: 0x040005BE RID: 1470
		private CareerChoiceObject _paymasterPassive2;

		// Token: 0x040005BF RID: 1471
		private CareerChoiceObject _paymasterPassive3;

		// Token: 0x040005C0 RID: 1472
		private CareerChoiceObject _paymasterPassive4;

		// Token: 0x040005C1 RID: 1473
		private CareerChoiceObject _paymasterKeystone;
	}
}
