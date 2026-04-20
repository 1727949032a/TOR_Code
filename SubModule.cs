using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using HarmonyLib;
using NLog;
using NLog.Config;
using NLog.Targets;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;
using TaleWorlds.ObjectSystem;
using TOR_Core.AbilitySystem;
using TOR_Core.Battle.CrosshairMissionBehavior;
using TOR_Core.BattleMechanics;
using TOR_Core.BattleMechanics.AI.TeamAI;
using TOR_Core.BattleMechanics.Banners;
using TOR_Core.BattleMechanics.Dismemberment;
using TOR_Core.BattleMechanics.Firearms;
using TOR_Core.BattleMechanics.Morale;
using TOR_Core.BattleMechanics.StatusEffect;
using TOR_Core.BattleMechanics.TriggeredEffect;
using TOR_Core.BattleMechanics.Voice;
using TOR_Core.CampaignMechanics;
using TOR_Core.CampaignMechanics.Assimilation;
using TOR_Core.CampaignMechanics.BountyMaster;
using TOR_Core.CampaignMechanics.Careers;
using TOR_Core.CampaignMechanics.Chaos;
using TOR_Core.CampaignMechanics.Companions;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.CampaignMechanics.CustomDialogs;
using TOR_Core.CampaignMechanics.CustomEncounterDialogs;
using TOR_Core.CampaignMechanics.CustomEvents;
using TOR_Core.CampaignMechanics.CustomResourceBehavior;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Diplomacy;
using TOR_Core.CampaignMechanics.Menagery;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.CampaignMechanics.RaiseDead;
using TOR_Core.CampaignMechanics.RegimentsOfRenown;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CampaignMechanics.ServeAsAHireling;
using TOR_Core.CampaignMechanics.SpellTrainers;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CampaignSupport.TownBehaviours;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Extensions.UI;
using TOR_Core.GameManagers;
using TOR_Core.Ink;
using TOR_Core.Items;
using TOR_Core.Models;
using TOR_Core.Models.CustomBattleModels;
using TOR_Core.Quests;
using TOR_Core.Utilities;

namespace TOR_Core
{
	// Token: 0x0200002B RID: 43
	public class SubModule : MBSubModuleBase
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002B28 File Offset: 0x00000D28
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002B2F File Offset: 0x00000D2F
		public static Harmony HarmonyInstance { get; private set; }

