using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x02000130 RID: 304
	public class TORPerks
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00041200 File Offset: 0x0003F400
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00041207 File Offset: 0x0003F407
		public static TORPerks Instance { get; private set; }

		// Token: 0x060007BC RID: 1980 RVA: 0x0004120F File Offset: 0x0003F40F
		public TORPerks()
		{
			TORPerks.Instance = this;
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00041230 File Offset: 0x0003F430
		private void RegisterAll()
		{
			this._runAndGun = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("RunAndGun"));
			this._mountedHeritage = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("MountedHeritage"));
			this._firingDrills = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("FiringDrills"));
			this._ammoWagons = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("AmmoWagons"));
			this._closeQuarters = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("CloseQuarters"));
			this._deadEye = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("DeadEye"));
			this._bulletProof = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("BulletProof"));
			this._bombingSuit = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("BombingSuit"));
			this._packItIn = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("PackItIn"));
			this._steelTerror = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("SteelTerror"));
			this._piercingShots = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("PiercingShots"));
			this._entrySpells = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("EntrySpells"));
			this._adeptSpells = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("AdeptSpells"));
			this._masterSpells = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("MasterSpells"));
			this._selfish = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Selfish"));
			this._wellControlled = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("WellControlled"));
			this._librarian = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Librarian"));
			this._storyTeller = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("StoryTeller"));
			this._overCaster = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("OverCaster"));
			this._efficientSpellCaster = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("EfficientSpellCaster"));
			this._improvision = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Improvision"));
			this._catalyst = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Catalyst"));
			this._dampener = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Dampener"));
			this._arcaneLink = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("ArcaneLink"));
			this._trueTransmutation = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("TrueTransmutation"));
			this._novicePrayers = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("NovicePrayers"));
			this._adeptPrayers = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("AdeptPrayers"));
			this._grandPrayers = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("GrandPrayers"));
			this._devotee = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Devotee"));
			this._divineMission = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("DivineMission"));
			this._imperturbable = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Imperturbable"));
			this._superstitious = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Superstitious"));
			this._offering = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Offering"));
			this._blessed = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Blessed"));
			this._foreSight = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("ForeSight"));
			this._revival = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Revival"));
			this._spirit = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Spirit"));
			this._miracle = Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject("Miracle"));
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000416D8 File Offset: 0x0003F8D8
		private void InitializeAll()
		{
			this._runAndGun.Initialize("{=str_tor_perk_run_and_gun_label}Run and Gun", TORSkills.GunPowder, 50, this._mountedHeritage, "{=str_tor_perk_run_and_gun_1}While on foot and using a pistol, your accuracy penalty for moving is reduced by 20%.", PartyRole.Personal, -0.2f, EffectIncrementType.AddFactor, "{=str_tor_perk_run_and_gun_2}Gunpowder infantry troops in your party have their gunpowder skill increased by 30.", PartyRole.PartyLeader, 30f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.OnFoot | TroopUsageFlags.Ranged);
			this._mountedHeritage.Initialize("{=str_tor_perk_mounted_heritage_label}Mounted Heritage", TORSkills.GunPowder, 50, this._runAndGun, "{=str_tor_perk_mounted_heritage_1}Your accuracy is increased by 20% with gunpowder weapons when mounted.", PartyRole.Personal, -0.2f, EffectIncrementType.AddFactor, "{=str_tor_perk_mounted_heritage_2}Mounted ranged troops in your party have their riding skill increased by 30.", PartyRole.PartyLeader, 30f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.Mounted | TroopUsageFlags.Ranged);
			this._firingDrills.Initialize("{=str_tor_perk_firing_drills_label}Firing Drills", TORSkills.GunPowder, 100, this._ammoWagons, "{=str_tor_perk_firing_drills_1}Immediately gain +1 Discipline.", PartyRole.Personal, 1f, EffectIncrementType.Add, "{=str_tor_perk_firing_drills_2}Gunpowder troops in your party recieve +5 experience per day.", PartyRole.PartyLeader, 5f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.Ranged);
			this._ammoWagons.Initialize("{=str_tor_perk_ammunition_wagons_label}Ammunition Wagons", TORSkills.GunPowder, 100, this._firingDrills, "{=str_tor_perk_ammunition_wagons_1}+50% starting ammunition for all gunpowder troops (including player).", PartyRole.PartyLeader, 0.5f, EffectIncrementType.AddFactor, "{=str_tor_perk_ammunition_wagons_2}Increase your party's inventory capacity by 30%.", PartyRole.PartyLeader, 0.3f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._closeQuarters.Initialize("{=str_tor_perk_close_quarter_label}Close Quarters", TORSkills.GunPowder, 150, this._deadEye, "{=str_tor_perk_close_quarter_1}You deal 25% increased damage with gunpowder weapons to enemies within 7 meters.", PartyRole.Personal, 0.25f, EffectIncrementType.AddFactor, "{=str_tor_perk_close_quarter_2}Ranged troops in your party have their One-handed skill increased by 30.", PartyRole.PartyLeader, 30f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.Ranged);
			this._deadEye.Initialize("{=str_tor_perk_dead_eye_label}Dead Eye", TORSkills.GunPowder, 150, this._closeQuarters, "{=str_tor_perk_dead_eye_1}You deal 30% increased damage with longrifles.", PartyRole.Personal, 0.3f, EffectIncrementType.AddFactor, "{=str_tor_perk_dead_eye_2}Two-Handed gunpowder troops in your formation have their accuracy increased by 20%.", PartyRole.Captain, -0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.Ranged);
			this._bulletProof.Initialize("{=str_tor_perk_bullet_proof_label}Bullet Proof", TORSkills.GunPowder, 200, this._bombingSuit, "{=str_tor_perk_bullet_proof_1}You take 15% less damage from handheld ranged weapons.", PartyRole.Personal, -0.15f, EffectIncrementType.AddFactor, "{=str_tor_perk_bullet_proof_2}Troops in your formation receive 5% less damage from handheld ranged weapons.", PartyRole.Captain, -0.05f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._bombingSuit.Initialize("{=str_tor_perk_bomb_suit_label}Bomb Suit", TORSkills.GunPowder, 200, this._bulletProof, "{=str_tor_perk_bomb_suit_1}You take 25% less damage from siege artillery and explosions.", PartyRole.Personal, -0.25f, EffectIncrementType.AddFactor, "{=str_tor_perk_bomb_suit_2}Troops in your formation receive 10% less damage from siege artillery and explosions.", PartyRole.Captain, -0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._packItIn.Initialize("{=str_tor_perk_pack_it_in_label}Pack It In", TORSkills.GunPowder, 250, this._steelTerror, "{=str_tor_perk_pack_it_in_1}When you are using a multi-projectile gunpowder weapon, increase the number of projectiles by 50%.", PartyRole.Personal, 0.5f, EffectIncrementType.AddFactor, "{=str_tor_perk_pack_it_in_2}Troops in your formation using explosive gunpowder weapons gain +10% bonus damage and the damage is converted to Fire Damage.", PartyRole.Captain, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._steelTerror.Initialize("{=str_tor_perk_steel_terror_label}Steel Terror", TORSkills.GunPowder, 250, this._packItIn, "{=str_tor_perk_steel_terror_1}Artillery and explosive weapons in your party deal +10% morale damage in battle.", PartyRole.PartyLeader, 0.1f, EffectIncrementType.AddFactor, "{=str_tor_perk_steel_terror_2}Artillery crews and engineers in your party become unbreakable due to morale loss.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.None);
			this._piercingShots.Initialize("{=str_tor_perk_piercing_shots_label}Piercing Shots", TORSkills.GunPowder, 300, null, "{=str_tor_perk_piercing_shots_1}Your shots ignore 50% of enemy armor and penetrate shields.", PartyRole.Personal, -0.5f, EffectIncrementType.AddFactor, "{=str_tor_perk_piercing_shots_2}Gunpowder troops in your party pierce shields.", PartyRole.PartyLeader, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._entrySpells.Initialize("{=str_tor_perk_novice_spellcaster_label}Novice Spellcaster", TORSkills.Spellcraft, 25, null, "{=str_tor_perk_novice_spellcaster_1}Gain access to entry level spells.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._adeptSpells.Initialize("{=str_tor_perk_adept_spellcaster_label}Adept Spellcaster", TORSkills.Spellcraft, 100, null, "{=str_tor_perk_adept_spellcaster_1}Gain access to adept level spells.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._masterSpells.Initialize("{=str_tor_perk_master_spellcaster_label}Master Spellcaster", TORSkills.Spellcraft, 200, null, "{=str_tor_perk_master_spellcaster_1}Gain access to master level spells.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._selfish.Initialize("{=str_tor_perk_selfish_label}Selfish", TORSkills.Spellcraft, 50, this._wellControlled, "{=str_tor_perk_selfish_1}Your damaging spells do 90% reduced damage to yourself.", PartyRole.Personal, -0.9f, EffectIncrementType.AddFactor, "{=str_tor_perk_selfish_2}Your self targeted buff spells have 50% more duration.", PartyRole.Personal, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._wellControlled.Initialize("{=str_tor_perk_well_controlled_label}Well Controlled", TORSkills.Spellcraft, 50, this._selfish, "{=str_tor_perk_well_controlled_1}Your damaging spells do 30% less damage to troops in your party.", PartyRole.Personal, -0.3f, EffectIncrementType.AddFactor, "{=str_tor_perk_well_controlled_2}Gain 5% advantage in simulation battles.", PartyRole.PartyLeader, 0.05f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._librarian.Initialize("{=str_tor_perk_librarian_label}Librarian", TORSkills.Spellcraft, 125, this._storyTeller, "{=str_tor_perk_librarian_1}You gain double experience from reading books.", PartyRole.Personal, 1f, EffectIncrementType.AddFactor, "{=str_tor_perk_librarian_2}Learning new spells cost 50% less gold.", PartyRole.Personal, -0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._storyTeller.Initialize("{=str_tor_perk_story_teller_label}Storyteller", TORSkills.Spellcraft, 125, this._librarian, "{=str_tor_perk_story_teller_1}Every companion in your party gains 1000 experience in a random skill per day.", PartyRole.PartyLeader, 1000f, EffectIncrementType.Add, "{=str_tor_perk_story_teller_2}Your party gains a permanent +5 increase to party morale.", PartyRole.PartyLeader, 5f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.None);
			this._overCaster.Initialize("{=str_tor_perk_overcaster_label}Overcaster", TORSkills.Spellcraft, 150, this._efficientSpellCaster, "{=str_tor_perk_overcaster_1}Your instant damaging and healing spells are 20% more effective but cost 30% more winds of magic.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, string.Empty, PartyRole.None, 0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._efficientSpellCaster.Initialize("{=str_tor_perk_effective_spellcaster_label}Efficient Spellcaster", TORSkills.Spellcraft, 150, this._overCaster, "{=str_tor_perk_effective_spellcaster_1}Your instant damaging and healing spells are 20% less effective, but cost 30% less winds of magic.", PartyRole.Personal, -0.2f, EffectIncrementType.AddFactor, string.Empty, PartyRole.None, -0.15f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._improvision.Initialize("{=str_tor_perk_improvision_label}Improvision", TORSkills.Spellcraft, 225, this._catalyst, "{=str_tor_perk_improvision_1}Your Winds of Magic is set to 25 if you have less than that at the beginning of the battle.", PartyRole.Personal, 25f, EffectIncrementType.Add, "{=str_tor_perk_improvision_2}+10% Persuasion chance during speech checks.", PartyRole.Personal, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._catalyst.Initialize("{=str_tor_perk_catalyst_label}Catalyst", TORSkills.Spellcraft, 225, this._improvision, "{=str_tor_perk_catalyst_1}For every magical item in your equipment slots you gain +5 extra Winds of magic at the start of battle.", PartyRole.Personal, 5f, EffectIncrementType.Add, "{=str_tor_perk_catalyst_2}You gain +20% Winds of Magic regeneration while waiting in a town.", PartyRole.Personal, 0.2f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._dampener.Initialize("{=str_tor_perk_dampener_label}Dampener", TORSkills.Spellcraft, 250, this._arcaneLink, "{=str_tor_perk_dampener_1}Damage dealt by your damaging spells is reduced by 15%, but troops in your formation take 30% less damage from spells.", PartyRole.Personal, -0.15f, EffectIncrementType.AddFactor, "{=str_tor_perk_dampener_2}You gain 5% ward save.", PartyRole.Personal, -0.05f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._arcaneLink.Initialize("{=str_tor_perk_arcane_link_label}Arcane Link", TORSkills.Spellcraft, 250, this._dampener, "{=str_tor_perk_arcane_link_1}Any buffs you cast on a friendly unit will now also apply to you even if you are not in range.", PartyRole.Personal, 1f, EffectIncrementType.Add, "{=str_tor_perk_arcane_link_2}As formation Captain, all troops in your formation deal additonal 10% magic damage.", PartyRole.Captain, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._trueTransmutation.Initialize("{=str_tor_perk_true_transmutation_label}True Transmutation", TORSkills.Spellcraft, 300, null, "{=str_tor_perk_true_transmutation_1}Allows you to apply 2 enchantments to weapons. Dwarfs can apply a 3rd enchantment.", PartyRole.Personal, 2f, EffectIncrementType.Add, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._novicePrayers.Initialize("{=str_tor_perk_novice_prayer_label}Novice Prayers", TORSkills.Faith, 25, null, "{=str_tor_perk_novice_prayer_1}Gain access to all novice level battle prayers.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._adeptPrayers.Initialize("{=str_tor_perk_adept_prayer_label}Adept Prayers", TORSkills.Faith, 75, null, "{=str_tor_perk_adept_prayer_1}Gain access to all adept level battle prayers.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._grandPrayers.Initialize("{=str_tor_perk_grand_prayer_label}Grand Prayers", TORSkills.Faith, 125, null, "{=str_tor_perk_grand_prayer_1}Gain access to all grand level battle prayers.", PartyRole.Personal, 0f, EffectIncrementType.Invalid, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._devotee.Initialize("{=str_tor_perk_devotee_label}Devotee", TORSkills.Faith, 50, this._divineMission, "{=str_tor_perk_devotee_1}You gain +3 hitpoints for every point in Discipline.", PartyRole.Personal, 3f, EffectIncrementType.Add, "{=str_tor_perk_devotee_2}Praying at a shrine grants 50% increased devotion towards your chosen religion.", PartyRole.Personal, 0.5f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._divineMission.Initialize("{=str_tor_perk_divine_mission_label}Divine Mission", TORSkills.Faith, 50, this._devotee, "{=str_tor_perk_divine_mission_1}You gain 1 focus point in Medicine.", PartyRole.Personal, 1f, EffectIncrementType.Add, "{=str_tor_perk_divine_mission_2}5% increased militia growth in settlements owned by your clan.", PartyRole.ClanLeader, 0.05f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._imperturbable.Initialize("{=str_tor_perk_imperturbable_label}Imperturbable", TORSkills.Faith, 100, this._superstitious, "{=str_tor_perk_imperturbable_1}Gain 500 Faith skill experience every day while waiting in a town.", PartyRole.Personal, 500f, EffectIncrementType.Add, "{=str_tor_perk_imperturbable_2}Religious units in your party gain 10% physical resistance.", PartyRole.PartyLeader, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._superstitious.Initialize("{=str_tor_perk_superstitious_label}Superstitious", TORSkills.Faith, 100, this._imperturbable, "{=str_tor_perk_superstitious_1}Cursed regions on the world map have 20% reduced damaging effect on your party.", PartyRole.PartyLeader, -0.2f, EffectIncrementType.AddFactor, "{=str_tor_perk_superstitious_2}Religious units in your party gain 10% bonus physical damage.", PartyRole.PartyLeader, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._offering.Initialize("{=str_tor_perk_offering_label}Offering", TORSkills.Faith, 150, null, "{=str_tor_perk_offering_1}Obtain the ability to donate items at shrines as sacrifical offering to gain Faith.", PartyRole.Personal, 1f, EffectIncrementType.Add, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._blessed.Initialize("{=str_tor_perk_blessed_label}Blessed", TORSkills.Faith, 200, this._foreSight, "{=str_tor_perk_blessed_1}Your clan gains 3 Influence every day for every clan party with an active blessing.", PartyRole.ClanLeader, 3f, EffectIncrementType.Add, "{=str_tor_perk_blessed_2}While your party has an active blessing, religious units in your party gain 10xp every day.", PartyRole.PartyMember, 10f, EffectIncrementType.Add, TroopUsageFlags.None, TroopUsageFlags.None);
			this._foreSight.Initialize("{=str_tor_perk_foresight_label}Foresight", TORSkills.Faith, 200, this._blessed, "{=str_tor_perk_foresight_1}Gain a free attribute point.", PartyRole.Personal, 1f, EffectIncrementType.Add, "{=str_tor_perk_foresight_2}Increase your party's sight range on the campaign map by 10%.", PartyRole.PartyMember, 0.1f, EffectIncrementType.AddFactor, TroopUsageFlags.None, TroopUsageFlags.None);
			this._revival.Initialize("{=str_tor_perk_revival_label}Revival", TORSkills.Faith, 250, this._spirit, "{=str_tor_perk_revival_1}After all medicine/healing related skills fail, gain a second 30% chance for characters and units that would be killed to be wounded instead.", PartyRole.PartyLeader, 0.3f, EffectIncrementType.AddFactor, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._spirit.Initialize("{=str_tor_perk_spirit_label}Spirit", TORSkills.Faith, 250, this._revival, "{=str_tor_perk_spirit_1}Whenever a tier 6 or higher unit dies, distribute their experience among the rest of the troops in the party.", PartyRole.PartyLeader, 1f, EffectIncrementType.Add, "", PartyRole.None, 0f, EffectIncrementType.Invalid, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
			this._miracle.Initialize("{=str_tor_perk_miracle_label}Miracle", TORSkills.Faith, 300, null, "{=str_tor_perk_miracle_1}Your faith is so strong that it is able to manifest miraculous events from time to time.", PartyRole.Personal, 1f, EffectIncrementType.Add, "{=str_tor_perk_miracle_2}Allows you to apply 2 blessings to weapons.", PartyRole.Personal, 2f, EffectIncrementType.Add, TroopUsageFlags.Undefined, TroopUsageFlags.Undefined);
		}

		// Token: 0x040003D0 RID: 976
		private PerkObject _runAndGun;

		// Token: 0x040003D1 RID: 977
		private PerkObject _mountedHeritage;

		// Token: 0x040003D2 RID: 978
		private PerkObject _firingDrills;

		// Token: 0x040003D3 RID: 979
		private PerkObject _ammoWagons;

		// Token: 0x040003D4 RID: 980
		private PerkObject _closeQuarters;

		// Token: 0x040003D5 RID: 981
		private PerkObject _deadEye;

		// Token: 0x040003D6 RID: 982
		private PerkObject _bulletProof;

		// Token: 0x040003D7 RID: 983
		private PerkObject _bombingSuit;

		// Token: 0x040003D8 RID: 984
		private PerkObject _packItIn;

		// Token: 0x040003D9 RID: 985
		private PerkObject _steelTerror;

		// Token: 0x040003DA RID: 986
		private PerkObject _piercingShots;

		// Token: 0x040003DB RID: 987
		private PerkObject _entrySpells;

		// Token: 0x040003DC RID: 988
		private PerkObject _adeptSpells;

		// Token: 0x040003DD RID: 989
		private PerkObject _masterSpells;

		// Token: 0x040003DE RID: 990
		private PerkObject _selfish;

		// Token: 0x040003DF RID: 991
		private PerkObject _wellControlled;

		// Token: 0x040003E0 RID: 992
		private PerkObject _librarian;

		// Token: 0x040003E1 RID: 993
		private PerkObject _storyTeller;

		// Token: 0x040003E2 RID: 994
		private PerkObject _overCaster;

		// Token: 0x040003E3 RID: 995
		private PerkObject _efficientSpellCaster;

		// Token: 0x040003E4 RID: 996
		private PerkObject _improvision;

		// Token: 0x040003E5 RID: 997
		private PerkObject _catalyst;

		// Token: 0x040003E6 RID: 998
		private PerkObject _dampener;

		// Token: 0x040003E7 RID: 999
		private PerkObject _arcaneLink;

		// Token: 0x040003E8 RID: 1000
		private PerkObject _trueTransmutation;

		// Token: 0x040003E9 RID: 1001
		private PerkObject _novicePrayers;

		// Token: 0x040003EA RID: 1002
		private PerkObject _adeptPrayers;

		// Token: 0x040003EB RID: 1003
		private PerkObject _grandPrayers;

		// Token: 0x040003EC RID: 1004
		private PerkObject _devotee;

		// Token: 0x040003ED RID: 1005
		private PerkObject _divineMission;

		// Token: 0x040003EE RID: 1006
		private PerkObject _imperturbable;

		// Token: 0x040003EF RID: 1007
		private PerkObject _superstitious;

		// Token: 0x040003F0 RID: 1008
		private PerkObject _offering;

		// Token: 0x040003F1 RID: 1009
		private PerkObject _blessed;

		// Token: 0x040003F2 RID: 1010
		private PerkObject _foreSight;

		// Token: 0x040003F3 RID: 1011
		private PerkObject _revival;

		// Token: 0x040003F4 RID: 1012
		private PerkObject _spirit;

		// Token: 0x040003F5 RID: 1013
		private PerkObject _miracle;

		// Token: 0x020003FB RID: 1019
		public static class Spellcraft
		{
			// Token: 0x170003E8 RID: 1000
			// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x000E6506 File Offset: 0x000E4706
			public static PerkObject EntrySpells
			{
				get
				{
					return TORPerks.Instance._entrySpells;
				}
			}

			// Token: 0x170003E9 RID: 1001
			// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000E6512 File Offset: 0x000E4712
			public static PerkObject AdeptSpells
			{
				get
				{
					return TORPerks.Instance._adeptSpells;
				}
			}

			// Token: 0x170003EA RID: 1002
			// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000E651E File Offset: 0x000E471E
			public static PerkObject MasterSpells
			{
				get
				{
					return TORPerks.Instance._masterSpells;
				}
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000E652A File Offset: 0x000E472A
			public static PerkObject Selfish
			{
				get
				{
					return TORPerks.Instance._selfish;
				}
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000E6536 File Offset: 0x000E4736
			public static PerkObject WellControlled
			{
				get
				{
					return TORPerks.Instance._wellControlled;
				}
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000E6542 File Offset: 0x000E4742
			public static PerkObject Librarian
			{
				get
				{
					return TORPerks.Instance._librarian;
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000E654E File Offset: 0x000E474E
			public static PerkObject StoryTeller
			{
				get
				{
					return TORPerks.Instance._storyTeller;
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06001DFE RID: 7678 RVA: 0x000E655A File Offset: 0x000E475A
			public static PerkObject OverCaster
			{
				get
				{
					return TORPerks.Instance._overCaster;
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06001DFF RID: 7679 RVA: 0x000E6566 File Offset: 0x000E4766
			public static PerkObject EfficientSpellCaster
			{
				get
				{
					return TORPerks.Instance._efficientSpellCaster;
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x06001E00 RID: 7680 RVA: 0x000E6572 File Offset: 0x000E4772
			public static PerkObject Improvision
			{
				get
				{
					return TORPerks.Instance._improvision;
				}
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06001E01 RID: 7681 RVA: 0x000E657E File Offset: 0x000E477E
			public static PerkObject Catalyst
			{
				get
				{
					return TORPerks.Instance._catalyst;
				}
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000E658A File Offset: 0x000E478A
			public static PerkObject Dampener
			{
				get
				{
					return TORPerks.Instance._dampener;
				}
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06001E03 RID: 7683 RVA: 0x000E6596 File Offset: 0x000E4796
			public static PerkObject ArcaneLink
			{
				get
				{
					return TORPerks.Instance._arcaneLink;
				}
			}

			// Token: 0x170003F5 RID: 1013
			// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000E65A2 File Offset: 0x000E47A2
			public static PerkObject TrueTransmutation
			{
				get
				{
					return TORPerks.Instance._trueTransmutation;
				}
			}
		}

		// Token: 0x020003FC RID: 1020
		public static class GunPowder
		{
			// Token: 0x170003F6 RID: 1014
			// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000E65AE File Offset: 0x000E47AE
			public static PerkObject RunAndGun
			{
				get
				{
					return TORPerks.Instance._runAndGun;
				}
			}

			// Token: 0x170003F7 RID: 1015
			// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000E65BA File Offset: 0x000E47BA
			public static PerkObject MountedHeritage
			{
				get
				{
					return TORPerks.Instance._mountedHeritage;
				}
			}

			// Token: 0x170003F8 RID: 1016
			// (get) Token: 0x06001E07 RID: 7687 RVA: 0x000E65C6 File Offset: 0x000E47C6
			public static PerkObject FiringDrills
			{
				get
				{
					return TORPerks.Instance._firingDrills;
				}
			}

			// Token: 0x170003F9 RID: 1017
			// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000E65D2 File Offset: 0x000E47D2
			public static PerkObject AmmoWagons
			{
				get
				{
					return TORPerks.Instance._ammoWagons;
				}
			}

			// Token: 0x170003FA RID: 1018
			// (get) Token: 0x06001E09 RID: 7689 RVA: 0x000E65DE File Offset: 0x000E47DE
			public static PerkObject CloseQuarters
			{
				get
				{
					return TORPerks.Instance._closeQuarters;
				}
			}

			// Token: 0x170003FB RID: 1019
			// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000E65EA File Offset: 0x000E47EA
			public static PerkObject DeadEye
			{
				get
				{
					return TORPerks.Instance._deadEye;
				}
			}

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06001E0B RID: 7691 RVA: 0x000E65F6 File Offset: 0x000E47F6
			public static PerkObject BulletProof
			{
				get
				{
					return TORPerks.Instance._bulletProof;
				}
			}

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06001E0C RID: 7692 RVA: 0x000E6602 File Offset: 0x000E4802
			public static PerkObject BombingSuit
			{
				get
				{
					return TORPerks.Instance._bombingSuit;
				}
			}

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06001E0D RID: 7693 RVA: 0x000E660E File Offset: 0x000E480E
			public static PerkObject PackItIn
			{
				get
				{
					return TORPerks.Instance._packItIn;
				}
			}

			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000E661A File Offset: 0x000E481A
			public static PerkObject SteelTerror
			{
				get
				{
					return TORPerks.Instance._steelTerror;
				}
			}

			// Token: 0x17000400 RID: 1024
			// (get) Token: 0x06001E0F RID: 7695 RVA: 0x000E6626 File Offset: 0x000E4826
			public static PerkObject PiercingShots
			{
				get
				{
					return TORPerks.Instance._piercingShots;
				}
			}
		}

		// Token: 0x020003FD RID: 1021
		public static class Faith
		{
			// Token: 0x17000401 RID: 1025
			// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000E6632 File Offset: 0x000E4832
			public static PerkObject NovicePrayers
			{
				get
				{
					return TORPerks.Instance._novicePrayers;
				}
			}

			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x06001E11 RID: 7697 RVA: 0x000E663E File Offset: 0x000E483E
			public static PerkObject AdeptPrayers
			{
				get
				{
					return TORPerks.Instance._adeptPrayers;
				}
			}

			// Token: 0x17000403 RID: 1027
			// (get) Token: 0x06001E12 RID: 7698 RVA: 0x000E664A File Offset: 0x000E484A
			public static PerkObject GrandPrayers
			{
				get
				{
					return TORPerks.Instance._grandPrayers;
				}
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06001E13 RID: 7699 RVA: 0x000E6656 File Offset: 0x000E4856
			public static PerkObject Devotee
			{
				get
				{
					return TORPerks.Instance._devotee;
				}
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06001E14 RID: 7700 RVA: 0x000E6662 File Offset: 0x000E4862
			public static PerkObject DivineMission
			{
				get
				{
					return TORPerks.Instance._divineMission;
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06001E15 RID: 7701 RVA: 0x000E666E File Offset: 0x000E486E
			public static PerkObject Imperturbable
			{
				get
				{
					return TORPerks.Instance._imperturbable;
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06001E16 RID: 7702 RVA: 0x000E667A File Offset: 0x000E487A
			public static PerkObject Superstitious
			{
				get
				{
					return TORPerks.Instance._superstitious;
				}
			}

			// Token: 0x17000408 RID: 1032
			// (get) Token: 0x06001E17 RID: 7703 RVA: 0x000E6686 File Offset: 0x000E4886
			public static PerkObject Offering
			{
				get
				{
					return TORPerks.Instance._offering;
				}
			}

			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06001E18 RID: 7704 RVA: 0x000E6692 File Offset: 0x000E4892
			public static PerkObject Blessed
			{
				get
				{
					return TORPerks.Instance._blessed;
				}
			}

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06001E19 RID: 7705 RVA: 0x000E669E File Offset: 0x000E489E
			public static PerkObject ForeSight
			{
				get
				{
					return TORPerks.Instance._foreSight;
				}
			}

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000E66AA File Offset: 0x000E48AA
			public static PerkObject Revival
			{
				get
				{
					return TORPerks.Instance._revival;
				}
			}

			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x06001E1B RID: 7707 RVA: 0x000E66B6 File Offset: 0x000E48B6
			public static PerkObject Spirit
			{
				get
				{
					return TORPerks.Instance._spirit;
				}
			}

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000E66C2 File Offset: 0x000E48C2
			public static PerkObject Miracle
			{
				get
				{
					return TORPerks.Instance._miracle;
				}
			}
		}
	}
}
