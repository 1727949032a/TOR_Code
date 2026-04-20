using System;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CustomDialogs
{
	// Token: 0x02000201 RID: 513
	public class TORCompanionDialogBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001169 RID: 4457 RVA: 0x0009FBD3 File Offset: 0x0009DDD3
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0009FBEE File Offset: 0x0009DDEE
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.RemovePlayerLinesForCompanionHiring();
			this.AddTORCompanionDialogs(campaignGameStarter);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0009FC00 File Offset: 0x0009DE00
		private void RemovePlayerLinesForCompanionHiring()
		{
			Campaign campaign = Campaign.Current;
			ConversationManager conversationManager = ((campaign != null) ? campaign.ConversationManager : null);
			bool flag = conversationManager == null;
			if (!flag)
			{
				int num = 0;
				string[] array = new string[] { "main_option_faction_hire" };
				foreach (string text in array)
				{
					num += conversationManager.RemoveDialogLineById(text);
				}
				TORCommon.Log(string.Format("Removed {0} vanilla companion player dialog line(s)", num), LogLevel.Info);
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0009FC84 File Offset: 0x0009DE84
		private void AddTORCompanionDialogs(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("tor_wanderer_race_incompatible", "start", "close_window", "{=!}{TOR_BEGONE_TEXT}", () => this.TORWandererMeetCondition() && this.TORWandererRaceIncompatibleCondition(), null, 220, null);
			campaignGameStarter.AddDialogLine("start_wanderer_unmet", "start", "tor_wanderer_meet_player_response", "{=!}{TOR_INTRO_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORWandererMeetCondition), null, 200, null);
			campaignGameStarter.AddPlayerLine("tor_wanderer_meet_player_response1", "tor_wanderer_meet_player_response", "tor_wanderer_preintroduction", "{=!}{TOR_PLAYER_TELL_ME_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORWandererPlayerResponseCondition), null, 100, null, null);
			campaignGameStarter.AddPlayerLine("tor_wanderer_meet_player_response2", "tor_wanderer_meet_player_response", "tor_wanderer_introduction_d", "{=!}{TOR_PLAYER_SKIP_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORWandererPlayerResponseCondition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_prebackstory", "tor_wanderer_preintroduction", "tor_wanderer_introduction_a", "{=!}{WANDERER_PREBACKSTORY}", new ConversationSentence.OnConditionDelegate(this.TORWandererPrebackstoryCondition), null, 100, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_introduction_a", "tor_wanderer_introduction_a", "tor_wanderer_introduction_b", "{=!}{WANDERER_BACKSTORY_A}", new ConversationSentence.OnConditionDelegate(this.TORWandererBackstoryCondition), null, 100, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_introduction_b", "tor_wanderer_introduction_b", "tor_wanderer_introduction_c", "{=!}{WANDERER_BACKSTORY_B}", null, null, 100, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_introduction_c", "tor_wanderer_introduction_c", "tor_wanderer_player_reaction", "{=!}{WANDERER_BACKSTORY_C}", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("tor_wanderer_player_response1_2", "tor_wanderer_player_reaction", "tor_wanderer_introduction_d", "{=!}{BACKSTORY_RESPONSE_1}", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("tor_wanderer_player_response2_2", "tor_wanderer_player_reaction", "tor_wanderer_introduction_d", "{=!}{BACKSTORY_RESPONSE_2}", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_introduction_d", "tor_wanderer_introduction_d", "tor_companion_hire_options", "{=!}{WANDERER_BACKSTORY_D}", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("tor_companion_hire_option", "tor_companion_hire_options", "tor_companion_hire", "{=!}{TOR_HIRE_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORCompanionHireWithTextCondition), null, 100, new ConversationSentence.OnClickableConditionDelegate(this.TORCompanionHireClickable), null);
			campaignGameStarter.AddPlayerLine("tor_companion_leave_option", "tor_companion_hire_options", "close_window", "{=!}{TOR_COMPANION_LEAVE_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORCompanionLeaveWithTextCondition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("tor_companion_hire", "tor_companion_hire", "tor_player_companion_hire_response", "{=!}{TOR_HIRE_PAYMENT_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORCompanionHireGoldCondition), null, 100, null);
			campaignGameStarter.AddPlayerLine("tor_player_companion_hire_response_1", "tor_player_companion_hire_response", "close_window", "{=!}{TOR_HIRE_ACCEPT_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORCompanionHireOnCondition), new ConversationSentence.OnConsequenceDelegate(this.TORCompanionHireOnConsequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("tor_player_companion_hire_response_2", "tor_player_companion_hire_response", "lord_pretalk", "{=!}{TOR_HIRE_DECLINE_TEXT}", new ConversationSentence.OnConditionDelegate(this.TORCompanionHireOnCondition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("tor_wanderer_leave", "hero_leave", "close_window", TORTextHelper.GetText("tor_wanderer_leave", "Safe travels, stranger.", false), new ConversationSentence.OnConditionDelegate(this.TORWandererLeaveCondition), null, 200, null);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0009FF68 File Offset: 0x0009E168
		private bool TORWandererCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			return oneToOneConversationHero != null && oneToOneConversationHero.IsWanderer;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0009FF8C File Offset: 0x0009E18C
		private bool TORWandererMeetCondition()
		{
			bool flag = !this.TORWandererCondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = Hero.OneToOneConversationHero.HeroState == Hero.CharacterStates.Prisoner;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = Hero.OneToOneConversationHero.PartyBelongedTo != null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = Hero.OneToOneConversationHero.Clan == Hero.MainHero.Clan;
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
							CharacterObject template = oneToOneConversationHero.Template;
							string text = ((template != null) ? template.StringId : null);
							bool flag6 = string.IsNullOrEmpty(text);
							if (flag6)
							{
								flag2 = false;
							}
							else
							{
								TextObject textObject = TORTextHelper.GetTextObject("tor_hire_companion_introduction", text, "What can I do for you?", true);
								MBTextManager.SetTextVariable("TOR_INTRO_TEXT", textObject, false);
								flag2 = true;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000A0054 File Offset: 0x0009E254
		private bool TORWandererRaceIncompatibleCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			CharacterObject template = oneToOneConversationHero.Template;
			string text = ((template != null) ? template.StringId : null);
			bool flag = string.IsNullOrEmpty(text);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				TORHiringCompatibilityModel hiringCompatibilityModel = Campaign.Current.Models.GetHiringCompatibilityModel();
				bool flag3 = hiringCompatibilityModel == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = hiringCompatibilityModel.CanPlayerHireWanderer(Hero.MainHero, oneToOneConversationHero);
					bool flag5 = !flag4;
					if (flag5)
					{
						TextObject textObject = TORTextHelper.GetTextObject("tor_hire_companion_begone", text, "Begone. I have no business with your kind.", true);
						MBTextManager.SetTextVariable("TOR_BEGONE_TEXT", textObject, false);
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000A00F0 File Offset: 0x0009E2F0
		private bool TORWandererPlayerResponseCondition()
		{
			bool flag = !this.TORWandererCondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
				CharacterObject template = oneToOneConversationHero.Template;
				string text = ((template != null) ? template.StringId : null);
				bool flag3 = string.IsNullOrEmpty(text);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_hire_companion_tell_me_p", text, "My name is {PLAYER.NAME}, {?CONVERSATION_NPC.GENDER}madam{?}sir{\\?}. Tell me about yourself.", true);
					MBTextManager.SetTextVariable("TOR_PLAYER_TELL_ME_TEXT", textObject.ToString(), false);
					TextObject textObject2 = TORTextHelper.GetTextObject("tor_hire_companion_skip_p", text, "I'm {PLAYER.NAME}. Let's skip the pleasantries and get right to business.", true);
					MBTextManager.SetTextVariable("TOR_PLAYER_SKIP_TEXT", textObject2.ToString(), false);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000A018C File Offset: 0x0009E38C
		private bool TORWandererPrebackstoryCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			string text;
			if (oneToOneConversationHero == null)
			{
				text = null;
			}
			else
			{
				CharacterObject template = oneToOneConversationHero.Template;
				text = ((template != null) ? template.StringId : null);
			}
			string text2 = text;
			TextObject textObject = ((!string.IsNullOrEmpty(text2)) ? TORTextHelper.GetTextObject("tor_prebackstory", text2, "", true) : TextObject.GetEmpty());
			bool flag = string.IsNullOrEmpty((textObject != null) ? textObject.ToString() : null);
			if (flag)
			{
				textObject = GameTexts.FindText("spc_prebackstory_generic", null);
			}
			MBTextManager.SetTextVariable("WANDERER_PREBACKSTORY", textObject, false);
			return true;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x000A0214 File Offset: 0x0009E414
		private bool TORWandererBackstoryCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null || !oneToOneConversationHero.IsWanderer;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				StringHelpers.SetCharacterProperties("CONVERSATION_CHARACTER", oneToOneConversationHero.CharacterObject, null, false);
				CharacterObject template = oneToOneConversationHero.Template;
				string text = ((template != null) ? template.StringId : null);
				bool flag3 = string.IsNullOrEmpty(text);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					MBTextManager.SetTextVariable("IMPERIALCAPITAL", new TextObject("Altdorf", null), false);
					MBTextManager.SetTextVariable("WANDERER_BACKSTORY_A", TORTextHelper.GetTextObject("tor_backstory_a", text, "Backstory A", true), false);
					MBTextManager.SetTextVariable("WANDERER_BACKSTORY_B", TORTextHelper.GetTextObject("tor_backstory_b", text, "Backstory B", true), false);
					MBTextManager.SetTextVariable("WANDERER_BACKSTORY_C", TORTextHelper.GetTextObject("tor_backstory_c", text, "Backstory C", true), false);
					MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_1", TORTextHelper.GetTextObject("tor_response_1", text, "Response 1", true), false);
					MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_2", TORTextHelper.GetTextObject("tor_response_2", text, "Response 2", true), false);
					MBTextManager.SetTextVariable("WANDERER_BACKSTORY_D", TORTextHelper.GetTextObject("tor_backstory_d", text, "Backstory D", true), false);
					StringHelpers.SetCharacterProperties("MET_WANDERER", oneToOneConversationHero.CharacterObject, null, false);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x000A0358 File Offset: 0x0009E558
		private bool TORCompanionHireWithTextCondition()
		{
			bool flag = !this.TORCompanionHireCondition();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
				bool flag3 = oneToOneConversationHero == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					CharacterObject template = oneToOneConversationHero.Template;
					string text = ((template != null) ? template.StringId : null);
					bool flag4 = string.IsNullOrEmpty(text);
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						TextObject textObject = TORTextHelper.GetTextObject("tor_hire_companion_p", text, "I am interested in your skills.", true);
						MBTextManager.SetTextVariable("TOR_HIRE_TEXT", textObject, false);
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000A03D8 File Offset: 0x0009E5D8
		private bool TORCompanionLeaveWithTextCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null || !oneToOneConversationHero.IsWanderer;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CharacterObject template = oneToOneConversationHero.Template;
				string text = ((template != null) ? template.StringId : null);
				bool flag3 = string.IsNullOrEmpty(text);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_companion_leave_p", text, "Farewell for now.", true);
					MBTextManager.SetTextVariable("TOR_COMPANION_LEAVE_TEXT", textObject, false);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000A0450 File Offset: 0x0009E650
		private bool TORCompanionHireCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !oneToOneConversationHero.IsWanderer;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = oneToOneConversationHero.CompanionOf != null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = Clan.PlayerClan.CompanionLimit <= Clan.PlayerClan.Companions.Count;
						flag2 = !flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x000A04C4 File Offset: 0x0009E6C4
		private bool TORCompanionHireClickable(out TextObject explanation)
		{
			explanation = TextObject.GetEmpty();
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = Clan.PlayerClan.CompanionLimit <= Clan.PlayerClan.Companions.Count;
			bool flag2;
			if (flag)
			{
				explanation = new TextObject("{=tor_companion_limit}You have reached your companion limit.", null);
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000A0518 File Offset: 0x0009E718
		private bool TORCompanionHireGoldCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int companionHiringPrice = Campaign.Current.Models.CompanionHiringPriceCalculationModel.GetCompanionHiringPrice(oneToOneConversationHero);
				MBTextManager.SetTextVariable("GOLD_AMOUNT", companionHiringPrice);
				CharacterObject template = oneToOneConversationHero.Template;
				string text = ((template != null) ? template.StringId : null);
				bool flag3 = string.IsNullOrEmpty(text);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_hire_companion_payment", text, "I could be persuaded to join you. My fee is {GOLD_AMOUNT}{GOLD_ICON}.", true);
					MBTextManager.SetTextVariable("TOR_HIRE_PAYMENT_TEXT", textObject, false);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000A05A8 File Offset: 0x0009E7A8
		private bool TORCompanionHireOnCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int companionHiringPrice = Campaign.Current.Models.CompanionHiringPriceCalculationModel.GetCompanionHiringPrice(oneToOneConversationHero);
				GameTexts.SetVariable("STR1", companionHiringPrice);
				GameTexts.SetVariable("STR2", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"8\">");
				MBTextManager.SetTextVariable("GOLD_AMOUNT", GameTexts.FindText("str_STR1_STR2", null), false);
				CharacterObject template = oneToOneConversationHero.Template;
				string text = ((template != null) ? template.StringId : null);
				bool flag3 = !string.IsNullOrEmpty(text);
				if (flag3)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_hire_accept_p", text, "Right... {GOLD_AMOUNT} Here you are.", true);
					MBTextManager.SetTextVariable("TOR_HIRE_ACCEPT_TEXT", textObject, false);
					TextObject textObject2 = TORTextHelper.GetTextObject("tor_hire_decline_p", text, "I can't afford that just now.", true);
					MBTextManager.SetTextVariable("TOR_HIRE_DECLINE_TEXT", textObject2, false);
				}
				bool flag4 = Clan.PlayerClan.Companions.Count >= Clan.PlayerClan.CompanionLimit;
				flag2 = Hero.MainHero.Gold >= companionHiringPrice && !flag4;
			}
			return flag2;
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x000A06B8 File Offset: 0x0009E8B8
		private void TORCompanionHireOnConsequence()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null;
			if (!flag)
			{
				int companionHiringPrice = Campaign.Current.Models.CompanionHiringPriceCalculationModel.GetCompanionHiringPrice(oneToOneConversationHero);
				GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, oneToOneConversationHero, companionHiringPrice, false);
				AddCompanionAction.Apply(Clan.PlayerClan, oneToOneConversationHero);
				AddHeroToPartyAction.Apply(oneToOneConversationHero, MobileParty.MainParty, true);
				TORCommon.Log(string.Format("TORCompanionDialogBehavior: Hired companion {0} for {1} gold", oneToOneConversationHero.Name, companionHiringPrice), LogLevel.Info);
			}
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000A0734 File Offset: 0x0009E934
		private bool TORWandererLeaveCondition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			return oneToOneConversationHero != null && oneToOneConversationHero.IsWanderer && !oneToOneConversationHero.IsPlayerCompanion;
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000A0763 File Offset: 0x0009E963
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
