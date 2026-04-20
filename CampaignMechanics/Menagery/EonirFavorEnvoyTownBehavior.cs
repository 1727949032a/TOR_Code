using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem.SpellBook;
using TOR_Core.AbilitySystem.Spells;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Menagery
{
	// Token: 0x020001F7 RID: 503
	public class EonirFavorEnvoyTownBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001013 RID: 4115 RVA: 0x000942F0 File Offset: 0x000924F0
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.BeforeMissionOpenedEvent.AddNonSerializedListener(this, new Action(this.OnBeforeMissionStart));
			CampaignEvents.OnPrisonerDonatedToSettlementEvent.AddNonSerializedListener(this, new Action<MobileParty, FlattenedTroopRoster, Settlement>(this.OnPrisonersSold));
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00094378 File Offset: 0x00092578
		private void OnPrisonersSold(MobileParty sellingParty, FlattenedTroopRoster flatRosterSold, Settlement receivingSettlement)
		{
			bool isDruchiiEnvoyTrade = this._isDruchiiEnvoyTrade;
			if (isDruchiiEnvoyTrade)
			{
				foreach (FlattenedTroopRosterElement flattenedTroopRosterElement in flatRosterSold)
				{
					bool flag = !flattenedTroopRosterElement.Troop.IsHero;
					if (flag)
					{
						Hero.MainHero.AddCultureSpecificCustomResource((float)flattenedTroopRosterElement.Troop.Tier);
						receivingSettlement.Party.PrisonRoster.RemoveTroop(flattenedTroopRosterElement.Troop, 1, default(UniqueTroopDescriptor), 0);
					}
					bool isHero = flattenedTroopRosterElement.Troop.IsHero;
					if (isHero)
					{
						Hero.MainHero.AddCultureSpecificCustomResource((float)(flattenedTroopRosterElement.Troop.HeroObject.Level / 5 - 1));
						EndCaptivityAction.ApplyByRansom(flattenedTroopRosterElement.Troop.HeroObject, null);
					}
				}
			}
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0009446C File Offset: 0x0009266C
		private void OnGameMenuOpened(MenuCallbackArgs obj)
		{
			this.EnforceEnvoyLocation();
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00094476 File Offset: 0x00092676
		private void OnBeforeMissionStart()
		{
			this.EnforceEnvoyLocation();
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00094480 File Offset: 0x00092680
		private void OnSessionLaunched(CampaignGameStarter obj)
		{
			this.SetTextVariables();
			this.AddDruchiiEnvoyDialogLines(obj);
			this.AddAsurEnvoyDialogLines(obj);
			this.AddEmpireEnvoyDialogLines(obj);
			this.AddSpellsingerEnvoyDialogLines(obj);
			bool flag = this._torLithanel == null;
			if (flag)
			{
				this._torLithanel = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.IsTorLithanel());
			}
			this.PopulateEnvoys();
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00094500 File Offset: 0x00092700
		private void SetTextVariables()
		{
			GameTexts.SetVariable("FAVOR_ICON", CustomResourceManager.GetResourceObject("CouncilFavor").GetCustomResourceIconAsText(false));
			GameTexts.SetVariable("PEACE_COST", this._peaceCost);
			GameTexts.SetVariable("BASE_LORE_COST", this._baseLoreCost);
			GameTexts.SetVariable("ADVANCED_LORE_COST", this._advancedLoreCost);
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0009455C File Offset: 0x0009275C
		private void AddSpellsingerEnvoyDialogLines(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("envoy_foreign", "start", "close_window", TORTextHelper.GetText("eonir_envoy_foreign_text", "You are not part of these people, begone.", false), () => this.EonirEnvoyDialogCondition() && Hero.MainHero.Culture.StringId != "eonir", null, 200, null);
			campaignGameStarter.AddDialogLine("envoy_hub_intro_spellsinger", "start", "spellsinger_envoy_main_hub", TORTextHelper.GetText("eonir_spellsinger_intro_text", "Blessings of Isha upon you, what aid can I bestow?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_world_roots", "spellsinger_envoy_main_hub", "spellsinger_envoy_world_roots", TORTextHelper.GetText("eonir_spellsinger_world_roots_ask_text", "I wish to travel along the roots of the Asrai, can you be my guide?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_troop_refill", "spellsinger_envoy_main_hub", "spellsinger_envoy_troop_refill", TORTextHelper.GetText("eonir_spellsinger_troop_refill_ask_text", "We need the Forestborn, are there any who can come to our aid?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_spellsinger_magic", "spellsinger_envoy_main_hub", "back_to_main_hub_spellsinger", TORTextHelper.GetText("tor_spellsinger_envoy_main_hub_spellsinger_magic", "I wish to study magic our of kin.", false), () => MobileParty.MainParty.HasSpellCasterMember() && Hero.MainHero.Culture.StringId == "eonir" && EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), new ConversationSentence.OnConsequenceDelegate(this.openbookconsequence), 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_spellsinger_lores", "spellsinger_envoy_main_hub", "spellsinger_envoy_spellsinger_lores", TORTextHelper.GetText("spellsinger_envoy_main_hub_spellsinger_lores", "Teach me about the lores of magic.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && this.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnBaseLores|28_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_spellsinger_highmagic", "spellsinger_envoy_main_hub", "spellsinger_envoy_spellsinger_highmagic", TORTextHelper.GetText("spellsinger_envoy_main_hub_spellsinger_highmagic", "I wish to learn High Magic.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && this.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnHighMagic|28_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_spellsinger_darkmagic", "spellsinger_envoy_main_hub", "spellsinger_envoy_spellsinger_darkmagic", TORTextHelper.GetText("spellsinger_envoy_main_hub_spellsinger_darkmagic", "I wish to learn Dark Magic.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnDarkMagic|28_34(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_whyareyouhere", "spellsinger_envoy_main_hub", "spellsinger_envoy_whyareyouhere", TORTextHelper.GetText("eonir_envoy_why_are_you_here_text", "Why are you here?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_main_hub_close", "spellsinger_envoy_main_hub", "close_window", TORTextHelper.GetText("eonir_envoy_close_text", "That will be all, thank you.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_world_roots", "spellsinger_envoy_world_roots", "spellsinger_envoy_world_roots_choice", TORTextHelper.GetText("eonir_spellsinger_world_roots_price_text", "I can, but there is a price. Help our people, and then I will allow you to travel the Worldroots.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_world_roots_choice_1", "spellsinger_envoy_world_roots_choice", "spellsinger_envoy_world_roots_results", TORTextHelper.GetText("eonir_spellsinger_world_roots_accept_text", "Of course, I am willing to help. Now as my guide, please tell me how I can travel along these ancient pathways?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_world_roots_results", "spellsinger_envoy_world_roots_results", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_spellsinger_world_roots_explain_text", "There is an entranceway to the Worldroots here in Laurelorn, first you must find it. Once there, a Spellsinger will help you travel across it but only to Maisontaal in the distant lands of Bretonnia.\n\nWe can go no further, as I am not willing to offend the Asrai. The roots are sacred, it is rare enough for non-Asrai to cross them.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_troop_refill", "spellsinger_envoy_troop_refill", "spellsinger_envoy_troop_refill_choice", TORTextHelper.GetText("eonir_spellsinger_troop_refill_offer_text", "There are many who live as nomads, far from our villages and deep within the woods. It will take time for any messenger to reach them but it can be done. Is this what you desire?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && this.EnoughTimePassedSinceLastEvent("troop_refill", 10), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_troop_refill", "spellsinger_envoy_troop_refill", "spellsinger_envoy_troop_refill_fail_choice", TORTextHelper.GetText("eonir_spellsinger_troop_refill_cooldown_text", "We recently called for the forestborn aid. We should wait longer for another call.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && !this.EnoughTimePassedSinceLastEvent("troop_refill", 10), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_troop_refill_fail_choice", "spellsinger_envoy_troop_refill_fail_choice", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_force_peace_choice_1", "spellsinger_envoy_troop_refill_choice", "spellsinger_envoy_troop_refill_result", TORTextHelper.GetText("eonir_spellsinger_troop_refill_accept_text", "That would be kind. I am sure we will be able to return the favour  one day. I will decide in favor of the Forestborn.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && 200f <= Hero.MainHero.GetCultureSpecificCustomResourceValue(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_force_peace_choice_2", "spellsinger_envoy_troop_refill_choice", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_troop_refill_result", "spellsinger_envoy_troop_refill_result", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_will_see_what_can_do_text", "I will see what I can do.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), new ConversationSentence.OnConsequenceDelegate(this.<AddSpellsingerEnvoyDialogLines>g__RefillVillages|28_38), 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_lores_no_favor", "spellsinger_envoy_spellsinger_lores", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_spellsinger_learn_lore_no_favor_text", "You do not have enough standing with the Council yet. Return when you have earned more favor. ({BASE_LORE_COST}{FAVOR_ICON})", false), new ConversationSentence.OnConditionDelegate(this.<AddSpellsingerEnvoyDialogLines>g__NotEnoughFavorForBaseLore|28_28), null, 210, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_lores", "spellsinger_envoy_spellsinger_lores", "spellsinger_envoy_spellsinger_lores_choice", TORTextHelper.GetText("eonir_spellsinger_learn_lore_offer_text", "I can teach you, but as much as you are ready to do so, I need your word on the Council. ({BASE_LORE_COST}{FAVOR_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_lores_choice_1", "spellsinger_envoy_spellsinger_lores_choice", "spellsinger_envoy_spellsinger_lores_result", TORTextHelper.GetText("eonir_spellsinger_learn_lore_accept_text", "It should not be to your disadvantage. ({BASE_LORE_COST}{FAVOR_ICON})", false), new ConversationSentence.OnConditionDelegate(this.<AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForBaseLore|28_29), new ConversationSentence.OnConsequenceDelegate(this.<AddSpellsingerEnvoyDialogLines>g__LearnBaseLoresPrompt|28_35), 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_lores_choice_2", "spellsinger_envoy_spellsinger_lores_choice", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_lores_result", "spellsinger_envoy_spellsinger_lores_result", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_will_see_what_can_do_text", "I will see what I can do.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_highmagic", "spellsinger_envoy_spellsinger_highmagic", "spellsinger_envoy_spellsinger_highmagic_choice", TORTextHelper.GetText("eonir_spellsinger_learn_highmagic_offer_text", "High Magic is the pinnacle of elven sorcery. It requires great dedication and sacrifice to the Council. ({ADVANCED_LORE_COST}{FAVOR_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_highmagic_choice_1", "spellsinger_envoy_spellsinger_highmagic_choice", "spellsinger_envoy_spellsinger_highmagic_result", TORTextHelper.GetText("eonir_spellsinger_learn_highmagic_accept_text", "I am ready to learn. ({ADVANCED_LORE_COST}{FAVOR_ICON})", false), new ConversationSentence.OnConditionDelegate(this.<AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForHighMagic|28_30), new ConversationSentence.OnConsequenceDelegate(this.<AddSpellsingerEnvoyDialogLines>g__LearnHighMagic|28_36), 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_highmagic_choice_2", "spellsinger_envoy_spellsinger_highmagic_choice", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_highmagic_result", "spellsinger_envoy_spellsinger_highmagic_result", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_spellsinger_learn_highmagic_result_text", "The knowledge of High Magic is now yours.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_darkmagic", "spellsinger_envoy_spellsinger_darkmagic", "spellsinger_envoy_spellsinger_darkmagic_choice", TORTextHelper.GetText("eonir_spellsinger_learn_darkmagic_offer_text", "Dark Magic is forbidden knowledge, dangerous and corrupting. Are you certain you wish to tread this path? ({ADVANCED_LORE_COST}{FAVOR_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_darkmagic_choice_1", "spellsinger_envoy_spellsinger_darkmagic_choice", "spellsinger_envoy_spellsinger_darkmagic_result", TORTextHelper.GetText("eonir_spellsinger_learn_darkmagic_accept_text", "I accept the risks. ({ADVANCED_LORE_COST}{FAVOR_ICON})", false), new ConversationSentence.OnConditionDelegate(this.<AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForDarkMagic|28_31), new ConversationSentence.OnConsequenceDelegate(this.<AddSpellsingerEnvoyDialogLines>g__LearnDarkMagic|28_37), 200, null, null);
			campaignGameStarter.AddPlayerLine("spellsinger_envoy_spellsinger_darkmagic_choice_2", "spellsinger_envoy_spellsinger_darkmagic_choice", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_spellsinger_darkmagic_result", "spellsinger_envoy_spellsinger_darkmagic_result", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_spellsinger_learn_darkmagic_result_text", "The forbidden knowledge is now yours. Use it wisely.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_whyareyouhere", "spellsinger_envoy_whyareyouhere", "envoy_spellsinger_wayh_reaction", TORTextHelper.GetText("eonir_spellsinger_why_here_intro_text", "I am representing a coven of Spellsingers dedicated to the defense of Laurelorn. While the Council is busy with politics, the Faniour, the forest born elves, are endagered by all the threads of the forest.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddPlayerLine("envoy_spellsinger_wayh_reaction_displeased", "envoy_spellsinger_wayh_reaction", "spellsinger_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_spellsinger_why_here_displeased_text", "The forest is beset by destructive beasts and men alike, what then, are you protecting?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_spellsinger_wayh_reaction_undecided", "envoy_spellsinger_wayh_reaction", "spellsinger_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_spellsinger_why_here_undecided_text", "What matters can the Council solve for you? What can you give me in turn?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_spellsinger_wayh_reaction_agreement", "envoy_spellsinger_wayh_reaction", "spellsinger_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_spellsinger_why_here_agreement_text", "The Faniour aswell as the Touriour follow the same people. Your matters, are my matters.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_whyareyouhere_2", "spellsinger_envoy_whyareyouhere_2", "spellsinger_envoy_whyareyouhere_3", TORTextHelper.GetText("eonir_spellsinger_why_here_explain_text", "I am not a man of politics. I am here to stand our case. I know that seemingly the Council, sometimes forgets about us. Thats why I am here, and standing for the forest people. I know that nothing works here, without giving something in return.", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("spellsinger_envoy_whyareyouhere_3", "spellsinger_envoy_whyareyouhere_3", "back_to_main_hub_spellsinger", TORTextHelper.GetText("eonir_spellsinger_why_here_services_text", "Help us with your political power, and I will try to make it worth. I can assist you with some magic, like using the world roots of the Asrai, or can make your influence provide you power over the council. Apart, I can see what i can do for teaching you some magic", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
			campaignGameStarter.AddDialogLine("back_to_main_hub_spellsinger", "back_to_main_hub_spellsinger", "spellsinger_envoy_main_hub", TORTextHelper.GetText("eonir_envoy_anything_else_text", "Is there something else I could do for you?", false), () => EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46(), null, 200, null);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x000950AC File Offset: 0x000932AC
		private bool EnoughTimePassedSinceLastEvent(string id, int days)
		{
			bool flag = !this._latestEnvoyActionsPerformed.ContainsKey(id);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				double num = this._latestEnvoyActionsPerformed[id];
				flag2 = num + (double)days < CampaignTime.Now.ToDays;
			}
			return flag2;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x000950F8 File Offset: 0x000932F8
		private void AddEmpireEnvoyDialogLines(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("envoy_foreign", "start", "close_window", TORTextHelper.GetText("eonir_envoy_foreign_text", "You are not part of these people, begone.", false), () => this.EonirEnvoyDialogCondition() && Hero.MainHero.Culture.StringId != "eonir", null, 200, null);
			campaignGameStarter.AddDialogLine("envoy_missRank", "start", "close_window", TORTextHelper.GetText("eonir_envoy_low_clan_tier_text", "You do not have the privilege to serve the council. You are of no use. (Low Clan Tier).", false), () => this.EonirEnvoyDialogCondition() && EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && !this.HasClanTier2(), null, 200, null);
			campaignGameStarter.AddDialogLine("envoy_hub_intro_empire", "start", "empire_envoy_main_hub", TORTextHelper.GetText("eonir_empire_intro_text", "Is there some way I can be of assistance?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_main_hub_prestige_to_favour", "empire_envoy_main_hub", "empire_envoy_prestige_to_favour", TORTextHelper.GetText("eonir_empire_prestige_to_favor_ask_text", "I bring quality goods to trade and wish to build my reputation amongst the High Council. Are you interested?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && Hero.MainHero.GetCustomResourceValue("Prestige") > 3f, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_main_favour_to_prestige", "empire_envoy_main_hub", "empire_envoy_favour_to_prestige", TORTextHelper.GetText("eonir_empire_favor_to_prestige_ask_text", "I find myself in need of quality goods to trade amongst the nobles of the Empire. Can you supply them?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_main_hub_empire_peace", "empire_envoy_main_hub", "empire_envoy_force_peace", TORTextHelper.GetText("eonir_empire_peace_ask_text", "Our people need to make peace. What does it take to stop the war?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__AllEmpireFactionsAtWar|30_14().Count > 0, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_main_hub_whyareyouhere", "empire_envoy_main_hub", "empire_envoy_whyareyouhere", TORTextHelper.GetText("eonir_envoy_why_are_you_here_text", "Why are you here?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_main_hub_close", "empire_envoy_main_hub", "close_window", TORTextHelper.GetText("eonir_envoy_close_text", "That will be all, thank you.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("empire_envoy_force_peace", "empire_envoy_force_peace", "empire_envoy_force_peace_choice", TORTextHelper.GetText("eonir_empire_peace_offer_text", "The Empire and the Council should make peace. Your people, nor ours, will do this without hesitation. Let us remove that barrier. ({PEACE_COST}{FAVOR_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && this.EnoughTimePassedSinceLastEvent("force_peace", 10), null, 200, null);
			campaignGameStarter.AddDialogLine("empire_envoy_force_peace_failed", "empire_envoy_force_peace", "empire_envoy_force_peace_failed_choice", TORTextHelper.GetText("eonir_empire_peace_cooldown_text", "My political power is limited. We became too demanding, you should ask another time", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_force_peace_failed_choice", "empire_envoy_force_peace_failed_choice", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_force_peace_choice_1", "empire_envoy_force_peace_choice", "empire_envoy_force_peace_choice_result", TORTextHelper.GetText("eonir_envoy_lets_do_this_text", "Let us do this. (Exchange 50 {FAVOR_ICON} for 30 {PRESTIGE_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__AllEmpireFactionsAtWar|30_14().Count > 0 && (float)this._peaceCost <= Hero.MainHero.GetCultureSpecificCustomResourceValue(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_force_peace_choice_2", "empire_envoy_force_peace_choice", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("empire_envoy_force_peace_choice_result", "empire_envoy_force_peace_choice_result", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_envoy_we_will_see_text", "We will see what we can do.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), new ConversationSentence.OnConsequenceDelegate(this.<AddEmpireEnvoyDialogLines>g__ForcePeacePrompt|30_15), 200, null);
			campaignGameStarter.AddDialogLine("empire_envoy_prestige_to_favour", "empire_envoy_prestige_to_favour", "empire_envoy_prestige_to_favour_choice", TORTextHelper.GetText("eonir_empire_prestige_to_favor_offer_text", "Obviously your offering to the empire can benefit the Council.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && Hero.MainHero.GetCustomResourceValue("Prestige") > 0f, null, 200, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_prestige_to_favour_choice_1", "empire_envoy_prestige_to_favour_choice", "empire_envoy_prestige_to_favour_result", TORTextHelper.GetText("eonir_empire_exchange_prestige_to_favor", "Let us do this. (Receive {CONVERTED_FAVOR} {FAVOR_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && this.<AddEmpireEnvoyDialogLines>g__CalculateFavorConversion|30_20(Hero.MainHero.GetCustomResourceValue("Prestige")), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_prestige_to_favour_choice_2", "empire_envoy_prestige_to_favour_choice", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("empire_envoy_prestige_to_favour_result", "empire_envoy_prestige_to_favour_result", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_empire_prestige_to_favor_result_text", "The trade has been completed.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), new ConversationSentence.OnConsequenceDelegate(this.<AddEmpireEnvoyDialogLines>g__ExchangePrestigeToFavor|30_21), 200, null);
			campaignGameStarter.AddDialogLine("empire_envoy_favour_to_prestige", "empire_envoy_favour_to_prestige", "empire_envoy_favour_to_prestige_choice", TORTextHelper.GetText("eonir_empire_favor_to_prestige_offer_text", "I can supply you with quality goods.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_favour_to_prestige_choice_1", "empire_envoy_favour_to_prestige_choice", "empire_envoy_favour_to_prestige_result", TORTextHelper.GetText("eonir_empire_exchange_favor_to_prestige", "Let us do this. (Exchange 50 {FAVOR_ICON} for 30 {PRESTIGE_ICON})", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33() && Hero.MainHero.GetCustomResourceValue("CouncilFavor") >= 50f, null, 200, null, null);
			campaignGameStarter.AddPlayerLine("empire_envoy_favour_to_prestige_choice_2", "empire_envoy_favour_to_prestige_choice", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("empire_envoy_favour_to_prestige_result", "empire_envoy_favour_to_prestige_result", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_empire_glad_to_do_business_text", "Glad to do business with you.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), new ConversationSentence.OnConsequenceDelegate(EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__ExchangeFavorToPrestige|30_26), 200, null);
			campaignGameStarter.AddDialogLine("empire_envoy_whyareyouhere", "empire_envoy_whyareyouhere", "envoy_empire_wayh_reaction", TORTextHelper.GetText("eonir_empire_why_here_intro_text", "As an envoy of Graf Boris Todbringer I represent the interests of Middenland, and to a minor extent that of the Empire as a whole. We wish to maintain peaceful relations with Eonir, built on trust, trade and mutual respect so that we may all benefit.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddPlayerLine("envoy_empire_wayh_reaction_displeased", "envoy_empire_wayh_reaction", "empire_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_empire_why_here_displeased_text", "You encroach upon our lands without heeding what is sacred, yet talk to us about respect? You do not belong here.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_empire_wayh_reaction_undecided", "envoy_empire_wayh_reaction", "empire_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_empire_why_here_undecided_text", "It benefits neither of us to make enemies when they aren't needed, trade and peace can only benefit both our peoples.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_empire_wayh_reaction_agreement", "envoy_empire_wayh_reaction", "empire_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_empire_why_here_agreement_text", "The problems of the empire are shared with the Eonir. We need to fight together side on side, all of our common enemies.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("empire_envoy_whyareyouhere_2", "empire_envoy_whyareyouhere_2", "empire_envoy_whyareyouhere_3", TORTextHelper.GetText("eonir_empire_why_here_explain_text", "We seek only to cooperate, to the mutual benefit of all involved. Conflict between our peoples serves to aid none but our enemies, surely you can agree with me on this.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddDialogLine("empire_envoy_whyareyouhere_3", "empire_envoy_whyareyouhere_3", "back_to_main_hub_empire", TORTextHelper.GetText("eonir_empire_why_here_services_text", "My word carries weight, as does that of our Graf. I can ensure a state of peace and profitable trade between our nations, we may even be able to provide mercenaries should your lands ever be threatened. ...Think on it, we both have much to gain.", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
			campaignGameStarter.AddDialogLine("back_to_main_hub_empire", "back_to_main_hub_empire", "empire_envoy_main_hub", TORTextHelper.GetText("eonir_empire_anything_else_text", "Is there anything else I can help with?", false), () => EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33(), null, 200, null);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0009597C File Offset: 0x00093B7C
		private void AddDruchiiEnvoyDialogLines(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("envoy_foreign", "start", "close_window", TORTextHelper.GetText("eonir_envoy_foreign_text", "You are not part of these people, begone.", false), () => this.EonirEnvoyDialogCondition() && Hero.MainHero.Culture.StringId != "eonir", null, 200, null);
			campaignGameStarter.AddDialogLine("envoy_missRank", "start", "close_window", TORTextHelper.GetText("eonir_envoy_low_clan_tier_text", "You do not have the privilege to serve the council. You are of no use. (Low Clan Tier).", false), () => this.EonirEnvoyDialogCondition() && this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32() && !this.HasClanTier2(), null, 200, null);
			campaignGameStarter.AddDialogLine("envoy_hub_intro_druchii", "start", "druchii_envoy_main_hub", TORTextHelper.GetText("eonir_druchii_intro_text", "Greetings. What brings you to speak with me?", false), () => this.EonirEnvoyDialogCondition() && this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_main_force_war", "druchii_envoy_main_hub", "druchii_envoy_force_war", TORTextHelper.GetText("eonir_druchii_force_war_ask_text", "I wish to discuss matters of war.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_main_hub_prisoners", "druchii_envoy_main_hub", "druchii_envoy_prisoners", TORTextHelper.GetText("eonir_druchii_prisoners_ask_text", "I have prisoners that may interest you.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_main_hub_slaver_tide", "druchii_envoy_main_hub", "druchii_envoy_slaver_tide", TORTextHelper.GetText("eonir_druchii_slaver_tide_ask_text", "Tell me about the slaver tide.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_main_hub_whyareyouhere", "druchii_envoy_main_hub", "druchii_envoy_whyareyouhere", TORTextHelper.GetText("eonir_envoy_why_are_you_here_text", "Why are you here?", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_main_hub_close", "druchii_envoy_main_hub", "close_window", TORTextHelper.GetText("eonir_envoy_close_text", "That will be all, thank you.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_force_war", "druchii_envoy_force_war", "druchii_envoy_force_war_choice", TORTextHelper.GetText("eonir_druchii_force_war_offer_text", "War can be arranged, for a price.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32() && this.EnoughTimePassedSinceLastEvent("force_war", 20), null, 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_force_war_failed", "druchii_envoy_force_war", "druchii_envoy_force_war_failed_choice", TORTextHelper.GetText("eonir_druchii_force_war_cooldown_text", "We have recently stirred enough conflict. Wait some time before asking again.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_force_war_failed_choice", "druchii_envoy_force_war_failed_choice", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_force_war_choice_1", "druchii_envoy_force_war_choice", "druchii_envoy_force_war_choice_result", TORTextHelper.GetText("eonir_envoy_lets_do_this_text", "Let us do this.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32() && (float)(this._druchiiForceWarPriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm)) <= Hero.MainHero.GetCultureSpecificCustomResourceValue(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_force_war_choice_2", "druchii_envoy_force_war_choice", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_force_war_choice_result", "druchii_envoy_force_war_choice_result", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_envoy_we_will_see_text", "We will see what we can do.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), new ConversationSentence.OnConsequenceDelegate(this.<AddDruchiiEnvoyDialogLines>g__ForceWarPrompt|31_16), 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_prisoners", "druchii_envoy_prisoners", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_druchii_prisoners_offer_text", "What a promising trade. This will be credited for your next negotiation with the Witch king. I believe the Council will like this.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), new ConversationSentence.OnConsequenceDelegate(this.<AddDruchiiEnvoyDialogLines>g__ExchangePrisoners|31_15), 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_slaver_tide", "druchii_envoy_slaver_tide", "druchii_envoy_slaver_tide_choice", TORTextHelper.GetText("eonir_druchii_slaver_tide_offer_text", "The slaver tide is a dark elf raiding fleet.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32() && this.EnoughTimePassedSinceLastEvent("slaver_tide", 20), null, 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_slaver_tide_failed", "druchii_envoy_slaver_tide", "druchii_envoy_slaver_tide_failed_choice", TORTextHelper.GetText("eonir_druchii_slaver_tide_cooldown_text", "The slaver tide has recently been called. Wait some time.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_slaver_tide_failed_choice", "druchii_envoy_slaver_tide_failed_choice", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_choice_1", "druchii_envoy_slaver_tide_choice", "druchii_envoy_slaver_tide_choice_result", TORTextHelper.GetText("eonir_druchii_slaver_tide_accept_text", "Call the slaver tide.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32() && (float)(this._druchiiSlaverTidePriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm)) <= Hero.MainHero.GetCultureSpecificCustomResourceValue(), new ConversationSentence.OnConsequenceDelegate(this.<AddDruchiiEnvoyDialogLines>g__SlaverTidePrompt|31_23), 200, null, null);
			campaignGameStarter.AddPlayerLine("druchii_envoy_choice_2", "druchii_envoy_slaver_tide_choice", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_slaver_tide_choice_result", "druchii_envoy_slaver_tide_choice_result", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_druchii_could_see_text", "I could see what can be done.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), new ConversationSentence.OnConsequenceDelegate(this.<AddDruchiiEnvoyDialogLines>g__SlaverTidePrompt|31_23), 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_whyareyouhere", "druchii_envoy_whyareyouhere", "envoy_druchii_wayh_reaction", TORTextHelper.GetText("eonir_druchii_why_here_intro_text", "I speak as an envoy of the rightful ruler of the Asur, and the Black Council. We may not always be aligned in our views but we believe both the Druchii and Eonir have much in common, and much to gain from one another.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddPlayerLine("envoy_druchii_wayh_reaction_displeased", "envoy_druchii_wayh_reaction", "druchii_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_druchii_why_here_displeased_text", "You raid our coasts, enslave our people and yet have the audacity to stand before us, acting as if none of this has taken place!", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_druchii_wayh_reaction_undecided", "envoy_druchii_wayh_reaction", "druchii_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_druchii_why_here_undecided_text", "I am skeptical, you come here with your own ambitions but to what end? How would hearing you speak now, benefit the Eonir?", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddPlayerLine("envoy_druchii_wayh_reaction_agreement", "envoy_druchii_wayh_reaction", "druchii_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_druchii_why_here_agreement_text", "The Asur betrayed us and left us to die, I might not share your every sentiment Druchii, but I know you too suffer from our cousin's boundless arrogance.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_whyareyouhere_2", "druchii_envoy_whyareyouhere_2", "druchii_envoy_whyareyouhere_3", TORTextHelper.GetText("eonir_druchii_why_here_explain_text", "We are not your enemy, the opposite is true. Few share our bond of suffering at the hands of the Asur, few can understand our mutual plight. There are many ways we can coexist and thrive, together. - Join us, we have been scorned by our kin for far too long and this is the best path for our futures combined.", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddDialogLine("druchii_envoy_whyareyouhere_3", "druchii_envoy_whyareyouhere_3", "back_to_main_hub_druchii", TORTextHelper.GetText("eonir_druchii_why_here_services_text", "Your seas will be safe from raids and protected from any foe, the darkest desires of your people will be free of judgement and all we seek is influence over your council. - We merely wish to lessen the gap between our peoples so that we may stand against the Asur together, a sure and just cause, do you not agree?", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
			campaignGameStarter.AddDialogLine("back_to_main_hub_druchii", "back_to_main_hub_druchii", "druchii_envoy_main_hub", TORTextHelper.GetText("eonir_druchii_anything_else_text", "Is there anything else?", false), () => this.<AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32(), null, 200, null);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00096008 File Offset: 0x00094208
		private void openbookconsequence()
		{
			SpellBookState spellBookState = Game.Current.GameStateManager.CreateState<SpellBookState>();
			spellBookState.IsTrainerMode = true;
			spellBookState.TrainerCulture = CharacterObject.OneToOneConversationCharacter.Culture.StringId;
			Game.Current.GameStateManager.PushState(spellBookState, 0);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00096058 File Offset: 0x00094258
		private void AddAsurEnvoyDialogLines(CampaignGameStarter starter)
		{
			starter.AddDialogLine("envoy_foreign", "start", "close_window", TORTextHelper.GetText("eonir_envoy_foreign_text", "You are not part of these people, begone.", false), () => this.EonirEnvoyDialogCondition() && Hero.MainHero.Culture.StringId != "eonir", null, 200, null);
			starter.AddDialogLine("envoy_missRank", "start", "close_window", TORTextHelper.GetText("eonir_envoy_low_clan_tier_text", "You do not have the privilege to serve the council. You are of no use. (Low Clan Tier).", false), () => this.EonirEnvoyDialogCondition() && this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && !this.HasClanTier2(), null, 200, null);
			starter.AddDialogLine("envoy_hub_intro_asur", "start", "asur_envoy_main_hub", TORTextHelper.GetText("eonir_asur_intro_text", "Greetings, kinsman. How may I assist you?", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddPlayerLine("asur_envoy_main_hub_money", "asur_envoy_main_hub", "asur_envoy_money", TORTextHelper.GetText("eonir_asur_money_ask_text", "I wish to discuss trade matters.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_main_hub_troops", "asur_envoy_main_hub", "asur_envoy_troops", TORTextHelper.GetText("eonir_asur_troops_ask_text", "I need warriors from Ulthuan.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_main_hub_diplomacy", "asur_envoy_main_hub", "asur_envoy_diplomacy", TORTextHelper.GetText("eonir_asur_diplomacy_ask_text", "I wish to discuss diplomacy.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_main_hub_whyareyouhere", "asur_envoy_main_hub", "asur_envoy_whyareyouhere", TORTextHelper.GetText("eonir_envoy_why_are_you_here_text", "Why are you here?", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_main_hub_close", "asur_envoy_main_hub", "close_window", TORTextHelper.GetText("eonir_envoy_close_text", "That will be all, thank you.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddDialogLine("asur_envoy_money", "asur_envoy_money", "asur_envoy_money_choice", TORTextHelper.GetText("eonir_asur_money_offer_text", "Trade can be arranged.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && this.EnoughTimePassedSinceLastEvent("asur_money", 5), null, 200, null);
			starter.AddDialogLine("asur_envoy_money_failed", "asur_envoy_money", "asur_envoy_money_failed_choice", TORTextHelper.GetText("eonir_asur_money_cooldown_text", "We have recently conducted trade. Wait some time.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddPlayerLine("asur_envoy_money_failed_choice", "asur_envoy_money_failed_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_money_choice_1", "asur_envoy_money_choice", "back_to_main_hub_asur", "{ASUR_MONEYRETURN1}{GOLD_ICON} for {ASUR_FAVORCOST_MONEY1}{FAVOR_ICON}", () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= (float)this._asurFavorPrice1, delegate
			{
				this.<AddAsurEnvoyDialogLines>g__TransferMoney|33_35(1, this._asurFavorPrice1);
			}, 200, null, null);
			starter.AddPlayerLine("asur_envoy_money_choice_2", "asur_envoy_money_choice", "back_to_main_hub_asur", "{ASUR_MONEYRETURN2}{GOLD_ICON} for {ASUR_FAVORCOST_MONEY2}{FAVOR_ICON}", () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= (float)this._asurFavorPrice2, delegate
			{
				this.<AddAsurEnvoyDialogLines>g__TransferMoney|33_35(10, this._asurFavorPrice2);
			}, 200, null, null);
			starter.AddPlayerLine("asur_envoy_money_choice_3", "asur_envoy_money_choice", "back_to_main_hub_asur", "{ASUR_MONEYRETURN3}{GOLD_ICON} for {ASUR_FAVORCOST_MONEY3}{FAVOR_ICON}", () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= (float)this._asurFavorPrice3, delegate
			{
				this.<AddAsurEnvoyDialogLines>g__TransferMoney|33_35(30, this._asurFavorPrice3);
			}, 200, null, null);
			starter.AddPlayerLine("asur_envoy_money_choice_quit", "asur_envoy_money_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddDialogLine("asur_envoy_troops", "asur_envoy_troops", "asur_envoy_troops_choice", TORTextHelper.GetText("eonir_asur_troops_offer_text", "Warriors can be sent from Ulthuan.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddPlayerLine("asur_envoy_troops_choice_1", "asur_envoy_troops_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_asur_troops_accept_text", "Send the warriors.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 150f, new ConversationSentence.OnConsequenceDelegate(EonirFavorEnvoyTownBehavior.<AddAsurEnvoyDialogLines>g__ShowTroopSelectionScreen|33_37), 200, null, null);
			starter.AddPlayerLine("asur_envoy_troops_choice_2", "asur_envoy_troops_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddDialogLine("asur_envoy_diplomacy", "asur_envoy_diplomacy", "asur_envoy_diplomacy_choice", TORTextHelper.GetText("eonir_asur_diplomacy_offer_text", "Diplomatic arrangements can be made.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && this.EnoughTimePassedSinceLastEvent("asur_diplomacy", 15), null, 200, null);
			starter.AddDialogLine("asur_envoy_diplomacy_failed", "asur_envoy_diplomacy", "asur_envoy_diplomacy_failed_choice", TORTextHelper.GetText("eonir_asur_diplomacy_cooldown_text", "We have recently made diplomatic arrangements. Wait some time.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddPlayerLine("asur_envoy_diplomacy_failed_choice", "asur_envoy_diplomacy_failed_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_envoy_understood_text", "Understood.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("asur_envoy_diplomacy_choice_1", "asur_envoy_diplomacy_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_asur_diplomacy_accept_text", "Make the arrangements.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36() && Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 400f, new ConversationSentence.OnConsequenceDelegate(this.<AddAsurEnvoyDialogLines>g__AsurDiplomacyPrompt|33_38), 200, null, null);
			starter.AddPlayerLine("asur_envoy_diplomacy_choice_2", "asur_envoy_diplomacy_choice", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_envoy_need_to_think_text", "I need to think about this.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddDialogLine("asur_envoy_whyareyouhere", "asur_envoy_whyareyouhere", "envoy_asur_wayh_reaction", TORTextHelper.GetText("eonir_asur_why_here_intro_text", "I am here as a representative of Ulthuan, and to stand as a reminder that the freedom and independence you enjoy is a most gracious gift given by the Pheonix King. A gift that can be rescinded at his discretion.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddPlayerLine("envoy_asur_wayh_reaction_displeased", "envoy_asur_wayh_reaction", "asur_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_asur_why_here_displeased_text", "You abandoned us to die, then tried to take our lands by force. We have survived without Ulthuan until now and will continue to do so. Begone, 'kin'.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("envoy_asur_wayh_reaction_undecided", "envoy_asur_wayh_reaction", "asur_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_asur_why_here_undecided_text", "Be mindful, our willingess to negotiate is not a sign that we have forgotten your transgressions, what do you come here to offer us?", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddPlayerLine("envoy_asur_wayh_reaction_agreement", "envoy_asur_wayh_reaction", "asur_envoy_whyareyouhere_2", TORTextHelper.GetText("eonir_asur_why_here_agreement_text", "We are kin and have been apart for far too long, we seek the help of the Asur and appreciate any that can be offered.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null, null);
			starter.AddDialogLine("asur_envoy_whyareyouhere_2", "asur_envoy_whyareyouhere_2", "asur_envoy_whyareyouhere_3", TORTextHelper.GetText("eonir_asur_why_here_explain_text", "We are willing to offer aid in many forms, as long as it increases our influence within the council.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddDialogLine("asur_envoy_whyareyouhere_3", "asur_envoy_whyareyouhere_3", "back_to_main_hub_asur", TORTextHelper.GetText("eonir_asur_why_here_services_text", "Ulthuan has connections across the Old World, should finances, a good word with an enemy or soldiers to defend your forest be needed, we can provide it. For the agreed price, of course.", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
			starter.AddDialogLine("back_to_main_hub_asur", "back_to_main_hub_asur", "asur_envoy_main_hub", TORTextHelper.GetText("eonir_envoy_anything_else_text", "Is there something else I could do for you?", false), () => this.<AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36(), null, 200, null);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00096744 File Offset: 0x00094944
		private bool HasClanTier2()
		{
			return Clan.PlayerClan.Tier >= 2;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00096768 File Offset: 0x00094968
		private bool EonirEnvoyDialogCondition()
		{
			bool flag = Settlement.CurrentSettlement == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				bool flag3 = oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
				if (flag3)
				{
					bool flag4 = oneToOneConversationCharacter.HeroObject.HasAttribute("AsurEnvoy") || oneToOneConversationCharacter.HeroObject.HasAttribute("EmpireEnvoy") || oneToOneConversationCharacter.HeroObject.HasAttribute("DruchiiEnvoy") || oneToOneConversationCharacter.HeroObject.HasAttribute("SpellsingerEnvoy");
					if (flag4)
					{
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000967F8 File Offset: 0x000949F8
		private void OnNewGameStarted(CampaignGameStarter obj)
		{
			foreach (Settlement settlement in Settlement.All)
			{
				bool flag = settlement.StringId == "town_LL1";
				if (flag)
				{
					this._torLithanel = settlement;
					this.CreateEnvoys();
					break;
				}
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0009686C File Offset: 0x00094A6C
		private void EnforceEnvoyLocation()
		{
			bool flag = this._torLithanel == null;
			if (flag)
			{
				this._torLithanel = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.IsTorLithanel());
			}
			bool flag2 = this.envoys == null || this.envoys.Count == 0;
			if (flag2)
			{
				this.PopulateEnvoys();
			}
			bool flag3 = Settlement.CurrentSettlement == null || Settlement.CurrentSettlement != this._torLithanel;
			if (!flag3)
			{
				bool flag4 = this.envoys == null || this.envoys.Count == 0;
				if (!flag4)
				{
					foreach (Hero hero in this.envoys)
					{
						LocationCharacter locationCharacterOfHero = this._torLithanel.LocationComplex.GetLocationCharacterOfHero(hero);
						Location locationWithId = this._torLithanel.LocationComplex.GetLocationWithId("lordshall");
						Location locationOfCharacter = this._torLithanel.LocationComplex.GetLocationOfCharacter(locationCharacterOfHero);
						bool flag5 = locationCharacterOfHero == null || locationWithId == null || locationOfCharacter == null;
						if (!flag5)
						{
							bool flag6 = locationOfCharacter != locationWithId;
							if (flag6)
							{
								this._torLithanel.LocationComplex.ChangeLocation(locationCharacterOfHero, locationOfCharacter, locationWithId);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000969F0 File Offset: 0x00094BF0
		private void PopulateEnvoys()
		{
			bool flag = this.envoys == null;
			if (flag)
			{
				this.envoys = new List<Hero>();
			}
			else
			{
				this.envoys.Clear();
			}
			this._druchiiEnvoy = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => x.HasAttribute("DruchiiEnvoy"));
			this._asurEnvoy = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => x.HasAttribute("AsurEnvoy"));
			this._empireEnvoy = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => x.HasAttribute("EmpireEnvoy"));
			this._spellsingerEnvoy = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => x.HasAttribute("SpellsingerEnvoy"));
			bool flag2 = this._druchiiEnvoy != null;
			if (flag2)
			{
				this.envoys.Add(this._druchiiEnvoy);
			}
			bool flag3 = this._asurEnvoy != null;
			if (flag3)
			{
				this.envoys.Add(this._asurEnvoy);
			}
			bool flag4 = this._empireEnvoy != null;
			if (flag4)
			{
				this.envoys.Add(this._empireEnvoy);
			}
			bool flag5 = this._spellsingerEnvoy != null;
			if (flag5)
			{
				this.envoys.Add(this._spellsingerEnvoy);
			}
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00096B64 File Offset: 0x00094D64
		private void CreateEnvoys()
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_eonir_druchii_envoy_0");
			CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_eonir_asur_envoy_0");
			CharacterObject object3 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_eonir_empire_envoy_0");
			CharacterObject object4 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_eonir_spellsinger_envoy_0");
			this.envoys = new List<Hero>();
			bool flag = @object != null;
			if (flag)
			{
				this._druchiiEnvoy = HeroCreator.CreateSpecialHero(@object, this._torLithanel, null, null, 50);
				this._druchiiEnvoy.SupporterOf = this._torLithanel.OwnerClan;
				this._druchiiEnvoy.SetName(@object.GetName(), this._druchiiEnvoy.FirstName);
				this._druchiiEnvoy.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._druchiiEnvoy, this._torLithanel);
				this.envoys.Add(this._druchiiEnvoy);
			}
			bool flag2 = object2 != null;
			if (flag2)
			{
				this._asurEnvoy = HeroCreator.CreateSpecialHero(object2, this._torLithanel, null, null, 50);
				this._asurEnvoy.SupporterOf = this._torLithanel.OwnerClan;
				this._asurEnvoy.SetName(object2.GetName(), this._asurEnvoy.FirstName);
				this._asurEnvoy.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._asurEnvoy, this._torLithanel);
				this.envoys.Add(this._asurEnvoy);
			}
			bool flag3 = object3 != null;
			if (flag3)
			{
				this._empireEnvoy = HeroCreator.CreateSpecialHero(object3, this._torLithanel, null, null, 50);
				this._empireEnvoy.SupporterOf = this._torLithanel.OwnerClan;
				this._empireEnvoy.SetName(object3.GetName(), this._empireEnvoy.FirstName);
				this._empireEnvoy.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._empireEnvoy, this._torLithanel);
				this.envoys.Add(this._empireEnvoy);
			}
			bool flag4 = object4 != null;
			if (flag4)
			{
				this._spellsingerEnvoy = HeroCreator.CreateSpecialHero(object4, this._torLithanel, null, null, 50);
				this._spellsingerEnvoy.SupporterOf = this._torLithanel.OwnerClan;
				this._spellsingerEnvoy.SetName(object4.GetName(), this._spellsingerEnvoy.FirstName);
				this._spellsingerEnvoy.CharacterObject.HiddenInEncyclopedia = true;
				HeroHelper.SpawnHeroForTheFirstTime(this._spellsingerEnvoy, this._torLithanel);
				this.envoys.Add(this._spellsingerEnvoy);
			}
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00096DF9 File Offset: 0x00094FF9
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, double>>("_latestEnvoyActionsPerformed", ref this._latestEnvoyActionsPerformed);
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x00096F6C File Offset: 0x0009516C
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__NotEnoughFavorForBaseLore|28_28()
		{
			return EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && (float)this._baseLoreCost > Hero.MainHero.GetCultureSpecificCustomResourceValue();
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x00096F9C File Offset: 0x0009519C
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForBaseLore|28_29()
		{
			return EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && (float)this._baseLoreCost <= Hero.MainHero.GetCultureSpecificCustomResourceValue() && this.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnBaseLores|28_32();
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00096FD4 File Offset: 0x000951D4
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForHighMagic|28_30()
		{
			return EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && (float)this._advancedLoreCost <= Hero.MainHero.GetCultureSpecificCustomResourceValue() && this.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnHighMagic|28_33();
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0009700C File Offset: 0x0009520C
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__HasEnoughFavorForDarkMagic|28_31()
		{
			return EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46() && (float)this._advancedLoreCost <= Hero.MainHero.GetCultureSpecificCustomResourceValue() && EonirFavorEnvoyTownBehavior.<AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnDarkMagic|28_34();
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00097040 File Offset: 0x00095240
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnBaseLores|28_32()
		{
			bool flag = !Hero.MainHero.HasCareer(TORCareers.GreyLord);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.HasAttribute("CareerTier1");
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					foreach (string text in this._baseLores)
					{
						bool flag4 = !Hero.MainHero.HasKnownLore(text);
						if (flag4)
						{
							return true;
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x000970E8 File Offset: 0x000952E8
		[CompilerGenerated]
		private bool <AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnHighMagic|28_33()
		{
			bool flag = !Hero.MainHero.HasCareer(TORCareers.GreyLord);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.HasAttribute("CareerTier2");
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					foreach (string text in this._baseLores)
					{
						bool flag4 = !Hero.MainHero.HasKnownLore(text);
						if (flag4)
						{
							return false;
						}
					}
					flag2 = !Hero.MainHero.HasKnownLore("HighMagic");
				}
			}
			return flag2;
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x000971A0 File Offset: 0x000953A0
		[CompilerGenerated]
		internal static bool <AddSpellsingerEnvoyDialogLines>g__CanGreylordLearnDarkMagic|28_34()
		{
			bool flag = !Hero.MainHero.HasCareer(TORCareers.GreyLord);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.HasAttribute("CareerTier2");
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = !Hero.MainHero.HasKnownLore("HighMagic");
					flag2 = !flag4 && !Hero.MainHero.HasKnownLore("DarkMagic");
				}
			}
			return flag2;
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00097218 File Offset: 0x00095418
		[CompilerGenerated]
		private void <AddSpellsingerEnvoyDialogLines>g__LearnBaseLoresPrompt|28_35()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<LoreObject> list2 = LoreObject.GetAll();
			list2 = list2.WhereQ((LoreObject x) => this._baseLores.Contains(x.ID) && !Hero.MainHero.HasKnownLore(x.ID)).ToList<LoreObject>();
			foreach (LoreObject loreObject in list2)
			{
				list.Add(new InquiryElement(loreObject, loreObject.Name, null, true, TORTextHelper.GetText("eonir_spellsinger_learn_lore_hint_text", "Learn new lore", false)));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("eonir_spellsinger_learn_lore_title_text", "Learn New Lore", false), TORTextHelper.GetText("eonir_spellsinger_learn_lore_description_text", "Select a new lore to learn.", false), list, true, 1, 1, TORTextHelper.GetText("eonir_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("eonir_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.<AddSpellsingerEnvoyDialogLines>g__SelectBaseLore|28_48), null, "", true);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00097344 File Offset: 0x00095544
		[CompilerGenerated]
		private void <AddSpellsingerEnvoyDialogLines>g__SelectBaseLore|28_48(List<InquiryElement> inquiryElements)
		{
			LoreObject loreObject = (LoreObject)inquiryElements[0].Identifier;
			Hero.MainHero.AddKnownLore(loreObject.ID);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)this._baseLoreCost));
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00097388 File Offset: 0x00095588
		[CompilerGenerated]
		private void <AddSpellsingerEnvoyDialogLines>g__LearnHighMagic|28_36()
		{
			Hero.MainHero.AddKnownLore("HighMagic");
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)this._advancedLoreCost));
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x000973AE File Offset: 0x000955AE
		[CompilerGenerated]
		private void <AddSpellsingerEnvoyDialogLines>g__LearnDarkMagic|28_37()
		{
			Hero.MainHero.AddKnownLore("DarkMagic");
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)this._advancedLoreCost));
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x000973D4 File Offset: 0x000955D4
		[CompilerGenerated]
		private void <AddSpellsingerEnvoyDialogLines>g__RefillVillages|28_38()
		{
			foreach (Settlement settlement in Settlement.All.WhereQ((Settlement x) => x.IsVillage && x.Culture.StringId == "eonir"))
			{
				foreach (Hero hero in settlement.Notables)
				{
					CultureObject culture = settlement.Culture;
					for (int i = 0; i < hero.VolunteerTypes.Length; i++)
					{
						bool flag = hero.VolunteerTypes[i] == null;
						if (flag)
						{
							hero.VolunteerTypes[i] = culture.BasicTroop;
						}
					}
				}
			}
			Hero.MainHero.AddCultureSpecificCustomResource(-200f);
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, 200f);
			this._latestEnvoyActionsPerformed.AddOrReplace("troop_refill", CampaignTime.Now.ToDays);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00097518 File Offset: 0x00095718
		[CompilerGenerated]
		internal static bool <AddSpellsingerEnvoyDialogLines>g__IsSpellsingerEnvoy|28_46()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
			return flag && oneToOneConversationCharacter.HeroObject.HasAttribute("SpellsingerEnvoy");
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x000975E0 File Offset: 0x000957E0
		[CompilerGenerated]
		internal static List<Kingdom> <AddEmpireEnvoyDialogLines>g__AllEmpireFactionsAtWar|30_14()
		{
			Kingdom laurelorn = Campaign.Current.Kingdoms.FirstOrDefault((Kingdom x) => x.StringId == "laurelorn");
			return Campaign.Current.Kingdoms.WhereQ((Kingdom x) => !x.IsEliminated && x.Culture.StringId == "empire" && (x.IsAtWarWith(laurelorn) || (Hero.MainHero.IsKingdomLeader && x.IsAtWarWith(Hero.MainHero.Clan.Kingdom)))).ToList<Kingdom>();
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00097650 File Offset: 0x00095850
		[CompilerGenerated]
		private void <AddEmpireEnvoyDialogLines>g__ForcePeacePrompt|30_15()
		{
			EonirFavorEnvoyTownBehavior.<>c__DisplayClass30_1 CS$<>8__locals1 = new EonirFavorEnvoyTownBehavior.<>c__DisplayClass30_1();
			CS$<>8__locals1.<>4__this = this;
			List<InquiryElement> list = new List<InquiryElement>();
			CS$<>8__locals1.laurelorn = Campaign.Current.Kingdoms.FirstOrDefault((Kingdom x) => x.StringId == "laurelorn");
			List<Kingdom> list2 = EonirFavorEnvoyTownBehavior.<AddEmpireEnvoyDialogLines>g__AllEmpireFactionsAtWar|30_14();
			foreach (Kingdom kingdom in list2)
			{
				list.Add(new InquiryElement(kingdom, kingdom.EncyclopediaTitle.ToString(), null, true, TORTextHelper.GetText("eonir_empire_peace_with_hint_text", "Force Peace with", false)));
			}
			bool flag = list.IsEmpty<InquiryElement>();
			if (!flag)
			{
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("eonir_empire_peace_title_text", "Force Peace", false), TORTextHelper.GetText("eonir_empire_peace_description_text", "Force an empire state to be in peace with the eonir", false), list, true, 1, 1, TORTextHelper.GetText("eonir_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("eonir_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(CS$<>8__locals1.<AddEmpireEnvoyDialogLines>g__ForcePeace|38), null, "", true);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000977B0 File Offset: 0x000959B0
		[CompilerGenerated]
		private bool <AddEmpireEnvoyDialogLines>g__CalculateFavorConversion|30_20(float prestige)
		{
			this._empireFavorConvertedFromPrestige = (int)(prestige * 0.5f + prestige * (0.33333334f * ((float)Hero.MainHero.GetSkillValue(DefaultSkills.Charm) / 300f)));
			GameTexts.SetVariable("CONVERTED_FAVOR", this._empireFavorConvertedFromPrestige);
			return this._empireFavorConvertedFromPrestige > 0;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00097814 File Offset: 0x00095A14
		[CompilerGenerated]
		private void <AddEmpireEnvoyDialogLines>g__ExchangePrestigeToFavor|30_21()
		{
			float customResourceValue = Hero.MainHero.GetCustomResourceValue("Prestige");
			Hero.MainHero.AddCultureSpecificCustomResource((float)this._empireFavorConvertedFromPrestige);
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, (float)this._empireFavorConvertedFromPrestige);
			Hero.MainHero.AddCustomResource("Prestige", -customResourceValue);
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0009786D File Offset: 0x00095A6D
		[CompilerGenerated]
		internal static void <AddEmpireEnvoyDialogLines>g__ExchangeFavorToPrestige|30_26()
		{
			Hero.MainHero.AddCustomResource("CouncilFavor", -50f);
			Hero.MainHero.AddCustomResource("Prestige", 30f);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0009789C File Offset: 0x00095A9C
		[CompilerGenerated]
		internal static bool <AddEmpireEnvoyDialogLines>g__IsEmpireEnvoy|30_33()
		{
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
			return flag && oneToOneConversationCharacter.HeroObject.HasAttribute("EmpireEnvoy");
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x000979CC File Offset: 0x00095BCC
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__ExchangePrisoners|31_15()
		{
			this._isDruchiiEnvoyTrade = true;
			PartyScreenHelper.OpenScreenAsDonatePrisoners();
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000979DC File Offset: 0x00095BDC
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__ForceWarPrompt|31_16()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<Kingdom> list2 = Campaign.Current.Kingdoms.WhereQ((Kingdom x) => !x.IsEliminated).ToList<Kingdom>();
			foreach (Kingdom kingdom in list2)
			{
				list.Add(new InquiryElement(kingdom, kingdom.EncyclopediaTitle.ToString(), null, true, TORTextHelper.GetText("eonir_druchii_force_war_hint_text", "Force war between two kingdoms", false)));
			}
			bool flag = list.IsEmpty<InquiryElement>();
			if (!flag)
			{
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("eonir_druchii_force_war_title_text", "Force War", false), TORTextHelper.GetText("eonir_druchii_force_war_description_text", "Select 2 Factions war will emerge between.", false), list, true, 2, 2, TORTextHelper.GetText("eonir_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("eonir_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.<AddDruchiiEnvoyDialogLines>g__ForceWar|31_34), null, "", true);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x00097B04 File Offset: 0x00095D04
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__ForceWar|31_34(List<InquiryElement> inquiryElements)
		{
			Kingdom kingdom = (Kingdom)inquiryElements[0].Identifier;
			Kingdom kingdom2 = (Kingdom)inquiryElements[1].Identifier;
			bool flag = MBRandom.RandomFloat < 0.5f;
			if (flag)
			{
				DeclareWarAction.ApplyByDefault(kingdom, kingdom2);
			}
			else
			{
				DeclareWarAction.ApplyByDefault(kingdom2, kingdom);
			}
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)(this._druchiiForceWarPriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm))));
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, (float)this._druchiiForceWarPriceBase);
			this._latestEnvoyActionsPerformed.AddOrReplace("force_war", CampaignTime.Now.ToDays);
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00097C24 File Offset: 0x00095E24
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__SlaverTidePrompt|31_23()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<Kingdom> list2 = Campaign.Current.Kingdoms.WhereQ((Kingdom x) => !x.IsEliminated && x.IsCoastalKingdom()).ToList<Kingdom>();
			foreach (Kingdom kingdom in list2)
			{
				list.Add(new InquiryElement(kingdom, kingdom.Name.ToString(), null, true, ""));
			}
			MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("eonir_druchii_slaver_tide_title_text", "Choose a kingdom to be swarmed", false), TORTextHelper.GetText("eonir_druchii_slaver_tide_description_text", "Select a kingdom being swarmed by druchii slaver troops.", false), list, true, 1, 1, TORTextHelper.GetText("eonir_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("eonir_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.<AddDruchiiEnvoyDialogLines>g__SwarmKingdomWithDruchii|31_36), null, "", true);
			MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00097D34 File Offset: 0x00095F34
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__SwarmKingdomWithDruchii|31_36(List<InquiryElement> inquiryElements)
		{
			Kingdom kingdom = (Kingdom)inquiryElements[0].Identifier;
			Settlement settlement = Campaign.Current.Settlements.FirstOrDefaultQ((Settlement x) => x.StringId == "darkelf_camp_01");
			SlaverCampComponent slaverCampComponent = (SlaverCampComponent)settlement.SettlementComponent;
			int num = 6;
			int num2 = 0;
			bool flag = slaverCampComponent != null;
			if (flag)
			{
				foreach (Settlement settlement2 in kingdom.Settlements)
				{
					bool flag2 = num2 >= num;
					if (flag2)
					{
						break;
					}
					bool flag3 = !settlement2.IsVillage || settlement2.IsRaided || settlement2.IsUnderRaid;
					if (!flag3)
					{
						bool flag4 = MBRandom.RandomFloat < 0.25f;
						if (flag4)
						{
							MobileParty mobileParty;
							slaverCampComponent.SpawnNewParty(out mobileParty, settlement2);
							MobileParty mobileParty2;
							slaverCampComponent.SpawnNewParty(out mobileParty2, settlement2);
							TroopRoster troopRoster = mobileParty.MemberRoster.CloneRosterData();
							mobileParty.Position = NavigationHelper.FindReachablePointAroundPosition(settlement2.GatePosition, MobileParty.NavigationType.Default, 20f, 0f, false);
							mobileParty2.Position = NavigationHelper.FindReachablePointAroundPosition(settlement2.GatePosition, MobileParty.NavigationType.Default, 20f, 0f, false);
							mobileParty.MemberRoster.Add(troopRoster);
							mobileParty2.MemberRoster.Add(troopRoster);
							num2 += 2;
						}
						else
						{
							MobileParty mobileParty3;
							slaverCampComponent.SpawnNewParty(out mobileParty3, settlement2);
							num2++;
							mobileParty3.Position = NavigationHelper.FindReachablePointAroundPosition(settlement2.GatePosition, MobileParty.NavigationType.Default, 20f, 0f, false);
							TroopRoster troopRoster2 = mobileParty3.MemberRoster.CloneRosterData();
							mobileParty3.MemberRoster.Add(troopRoster2);
						}
					}
				}
			}
			DeclareWarAction.ApplyByDefault(settlement.OwnerClan, kingdom);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)(this._druchiiSlaverTidePriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm))));
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, (float)this._druchiiSlaverTidePriceBase);
			this._latestEnvoyActionsPerformed.AddOrReplace("slaver_tide", CampaignTime.Now.ToDays);
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00097FC0 File Offset: 0x000961C0
		[CompilerGenerated]
		private void <AddDruchiiEnvoyDialogLines>g__setDruchiiPrices|31_31()
		{
			GameTexts.SetVariable("FORCEWAR_PRICE", this._druchiiForceWarPriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm));
			GameTexts.SetVariable("SLAVERTIDE_PRICE", this._druchiiSlaverTidePriceBase - Hero.MainHero.GetSkillValue(DefaultSkills.Charm));
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00098010 File Offset: 0x00096210
		[CompilerGenerated]
		private bool <AddDruchiiEnvoyDialogLines>g__IsDruchiiEnvoy|31_32()
		{
			this._isDruchiiEnvoyTrade = false;
			this.<AddDruchiiEnvoyDialogLines>g__setDruchiiPrices|31_31();
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
			return flag && oneToOneConversationCharacter.HeroObject.HasAttribute("DruchiiEnvoy");
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00098258 File Offset: 0x00096458
		[CompilerGenerated]
		private void <AddAsurEnvoyDialogLines>g__SetupPrices|33_33()
		{
			GameTexts.SetVariable("ASUR_MONEYRETURN1", EonirFavorEnvoyTownBehavior.<AddAsurEnvoyDialogLines>g__CalculateBasePrice|33_34());
			GameTexts.SetVariable("ASUR_MONEYRETURN2", EonirFavorEnvoyTownBehavior.<AddAsurEnvoyDialogLines>g__CalculateBasePrice|33_34() * 10);
			GameTexts.SetVariable("ASUR_MONEYRETURN3", EonirFavorEnvoyTownBehavior.<AddAsurEnvoyDialogLines>g__CalculateBasePrice|33_34() * 30);
			GameTexts.SetVariable("ASUR_FAVORCOST_MONEY1", this._asurFavorPrice1);
			GameTexts.SetVariable("ASUR_FAVORCOST_MONEY2", this._asurFavorPrice2);
			GameTexts.SetVariable("ASUR_FAVORCOST_MONEY3", this._asurFavorPrice3);
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000982D0 File Offset: 0x000964D0
		[CompilerGenerated]
		internal static int <AddAsurEnvoyDialogLines>g__CalculateBasePrice|33_34()
		{
			int num = 1000;
			int skillValue = Hero.MainHero.GetSkillValue(DefaultSkills.Charm);
			return num + (int)((float)num * ((float)skillValue / 100f));
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00098308 File Offset: 0x00096508
		[CompilerGenerated]
		private void <AddAsurEnvoyDialogLines>g__TransferMoney|33_35(int factor, int favorPrice)
		{
			int num = EonirFavorEnvoyTownBehavior.<AddAsurEnvoyDialogLines>g__CalculateBasePrice|33_34();
			int num2 = num * factor;
			Hero.MainHero.ChangeHeroGold(num2);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)favorPrice));
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, (float)favorPrice);
			this._latestEnvoyActionsPerformed.AddOrReplace("asur_money", CampaignTime.Now.ToDays);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0009836C File Offset: 0x0009656C
		[CompilerGenerated]
		private bool <AddAsurEnvoyDialogLines>g__IsAsurianEnvoy|33_36()
		{
			this.<AddAsurEnvoyDialogLines>g__SetupPrices|33_33();
			CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
			bool flag = oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero;
			return flag && oneToOneConversationCharacter.HeroObject.HasAttribute("AsurEnvoy");
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000983B0 File Offset: 0x000965B0
		[CompilerGenerated]
		internal static void <AddAsurEnvoyDialogLines>g__ShowTroopSelectionScreen|33_37()
		{
			EonirFavorEnvoyTownBehavior.<>c__DisplayClass33_0 CS$<>8__locals1 = new EonirFavorEnvoyTownBehavior.<>c__DisplayClass33_0();
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_he_seaelf_militia");
			float num = Mathf.Min((float)Hero.MainHero.GetSkillValue(DefaultSkills.Charm), 300f);
			bool flag = false;
			CS$<>8__locals1.count = 3;
			while (!flag && CS$<>8__locals1.count < 25)
			{
				bool flag2 = MBRandom.RandomFloat < (num - 10f) / 300f;
				if (flag2)
				{
					int count = CS$<>8__locals1.count;
					CS$<>8__locals1.count = count + 1;
				}
				else
				{
					flag = true;
				}
			}
			CharacterObject characterObject = @object;
			for (int i = 0; i < CS$<>8__locals1.count; i++)
			{
				bool flag3 = false;
				while (!flag3)
				{
					bool flag4 = characterObject.UpgradeTargets == null || characterObject.UpgradeTargets.Length == 0;
					if (flag4)
					{
						bool flag5 = MBRandom.RandomFloat < (num - 250f) / 300f;
						if (flag5)
						{
							characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_he_white_lion_chrace");
						}
						break;
					}
					bool flag6 = MBRandom.RandomFloat < (num - 100f) / 300f;
					if (flag6)
					{
						characterObject = characterObject.UpgradeTargets.GetRandomElement<CharacterObject>();
					}
					else
					{
						flag3 = true;
					}
				}
				troopRoster.AddToCounts(characterObject, 1, false, 0, 0, true, -1);
			}
			PartyScreenHelper.OpenScreenAsReceiveTroops(troopRoster, TORTextHelper.GetTextObject("eonir_asur_troops_title_text", "Asur support", false), new PartyScreenClosedDelegate(CS$<>8__locals1.<AddAsurEnvoyDialogLines>g__OnscreenClosed|39));
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x00098544 File Offset: 0x00096744
		[CompilerGenerated]
		private void <AddAsurEnvoyDialogLines>g__AsurDiplomacyPrompt|33_38()
		{
			List<InquiryElement> list = new List<InquiryElement>();
			List<Kingdom> list2 = Campaign.Current.Kingdoms.WhereQ((Kingdom X) => X.Culture.StringId == "vlandia" || X.Culture.StringId == "empire").ToList<Kingdom>();
			foreach (Kingdom kingdom in list2)
			{
				list.Add(new InquiryElement(kingdom, kingdom.EncyclopediaTitle.ToString(), null, true, TORTextHelper.GetText("eonir_asur_diplomacy_hint_text", "Improve relationship", false)));
			}
			bool flag = list.IsEmpty<InquiryElement>();
			if (!flag)
			{
				MultiSelectionInquiryData multiSelectionInquiryData = new MultiSelectionInquiryData(TORTextHelper.GetText("eonir_asur_diplomacy_title_text", "Improve Relationship with one faction", false), TORTextHelper.GetText("eonir_asur_diplomacy_description_text", "Choose a faction, the relation of you will improve by 15, and the eonir faction aswell.", false), list, true, 1, 1, TORTextHelper.GetText("eonir_inquiry_confirm_text", "Confirm", false), TORTextHelper.GetText("eonir_inquiry_cancel_text", "Cancel", false), new Action<List<InquiryElement>>(this.<AddAsurEnvoyDialogLines>g__AddRelationship|33_41), null, "", true);
				MBInformationManager.ShowMultiSelectionInquiry(multiSelectionInquiryData, true, false);
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0009866C File Offset: 0x0009686C
		[CompilerGenerated]
		private void <AddAsurEnvoyDialogLines>g__AddRelationship|33_41(List<InquiryElement> inquiryElements)
		{
			MBReadOnlyList<Clan> clans = Hero.MainHero.CurrentSettlement.OwnerClan.Kingdom.Clans;
			Kingdom kingdom = (Kingdom)inquiryElements[0].Identifier;
			int num = Hero.MainHero.GetSkillValue(DefaultSkills.Charm) / 20;
			float num2 = (float)Hero.MainHero.GetSkillValue(DefaultSkills.Charm) / 300f;
			foreach (Hero hero in kingdom.Heroes)
			{
				foreach (Clan clan in clans)
				{
					bool flag = MBRandom.RandomFloat < num2;
					if (flag)
					{
						ChangeRelationAction.ApplyRelationChangeBetweenHeroes(clan.Leader, hero, 15 + num, false);
					}
				}
			}
			Hero.MainHero.AddCultureSpecificCustomResource(-400f);
			Hero.MainHero.AddSkillXp(DefaultSkills.Charm, 400f);
			this._latestEnvoyActionsPerformed.AddOrReplace("asur_diplomacy", CampaignTime.Now.ToDays);
		}

		// Token: 0x040009C6 RID: 2502
		private const string _druchiiEnvoyId = "tor_eonir_druchii_envoy_0";

		// Token: 0x040009C7 RID: 2503
		private const string _asurEnvoyId = "tor_eonir_asur_envoy_0";

		// Token: 0x040009C8 RID: 2504
		private const string _empireEnvoyId = "tor_eonir_empire_envoy_0";

		// Token: 0x040009C9 RID: 2505
		private const string _spellsingerEnvoyId = "tor_eonir_spellsinger_envoy_0";

		// Token: 0x040009CA RID: 2506
		private int _asurFavorPrice1 = 100;

		// Token: 0x040009CB RID: 2507
		private int _asurFavorPrice2 = 500;

		// Token: 0x040009CC RID: 2508
		private int _asurFavorPrice3 = 1000;

		// Token: 0x040009CD RID: 2509
		private bool _isDruchiiEnvoyTrade;

		// Token: 0x040009CE RID: 2510
		private int _druchiiForceWarPriceBase = 750;

		// Token: 0x040009CF RID: 2511
		private int _druchiiSlaverTidePriceBase = 1000;

		// Token: 0x040009D0 RID: 2512
		private int _empireFavorConvertedFromPrestige = 0;

		// Token: 0x040009D1 RID: 2513
		private int _peaceCost = 750;

		// Token: 0x040009D2 RID: 2514
		private int _baseLoreCost = 500;

		// Token: 0x040009D3 RID: 2515
		private int _advancedLoreCost = 1000;

		// Token: 0x040009D4 RID: 2516
		private Hero _druchiiEnvoy;

		// Token: 0x040009D5 RID: 2517
		private Hero _asurEnvoy;

		// Token: 0x040009D6 RID: 2518
		private Hero _empireEnvoy;

		// Token: 0x040009D7 RID: 2519
		private Hero _spellsingerEnvoy;

		// Token: 0x040009D8 RID: 2520
		private List<Hero> envoys;

		// Token: 0x040009D9 RID: 2521
		private Settlement _torLithanel;

		// Token: 0x040009DA RID: 2522
		private List<string> _baseLores = new List<string> { "LoreOfFire", "LoreOfMetal", "LoreOfLife", "LoreOfBeasts", "LoreOfLight", "LoreOfHeavens", "LoreOfDeath" };

		// Token: 0x040009DB RID: 2523
		[SaveableField(0)]
		private Dictionary<string, double> _latestEnvoyActionsPerformed = new Dictionary<string, double>();
	}
}
