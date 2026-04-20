using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.CampaignMechanics.Choices;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.CharacterDevelopment.CareerSystem.Choices
{
	// Token: 0x02000144 RID: 324
	public class GrailDamselCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x00048E7E File Offset: 0x0004707E
		public GrailDamselCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00048E8C File Offset: 0x0004708C
		protected override void RegisterAll()
		{
			this._grailDamselRootNode = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("GrailDamselRoot"));
			this._feyEnchantmentKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeyEnchantmentKeystone"));
			this._feyEnchantmentPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeyEnchantmentPassive1"));
			this._feyEnchantmentPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeyEnchantmentPassive2"));
			this._feyEnchantmentPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeyEnchantmentPassive3"));
			this._feyEnchantmentPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("FeyEnchantmentPassive4"));
			this._inspirationOfTheLadyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("InspirationOfTheLadyKeystone"));
			this._inspirationOfTheLadyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("InspirationOfTheLadyPassive1"));
			this._inspirationOfTheLadyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("InspirationOfTheLadyPassive2"));
			this._inspirationOfTheLadyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("InspirationOfTheLadyPassive3"));
			this._inspirationOfTheLadyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("InspirationOfTheLadyPassive4"));
			this._talesOfGilesKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TalesOfGilesKeystone"));
			this._talesOfGilesPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TalesOfGilesPassive1"));
			this._talesOfGilesPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TalesOfGilesPassive2"));
			this._talesOfGilesPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TalesOfGilesPassive3"));
			this._talesOfGilesPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("TalesOfGilesPassive4"));
			this._vividVisionsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VividVisionsKeystone"));
			this._vividVisionsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VividVisionsPassive1"));
			this._vividVisionsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VividVisionsPassive2"));
			this._vividVisionsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VividVisionsPassive3"));
			this._vividVisionsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("VividVisionsPassive4"));
			this._justCauseKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("JustCauseKeystone"));
			this._justCausePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("JustCausePassive1"));
			this._justCausePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("JustCausePassive2"));
			this._justCausePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("JustCausePassive3"));
			this._justCausePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("JustCausePassive4"));
			this._secretsOfTheGrailKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SecretsOfTheGrailKeystone"));
			this._secretsOfTheGrailPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SecretsOfTheGrailPassive1"));
			this._secretsOfTheGrailPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SecretsOfTheGrailPassive2"));
			this._secretsOfTheGrailPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SecretsOfTheGrailPassive3"));
			this._secretsOfTheGrailPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("SecretsOfTheGrailPassive4"));
			this._envoyOfTheLadyKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnvoyOfTheLadyKeystone"));
			this._envoyOfTheLadyPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnvoyOfTheLadyPassive1"));
			this._envoyOfTheLadyPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnvoyOfTheLadyPassive2"));
			this._envoyOfTheLadyPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnvoyOfTheLadyPassive3"));
			this._envoyOfTheLadyPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("EnvoyOfTheLadyPassive4"));
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000492F8 File Offset: 0x000474F8
		protected override void InitializeKeyStones()
		{
			this._grailDamselRootNode.Initialize(this.CareerID, "Bretonnia calls, and its daughters shall answer! Wander through the Fey-Paths. Teleporting to the targeted ground position. (Ability is charged by dealing 'Spell' damage/healing.)", null, true, ChoiceType.Keystone, null, null);
			CareerChoiceObject feyEnchantmentKeystone = this._feyEnchantmentKeystone;
			CareerObject careerID = this.CareerID;
			string text = "Fey-Paths knocks over enemies in its radius.";
			string text2 = "FeyEnchantment";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "FeyPaths";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "fey_paths_enemy" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list2.Add(mutationObject);
			feyEnchantmentKeystone.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject talesOfGilesKeystone = this._talesOfGilesKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Fey-Paths gives +100% personal melee 'Physical Resistance' for 5s.";
			string text4 = "TalesOfGiles";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "FeyPaths";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "fey_paths_self" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			talesOfGilesKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			this._inspirationOfTheLadyKeystone.Initialize(this.CareerID, "Fey-Paths charges twice as fast, and can be charged by companion 'Spell' damage/healing.", "InspirationOfTheLady", false, ChoiceType.Passive, null, null);
			CareerChoiceObject justCauseKeystone = this._justCauseKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Fey-Paths provides +30% 'Magic' damage for allies within its radius for 5s.";
			string text6 = "JustCause";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "FeyPaths";
			mutationObject.PropertyName = "TriggeredEffects";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => ((List<string>)originalValue).Concat(new string[] { "fey_paths_friendly" }).ToList<string>();
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			justCauseKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			this._vividVisionsKeystone.Initialize(this.CareerID, "+30% charge rate for Fey-Paths.", "VividVisions", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
			this._secretsOfTheGrailKeystone.Initialize(this.CareerID, "When using the Fey-Paths, gain a temporary second charge.", "SecretsOfTheGrail", false, ChoiceType.Passive, null, null);
			this._envoyOfTheLadyKeystone.Initialize(this.CareerID, "Fey-Paths also teleports nearby friendly troops.", "EnvoyOfTheLady", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, false, null, false));
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00049568 File Offset: 0x00047768
		protected override void InitializePassives()
		{
			this._feyEnchantmentPassive1.Initialize(this.CareerID, "+5% personal 'Spell' damage.", "FeyEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 5f), AttackTypeMask.Spell, null));
			this._feyEnchantmentPassive2.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "FeyEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._feyEnchantmentPassive3.Initialize(this.CareerID, "+10% 'Magic' damage for all troops.", "FeyEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => GrailDamselCareerChoices.IsBretonnianUnit(attacker)));
			this._feyEnchantmentPassive4.Initialize(this.CareerID, "-25% cost for 'Enchantments'.", "FeyEnchantment", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.EnchantmentCostReduction, true, null, false));
			this._inspirationOfTheLadyPassive1.Initialize(this.CareerID, "+25% chance to recruit 2 troops instead of 1.", "InspirationOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._inspirationOfTheLadyPassive2.Initialize(this.CareerID, "+10% 'Ward Save' for all 'Knight' troops.", "InspirationOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackTypeMask) => attacker.BelongsToMainParty() && attacker.Character.IsKnightUnit() && GrailDamselCareerChoices.IsBretonnianUnit(attacker)));
			this._inspirationOfTheLadyPassive3.Initialize(this.CareerID, "-20% wages for all 'Knight' troops.", "InspirationOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.TroopWages, true, (CharacterObject characterObject) => !characterObject.IsHero && characterObject.IsKnightUnit(), false));
			this._inspirationOfTheLadyPassive4.Initialize(this.CareerID, "+5% personal 'Ward Save' if armour weight does not exceed 11.", "InspirationOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 5f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask attackmask) => attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 11f, true)));
			this._talesOfGilesPassive1.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "TalesOfGiles", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._talesOfGilesPassive2.Initialize(this.CareerID, "+10% 'Ward Save' for all Bretonnian troops.", "TalesOfGiles", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => GrailDamselCareerChoices.IsBretonnianUnit(attacker)));
			this._talesOfGilesPassive3.Initialize(this.CareerID, "Praying at a shrine of the Lady heals all wounded troops. (5 day cooldown).", "TalesOfGiles", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, true, null, false));
			this._talesOfGilesPassive4.Initialize(this.CareerID, "-20% personal cooldown for all spells.", "TalesOfGiles", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.WindsCooldownReduction, true, null, false));
			this._vividVisionsPassive1.Initialize(this.CareerID, "+5 personal 'Winds of Magic' capacity.", "VividVisions", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._vividVisionsPassive2.Initialize(this.CareerID, "+1 party move speed on campaign map.", "VividVisions", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.PartyMovementSpeed, false, null, false));
			this._vividVisionsPassive3.Initialize(this.CareerID, "+20% personal 'Spell Resistance'.", "VividVisions", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 20f), AttackTypeMask.Spell, null));
			this._vividVisionsPassive4.Initialize(this.CareerID, "+20% spotting range on campaign map.", "VividVisions", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.PartySpottingRange, true, null, false));
			this._justCausePassive1.Initialize(this.CareerID, "-30% gold cost when upgrading troops.", "JustCause", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-0.3f, PassiveEffectType.TroopUpgradeCost, false, null, false));
			this._justCausePassive2.Initialize(this.CareerID, "+100 daily experience for all 'Non-Knight' troops.", "JustCause", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.Special, false, null, false));
			this._justCausePassive3.Initialize(this.CareerID, "+12% personal 'Ward Save' if armour weight does not exceed 11.", "JustCause", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 12f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask attackmask) => attacker.IsMainAgent && CareerChoicesHelper.ArmorWeightCheck(attacker, 11f, true)));
			this._justCausePassive4.Initialize(this.CareerID, "+20% relation gain from positive interactions.", "JustCause", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(20f, PassiveEffectType.Special, true, null, false));
			this._secretsOfTheGrailPassive1.Initialize(this.CareerID, "+15% 'Lightning' spell damage.", "SecretsOfTheGrail", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Lightning, 15f), AttackTypeMask.Spell, null));
			this._secretsOfTheGrailPassive2.Initialize(this.CareerID, "-20% personal 'Winds of Magic' cost for all spells.", "SecretsOfTheGrail", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.WindsCostReduction, true, null, false));
			this._secretsOfTheGrailPassive3.Initialize(this.CareerID, "+30% chance to restore 10 'Winds of Magic' when casting a 'Prayer'.", "SecretsOfTheGrail", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
			this._secretsOfTheGrailPassive4.Initialize(this.CareerID, "-30% personal cooldown for all prayers.", "SecretsOfTheGrail", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-30f, PassiveEffectType.PrayerCoolDownReduction, true, null, false));
			this._envoyOfTheLadyPassive1.Initialize(this.CareerID, "+15% personal 'Spell' damage.", "EnvoyOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 15f), AttackTypeMask.Spell, null));
			this._envoyOfTheLadyPassive2.Initialize(this.CareerID, "+50 Hitpoints for Knight companions.", "EnvoyOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, true, null, false));
			this._envoyOfTheLadyPassive3.Initialize(this.CareerID, "+10 'Winds of Magic' capacity for Damsel companions.", "EnvoyOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.Special, false, null, false));
			this._envoyOfTheLadyPassive4.Initialize(this.CareerID, "Can force Bretonnian Lords to make diplomatic decisions.", "EnvoyOfTheLady", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(0f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00049B54 File Offset: 0x00047D54
		private static bool IsBretonnianUnit(Agent agent)
		{
			bool isHero = agent.IsHero;
			bool flag;
			if (isHero)
			{
				flag = false;
			}
			else
			{
				bool flag2 = !agent.BelongsToMainParty();
				if (flag2)
				{
					flag = false;
				}
				else
				{
					bool isMainAgent = agent.IsMainAgent;
					flag = !isMainAgent && agent.Character.Culture.Name.ToString() == "vlandia";
				}
			}
			return flag;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00049BB4 File Offset: 0x00047DB4
		protected override void UnlockCareerBenefitsTier2()
		{
			bool flag = Hero.MainHero.HasKnownLore("LoreOfLife");
			if (flag)
			{
				Hero.MainHero.AddKnownLore("LoreOfBeasts");
			}
			else
			{
				bool flag2 = Hero.MainHero.HasKnownLore("LoreOfBeasts");
				if (flag2)
				{
					Hero.MainHero.AddKnownLore("LoreOfLife");
				}
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00049C0D File Offset: 0x00047E0D
		protected override void UnlockCareerBenefitsTier3()
		{
			Hero.MainHero.AddKnownLore("LoreOfHeavens");
			Hero.MainHero.AddAttribute("SecondLoreForDamselCompanions");
		}

		// Token: 0x040004C6 RID: 1222
		private CareerChoiceObject _grailDamselRootNode;

		// Token: 0x040004C7 RID: 1223
		private CareerChoiceObject _feyEnchantmentKeystone;

		// Token: 0x040004C8 RID: 1224
		private CareerChoiceObject _feyEnchantmentPassive1;

		// Token: 0x040004C9 RID: 1225
		private CareerChoiceObject _feyEnchantmentPassive2;

		// Token: 0x040004CA RID: 1226
		private CareerChoiceObject _feyEnchantmentPassive3;

		// Token: 0x040004CB RID: 1227
		private CareerChoiceObject _feyEnchantmentPassive4;

		// Token: 0x040004CC RID: 1228
		private CareerChoiceObject _inspirationOfTheLadyKeystone;

		// Token: 0x040004CD RID: 1229
		private CareerChoiceObject _inspirationOfTheLadyPassive1;

		// Token: 0x040004CE RID: 1230
		private CareerChoiceObject _inspirationOfTheLadyPassive2;

		// Token: 0x040004CF RID: 1231
		private CareerChoiceObject _inspirationOfTheLadyPassive3;

		// Token: 0x040004D0 RID: 1232
		private CareerChoiceObject _inspirationOfTheLadyPassive4;

		// Token: 0x040004D1 RID: 1233
		private CareerChoiceObject _talesOfGilesKeystone;

		// Token: 0x040004D2 RID: 1234
		private CareerChoiceObject _talesOfGilesPassive1;

		// Token: 0x040004D3 RID: 1235
		private CareerChoiceObject _talesOfGilesPassive2;

		// Token: 0x040004D4 RID: 1236
		private CareerChoiceObject _talesOfGilesPassive3;

		// Token: 0x040004D5 RID: 1237
		private CareerChoiceObject _talesOfGilesPassive4;

		// Token: 0x040004D6 RID: 1238
		private CareerChoiceObject _vividVisionsKeystone;

		// Token: 0x040004D7 RID: 1239
		private CareerChoiceObject _vividVisionsPassive1;

		// Token: 0x040004D8 RID: 1240
		private CareerChoiceObject _vividVisionsPassive2;

		// Token: 0x040004D9 RID: 1241
		private CareerChoiceObject _vividVisionsPassive3;

		// Token: 0x040004DA RID: 1242
		private CareerChoiceObject _vividVisionsPassive4;

		// Token: 0x040004DB RID: 1243
		private CareerChoiceObject _justCauseKeystone;

		// Token: 0x040004DC RID: 1244
		private CareerChoiceObject _justCausePassive1;

		// Token: 0x040004DD RID: 1245
		private CareerChoiceObject _justCausePassive2;

		// Token: 0x040004DE RID: 1246
		private CareerChoiceObject _justCausePassive3;

		// Token: 0x040004DF RID: 1247
		private CareerChoiceObject _justCausePassive4;

		// Token: 0x040004E0 RID: 1248
		private CareerChoiceObject _secretsOfTheGrailKeystone;

		// Token: 0x040004E1 RID: 1249
		private CareerChoiceObject _secretsOfTheGrailPassive1;

		// Token: 0x040004E2 RID: 1250
		private CareerChoiceObject _secretsOfTheGrailPassive2;

		// Token: 0x040004E3 RID: 1251
		private CareerChoiceObject _secretsOfTheGrailPassive3;

		// Token: 0x040004E4 RID: 1252
		private CareerChoiceObject _secretsOfTheGrailPassive4;

		// Token: 0x040004E5 RID: 1253
		private CareerChoiceObject _envoyOfTheLadyPassive1;

		// Token: 0x040004E6 RID: 1254
		private CareerChoiceObject _envoyOfTheLadyPassive2;

		// Token: 0x040004E7 RID: 1255
		private CareerChoiceObject _envoyOfTheLadyPassive3;

		// Token: 0x040004E8 RID: 1256
		private CareerChoiceObject _envoyOfTheLadyPassive4;

		// Token: 0x040004E9 RID: 1257
		private CareerChoiceObject _envoyOfTheLadyKeystone;
	}
}
