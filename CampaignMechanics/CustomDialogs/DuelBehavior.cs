using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Missions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.CustomDialogs
{
	// Token: 0x02000202 RID: 514
	public class DuelBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600117E RID: 4478 RVA: 0x000A0782 File Offset: 0x0009E982
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000A079D File Offset: 0x0009E99D
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDuelDialogs(campaignGameStarter, this._isDuelInProgress);
			this.AddDuelMenus(campaignGameStarter);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x000A07B8 File Offset: 0x0009E9B8
		private void AddDuelDialogs(CampaignGameStarter campaignGameStarter, bool isDuelInProgress)
		{
			if (isDuelInProgress)
			{
				this.AddGreenskinDuelDialogs(campaignGameStarter, out this._currentVictoryAction, out this._currentDefeatAction);
			}
			else
			{
				Action action;
				Action action2;
				this.AddGreenskinDuelDialogs(campaignGameStarter, out action, out action2);
			}
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x000A07F4 File Offset: 0x0009E9F4
		private void AddGreenskinDuelDialogs(CampaignGameStarter campaignGameStarter, out Action victoryAction, out Action defeatAction)
		{
			victoryAction = new Action(this.<AddGreenskinDuelDialogs>g__HandleGreenskinVictory|10_6);
			defeatAction = new Action(this.<AddGreenskinDuelDialogs>g__HandleGreenskinDefeat|10_7);
			campaignGameStarter.AddPlayerLine("tor_greenskin_duel_challenge", "lord_talk_speak_diplomacy_2", "tor_greenskin_duel_response", TORTextHelper.GetText("tor_greenskin_duel_challenge", "OI! Let's see who's da biggest an' strongest! WAAAGH!", false), new ConversationSentence.OnConditionDelegate(this.<AddGreenskinDuelDialogs>g__CanOfferGreenskinDuel|10_3), null, 100, null, null);
			campaignGameStarter.AddDialogLine("tor_greenskin_duel_accept", "tor_greenskin_duel_response", "close_window", TORTextHelper.GetText("tor_greenskin_duel_accept", "WAAAGH! You're on! Let's scrap!", false), new ConversationSentence.OnConditionDelegate(this.<AddGreenskinDuelDialogs>g__WillAcceptGreenskinDuel|10_4), delegate
			{
				this.<AddGreenskinDuelDialogs>g__StartGreenskinDuel|10_5();
			}, 100, null);
			campaignGameStarter.AddDialogLine("tor_greenskin_duel_decline_cooldown", "tor_greenskin_duel_response", "lord_talk_speak_diplomacy_2", "{DUEL_DECLINE_TEXT}", delegate
			{
				TextObject textObject = TORTextHelper.GetTextObject("tor_greenskin_duel_decline_cooldown", "Oi! We already had a good scrap recently! Give it {COOLDOWN_DAYS} more days before we krump again, ya git!", false);
				MBTextManager.SetTextVariable("DUEL_DECLINE_TEXT", textObject, false);
				return this.IsOnDuelCooldown();
			}, null, 100, null);
			campaignGameStarter.AddDialogLine("tor_greenskin_duel_decline", "tor_greenskin_duel_response", "lord_talk_speak_diplomacy_2", TORTextHelper.GetText("tor_greenskin_duel_decline", "Gah! I ain't got time for dis...", false), () => !this.<AddGreenskinDuelDialogs>g__WillAcceptGreenskinDuel|10_4() && !this.IsOnDuelCooldown(), null, 100, null);
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x000A08FC File Offset: 0x0009EAFC
		private bool IsOnDuelCooldown()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			string text = ((oneToOneConversationHero != null) ? oneToOneConversationHero.StringId : null);
			bool flag = text == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this._duelCooldowns.ContainsKey(text);
				if (flag3)
				{
					CampaignTime campaignTime = this._duelCooldowns[text];
					CampaignTime campaignTime2 = CampaignTime.Weeks(2f);
					float elapsedHoursUntilNow = campaignTime.ElapsedHoursUntilNow;
					bool flag4 = (double)elapsedHoursUntilNow < campaignTime2.ToHours;
					if (flag4)
					{
						double num = campaignTime2.ToHours - (double)elapsedHoursUntilNow;
						int num2 = (int)Math.Ceiling(num / (double)CampaignTime.HoursInDay);
						MBTextManager.SetTextVariable("COOLDOWN_DAYS", num2);
						return true;
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000A09A4 File Offset: 0x0009EBA4
		private void AddDuelMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("duel_preparation", "{DUEL_PREPARATION_TEXT}", new OnInitDelegate(this.SetDuelPreparationText), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("duel_preparation", "duel_start_combat", TORTextHelper.GetText("tor_duel_start_combat", "greenskin", "Kick in sum teef!", false), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				this.ExecuteDuel();
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenu("duel_defeat", "{DUEL_DEFEAT_TEXT}", new OnInitDelegate(this.SetDuelDefeatText), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("duel_defeat", "duel_accept_defeat", GameTexts.FindText("tor_duel_accept_defeat", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				Action currentDefeatAction = this._currentDefeatAction;
				if (currentDefeatAction != null)
				{
					currentDefeatAction();
				}
				this._currentDefeatAction = null;
				bool flag = PlayerEncounter.Current != null;
				if (flag)
				{
					PlayerEncounter.Finish(true);
				}
				GameMenu.ExitToLast();
			}, true, -1, false, null);
			campaignGameStarter.AddGameMenu("duel_victory", "{DUEL_VICTORY_TEXT}", new OnInitDelegate(this.SetDuelVictoryText), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("duel_victory", "duel_accept_victory", TORTextHelper.GetText("tor_duel_accept_victory", "Claim your victory!", false), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				Action currentVictoryAction = this._currentVictoryAction;
				if (currentVictoryAction != null)
				{
					currentVictoryAction();
				}
			}, true, -1, false, null);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x000A0B08 File Offset: 0x0009ED08
		private void SetDuelPreparationText(MenuCallbackArgs args)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_duel_prep", "Prepare for combat!", false);
			bool flag = this._textOverride != null;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_duel_prep", this._textOverride, "WAAAGH! Time to show {DUEL_TARGET_NAME} who's da biggest! Get ready for a proper scrap!", false);
			}
			textObject.SetTextVariable("DUEL_TARGET_NAME", this._currentDuelTarget.Name);
			MBTextManager.SetTextVariable("DUEL_PREPARATION_TEXT", textObject, false);
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x000A0B74 File Offset: 0x0009ED74
		private void SetDuelDefeatText(MenuCallbackArgs args)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_duel_defeat", "You have been defeated by {DUEL_TARGET_NAME}.", false);
			bool flag = this._textOverride != null;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_duel_defeat", this._textOverride, "Ya got krumped! You lost {TEEF_LOSS_DUEL}{TEEF_ICON} teef and lost the following troops: {TROOP_LOSS_DUEL}", false);
			}
			textObject.SetTextVariable("DUEL_TARGET_NAME", (this._currentDuelTarget == null) ? this._currentDuelTarget.Name.ToString() : "Unkown");
			MBTextManager.SetTextVariable("DUEL_DEFEAT_TEXT", textObject, false);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x000A0BF4 File Offset: 0x0009EDF4
		private void SetDuelVictoryText(MenuCallbackArgs args)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_duel_victory", "You won the battle!", false);
			bool flag = this._textOverride != null;
			if (flag)
			{
				textObject = TORTextHelper.GetTextObject("tor_duel_victory", this._textOverride, "Yu clearly are da biggest boss. You gained {TEEF_GAIN_DUEL}{TEEF_ICON} teef. {TROOP_GAIN_DUEL}", false);
			}
			textObject.SetTextVariable("DUEL_TARGET_NAME", (this._currentDuelTarget == null) ? this._currentDuelTarget.Name.ToString() : "Unkown");
			MBTextManager.SetTextVariable("DUEL_VICTORY_TEXT", textObject, false);
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x000A0C71 File Offset: 0x0009EE71
		private void StartDuel(Action onVictory, Action onDefeat, string textOverride)
		{
			this._textOverride = textOverride;
			this._currentDuelTarget = Hero.OneToOneConversationHero;
			this._isDuelInProgress = true;
			this._currentVictoryAction = onVictory;
			this._currentDefeatAction = onDefeat;
			GameMenu.SwitchToMenu("duel_preparation");
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x000A0CA6 File Offset: 0x0009EEA6
		private void ExecuteDuel()
		{
			this._isDuelInProgress = false;
			TorMissionManager.OpenDuelMission(new Action<bool>(this.EvaluateDuel), this._currentDuelTarget, "TOR_greenskin_duel_001", false);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x000A0CD0 File Offset: 0x0009EED0
		private void EvaluateDuel(bool playerVictory)
		{
			if (playerVictory)
			{
				bool flag = this._currentDuelTarget != null && this._currentDuelTarget.IsLord;
				if (flag)
				{
					TORCampaignEvents.Instance.OnLordDuelWon(Hero.MainHero, this._currentDuelTarget);
				}
				GameMenu.SwitchToMenu("duel_victory");
			}
			else
			{
				GameMenu.SwitchToMenu("duel_defeat");
			}
			this._isDuelInProgress = false;
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000A0D38 File Offset: 0x0009EF38
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_isDuelInProgress", ref this._isDuelInProgress);
			dataStore.SyncData<Hero>("_currentDuelTarget", ref this._currentDuelTarget);
			dataStore.SyncData<string>("_textOverride", ref this._textOverride);
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_duelCooldowns", ref this._duelCooldowns);
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000A0DF8 File Offset: 0x0009EFF8
		[CompilerGenerated]
		private bool <AddGreenskinDuelDialogs>g__CanOfferGreenskinDuel|10_3()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			bool flag = oneToOneConversationHero == null || !oneToOneConversationHero.IsLord;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isPrisoner = Hero.OneToOneConversationHero.IsPrisoner;
				if (isPrisoner)
				{
					flag2 = false;
				}
				else
				{
					bool isDuelInProgress = this._isDuelInProgress;
					if (isDuelInProgress)
					{
						flag2 = false;
					}
					else
					{
						string stringId = Hero.MainHero.Culture.StringId;
						string stringId2 = Hero.OneToOneConversationHero.Culture.StringId;
						bool flag3 = this.IsOnDuelCooldown();
						flag2 = stringId == "aserai" && stringId2 == "aserai";
					}
				}
			}
			return flag2;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000A0E94 File Offset: 0x0009F094
		[CompilerGenerated]
		private bool <AddGreenskinDuelDialogs>g__WillAcceptGreenskinDuel|10_4()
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
				bool flag3 = this.IsOnDuelCooldown();
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					int relation = Hero.MainHero.GetRelation(oneToOneConversationHero);
					bool flag4 = relation < -50;
					flag2 = !flag4;
				}
			}
			return flag2;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000A0EE4 File Offset: 0x0009F0E4
		[CompilerGenerated]
		private void <AddGreenskinDuelDialogs>g__StartGreenskinDuel|10_5()
		{
			GameTexts.SetVariable("TEEF_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			this._currentDuelTarget = Hero.OneToOneConversationHero;
			string stringId = Hero.OneToOneConversationHero.StringId;
			this._duelCooldowns[stringId] = CampaignTime.Now;
			this.StartDuel(new Action(this.<AddGreenskinDuelDialogs>g__HandleGreenskinVictory|10_6), new Action(this.<AddGreenskinDuelDialogs>g__HandleGreenskinDefeat|10_7), "greenskin");
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x000A0F5C File Offset: 0x0009F15C
		[CompilerGenerated]
		private void <AddGreenskinDuelDialogs>g__HandleGreenskinVictory|10_6()
		{
			int num = MBRandom.RandomInt(50, 150);
			bool flag = Hero.MainHero.HasCareer(TORCareers.OrcBoss) && Hero.MainHero.HasCareerChoice("GetToDaChoppasPassive4");
			if (flag)
			{
				bool flag2 = this._currentDuelTarget.IsClanLeader || this._currentDuelTarget.HasAttribute("Warboss");
				if (flag2)
				{
					CareerChoiceObject choice = TORCareerChoices.GetChoice("GetToDaChoppasPassive4");
					bool flag3 = choice != null;
					if (flag3)
					{
						num = (int)((float)num * 1.5f);
					}
				}
			}
			MobileParty partyBelongedTo = this._currentDuelTarget.PartyBelongedTo;
			TroopRoster troopRoster = ((partyBelongedTo != null) ? partyBelongedTo.MemberRoster : null);
			GameTexts.SetVariable("TROOP_GAIN_DUEL", TORTextHelper.GetText("tor_duel_troops_want_to_join", "Some of da boyz want to join ya warband!", false));
			Hero.MainHero.AddCultureSpecificCustomResource((float)num);
			GameTexts.SetVariable("TEEF_GAIN_DUEL", num);
			TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
			bool flag4 = troopRoster != null;
			if (flag4)
			{
				List<TroopRosterElement> list = (from t in troopRoster.GetTroopRoster()
					where !t.Character.IsHero
					select t).ToList<TroopRosterElement>();
				int num2 = Math.Min(troopRoster.TotalManCount / 4, 10);
				int num3 = 0;
				foreach (TroopRosterElement troopRosterElement in list)
				{
					bool flag5 = num3 >= num2;
					if (flag5)
					{
						break;
					}
					int num4 = Math.Min(troopRosterElement.Number, num2 - num3);
					int num5 = MBRandom.RandomInt(1, num4 + 1);
					bool flag6 = num5 > 0;
					if (flag6)
					{
						troopRoster2.AddToCounts(troopRosterElement.Character, num5, false, 0, 0, true, -1);
						num3 += num5;
					}
				}
				this._currentTroopRoster = troopRoster2.CloneRosterData();
			}
			PartyScreenHelper.OpenScreenAsReceiveTroops(troopRoster2, TORTextHelper.GetTextObject("tor_duel_troop_selection_title", "Da boys want to join", false), delegate(PartyBase party, TroopRoster roster, TroopRoster prisonRoster, PartyBase ownerParty, TroopRoster memberRoster, TroopRoster rightPrisonRoster, bool cancel)
			{
				roster.GetTroopRoster();
				foreach (TroopRosterElement troopRosterElement2 in this._currentTroopRoster.GetTroopRoster())
				{
					int num6 = troopRosterElement2.Number - roster.GetTroopCount(troopRosterElement2.Character);
					this._currentDuelTarget.PartyBelongedTo.MemberRoster.AddToCounts(troopRosterElement2.Character, -num6, false, 0, 0, true, -1);
				}
				PlayerEncounter.Finish(true);
				this._currentDuelTarget = null;
				this._currentTroopRoster = null;
			});
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x000A1208 File Offset: 0x0009F408
		[CompilerGenerated]
		private void <AddGreenskinDuelDialogs>g__HandleGreenskinDefeat|10_7()
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
			bool flag = ((partyBelongedTo != null) ? partyBelongedTo.MemberRoster : null) != null;
			if (flag)
			{
				int num = Math.Min(partyBelongedTo.MemberRoster.TotalManCount / 8, 5);
				int num2 = 0;
				List<TroopRosterElement> list2 = (from t in partyBelongedTo.MemberRoster.GetTroopRoster()
					where !t.Character.IsHero
					orderby t.Character.Level descending
					select t).ToList<TroopRosterElement>();
				foreach (TroopRosterElement troopRosterElement in list2)
				{
					bool flag2 = num2 >= num;
					if (flag2)
					{
						break;
					}
					int num3 = Math.Min(troopRosterElement.Number, num - num2);
					bool flag3 = num3 > 0;
					if (flag3)
					{
						partyBelongedTo.MemberRoster.AddToCounts(troopRosterElement.Character, -num3, false, 0, 0, true, -1);
						this._currentDuelTarget.PartyBelongedTo.MemberRoster.AddToCounts(troopRosterElement.Character, num3, false, 0, 0, true, -1);
						list.Add(string.Format("\n{0} {1}", troopRosterElement.Character.Name, num3));
						num2 += num3;
					}
				}
			}
			foreach (string text in list)
			{
				stringBuilder.Append(text);
			}
			string text2 = stringBuilder.ToString();
			GameTexts.SetVariable("TROOP_LOSS_DUEL", text2);
			int num4 = MBRandom.RandomInt(25, 75);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num4));
			GameTexts.SetVariable("TEEF_LOSS_DUEL", num4);
		}

		// Token: 0x04000A1D RID: 2589
		private Hero _currentDuelTarget;

		// Token: 0x04000A1E RID: 2590
		private bool _isDuelInProgress;

		// Token: 0x04000A1F RID: 2591
		private Action _currentVictoryAction;

		// Token: 0x04000A20 RID: 2592
		private Action _currentDefeatAction;

		// Token: 0x04000A21 RID: 2593
		private string _textOverride;

		// Token: 0x04000A22 RID: 2594
		private TroopRoster _currentTroopRoster;

		// Token: 0x04000A23 RID: 2595
		private Dictionary<string, CampaignTime> _duelCooldowns = new Dictionary<string, CampaignTime>();
	}
}
