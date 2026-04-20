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
	// Token: 0x0200014E RID: 334
	public class OrcShamanCareerChoices : TORCareerChoicesBase
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x0005373F File Offset: 0x0005193F
		public OrcShamanCareerChoices(CareerObject id)
			: base(id)
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0005374C File Offset: 0x0005194C
		private static bool IsWearingLightArmor(Agent agent)
		{
			bool flag = agent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = 0f;
				EquipmentElement equipmentElement = agent.SpawnEquipment[EquipmentIndex.NumAllWeaponSlots];
				bool flag3 = !equipmentElement.IsEmpty;
				if (flag3)
				{
					num += equipmentElement.GetEquipmentElementWeight();
				}
				EquipmentElement equipmentElement2 = agent.SpawnEquipment[EquipmentIndex.Body];
				bool flag4 = !equipmentElement2.IsEmpty;
				if (flag4)
				{
					num += equipmentElement2.GetEquipmentElementWeight();
				}
				EquipmentElement equipmentElement3 = agent.SpawnEquipment[EquipmentIndex.Leg];
				bool flag5 = !equipmentElement3.IsEmpty;
				if (flag5)
				{
					num += equipmentElement3.GetEquipmentElementWeight();
				}
				EquipmentElement equipmentElement4 = agent.SpawnEquipment[EquipmentIndex.Gloves];
				bool flag6 = !equipmentElement4.IsEmpty;
				if (flag6)
				{
					num += equipmentElement4.GetEquipmentElementWeight();
				}
				EquipmentElement equipmentElement5 = agent.SpawnEquipment[EquipmentIndex.Cape];
				bool flag7 = !equipmentElement5.IsEmpty;
				if (flag7)
				{
					num += equipmentElement5.GetEquipmentElementWeight();
				}
				flag2 = num < 15f;
			}
			return flag2;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00053848 File Offset: 0x00051A48
		protected override void RegisterAll()
		{
			this._shamanRoot = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("OrcShamanRoot"));
			this._bonesAnFirepitzKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bonesAnFirepitzKeystone".UnderscoreFirstCharToUpper()));
			this._bonesAnFirepitzPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bonesAnFirepitzPassive1".UnderscoreFirstCharToUpper()));
			this._bonesAnFirepitzPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bonesAnFirepitzPassive2".UnderscoreFirstCharToUpper()));
			this._bonesAnFirepitzPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bonesAnFirepitzPassive3".UnderscoreFirstCharToUpper()));
			this._bonesAnFirepitzPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_bonesAnFirepitzPassive4".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcayneKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_visionsUvDaOrcayneKeystone".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcaynePassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_visionsUvDaOrcaynePassive1".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcaynePassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_visionsUvDaOrcaynePassive2".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcaynePassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_visionsUvDaOrcaynePassive3".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcaynePassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_visionsUvDaOrcaynePassive4".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreenKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giftzFromDaGreatGreenKeystone".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreenPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giftzFromDaGreatGreenPassive1".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreenPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giftzFromDaGreatGreenPassive2".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreenPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giftzFromDaGreatGreenPassive3".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreenPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_giftzFromDaGreatGreenPassive4".UnderscoreFirstCharToUpper()));
			this._brutalCunninKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_brutalCunninKeystone".UnderscoreFirstCharToUpper()));
			this._brutalCunninPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_brutalCunninPassive1".UnderscoreFirstCharToUpper()));
			this._brutalCunninPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_brutalCunninPassive2".UnderscoreFirstCharToUpper()));
			this._brutalCunninPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_brutalCunninPassive3".UnderscoreFirstCharToUpper()));
			this._brutalCunninPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_brutalCunninPassive4".UnderscoreFirstCharToUpper()));
			this._cunninBrutalityKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_cunninBrutalityKeystone".UnderscoreFirstCharToUpper()));
			this._cunninBrutalityPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_cunninBrutalityPassive1".UnderscoreFirstCharToUpper()));
			this._cunninBrutalityPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_cunninBrutalityPassive2".UnderscoreFirstCharToUpper()));
			this._cunninBrutalityPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_cunninBrutalityPassive3".UnderscoreFirstCharToUpper()));
			this._cunninBrutalityPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_cunninBrutalityPassive4".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchinKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gorkAnMorkAreWatchinKeystone".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchinPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gorkAnMorkAreWatchinPassive1".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchinPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gorkAnMorkAreWatchinPassive2".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchinPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gorkAnMorkAreWatchinPassive3".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchinPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_gorkAnMorkAreWatchinPassive4".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaaghKeystone = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_powerUvDaWaaaghKeystone".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaaghPassive1 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_powerUvDaWaaaghPassive1".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaaghPassive2 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_powerUvDaWaaaghPassive2".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaaghPassive3 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_powerUvDaWaaaghPassive3".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaaghPassive4 = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceObject>(new CareerChoiceObject("_powerUvDaWaaaghPassive4".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00053D64 File Offset: 0x00051F64
		protected override void InitializeKeyStones()
		{
			this._shamanRoot.Initialize(this.CareerID, "Da Shaman iz da centah uv da WAAAGH! You kunnect yerself to da boys ‘round, an’ dey will give you more ju-ju powa’ fer ZAPPIN’ an’ BLASTIN’. But if da boys start dyin’, den yer zappy energy gets blasted outta ya, an’ they take it wiv dem! Da betta ya get, de more you can kunnect to da WAAAGH!. An’ remember to stay close to da old ways. Wearin’ ‘ard bits an’ metal an’ stuff like dem ‘ard boyz iz gunna get ya less ju-ju powa’", null, true, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._bonesAnFirepitzKeystone.Initialize(this.CareerID, "Call uv da Great Green iz always ready fer da scrap", "BonesAnFirepitz", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._visionsUvDaOrcayneKeystone.Initialize(this.CareerID, "Gaze uv Mork iz free an’ ready fer castin’ afta’ da Call uv da Great Green", "VisionsUvDaOrcayne", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject giftzFromDaGreatGreenKeystone = this._giftzFromDaGreatGreenKeystone;
			CareerObject careerID = this.CareerID;
			string text = "Call uv da Great Green iz betta wiv Spellcraft pointz";
			string text2 = "GiftzFromDaGreatGreen";
			bool flag = false;
			ChoiceType choiceType = ChoiceType.Keystone;
			List<CareerChoiceObject.MutationObject> list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list2 = list;
			CareerChoiceObject.MutationObject mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "CallOfDaGreen";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Spellcraft }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list2.Add(mutationObject);
			giftzFromDaGreatGreenKeystone.Initialize(careerID, text, text2, flag, choiceType, list, null);
			this._brutalCunninKeystone.Initialize(this.CareerID, "Call uv da Great Green gives da Boys 10% ‘ardiness fer sum time", "BrutalCunnin", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			this._cunninBrutalityKeystone.Initialize(this.CareerID, "Call uv da Great Green makes da Boys proppa killy fer sum time", "CunninBrutality", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
			CareerChoiceObject gorkAnMorkAreWatchinKeystone = this._gorkAnMorkAreWatchinKeystone;
			CareerObject careerID2 = this.CareerID;
			string text3 = "Call uv da Great Green iz betta wiv Faith pointz";
			string text4 = "GorkAnMorkAreWatchin";
			bool flag2 = false;
			ChoiceType choiceType2 = ChoiceType.Keystone;
			list = new List<CareerChoiceObject.MutationObject>();
			List<CareerChoiceObject.MutationObject> list3 = list;
			mutationObject = new CareerChoiceObject.MutationObject();
			mutationObject.MutationTargetType = typeof(AbilityTemplate);
			mutationObject.MutationTargetOriginalId = "CallOfDaGreen";
			mutationObject.PropertyName = "Duration";
			mutationObject.PropertyValue = (CareerChoiceObject choice, object originalValue, Agent agent) => CareerHelper.AddSkillEffectToValue(choice, agent, new List<SkillObject> { TORSkills.Faith }, 0.05f, false, false);
			mutationObject.MutationType = OperationType.Add;
			list3.Add(mutationObject);
			gorkAnMorkAreWatchinKeystone.Initialize(careerID2, text3, text4, flag2, choiceType2, list, null);
			this._powerUvDaWaaaghKeystone.Initialize(this.CareerID, "Call uv da Great Green makes ya 50% tuffer fer sum time", "PowerUvDaWaaagh", false, ChoiceType.Keystone, new List<CareerChoiceObject.MutationObject>(), null);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00053F5C File Offset: 0x0005215C
		protected override void InitializePassives()
		{
			this._bonesAnFirepitzPassive1.Initialize(this.CareerID, "Get 15 mumbo-jumbo pointz afta' winnin' brawls", "BonesAnFirepitz", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			this._bonesAnFirepitzPassive2.Initialize(this.CareerID, "10 more mumbo-jumbo pointz", "BonesAnFirepitz", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._bonesAnFirepitzPassive3.Initialize(this.CareerID, "Betta findiness uv mumbo-jumbo fings afta' scraps", "BonesAnFirepitz", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.Special, true, null, false));
			this._bonesAnFirepitzPassive4.Initialize(this.CareerID, "More mumbo-jumbo eks-perr-yens afta' lootin' Idols", "BonesAnFirepitz", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, true, null, false));
			this._visionsUvDaOrcaynePassive1.Initialize(this.CareerID, "Da mob can see fartha", "VisionsUvDaOrcayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(35f, PassiveEffectType.PartySpottingRange, true, null, false));
			this._visionsUvDaOrcaynePassive2.Initialize(this.CareerID, "Mumbo-jumbo is 10% betta killy when wearin' armour bits below 15", "VisionsUvDaOrcayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Spell && OrcShamanCareerChoices.IsWearingLightArmor(attacker)));
			this._visionsUvDaOrcaynePassive3.Initialize(this.CareerID, "More meat an' shinies afta lootin' Idolz", "VisionsUvDaOrcayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Special, true, null, false));
			this._visionsUvDaOrcaynePassive4.Initialize(this.CareerID, "10% betta killin when carryin’ a staff", "VisionsUvDaOrcayne", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && !attacker.WieldedWeapon.IsEmpty && attacker.WieldedWeapon.Item.IsMagicalStaff()));
			this._giftzFromDaGreatGreenPassive1.Initialize(this.CareerID, "More Faith eks-perr-yens afta' lootin' Idols", "GiftzFromDaGreatGreen", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(1f, PassiveEffectType.Special, true, null, false));
			this._giftzFromDaGreatGreenPassive2.Initialize(this.CareerID, "10% betta mumbo-jumbo killin’", "GiftzFromDaGreatGreen", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			this._giftzFromDaGreatGreenPassive3.Initialize(this.CareerID, "50 more tuffness", "GiftzFromDaGreatGreen", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Health, false, null, false));
			this._giftzFromDaGreatGreenPassive4.Initialize(this.CareerID, "Get 15 mumbo-jumbo pointz afta' winnin' scraps", "GiftzFromDaGreatGreen", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(15f, PassiveEffectType.Special, false, null, false));
			this._brutalCunninPassive1.Initialize(this.CareerID, "60 more Boys fer da mob", "BrutalCunnin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(60f, PassiveEffectType.PartySize, false, null, false));
			this._brutalCunninPassive2.Initialize(this.CareerID, "50 more tuffness", "BrutalCunnin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(50f, PassiveEffectType.Health, false, null, false));
			this._brutalCunninPassive3.Initialize(this.CareerID, "10% betta killin’", "BrutalCunnin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Physical, 10f), AttackTypeMask.Melee, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Melee && !attacker.WieldedWeapon.IsEmpty && (attacker.WieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.OneHandedAxe || attacker.WieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.TwoHandedAxe)));
			this._brutalCunninPassive4.Initialize(this.CareerID, "No more stumblin' from puny hits", "BrutalCunnin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(25f, PassiveEffectType.ShruggedOff, false, null, false));
			this._cunninBrutalityPassive1.Initialize(this.CareerID, "Mumbo-jumbo is 10% betta killy when wearin' armour bits below 15", "CunninBrutality", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => attacker.IsMainAgent && mask == AttackTypeMask.Spell && OrcShamanCareerChoices.IsWearingLightArmor(attacker)));
			this._cunninBrutalityPassive2.Initialize(this.CareerID, "10 more mumbo-jumbo pointz", "CunninBrutality", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._cunninBrutalityPassive3.Initialize(this.CareerID, "10% betta Lukk", "CunninBrutality", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, null));
			this._cunninBrutalityPassive4.Initialize(this.CareerID, "Ignore 20% uv armoured bits wiv choppas", "CunninBrutality", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(-20f, PassiveEffectType.ArmorPenetration, AttackTypeMask.Melee));
			this._gorkAnMorkAreWatchinPassive1.Initialize(this.CareerID, "15% betta mumbo-jumbo 'ardiness when wearin' armour bits below 15", "GorkAnMorkAreWatchin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.Magical, 15f), AttackTypeMask.Spell, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsMainAgent && OrcShamanCareerChoices.IsWearingLightArmor(victim)));
			this._gorkAnMorkAreWatchinPassive2.Initialize(this.CareerID, "10 more mumbo-jumbo pointz", "GorkAnMorkAreWatchin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(10f, PassiveEffectType.WindsOfMagic, false, null, false));
			this._gorkAnMorkAreWatchinPassive3.Initialize(this.CareerID, "10% betta Lukk fer da Boys", "GorkAnMorkAreWatchin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.TroopResistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.BelongsToMainParty() && !victim.IsHero && (victim.Character as CharacterObject).IsGreenskin()));
			this._gorkAnMorkAreWatchinPassive4.Initialize(this.CareerID, "70 more tuffness fer Shaman Bosses in da mob", "GorkAnMorkAreWatchin", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(70f, PassiveEffectType.Special, true, null, false));
			this._powerUvDaWaaaghPassive1.Initialize(this.CareerID, "Mumbo-jumbo is 10% betta killy", "PowerUvDaWaaagh", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Damage, new DamageProportionTuple(DamageType.Magical, 10f), AttackTypeMask.Spell, null));
			this._powerUvDaWaaaghPassive2.Initialize(this.CareerID, "30 more mumbo-jumbo pointz fer Shaman Bosses", "PowerUvDaWaaagh", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(30f, PassiveEffectType.Special, true, null, false));
			this._powerUvDaWaaaghPassive3.Initialize(this.CareerID, "10% betta Lukk when wearin' armour bits below 15", "PowerUvDaWaaagh", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(PassiveEffectType.Resistance, new DamageProportionTuple(DamageType.All, 10f), AttackTypeMask.All, (Agent attacker, Agent victim, AttackTypeMask mask) => victim.IsMainAgent && OrcShamanCareerChoices.IsWearingLightArmor(victim)));
			this._powerUvDaWaaaghPassive4.Initialize(this.CareerID, "60 more Boys fer da mob", "PowerUvDaWaaagh", false, ChoiceType.Passive, null, new CareerChoiceObject.PassiveEffect(60f, PassiveEffectType.PartySize, false, null, false));
		}

		// Token: 0x0400062E RID: 1582
		private CareerChoiceObject _shamanRoot;

		// Token: 0x0400062F RID: 1583
		private CareerChoiceObject _bonesAnFirepitzPassive1;

		// Token: 0x04000630 RID: 1584
		private CareerChoiceObject _bonesAnFirepitzPassive2;

		// Token: 0x04000631 RID: 1585
		private CareerChoiceObject _bonesAnFirepitzPassive3;

		// Token: 0x04000632 RID: 1586
		private CareerChoiceObject _bonesAnFirepitzPassive4;

		// Token: 0x04000633 RID: 1587
		private CareerChoiceObject _bonesAnFirepitzKeystone;

		// Token: 0x04000634 RID: 1588
		private CareerChoiceObject _visionsUvDaOrcaynePassive1;

		// Token: 0x04000635 RID: 1589
		private CareerChoiceObject _visionsUvDaOrcaynePassive2;

		// Token: 0x04000636 RID: 1590
		private CareerChoiceObject _visionsUvDaOrcaynePassive3;

		// Token: 0x04000637 RID: 1591
		private CareerChoiceObject _visionsUvDaOrcaynePassive4;

		// Token: 0x04000638 RID: 1592
		private CareerChoiceObject _visionsUvDaOrcayneKeystone;

		// Token: 0x04000639 RID: 1593
		private CareerChoiceObject _giftzFromDaGreatGreenPassive1;

		// Token: 0x0400063A RID: 1594
		private CareerChoiceObject _giftzFromDaGreatGreenPassive2;

		// Token: 0x0400063B RID: 1595
		private CareerChoiceObject _giftzFromDaGreatGreenPassive3;

		// Token: 0x0400063C RID: 1596
		private CareerChoiceObject _giftzFromDaGreatGreenPassive4;

		// Token: 0x0400063D RID: 1597
		private CareerChoiceObject _giftzFromDaGreatGreenKeystone;

		// Token: 0x0400063E RID: 1598
		private CareerChoiceObject _brutalCunninPassive1;

		// Token: 0x0400063F RID: 1599
		private CareerChoiceObject _brutalCunninPassive2;

		// Token: 0x04000640 RID: 1600
		private CareerChoiceObject _brutalCunninPassive3;

		// Token: 0x04000641 RID: 1601
		private CareerChoiceObject _brutalCunninPassive4;

		// Token: 0x04000642 RID: 1602
		private CareerChoiceObject _brutalCunninKeystone;

		// Token: 0x04000643 RID: 1603
		private CareerChoiceObject _cunninBrutalityPassive1;

		// Token: 0x04000644 RID: 1604
		private CareerChoiceObject _cunninBrutalityPassive2;

		// Token: 0x04000645 RID: 1605
		private CareerChoiceObject _cunninBrutalityPassive3;

		// Token: 0x04000646 RID: 1606
		private CareerChoiceObject _cunninBrutalityPassive4;

		// Token: 0x04000647 RID: 1607
		private CareerChoiceObject _cunninBrutalityKeystone;

		// Token: 0x04000648 RID: 1608
		private CareerChoiceObject _gorkAnMorkAreWatchinPassive1;

		// Token: 0x04000649 RID: 1609
		private CareerChoiceObject _gorkAnMorkAreWatchinPassive2;

		// Token: 0x0400064A RID: 1610
		private CareerChoiceObject _gorkAnMorkAreWatchinPassive3;

		// Token: 0x0400064B RID: 1611
		private CareerChoiceObject _gorkAnMorkAreWatchinPassive4;

		// Token: 0x0400064C RID: 1612
		private CareerChoiceObject _gorkAnMorkAreWatchinKeystone;

		// Token: 0x0400064D RID: 1613
		private CareerChoiceObject _powerUvDaWaaaghPassive1;

		// Token: 0x0400064E RID: 1614
		private CareerChoiceObject _powerUvDaWaaaghPassive2;

		// Token: 0x0400064F RID: 1615
		private CareerChoiceObject _powerUvDaWaaaghPassive3;

		// Token: 0x04000650 RID: 1616
		private CareerChoiceObject _powerUvDaWaaaghPassive4;

		// Token: 0x04000651 RID: 1617
		private CareerChoiceObject _powerUvDaWaaaghKeystone;
	}
}