		// Token: 0x060000AC RID: 172 RVA: 0x00002B37 File Offset: 0x00000D37
		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			TORCommon.Say("TOR Core loaded.");
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002B48 File Offset: 0x00000D48
		protected override void OnSubModuleLoad()
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.AssemblyResolve += this.ResolveDllPath;
			SubModule.ConfigureLogging();
			bool enablecopyshaders = SubModule.ENABLECOPYSHADERS;
			if (enablecopyshaders)
			{
				ShaderSourceManager.CopyShaderSourcesToGame();
			}
			ViewModelExtensionManager.Initialize();
			SubModule.HarmonyInstance = new Harmony("mod.harmony.theoldrealms");
			SubModule.HarmonyInstance.PatchAllUncategorized();
			UIConfig.DoNotUseGeneratedPrefabs = true;
			TORConfig.ReadConfig();
			TORKeyInputManager.Initialize();
			StatusEffectManager.LoadStatusEffects();
			TriggeredEffectManager.LoadTemplates();
			AbilityFactory.LoadTemplates();
			ExtendedItemObjectManager.LoadXML();
			CustomBannerManager.LoadXML();
			RORManager.LoadTemplates();
			InkStoryManager.Initialize();
			AnimationTriggerManager.LoadAnimationTriggers();
			ItemTraitManager.LoadItemTraits();
			TORVoiceManager.Initialize();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002BF8 File Offset: 0x00000DF8
		private Assembly ResolveDllPath(object sender, ResolveEventArgs args)
		{
			string text = TORPaths.TORCoreModuleRootPath + "bin/Win64_Shipping_Client/" + new AssemblyName(args.Name).Name + ".dll";
			bool flag = File.Exists(text);
			Assembly assembly;
			if (flag)
			{
				assembly = Assembly.LoadFrom(text);
			}
			else
			{
				assembly = null;
			}
			return assembly;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002C44 File Offset: 0x00000E44
		private static void ConfigureLogging()
		{
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			FileTarget fileTarget = new FileTarget("logfile")
			{
				FileName = TORPaths.TORLogPath
			};
			loggingConfiguration.AddRule(LogLevel.Debug, LogLevel.Fatal, fileTarget, "*");
			DebuggerTarget debuggerTarget = new DebuggerTarget("logdebugger");
			loggingConfiguration.AddRule(LogLevel.Info, LogLevel.Fatal, debuggerTarget, "*");
			LogManager.Configuration = loggingConfiguration;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002CB4 File Offset: 0x00000EB4
		protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
			CustomResourceManager.Initialize();
			bool flag = Game.Current.GameType is Campaign && starterObject is CampaignGameStarter;
			if (flag)
			{
				CampaignGameStarter campaignGameStarter = starterObject as CampaignGameStarter;
				TORGameStarterHelper.CleanCampaignStarter(campaignGameStarter);
				campaignGameStarter.AddBehavior(new ExtendedInfoManager());
				campaignGameStarter.AddBehavior(new ChaosCampaignBehavior());
				campaignGameStarter.AddBehavior(new InventoryUseScriptsCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORCustomSettlementCampaignBehavior());
				campaignGameStarter.AddBehavior(new TrollCaveCampaignBehavior());
				campaignGameStarter.AddBehavior(new RaidingPartyCampaignBehavior());
				campaignGameStarter.AddBehavior(new CustomDialogCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORCompanionDialogBehavior());
				campaignGameStarter.AddBehavior(new PostBattleCampaignBehavior());
				campaignGameStarter.AddBehavior(new RaiseDeadInTownBehavior());
				campaignGameStarter.AddBehavior(new RORCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORCaptivityCampaignBehavior());
				campaignGameStarter.AddBehavior(new AssimilationCampaignBehavior());
				campaignGameStarter.AddBehavior(new SpellTrainerInTownBehavior());
				campaignGameStarter.AddBehavior(new EnchanterTownBehavior());
				campaignGameStarter.AddBehavior(new MasterEngineerTownBehaviour());
				campaignGameStarter.AddBehavior(new PrestigeNobleTownBehavior());
				campaignGameStarter.AddBehavior(new EonirFavorEnvoyTownBehavior());
				campaignGameStarter.AddBehavior(new TORPerkHandlerCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORAICompanionCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORCompanionsCampaignBehavior());
				campaignGameStarter.AddBehavior(new CareerSwitchCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORPartyUpgraderCampaignBehavior());
				campaignGameStarter.AddBehavior(new InkStoryCampaignBehavior());
				campaignGameStarter.AddBehavior(new ReligionCampaignBehavior());
				campaignGameStarter.AddBehavior(new BountyMasterCampaignBehavior());
				campaignGameStarter.AddBehavior(new HuntCultistsQuestCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORCareerPerkCampaignBehavior());
				campaignGameStarter.AddBehavior(new RaceFixCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORAIRecruitmentCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORSpecialSettlementBehavior());
				campaignGameStarter.AddBehavior(new GreenskinAICampaignBehavior());
				campaignGameStarter.AddBehavior(new CustomEventsCampaignBehavior());
				campaignGameStarter.AddBehavior(new SimpleCareerQuestBehavior());
				campaignGameStarter.AddBehavior(new PlaguedVillageQuestCampaignBehavior());
				campaignGameStarter.AddBehavior(new CareerDialogOptionsCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORFactionDiscontinuationCampaignBehavior());
				campaignGameStarter.AddBehavior(new ServeAsAHirelingCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORStartupBehavior());
				campaignGameStarter.AddBehavior(new TORKingdomDecisionsCampaignBehavior());
				campaignGameStarter.AddBehavior(new TORAllianceWarBehavior());
				campaignGameStarter.AddBehavior(new TORArtisanDistrictCampaignBehavior());
				campaignGameStarter.AddBehavior(new PriestBehavior());
				campaignGameStarter.AddBehavior(new SkillTrainerBehavior());
				campaignGameStarter.AddBehavior(new EnchantmentIngredientLootCampaignBehavior());
				campaignGameStarter.AddBehavior(new LootCampaignBehavior());
				campaignGameStarter.AddBehavior(new OathGoldBehavior());
				campaignGameStarter.AddBehavior(new TeefBehavior());
				campaignGameStarter.AddBehavior(new WaaaghBehavior());
				campaignGameStarter.AddBehavior(new GreenskinBrawlBehavior());
				campaignGameStarter.AddBehavior(new GoblinRecruitmentBehavior());
				campaignGameStarter.AddBehavior(new DuelBehavior());
				TORGameStarterHelper.AddVerifiedIssueBehaviors(campaignGameStarter);
			}
			else
			{
				bool flag2 = Game.Current.GameType is CustomGame && starterObject is BasicGameStarter;
				if (flag2)
				{
					ExtendedInfoManager.CreateDefaultInstanceAndLoad();
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002F9E File Offset: 0x0000119E
		public override void OnGameInitializationFinished(Game game)
		{
			SubModule.HarmonyInstance.PatchCategory("LatePatches");
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002FB4 File Offset: 0x000011B4
		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			bool flag = Game.Current.GameType is Campaign && gameStarterObject is CampaignGameStarter;
			if (flag)
			{
				gameStarterObject.AddModel<BattleMoraleModel>(new TORBattleMoraleModel());
				gameStarterObject.AddModel<BuildingEffectModel>(new TORBuildingEffectModel());
				gameStarterObject.AddModel<EncounterGameMenuModel>(new TOREncounterGameMenuModel());
				gameStarterObject.AddModel<AgentStatCalculateModel>(new TORAgentStatCalculateModel());
				gameStarterObject.AddModel<CompanionHiringPriceCalculationModel>(new TORCompanionHiringPriceCalculationModel());
				gameStarterObject.AddModel<BanditDensityModel>(new TORBanditDensityModel());
				gameStarterObject.AddModel<CharacterStatsModel>(new TORCharacterStatsModel());
				gameStarterObject.AddModel<ClanFinanceModel>(new TORClanFinanceModel());
				gameStarterObject.AddModel<MinorFactionsModel>(new TORMinorFactionsModel());
				gameStarterObject.AddModel<ClanTierModel>(new TORClanTierModel());
				gameStarterObject.AddModel<CombatXpModel>(new TORCombatXpModel());
				gameStarterObject.AddModel<DamageParticleModel>(new TORDamageParticleModel());
				gameStarterObject.AddModel<MarriageModel>(new TORMarriageModel());
				gameStarterObject.AddModel<MobilePartyFoodConsumptionModel>(new TORMobilePartyFoodConsumptionModel());
				gameStarterObject.AddModel<PartyHealingModel>(new TORPartyHealingModel());
				gameStarterObject.AddModel<PartySizeLimitModel>(new TORPartySizeModel());
				gameStarterObject.AddModel<PartySpeedModel>(new TORPartySpeedCalculatingModel());
				gameStarterObject.AddModel<PartyTroopUpgradeModel>(new TORPartyTroopUpgradeModel());
				gameStarterObject.AddModel<PartyWageModel>(new TORPartyWageModel());
				gameStarterObject.AddModel<PrisonerRecruitmentCalculationModel>(new TORPrisonerRecruitmentCalculationModel());
				gameStarterObject.AddModel<SettlementMilitiaModel>(new TORSettlementMilitiaModel());
				gameStarterObject.AddModel(new TORAbilityModel());
				gameStarterObject.AddModel<CharacterDevelopmentModel>(new TORCharacterDevelopmentModel());
				gameStarterObject.AddModel<PartyTrainingModel>(new TORPartyTrainingModel());
				gameStarterObject.AddModel<InventoryCapacityModel>(new TORInventoryCapacityModel());
				gameStarterObject.AddModel<AgentApplyDamageModel>(new TORAgentApplyDamageModel());
				gameStarterObject.AddModel<StrikeMagnitudeCalculationModel>(new TORStrikeMagnitudeModel());
				gameStarterObject.AddModel<CombatSimulationModel>(new TORCombatSimulationModel());
				gameStarterObject.AddModel<PartyMoraleModel>(new TORPartyMoraleModel());
				gameStarterObject.AddModel<PersuasionModel>(new TORPersuasionModel());
				gameStarterObject.AddModel<VoiceOverModel>(new TORVoiceOverModel());
				gameStarterObject.AddModel(new TORFaithModel());
				gameStarterObject.AddModel(new TORCustomResourceModel());
				gameStarterObject.AddModel<ClanPoliticsModel>(new TORClanPoliticsModel());
				gameStarterObject.AddModel<MapVisibilityModel>(new TORMapVisibilityModel());
				gameStarterObject.AddModel<TournamentModel>(new TORTournamentModel());
				gameStarterObject.AddModel<AlleyModel>(new TORAlleyModel());
				gameStarterObject.AddModel<RaidModel>(new TORRaidModel());
				gameStarterObject.AddModel<BattleBannerBearersModel>(new TORBattleBannerBearersModel());
				gameStarterObject.AddModel<KingdomDecisionPermissionModel>(new TORKingdomDecisionPermissionModel());
				gameStarterObject.AddModel<DiplomacyModel>(new TORDiplomacyModel());
				gameStarterObject.AddModel<AllianceModel>(new TORAllianceModel());
				gameStarterObject.AddModel<TradeAgreementModel>(new TORTradeAgreementModel());
				gameStarterObject.AddModel<TradeItemPriceFactorModel>(new TORTradeItemPriceFactorModel());
				gameStarterObject.AddModel<SettlementLoyaltyModel>(new TORSettlementLoyaltyModel());
				gameStarterObject.AddModel<SettlementProsperityModel>(new TORSettlementProsperityModel());
				gameStarterObject.AddModel<BattleRewardModel>(new TORBattleRewardModel());
				gameStarterObject.AddModel<TroopSupplierProbabilityModel>(new TORTroopSupplierModel());
				gameStarterObject.AddModel<SettlementFoodModel>(new TORSettlementFoodModel());
				gameStarterObject.AddModel<EquipmentSelectionModel>(new TOREquipmentSelectionModel());
				gameStarterObject.AddModel<EncounterModel>(new TOREncounterModel());
				gameStarterObject.AddModel<VolunteerModel>(new TORVolunteerModel());
				gameStarterObject.AddModel<SmithingModel>(new TORSmithingModel());
				gameStarterObject.AddModel(new TOREnchantmentIngredientsModel());
				gameStarterObject.AddModel(new TORCompanionTrainingModel());
				gameStarterObject.AddModel<VillageProductionCalculatorModel>(new TORVillageProductionCalculatorModel());
				gameStarterObject.AddModel(new TOREnchantmentCraftingModel());
				gameStarterObject.AddModel<CampaignTimeModel>(new TORCampaignTimeModel());
				gameStarterObject.AddModel<MissionSiegeEngineCalculationModel>(new TORSiegeEngineCalculationModel());
				gameStarterObject.AddModel(new TORHiringCompatibilityModel());
				gameStarterObject.AddModel(new TORReinforcementRestrictionModel());
				CampaignOptions.IsLifeDeathCycleDisabled = true;
			}
			else
			{
				bool flag2 = Game.Current.GameType is CustomGame && gameStarterObject is BasicGameStarter;
				if (flag2)
				{
					gameStarterObject.AddModel<DamageParticleModel>(new TORDamageParticleModel());
					gameStarterObject.AddModel<BattleMoraleModel>(new TORCustomBattleMoraleModel());
					gameStarterObject.AddModel<AgentStatCalculateModel>(new TORCustomBattleAgentStatCalculateModel());
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003314 File Offset: 0x00001514
		public override void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
			MissionCombatantsLogic missionBehavior = mission.GetMissionBehavior<MissionCombatantsLogic>();
			bool flag = missionBehavior == null;
			if (!flag)
			{
				mission.AddMissionLogicAtIndexOf(missionBehavior, TORMissionCombatantsLogic.CreateFromInstance(missionBehavior));
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003344 File Offset: 0x00001544
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			MissionGauntletCrosshair missionBehavior = mission.GetMissionBehavior<MissionGauntletCrosshair>();
			bool flag = missionBehavior != null;
			if (flag)
			{
				mission.RemoveMissionBehavior(missionBehavior);
			}
			mission.AddMissionBehavior(new StatusEffectMissionLogic());
			mission.AddMissionBehavior(new AbilityManagerMissionLogic());
			mission.AddMissionBehavior(new AbilityHUDMissionView());
			mission.AddMissionBehavior(new CustomCrosshairMissionBehavior());
			mission.AddMissionBehavior(new WeaponHitScriptsMissionLogic());
			mission.AddMissionBehavior(new CustomBannerMissionLogic());
			mission.AddMissionBehavior(new DismembermentMissionLogic());
			mission.AddMissionBehavior(new AddAgentComponentsMissionLogic());
			mission.AddMissionBehavior(new FirearmsMissionLogic());
			mission.AddMissionBehavior(new AnimationTriggerMissionLogic());
			mission.AddMissionBehavior(new BattleShoutsMissionLogic());
			mission.AddMissionBehavior(new CinematicCameraMissionView());
			mission.AddMissionBehavior(new TORMonsterSiegeLogic());
			bool flag2 = Game.Current.GameType is Campaign;
			if (flag2)
			{
				mission.AddMissionBehavior(new CareerPerkMissionBehavior());
				bool flag3 = mission.GetMissionBehavior<BattleAgentLogic>() != null;
				if (flag3)
				{
					mission.RemoveMissionBehavior(mission.GetMissionBehavior<BattleAgentLogic>());
					mission.AddMissionBehavior(new TORBattleAgentLogic());
				}
			}
			bool isAttached = Debugger.IsAttached;
			if (isAttached)
			{
				mission.AddMissionBehavior(new TORAnimationLogger());
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000346C File Offset: 0x0000166C
		public override void BeginGameStart(Game game)
		{
			bool flag = game.GameType is Campaign;
			if (flag)
			{
				game.ObjectManager.RegisterType<ShrineComponent>("Shrine", "Components", 99U, true, false);
				game.ObjectManager.RegisterType<ChaosPortalComponent>("ChaosPortal", "Components", 100U, true, false);
				game.ObjectManager.RegisterType<HerdStoneComponent>("HerdStone", "Components", 101U, true, false);
				game.ObjectManager.RegisterType<CursedSiteComponent>("CursedSite", "Components", 102U, true, false);
				game.ObjectManager.RegisterType<CareerObject>("Career", "Careers", 103U, true, false);
				game.ObjectManager.RegisterType<CareerChoiceObject>("CareerChoice", "CareerChoices", 104U, true, false);
				game.ObjectManager.RegisterType<CareerChoiceGroupObject>("CareerChoiceGroup", "CareerChoiceGroups", 105U, true, false);
				game.ObjectManager.RegisterType<ReligionObject>("Religion", "Religions", 106U, true, false);
				game.ObjectManager.RegisterType<SlaverCampComponent>("SlaverCamp", "Components", 107U, true, false);
				game.ObjectManager.RegisterType<OakOfAgesComponent>("OakOfAges", "Components", 108U, true, false);
				game.ObjectManager.RegisterType<WorldRootsComponent>("WorldRoots", "Components", 109U, true, false);
				game.ObjectManager.RegisterType<TrollCaveComponent>("TrollCave", "Components", 110U, true, false);
				new TORCareers();
				new TORCareerChoiceGroups();
				new TORCareerChoices();
				new TORCampaignEvents();
				MBObjectManager.Instance.LoadXML("Religions", false);
				ReligionObject.FillAll();
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000035F8 File Offset: 0x000017F8
		protected override void OnApplicationTick(float dt)
		{
			SubModule._tick += dt;
			bool flag = SubModule._tick > 1f;
			if (flag)
			{
				SubModule._tick = 0f;
				bool flag2 = !LoadingWindow.IsLoadingWindowActive;
				if (flag2)
				{
					int num = SubModule._num;
					SubModule._num = Utilities.GetNumberOfShaderCompilationsInProgress();
					bool flag3 = SubModule._num > 0 && SubModule._num != num;
					if (flag3)
					{
						TORCommon.Say("Shader compilation in progress. Remaining shaders to compile: " + SubModule._num.ToString());
					}
				}
			}
		}

		// Token: 0x04000032 RID: 50
		private static float _tick = 0f;

		// Token: 0x04000033 RID: 51
		private static int _num = -1;

		// Token: 0x04000034 RID: 52
		private static bool ENABLECOPYSHADERS = true;
	}
}
