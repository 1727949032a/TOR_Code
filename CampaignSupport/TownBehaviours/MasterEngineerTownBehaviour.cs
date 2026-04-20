using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Quests;

namespace TOR_Core.CampaignSupport.TownBehaviours
{
	// Token: 0x0200016E RID: 366
	public class MasterEngineerTownBehaviour : CampaignBehaviorBase
	{
		// Token: 0x060009AB RID: 2475 RVA: 0x00063794 File Offset: 0x00061994
		private string GetRogueEngineerName()
		{
			return TORTextHelper.GetText("tor_rogue_engineer_name", "Goswin", false);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x000637B8 File Offset: 0x000619B8
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00063840 File Offset: 0x00061A40
		private void DailyTickSettlement(Settlement settlement)
		{
			bool flag = settlement.Culture.StringId != "vlandia" || !settlement.IsTown;
			if (!flag)
			{
				bool flag2 = settlement.Town.Workshops.Any((Workshop x) => x.WorkshopType.StringId == "wood_WorkshopType");
				if (flag2)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_bretonnia_artillery_fieldtrebuchet_001");
					int num = settlement.ItemRoster.FindIndexOfItem(@object);
					bool flag3 = num < 0;
					if (flag3)
					{
						bool flag4 = @object != null;
						if (flag4)
						{
							settlement.ItemRoster.Add(new ItemRosterElement(@object, 1, null));
						}
					}
				}
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000638F5 File Offset: 0x00061AF5
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.EnforceEngineerLocation();
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000638FE File Offset: 0x00061AFE
		private void OnBeforeMissionStart()
		{
			this.EnforceEngineerLocation();
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00063908 File Offset: 0x00061B08
		private void EnforceEngineerLocation()
		{
			bool flag = Settlement.CurrentSettlement == null || Settlement.CurrentSettlement != this._nuln;
			if (!flag)
			{
				LocationCharacter locationCharacterOfHero = this._nuln.LocationComplex.GetLocationCharacterOfHero(this._masterEngineerHero);
				Location locationWithId = this._nuln.LocationComplex.GetLocationWithId("house_2");
				Location locationOfCharacter = this._nuln.LocationComplex.GetLocationOfCharacter(locationCharacterOfHero);
				bool flag2 = locationCharacterOfHero == null || locationWithId == null || locationOfCharacter == null;
				if (!flag2)
				{
					bool flag3 = locationOfCharacter != locationWithId;
					if (flag3)
					{
						this._nuln.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
					}
				}
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000639AC File Offset: 0x00061BAC
		private void AddEngineerDialogLines(CampaignGameStarter obj)
		{
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_found", "start", "rogueengineerquestcomplete", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_found", "Did you find {ROGUE_ENGINEER_NAME}?", false), () => this.engineerdialogstartcondition() && this._knowsPlayer && (this.rogueengineerquestinprogress() || this.quest2failed()), null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_done", "start", "cultistdone", TORTextHelper.GetText("tor_engineer_quest_cultist_done", "Ah, you have returned. What news do you bring?", false), () => this.engineerdialogstartcondition() && this._knowsPlayer && (this.cultistquestinprogress() || this.quest1failed()), null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_start_rogue_engineer_hunt", "start", "questcheckrogueengineer", TORTextHelper.GetText("tor_engineer_quest_start_rogue_engineer_hunt", "Have you changed your mind and want to help hunt down {ROGUE_ENGINEER_NAME}?", false), () => this.engineerdialogstartcondition() && this._knowsPlayer && this.ReturnSucessfullCultistQuest() && !this.engineerquestcompletecondition(), null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_in_progress", "start", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_in_progress", "Come back when you have news.", false), () => this.engineerdialogstartcondition() && this.cultistquestinprogress() && this._knowsPlayer, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_hub_greet", "start", "hub", TORTextHelper.GetText("tor_engineer_quest_hub_greet", "You again, what do you want?", false), () => this.engineerdialogstartcondition() && this._knowsPlayer && this.QuestLineDone(), null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_first_time", "start", "playergreet", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_first_time", "You have the look of someone who has never seen a speck of black powder nor grease. Are you in the right place?", false), new ConversationSentence.OnConditionDelegate(this.engineerdialogstartcondition), new ConversationSentence.OnConsequenceDelegate(this.knowledgeoverplayer), 200, null);
			obj.AddPlayerLine("tor_engineer_quest_player_reconsider", "playergreet", "playerstartquestcheck", TORTextHelper.GetText("tor_engineer_quest_player_reconsider", "I have reconsidered your offer, I would like to help.", false), () => this._gaveQuestOffer && !this.QuestLineDone() && !this.QuestIsInProgress(), null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_player_greet_0", "playergreet", "opengunshopcheck", TORTextHelper.GetText("tor_engineer_quest_player_greet_0", "Greetings Master Engineer, I am {PlAYERNAME}. I have come seeking access to the forges of Nuln. Can you help?", false), () => !this._gaveQuestOffer, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_player_greet_1", "playergreet", "opengunshopcheck", TORTextHelper.GetText("tor_engineer_quest_player_greet_1", "I am, I have come seeking access to black powder weapons.", false), () => !this._gaveQuestOffer, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_skill_check", "opengunshopcheck", "skillcheck", TORTextHelper.GetText("tor_engineer_quest_skill_check", "Hah! You do not seem like a person with any knowledge of our crafts. What could you possibly need from us?", false), null, new ConversationSentence.OnConsequenceDelegate(this.checkplayerengineerskillrequirements), 200, null);
			obj.AddDialogLine("tor_engineer_quest_skill_check_failed", "skillcheck", "close window", TORTextHelper.GetText("tor_engineer_quest_skill_check_failed", "I am far too busy for this, leave my sight.", false), () => !this._playerIsSkilledEnough, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_skill_check_passed", "skillcheck", "playerpassedskillcheck2", TORTextHelper.GetText("tor_engineer_quest_skill_check_passed", "Hmm, you seem to know something of engineering. Very well, speak.", false), () => this._playerIsSkilledEnough && Hero.MainHero.Culture.StringId == "empire" && !Hero.MainHero.IsVampire(), null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_briefing_0", "playerpassedskillcheck2", "playerstartquestcheck", TORTextHelper.GetText("tor_engineer_quest_cultist_briefing_0", "We may however be able to come to an agreement, there is an internal matter that needs urgent attention and I am unable to act. If you help us out, as a personal favour, I will see what I can do for you. What say you?", false), null, new ConversationSentence.OnConsequenceDelegate(this.givequestoffer), 200, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_briefing_player", "playerstartquestcheck", "explainquest", TORTextHelper.GetText("tor_engineer_quest_cultist_briefing_player", "What would you have me do?", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_briefing_decline", "playerstartquestcheck", "engineerdeclinequest", TORTextHelper.GetText("tor_engineer_quest_cultist_briefing_decline", "I don't have time for this.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_briefing_1", "explainquest", "questcheck", TORTextHelper.GetText("tor_engineer_quest_cultist_briefing_1", "Usually we don't resort to outside assistance, but we are shorthanded. We have had some important components stolen from the forges of Nuln, and they must be returned. Immediately. If you can track down these runaways and find these parts then we can talk further.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_briefing_player_accept_0", "questcheckrogueengineer", "startrogueengineerquest", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_briefing_player_accept_0", "I can, as long as our bargain remains the same. I will find him for you, and in return, you will allow me access to the forges of Nuln.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_briefing_player_accept_1", "questcheckrogueengineer", "startrogueengineerquest", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_briefing_player_accept_1", "If this is the only way you will allow me access to the forges, then so be it. I will bring you his head.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_briefing_player_decline_0", "questcheckrogueengineer", "close_window", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_briefing_player_decline_0", "I'm afraid not, I have other tasks to attend to.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_briefing_end", "startrogueengineerquest", "close_window", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_briefing_end", "We have an agreement then, I believe I may know his whereabouts. I will mark it on your map for you, may Sigmar guide you stranger.", false), null, new ConversationSentence.OnConsequenceDelegate(this.QuestBeginRogueEngineer), 200, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_player_accept_0", "questcheck", "engineeracceptquest", TORTextHelper.GetText("tor_engineer_quest_cultist_player_accept_0", "I understand, I will return the moment I have news.", false), null, new ConversationSentence.OnConsequenceDelegate(this.QuestBegin), 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_player_accept_1", "questcheck", "engineeracceptquest", TORTextHelper.GetText("tor_engineer_quest_cultist_player_accept_1", "That is all it will take? Sounds easy enough.", false), null, new ConversationSentence.OnConsequenceDelegate(this.QuestBegin), 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_player_decline", "questcheck", "engineerdeclinequest", TORTextHelper.GetText("tor_engineer_quest_cultist_player_decline", "I do not have time for this.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_reaction_positive", "engineeracceptquest", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_reaction_positive", "Good, I expect positive results and your hasty return.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_reaction_negative", "engineerdeclinequest", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_reaction_negative", "A shame, think on it and return if you change your mind.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_fail", "rogueengineerquestcomplete", "engineerquestfailed", TORTextHelper.GetText("tor_engineer_quest_fail", "I am afraid I have failed to bring what you ask.", false), () => this.engineerdialogstartcondition() && (this.quest1failed() || this.quest2failed()), null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_fail_2", "cultistdone", "engineerquestfailed", TORTextHelper.GetText("tor_engineer_quest_fail", "I am afraid I have failed to bring what you ask.", false), () => this.engineerdialogstartcondition() && (this.quest1failed() || this.quest2failed()), null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_fail_answer", "engineerquestfailed", "playerfailedquest", TORTextHelper.GetText("tor_engineer_quest_fail_answer", "Tsk, I expected better. There may still be time, you can still track them if you are swift", false), () => this.quest1failed() || this.quest2failed(), null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_repeat", "playerfailedquest", "engineeracceptquest", TORTextHelper.GetText("tor_engineer_quest_repeat", "I will not let you down a second time.", false), new ConversationSentence.OnConditionDelegate(this.quest1failed), new ConversationSentence.OnConsequenceDelegate(this.ResetQuest), 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_repeat_2", "playerfailedquest", "engineeracceptquest", TORTextHelper.GetText("tor_engineer_quest_repeat", "I will not let you down a second time.", false), new ConversationSentence.OnConditionDelegate(this.quest2failed), new ConversationSentence.OnConsequenceDelegate(this.ResetQuest), 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_giveup", "playerfailedquest", "engineerdeclinequest", TORTextHelper.GetText("tor_engineer_quest_giveup", "I do not think I can do it at this time.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_return_0", "cultistdone", "cultistengineerdebrief", TORTextHelper.GetText("tor_engineer_quest_cultist_return_0", "I have returned but without the stolen components, I am afraid to say they are still missing.", false), () => this.engineerdialogstartcondition() && this.ReturnSucessfullCultistQuest(), null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_return_1", "cultistengineerdebrief", "cultistengineerdebrief2", TORTextHelper.GetText("tor_engineer_quest_cultist_return_1", "I see, this is not what I had hoped for. Were there any further clues, did you interrogate these scoundrels?", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_return_2", "cultistengineerdebrief2", "cultistengineerdebrief3", TORTextHelper.GetText("tor_engineer_quest_cultist_return_2", "One of the bandits did mention a name, {ROGUE_ENGINEER_NAME} I think?", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_return_3", "cultistengineerdebrief3", "questrogueengineer", TORTextHelper.GetText("tor_engineer_quest_cultist_return_3", "Blast! I should have known. If you are willing, I would ask for your assistance once more. This matter may be more dire than I originally imagined. {ROGUE_ENGINEER_NAME} is an engineer, a good one at that, but his works always seemed… wrong.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_quest_start", "questrogueengineer", "questcheckrogueengineer", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_quest_start", "If he has stolen these parts, it can only mean some heinous scheme. I must ask that you track him down, and put an end to whatever madness he is trying to concoct. Will you assist us?", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_in_progress_player", "cultistdone", "cultistquestinprogress", TORTextHelper.GetText("tor_engineer_quest_cultist_in_progress_player", "I have yet to track down the runaways.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_in_progress_answer", "cultistquestinprogress", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_in_progress_answer", "I see, return to me when you have something useful.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_hand_in", "rogueengineerquestcomplete", "engineerquestdebrief", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_hand_in", "{ROGUE_ENGINEER_NAME} will no longer be a problem and I have retrieved what he stole from you. I'm unsure what he was trying to do with them.", false), () => this.engineerdialogstartcondition() && this.engineerquestcompletecondition(), null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_debrief", "engineerquestdebrief", "hubaftermission", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_debrief", "It matters not, it would have been something warped no doubt. I must thank you for your efforts, and your discretion. As agreed upon, you may now access our foundries and place orders as you please.", false), null, new ConversationSentence.OnConsequenceDelegate(this.handing_in_rogueengineer_quest), 200, null);
			obj.AddDialogLine("tor_engineer_quest_hub_entry", "hubaftermission", "hub", TORTextHelper.GetText("tor_engineer_quest_hub_entry", "Now, what do you need?", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_in_progress_player", "rogueengineerquestcomplete", "engineerquestinprogress", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_in_progress_player", "I have yet to track him down", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_in_progress_answer", "engineerquestinprogress", "close_window", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_in_progress_answer", "I see, return to me when you have better news.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_hub_player_cannons", "hub", "opengunshop", TORTextHelper.GetText("tor_engineer_quest_hub_player_cannons", "I would like to buy some equipment.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_hub_upgrade", "hub", "upgradeshop", TORTextHelper.GetText("tor_engineer_hub_upgrade", "I wish to upgrade my equipment.", false), () => !this.HasUpgradeGunShopCondition(3), null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hub_player_engineers", "hub", "recruitengineer", TORTextHelper.GetText("tor_engineer_quest_hub_player_engineers", "I would like to recruit some engineers.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hub_player_cannons_limit_instruction", "hub", "tutorialcannonbuy", TORTextHelper.GetText("tor_engineer_quest_hub_player_cannons_limit_instruction", "How can I buy more cannons?", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hub_player_cannons_instruction", "hub", "tutorialcannonuse", TORTextHelper.GetText("tor_engineer_quest_hub_player_cannons_instruction", "How can I use cannons?", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hub_player_leave", "hub", "close_window", TORTextHelper.GetText("tor_engineer_quest_hub_player_leave", "Nothing at the moment, I must leave.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_open_shop", "opengunshop", "opengunshopandclosedialog", TORTextHelper.GetText("tor_engineer_quest_open_shop", "Of course, you'll find only the best from the forges of Nuln!", false), null, new ConversationSentence.OnConsequenceDelegate(this.opengunshopconsequence), 200, null);
			obj.AddDialogLine("tor_engineer_quest_close_shop", "opengunshopandclosedialog", "hub", TORTextHelper.GetText("tor_engineer_quest_close_shop", "What else can I do for you?", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_hire_engineers", "recruitengineer", "recruitmentoptions", TORTextHelper.GetText("tor_engineer_quest_hire_engineers", "A pair of our novice engineers are eagier to join you for the right price ({RECRUITMENT_PRICE}).", false), new ConversationSentence.OnConditionDelegate(this.UpdateRecruitmentPrices), null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_hire_engineers_accept", "recruitmentoptions", "opengunshopandclosedialog", TORTextHelper.GetText("tor_engineer_quest_hire_engineers_accept", "Welcome on board.", false), () => this.playerhasenoughmoney(), new ConversationSentence.OnConsequenceDelegate(this.cannoncrewrecruitmentconsequence), 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hire_engineers_not_enough_money", "recruitmentoptions", "opengunshopandclosedialog", TORTextHelper.GetText("tor_engineer_quest_hire_engineers_not_enough_money", "I do not have the funds for them right now.", false), () => !this.playerhasenoughmoney(), null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_hire_engineers_decline", "recruitmentoptions", "opengunshopandclosedialog", TORTextHelper.GetText("tor_engineer_quest_hire_engineers_decline", "On second thought, maybe later.", false), null, null, 200, null, null);
			this.UpgradeGunShopDialog(obj);
			obj.AddDialogLine("tor_engineer_quest_cannons_limit_instruction_0", "tutorialcannonbuy", "tutorialcannonbuy2", TORTextHelper.GetText("tor_engineer_quest_cannons_limit_instruction_0", "To buy cannons you must be an Imperial, that's the law.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cannons_limit_instruction_1", "tutorialcannonbuy2", "tutorialcannonbuy3", TORTextHelper.GetText("tor_engineer_quest_cannons_limit_instruction_1", "The amount of cannons you can field in your army increases every 50 levels in Engineering skill.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cannons_limit_instruction_2", "tutorialcannonbuy3", "hub", TORTextHelper.GetText("tor_engineer_quest_cannons_limit_instruction_2", "If you have met these requirements, simply speak to me and I'll show you what we have.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cannons_use_0", "tutorialcannonuse", "tutorialcannonuse2", TORTextHelper.GetText("tor_engineer_quest_cannons_use_0", "Cannons are placed using the spellcasting Mode, but to fire the cannons you will need to hire at least two Cannon Crew", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cannons_use_1", "tutorialcannonuse2", "tutorialcannonuse3", TORTextHelper.GetText("tor_engineer_quest_cannons_use_1", "You will also need to ensure that the cannon is in your party inventory", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_quest_cannons_use_2", "tutorialcannonuse3", "hub", TORTextHelper.GetText("tor_engineer_quest_cannons_use_2", "Engineers and Cannon Crew can both fire cannons.", false), null, null, 200, null);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00064644 File Offset: 0x00062844
		private void UpgradeGunShopDialog(CampaignGameStarter obj)
		{
			obj.AddDialogLine("tor_engineer_upgrade_explain_1", "upgradeshop", "upgrade_gunshop_explain_2", TORTextHelper.GetText("tor_engineer_upgrade_explain_1", "Not only did Goswin steal valuable parts, but also blueprints. Some of our finest creations were lost in his rampage.", false), () => !this.HasUpgradeGunShopCondition(1) && !this._explained, null, 200, null);
			obj.AddDialogLine("tor_engineer_upgrade_explain_2", "upgrade_gunshop_explain_2", "upgradeshop", TORTextHelper.GetText("tor_engineer_upgrade_explain_2", "There are copies of the plans, and those parts can be re-created from engineer schools throughout the empire. But for this I have neither the authority, nor the contacts to get them quickly.", false), () => !this.HasUpgradeGunShopCondition(1) && !this._explained, delegate
			{
				this._explained = true;
			}, 200, null);
			obj.AddDialogLine("tor_engineer_upgrade_1", "upgradeshop", "upgrade_gunshop_upgrade1_response", TORTextHelper.GetText("tor_engineer_upgrade_1", "For 500{PRESTIGE_ICON} I can finally stock up our buckshot supplies and continue creating blunderbusses and replenish our hochland long rifle stocks.", false), () => !this.HasUpgradeGunShopCondition(1), null, 200, null);
			obj.AddDialogLine("tor_engineer_upgrade_2", "upgradeshop", "upgrade_gunshop_upgrade2_response", TORTextHelper.GetText("tor_engineer_upgrade_2", "For another 500{PRESTIGE_ICON} I can buy parts from which I can create more advanced pistols and rifles. Meinkhopt would be proud of me.", false), () => !this.HasUpgradeGunShopCondition(2) && this.HasUpgradeGunShopCondition(1), null, 200, null);
			obj.AddDialogLine("tor_engineer_upgrade_3", "upgradeshop", "upgrade_gunshop_upgrade3_response", TORTextHelper.GetText("tor_engineer_upgrade_3", "For a final 500{PRESTIGE_ICON} I can finally stock up our gunpowder laboratory, which gives me the opportunity to procure grenades and cannons.", false), () => !this.HasUpgradeGunShopCondition(3) && this.HasUpgradeGunShopCondition(2), null, 200, null);
			obj.AddPlayerLine("tor_engineer_upgrade_agree", "upgrade_gunshop_upgrade1_response", "upgrade_gunshop_upgrade_1_response", TORTextHelper.GetText("tor_engineer_upgrade_agree", "I hope it is worth it. I will support you on this (Spend 500{PRESTIGE_ICON})", false), new ConversationSentence.OnConditionDelegate(MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__HasEnoughPrestige|17_9), delegate
			{
				MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__UpgradeGunShopCondition|17_10(1);
			}, 200, null, null);
			obj.AddPlayerLine("tor_engineer_upgrade_decline", "upgrade_gunshop_upgrade1_response", "upgrade_gunshop_upgrade_decline", TORTextHelper.GetText("tor_engineer_upgrade_decline", "I can't afford such a venture.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_upgrade_1_response", "upgrade_gunshop_upgrade_1_response", "hub", TORTextHelper.GetText("tor_engineer_upgrade_1_response", "May these guns help you succeed in combat. Just do not shoot yourself in the foot with them.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_upgrade_agree_2", "upgrade_gunshop_upgrade2_response", "upgrade_gunshop_upgrade_2_response", TORTextHelper.GetText("tor_engineer_upgrade_agree", "I hope it is worth it. I will support you on this (Spend 500{PRESTIGE_ICON})", false), new ConversationSentence.OnConditionDelegate(MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__HasEnoughPrestige|17_9), delegate
			{
				MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__UpgradeGunShopCondition|17_10(2);
			}, 200, null, null);
			obj.AddPlayerLine("tor_engineer_upgrade_decline_2", "upgrade_gunshop_upgrade2_response", "upgrade_gunshop_upgrade_decline", TORTextHelper.GetText("tor_engineer_upgrade_decline", "I can't afford such a venture.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_upgrade_2_response", "upgrade_gunshop_upgrade_2_response", "hub", TORTextHelper.GetText("tor_engineer_upgrade_2_response", "It is said Meinkhopt checked the clicking sound of every repeater gun he made.", false), null, null, 200, null);
			obj.AddPlayerLine("tor_engineer_upgrade_agree_3", "upgrade_gunshop_upgrade3_response", "upgrade_gunshop_upgrade_3_response", TORTextHelper.GetText("tor_engineer_upgrade_agree", "I hope it is worth it. I will support you on this (Spend 500{PRESTIGE_ICON})", false), new ConversationSentence.OnConditionDelegate(MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__HasEnoughPrestige|17_9), delegate
			{
				MasterEngineerTownBehaviour.<UpgradeGunShopDialog>g__UpgradeGunShopCondition|17_10(3);
			}, 200, null, null);
			obj.AddPlayerLine("tor_engineer_upgrade_decline_3", "upgrade_gunshop_upgrade3_response", "upgrade_gunshop_upgrade_decline", TORTextHelper.GetText("tor_engineer_upgrade_decline", "I can't afford such a venture.", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_upgrade_3_response", "upgrade_gunshop_upgrade_3_response", "hub", TORTextHelper.GetText("tor_engineer_upgrade_3_response", "I love the smell of burning black powder in the morning.", false), null, null, 200, null);
			obj.AddDialogLine("tor_engineer_upgrade_decline_response", "upgrade_gunshop_upgrade_decline", "hub", TORTextHelper.GetText("tor_engineer_upgrade_decline_response", "What a shame. Is there anything else I can do?", false), null, null, 200, null);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000649CC File Offset: 0x00062BCC
		private bool HasUpgradeGunShopCondition(int level)
		{
			string text = "EngineerUpgrade" + level.ToString();
			return Hero.MainHero.HasAttribute(text);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x000649FC File Offset: 0x00062BFC
		private void AddCultistDialogLines(CampaignGameStarter obj)
		{
			obj.AddDialogLine("tor_engineer_quest_cultist_encounter", "start", "cultist_answerplayer", TORTextHelper.GetText("tor_engineer_quest_cultist_encounter", "{ROGUE_ENGINEER_NAME} was right, they sent someone after us! Grab your weapons quickly!", false), new ConversationSentence.OnConditionDelegate(this.cultiststartcondition), null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_encounter_player_0", "cultist_answerplayer", "cultist_answer", TORTextHelper.GetText("tor_engineer_quest_cultist_encounter_player_0", "Woah, hold there, I have merely come for the stolen parts, there is no need for bloodshed. Perhaps an arrangement can be made?", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_encounter_player_1", "cultist_answerplayer", "cultist_answer", TORTextHelper.GetText("tor_engineer_quest_cultist_encounter_player_1", "Lay down your weapons and I may spare your lives.", false), null, null, 200, null, null);
			obj.AddPlayerLine("tor_engineer_quest_cultist_encounter_player_2", "cultist_answerplayer", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_encounter_player_2", "Weapons or no, we will slay you all and take back what you stole!", false), null, null, 200, null, null);
			obj.AddDialogLine("tor_engineer_quest_cultist_encounter_answer", "cultist_answer", "close_window", TORTextHelper.GetText("tor_engineer_quest_cultist_encounter_answer", "You will not trick us! They will serve a greater purpose! You will not take them!", false), null, null, 200, null);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00064B00 File Offset: 0x00062D00
		private void AddRogueEngineerDialogLines(CampaignGameStarter obj)
		{
			obj.AddDialogLine("tor_engineer_quest_rogue_engineer_encounter", "start", "rogueengineer_answerplayer", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_encounter", "So the old fool sent you after us? How did he figure out my plans? It matters not, you will not stand in the way of my creations. You will die here!", false), new ConversationSentence.OnConditionDelegate(this.rogueengineerdialogstartcondition), null, 200, null);
			obj.AddPlayerLine("tor_engineer_quest_rogue_engineer_encounter_player_after_battle_answer", "rogueengineer_playerafterbattle", "close_window", TORTextHelper.GetText("tor_engineer_quest_rogue_engineer_encounter_player_after_battle_answer", "Your schemes end here.", false), null, null, 200, null, null);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00064B78 File Offset: 0x00062D78
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
			MBTextManager.SetTextVariable("PRESTIGE_ICON", CustomResourceManager.GetResourceObject("Prestige").GetCustomResourceIconAsText(false), false);
			MBTextManager.SetTextVariable("ROGUE_ENGINEER_NAME", this.GetRogueEngineerName(), false);
			MBTextManager.SetTextVariable("PLAYERNAME", Hero.MainHero.Name, false);
			this._nuln = Settlement.All.FirstOrDefault((Settlement x) => x.StringId == "town_WI1");
			this.AddEngineerDialogLines(obj);
			this.AddCultistDialogLines(obj);
			this.AddRogueEngineerDialogLines(obj);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00064C14 File Offset: 0x00062E14
		private bool rogueengineerquestinprogress()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isFinalized = this.RunawayPartsQuest.IsFinalized;
				if (isFinalized)
				{
					flag2 = false;
				}
				else
				{
					EngineerQuestStates currentProgress = (EngineerQuestStates)this.RunawayPartsQuest.GetCurrentProgress();
					flag2 = currentProgress == EngineerQuestStates.RogueEngineerhunt || currentProgress == EngineerQuestStates.HandInRogueEngineerHunt;
				}
			}
			return flag2;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00064C64 File Offset: 0x00062E64
		private bool cultistquestinprogress()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isFinalized = this.RunawayPartsQuest.IsFinalized;
				flag2 = !isFinalized && (this.RunawayPartsQuest.GetCurrentProgress() == 0 || this.RunawayPartsQuest.GetCurrentProgress() == 1);
			}
			return flag2;
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00064CB8 File Offset: 0x00062EB8
		private bool quest1failed()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.RunawayPartsQuest.GetCurrentProgress() == 0;
				flag2 = flag3 && this.RunawayPartsQuest.FailState;
			}
			return flag2;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00064CFC File Offset: 0x00062EFC
		private bool quest2failed()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.RunawayPartsQuest.GetCurrentProgress() == 2;
				flag2 = flag3 && this.RunawayPartsQuest.FailState;
			}
			return flag2;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00064D44 File Offset: 0x00062F44
		private bool engineerquestcompletecondition()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isFinalized = this.RunawayPartsQuest.IsFinalized;
				if (isFinalized)
				{
					flag2 = false;
				}
				else
				{
					EngineerQuestStates currentProgress = (EngineerQuestStates)this.RunawayPartsQuest.GetCurrentProgress();
					bool flag3 = currentProgress != EngineerQuestStates.HandInRogueEngineerHunt;
					flag2 = !flag3;
				}
			}
			return flag2;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00064D98 File Offset: 0x00062F98
		private void handing_in_rogueengineer_quest()
		{
			this.RunawayPartsQuest.UpdateProgressOnQuest(EngineerQuestStates.None, true);
			float num = 250f;
			SkillObject gunPowder = TORSkills.GunPowder;
			Hero.MainHero.AddSkillXp(gunPowder, num);
			bool flag = !Hero.MainHero.HasAttribute("AbilityUser");
			if (flag)
			{
				Hero.MainHero.AddAttribute("AbilityUser");
			}
			bool flag2 = !Hero.MainHero.HasAttribute("CanPlaceArtillery");
			if (flag2)
			{
				Hero.MainHero.AddAttribute("CanPlaceArtillery");
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00064E1C File Offset: 0x0006301C
		private bool ReturnSucessfullCultistQuest()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.RunawayPartsQuest.GetCurrentProgress() != 1;
				flag2 = !flag3 && this.RunawayPartsQuest.JournalEntries[1].CurrentProgress == 0;
			}
			return flag2;
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00064E71 File Offset: 0x00063071
		public bool QuestIsInProgress()
		{
			return this.RunawayPartsQuest != null && this.RunawayPartsQuest.GetCurrentProgress() < 3;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00064E8C File Offset: 0x0006308C
		private bool QuestLineDone()
		{
			return this.RunawayPartsQuest != null && this.RunawayPartsQuest.IsFinalized;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00064EA4 File Offset: 0x000630A4
		private void givequestoffer()
		{
			this._gaveQuestOffer = true;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00064EB0 File Offset: 0x000630B0
		private void opengunshopconsequence()
		{
			MasterEngineerTownBehaviour.<>c__DisplayClass32_0 CS$<>8__locals1;
			CS$<>8__locals1.engineerItems = from x in MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
				where x.IsTorItem() && x.Culture != null && x.Culture.StringId == "empire" && (x.StringId.Contains("gun") || x.StringId.Contains("artillery"))
				select x;
			CS$<>8__locals1.firstLevelShopItems = this.HasUpgradeGunShopCondition(1);
			CS$<>8__locals1.secondLevelShopItems = this.HasUpgradeGunShopCondition(2);
			bool flag = this.HasUpgradeGunShopCondition(3);
			CS$<>8__locals1.engineerItems = MasterEngineerTownBehaviour.<opengunshopconsequence>g__FilterGuns|32_1(ref CS$<>8__locals1);
			ItemRoster itemRoster = new ItemRoster();
			List<ItemRosterElement> list = new List<ItemRosterElement>();
			foreach (ItemObject itemObject in CS$<>8__locals1.engineerItems)
			{
				list.Add(new ItemRosterElement(itemObject, MBRandom.RandomInt(1, 5), null));
			}
			itemRoster.Add(list);
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("tor_neutral_weapon_gun_old_rifle");
			bool flag2 = @object != null;
			if (flag2)
			{
				itemRoster.Add(new ItemRosterElement(@object, MBRandom.RandomInt(2, 5), null));
				CS$<>8__locals1.engineerItems.AddItem(@object);
			}
			bool firstLevelShopItems = CS$<>8__locals1.firstLevelShopItems;
			if (firstLevelShopItems)
			{
				ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>("tor_neutral_weapon_ammo_musket_ball_scatter");
				bool flag3 = object2 != null;
				if (flag3)
				{
					itemRoster.Add(new ItemRosterElement(object2, MBRandom.RandomInt(2, 5), null));
				}
				CS$<>8__locals1.engineerItems.AddItem(object2);
			}
			bool secondLevelShopItems = CS$<>8__locals1.secondLevelShopItems;
			if (secondLevelShopItems)
			{
				ItemObject object3 = MBObjectManager.Instance.GetObject<ItemObject>("tor_empire_artillery_mortar_001");
				bool flag4 = object3 != null;
				if (flag4)
				{
					itemRoster.Add(new ItemRosterElement(object3, MBRandom.RandomInt(1, 1), null));
				}
				CS$<>8__locals1.engineerItems.AddItem(object3);
			}
			bool flag5 = flag;
			if (flag5)
			{
				ItemObject object4 = MBObjectManager.Instance.GetObject<ItemObject>("tor_empire_artillery_cannon_001");
				bool flag6 = object4 != null;
				if (flag6)
				{
					itemRoster.Add(new ItemRosterElement(object4, MBRandom.RandomInt(1, 1), null));
				}
				CS$<>8__locals1.engineerItems.AddItem(object4);
				ItemObject object5 = MBObjectManager.Instance.GetObject<ItemObject>("tor_empire_weapon_ammo_grenade");
				bool flag7 = object5 != null;
				if (flag7)
				{
					itemRoster.Add(new ItemRosterElement(object5, MBRandom.RandomInt(2, 5), null));
				}
			}
			ItemObject object6 = MBObjectManager.Instance.GetObject<ItemObject>("tor_neutral_weapon_ammo_musket_ball");
			bool flag8 = object6 != null;
			if (flag8)
			{
				itemRoster.Add(new ItemRosterElement(object6, MBRandom.RandomInt(2, 5), null));
			}
			InventoryScreenHelper.OpenScreenAsTrade(itemRoster, this._nuln.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00065134 File Offset: 0x00063334
		private void cannoncrewrecruitmentconsequence()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_empire_novice_engineer");
			float num = Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(@object, Hero.MainHero, false).ResultNumber * 2f * 10f;
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, (int)num, false);
			MobileParty.MainParty.MemberRoster.AddToCounts(@object, 2, false, 0, 0, true, -1);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000651A8 File Offset: 0x000633A8
		private void ResetQuest()
		{
			this.RunawayPartsQuest.ResetQuestInCurrentState();
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000651B8 File Offset: 0x000633B8
		private void QuestBegin()
		{
			bool flag = this.RunawayPartsQuest != null;
			if (!flag)
			{
				this.RunawayPartsQuest = TORQuestHelper.GetNewEngineerQuest(true);
				this.RunawayPartsQuest.StartQuest();
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000651EE File Offset: 0x000633EE
		private void QuestBeginRogueEngineer()
		{
			this.RunawayPartsQuest.UpdateProgressOnQuest(EngineerQuestStates.None, true);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000651FF File Offset: 0x000633FF
		private void knowledgeoverplayer()
		{
			this._knowsPlayer = true;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00065208 File Offset: 0x00063408
		private bool engineerdialogstartcondition()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null;
			return flag && oneToOneConversationCharacter.HeroObject.IsMasterEngineer();
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00065238 File Offset: 0x00063438
		private bool cultiststartcondition()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.RunawayPartsQuest.IsOngoing;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = Campaign.Current.CurrentConversationContext != ConversationContext.PartyEncounter;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = this.RunawayPartsQuest.CultistQuestIsActive();
						flag2 = flag5 && Campaign.Current.ConversationManager.ConversationParty == this.RunawayPartsQuest.TargetParty;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x000652BC File Offset: 0x000634BC
		private bool rogueengineerdialogstartcondition()
		{
			bool flag = this.RunawayPartsQuest == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.RunawayPartsQuest.IsOngoing;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = Campaign.Current.CurrentConversationContext != ConversationContext.PartyEncounter;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = !this.RunawayPartsQuest.RogueEngineerQuestPartIsActive();
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
							flag2 = oneToOneConversationHero != null && oneToOneConversationHero.Occupation == Occupation.Lord && oneToOneConversationHero.Template != null && oneToOneConversationHero.Template.StringId.Contains(this.RunawayPartsQuest.GetRogueEngineerTemplateID());
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00065364 File Offset: 0x00063564
		private void checkplayerengineerskillrequirements()
		{
			bool flag = Hero.MainHero.GetSkillValue(DefaultSkills.Engineering) >= 0;
			if (flag)
			{
				this._playerIsSkilledEnough = true;
			}
			else
			{
				this._playerIsSkilledEnough = false;
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000653A0 File Offset: 0x000635A0
		private bool UpdateRecruitmentPrices()
		{
			this.setrecruitmentprice();
			return true;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x000653BC File Offset: 0x000635BC
		private void setrecruitmentprice()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_empire_novice_engineer");
			MBTextManager.SetTextVariable("RECRUITMENT_PRICE", ((int)(Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(@object, Hero.MainHero, false).ResultNumber * 2f * 10f)).ToString() + "{GOLD_ICON}", false);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00065428 File Offset: 0x00063628
		private bool playerhasenoughmoney()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_empire_novice_engineer");
			int num = (int)(Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(@object, Hero.MainHero, false).ResultNumber * 2f * 10f);
			return Hero.MainHero.Gold > num;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00065488 File Offset: 0x00063688
		private void OnNewGameStarted(CampaignGameStarter obj)
		{
			foreach (Town town in Town.AllTowns)
			{
				bool flag = town.StringId == "town_comp_WI1";
				if (flag)
				{
					this._nuln = town.Settlement;
					this.CreateEngineer();
				}
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00065504 File Offset: 0x00063704
		private void CreateEngineer()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(this._masterEngineerId);
			bool flag = @object != null;
			if (flag)
			{
				this._masterEngineerHero = HeroCreator.CreateSpecialHero(@object, this._nuln, null, null, 50);
				this._masterEngineerHero.SupporterOf = this._nuln.OwnerClan;
				TextObject name = @object.GetName();
				name.SetTextVariable("FIRSTNAME", this._masterEngineerHero.FirstName);
				this._masterEngineerHero.SetName(name, this._masterEngineerHero.FirstName);
				this._masterEngineerHero.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._masterEngineerHero, this._nuln);
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000655B8 File Offset: 0x000637B8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_gaveQuestOffer", ref this._gaveQuestOffer);
			dataStore.SyncData<bool>("_knowsPlayer", ref this._knowsPlayer);
			dataStore.SyncData<Hero>("_masterEngineerHero", ref this._masterEngineerHero);
			dataStore.SyncData<EngineerQuest>("Engineerquest", ref this.RunawayPartsQuest);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00065854 File Offset: 0x00063A54
		[CompilerGenerated]
		internal static bool <UpgradeGunShopDialog>g__HasEnoughPrestige|17_9()
		{
			float customResourceValue = Hero.MainHero.GetCustomResourceValue("Prestige");
			return customResourceValue >= 500f;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00065884 File Offset: 0x00063A84
		[CompilerGenerated]
		internal static void <UpgradeGunShopDialog>g__UpgradeGunShopCondition|17_10(int level)
		{
			string text = "EngineerUpgrade" + level.ToString();
			bool flag = !Hero.MainHero.HasAttribute(text);
			if (flag)
			{
				Hero.MainHero.AddAttribute(text);
			}
			Hero.MainHero.AddCustomResource("Prestige", -500f);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x000658DC File Offset: 0x00063ADC
		[CompilerGenerated]
		internal static List<ItemObject> <opengunshopconsequence>g__FilterGuns|32_1(ref MasterEngineerTownBehaviour.<>c__DisplayClass32_0 A_0)
		{
			List<ItemObject> list = new List<ItemObject>();
			List<ItemObject> list2 = A_0.engineerItems.ToList<ItemObject>();
			foreach (ItemObject itemObject in list2)
			{
				bool flag = !A_0.firstLevelShopItems;
				if (flag)
				{
					bool flag2 = itemObject.StringId.Contains("longrifle");
					if (flag2)
					{
						continue;
					}
					bool flag3 = itemObject.StringId.Contains("blunderbuss");
					if (flag3)
					{
						continue;
					}
					bool flag4 = itemObject.StringId.Contains("big_musket");
					if (flag4)
					{
						continue;
					}
					bool flag5 = itemObject.StringId.Contains("special_musket");
					if (flag5)
					{
						continue;
					}
				}
				bool flag6 = !A_0.secondLevelShopItems;
				if (flag6)
				{
					bool flag7 = itemObject.StringId.Contains("tor_empire_weapon_gun_handgun_002");
					if (flag7)
					{
						continue;
					}
					bool flag8 = itemObject.StringId.Contains("repeater");
					if (flag8)
					{
						continue;
					}
					bool flag9 = itemObject.StringId.Contains("flintlock_pistol_007");
					if (flag9)
					{
						continue;
					}
				}
				list.Add(itemObject);
			}
			return list;
		}

		// Token: 0x040007ED RID: 2029
		private bool _knowsPlayer;

		// Token: 0x040007EE RID: 2030
		private bool _gaveQuestOffer;

		// Token: 0x040007EF RID: 2031
		private bool _unlockWeaponsTier1;

		// Token: 0x040007F0 RID: 2032
		private bool _explained;

		// Token: 0x040007F1 RID: 2033
		private readonly string _masterEngineerId = "tor_nulnengineernpc_empire";

		// Token: 0x040007F2 RID: 2034
		private Hero _masterEngineerHero = null;

		// Token: 0x040007F3 RID: 2035
		private Settlement _nuln;

		// Token: 0x040007F4 RID: 2036
		private bool _playerIsSkilledEnough;

		// Token: 0x040007F5 RID: 2037
		private EngineerQuest RunawayPartsQuest;

		// Token: 0x040007F6 RID: 2038
		private string questDialogId = "str_quest_tor_engineer";
	}
}
