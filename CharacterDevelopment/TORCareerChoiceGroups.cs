using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment
{
	// Token: 0x0200012A RID: 298
	public class TORCareerChoiceGroups
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0003C7EF File Offset: 0x0003A9EF
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x0003C7F6 File Offset: 0x0003A9F6
		public static TORCareerChoiceGroups Instance { get; private set; }

		// Token: 0x06000785 RID: 1925 RVA: 0x0003C7FE File Offset: 0x0003A9FE
		public TORCareerChoiceGroups()
		{
			TORCareerChoiceGroups.Instance = this;
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0003C820 File Offset: 0x0003AA20
		private void RegisterAll()
		{
			this._bookOfSigmar = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("BookOfSigmar"));
			this._sigmarProclaimer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("SigmarsProclaimer"));
			this._relentlessFanatic = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("RelentlessFanatic"));
			this._protectorOfTheWeak = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("ProtectorOfTheWeak"));
			this._holyPurge = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("HolyPurge"));
			this._archLector = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("ArchLector"));
			this._twinTailedComet = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("TwinTailedComet"));
			this._toolsOfJudgement = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("ToolsOfJudgement"));
			this._huntTheWicked = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("HuntTheWicked"));
			this._silverHammer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("SilverHammer"));
			this._endsJustifiesMeans = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("EndsJustifiesMeans"));
			this._swiftProcedure = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("SwiftProcedure"));
			this._guiltyByAssociation = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("GuiltyByAssociation"));
			this._noRestAgainstEvil = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("NoRestAgainstEvil"));
			this._liberNecris = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("LiberNecris"));
			this._deArcanisKadon = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("DeArcanisKadon"));
			this._grimoireNecris = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("GrimoireNecris"));
			this._bookOfWsoran = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("BookOfWsoran"));
			this._liberMortis = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("LiberMortis"));
			this._booksOfNagash = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("BooksOfNagash"));
			this._codexMortifica = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("CodexMortifica"));
			this._newBlood = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("NewBlood"));
			this._feral = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Feral"));
			this._arkayne = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Arkayne"));
			this._courtley = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Courtley"));
			this._lordly = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Lordly"));
			this._martialle = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Martialle"));
			this._masterOfDead = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("MasterOfDead"));
			this._peerlessWarrior = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("PeerlessWarrior"));
			this._nightRider = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("NightRider"));
			this._bladeMaster = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("BladeMaster"));
			this._doomRider = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("DoomRider"));
			this._controlledHunger = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("ControlledHunger"));
			this._avatarOfDeath = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("AvatarOfDeath"));
			this._dreadKnight = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("DreadKnight"));
			this._survivalist = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Survivalist"));
			this._duelist = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Duelist"));
			this._headhunter = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Headhunter"));
			this._veteran = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Veteran"));
			this._paymaster = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Paymaster"));
			this._mercenaryLord = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("MercenaryLord"));
			this._commander = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("Commander"));
			this._errantryWar = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("ErrantryWar"));
			this._enhancedHorseCombat = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("EnhancedHorseCombat"));
			this._questingVow = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("QuestingVow"));
			this._monsterSlayer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("MonsterSlayer"));
			this._masterHorseman = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("MasterHorseman"));
			this._grailVow = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("GrailVow"));
			this._holyCrusader = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("HolyCrusader"));
			this._feyEnchantment = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("FeyEnchantment"));
			this._inspirationOfTheLady = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("InspirationOfTheLady"));
			this._talesOfGiles = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("TalesOfGiles"));
			this._vividVisions = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("VividVisions"));
			this._justCause = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("JustCause"));
			this._secretsOfTheGrail = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("SecretsOfTheGrail"));
			this._envoyOfTheLady = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("EnvoyOfTheLady"));
			this._curseOfMousillon = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_curseOfMousillon".UnderscoreFirstCharToUpper()));
			this._swampRider = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_swampRider".UnderscoreFirstCharToUpper()));
			this._unbreakableArmy = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_unbreakableArmy".UnderscoreFirstCharToUpper()));
			this._scourgeOfBretonnia = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_scourgeOfBretonnia".UnderscoreFirstCharToUpper()));
			this._robberKnight = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_robberKnight".UnderscoreFirstCharToUpper()));
			this._lieOfLady = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_lieOfLady".UnderscoreFirstCharToUpper()));
			this._blackGrailVow = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_blackGrailVow".UnderscoreFirstCharToUpper()));
			this._discipleOfAccursed = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_discipleOfAccursed".UnderscoreFirstCharToUpper()));
			this._witchSight = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_witchSight".UnderscoreFirstCharToUpper()));
			this._darkVision = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_darkVision".UnderscoreFirstCharToUpper()));
			this._unhallowedSoul = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_unhallowedSoul".UnderscoreFirstCharToUpper()));
			this._hungerForKnowledge = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_hungerForKnowledge".UnderscoreFirstCharToUpper()));
			this._wellspringOfDhar = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wellspringOfDhar".UnderscoreFirstCharToUpper()));
			this._everlingsSecret = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_everlingsSecret".UnderscoreFirstCharToUpper()));
			this._crusherOfTheWeak = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_crusherOfTheWeak".UnderscoreFirstCharToUpper()));
			this._wildPack = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wildPack".UnderscoreFirstCharToUpper()));
			this._teachingsOfTheWinterFather = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_teachingsOfTheWinterFather".UnderscoreFirstCharToUpper()));
			this._frostsBite = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_frostsBite".UnderscoreFirstCharToUpper()));
			this._runesOfTheWhiteWolf = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_runesOfTheWhiteWolf".UnderscoreFirstCharToUpper()));
			this._furyOfWar = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_furyOfWar".UnderscoreFirstCharToUpper()));
			this._flameOfUlric = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_flameOfUlric".UnderscoreFirstCharToUpper()));
			this._studyAndPractise = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_studyAndPractise".UnderscoreFirstCharToUpper()));
			this._teclisTeachings = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_teclisTeachings".UnderscoreFirstCharToUpper()));
			this._imperialEnchantment = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_imperialEnchantment".UnderscoreFirstCharToUpper()));
			this._collegeOrders = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_collegeOrders".UnderscoreFirstCharToUpper()));
			this._magicCombatTraining = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_magicCombatTraining".UnderscoreFirstCharToUpper()));
			this._ancientScrolls = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_ancientScrolls".UnderscoreFirstCharToUpper()));
			this._arcaneKnowledge = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_arcaneKnowledge".UnderscoreFirstCharToUpper()));
			this._forestStalker = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_forestStalker".UnderscoreFirstCharToUpper()));
			this._pathfinder = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_pathfinder".UnderscoreFirstCharToUpper()));
			this._protectorOfTheWoods = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_protectorOfTheWoods".UnderscoreFirstCharToUpper()));
			this._hailOfArrows = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_hailOfArrows".UnderscoreFirstCharToUpper()));
			this._hawkeyed = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_hawkeyed".UnderscoreFirstCharToUpper()));
			this._starfireEssence = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_starfireEssence".UnderscoreFirstCharToUpper()));
			this._eyeOfTheHunter = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_eyeOfTheHunter".UnderscoreFirstCharToUpper()));
			this._pathShaping = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_pathShaping".UnderscoreFirstCharToUpper()));
			this._treeSinging = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_treeSinging".UnderscoreFirstCharToUpper()));
			this._vitalSurge = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_vitalSurge".UnderscoreFirstCharToUpper()));
			this._heartOfTheTree = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_heartOfTheTree".UnderscoreFirstCharToUpper()));
			this._arielsBlessing = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_arielsBlessing".UnderscoreFirstCharToUpper()));
			this._magicOfAthelLoren = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_magicOfAthelLoren".UnderscoreFirstCharToUpper()));
			this._furyOfTheForest = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_furyOfTheForest".UnderscoreFirstCharToUpper()));
			this._caelithsWisdom = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_caelithsWisdom".UnderscoreFirstCharToUpper()));
			this._legendsOfMalok = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_legendsOfMalok".UnderscoreFirstCharToUpper()));
			this._soulBinding = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_soulBinding".UnderscoreFirstCharToUpper()));
			this._unrestrictedMagic = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_unrestrictedMagic".UnderscoreFirstCharToUpper()));
			this._forbiddenScrollsOfSaphery = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_forbiddenScrollsOfSaphery".UnderscoreFirstCharToUpper()));
			this._byAllMeans = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_byAllMeans".UnderscoreFirstCharToUpper()));
			this._secretOfFellfang = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_secretOfFellfang".UnderscoreFirstCharToUpper()));
			this._secularOrders = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_secularOrders".UnderscoreFirstCharToUpper()));
			this._pathOfConquest = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_pathOfConquest".UnderscoreFirstCharToUpper()));
			this._squires = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_squires".UnderscoreFirstCharToUpper()));
			this._templarOrders = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_templarOrders".UnderscoreFirstCharToUpper()));
			this._pathOfVigilance = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_pathOfVigilance".UnderscoreFirstCharToUpper()));
			this._wrathAgainstChaos = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wrathAgainstChaos".UnderscoreFirstCharToUpper()));
			this._pathOfGlory = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_pathOfGlory".UnderscoreFirstCharToUpper()));
			this._nestCleansing = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_nestCleansing".UnderscoreFirstCharToUpper()));
			this._tunnelWatch = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_tunnelWatch".UnderscoreFirstCharToUpper()));
			this._ironPrice = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_ironPrice".UnderscoreFirstCharToUpper()));
			this._shieldWall = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_shieldWall".UnderscoreFirstCharToUpper()));
			this._ironDrakes = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_ironDrakes".UnderscoreFirstCharToUpper()));
			this._gromrilArmor = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_gromrilArmor".UnderscoreFirstCharToUpper()));
			this._runeWeapons = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_runeWeapons".UnderscoreFirstCharToUpper()));
			this._axeOfGrimnir = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_axeOfGrimnir".UnderscoreFirstCharToUpper()));
			this._shameOfTheAncestors = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_shameOfTheAncestors".UnderscoreFirstCharToUpper()));
			this._deadlyDetermination = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_deadlyDetermination".UnderscoreFirstCharToUpper()));
			this._urkSlayer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_urkSlayer".UnderscoreFirstCharToUpper()));
			this._giantSlayer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_giantSlayer".UnderscoreFirstCharToUpper()));
			this._baneOfChaos = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_baneOfChaos".UnderscoreFirstCharToUpper()));
			this._lastJourney = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_lastJourney".UnderscoreFirstCharToUpper()));
			this._wardenOfCavaroc = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfCavaroc".UnderscoreFirstCharToUpper()));
			this._wardenOfCythral = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfCythral".UnderscoreFirstCharToUpper()));
			this._wardenOfTorgovann = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfTorgovann".UnderscoreFirstCharToUpper()));
			this._wardenOfAtylwyth = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfAtylwyth".UnderscoreFirstCharToUpper()));
			this._wardenOfWydrioth = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfWydrioth".UnderscoreFirstCharToUpper()));
			this._wardenOfTalsyn = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfTalsyn".UnderscoreFirstCharToUpper()));
			this._wardenOfArgwylon = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_wardenOfArgwylon".UnderscoreFirstCharToUpper()));
			this._forgefireBurning = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_forgefireBurning".UnderscoreFirstCharToUpper()));
			this._teachingsOfThungni = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_teachingsOfThungni".UnderscoreFirstCharToUpper()));
			this._chiselAndHammer = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_chiselAndHammer".UnderscoreFirstCharToUpper()));
			this._forHearthAndHome = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_forHearthAndHome".UnderscoreFirstCharToUpper()));
			this._stoneAndSteel = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_stoneAndSteel".UnderscoreFirstCharToUpper()));
			this._legacyOfGrungni = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_legacyOfGrungni".UnderscoreFirstCharToUpper()));
			this._anvilOfDoom = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_anvilOfDoom".UnderscoreFirstCharToUpper()));
			this._tufferDanNails = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_tufferDanNails".UnderscoreFirstCharToUpper()));
			this._youAnWotArmour = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_youAnWotArmour".UnderscoreFirstCharToUpper()));
			this._goodwivBlockas = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_goodwivBlockas".UnderscoreFirstCharToUpper()));
			this._meanestanDaBaddest = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_meanestanDaBaddest".UnderscoreFirstCharToUpper()));
			this._getToDaChoppas = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_getToDaChoppas".UnderscoreFirstCharToUpper()));
			this._leafNuffinBehin = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_leafNuffinBehin".UnderscoreFirstCharToUpper()));
			this._bestofDaBest = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_bestofDaBest".UnderscoreFirstCharToUpper()));
			this._bonesAnFirepitz = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_bonesAnFirepitz".UnderscoreFirstCharToUpper()));
			this._visionsUvDaOrcayne = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_visionsUvDaOrcayne".UnderscoreFirstCharToUpper()));
			this._giftzFromDaGreatGreen = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_giftzFromDaGreatGreen".UnderscoreFirstCharToUpper()));
			this._brutalCunnin = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_brutalCunnin".UnderscoreFirstCharToUpper()));
			this._cunninBrutality = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_cunninBrutality".UnderscoreFirstCharToUpper()));
			this._gorkAnMorkAreWatchin = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_gorkAnMorkAreWatchin".UnderscoreFirstCharToUpper()));
			this._powerUvDaWaaagh = Game.Current.ObjectManager.RegisterPresumedObject<CareerChoiceGroupObject>(new CareerChoiceGroupObject("_powerUvDaWaaagh".UnderscoreFirstCharToUpper()));
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0003DCC0 File Offset: 0x0003BEC0
		private void InitializeAll()
		{
			this._bookOfSigmar.Initialize("Book of Sigmar", TORCareers.WarriorPriest, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WarriorPriest", string.Empty, false);
				return true;
			}, null);
			this._sigmarProclaimer.Initialize("Sigmar's Proclaimer", TORCareers.WarriorPriest, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WarriorPriest", string.Empty, false);
				return true;
			}, null);
			this._relentlessFanatic.Initialize("Relentless Fanatic", TORCareers.WarriorPriest, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriest", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._protectorOfTheWeak.Initialize("Protector of the Weak", TORCareers.WarriorPriest, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriest", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._holyPurge.Initialize("Holy Purge", TORCareers.WarriorPriest, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriest", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._archLector.Initialize("Arch Lector", TORCareers.WarriorPriest, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WarriorPriest", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._twinTailedComet.Initialize("Twin Tailed Comet", TORCareers.WarriorPriest, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WarriorPriest", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._toolsOfJudgement.Initialize("Tools of Judgement", TORCareers.WitchHunter, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WitchHunter", string.Empty, false);
				return true;
			}, null);
			this._huntTheWicked.Initialize("Hunt the Wicked", TORCareers.WitchHunter, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WitchHunter", string.Empty, false);
				return true;
			}, null);
			this._silverHammer.Initialize("The Silver Hammer", TORCareers.WitchHunter, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WitchHunter", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._noRestAgainstEvil.Initialize("No Rest Against Evil", TORCareers.WitchHunter, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WitchHunter", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._endsJustifiesMeans.Initialize("Ends Justify Means", TORCareers.WitchHunter, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WitchHunter", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._swiftProcedure.Initialize("Swift Procedure", TORCareers.WitchHunter, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WitchHunter", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._guiltyByAssociation.Initialize("Guilty by Association", TORCareers.WitchHunter, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WitchHunter", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._liberNecris.Initialize("Liber Necris", TORCareers.Necromancer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necromancer", string.Empty, false);
				return true;
			}, null);
			this._deArcanisKadon.Initialize("De Arcanis Kadon", TORCareers.Necromancer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necromancer", string.Empty, false);
				return true;
			}, null);
			this._codexMortifica.Initialize("Codex Mortifica", TORCareers.Necromancer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necromancer", string.Empty, false);
				return true;
			}, null);
			this._liberMortis.Initialize("Liber Mortis", TORCareers.Necromancer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necromancer", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._bookOfWsoran.Initialize("Book of W'soran", TORCareers.Necromancer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necromancer", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._grimoireNecris.Initialize("Grimore Necris", TORCareers.Necromancer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necromancer", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._booksOfNagash.Initialize("Books of Nagash", TORCareers.Necromancer, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Necromancer", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._newBlood.Initialize("New Blood", TORCareers.MinorVampire, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "MinorVampire", string.Empty, false);
				return true;
			}, null);
			this._feral.Initialize("The Feral", TORCareers.MinorVampire, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "MinorVampire", string.Empty, false);
				return true;
			}, null);
			this._arkayne.Initialize("The Arkayne", TORCareers.MinorVampire, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "MinorVampire", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_2", "MinorVampire", "Unlocks Dark Magic", false);
				return hero.Clan.Tier >= 2;
			});
			this._courtley.Initialize("The Courtley", TORCareers.MinorVampire, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "MinorVampire", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._lordly.Initialize("The Lordly", TORCareers.MinorVampire, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "MinorVampire", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._martialle.Initialize("The Martialle", TORCareers.MinorVampire, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "MinorVampire", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._masterOfDead.Initialize("Master of the Dead", TORCareers.MinorVampire, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "MinorVampire", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._peerlessWarrior.Initialize("Peerless Warrior", TORCareers.BloodKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "BloodKnight", string.Empty, false);
				return true;
			}, null);
			this._nightRider.Initialize("Night Rider", TORCareers.BloodKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "BloodKnight", string.Empty, false);
				return true;
			}, null);
			this._bladeMaster.Initialize("Blade Master", TORCareers.BloodKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BloodKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._doomRider.Initialize("Doom Rider", TORCareers.BloodKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BloodKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._controlledHunger.Initialize("Controlled Hunger", TORCareers.BloodKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BloodKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._avatarOfDeath.Initialize("Avatar of Death", TORCareers.BloodKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "BloodKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._dreadKnight.Initialize("Dread Knight", TORCareers.BloodKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "BloodKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._survivalist.Initialize("The Survivalist", TORCareers.Mercenary, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Mercenary", string.Empty, false);
				return true;
			}, null);
			this._duelist.Initialize("The Duelist", TORCareers.Mercenary, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Mercenary", string.Empty, false);
				return true;
			}, null);
			this._headhunter.Initialize("The Headhunter", TORCareers.Mercenary, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Mercenary", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._veteran.Initialize("The Knightly", TORCareers.Mercenary, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Mercenary", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._paymaster.Initialize("The Paymaster", TORCareers.Mercenary, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Mercenary", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._mercenaryLord.Initialize("The Mercenary Lord", TORCareers.Mercenary, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Mercenary", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._commander.Initialize("The Commander", TORCareers.Mercenary, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Mercenary", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._errantryWar.Initialize("Errantry War", TORCareers.GrailKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GrailKnight", string.Empty, false);
				return true;
			}, null);
			this._enhancedHorseCombat.Initialize("Enhanced Horse Combat", TORCareers.GrailKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GrailKnight", string.Empty, false);
				return true;
			}, null);
			this._questingVow.Initialize("Questing Vow", TORCareers.GrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._monsterSlayer.Initialize("Monster Slayer", TORCareers.GrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._masterHorseman.Initialize("Master Horseman", TORCareers.GrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._grailVow.Initialize("Grail Vow", TORCareers.GrailKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "GrailKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._holyCrusader.Initialize("Holy Crusader", TORCareers.GrailKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "GrailKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._curseOfMousillon.Initialize("Curse of Mousillon", TORCareers.BlackGrailKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "BlackGrailKnight", string.Empty, false);
				return true;
			}, null);
			this._swampRider.Initialize("Swamp Rider", TORCareers.BlackGrailKnight, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "BlackGrailKnight", string.Empty, false);
				return true;
			}, null);
			this._unbreakableArmy.Initialize("Unbreakable Army", TORCareers.BlackGrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BlackGrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._scourgeOfBretonnia.Initialize("Scourge of Bretonnia", TORCareers.BlackGrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BlackGrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._robberKnight.Initialize("Robber Knight", TORCareers.BlackGrailKnight, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "BlackGrailKnight", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._lieOfLady.Initialize("The Lady's Lie", TORCareers.BlackGrailKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "BlackGrailKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._blackGrailVow.Initialize("The Vow of the Black Grail", TORCareers.BlackGrailKnight, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "BlackGrailKnight", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._inspirationOfTheLady.Initialize("Inspiration of the Lady", TORCareers.GrailDamsel, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GrailDamsel", string.Empty, false);
				return true;
			}, null);
			this._talesOfGiles.Initialize("Tales of Gilles", TORCareers.GrailDamsel, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GrailDamsel", string.Empty, false);
				return true;
			}, null);
			this._feyEnchantment.Initialize("Fey Enchantment", TORCareers.GrailDamsel, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GrailDamsel", string.Empty, false);
				return true;
			}, null);
			this._vividVisions.Initialize("Vivid Visions", TORCareers.GrailDamsel, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GrailDamsel", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._justCause.Initialize("A Just Cause", TORCareers.GrailDamsel, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GrailDamsel", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_2", "GrailDamsel", "Unlocks 2nd Lore", false);
				return hero.Clan.Tier >= 2;
			});
			this._secretsOfTheGrail.Initialize("Secrets of the Grail", TORCareers.GrailDamsel, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "GrailDamsel", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_3", "GrailDamsel", "Unlocks Lore of Heavens", false);
				return hero.Clan.Tier >= 4;
			});
			this._envoyOfTheLady.Initialize("Envoy of the Lady", TORCareers.GrailDamsel, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "GrailDamsel", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._discipleOfAccursed.Initialize("Disciple of the Accursed", TORCareers.Necrarch, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necrarch", string.Empty, false);
				return true;
			}, null);
			this._witchSight.Initialize("Witch Sight", TORCareers.Necrarch, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necrarch", string.Empty, false);
				return true;
			}, null);
			this._darkVision.Initialize("Dark Visions", TORCareers.Necrarch, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Necrarch", string.Empty, false);
				return true;
			}, null);
			this._unhallowedSoul.Initialize("Unhallowed Soul", TORCareers.Necrarch, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necrarch", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._hungerForKnowledge.Initialize("Hunger for Knowledge", TORCareers.Necrarch, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necrarch", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._wellspringOfDhar.Initialize("Wellspring of Dhar", TORCareers.Necrarch, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Necrarch", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._everlingsSecret.Initialize("The Everlings Secret", TORCareers.Necrarch, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Necrarch", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._crusherOfTheWeak.Initialize("Crusher of the Weak", TORCareers.WarriorPriestUlric, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WarriorPriestUlric", string.Empty, false);
				return true;
			}, null);
			this._wildPack.Initialize("Wild Pack", TORCareers.WarriorPriestUlric, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "WarriorPriestUlric", string.Empty, false);
				return true;
			}, null);
			this._teachingsOfTheWinterFather.Initialize("Teachings of the Winterfather", TORCareers.WarriorPriestUlric, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriestUlric", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._frostsBite.Initialize("Frost's Bite", TORCareers.WarriorPriestUlric, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriestUlric", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._runesOfTheWhiteWolf.Initialize("Runes of the White Wolf", TORCareers.WarriorPriestUlric, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "WarriorPriestUlric", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._furyOfWar.Initialize("Fury of War", TORCareers.WarriorPriestUlric, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WarriorPriestUlric", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._flameOfUlric.Initialize("Flame of Ulric", TORCareers.WarriorPriestUlric, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "WarriorPriestUlric", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._studyAndPractise.Initialize("Study and Practise", TORCareers.ImperialMagister, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "ImperialMagister", string.Empty, false);
				return true;
			}, null);
			this._teclisTeachings.Initialize("Teclis' Teachings", TORCareers.ImperialMagister, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "ImperialMagister", string.Empty, false);
				return true;
			}, null);
			this._imperialEnchantment.Initialize("Imperial Enchantment", TORCareers.ImperialMagister, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "ImperialMagister", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_2", "ImperialMagister", "Unlocks Greater Powerstones", false);
				return hero.Clan.Tier >= 2;
			});
			this._collegeOrders.Initialize("College Orders", TORCareers.ImperialMagister, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "ImperialMagister", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._magicCombatTraining.Initialize("Magic Combat Training", TORCareers.ImperialMagister, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "ImperialMagister", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._ancientScrolls.Initialize("Ancient Scrolls", TORCareers.ImperialMagister, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "ImperialMagister", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_3", "ImperialMagister", "Unlocks Mighty Powerstones", false);
				return hero.Clan.Tier >= 2;
			});
			this._arcaneKnowledge.Initialize("Arcane Knowledge", TORCareers.ImperialMagister, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "ImperialMagister", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._protectorOfTheWoods.Initialize("Protector of the Woods", TORCareers.Waywatcher, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Waywatcher", string.Empty, false);
				return true;
			}, null);
			this._pathfinder.Initialize("Pathfinder", TORCareers.Waywatcher, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Waywatcher", string.Empty, false);
				return true;
			}, null);
			this._forestStalker.Initialize("Forest Stalker", TORCareers.Waywatcher, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Waywatcher", string.Empty, false);
				return true;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_1", "Waywatcher", "Swiftshiver shards upgrade for troops", false);
				return true;
			});
			this._hailOfArrows.Initialize("Hail of Arrows", TORCareers.Waywatcher, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Waywatcher", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_2", "Waywatcher", "Hagbane Tipps upgrade for troops", false);
				return hero.Clan.Tier >= 2;
			});
			this._hawkeyed.Initialize("Hawkeyed", TORCareers.Waywatcher, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Waywatcher", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._starfireEssence.Initialize("Starfire Essence", TORCareers.Waywatcher, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Waywatcher", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._eyeOfTheHunter.Initialize("Eye of the Hunter", TORCareers.Waywatcher, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Waywatcher", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, delegate(Hero hero, out string unlockText)
			{
				unlockText = TORTextHelper.GetText("tor_careerunlock_reward_3", "Waywatcher", "Unlocks Starfire shafts", false);
				return hero.Clan.Tier >= 4;
			});
			this._pathShaping.Initialize("Path Shaping", TORCareers.Spellsinger, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Spellsinger", string.Empty, false);
				return true;
			}, null);
			this._treeSinging.Initialize("Tree singing", TORCareers.Spellsinger, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Spellsinger", string.Empty, false);
				return true;
			}, null);
			this._vitalSurge.Initialize("Vital Surge", TORCareers.Spellsinger, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Spellsinger", string.Empty, false);
				return true;
			}, null);
			this._heartOfTheTree.Initialize("Heart of the Tree", TORCareers.Spellsinger, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Spellsinger", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._arielsBlessing.Initialize("Ariel's Blessing", TORCareers.Spellsinger, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Spellsinger", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._magicOfAthelLoren.Initialize("Fey Magic", TORCareers.Spellsinger, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Spellsinger", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._furyOfTheForest.Initialize("Fury of the Forest", TORCareers.Spellsinger, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Spellsinger", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._caelithsWisdom.Initialize("Caelith's Wisdom", TORCareers.GreyLord, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GreyLord", string.Empty, false);
				return true;
			}, null);
			this._soulBinding.Initialize("Soul Binding", TORCareers.GreyLord, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GreyLord", string.Empty, false);
				return true;
			}, null);
			this._legendsOfMalok.Initialize("Legends of Malok", TORCareers.GreyLord, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "GreyLord", string.Empty, false);
				return true;
			}, null);
			this._unrestrictedMagic.Initialize("Unrestricted Magic", TORCareers.GreyLord, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GreyLord", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._forbiddenScrollsOfSaphery.Initialize("Forbidden Scrolls of Saphery", TORCareers.GreyLord, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GreyLord", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._byAllMeans.Initialize("By All Means", TORCareers.GreyLord, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "GreyLord", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._secretOfFellfang.Initialize("Secret of the Fellfang", TORCareers.GreyLord, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "GreyLord", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._secularOrders.Initialize("Secular Orders", TORCareers.KnightOldWorld, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "KnightOldWorld", string.Empty, false);
				return true;
			}, null);
			this._pathOfConquest.Initialize("Path of Conquest", TORCareers.KnightOldWorld, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "KnightOldWorld", string.Empty, false);
				return true;
			}, null);
			this._squires.Initialize("Squires", TORCareers.KnightOldWorld, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "KnightOldWorld", string.Empty, false);
				return true;
			}, null);
			this._templarOrders.Initialize("Templar Orders", TORCareers.KnightOldWorld, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "KnightOldWorld", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._pathOfVigilance.Initialize("Path of Vigilance", TORCareers.KnightOldWorld, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "KnightOldWorld", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._wrathAgainstChaos.Initialize("Wrath against Chaos", TORCareers.KnightOldWorld, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "KnightOldWorld", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._pathOfGlory.Initialize("Path of Glory", TORCareers.KnightOldWorld, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "KnightOldWorld", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._nestCleansing.Initialize("Nest Cleansing", TORCareers.Ironbreaker, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Ironbreaker", string.Empty, false);
				return true;
			}, null);
			this._tunnelWatch.Initialize("Tunnel Watch", TORCareers.Ironbreaker, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Ironbreaker", string.Empty, false);
				return true;
			}, null);
			this._ironPrice.Initialize("Iron Price", TORCareers.Ironbreaker, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Ironbreaker", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._shieldWall.Initialize("Shield Wall", TORCareers.Ironbreaker, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Ironbreaker", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._ironDrakes.Initialize("Iron Drakes", TORCareers.Ironbreaker, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Ironbreaker", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._gromrilArmor.Initialize("Gromril Armor", TORCareers.Ironbreaker, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Ironbreaker", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._runeWeapons.Initialize("Rune Weapons", TORCareers.Ironbreaker, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Ironbreaker", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._axeOfGrimnir.Initialize("Axe of Grimnir", TORCareers.Slayer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Slayer", string.Empty, false);
				return true;
			}, null);
			this._shameOfTheAncestors.Initialize("Shame of the Ancestors", TORCareers.Slayer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Slayer", string.Empty, false);
				return true;
			}, null);
			this._deadlyDetermination.Initialize("Deadly Determination", TORCareers.Slayer, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Slayer", string.Empty, false);
				return true;
			}, null);
			this._urkSlayer.Initialize("Urk Slayer", TORCareers.Slayer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Slayer", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._giantSlayer.Initialize("Giant Slayer", TORCareers.Slayer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Slayer", "Required clan renown: 2", false);
				return true;
			}, null);
			this._baneOfChaos.Initialize("Bane of Chaos", TORCareers.Slayer, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Slayer", "Required clan renown: 2", false);
				return true;
			}, null);
			this._lastJourney.Initialize("The Last Journey", TORCareers.Slayer, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Slayer", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._wardenOfCavaroc.Initialize("Warden of Cavaroc", TORCareers.Warden, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Warden", string.Empty, false);
				return true;
			}, null);
			this._wardenOfCythral.Initialize("Warden of Cythral and Anmyr", TORCareers.Warden, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Warden", string.Empty, false);
				return true;
			}, null);
			this._wardenOfWydrioth.Initialize("Warden of Wydrioth", TORCareers.Warden, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Warden", string.Empty, false);
				return true;
			}, null);
			this._wardenOfAtylwyth.Initialize("Warden of Atylwyth", TORCareers.Warden, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Warden", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._wardenOfTorgovann.Initialize("Warden of Torgovann", TORCareers.Warden, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Warden", "Required clan renown: 2", false);
				return hero.Clan.Tier >= 2;
			}, null);
			this._wardenOfTalsyn.Initialize("Warden of Talsyn", TORCareers.Warden, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Warden", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._wardenOfArgwylon.Initialize("Warden of Argwylon", TORCareers.Warden, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Warden", "Required clan renown: 4", false);
				return hero.Clan.Tier >= 4;
			}, null);
			this._forgefireBurning.Initialize("Forgefire Burning", TORCareers.Runelord, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "Runelord", string.Empty, false);
				return true;
			}, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_reward_1", "Runelord", "Unlocks Runecraft for Equipment", false);
				return true;
			});
			this._teachingsOfThungni.Initialize("Teachings of Thungni", TORCareers.Runelord, 2, delegate(Hero hero, out string text)
			{
				bool flag = hero.HasAttribute("PlayerRunesmith");
				text = "";
				bool flag2 = !flag;
				if (flag2)
				{
					text = "\n " + TORTextHelper.GetText("tor_careerunlock_level_2", "Runelord", "Required: Runecraft unlocked", false);
				}
				return flag;
			}, delegate(Hero hero, out string text)
			{
				text = string.Empty;
				return true;
			});
			this._chiselAndHammer.Initialize("Chisel and Hammer", TORCareers.Runelord, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Runelord", "Ask the Runesmiths Guild to unlock", false);
				return hero.HasAttribute("PlayerRunesmith");
			}, null);
			this._forHearthAndHome.Initialize("For Hearth and Home", TORCareers.Runelord, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "Runelord", "Ask the Runesmiths Guild to unlock", false);
				return hero.HasAttribute("PlayerRunesmith");
			}, null);
			this._stoneAndSteel.Initialize("Stone and Steel", TORCareers.Runelord, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Runelord", "Ask the Runesmiths Guild to unlock", false);
				return hero.HasAttribute("PlayerRunesmith") && hero.HasAttribute("PlayerRunelord");
			}, null);
			this._legacyOfGrungni.Initialize("Legacy of Grungni", TORCareers.Runelord, 3, delegate(Hero hero, out string text)
			{
				bool flag3 = hero.HasAttribute("PlayerRunesmith") && hero.HasAttribute("PlayerRunelord");
				text = "";
				bool flag4 = !flag3;
				if (flag4)
				{
					text = TORTextHelper.GetText("tor_careerunlock_level_3", "Runelord", "Ask the Runesmiths Guild to unlock", false);
				}
				return flag3;
			}, null);
			this._anvilOfDoom.Initialize("Anvil of Doom", TORCareers.Runelord, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "Runelord", "Ask the Runesmiths Guild to unlock", false);
				return hero.HasAttribute("PlayerRunesmith") && hero.HasAttribute("PlayerRunelord");
			}, null);
			this._tufferDanNails.Initialize("Tuffer Dan Nails", TORCareers.OrcBoss, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "OrcBoss", string.Empty, false);
				return true;
			}, null);
			this._youAnWotArmour.Initialize("You an' Wot Armour?", TORCareers.OrcBoss, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "OrcBoss", string.Empty, false);
				return true;
			}, null);
			this._goodwivBlockas.Initialize("Good wiv Blockas", TORCareers.OrcBoss, 2, delegate(Hero hero, out string text)
			{
				bool flag5 = hero.HasAttribute("PlayerOrcBoss");
				text = "";
				bool flag6 = !flag5;
				if (flag6)
				{
					text = "\n " + TORTextHelper.GetText("tor_careerunlock_level_2", "OrcBoss", "Required: Orc Boss unlocked", false);
				}
				return flag5;
			}, null);
			this._meanestanDaBaddest.Initialize("Meanest an' da Baddest", TORCareers.OrcBoss, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "OrcBoss", "Required: Orc Boss unlocked", false);
				return hero.HasAttribute("PlayerOrcBoss");
			}, null);
			this._getToDaChoppas.Initialize("Get To Da Choppas", TORCareers.OrcBoss, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "OrcBoss", "Required: Orc Boss unlocked", false);
				return hero.HasAttribute("PlayerOrcBoss");
			}, null);
			this._leafNuffinBehin.Initialize("Leave nuffin' behind", TORCareers.OrcBoss, 3, delegate(Hero hero, out string text)
			{
				bool flag7 = hero.HasAttribute("PlayerOrcBoss") && hero.HasAttribute("PlayerOrcBigBoss");
				text = "";
				bool flag8 = !flag7;
				if (flag8)
				{
					text = TORTextHelper.GetText("tor_careerunlock_level_3", "OrcBoss", "Required: Orc Big Boss unlocked", false);
				}
				return flag7;
			}, null);
			this._bestofDaBest.Initialize("Best of da Best!", TORCareers.OrcBoss, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "OrcBoss", "Required: Orc Big Boss unlocked", false);
				return hero.HasAttribute("PlayerOrcBoss") && hero.HasAttribute("PlayerOrcBigBoss");
			}, null);
			this._bonesAnFirepitz.Initialize("Bones an' Firepitz", TORCareers.OrcShaman, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "OrcShaman", string.Empty, false);
				return true;
			}, null);
			this._visionsUvDaOrcayne.Initialize("Visions uv da Orc-ayne", TORCareers.OrcShaman, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "OrcShaman", string.Empty, false);
				return true;
			}, null);
			this._giftzFromDaGreatGreen.Initialize("Giftz from Da Great Green", TORCareers.OrcShaman, 1, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_1", "OrcShaman", string.Empty, false);
				return true;
			}, null);
			this._brutalCunnin.Initialize("Brutal Cunnin'", TORCareers.OrcShaman, 2, delegate(Hero hero, out string text)
			{
				bool flag9 = hero.HasAttribute("PlayerOrcShamanTier2");
				text = "";
				bool flag10 = !flag9;
				if (flag10)
				{
					text = "\n " + TORTextHelper.GetText("tor_careerunlock_level_2", "OrcShaman", "Required: Orc Shaman Tier 2 unlocked", false);
				}
				return flag9;
			}, null);
			this._cunninBrutality.Initialize("Cunnin' Brutality", TORCareers.OrcShaman, 2, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_2", "OrcShaman", "Required: Orc Shaman Tier 2 unlocked", false);
				return hero.HasAttribute("PlayerOrcShamanTier2");
			}, null);
			this._gorkAnMorkAreWatchin.Initialize("Gork an' Mork are watchin'", TORCareers.OrcShaman, 3, delegate(Hero hero, out string text)
			{
				bool flag11 = hero.HasAttribute("PlayerOrcShamanTier2") && hero.HasAttribute("PlayerOrcShamanTier3");
				text = "";
				bool flag12 = !flag11;
				if (flag12)
				{
					text = TORTextHelper.GetText("tor_careerunlock_level_3", "OrcShaman", "Required: Orc Shaman Tier 3 unlocked", false);
				}
				return flag11;
			}, null);
			this._powerUvDaWaaagh.Initialize("Power uv da Waaagh!", TORCareers.OrcShaman, 3, delegate(Hero hero, out string text)
			{
				text = TORTextHelper.GetText("tor_careerunlock_level_3", "OrcShaman", "Required: Orc Shaman Tier 3 unlocked", false);
				return hero.HasAttribute("PlayerOrcShamanTier2") && hero.HasAttribute("PlayerOrcShamanTier3");
			}, null);
		}

		// Token: 0x04000314 RID: 788
		private CareerChoiceGroupObject _bookOfSigmar;

		// Token: 0x04000315 RID: 789
		private CareerChoiceGroupObject _sigmarProclaimer;

		// Token: 0x04000316 RID: 790
		private CareerChoiceGroupObject _relentlessFanatic;

		// Token: 0x04000317 RID: 791
		private CareerChoiceGroupObject _protectorOfTheWeak;

		// Token: 0x04000318 RID: 792
		private CareerChoiceGroupObject _holyPurge;

		// Token: 0x04000319 RID: 793
		private CareerChoiceGroupObject _archLector;

		// Token: 0x0400031A RID: 794
		private CareerChoiceGroupObject _twinTailedComet;

		// Token: 0x0400031B RID: 795
		private CareerChoiceGroupObject _toolsOfJudgement;

		// Token: 0x0400031C RID: 796
		private CareerChoiceGroupObject _huntTheWicked;

		// Token: 0x0400031D RID: 797
		private CareerChoiceGroupObject _silverHammer;

		// Token: 0x0400031E RID: 798
		private CareerChoiceGroupObject _endsJustifiesMeans;

		// Token: 0x0400031F RID: 799
		private CareerChoiceGroupObject _swiftProcedure;

		// Token: 0x04000320 RID: 800
		private CareerChoiceGroupObject _guiltyByAssociation;

		// Token: 0x04000321 RID: 801
		private CareerChoiceGroupObject _noRestAgainstEvil;

		// Token: 0x04000322 RID: 802
		private CareerChoiceGroupObject _liberNecris;

		// Token: 0x04000323 RID: 803
		private CareerChoiceGroupObject _bookOfWsoran;

		// Token: 0x04000324 RID: 804
		private CareerChoiceGroupObject _deArcanisKadon;

		// Token: 0x04000325 RID: 805
		private CareerChoiceGroupObject _grimoireNecris;

		// Token: 0x04000326 RID: 806
		private CareerChoiceGroupObject _liberMortis;

		// Token: 0x04000327 RID: 807
		private CareerChoiceGroupObject _codexMortifica;

		// Token: 0x04000328 RID: 808
		private CareerChoiceGroupObject _booksOfNagash;

		// Token: 0x04000329 RID: 809
		private CareerChoiceGroupObject _newBlood;

		// Token: 0x0400032A RID: 810
		private CareerChoiceGroupObject _arkayne;

		// Token: 0x0400032B RID: 811
		private CareerChoiceGroupObject _courtley;

		// Token: 0x0400032C RID: 812
		private CareerChoiceGroupObject _lordly;

		// Token: 0x0400032D RID: 813
		private CareerChoiceGroupObject _martialle;

		// Token: 0x0400032E RID: 814
		private CareerChoiceGroupObject _masterOfDead;

		// Token: 0x0400032F RID: 815
		private CareerChoiceGroupObject _feral;

		// Token: 0x04000330 RID: 816
		private CareerChoiceGroupObject _peerlessWarrior;

		// Token: 0x04000331 RID: 817
		private CareerChoiceGroupObject _nightRider;

		// Token: 0x04000332 RID: 818
		private CareerChoiceGroupObject _bladeMaster;

		// Token: 0x04000333 RID: 819
		private CareerChoiceGroupObject _doomRider;

		// Token: 0x04000334 RID: 820
		private CareerChoiceGroupObject _controlledHunger;

		// Token: 0x04000335 RID: 821
		private CareerChoiceGroupObject _avatarOfDeath;

		// Token: 0x04000336 RID: 822
		private CareerChoiceGroupObject _dreadKnight;

		// Token: 0x04000337 RID: 823
		private CareerChoiceGroupObject _survivalist;

		// Token: 0x04000338 RID: 824
		private CareerChoiceGroupObject _duelist;

		// Token: 0x04000339 RID: 825
		private CareerChoiceGroupObject _headhunter;

		// Token: 0x0400033A RID: 826
		private CareerChoiceGroupObject _veteran;

		// Token: 0x0400033B RID: 827
		private CareerChoiceGroupObject _paymaster;

		// Token: 0x0400033C RID: 828
		private CareerChoiceGroupObject _mercenaryLord;

		// Token: 0x0400033D RID: 829
		private CareerChoiceGroupObject _commander;

		// Token: 0x0400033E RID: 830
		private CareerChoiceGroupObject _errantryWar;

		// Token: 0x0400033F RID: 831
		private CareerChoiceGroupObject _enhancedHorseCombat;

		// Token: 0x04000340 RID: 832
		private CareerChoiceGroupObject _questingVow;

		// Token: 0x04000341 RID: 833
		private CareerChoiceGroupObject _monsterSlayer;

		// Token: 0x04000342 RID: 834
		private CareerChoiceGroupObject _masterHorseman;

		// Token: 0x04000343 RID: 835
		private CareerChoiceGroupObject _grailVow;

		// Token: 0x04000344 RID: 836
		private CareerChoiceGroupObject _holyCrusader;

		// Token: 0x04000345 RID: 837
		private CareerChoiceGroupObject _feyEnchantment;

		// Token: 0x04000346 RID: 838
		private CareerChoiceGroupObject _inspirationOfTheLady;

		// Token: 0x04000347 RID: 839
		private CareerChoiceGroupObject _talesOfGiles;

		// Token: 0x04000348 RID: 840
		private CareerChoiceGroupObject _vividVisions;

		// Token: 0x04000349 RID: 841
		private CareerChoiceGroupObject _justCause;

		// Token: 0x0400034A RID: 842
		private CareerChoiceGroupObject _secretsOfTheGrail;

		// Token: 0x0400034B RID: 843
		private CareerChoiceGroupObject _envoyOfTheLady;

		// Token: 0x0400034C RID: 844
		private CareerChoiceGroupObject _curseOfMousillon;

		// Token: 0x0400034D RID: 845
		private CareerChoiceGroupObject _swampRider;

		// Token: 0x0400034E RID: 846
		private CareerChoiceGroupObject _unbreakableArmy;

		// Token: 0x0400034F RID: 847
		private CareerChoiceGroupObject _scourgeOfBretonnia;

		// Token: 0x04000350 RID: 848
		private CareerChoiceGroupObject _robberKnight;

		// Token: 0x04000351 RID: 849
		private CareerChoiceGroupObject _lieOfLady;

		// Token: 0x04000352 RID: 850
		private CareerChoiceGroupObject _blackGrailVow;

		// Token: 0x04000353 RID: 851
		private CareerChoiceGroupObject _discipleOfAccursed;

		// Token: 0x04000354 RID: 852
		private CareerChoiceGroupObject _witchSight;

		// Token: 0x04000355 RID: 853
		private CareerChoiceGroupObject _darkVision;

		// Token: 0x04000356 RID: 854
		private CareerChoiceGroupObject _unhallowedSoul;

		// Token: 0x04000357 RID: 855
		private CareerChoiceGroupObject _hungerForKnowledge;

		// Token: 0x04000358 RID: 856
		private CareerChoiceGroupObject _wellspringOfDhar;

		// Token: 0x04000359 RID: 857
		private CareerChoiceGroupObject _everlingsSecret;

		// Token: 0x0400035A RID: 858
		private CareerChoiceGroupObject _crusherOfTheWeak;

		// Token: 0x0400035B RID: 859
		private CareerChoiceGroupObject _wildPack;

		// Token: 0x0400035C RID: 860
		private CareerChoiceGroupObject _teachingsOfTheWinterFather;

		// Token: 0x0400035D RID: 861
		private CareerChoiceGroupObject _frostsBite;

		// Token: 0x0400035E RID: 862
		private CareerChoiceGroupObject _runesOfTheWhiteWolf;

		// Token: 0x0400035F RID: 863
		private CareerChoiceGroupObject _furyOfWar;

		// Token: 0x04000360 RID: 864
		private CareerChoiceGroupObject _flameOfUlric;

		// Token: 0x04000361 RID: 865
		private CareerChoiceGroupObject _studyAndPractise;

		// Token: 0x04000362 RID: 866
		private CareerChoiceGroupObject _teclisTeachings;

		// Token: 0x04000363 RID: 867
		private CareerChoiceGroupObject _imperialEnchantment;

		// Token: 0x04000364 RID: 868
		private CareerChoiceGroupObject _collegeOrders;

		// Token: 0x04000365 RID: 869
		private CareerChoiceGroupObject _magicCombatTraining;

		// Token: 0x04000366 RID: 870
		private CareerChoiceGroupObject _ancientScrolls;

		// Token: 0x04000367 RID: 871
		private CareerChoiceGroupObject _arcaneKnowledge;

		// Token: 0x04000368 RID: 872
		private CareerChoiceGroupObject _protectorOfTheWoods;

		// Token: 0x04000369 RID: 873
		private CareerChoiceGroupObject _pathfinder;

		// Token: 0x0400036A RID: 874
		private CareerChoiceGroupObject _forestStalker;

		// Token: 0x0400036B RID: 875
		private CareerChoiceGroupObject _hailOfArrows;

		// Token: 0x0400036C RID: 876
		private CareerChoiceGroupObject _hawkeyed;

		// Token: 0x0400036D RID: 877
		private CareerChoiceGroupObject _starfireEssence;

		// Token: 0x0400036E RID: 878
		private CareerChoiceGroupObject _eyeOfTheHunter;

		// Token: 0x0400036F RID: 879
		private CareerChoiceGroupObject _pathShaping;

		// Token: 0x04000370 RID: 880
		private CareerChoiceGroupObject _treeSinging;

		// Token: 0x04000371 RID: 881
		private CareerChoiceGroupObject _vitalSurge;

		// Token: 0x04000372 RID: 882
		private CareerChoiceGroupObject _heartOfTheTree;

		// Token: 0x04000373 RID: 883
		private CareerChoiceGroupObject _arielsBlessing;

		// Token: 0x04000374 RID: 884
		private CareerChoiceGroupObject _magicOfAthelLoren;

		// Token: 0x04000375 RID: 885
		private CareerChoiceGroupObject _furyOfTheForest;

		// Token: 0x04000376 RID: 886
		private CareerChoiceGroupObject _caelithsWisdom;

		// Token: 0x04000377 RID: 887
		private CareerChoiceGroupObject _soulBinding;

		// Token: 0x04000378 RID: 888
		private CareerChoiceGroupObject _legendsOfMalok;

		// Token: 0x04000379 RID: 889
		private CareerChoiceGroupObject _unrestrictedMagic;

		// Token: 0x0400037A RID: 890
		private CareerChoiceGroupObject _forbiddenScrollsOfSaphery;

		// Token: 0x0400037B RID: 891
		private CareerChoiceGroupObject _byAllMeans;

		// Token: 0x0400037C RID: 892
		private CareerChoiceGroupObject _secretOfFellfang;

		// Token: 0x0400037D RID: 893
		private CareerChoiceGroupObject _secularOrders;

		// Token: 0x0400037E RID: 894
		private CareerChoiceGroupObject _pathOfConquest;

		// Token: 0x0400037F RID: 895
		private CareerChoiceGroupObject _squires;

		// Token: 0x04000380 RID: 896
		private CareerChoiceGroupObject _templarOrders;

		// Token: 0x04000381 RID: 897
		private CareerChoiceGroupObject _pathOfVigilance;

		// Token: 0x04000382 RID: 898
		private CareerChoiceGroupObject _wrathAgainstChaos;

		// Token: 0x04000383 RID: 899
		private CareerChoiceGroupObject _pathOfGlory;

		// Token: 0x04000384 RID: 900
		private CareerChoiceGroupObject _nestCleansing;

		// Token: 0x04000385 RID: 901
		private CareerChoiceGroupObject _tunnelWatch;

		// Token: 0x04000386 RID: 902
		private CareerChoiceGroupObject _ironPrice;

		// Token: 0x04000387 RID: 903
		private CareerChoiceGroupObject _shieldWall;

		// Token: 0x04000388 RID: 904
		private CareerChoiceGroupObject _ironDrakes;

		// Token: 0x04000389 RID: 905
		private CareerChoiceGroupObject _gromrilArmor;

		// Token: 0x0400038A RID: 906
		private CareerChoiceGroupObject _runeWeapons;

		// Token: 0x0400038B RID: 907
		private CareerChoiceGroupObject _axeOfGrimnir;

		// Token: 0x0400038C RID: 908
		private CareerChoiceGroupObject _shameOfTheAncestors;

		// Token: 0x0400038D RID: 909
		private CareerChoiceGroupObject _deadlyDetermination;

		// Token: 0x0400038E RID: 910
		private CareerChoiceGroupObject _urkSlayer;

		// Token: 0x0400038F RID: 911
		private CareerChoiceGroupObject _giantSlayer;

		// Token: 0x04000390 RID: 912
		private CareerChoiceGroupObject _baneOfChaos;

		// Token: 0x04000391 RID: 913
		private CareerChoiceGroupObject _lastJourney;

		// Token: 0x04000392 RID: 914
		private CareerChoiceGroupObject _wardenOfCavaroc;

		// Token: 0x04000393 RID: 915
		private CareerChoiceGroupObject _wardenOfCythral;

		// Token: 0x04000394 RID: 916
		private CareerChoiceGroupObject _wardenOfTorgovann;

		// Token: 0x04000395 RID: 917
		private CareerChoiceGroupObject _wardenOfAtylwyth;

		// Token: 0x04000396 RID: 918
		private CareerChoiceGroupObject _wardenOfWydrioth;

		// Token: 0x04000397 RID: 919
		private CareerChoiceGroupObject _wardenOfTalsyn;

		// Token: 0x04000398 RID: 920
		private CareerChoiceGroupObject _wardenOfArgwylon;

		// Token: 0x04000399 RID: 921
		private CareerChoiceGroupObject _forgefireBurning;

		// Token: 0x0400039A RID: 922
		private CareerChoiceGroupObject _teachingsOfThungni;

		// Token: 0x0400039B RID: 923
		private CareerChoiceGroupObject _chiselAndHammer;

		// Token: 0x0400039C RID: 924
		private CareerChoiceGroupObject _forHearthAndHome;

		// Token: 0x0400039D RID: 925
		private CareerChoiceGroupObject _stoneAndSteel;

		// Token: 0x0400039E RID: 926
		private CareerChoiceGroupObject _legacyOfGrungni;

		// Token: 0x0400039F RID: 927
		private CareerChoiceGroupObject _anvilOfDoom;

		// Token: 0x040003A0 RID: 928
		private CareerChoiceGroupObject _tufferDanNails;

		// Token: 0x040003A1 RID: 929
		private CareerChoiceGroupObject _youAnWotArmour;

		// Token: 0x040003A2 RID: 930
		private CareerChoiceGroupObject _goodwivBlockas;

		// Token: 0x040003A3 RID: 931
		private CareerChoiceGroupObject _meanestanDaBaddest;

		// Token: 0x040003A4 RID: 932
		private CareerChoiceGroupObject _getToDaChoppas;

		// Token: 0x040003A5 RID: 933
		private CareerChoiceGroupObject _leafNuffinBehin;

		// Token: 0x040003A6 RID: 934
		private CareerChoiceGroupObject _bestofDaBest;

		// Token: 0x040003A7 RID: 935
		private CareerChoiceGroupObject _bonesAnFirepitz;

		// Token: 0x040003A8 RID: 936
		private CareerChoiceGroupObject _visionsUvDaOrcayne;

		// Token: 0x040003A9 RID: 937
		private CareerChoiceGroupObject _giftzFromDaGreatGreen;

		// Token: 0x040003AA RID: 938
		private CareerChoiceGroupObject _brutalCunnin;

		// Token: 0x040003AB RID: 939
		private CareerChoiceGroupObject _cunninBrutality;

		// Token: 0x040003AC RID: 940
		private CareerChoiceGroupObject _gorkAnMorkAreWatchin;

		// Token: 0x040003AD RID: 941
		private CareerChoiceGroupObject _powerUvDaWaaagh;
	}
}
