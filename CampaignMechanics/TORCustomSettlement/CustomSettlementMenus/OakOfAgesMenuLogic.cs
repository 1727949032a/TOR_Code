using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.RaiseDead;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001C8 RID: 456
	public class OakOfAgesMenuLogic : TORBaseSettlementMenuLogic
	{
		// Token: 0x06000DC8 RID: 3528 RVA: 0x00080BF4 File Offset: 0x0007EDF4
		public OakOfAgesMenuLogic(CampaignGameStarter campaignGameStarter)
			: base(campaignGameStarter)
		{
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00080CA2 File Offset: 0x0007EEA2
		protected override void AddSettlementMenu(CampaignGameStarter campaignGameStarter)
		{
			this.AddOakOfAgeMenus(campaignGameStarter);
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00080CB0 File Offset: 0x0007EEB0
		private void OakOfAgeMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TORBaseSettlementComponent torbaseSettlementComponent = currentSettlement.SettlementComponent as TORBaseSettlementComponent;
			bool flag = torbaseSettlementComponent == null;
			if (!flag)
			{
				TextObject textObject = (torbaseSettlementComponent.IsActive ? GameTexts.FindText("tor_customsettlement_intro", currentSettlement.StringId) : GameTexts.FindText("tor_customsettlement_disabled", currentSettlement.StringId));
				MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject, false);
				args.MenuContext.SetBackgroundMeshName(torbaseSettlementComponent.BackgroundMeshName);
				MBTextManager.SetTextVariable("FORESTHARMONY", CustomResourceManager.GetResourceObject("ForestHarmony").GetCustomResourceIconAsText(false), false);
				GameTexts.SetVariable("DRYAD_PRICE", 100);
				GameTexts.SetVariable("TREEMAN_PRICE", 1200);
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00080D64 File Offset: 0x0007EF64
		public void AddOakOfAgeMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("oak_of_ages_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.OakOfAgeMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("oak_of_ages_menu", "tree_spirits", "Tree Spirits", delegate(MenuCallbackArgs _)
			{
				_.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return this.IsAsrai();
			}, delegate
			{
				this._currentMenu = "oak_of_ages_tree_spirits_menu";
				GameMenu.SwitchToMenu("oak_of_ages_tree_spirits_menu");
			}, false, 4, false, null);
			starter.AddGameMenuOption("oak_of_ages_menu", "branch", "Branches of the Oak", delegate(MenuCallbackArgs _)
			{
				_.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return this.IsAsrai();
			}, delegate
			{
				this._currentMenu = "oak_of_ages_branches_menu";
				GameMenu.SwitchToMenu("oak_of_ages_branches_menu");
			}, false, 4, false, null);
			starter.AddGameMenuOption("oak_of_ages_menu", "roots", "World roots of the Oak", delegate(MenuCallbackArgs _)
			{
				_.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return this.IsAsrai();
			}, delegate
			{
				this._currentMenu = "oak_of_ages_roots_menu";
				GameMenu.SwitchToMenu("oak_of_ages_roots_menu");
			}, false, 4, false, null);
			starter.AddGameMenuOption("oak_of_ages_menu", "symbols", "Tree Symbols", delegate(MenuCallbackArgs _)
			{
				_.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return this.IsAsrai();
			}, delegate
			{
				this._currentMenu = "oak_of_ages_tree_symbols_menu";
				GameMenu.SwitchToMenu("oak_of_ages_tree_symbols_menu");
			}, false, 4, false, null);
			starter.AddGameMenuOption("oak_of_ages_menu", "leave", "{tor_custom_settlement_menu_leave_str}Leave...", delegate(MenuCallbackArgs args)
			{
				this._currentMenu = "";
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			this.AddBranchesOfTheOakMenu(starter);
			this.AddWorldRootMenu(starter);
			this.AddTreeSymbolMenu(starter);
			this.AddWorldRootsMenus(starter);
			this.AddTreeSpiritMenu(starter);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00080EC8 File Offset: 0x0007F0C8
		private void AddTreeSpiritMenu(CampaignGameStarter starter)
		{
			starter.AddGameMenu("oak_of_ages_tree_spirits_menu", "Communicate with the Tree spirits around the oak.", new OnInitDelegate(this.OakOfAgeMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("oak_of_ages_tree_spirits_menu", "treeSpirits_A", "{tor_custom_settlement_menu_cursed_site_ghost_str}Commune with the forest {DRYAD_PRICE}{FORESTHARMONY}", (MenuCallbackArgs args) => TreeSpiritHelpers.CanBindTreeSpirits() && OakOfAgesMenuLogic.<AddTreeSpiritMenu>g__CanBindDryads|28_11(args), delegate(MenuCallbackArgs _)
			{
				Hero.MainHero.AddCustomResource("ForestHarmony", -100f);
				GameMenu.SwitchToMenu("oak_of_ages_tree_spirits_menu_bind_dryads");
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_tree_spirits_menu", "treeSpirits_B", "Rouse Treemen {TREEMAN_PRICE}{FORESTHARMONY}", (MenuCallbackArgs args) => TreeSpiritHelpers.CanBindTreeSpirits() && OakOfAgesMenuLogic.<AddTreeSpiritMenu>g__CanBindTreeman|28_10(args), new GameMenuOption.OnConsequenceDelegate(OakOfAgesMenuLogic.<AddTreeSpiritMenu>g__AddTreemen|28_13), false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_tree_spirits_menu", "treeSpirits_C", "Relieve (yourself of) Treespirits", null, delegate(MenuCallbackArgs args)
			{
				PartyScreenHelper.OpenScreenAsQuest(TroopRoster.CreateDummyTroopRoster(), TORTextHelper.GetTextObject("tor_oak_of_ages_donated_spirits", "Donated Spirits", false), 500, 0, null, new PartyScreenClosedDelegate(OakOfAgesMenuLogic.<AddTreeSpiritMenu>g__TranferCompleted|28_9), new IsTroopTransferableDelegate(OakOfAgesMenuLogic.<AddTreeSpiritMenu>g__IsTransferableTreeSpirit|28_12), null);
			}, false, -1, false, null);
			starter.AddWaitGameMenu("oak_of_ages_tree_spirits_menu_bind_dryads", "{=str_tor_custom_settlement_cursed_site_ghosts_progress}Performing binding ritual...", delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				this.numberOfTroopsFromInteraction = 0;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.<AddTreeSpiritMenu>g__DryadConsequence|28_15), new OnTickDelegate(this.<AddTreeSpiritMenu>g__BindingTick|28_14), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 8f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("oak_of_ages_tree_spirits_menu", "treeSpiritsMenu_leave", "Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("oak_of_ages_menu");
			}, true, -1, false, null);
			starter.AddGameMenu("dryads_result", "{DRYAD_RESULT}", null, GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("dryads_result", "dryads_result_leave", "back...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate
			{
				GameMenu.SwitchToMenu("oak_of_ages_tree_spirits_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000810D8 File Offset: 0x0007F2D8
		private bool IsAsrai()
		{
			return Hero.MainHero.Culture.StringId == "battania";
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00081104 File Offset: 0x0007F304
		private void AddTreeSymbolMenu(CampaignGameStarter starter)
		{
			starter.AddGameMenu("oak_of_ages_tree_symbols_menu", "Tree Symbols: Choose one Symbol activated for your party. The Symbols provide strong enhancements, yet they will also provide strong disadvantages. Choose wisely, only one Symbol can be active at once.", new OnInitDelegate(this.OakOfAgeMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			MBTextManager.SetTextVariable("TREESYMBOLCHANGECOST", 100);
			MBTextManager.SetTextVariable("TREESYMBOLUNLOCKCOST", 500);
			MBTextManager.SetTextVariable("TREESYMBOLFREEUPGRADE", 400);
			int num = 0;
			using (List<OakOfAgesMenuLogic.TreeSymbol>.Enumerator enumerator = OakOfAgesMenuLogic.TreeSymbols.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					OakOfAgesMenuLogic.TreeSymbol symbol = enumerator.Current;
					starter.AddGameMenuOption("oak_of_ages_tree_symbols_menu", string.Format("treeSymbolMenu_{0}_unlock", num), symbol.UpgradeText.Value, (MenuCallbackArgs args) => this.UnlockTreeSymbolCondition(args, symbol.UpgradeId, symbol.ToolTipText, symbol.Cost, symbol.MinimumLevel), delegate(MenuCallbackArgs _)
					{
						this.UnlockOakUpgrade(symbol.UpgradeId, symbol.Cost);
					}, false, -1, false, null);
					starter.AddGameMenuOption("oak_of_ages_tree_symbols_menu", string.Format("treeSymbolMenu_{0}", num), symbol.ApplyText.Value, (MenuCallbackArgs args) => this.SelectTreeSymbolCondition(args, symbol.UpgradeId, symbol.ToolTipText, 100, true), delegate(MenuCallbackArgs _)
					{
						this.SelectTreeSymbolConsequence(symbol.UpgradeId, 100);
					}, false, -1, false, null);
					num++;
				}
			}
			starter.AddGameMenuOption("oak_of_ages_tree_symbols_menu", "treeSymbolMenu_remove", "Remove symbol", (MenuCallbackArgs _) => this.RemoveSymbolCondition(), delegate(MenuCallbackArgs _)
			{
				this.RemoveSymbolConsequence(true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_tree_symbols_menu", "treeSymbolMenu_chalk", "Magical chalk. {TREESYMBOLFREEUPGRADE}{FORESTHARMONY}", (MenuCallbackArgs args) => this.DefaultUnlockOakUpgradeCondition(args, "WESymbolReduceCosts", 400, TORTextHelper.GetTextObject("tor_oak_upgrade_remove_symbol_costs", "Remove Symbol change costs.{newline}{UPGRADEFAILEDREASON}", false), 0), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WESymbolReduceCosts", 400);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_tree_symbols_menu", "treeSymbolMenu_leave", "Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("oak_of_ages_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0008130C File Offset: 0x0007F50C
		private bool RemoveSymbolCondition()
		{
			foreach (OakOfAgesMenuLogic.TreeSymbol treeSymbol in OakOfAgesMenuLogic.TreeSymbols)
			{
				bool flag = Hero.MainHero.HasAttribute(treeSymbol.UpgradeId);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00081378 File Offset: 0x0007F578
		private void RemoveSymbolConsequence(bool reload = false)
		{
			foreach (OakOfAgesMenuLogic.TreeSymbol treeSymbol in OakOfAgesMenuLogic.TreeSymbols)
			{
				bool flag = Hero.MainHero.HasAttribute(treeSymbol.UpgradeId);
				if (flag)
				{
					Hero.MainHero.RemoveAttribute(treeSymbol.UpgradeId);
				}
			}
			if (reload)
			{
				GameMenu.ActivateGameMenu(this._currentMenu);
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000813FC File Offset: 0x0007F5FC
		private bool DefaultUnlockOakUpgradeCondition(MenuCallbackArgs args, string upgrade, int cost, TextObject toolTipDescription = null, int minimumLevel = 0)
		{
			bool flag = Hero.MainHero.Culture.StringId != "battania";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				string value = toolTipDescription.Value;
				StringBuilder stringBuilder = new StringBuilder();
				args.Tooltip = toolTipDescription;
				bool flag3 = minimumLevel > 0;
				if (flag3)
				{
					bool flag4 = Hero.MainHero.Level < minimumLevel;
					if (flag4)
					{
						args.IsEnabled = false;
						MBTextManager.SetTextVariable("UPGRADEFAILEDREASON", "Requires level " + minimumLevel.ToString(), false);
						stringBuilder.Append("{newline}Requires level " + minimumLevel.ToString());
					}
				}
				bool flag5 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)cost;
				if (flag5)
				{
					stringBuilder.Append("{newline}Not enough harmony");
					args.IsEnabled = false;
				}
				bool flag6 = OakOfAgesMenuLogic.HasUnlockedUpgrade(upgrade);
				if (flag6)
				{
					stringBuilder.Clear();
					stringBuilder.Append("{newline}Upgrade has been already unlocked");
					args.IsEnabled = false;
				}
				bool flag7 = upgrade == "";
				if (flag7)
				{
					stringBuilder.Clear();
					stringBuilder.Append("{newline}No further upgrades available");
					args.IsEnabled = false;
				}
				TextObject textObject = new TextObject(value, null);
				textObject.SetTextVariable("UPGRADEFAILEDREASON", stringBuilder.ToString());
				args.Tooltip = textObject;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00081548 File Offset: 0x0007F748
		private void UnlockOakUpgrade(string upgrade, int cost)
		{
			TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
			campaignBehavior.UnlockOakUpgrade(upgrade);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)cost));
			GameMenu.SwitchToMenu(this._currentMenu);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00081584 File Offset: 0x0007F784
		private static bool HasUnlockedUpgrade(string upgrade)
		{
			TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
			return campaignBehavior.HasUnlockedOakUpgrade(upgrade);
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x000815A8 File Offset: 0x0007F7A8
		private bool UnlockTreeSymbolCondition(MenuCallbackArgs args, string upgrade, TextObject toolTipText, int upgradeCost, int minimumLevel = 0)
		{
			bool flag = OakOfAgesMenuLogic.HasUnlockedUpgrade(upgrade);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = minimumLevel > 0;
				if (flag3)
				{
					bool flag4 = Hero.MainHero.Level < minimumLevel;
					if (flag4)
					{
						return false;
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				bool flag5 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)upgradeCost;
				if (flag5)
				{
					stringBuilder.Append("{newline}Not enough Harmony.");
					args.IsEnabled = false;
				}
				toolTipText.SetTextVariable("UPGRADEFAILEDREASON", stringBuilder.ToString());
				args.Tooltip = toolTipText;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00081638 File Offset: 0x0007F838
		private bool SelectTreeSymbolCondition(MenuCallbackArgs args, string upgrade, TextObject toolTipText, int upgradeCost, bool showAnyway)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = !OakOfAgesMenuLogic.HasUnlockedUpgrade(upgrade);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !OakOfAgesMenuLogic.HasUnlockedUpgrade("WESymbolReduceCosts") && Hero.MainHero.GetCultureSpecificCustomResourceValue() < (float)upgradeCost;
				if (flag3)
				{
					args.IsEnabled = false;
					stringBuilder.Append("{newline}Not enough Harmony.");
				}
				bool flag4 = Hero.MainHero.HasAttribute(upgrade);
				if (flag4)
				{
					if (!showAnyway)
					{
						return false;
					}
					stringBuilder.Clear();
					stringBuilder.Append("{newline}Treesymbol is currently activ");
					args.IsEnabled = false;
				}
				toolTipText.SetTextVariable("UPGRADEFAILEDREASON", stringBuilder.ToString());
				args.Tooltip = toolTipText;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x000816F8 File Offset: 0x0007F8F8
		private void SelectTreeSymbolConsequence(string upgrade, int upgradeCost)
		{
			this.RemoveSymbolConsequence(false);
			Hero.MainHero.AddAttribute(upgrade);
			bool flag = !OakOfAgesMenuLogic.HasUnlockedUpgrade("WESymbolReduceCosts");
			if (flag)
			{
				Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)upgradeCost));
			}
			GameMenu.ActivateGameMenu(this._currentMenu);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00081748 File Offset: 0x0007F948
		private void AddWorldRootMenu(CampaignGameStarter starter)
		{
			starter.AddGameMenu("oak_of_ages_roots_menu", "World Roots : The world roots create a braid of pathways with the oaks Roots. With them the Asrai are allowed to travel world. Help to restablish the roots and travel to roots ends in the old World", new OnInitDelegate(this.OakOfAgeMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			MBTextManager.SetTextVariable("ROOTUNLOCKCOST", 200);
			MBTextManager.SetTextVariable("ROOTTRAVELUPGRADE", 500);
			MBTextManager.SetTextVariable("ROOTRETURNUPGRADE", 750);
			MBTextManager.SetTextVariable("ROOTHEALUPGRADE", 1000);
			MBTextManager.SetTextVariable("WORLDROOTTRAVELCOST", 100);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_arden_unlock", "Unlock Pathway to the Forest of Arden. {ROOTUNLOCKCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootUpgradeCondition(args, 200, "WorldRootTarget_Arden", false), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WorldRootTarget_Arden", 200);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_arden_travel", "Travel to the forest of Arden. {WORLDROOTTRAVELCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootAccessibleCondition(args, 100, "WorldRootTarget_Arden"), delegate(MenuCallbackArgs _)
			{
				this.RootTravelConsequence(this._ardenLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_laurelorn_unlock", "Unlock the pathway to Laurelorn. {ROOTUNLOCKCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootUpgradeCondition(args, 200, "WorldRootTarget_Laurelorn", false), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WorldRootTarget_Laurelorn", 200);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_laurelorn_travel", "Travel to Laurelorn. {WORLDROOTTRAVELCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootAccessibleCondition(args, 100, "WorldRootTarget_Laurelorn"), delegate(MenuCallbackArgs _)
			{
				this.RootTravelConsequence(this._laurelornLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_gryphenWood_unlock", "Unlock the pathway to the Gryphenwood. {ROOTUNLOCKCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootUpgradeCondition(args, 200, "WorldRootTarget_GryphenWood", false), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WorldRootTarget_GryphenWood", 200);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_gryphenWood_travel", "Travel to the Gryphenwood. {WORLDROOTTRAVELCOST}{FORESTHARMONY}", (MenuCallbackArgs args) => this.RootAccessibleCondition(args, 100, "WorldRootTarget_GryphenWood"), delegate(MenuCallbackArgs _)
			{
				this.RootTravelConsequence(this._gryphenWoodLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_internalizePaths", "Internalize the root pathways. {ROOTTRAVELUPGRADE}{FORESTHARMONY}", (MenuCallbackArgs args) => this.DefaultUnlockOakUpgradeCondition(args, "WETravelCostUpgrade", 500, TORTextHelper.GetTextObject("tor_oak_upgrade_reduce_travel_cost", "Reduce the travel cost.{newline}{UPGRADEFAILEDREASON}", false), 0), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WETravelCostUpgrade", 500);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_returnPath", "Establish pathways back to the Oak of Ages. {ROOTRETURNUPGRADE}{FORESTHARMONY}", (MenuCallbackArgs args) => this.DefaultUnlockOakUpgradeCondition(args, "WETravelBackUpgrade", 750, TORTextHelper.GetTextObject("tor_oak_upgrade_return_to_oak", "Return to the Oak from the root exit.{UPGRADEFAILEDREASON}", false), 0), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WETravelBackUpgrade", 750);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_healingRoot", "Healing Aura of roots. {ROOTHEALUPGRADE}{FORESTHARMONY}", (MenuCallbackArgs args) => this.DefaultUnlockOakUpgradeCondition(args, "WETravelHealUpgrade", 750, TORTextHelper.GetTextObject("tor_oak_upgrade_healing_roots", "All troops and heroes are healed upon using the world roots.{newline}{UPGRADEFAILEDREASON}", false), 0), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WETravelHealUpgrade", 1000);
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_roots_menu", "rootMenu_leave", "Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("oak_of_ages_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x000819E0 File Offset: 0x0007FBE0
		private bool RootUpgradeCondition(MenuCallbackArgs args, int upgradeCost, string upgradeId, bool showAnyway = false)
		{
			bool flag = OakOfAgesMenuLogic.HasUnlockedUpgrade(upgradeId);
			bool flag2;
			if (flag)
			{
				if (showAnyway)
				{
					args.IsEnabled = false;
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_we_already_unlocked", "Already unlocked.", false);
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				bool flag3 = Hero.MainHero.GetCultureSpecificCustomResourceValue() >= (float)upgradeCost;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_we_not_enough_harmony", "Not enough Harmony.", false);
					args.IsEnabled = false;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00081A64 File Offset: 0x0007FC64
		private bool RootAccessibleCondition(MenuCallbackArgs args, int travelCost, string upgradeId)
		{
			int num = travelCost;
			bool flag = !OakOfAgesMenuLogic.HasUnlockedUpgrade(upgradeId);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = OakOfAgesMenuLogic.HasUnlockedUpgrade("WETravelCostUpgrade");
				if (flag3)
				{
					num /= 2;
				}
				MBTextManager.SetTextVariable("WORLDROOTTRAVELCOST", num);
				bool flag4 = Hero.MainHero.GetCultureSpecificCustomResourceValue() >= (float)num;
				if (flag4)
				{
					flag2 = true;
				}
				else
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_we_not_enough_harmony_travel", "Not enough Harmony for traveling.", false);
					args.IsEnabled = false;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x00081AE4 File Offset: 0x0007FCE4
		private void RootTravelConsequence(Vec2 location, bool hasTravelCost = true)
		{
			LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
			GameMenu.ExitToLast();
			Campaign.Current.MainParty.Position = NavigationHelper.FindReachablePointAroundPosition(new CampaignVec2(location, true), MobileParty.NavigationType.Default, 0f, 0f, false);
			if (hasTravelCost)
			{
				int num = 100;
				bool flag = OakOfAgesMenuLogic.HasUnlockedUpgrade("WETravelCostUpgrade");
				if (flag)
				{
					num /= 2;
				}
				bool flag2 = Hero.MainHero.Culture.StringId == "eonir" || Hero.MainHero.Culture.StringId == "empire";
				if (flag2)
				{
					num /= 2;
				}
				Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num));
			}
			bool flag3 = OakOfAgesMenuLogic.HasUnlockedUpgrade("WETravelHealUpgrade");
			if (flag3)
			{
				List<Hero> memberHeroes = MobileParty.MainParty.GetMemberHeroes();
				foreach (Hero hero in memberHeroes)
				{
					hero.Heal(1000, false);
				}
				MBList<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
				for (int i = 0; i < troopRoster.Count; i++)
				{
					int woundedNumber = troopRoster[i].WoundedNumber;
					MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(i, 0, -woundedNumber, 0, true);
				}
			}
			MapState mapState = GameStateManager.Current.ActiveState as MapState;
			bool flag4 = mapState != null;
			if (flag4)
			{
				mapState.Handler.ResetCamera(false, true);
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00081C8C File Offset: 0x0007FE8C
		private void AddWorldRootsMenus(CampaignGameStarter starter)
		{
			MBTextManager.SetTextVariable("ROOTRETURNUPGRADE", 750);
			starter.AddGameMenu("worldroots_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.WorldRootsMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("worldroots_menu", "worldroots_travel_maisontaal", "{tor_custom_settlement_menu_leave_str}Travel to Maisontaal", (MenuCallbackArgs args) => this.TravelEonirCondition(args) && Hero.MainHero.CurrentSettlement.StringId == "worldroot_02", delegate(MenuCallbackArgs args)
			{
				this.RootTravelConsequence(this._maisonTaalLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("worldroots_menu", "worldroots_travel_laurelorn", "{tor_custom_settlement_menu_leave_str}Travel to Laurelorn", (MenuCallbackArgs args) => this.TravelEonirCondition(args) && Hero.MainHero.CurrentSettlement.StringId == "worldroot_04", delegate(MenuCallbackArgs args)
			{
				this.RootTravelConsequence(this._laurelornLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("worldroots_menu", "worldroots_travel_athelloren", "{tor_custom_settlement_menu_leave_str}Travel back to Athel Loren...", (MenuCallbackArgs args) => this.TravelBackCondition(args), delegate(MenuCallbackArgs args)
			{
				this.RootTravelConsequence(this._athelLorenLocation, true);
			}, false, -1, false, null);
			starter.AddGameMenuOption("worldroots_menu", "worldroots_return_paths", "Establish pathways back to the Oak of Ages. {ROOTRETURNUPGRADE}{FORESTHARMONY}", (MenuCallbackArgs args) => this.DefaultUnlockOakUpgradeCondition(args, "WETravelBackUpgrade", 750, TORTextHelper.GetTextObject("tor_oak_upgrade_return_to_oak", "Return to the Oak from the root exit.{UPGRADEFAILEDREASON}", false), 0), delegate(MenuCallbackArgs _)
			{
				this.UnlockOakUpgrade("WETravelBackUpgrade", 750);
			}, false, -1, false, null);
			starter.AddGameMenuOption("worldroots_menu", "leave", "{tor_custom_settlement_menu_leave_str}Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.LeaveSettlement();
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00081DEC File Offset: 0x0007FFEC
		private bool TravelEonirCondition(MenuCallbackArgs args)
		{
			bool flag = Hero.MainHero.Culture.StringId != "eonir" && Hero.MainHero.Culture.StringId != "vlandia" && Hero.MainHero.Culture.StringId != "empire";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CustomResource cultureSpecificCustomResource = Hero.MainHero.GetCultureSpecificCustomResource();
				int num = ((Hero.MainHero.StringId == "vlandia") ? 100 : 50);
				bool flag3 = Hero.MainHero.GetCultureSpecificCustomResourceValue() < 50f;
				if (flag3)
				{
					args.IsEnabled = false;
					TextObject textObject = TORTextHelper.GetTextObject("tor_oak_of_ages_not_enough_resource", "Not enough {RESOURCE_NAME}, requires {COST}.", false);
					textObject.SetTextVariable("RESOURCE_NAME", cultureSpecificCustomResource.Name);
					textObject.SetTextVariable("COST", num);
					args.Tooltip = textObject;
					flag2 = true;
				}
				else
				{
					TextObject textObject2 = TORTextHelper.GetTextObject("tor_oak_of_ages_travel_cost", "Travel to target location ({COST} {RESOURCE_ICON}).", false);
					textObject2.SetTextVariable("COST", num);
					textObject2.SetTextVariable("RESOURCE_ICON", cultureSpecificCustomResource.GetCustomResourceIconAsText(false));
					args.Tooltip = textObject2;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00081F20 File Offset: 0x00080120
		private bool TravelBackCondition(MenuCallbackArgs args)
		{
			bool flag = Hero.MainHero.Culture.StringId != "battania";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = OakOfAgesMenuLogic.HasUnlockedUpgrade("WETravelBackUpgrade");
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					args.IsEnabled = false;
					args.Tooltip = TORTextHelper.GetTextObject("tor_oak_of_ages_cant_travel_back", "You can't travel back without the required enhancements.", false);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00081F88 File Offset: 0x00080188
		private void WorldRootsMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TORBaseSettlementComponent torbaseSettlementComponent = currentSettlement.SettlementComponent as TORBaseSettlementComponent;
			TextObject textObject = (torbaseSettlementComponent.IsActive ? GameTexts.FindText("tor_customsettlement_intro", currentSettlement.StringId) : GameTexts.FindText("tor_customsettlement_disabled", currentSettlement.StringId));
			MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject, false);
			bool flag = (Hero.MainHero.Culture.StringId == "eonir" || Hero.MainHero.Culture.StringId == "empire" || Hero.MainHero.Culture.StringId == "vlandia") && currentSettlement.StringId == "worldroot_02";
			if (flag)
			{
				TextObject textObject2 = GameTexts.FindText("tor_customsettlement_intro", currentSettlement.StringId + "b");
				bool flag2 = textObject2 != null;
				if (flag2)
				{
					MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject2, false);
				}
			}
			args.MenuContext.SetBackgroundMeshName(torbaseSettlementComponent.BackgroundMeshName);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x00082098 File Offset: 0x00080298
		private void AddBranchesOfTheOakMenu(CampaignGameStarter starter)
		{
			starter.AddGameMenu("oak_of_ages_branches_menu", "Branches of The Oak", null, GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("oak_of_ages_branches_menu", "branchMenu_A", "Build Outposts. {PARTYSIZEUPGRADECOST}", delegate(MenuCallbackArgs args)
			{
				int num;
				string currentUpgrade = this.GetCurrentUpgrade("WEPartySizeUpgrade", out num);
				bool flag = currentUpgrade != "";
				if (flag)
				{
					GameTexts.SetVariable("PARTYSIZEUPGRADECOST", (100 * (num + 1)).ToString() + "{FORESTHARMONY}");
				}
				else
				{
					GameTexts.SetVariable("PARTYSIZEUPGRADECOST", "");
				}
				return this.DefaultUnlockOakUpgradeCondition(args, currentUpgrade, 100 * (num + 1), TORTextHelper.GetTextObject("tor_oak_upgrade_party_size", "Increase party size by 10%.{newline}{UPGRADEFAILEDREASON}", false), 4 * num);
			}, delegate(MenuCallbackArgs _)
			{
				int num2;
				this.UnlockOakUpgrade(this.GetCurrentUpgrade("WEPartySizeUpgrade", out num2), 100 * (1 + num2));
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_branches_menu", "branchMenu_B", "Strong branches. {HEALTHUPGRADECOST}", delegate(MenuCallbackArgs args)
			{
				int num3;
				string currentUpgrade2 = this.GetCurrentUpgrade("WEHealthUpgrade", out num3);
				bool flag2 = currentUpgrade2 != "";
				if (flag2)
				{
					GameTexts.SetVariable("HEALTHUPGRADECOST", (125 * (num3 + 1)).ToString() + "{FORESTHARMONY}");
				}
				else
				{
					GameTexts.SetVariable("HEALTHUPGRADECOST", "");
				}
				return this.DefaultUnlockOakUpgradeCondition(args, currentUpgrade2, 125 * (num3 + 1), TORTextHelper.GetTextObject("tor_oak_upgrade_health", "Increase maximum health by 10%.{UPGRADEFAILEDREASON}", false), 4 * num3);
			}, delegate(MenuCallbackArgs _)
			{
				int num4;
				this.UnlockOakUpgrade(this.GetCurrentUpgrade("WEHealthUpgrade", out num4), 125 * (1 + num4));
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_branches_menu", "branchMenu_C", "Thriving Leaves. {GAINUPGRADECOST}", delegate(MenuCallbackArgs args)
			{
				int num5;
				string currentUpgrade3 = this.GetCurrentUpgrade("WEGainUpgrade", out num5);
				bool flag3 = currentUpgrade3 != "";
				if (flag3)
				{
					GameTexts.SetVariable("GAINUPGRADECOST", (150 * (num5 + 1)).ToString() + "{FORESTHARMONY}");
				}
				else
				{
					GameTexts.SetVariable("GAINUPGRADECOST", "");
				}
				return this.DefaultUnlockOakUpgradeCondition(args, currentUpgrade3, 150 * (num5 + 1), TORTextHelper.GetTextObject("tor_oak_upgrade_harmony_gain", "Increase the daily harmony gain from settlements by 20%.{UPGRADEFAILEDREASON}", false), 4 * num5);
			}, delegate(MenuCallbackArgs _)
			{
				int num6;
				this.UnlockOakUpgrade(this.GetCurrentUpgrade("WEGainUpgrade", out num6), 150 * (1 + num6));
			}, false, -1, false, null);
			starter.AddGameMenuOption("oak_of_ages_branches_menu", "treeBranchUpgradeMenu_leave", "Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("oak_of_ages_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x000821AC File Offset: 0x000803AC
		private string GetCurrentUpgrade(string upgradeCategory, out int upgradeCount)
		{
			List<string> list = new List<string>();
			Func<string, bool> <>9__0;
			foreach (List<string> list2 in this._upgrades)
			{
				IEnumerable<string> enumerable = list2;
				Func<string, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (string x) => x.Contains(upgradeCategory));
				}
				bool flag = enumerable.Any(func);
				if (flag)
				{
					list = list2;
					break;
				}
			}
			upgradeCount = 0;
			foreach (string text in list)
			{
				bool flag2 = !OakOfAgesMenuLogic.HasUnlockedUpgrade(text);
				if (flag2)
				{
					return text;
				}
				upgradeCount++;
			}
			bool flag3 = list.Count == upgradeCount;
			if (!flag3)
			{
				throw new Exception("Upgrade could not be found");
			}
			return "";
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0008287C File Offset: 0x00080A7C
		[CompilerGenerated]
		internal static void <AddTreeSpiritMenu>g__TranferCompleted|28_9(PartyBase leftownerparty, TroopRoster leftmemberroster, TroopRoster leftprisonroster, PartyBase rightownerparty, TroopRoster rightmemberroster, TroopRoster rightprisonroster, bool fromcancel)
		{
			if (!fromcancel)
			{
				int num = 0;
				foreach (TroopRosterElement troopRosterElement in leftmemberroster.GetTroopRoster())
				{
					bool flag = troopRosterElement.Character.StringId.Contains("dryad");
					if (flag)
					{
						num += 10 * troopRosterElement.Number;
					}
					bool flag2 = troopRosterElement.Character.StringId.Contains("treeman");
					if (flag2)
					{
						num += 100 * troopRosterElement.Number;
					}
				}
				Hero.MainHero.AddCultureSpecificCustomResource((float)num);
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0008293C File Offset: 0x00080B3C
		[CompilerGenerated]
		internal static bool <AddTreeSpiritMenu>g__CanBindTreeman|28_10(MenuCallbackArgs args)
		{
			Hero mainHero = Hero.MainHero;
			args.IsEnabled = mainHero.GetCultureSpecificCustomResourceValue() >= 1200f;
			bool flag = !args.IsEnabled;
			bool flag2;
			if (flag)
			{
				args.Tooltip = TORTextHelper.GetTextObject("tor_oak_of_ages_not_enough_harmony", "You do not have enough Forest Harmony.", false);
				flag2 = true;
			}
			else
			{
				Hero hero = (from x in MobileParty.MainParty.GetMemberHeroes()
					where x.IsSpellSinger()
					select x).MaxBy((Hero x) => x.GetSkillValue(TORSkills.Spellcraft));
				bool flag3 = hero == null || hero.GetSkillValue(TORSkills.Spellcraft) < 100;
				if (flag3)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_oak_of_ages_no_spellsinger", "No sufficiently strong spellsinger present who can convince the spirits to follow you.", false);
					args.IsEnabled = false;
					flag2 = true;
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x00082A28 File Offset: 0x00080C28
		[CompilerGenerated]
		internal static bool <AddTreeSpiritMenu>g__CanBindDryads|28_11(MenuCallbackArgs args)
		{
			args.IsEnabled = Hero.MainHero.GetCultureSpecificCustomResourceValue() >= 100f;
			return true;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00082A58 File Offset: 0x00080C58
		[CompilerGenerated]
		internal static bool <AddTreeSpiritMenu>g__IsTransferableTreeSpirit|28_12(CharacterObject character, PartyScreenLogic.TroopType type, PartyScreenLogic.PartyRosterSide side, PartyBase leftownerparty)
		{
			bool flag = type != PartyScreenLogic.TroopType.Member;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isHero = character.IsHero;
				flag2 = !isHero && character.Culture.StringId == "battania" && !character.IsElf();
			}
			return flag2;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00082AAC File Offset: 0x00080CAC
		[CompilerGenerated]
		internal static void <AddTreeSpiritMenu>g__AddTreemen|28_13(MenuCallbackArgs args)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_we_treeman");
			MobileParty.MainParty.AddElementToMemberRoster(@object, 1, false);
			Hero.MainHero.AddCultureSpecificCustomResource(-1200f);
			GameMenu.ActivateGameMenu("oak_of_ages_tree_spirits_menu");
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00082AF4 File Offset: 0x00080CF4
		[CompilerGenerated]
		private void <AddTreeSpiritMenu>g__BindingTick|28_14(MenuCallbackArgs args, CampaignTime dt)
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
					int num2 = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount;
					bool flag3 = num2 < 1;
					if (!flag3)
					{
						Hero hero = (from x in MobileParty.MainParty.GetMemberHeroes()
							where x.IsSpellSinger()
							select x).MaxBy((Hero x) => x.GetSkillValue(TORSkills.Spellcraft));
						float successChance = TreeSpiritHelpers.GetSuccessChance(hero);
						bool flag4 = MBRandom.RandomFloat > successChance;
						if (!flag4)
						{
							int num3 = MBRandom.RandomInt(1, 3);
							bool flag5 = num2 < num3;
							if (flag5)
							{
								num3 = num2;
							}
							CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_we_dryad");
							bool flag6 = @object != null;
							if (flag6)
							{
								MobileParty.MainParty.MemberRoster.AddToCounts(@object, num3, false, 0, 0, true, -1);
								CampaignEventDispatcher.Instance.OnTroopRecruited(Hero.MainHero, Settlement.CurrentSettlement, null, @object, num3);
								this.numberOfTroopsFromInteraction += num3;
							}
							else
							{
								TORCommon.Log("OakOfAgesMenuLogic : dryad character object not found", LogLevel.Warn);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00082C94 File Offset: 0x00080E94
		[CompilerGenerated]
		private void <AddTreeSpiritMenu>g__DryadConsequence|28_15(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			bool flag = this.numberOfTroopsFromInteraction == 0;
			if (flag)
			{
				GameTexts.SetVariable("DRYAD_RESULT", "You were unable to bind any tree spirits");
			}
			else
			{
				GameTexts.SetVariable("NUMBEROFTROOPS", this.numberOfTroopsFromInteraction);
				GameTexts.SetVariable("DRYAD_RESULT", "You were able to bind {NUMBEROFTROOPS} dryads to your party.");
			}
			GameMenu.SwitchToMenu("dryads_result");
		}

		// Token: 0x040008ED RID: 2285
		private const int TreemanPrice = 1200;

		// Token: 0x040008EE RID: 2286
		private const int DryadPrice = 100;

		// Token: 0x040008EF RID: 2287
		private const int PartySizeUpgradeCost = 100;

		// Token: 0x040008F0 RID: 2288
		private const int HealthUpgradeCost = 125;

		// Token: 0x040008F1 RID: 2289
		private const int GainUpgradeCost = 150;

		// Token: 0x040008F2 RID: 2290
		private const int TravelCost = 100;

		// Token: 0x040008F3 RID: 2291
		private const int RootUnlockCost = 200;

		// Token: 0x040008F4 RID: 2292
		private const int RootTravelCostReductionUpgradeCost = 500;

		// Token: 0x040008F5 RID: 2293
		private const int RootTravelBackUpgradeCost = 750;

		// Token: 0x040008F6 RID: 2294
		private const int RootHealUpgradeCost = 1000;

		// Token: 0x040008F7 RID: 2295
		private readonly Vec2 _ardenLocation = new Vec2(945.4077f, 1111.009f);

		// Token: 0x040008F8 RID: 2296
		private readonly Vec2 _laurelornLocation = new Vec2(1260.19f, 1288.84f);

		// Token: 0x040008F9 RID: 2297
		private readonly Vec2 _gryphenWoodLocation = new Vec2(1606.698f, 1133.905f);

		// Token: 0x040008FA RID: 2298
		private readonly Vec2 _athelLorenLocation = new Vec2(1238.435f, 778.6498f);

		// Token: 0x040008FB RID: 2299
		private readonly Vec2 _maisonTaalLocation = new Vec2(1228.051f, 973.7142f);

		// Token: 0x040008FC RID: 2300
		private const int TreeSymbolChangeCost = 100;

		// Token: 0x040008FD RID: 2301
		private const int TreeSymbolUnlockCosts = 500;

		// Token: 0x040008FE RID: 2302
		private const int TreeSymbolUpgradeNoCost = 400;

		// Token: 0x040008FF RID: 2303
		private string _currentMenu;

		// Token: 0x04000900 RID: 2304
		private static readonly List<string> PartyUpgradeAttributes = new List<string>(5) { "WEPartySizeUpgrade1", "WEPartySizeUpgrade2", "WEPartySizeUpgrade3", "WEPartySizeUpgrade4", "WEPartySizeUpgrade5" };

		// Token: 0x04000901 RID: 2305
		public static readonly List<string> MaximumHealthUpgradeAttributes = new List<string>(5) { "WEHealthUpgrade1", "WEHealthUpgrade2", "WEHealthUpgrade3", "WEHealthUpgrade4", "WEHealthUpgrade5" };

		// Token: 0x04000902 RID: 2306
		public static readonly List<string> CustomResourceGainUpgrades = new List<string>(5) { "WEGainUpgrade1", "WEGainUpgrade2", "WEGainUpgrade3", "WEGainUpgrade4", "WEGainUpgrade5" };

		// Token: 0x04000903 RID: 2307
		private static readonly List<OakOfAgesMenuLogic.TreeSymbol> TreeSymbols = new List<OakOfAgesMenuLogic.TreeSymbol>(7)
		{
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEKithbandSymbol",
				Cost = 500,
				MinimumLevel = 0,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_kithband_unlock", "Decipher the Symbol of the Kithband. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_kithband_apply", "Apply the Symbol of the Kithband. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEKithbandSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEWardancerSymbol",
				Cost = 500,
				MinimumLevel = 0,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_wardancer_unlock", "Decipher the Symbol of the Wardancer. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_wardancer_apply", "Apply the Symbol of the Wardancer. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEWardancerSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WETreekinSymbol",
				Cost = 500,
				MinimumLevel = 0,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_treekin_unlock", "Decipher the Symbol of the Treekin. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_treekin_apply", "Apply the Symbol of the Treekin. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WETreekinSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEOrionSymbol",
				Cost = 500,
				MinimumLevel = 15,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_orion_unlock", "Decipher the Symbol of Orion. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_orion_apply", "Apply the Symbol of Orion. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEOrionSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEArielSymbol",
				Cost = 500,
				MinimumLevel = 15,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_ariel_unlock", "Decipher the Symbol of Ariel. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_ariel_apply", "Apply the Symbol of Ariel. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEArielSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEWandererSymbol",
				Cost = 500,
				MinimumLevel = 15,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_wanderer_unlock", "Decipher the Symbol of the Wanderer. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_wanderer_apply", "Apply the Symbol of the Wanderer. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEWandererSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			},
			new OakOfAgesMenuLogic.TreeSymbol
			{
				UpgradeId = "WEDurthuSymbol",
				Cost = 500,
				MinimumLevel = 20,
				UpgradeText = TORTextHelper.GetTextObject("tor_oak_symbol_durthu_unlock", "Decipher the Symbol of Durthu. {TREESYMBOLUNLOCKCOST}{FORESTHARMONY}", false),
				ApplyText = TORTextHelper.GetTextObject("tor_oak_symbol_durthu_apply", "Apply the Symbol of Durthu. {TREESYMBOLCHANGECOST}{FORESTHARMONY}", false),
				ToolTipText = new TextObject(GameTexts.FindText("tor_treesymbol_description", "WEDurthuSymbol").Value + "{UPGRADEFAILEDREASON}", null)
			}
		};

		// Token: 0x04000904 RID: 2308
		private readonly List<List<string>> _upgrades = new List<List<string>>(3)
		{
			OakOfAgesMenuLogic.PartyUpgradeAttributes,
			OakOfAgesMenuLogic.MaximumHealthUpgradeAttributes,
			OakOfAgesMenuLogic.CustomResourceGainUpgrades
		};

		// Token: 0x020004AF RID: 1199
		private class TreeSymbol
		{
			// Token: 0x17000418 RID: 1048
			// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000EC164 File Offset: 0x000EA364
			// (set) Token: 0x060021E3 RID: 8675 RVA: 0x000EC16C File Offset: 0x000EA36C
			public int Cost { get; set; }

			// Token: 0x17000419 RID: 1049
			// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000EC175 File Offset: 0x000EA375
			// (set) Token: 0x060021E5 RID: 8677 RVA: 0x000EC17D File Offset: 0x000EA37D
			public string UpgradeId { get; set; }

			// Token: 0x1700041A RID: 1050
			// (get) Token: 0x060021E6 RID: 8678 RVA: 0x000EC186 File Offset: 0x000EA386
			// (set) Token: 0x060021E7 RID: 8679 RVA: 0x000EC18E File Offset: 0x000EA38E
			public int MinimumLevel { get; set; }

			// Token: 0x040014A2 RID: 5282
			public TextObject ToolTipText = TextObject.GetEmpty();

			// Token: 0x040014A3 RID: 5283
			public TextObject UpgradeText = TextObject.GetEmpty();

			// Token: 0x040014A4 RID: 5284
			public TextObject ApplyText = TextObject.GetEmpty();
		}
	}
}
