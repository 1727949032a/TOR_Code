using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomEncounterDialogs
{
	// Token: 0x020001FE RID: 510
	public class CustomDialogCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0009E552 File Offset: 0x0009C752
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.Start));
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0009E570 File Offset: 0x0009C770
		private void Start(CampaignGameStarter obj)
		{
			obj.AddDialogLine("chaos_greeting", "start", "close_window", TORTextHelper.GetText("tor_chaos_greeting", "You will die drowning in a pool of your own blood!", false), () => this.EncounteredPartyMatch("chaos_clan_1", true) && !this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("chaos_die", "start", "close_window", TORTextHelper.GetText("tor_chaos_wounded_dialog_text", "I will return!", false), () => this.EncounteredPartyMatch("chaos_clan_1", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("beastmen_greeting", "start", "close_window", TORTextHelper.GetText("tor_beastmen_greeting", "We will trample your puny body beneath our hooves!", false), () => (this.EncounteredPartyMatch("steppe_bandits", true) || this.EncounteredPartyMatch("beastmen_clan_1", true)) && !this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("beastmen_die", "start", "close_window", TORTextHelper.GetText("tor_beastmen_wounded_dialog_text", "The dark gods have abandoned us!", false), () => this.EncounteredPartyMatch("steppe_bandits", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("brokenwheel_greeting", "start", "close_window", TORTextHelper.GetText("tor_brokenwheel_greeting", "You will be bathed in flames of Chaos and you will be happy!", false), () => this.EncounteredPartyMatch("chs_cult_1", true) && !this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("brokenwheel_die", "start", "close_window", TORTextHelper.GetText("tor_brokenwheel_wounded_dialog_text", "The schemes of Tzeentch are endless, you have accomplished nothing!", false), () => this.EncounteredPartyMatch("chs_cult_1", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("illumination_greeting", "start", "close_window", TORTextHelper.GetText("tor_illumination_greeting", "Come open the third eye, let me show you brother!", false), () => this.EncounteredPartyMatch("chs_cult_2", true) && !this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("illumination_die", "start", "close_window", TORTextHelper.GetText("tor_illumination_wounded_dialog_text", "You may have won the battle, but my life has been more successful than yours will ever be!", false), () => this.EncounteredPartyMatch("chs_cult_2", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("secondflesh_greeting", "start", "close_window", TORTextHelper.GetText("tor_secondflesh_greeting", "I will spread my pox on your flesh!", false), () => this.EncounteredPartyMatch("chs_cult_3", true) && !this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("secondflesh_die", "start", "close_window", TORTextHelper.GetText("tor_secondflesh_wounded_dialog_text", "Today, death. Tomorrow, rebirth. The cycle cannot be stopped!", false), () => this.EncounteredPartyMatch("chs_cult_3", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddDialogLine("undead_notalk", "start", "close_window", TORTextHelper.GetText("tor_undead_no_talk_text", "...", false), () => CharacterObject.OneToOneConversationCharacter.IsUndead() && CharacterObject.OneToOneConversationCharacter.HeroObject == null, null, 199, null);
			obj.AddDialogLine("troll_greeting", "start", "close_window", TORTextHelper.GetText("tor_troll_greeting", "*GRAAAAWWWRR* *sniff* *sniff* ...MEAT!", false), () => this.EncounteredPartyMatch("troll_clan_1", true), null, 199, null);
			obj.AddDialogLine("druchii_greeting_war", "start", "close_window", TORTextHelper.GetText("tor_druchii_greeting_neutral", "What do you want, stranger? Speak quickly before you find yourself chained up in the bowels of my ship.", false), delegate
			{
				bool flag3;
				if (this.EncounteredPartyMatch("druchii_clan_1", true) && !this.HeroIsWounded())
				{
					MobileParty encounteredMobileParty = PlayerEncounter.EncounteredMobileParty;
					bool? flag;
					if (encounteredMobileParty == null)
					{
						flag = null;
					}
					else
					{
						IFaction mapFaction = encounteredMobileParty.MapFaction;
						flag = ((mapFaction != null) ? new bool?(mapFaction.IsAtWarWith(Hero.MainHero.MapFaction)) : null);
					}
					bool? flag2 = flag;
					flag3 = flag2.Value;
				}
				else
				{
					flag3 = false;
				}
				return flag3;
			}, null, 199, null);
			obj.AddDialogLine("druchii_greeting_nowar", "start", "close_window", TORTextHelper.GetText("tor_druchii_greeting_war", "It's you... The Masters of Karond Kar will be pleased indeed. Time to embrace your chains, slave!", false), delegate
			{
				bool flag6;
				if (this.EncounteredPartyMatch("druchii_clan_1", true) && !this.HeroIsWounded())
				{
					MobileParty encounteredMobileParty2 = PlayerEncounter.EncounteredMobileParty;
					bool? flag4;
					if (encounteredMobileParty2 == null)
					{
						flag4 = null;
					}
					else
					{
						IFaction mapFaction2 = encounteredMobileParty2.MapFaction;
						flag4 = ((mapFaction2 != null) ? new bool?(mapFaction2.IsAtWarWith(Hero.MainHero.MapFaction)) : null);
					}
					bool? flag5 = flag4;
					flag6 = !flag5.Value;
				}
				else
				{
					flag6 = false;
				}
				return flag6;
			}, null, 199, null);
			obj.AddDialogLine("druchii_die", "start", "close_window", TORTextHelper.GetText("tor_druchii_die", "Our defeat is a mockery to Khaine.", false), () => this.EncounteredPartyMatch("druchii_clan_1", true) && this.HeroIsWounded(), null, 199, null);
			obj.AddGameMenuOption("encounter", "druchii_sell_slaves", TORTextHelper.GetText("tor_druchii_sell_slaves", "Sell your prisoners as slaves ({RANSOM_AMOUNT}{GOLD_ICON})", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Ransom;
				int ransomValueOfAllTransferablePrisoners = CustomDialogCampaignBehavior.GetRansomValueOfAllTransferablePrisoners();
				bool flag7 = ransomValueOfAllTransferablePrisoners > 0;
				if (flag7)
				{
					MBTextManager.SetTextVariable("RANSOM_AMOUNT", ransomValueOfAllTransferablePrisoners);
				}
				else
				{
					args.IsEnabled = false;
					args.Tooltip = TORTextHelper.GetTextObject("tor_no_prisoners_to_sell_tooltip_text", "You have no prisoners to sell.", false);
				}
				PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
				bool flag8;
				if (encounteredParty == null)
				{
					flag8 = false;
				}
				else
				{
					IFaction mapFaction3 = encounteredParty.MapFaction;
					flag8 = ((mapFaction3 != null) ? new bool?(mapFaction3.IsAtWarWith(Hero.MainHero.MapFaction)) : null).GetValueOrDefault();
				}
				bool flag9 = flag8;
				if (flag9)
				{
					args.IsEnabled = false;
					args.Tooltip = TORTextHelper.GetTextObject("tor_at_war_tooltip_text", "You are at war with this faction.", false);
				}
				return this.EncounteredPartyMatch("druchii_clan_1", false);
			}, delegate(MenuCallbackArgs args)
			{
				SellPrisonersAction.ApplyForSelectedPrisoners(PartyBase.MainParty, PlayerEncounter.EncounteredParty, MobilePartyHelper.GetPlayerPrisonersPlayerCanSell());
				GameMenu.SwitchToMenu("encounter");
			}, true, 0, false, null);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0009E938 File Offset: 0x0009CB38
		private static int GetRansomValueOfAllTransferablePrisoners()
		{
			int num = 0;
			List<string> list = Campaign.Current.GetCampaignBehavior<IViewDataTracker>().GetPartyPrisonerLocks().ToList<string>();
			foreach (TroopRosterElement troopRosterElement in PartyBase.MainParty.PrisonRoster.GetTroopRoster())
			{
				bool flag = !list.Contains(troopRosterElement.Character.StringId);
				if (flag)
				{
					num += Campaign.Current.Models.RansomValueCalculationModel.PrisonerRansomValue(troopRosterElement.Character, Hero.MainHero) * troopRosterElement.Number;
				}
			}
			return num;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
		private bool EncounteredPartyMatch(string clanId, bool checkForConversationCharacter = true)
		{
			MobileParty encounteredMobileParty = PlayerEncounter.EncounteredMobileParty;
			bool flag = encounteredMobileParty != null && encounteredMobileParty.ActualClan != null;
			if (flag)
			{
				bool flag2 = encounteredMobileParty.ActualClan.StringId == clanId;
				if (flag2)
				{
					return !checkForConversationCharacter || encounteredMobileParty.MemberRoster.Contains(CharacterObject.OneToOneConversationCharacter);
				}
			}
			return false;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0009EA5C File Offset: 0x0009CC5C
		private bool HeroIsWounded()
		{
			Hero heroObject = CharacterObject.OneToOneConversationCharacter.HeroObject;
			return heroObject != null && heroObject.IsWounded;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0009EA85 File Offset: 0x0009CC85
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
