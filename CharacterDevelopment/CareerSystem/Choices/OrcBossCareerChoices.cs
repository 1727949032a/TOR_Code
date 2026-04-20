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
	// Token: 0x0200014D RID: 333
	public class OrcBossCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008D3 RID: 2259 RVA: 0x000526F0 File Offset: 0x000508F0
		public OrcBossCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x000526FC File Offset: 0x000508FC
		private static bool HasAllThreeWeaponTypes(Agent agent)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < 4; i++)
			{
				bool isEmpty = agent.Equipment[i].IsEmpty;
				if (!isEmpty)
				{
					bool flag4 = !flag;
					if (flag4)
					{
						flag = agent.Equipment[i].CurrentUsageItem.RelevantSkill == DefaultSkills.Polearm;
					}
					bool flag5 = !flag2;
					if (flag5)
					{
						flag2 = agent.Equipment[i].CurrentUsageItem.RelevantSkill == DefaultSkills.OneHanded;
					}
					bool flag6 = !flag3;
					if (flag6)
					{
						flag3 = agent.Equipment[i].CurrentUsageItem.RelevantSkill == DefaultSkills.TwoHanded;
					}
				}
			}
			return flag && flag2 && flag3;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000527E0 File Offset: 0x000509E0
		protected override void RegisterAll()
		{
			this._bossRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("OrcBossRoot"));
			this._tufferDanNailsKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tufferDanNailsKeystone".UnderscoreFirstCharToUpper()));
			this._tufferDanNailsPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tufferDanNailsPassive1".UnderscoreFirstCharToUpper()));
			this._tufferDanNailsPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tufferDanNailsPassive2".UnderscoreFirstCharToUpper()));
			this._tufferDanNailsPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tufferDanNailsPassive3".UnderscoreFirstCharToUpper()));
			this._tufferDanNailsPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_tufferDanNailsPassive4".UnderscoreFirstCharToUpper()));
			this._youAnWotArmourKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_youAnWotArmourKeystone".UnderscoreFirstCharToUpper()));
			this._youAnWotArmourPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_youAnWotArmourPassive1".UnderscoreFirstCharToUpper()));
			this._youAnWotArmourPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_youAnWotArmourPassive2".UnderscoreFirstCharToUpper()));
			this._youAnWotArmourPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_youAnWotArmourPassive3".UnderscoreFirstCharToUpper()));
			this._youAnWotArmourPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_youAnWotArmourPassive4".UnderscoreFirstCharToUpper()));
			this._goodwivBlockasKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_goodwivBlockasKeystone".UnderscoreFirstCharToUpper()));
			this._goodwivBlockasPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_goodwivBlockasPassive1".UnderscoreFirstCharToUpper()));
			this._goodwivBlockasPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_goodwivBlockasPassive2".UnderscoreFirstCharToUpper()));
			this._goodwivBlockasPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_goodwivBlockasPassive3".UnderscoreFirstCharToUpper()));
			this._goodwivBlockasPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_goodwivBlockasPassive4".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddestKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_meanestanDaBaddestKeystone".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddestPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_meanestanDaBaddestPassive1".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddestPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_meanestanDaBaddestPassive2".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddestPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_meanestanDaBaddestPassive3".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddestPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_meanestanDaBaddestPassive4".UnderscoreFirstCharToUpper()));
			this._getToDaChoppasKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_getToDaChoppasKeystone".UnderscoreFirstCharToUpper()));
			this._getToDaChoppasPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_getToDaChoppasPassive1".UnderscoreFirstCharToUpper()));
			this._getToDaChoppasPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_getToDaChoppasPassive2".UnderscoreFirstCharToUpper()));
			this._getToDaChoppasPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_getToDaChoppasPassive3".UnderscoreFirstCharToUpper()));
			this._getToDaChoppasPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_getToDaChoppasPassive4".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehinKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_leafNuffinBehinKeystone".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehinPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_leafNuffinBehinPassive1".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehinPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_leafNuffinBehinPassive2".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehinPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_leafNuffinBehinPassive3".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehinPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_leafNuffinBehinPassive4".UnderscoreFirstCharToUpper()));
			this._bestofDaBestKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bestofDaBestKeystone".UnderscoreFirstCharToUpper()));
			this._bestofDaBestPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bestofDaBestPassive1".UnderscoreFirstCharToUpper()));
			this._bestofDaBestPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bestofDaBestPassive2".UnderscoreFirstCharToUpper()));
			this._bestofDaBestPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bestofDaBestPassive3".UnderscoreFirstCharToUpper()));
			this._bestofDaBestPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bestofDaBestPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00052CFC File Offset: 0x00050EFC
		protected override void InitializeKeyStones()
		{
			CareerChoiceObject bossRoot = this._bossRoot;
			CareerObject careerID = this.CareerID;
			string text = "Take yer choppa, an' smash it proppa 'ard on any o' da gits, make 'em scream. Sum choppas are betta at uvva fings: Smalla choppas an' blockas are good fer timez when you'z in da scrap, an' iz time fer sum speedy 'taktikz'. Bigga choppas are best fer mobs o' gits. Makes 'em weaker da more ya hit 'em too. Longa choppas, now dese be useful fer ridas, an' uva pesky beasties. An' if you fink you can't chop any more, you jus' need ta wait, an' den chop sum more!";
			string text2 = null;
			bool flag = true;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				bool flag8 = !agent.WieldedWeapon.IsEmpty && agent.WieldedWeapon.CurrentUsageItem.IsTwoHanded;
				object obj;
				if (flag8)
				{
					obj = ((List<string>)originalValue).Concat(new string[] { "armed_to_da_teef_phys_res_debuff" }).ToList<string>();
				}
				else
				{
					obj = originalValue;
				}
				return obj;
			};
			mutationObject.MutationType = OperationType.Replace;
			list2.Add(mutationObject);
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				bool flag9 = !agent.WieldedWeapon.IsEmpty && agent.WieldedWeapon.CurrentUsageItem.IsOneHanded;
				object obj2;
				if (flag9)
				{
					obj2 = ((List<string>)originalValue).Concat(new string[] { "armed_to_da_teef_speed_debuff" }).ToList<string>();
				}
				else
				{
					obj2 = originalValue;
				}
				return obj2;
			};
			mutationObject.MutationType = OperationType.Replace;
			list3.Add(mutationObject);
			bossRoot.Initialize(careerID, text, text2, flag, choiceType, list, null);
			CareerChoiceObject tufferDanNailsKeystone = this._tufferDanNailsKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Armed to da Teef makes da gits bleed";
			string text4 = "TufferDanNails";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list4 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				List<string> list10 = (List<string>)originalValue;
				bool flag10 = !list10.Contains("armed_to_da_teef_bleeding");
				if (flag10)
				{
					list10.Add("armed_to_da_teef_bleeding");
				}
				return list10;
			};
			mutationObject.MutationType = OperationType.Replace;
			list4.Add(mutationObject);
			tufferDanNailsKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			CareerChoiceObject youAnWotArmourKeystone = this._youAnWotArmourKeystone;
			CareerObject careerID3 = this.CareerID;
			string text5 = "Armed to da Teef iz betta killy wiv Two Handed pointz";
			string text6 = "YouAnWotArmour";
			bool flag3 = false;
			ChoiceType choiceType3 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list5 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				int num = (int)originalValue;
				Hero hero = agent.GetHero();
				int num2 = ((hero != null) ? hero.GetSkillValue(DefaultSkills.TwoHanded) : 0);
				return (float)num + (float)num2 * 0.5f;
			};
			mutationObject.MutationType = OperationType.Replace;
			list5.Add(mutationObject);
			youAnWotArmourKeystone.Initialize(careerID3, text5, text6, flag3, choiceType3, list, null);
			CareerChoiceObject goodwivBlockasKeystone = this._goodwivBlockasKeystone;
			CareerObject careerID4 = this.CareerID;
			string text7 = "Armed to da Teef iz betta killy wiv One Handed pointz";
			string text8 = "GoodwivBlockas";
			bool flag4 = false;
			ChoiceType choiceType4 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list6 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				Hero hero2 = agent.GetHero();
				int num3 = ((hero2 != null) ? hero2.GetSkillValue(DefaultSkills.OneHanded) : 0);
				return (float)num3 * 0.5f;
			};
			mutationObject.MutationType = OperationType.Add;
			list6.Add(mutationObject);
			goodwivBlockasKeystone.Initialize(careerID4, text7, text8, flag4, choiceType4, list, null);
			CareerChoiceObject meanestanDaBaddestKeystone = this._meanestanDaBaddestKeystone;
			CareerObject careerID5 = this.CareerID;
			string text9 = "Armed to da Teef iz betta killy wiv Polearm pointz";
			string text10 = "MeanestanDaBaddest";
			bool flag5 = false;
			ChoiceType choiceType5 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list7 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "DamageAmount";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				Hero hero3 = agent.GetHero();
				int num4 = ((hero3 != null) ? hero3.GetSkillValue(DefaultSkills.Polearm) : 0);
				return (float)num4 * 0.5f;
			};
			mutationObject.MutationType = OperationType.Add;
			list7.Add(mutationObject);
			meanestanDaBaddestKeystone.Initialize(careerID5, text9, text10, flag5, choiceType5, list, null);
			this._getToDaChoppasKeystone.Initialize(this.CareerID, "Armed to da Teef makes da Boys proppa killy fer sum time", "GetToDaChoppas", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject leafNuffinBehinKeystone = this._leafNuffinBehinKeystone;
			CareerObject careerID6 = this.CareerID;
			string text11 = "Armed to da Teef makes da gits run slowa'";
			string text12 = "LeafNuffinBehin";
			bool flag6 = false;
			ChoiceType choiceType6 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list8 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "ImbuedStatusEffects";
			mutationObject.PropertyValue = delegate(CareerChoiceObject choice, object originalValue, Agent agent)
			{
				List<string> list11 = (List<string>)originalValue;
				bool flag11 = !list11.Contains("armed_to_da_teef_speed_debuff");
				if (flag11)
				{
					list11.Add("armed_to_da_teef_speed_debuff");
				}
				return list11;
			};
			mutationObject.MutationType = OperationType.Replace;
			list8.Add(mutationObject);
			leafNuffinBehinKeystone.Initialize(careerID6, text11, text12, flag6, choiceType6, list, null);
			CareerChoiceObject bestofDaBestKeystone = this._bestofDaBestKeystone;
			CareerObject careerID7 = this.CareerID;
			string text13 = "Armed to da Teef bashes gits to da ground";
			string text14 = "BestofDaBest";
			bool flag7 = false;
			ChoiceType choiceType7 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list9 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(TriggeredEffectTemplate);
			mutationObject.MutationTargetOriginalId = "armed_to_da_teef";
			mutationObject.PropertyName = "HasShockWave";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => true;
			mutationObject.MutationType = OperationType.Replace;
			list9.Add(mutationObject);
			bestofDaBestKeystone.Initialize(careerID7, text13, text14, flag7, choiceType7, list, null);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0005315C File Offset: 0x0005135C
		protected override void InitializePassives()
		{
			this._tufferDanNailsPassive1.Initialize(this.CareerID, "‘Ardiness iz 10% betta", "TufferDanNails", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged | AttackTypeMask.Melee, null));
			this._tufferDanNailsPassive2.Initialize(this.CareerID, "Triple ‘ealin when da mob iz travellin’", "TufferDanNails", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(3f, PassiveEffectType.HealthRegeneration, false, null, false));
			this._tufferDanNailsPassive3.Initialize(this.CareerID, "75 more tuffness", "TufferDanNails", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(75f, PassiveEffectType.Health, false, null, false));
			this._tufferDanNailsPassive4.Initialize(this.CareerID, "Double Renown afta’ winnin’ scraps", "TufferDanNails", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.BattleRenownGain, true, null, false));
			this._youAnWotArmourPassive1.Initialize(this.CareerID, "10% betta killin’ fer Boys an’ Boar Boys", "YouAnWotArmour", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsHero && (attacker.Character as CharacterObject).IsOrc() && mask == AttackTypeMask.Melee));
			this._youAnWotArmourPassive2.Initialize(this.CareerID, "10% betta killin’ when wearin’ small, bigga’, an’ longa’ choppas", "YouAnWotArmour", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && OrcBossCareerChoices.HasAllThreeWeaponTypes(attacker)));
			this._youAnWotArmourPassive3.Initialize(this.CareerID, "Ignore 10% uv armoured bits wiv choppas", "YouAnWotArmour", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-10f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._youAnWotArmourPassive4.Initialize(this.CareerID, "Bash down blockas forr timez fasta’", "YouAnWotArmour", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(400f, PassiveEffectType.BonusDamageShield, true, null, false));
			this._goodwivBlockasPassive1.Initialize(this.CareerID, "No more stumblin’ from puny hits", "GoodwivBlockas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.ShruggedOff, false, null, false));
			this._goodwivBlockasPassive2.Initialize(this.CareerID, "‘Ardiness iz 10% betta when wearin’ a blocka", "GoodwivBlockas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Ranged | AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsMainAgent && victim.WieldedOffhandWeapon.IsShield()));
			this._goodwivBlockasPassive3.Initialize(this.CareerID, "25 more Boys fer da mob", "GoodwivBlockas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.PartySize, false, null, false));
			this._goodwivBlockasPassive4.Initialize(this.CareerID, "‘Ardiness uv choppa Boys iz 10% betta", "GoodwivBlockas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopDamage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.BelongsToMainParty() && !attacker.IsHero && (attacker.Character as CharacterObject).IsOrc() && !attacker.HasMount && mask == AttackTypeMask.Melee));
			this._meanestanDaBaddestPassive1.Initialize(this.CareerID, "10% betta killin’", "MeanestanDaBaddest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._meanestanDaBaddestPassive2.Initialize(this.CareerID, "5 more Bosses fer da mob", "MeanestanDaBaddest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._meanestanDaBaddestPassive3.Initialize(this.CareerID, "50% more shinies when leavin’ loot in Kwartamasta piles", "MeanestanDaBaddest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.Special, true, null, false));
			this._meanestanDaBaddestPassive4.Initialize(this.CareerID, "Big Bosses in da mob pay 5 Teef e’ry day", "MeanestanDaBaddest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.Special, false, null, false));
			this._getToDaChoppasPassive1.Initialize(this.CareerID, "10% betta killin’", "GetToDaChoppas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && !attacker.WieldedWeapon.IsEmpty && (attacker.WieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.OneHandedAxe || attacker.WieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.TwoHandedAxe)));
			this._getToDaChoppasPassive2.Initialize(this.CareerID, "5 more Bosses fer da mob", "GetToDaChoppas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(5f, PassiveEffectType.CompanionLimit, false, null, false));
			this._getToDaChoppasPassive3.Initialize(this.CareerID, "10% betta killin’ when wearin’ small, bigga’, an’ longa’ choppas", "GetToDaChoppas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && OrcBossCareerChoices.HasAllThreeWeaponTypes(attacker)));
			this._getToDaChoppasPassive4.Initialize(this.CareerID, "50% more Teef afta' duelin’ Warbosses", "GetToDaChoppas", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, true, null, false));
			this._leafNuffinBehinPassive1.Initialize(this.CareerID, "Da Boys take one-forf less Teef to get betta", "LeafNuffinBehin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-25f, PassiveEffectType.CustomResourceUpgradeCostModifier, true, null, false));
			this._leafNuffinBehinPassive2.Initialize(this.CareerID, "Ignore 20% uv armoured bits wiv choppas", "LeafNuffinBehin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._leafNuffinBehinPassive3.Initialize(this.CareerID, "50 more Boys fer da mob", "LeafNuffinBehin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.PartySize, false, null, false));
			this._leafNuffinBehinPassive4.Initialize(this.CareerID, "Less Morale penalty uv Extort Teef", "LeafNuffinBehin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, true, null, false));
			this._bestofDaBestPassive1.Initialize(this.CareerID, "10% betta killin’", "BestofDaBest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, null));
			this._bestofDaBestPassive2.Initialize(this.CareerID, "Choppa attacks are 10% fasta", "BestofDaBest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.SwingSpeed, true, null, false));
			this._bestofDaBestPassive3.Initialize(this.CareerID, "75 more tuffness", "BestofDaBest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(75f, PassiveEffectType.Health, false, null, false));
			this._bestofDaBestPassive4.Initialize(this.CareerID, "100 more tuffness fer Big Bosses in da mob", "BestofDaBest", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(100f, PassiveEffectType.Special, true, null, false));
		}

		// Token: 0x0400060A RID: 1546
		private CareerChoiceObject _bossRoot;

		// Token: 0x0400060B RID: 1547
		private CareerChoiceObject _tufferDanNailsPassive1;

		// Token: 0x0400060C RID: 1548
		private CareerChoiceObject _tufferDanNailsPassive2;

		// Token: 0x0400060D RID: 1549
		private CareerChoiceObject _tufferDanNailsPassive3;

		// Token: 0x0400060E RID: 1550
		private CareerChoiceObject _tufferDanNailsPassive4;

		// Token: 0x0400060F RID: 1551
		private CareerChoiceObject _tufferDanNailsKeystone;

		// Token: 0x04000610 RID: 1552
		private CareerChoiceObject _youAnWotArmourPassive1;

		// Token: 0x04000611 RID: 1553
		private CareerChoiceObject _youAnWotArmourPassive2;

		// Token: 0x04000612 RID: 1554
		private CareerChoiceObject _youAnWotArmourPassive3;

		// Token: 0x04000613 RID: 1555
		private CareerChoiceObject _youAnWotArmourPassive4;

		// Token: 0x04000614 RID: 1556
		private CareerChoiceObject _youAnWotArmourKeystone;

		// Token: 0x04000615 RID: 1557
		private CareerChoiceObject _goodwivBlockasPassive1;

		// Token: 0x04000616 RID: 1558
		private CareerChoiceObject _goodwivBlockasPassive2;

		// Token: 0x04000617 RID: 1559
		private CareerChoiceObject _goodwivBlockasPassive3;

		// Token: 0x04000618 RID: 1560
		private CareerChoiceObject _goodwivBlockasPassive4;

		// Token: 0x04000619 RID: 1561
		private CareerChoiceObject _goodwivBlockasKeystone;

		// Token: 0x0400061A RID: 1562
		private CareerChoiceObject _meanestanDaBaddestPassive1;

		// Token: 0x0400061B RID: 1563
		private CareerChoiceObject _meanestanDaBaddestPassive2;

		// Token: 0x0400061C RID: 1564
		private CareerChoiceObject _meanestanDaBaddestPassive3;

		// Token: 0x0400061D RID: 1565
		private CareerChoiceObject _meanestanDaBaddestPassive4;

		// Token: 0x0400061E RID: 1566
		private CareerChoiceObject _meanestanDaBaddestKeystone;

		// Token: 0x0400061F RID: 1567
		private CareerChoiceObject _getToDaChoppasPassive1;

		// Token: 0x04000620 RID: 1568
		private CareerChoiceObject _getToDaChoppasPassive2;

		// Token: 0x04000621 RID: 1569
		private CareerChoiceObject _getToDaChoppasPassive3;

		// Token: 0x04000622 RID: 1570
		private CareerChoiceObject _getToDaChoppasPassive4;

		// Token: 0x04000623 RID: 1571
		private CareerChoiceObject _getToDaChoppasKeystone;

		// Token: 0x04000624 RID: 1572
		private CareerChoiceObject _leafNuffinBehinPassive1;

		// Token: 0x04000625 RID: 1573
		private CareerChoiceObject _leafNuffinBehinPassive2;

		// Token: 0x04000626 RID: 1574
		private CareerChoiceObject _leafNuffinBehinPassive3;

		// Token: 0x04000627 RID: 1575
		private CareerChoiceObject _leafNuffinBehinPassive4;

		// Token: 0x04000628 RID: 1576
		private CareerChoiceObject _leafNuffinBehinKeystone;

		// Token: 0x04000629 RID: 1577
		private CareerChoiceObject _bestofDaBestPassive1;

		// Token: 0x0400062A RID: 1578
		private CareerChoiceObject _bestofDaBestPassive2;

		// Token: 0x0400062B RID: 1579
		private CareerChoiceObject _bestofDaBestPassive3;

		// Token: 0x0400062C RID: 1580
		private CareerChoiceObject _bestofDaBestPassive4;

		// Token: 0x0400062D RID: 1581
		private CareerChoiceObject _bestofDaBestKeystone;
	}
}
