using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001C9 RID: 457
	public class RaidingSiteMenuLogic : TORBaseSettlementMenuLogic
	{
		// Token: 0x06000E17 RID: 3607 RVA: 0x000831CE File Offset: 0x000813CE
		public RaidingSiteMenuLogic(CampaignGameStarter starter)
			: base(starter)
		{
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x000831D8 File Offset: 0x000813D8
		protected override void AddSettlementMenu(CampaignGameStarter campaignGameStarter)
		{
			this.AddRaidingSiteMenus(campaignGameStarter);
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x000831E4 File Offset: 0x000813E4
		public void AddRaidingSiteMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("raidingsite_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.RaidingSiteMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("raidingsite_menu", "dobattle", "{BATTLE_OPTION_TEXT}", new GameMenuOption.OnConditionDelegate(this.RaidingSiteBattleCondition), new GameMenuOption.OnConsequenceDelegate(this.RaidingSiteBattleConsequence), false, -1, false, null);
			starter.AddGameMenuOption("raidingsite_menu", "leave", "{tor_custom_settlement_menu_leave_str}Leave...", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0008329C File Offset: 0x0008149C
		private void RaidingSiteMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TORBaseSettlementComponent torbaseSettlementComponent = currentSettlement.SettlementComponent as TORBaseSettlementComponent;
			TextObject textObject = (torbaseSettlementComponent.IsActive ? GameTexts.FindText("tor_customsettlement_intro", currentSettlement.StringId) : GameTexts.FindText("tor_customsettlement_disabled", currentSettlement.StringId));
			MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject, false);
			args.MenuContext.SetBackgroundMeshName(torbaseSettlementComponent.BackgroundMeshName);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00083308 File Offset: 0x00081508
		private bool RaidingSiteBattleCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			TORBaseSettlementComponent torbaseSettlementComponent = currentSettlement.SettlementComponent as TORBaseSettlementComponent;
			args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
			TextObject textObject = GameTexts.FindText("tor_customsettlement_battle", currentSettlement.StringId);
			MBTextManager.SetTextVariable("BATTLE_OPTION_TEXT", textObject, false);
			bool isWounded = Hero.MainHero.IsWounded;
			if (isWounded)
			{
				args.Tooltip = TORTextHelper.GetTextObject("tor_wounded", "You are wounded.", false);
				args.IsEnabled = false;
			}
			return torbaseSettlementComponent.IsActive;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00083388 File Offset: 0x00081588
		private void RaidingSiteBattleConsequence(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			BaseRaiderSpawnerComponent baseRaiderSpawnerComponent = currentSettlement.SettlementComponent as BaseRaiderSpawnerComponent;
			Clan clan = currentSettlement.OwnerClan;
			if (clan == null)
			{
				clan = Clan.FindFirst((Clan x) => x.StringId == "chaos_clan_1");
			}
			PartyTemplateObject defaultPartyTemplate = clan.DefaultPartyTemplate;
			int battlePartySize = baseRaiderSpawnerComponent.BattlePartySize;
			MobileParty mobileParty = RaidingPartyComponent.CreateRaidingParty(currentSettlement.StringId + "_defender_party", currentSettlement, "Defenders", defaultPartyTemplate, clan, battlePartySize);
			PlayerEncounter.RestartPlayerEncounter(mobileParty.Party, PartyBase.MainParty, false);
			bool flag = PlayerEncounter.Battle == null;
			if (flag)
			{
				PlayerEncounter.StartBattle();
				PlayerEncounter.Update();
			}
			baseRaiderSpawnerComponent.IsBattleUnderway = true;
			CampaignMission.OpenBattleMission(baseRaiderSpawnerComponent.BattleSceneName, false);
		}
	}
}
