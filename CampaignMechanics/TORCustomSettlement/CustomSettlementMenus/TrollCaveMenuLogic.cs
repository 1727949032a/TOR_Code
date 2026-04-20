using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;
using TOR_Core.Missions;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001CC RID: 460
	public class TrollCaveMenuLogic : TORBaseSettlementMenuLogic
	{
		// Token: 0x06000E39 RID: 3641 RVA: 0x00084E14 File Offset: 0x00083014
		public TrollCaveMenuLogic(CampaignGameStarter starter)
			: base(starter)
		{
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00084E3A File Offset: 0x0008303A
		protected override void AddSettlementMenu(CampaignGameStarter campaignGameStarter)
		{
			this.AddTrollCaveMenus(campaignGameStarter);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00084E48 File Offset: 0x00083048
		private void AddTrollCaveMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("trollcave_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.TrollCaveMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("trollcave_menu", "lure_trolls", "{LURE_TROLLS_TEXT}", new GameMenuOption.OnConditionDelegate(this.LureTrollsCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("trollcave_menu_luring");
			}, false, -1, false, null);
			starter.AddGameMenuOption("trollcave_menu", "clear_cave", TORTextHelper.GetText("tor_trollcave_clear_option", "Clear the cave", false), new GameMenuOption.OnConditionDelegate(this.ClearCaveCondition), new GameMenuOption.OnConsequenceDelegate(this.StartClearCave), false, -1, false, null);
			starter.AddGameMenuOption("trollcave_menu", "leave", TORTextHelper.GetText("tor_custom_settlement_menu_leave", "Leave...", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			starter.AddWaitGameMenu("trollcave_menu_luring", "{LURING_PROGRESS_TEXT}", new OnInitDelegate(this.LuringInit), null, new OnConsequenceDelegate(this.LuringConsequence), new OnTickDelegate(this.LuringTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("trollcave_result_success", "{TROLLCAVE_SUCCESS_RESULT}", new OnInitDelegate(this.TrollCaveSuccessInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("trollcave_result_success", "return_to_root", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("trollcave_menu");
			}, true, -1, false, null);
			starter.AddGameMenu("trollcave_defeat", "{TROLLCAVE_DEFEAT_TEXT}", new OnInitDelegate(this.TrollCaveDefeatInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("trollcave_defeat", "trollcave_defeat_continue", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			starter.AddGameMenu("trollcave_retreat", "{TROLLCAVE_RETREAT_TEXT}", new OnInitDelegate(this.TrollCaveRetreatInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("trollcave_retreat", "trollcave_retreat_continue", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			starter.AddGameMenu("trollcave_attack", "{TROLLCAVE_ATTACK_TEXT}", new OnInitDelegate(this.TrollCaveAttackInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("trollcave_attack", "trollcave_attack_fight", TORTextHelper.GetText("tor_trollcave_attack_fight", "Fight!", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.StartTrollBattle), false, -1, false, null);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00085194 File Offset: 0x00083394
		private void TrollCaveMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TrollCaveComponent trollCaveComponent = currentSettlement.SettlementComponent as TrollCaveComponent;
			TrollCaveCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TrollCaveCampaignBehavior>();
			bool flag = campaignBehavior != null && campaignBehavior.IsCaveOnCooldown(currentSettlement);
			string text2;
			if (flag)
			{
				string text = "The cave is quiet. The trolls you slew still litter the ground, but their kind will return in time.";
				bool cheatMode = Game.Current.CheatMode;
				if (cheatMode)
				{
					int cooldownDaysRemaining = campaignBehavior.GetCooldownDaysRemaining(currentSettlement);
					text += string.Format(" ({0} days)", cooldownDaysRemaining);
				}
				text2 = text;
			}
			else
			{
				bool flag2 = !trollCaveComponent.IsActive;
				if (flag2)
				{
					text2 = TORTextHelper.GetTextObject("tor_trollcave_inactive", "The cave is empty. No trolls dwell here currently.", true).ToString();
				}
				else
				{
					text2 = TORTextHelper.GetTextObject("tor_customsettlement_intro", currentSettlement.StringId, "A dark cave emanates a terrible stench. Massive footprints and gnawed bones litter the entrance - clear signs of troll habitation.", true).ToString();
				}
			}
			MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", text2, false);
			args.MenuContext.SetBackgroundMeshName(trollCaveComponent.BackgroundMeshName);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0008527C File Offset: 0x0008347C
		private bool LureTrollsCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			bool flag = currentSettlement == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				TrollCaveComponent trollCaveComponent = currentSettlement.SettlementComponent as TrollCaveComponent;
				bool flag3 = trollCaveComponent == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					TrollCaveCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TrollCaveCampaignBehavior>();
					bool flag4 = campaignBehavior != null && campaignBehavior.IsCaveOnCooldown(currentSettlement);
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						string customResourceIconAsText = CustomResourceManager.GetResourceObject("Meat").GetCustomResourceIconAsText(false);
						MBTextManager.SetTextVariable("MEAT_COST", 10);
						MBTextManager.SetTextVariable("MEATICON", customResourceIconAsText, false);
						TextObject textObject = TORTextHelper.GetTextObject("tor_trollcave_lure_option", "Lure some trolls ({MEAT_COST} {MEATICON})", false);
						MBTextManager.SetTextVariable("LURE_TROLLS_TEXT", textObject, false);
						args.optionLeaveType = GameMenuOption.LeaveType.ForceToGiveTroops;
						bool flag5 = Hero.MainHero.Culture.StringId != "aserai";
						if (flag5)
						{
							flag2 = false;
						}
						else
						{
							int itemNumber = MobileParty.MainParty.ItemRoster.GetItemNumber(DefaultItems.Meat);
							bool flag6 = itemNumber < 10;
							if (flag6)
							{
								args.Tooltip = TORTextHelper.GetTextObject("tor_trollcave_not_enough_meat", "You need at least {MEAT_COST} Meat to lure the trolls.", false);
								args.IsEnabled = false;
							}
							int num = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount;
							bool flag7 = num <= 0;
							if (flag7)
							{
								args.Tooltip = TORTextHelper.GetTextObject("tor_trollcave_party_full", "Your party is full. You cannot recruit any trolls.", false);
								args.IsEnabled = false;
							}
							bool isWounded = Hero.MainHero.IsWounded;
							if (isWounded)
							{
								args.Tooltip = TORTextHelper.GetTextObject("tor_wounded", "You are wounded.", false);
								args.IsEnabled = false;
							}
							flag2 = trollCaveComponent.IsActive;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0008542C File Offset: 0x0008362C
		private bool ClearCaveCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			bool flag = currentSettlement == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				TrollCaveComponent trollCaveComponent = currentSettlement.SettlementComponent as TrollCaveComponent;
				bool flag3 = trollCaveComponent == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
					TrollCaveCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TrollCaveCampaignBehavior>();
					bool flag4 = campaignBehavior != null && campaignBehavior.IsCaveOnCooldown(currentSettlement);
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool isWounded = Hero.MainHero.IsWounded;
						if (isWounded)
						{
							args.Tooltip = TORTextHelper.GetTextObject("tor_wounded", "You are wounded.", false);
							args.IsEnabled = false;
						}
						flag2 = trollCaveComponent.IsActive;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000854D4 File Offset: 0x000836D4
		private void StartClearCave(MenuCallbackArgs args)
		{
			this._isClearingCave = true;
			this._battleTrollCount = 6 + MBRandom.RandomInt(0, 3);
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			TroopRoster strongestAndPriorTroops = MobilePartyHelper.GetStrongestAndPriorTroops(MobileParty.MainParty, 20, false);
			troopRoster.Add(strongestAndPriorTroops);
			this.FilterOutTrolls(troopRoster);
			args.MenuContext.OpenTroopSelection(MobileParty.MainParty.MemberRoster, troopRoster, new Func<CharacterObject, bool>(this.CanSelectTroopForCaveMission), new Action<TroopRoster>(this.OnClearTroopSelectionDone), 20, 0);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00085550 File Offset: 0x00083750
		private void FilterOutTrolls(TroopRoster roster)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_trolls");
			bool flag = @object != null && roster.Contains(@object);
			if (flag)
			{
				roster.RemoveTroop(@object, roster.GetTroopCount(@object), default(UniqueTroopDescriptor), 0);
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0008559C File Offset: 0x0008379C
		private bool CanSelectTroopForCaveMission(CharacterObject character)
		{
			bool flag = character.IsPlayerCharacter || character.IsNotTransferableInHideouts;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = character.StringId == "tor_gs_trolls";
				flag2 = !flag3;
			}
			return flag2;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000855E0 File Offset: 0x000837E0
		private void OnClearTroopSelectionDone(TroopRoster selectedTroops)
		{
			bool flag = selectedTroops == null;
			if (flag)
			{
				GameMenu.SwitchToMenu("trollcave_menu");
			}
			else
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				TrollCaveComponent trollCaveComponent = currentSettlement.SettlementComponent as TrollCaveComponent;
				string text = ((trollCaveComponent != null) ? trollCaveComponent.BattleSceneName : null) ?? "TOR_troll_hideout_01";
				MobileParty mobileParty = TrollCaveDefenderPartyComponent.CreateTrollDefenderParty(currentSettlement, this._battleTrollCount);
				PlayerEncounter.RestartPlayerEncounter(mobileParty.Party, PartyBase.MainParty, false);
				bool flag2 = PlayerEncounter.Battle == null;
				if (flag2)
				{
					PlayerEncounter.StartBattle();
					PlayerEncounter.Update();
				}
				TorMissionManager.OpenTrollCaveMission(selectedTroops, this._battleTrollCount, mobileParty, true, text);
			}
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0008567C File Offset: 0x0008387C
		private void LuringInit(MenuCallbackArgs args)
		{
			this._startWaitTime = CampaignTime.Now;
			this._trollsRecruited = 0;
			this._trollsAggressive = false;
			this.numberOfTroopsFromInteraction = 0;
			MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Meat, -10);
			TextObject textObject = TORTextHelper.GetTextObject("tor_trollcave_luring_progress", "Laying out meat to lure the trolls...", false);
			MBTextManager.SetTextVariable("LURING_PROGRESS_TEXT", textObject, false);
			PlayerEncounter.Current.IsPlayerWaiting = true;
			args.MenuContext.GameMenu.StartWait();
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000856FC File Offset: 0x000838FC
		private void LuringTick(MenuCallbackArgs args, CampaignTime dt)
		{
			float progress = args.MenuContext.GameMenu.Progress;
			int num = (int)this._startWaitTime.ElapsedHoursUntilNow;
			bool flag = num > 0;
			if (flag)
			{
				args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)num * 0.25f);
				bool flag2 = args.MenuContext.GameMenu.Progress != progress;
				if (flag2)
				{
					float num2 = this.CalculateAggressionChance();
					bool flag3 = MBRandom.RandomFloat < num2;
					if (flag3)
					{
						this._trollsAggressive = true;
						args.MenuContext.GameMenu.EndWait();
						args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
						PlayerEncounter.Current.IsPlayerWaiting = false;
						GameMenu.SwitchToMenu("trollcave_attack");
					}
					else
					{
						float num3 = this.CalculateRecruitmentChance();
						bool flag4 = MBRandom.RandomFloat < num3;
						if (flag4)
						{
							int num4 = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount - this._trollsRecruited;
							bool flag5 = num4 > 0;
							if (flag5)
							{
								this._trollsRecruited++;
								this.numberOfTroopsFromInteraction++;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00085838 File Offset: 0x00083A38
		private float CalculateRecruitmentChance()
		{
			float num = 0.1f;
			float num2 = (float)Hero.MainHero.GetSkillValue(DefaultSkills.Scouting) / 1000f;
			return num + num2;
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0008586C File Offset: 0x00083A6C
		private float CalculateAggressionChance()
		{
			float num = 0.05f;
			float num2 = (float)Hero.MainHero.GetSkillValue(DefaultSkills.Scouting) / 4000f;
			return Math.Max(0.01f, num - num2);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000858A8 File Offset: 0x00083AA8
		private void LuringConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			bool flag = !this._trollsAggressive;
			if (flag)
			{
				bool flag2 = this._trollsRecruited > 0;
				if (flag2)
				{
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_trolls");
					bool flag3 = @object != null;
					if (flag3)
					{
						MobileParty.MainParty.MemberRoster.AddToCounts(@object, this._trollsRecruited, false, 0, 0, true, -1);
						CampaignEventDispatcher.Instance.OnTroopRecruited(Hero.MainHero, Settlement.CurrentSettlement, null, @object, this._trollsRecruited);
					}
				}
				GameMenu.SwitchToMenu("trollcave_result_success");
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00085968 File Offset: 0x00083B68
		private void TrollCaveAttackInit(MenuCallbackArgs args)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_trollcave_attack_text", "The trolls have turned aggressive! They emerge from the cave, hungry for more than just meat!", false);
			MBTextManager.SetTextVariable("TROLLCAVE_ATTACK_TEXT", textObject, false);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00085994 File Offset: 0x00083B94
		private void StartTrollBattle(MenuCallbackArgs args)
		{
			this._isClearingCave = false;
			this._battleTrollCount = MBRandom.RandomInt(2, 5);
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			TroopRoster strongestAndPriorTroops = MobilePartyHelper.GetStrongestAndPriorTroops(MobileParty.MainParty, 20, false);
			troopRoster.Add(strongestAndPriorTroops);
			this.FilterOutTrolls(troopRoster);
			args.MenuContext.OpenTroopSelection(MobileParty.MainParty.MemberRoster, troopRoster, new Func<CharacterObject, bool>(this.CanSelectTroopForCaveMission), new Action<TroopRoster>(this.OnTroopSelectionDone), 20, 0);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x00085A0C File Offset: 0x00083C0C
		private void OnTroopSelectionDone(TroopRoster selectedTroops)
		{
			bool flag = selectedTroops == null;
			if (flag)
			{
				GameMenu.SwitchToMenu("trollcave_attack");
			}
			else
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				TrollCaveComponent trollCaveComponent = currentSettlement.SettlementComponent as TrollCaveComponent;
				string text = ((trollCaveComponent != null) ? trollCaveComponent.BattleSceneName : null) ?? "TOR_troll_hideout_01";
				MobileParty mobileParty = TrollCaveDefenderPartyComponent.CreateTrollDefenderParty(currentSettlement, this._battleTrollCount);
				PlayerEncounter.RestartPlayerEncounter(mobileParty.Party, PartyBase.MainParty, false);
				bool flag2 = PlayerEncounter.Battle == null;
				if (flag2)
				{
					PlayerEncounter.StartBattle();
					PlayerEncounter.Update();
				}
				TorMissionManager.OpenTrollCaveMission(selectedTroops, this._battleTrollCount, mobileParty, false, text);
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00085AA8 File Offset: 0x00083CA8
		private void TrollCaveSuccessInit(MenuCallbackArgs args)
		{
			bool flag = this._trollsRecruited > 0;
			if (flag)
			{
				MBTextManager.SetTextVariable("TROLLS_RECRUITED", this._trollsRecruited);
				MBTextManager.SetTextVariable("TROLLCAVE_SUCCESS_RESULT", TORTextHelper.GetTextObject("tor_trollcave_success", "The smell of meat drew {TROLLS_RECRUITED} troll(s) from the depths. They seem content to follow you... for now.", false), false);
			}
			else
			{
				MBTextManager.SetTextVariable("TROLLCAVE_SUCCESS_RESULT", TORTextHelper.GetTextObject("tor_trollcave_no_trolls", "The trolls were not interested in your offerings. Perhaps more meat, or better scouting skills, would help next time.", false), false);
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00085B12 File Offset: 0x00083D12
		private void TrollCaveDefeatInit(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("TROLLCAVE_DEFEAT_TEXT", TORTextHelper.GetTextObject("tor_trollcave_battle_defeat", "The trolls proved too powerful. You barely escaped with your life.", false), false);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00085B31 File Offset: 0x00083D31
		private void TrollCaveRetreatInit(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("TROLLCAVE_RETREAT_TEXT", TORTextHelper.GetTextObject("tor_trollcave_retreat", "You chose to tactical retreat from the scene. Living to fight another day is often the wisest choice when facing such formidable foes.", false), false);
		}

		// Token: 0x0400090B RID: 2315
		private const int MeatCost = 10;

		// Token: 0x0400090C RID: 2316
		private const float TotalWaitHours = 4f;

		// Token: 0x0400090D RID: 2317
		private const string TrollTroopId = "tor_gs_trolls";

		// Token: 0x0400090E RID: 2318
		private const int MaxTroopsForRaid = 20;

		// Token: 0x0400090F RID: 2319
		private const int ClearTrollCount = 6;

		// Token: 0x04000910 RID: 2320
		private const int LuringAttackTrollCountMin = 2;

		// Token: 0x04000911 RID: 2321
		private const int LuringAttackTrollCountMax = 4;

		// Token: 0x04000912 RID: 2322
		private int _trollsRecruited = 0;

		// Token: 0x04000913 RID: 2323
		private bool _trollsAggressive = false;

		// Token: 0x04000914 RID: 2324
		private int _battleTrollCount = 0;

		// Token: 0x04000915 RID: 2325
		private bool _isClearingCave = false;
	}
}
