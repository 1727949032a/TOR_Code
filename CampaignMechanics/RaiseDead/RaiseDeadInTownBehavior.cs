using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Missions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.RaiseDead
{
	// Token: 0x020001E0 RID: 480
	public class RaiseDeadInTownBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000F31 RID: 3889 RVA: 0x0008CC24 File Offset: 0x0008AE24
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.Initialize));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.HourlyPartyTick));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnBattleEnded));
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0008CC7C File Offset: 0x0008AE7C
		private void OnBattleEnded(MapEvent mapevent)
		{
			bool flag = this._isMissionStarted && mapevent.WinningSide == mapevent.PlayerSide;
			if (flag)
			{
				this._isMissionStarted = false;
				this._currentWatchParty = null;
				this._currentSettlement = null;
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0008CCC0 File Offset: 0x0008AEC0
		private void HourlyPartyTick(MobileParty party)
		{
			bool flag = party == this._currentWatchParty && this._isMissionStarted;
			if (flag)
			{
				this._isMissionStarted = false;
				Settlement settlement = ((this._currentSettlement != null) ? this._currentSettlement : Town.AllTowns.GetRandomElementInefficiently<Town>().Settlement);
				bool flag2 = Hero.MainHero.IsPrisoner && this._currentWatchParty.PrisonRoster.Contains(CharacterObject.PlayerCharacter);
				if (flag2)
				{
					TransferPrisonerAction.Apply(CharacterObject.PlayerCharacter, this._currentWatchParty.Party, settlement.Party);
				}
				DestroyPartyAction.ApplyForDisbanding(this._currentWatchParty, settlement);
				this._currentWatchParty = null;
				this._currentSettlement = null;
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0008CD74 File Offset: 0x0008AF74
		private void SwitchToMenuIfThereIsAnInterrupt(string currentMenuId)
		{
			string genericStateMenu = Campaign.Current.Models.EncounterGameMenuModel.GetGenericStateMenu();
			bool flag = genericStateMenu != currentMenuId;
			if (flag)
			{
				bool flag2 = !string.IsNullOrEmpty(genericStateMenu);
				if (flag2)
				{
					GameMenu.SwitchToMenu(genericStateMenu);
				}
				else
				{
					GameMenu.ExitToLast();
				}
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0008CDC4 File Offset: 0x0008AFC4
		private void MakeNecromancers()
		{
			foreach (Hero hero in Hero.AllAliveHeroes)
			{
				bool flag = hero.Culture.StringId == "khuzait" && !hero.IsNecromancer() && (hero.IsLord || hero.IsWanderer) && hero != Hero.MainHero;
				if (flag)
				{
					hero.AddAttribute("Necromancer");
				}
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0008CE64 File Offset: 0x0008B064
		private void Initialize(CampaignGameStarter obj)
		{
			obj.AddGameMenuOption("town", "graveyard", TORTextHelper.GetText("tor_graveyard_go_to", "Go to the graveyard", false), new GameMenuOption.OnConditionDelegate(this.graveyardaccesscondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("graveyard");
			}, false, 4, false, null);
			obj.AddGameMenu("graveyard", "{GRAVEYARD_INTRODUCTION}", delegate(MenuCallbackArgs args)
			{
				args.MenuTitle = TORTextHelper.GetTextObject("tor_graveyard_title", "Graveyard", false);
				TextObject textObject = TORTextHelper.GetTextObject("tor_settlement_graveyard_introduction", "You have arrived at {SETTLEMENT_NAME}'s Graveyard. Graves, tombstones and family crypts litter the peaceful hillside.", false);
				MBTextManager.SetTextVariable("SETTLEMENT_NAME", Settlement.CurrentSettlement.Name, false);
				MBTextManager.SetTextVariable("GRAVEYARD_INTRODUCTION", textObject, false);
			}, GameMenu.MenuOverlayType.SettlementWithBoth, GameMenu.MenuFlags.None, null);
			obj.AddGameMenuOption("graveyard", "raise_dead_attempt", TORTextHelper.GetText("tor_settlement_graveyard_raise_dead_action", "Raise dead from the corpses in the ground (wait 8 hours).", false), new GameMenuOption.OnConditionDelegate(this.raisedeadattemptcondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("raising_dead");
			}, false, -1, false, null);
			obj.AddGameMenuOption("graveyard", "graveyard_leave", TORTextHelper.GetText("tor_graveyard_leave", "Leave", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, true, -1, false, null);
			obj.AddWaitGameMenu("raising_dead", TORTextHelper.GetText("tor_settlement_graveyard_raise_dead_begin_text", "The common folk's graves are ripe for the taking! You spend time to raise corpses from the ground. Morr is going to be furious tonight!", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.raisingdeadconsequence), new OnTickDelegate(this.raisingdeadtick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.SettlementWithBoth, 8f, GameMenu.MenuFlags.None, null);
			obj.AddGameMenuOption("raising_dead", "raising_dead_leave", TORTextHelper.GetText("tor_graveyard_leave", "Leave", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Current.IsPlayerWaiting = false;
				this.SwitchToMenuIfThereIsAnInterrupt(args.MenuContext.GameMenu.StringId);
			}, true, -1, false, null);
			obj.AddGameMenu("graveyard_interrupt", "{GRAVEYARD_INTERRUPT}", delegate(MenuCallbackArgs args)
			{
				args.MenuTitle = TORTextHelper.GetTextObject("tor_graveyard_caught_title", "Caught in the act", false);
				TextObject textObject2 = TORTextHelper.GetTextObject("tor_settlement_graveyard_raise_dead_interrupt", "The local nightwatch is onto you. Face the consequences of your vile actions.", false);
				MBTextManager.SetTextVariable("GRAVEYARD_INTERRUPT", textObject2, false);
				this.CalculateAndApplyCrimeRatingChange();
			}, GameMenu.MenuOverlayType.SettlementWithBoth, GameMenu.MenuFlags.None, null);
			obj.AddGameMenuOption("graveyard_interrupt", "interrupt_battle", TORTextHelper.GetText("tor_settlement_graveyard_raise_dead_interrupt_action", "Defend yourself", false), delegate(MenuCallbackArgs args)
			{
				bool flag = !Hero.MainHero.IsWounded;
				bool flag2;
				if (flag)
				{
					args.optionLeaveType = GameMenuOption.LeaveType.DefendAction;
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
				return flag2;
			}, delegate(MenuCallbackArgs args)
			{
				this.SetupBattle();
			}, false, -1, false, null);
			obj.AddGameMenuOption("graveyard_interrupt", "interrupt_surrender", TORTextHelper.GetText("tor_graveyard_surrender", "Surrender", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.LeaveTroopsAndFlee;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Current.IsPlayerWaiting = false;
				PlayerEncounter.Finish(false);
				TakePrisonerAction.Apply(Settlement.CurrentSettlement.Party, Hero.MainHero);
			}, true, -1, false, null);
			this._skeleton = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_skeleton");
			this.MakeNecromancers();
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0008D134 File Offset: 0x0008B334
		private bool graveyardaccesscondition(MenuCallbackArgs args)
		{
			string factionCulture = TORConstants.SettlementPrefixToFaction.GetFactionCulture(TORConstants.SettlementPrefixToFaction.GetRightfulOwner(Settlement.CurrentSettlement.StringId));
			bool flag = factionCulture == "khuzait" || factionCulture == "empire" || factionCulture == "vlandia" || factionCulture == "mousillon";
			bool flag2 = !flag;
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				bool flag5;
				TextObject textObject;
				bool flag4 = Campaign.Current.Models.SettlementAccessModel.CanMainHeroAccessLocation(Settlement.CurrentSettlement, "center", out flag5, out textObject);
				textObject = TORTextHelper.GetTextObject("tor_settlement_graveyard_closed", "The Graveyard's massive iron gates are closed shut.", false);
				args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				bool flag6 = flag4;
				if (flag6)
				{
					flag4 = Hero.MainHero.CanRaiseDead() && !Settlement.CurrentSettlement.IsUnderSiege;
				}
				flag3 = MenuHelper.SetOptionProperties(args, flag4, flag5, textObject);
			}
			return flag3;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0008D214 File Offset: 0x0008B414
		private bool raisedeadattemptcondition(MenuCallbackArgs args)
		{
			bool flag = Hero.MainHero.CanRaiseDead() && !Settlement.CurrentSettlement.IsUnderSiege;
			bool flag2;
			if (flag)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Wait;
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0008D254 File Offset: 0x0008B454
		private void raisingdeadconsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("graveyard");
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0008D2A0 File Offset: 0x0008B4A0
		private void raisingdeadtick(MenuCallbackArgs args, CampaignTime dt)
		{
			bool isUnderSiege = Settlement.CurrentSettlement.IsUnderSiege;
			if (isUnderSiege)
			{
				this.InterruptWaitSiege(args);
			}
			else
			{
				float progress = args.MenuContext.GameMenu.Progress;
				int num = (int)this._startWaitTime.ElapsedHoursUntilNow;
				bool flag = num > 0;
				if (flag)
				{
					args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)num * 0.125f);
					bool flag2 = args.MenuContext.GameMenu.Progress != progress;
					if (flag2)
					{
						bool flag3 = this._skeleton != null && MobileParty.MainParty.MemberRoster.TotalManCount <= MobileParty.MainParty.Party.PartySizeLimit;
						if (flag3)
						{
							int num2 = Math.Max(1, (int)Hero.MainHero.GetExtendedInfo().SpellCastingLevel);
							MobileParty.MainParty.MemberRoster.AddToCounts(this._skeleton, 2 * num2, false, 0, 0, true, -1);
						}
						float num3 = MBRandom.RandomFloatRanged(0f, 1f);
						bool flag4 = num3 > 0.95f && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.OwnerClan != Clan.PlayerClan;
						if (flag4)
						{
							this.InterruptWait(args);
						}
					}
				}
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0008D3E4 File Offset: 0x0008B5E4
		private void SetupBattle()
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			this._currentWatchParty = GraveyardNightWatchPartyComponent.CreateParty(Settlement.CurrentSettlement);
			this._currentSettlement = Settlement.CurrentSettlement;
			PlayerEncounter.RestartPlayerEncounter(PartyBase.MainParty, this._currentWatchParty.Party, true);
			bool flag = PlayerEncounter.Battle == null;
			if (flag)
			{
				PlayerEncounter.StartBattle();
				PlayerEncounter.Update();
			}
			this._isMissionStarted = true;
			TorMissionManager.OpenGraveyardMission();
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0008D458 File Offset: 0x0008B658
		private void CalculateAndApplyCrimeRatingChange()
		{
			float num = 0f;
			float mainHeroCrimeRating = Settlement.CurrentSettlement.MapFaction.MainHeroCrimeRating;
			bool flag = mainHeroCrimeRating < 30f;
			if (flag)
			{
				num = 30f - mainHeroCrimeRating + 5f;
			}
			else
			{
				bool flag2 = mainHeroCrimeRating >= 30f && mainHeroCrimeRating < 65f;
				if (flag2)
				{
					num = Math.Min(20f, 65f - mainHeroCrimeRating - 5f);
				}
				else
				{
					bool flag3 = mainHeroCrimeRating >= 65f;
					if (flag3)
					{
						num = 20f;
					}
				}
			}
			bool flag4 = num > 0f;
			if (flag4)
			{
				ChangeCrimeRatingAction.Apply(Settlement.CurrentSettlement.MapFaction, num, true);
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0008D504 File Offset: 0x0008B704
		private void InterruptWait(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("graveyard_interrupt");
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0008D550 File Offset: 0x0008B750
		private void InterruptWaitSiege(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("town");
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0008D59C File Offset: 0x0008B79C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0400095E RID: 2398
		private CharacterObject _skeleton;

		// Token: 0x0400095F RID: 2399
		private CampaignTime _startWaitTime = CampaignTime.Zero;

		// Token: 0x04000960 RID: 2400
		private MobileParty _currentWatchParty;

		// Token: 0x04000961 RID: 2401
		private bool _isMissionStarted;

		// Token: 0x04000962 RID: 2402
		private Settlement _currentSettlement;
	}
}
