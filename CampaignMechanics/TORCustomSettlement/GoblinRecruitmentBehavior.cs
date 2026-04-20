using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Missions;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001B6 RID: 438
	public class GoblinRecruitmentBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D11 RID: 3345 RVA: 0x0007A5B0 File Offset: 0x000787B0
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
			CampaignEvents.OnUnitRecruitedEvent.AddNonSerializedListener(this, new Action<CharacterObject, int>(this.OnOrcRecruitedAddGoblins));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.AddExtraGoblinsForOrcRecruitment));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.OnAIOrcRecruitedAddGoblins));
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0007A638 File Offset: 0x00078838
		private void AddExtraGoblinsForOrcRecruitment(MobileParty party, Settlement settlement)
		{
			bool flag = party != MobileParty.MainParty;
			if (!flag)
			{
				bool flag2 = this._pendingGoblins <= 0;
				if (!flag2)
				{
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
					bool flag3 = @object == null;
					if (flag3)
					{
						this._pendingGoblins = 0;
					}
					else
					{
						int num = party.Party.PartySizeLimit - party.Party.NumberOfAllMembers;
						int num2 = Math.Min(this._pendingGoblins, Math.Max(0, num));
						this._pendingGoblins = 0;
						bool flag4 = num2 > 0;
						if (flag4)
						{
							party.AddElementToMemberRoster(@object, num2, false);
							TextObject textObject = TORTextHelper.GetTextObject("tor_goblin_orc_recruitment_message", "{GOBLIN_COUNT} goblin(s) joined by recruiting da big boys!", false);
							textObject.SetTextVariable("GOBLIN_COUNT", num2);
							InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), Colors.Green));
						}
					}
				}
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0007A714 File Offset: 0x00078914
		private void OnOrcRecruitedAddGoblins(CharacterObject troop, int amount)
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			if (!flag)
			{
				bool flag2 = !troop.IsOrc();
				if (!flag2)
				{
					this._pendingGoblins += this.CalculateGoblinsForOrcs(amount);
				}
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0007A764 File Offset: 0x00078964
		private void OnAIOrcRecruitedAddGoblins(Hero recruiter, Settlement settlement, Hero recruitmentSource, CharacterObject troop, int amount)
		{
			bool flag = recruiter == null || recruiter == Hero.MainHero;
			if (!flag)
			{
				CultureObject culture = recruiter.Culture;
				bool flag2 = ((culture != null) ? culture.StringId : null) != "aserai";
				if (!flag2)
				{
					bool flag3 = !troop.IsOrc();
					if (!flag3)
					{
						bool flag4 = recruiter.PartyBelongedTo == null;
						if (!flag4)
						{
							MobileParty partyBelongedTo = recruiter.PartyBelongedTo;
							int num = partyBelongedTo.Party.PartySizeLimit - partyBelongedTo.Party.NumberOfAllMembers;
							bool flag5 = num <= 0;
							if (!flag5)
							{
								CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
								bool flag6 = @object == null;
								if (!flag6)
								{
									int num2 = Math.Min(this.CalculateGoblinsForOrcs(amount), num);
									bool flag7 = num2 > 0;
									if (flag7)
									{
										partyBelongedTo.AddElementToMemberRoster(@object, num2, false);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0007A848 File Offset: 0x00078A48
		private int CalculateGoblinsForOrcs(int orcAmount)
		{
			int num = 0;
			for (int i = 0; i < orcAmount; i++)
			{
				num += MBRandom.RandomInt(0, 3);
			}
			return num;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0007A87C File Offset: 0x00078A7C
		private void OnBattleEnded(MapEvent mapEvent)
		{
			bool flag = this._isMissionStarted && mapEvent.WinningSide == mapEvent.PlayerSide;
			if (flag)
			{
				this._isMissionStarted = false;
				int num;
				this.AddGoblinsToParty(out num);
			}
			else
			{
				bool isMissionStarted = this._isMissionStarted;
				if (isMissionStarted)
				{
					this._isMissionStarted = false;
				}
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0007A8D0 File Offset: 0x00078AD0
		private void AfterSessionLaunched(CampaignGameStarter obj)
		{
			GameMenu gameMenu = Campaign.Current.GameMenuManager.GetGameMenu("town_artisan");
			TORSettlementMenuHelpers.RearrangeTownMenus(gameMenu, "town_goblin_recruitment", "town_artisan_enchanting", false);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0007A905 File Offset: 0x00078B05
		private void OnSessionStart(CampaignGameStarter starter)
		{
			this.AddTownMenuButton(starter);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0007A910 File Offset: 0x00078B10
		private void AddTownMenuButton(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("town_artisan", "town_goblin_recruitment", GameTexts.FindText("tor_goblin_recruitment_start", null).ToString(), delegate(MenuCallbackArgs args)
			{
				bool flag = Hero.MainHero.Culture.StringId != "aserai";
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
					bool flag3 = this.CanStartGoblinRecruitment();
					TextObject textObject;
					bool flag4 = this.ShouldBeDisabled(flag3, out textObject);
					bool flag5 = flag4;
					if (flag5)
					{
						flag3 = false;
					}
					flag2 = MenuHelper.SetOptionProperties(args, flag3, flag4, textObject ?? TextObject.GetEmpty());
				}
				return flag2;
			}, delegate(MenuCallbackArgs args)
			{
				string stringId = Settlement.CurrentSettlement.StringId;
				this._goblinRecruitmentCooldowns[stringId] = CampaignTime.Now;
				GameMenu.SwitchToMenu("goblin_recruitment_waiting");
			}, false, 8, false, null);
			this.AddGoblinRecruitmentResultMenus(starter);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0007A964 File Offset: 0x00078B64
		private void AddGoblinRecruitmentResultMenus(CampaignGameStarter starter)
		{
			starter.AddWaitGameMenu("goblin_recruitment_waiting", "Looking for goblins...", delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.WaitingConsequence), new OnTickDelegate(this.GoblinSearchTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, this._maximumWaitTime, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("goblin_encounter", "{GOBLIN_ENCOUNTER_DESCRIPTION}", new OnInitDelegate(this.SetGoblinEncounter), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("goblin_encounter", "goblin_encounter_continue", GameTexts.FindText("tor_goblin_encounter_continue", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				this.HandleGoblinEncounter();
			}, false, -1, false, null);
			starter.AddGameMenu("goblin_bullying_success", "{GOBLIN_BULLYING_DESCRIPTION}", new OnInitDelegate(this.SetBullyingSuccess), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("goblin_bullying_success", "goblin_bullying_accept", GameTexts.FindText("tor_goblin_bullying_accept", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, false, -1, false, null);
			starter.AddGameMenu("goblin_fight_victory", "{GOBLIN_FIGHT_VICTORY_DESCRIPTION}", new OnInitDelegate(this.SetFightVictory), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("goblin_fight_victory", "goblin_fight_accept", GameTexts.FindText("tor_goblin_fight_victory_accept", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, false, -1, false, null);
			starter.AddGameMenu("goblin_fight_defeat", "{GOBLIN_FIGHT_DEFEAT_DESCRIPTION}", new OnInitDelegate(this.SetFightDefeat), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("goblin_fight_defeat", "goblin_fight_defeat_accept", GameTexts.FindText("tor_goblin_fight_defeat_accept", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, false, -1, false, null);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0007ABAC File Offset: 0x00078DAC
		private bool ShouldBeDisabled(bool canRecruit, out TextObject disableReason)
		{
			disableReason = null;
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = Hero.MainHero.PartyBelongedTo.MemberRoster.TotalManCount >= Hero.MainHero.PartyBelongedTo.Party.PartySizeLimit;
				if (flag3)
				{
					disableReason = GameTexts.FindText("tor_goblin_recruitment_party_full", null);
					flag2 = true;
				}
				else
				{
					if (canRecruit)
					{
						string stringId = Settlement.CurrentSettlement.StringId;
						bool flag4 = this._goblinRecruitmentCooldowns.ContainsKey(stringId);
						if (flag4)
						{
							CampaignTime campaignTime = this._goblinRecruitmentCooldowns[stringId];
							CampaignTime campaignTime2 = CampaignTime.Weeks(2f);
							float elapsedHoursUntilNow = campaignTime.ElapsedHoursUntilNow;
							bool flag5 = (double)elapsedHoursUntilNow < campaignTime2.ToHours;
							if (flag5)
							{
								double num = campaignTime2.ToHours - (double)elapsedHoursUntilNow;
								int num2 = (int)Math.Ceiling(num / 24.0);
								TextObject textObject = GameTexts.FindText("tor_goblin_recruitment_cooldown", null);
								textObject.SetTextVariable("COOLDOWN_DAYS", num2);
								disableReason = textObject;
								return true;
							}
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0007ACD4 File Offset: 0x00078ED4
		private bool CanStartGoblinRecruitment()
		{
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				string text;
				if (currentSettlement == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = currentSettlement.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag3 = text != "aserai";
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = !Settlement.CurrentSettlement.IsTown;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = Hero.MainHero.PartyBelongedTo.MemberRoster.TotalManCount >= Hero.MainHero.PartyBelongedTo.Party.PartySizeLimit;
						flag2 = !flag5;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0007AD8C File Offset: 0x00078F8C
		private void WaitingConsequence(MenuCallbackArgs args)
		{
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			InformationManager.DisplayMessage(new InformationMessage(GameTexts.FindText("tor_goblin_recruitment_no_goblins", null).ToString()));
			GameMenu.SwitchToMenu("town_artisan");
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0007ADE8 File Offset: 0x00078FE8
		private void GoblinSearchTick(MenuCallbackArgs args, CampaignTime dt)
		{
			float progress = args.MenuContext.GameMenu.Progress;
			float elapsedHoursUntilNow = this._startWaitTime.ElapsedHoursUntilNow;
			bool flag = elapsedHoursUntilNow > 0f;
			if (flag)
			{
				args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(elapsedHoursUntilNow / this._maximumWaitTime);
				bool flag2 = args.MenuContext.GameMenu.Progress != progress;
				if (flag2)
				{
					float num = 0.15f + elapsedHoursUntilNow / this._maximumWaitTime * 0.35f;
					bool flag3 = MBRandom.RandomFloat < num;
					if (flag3)
					{
						args.MenuContext.GameMenu.EndWait();
						args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
						GameMenu.SwitchToMenu("goblin_encounter");
					}
				}
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0007AEB4 File Offset: 0x000790B4
		private void SetGoblinEncounter(MenuCallbackArgs args)
		{
			TextObject textObject = GameTexts.FindText("tor_goblin_encounter_desc", null);
			MBTextManager.SetTextVariable("GOBLIN_ENCOUNTER_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0007AEDC File Offset: 0x000790DC
		private void HandleGoblinEncounter()
		{
			float num = this.CalculatePartyStrength();
			float num2 = 100f * MBRandom.RandomFloatRanged(0.8f, 1.3f);
			bool flag = num >= num2;
			if (flag)
			{
				this.BullyGoblins();
			}
			else
			{
				this.StartGoblinFight();
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0007AF28 File Offset: 0x00079128
		private float CalculatePartyStrength()
		{
			float num = 0f;
			foreach (TroopRosterElement troopRosterElement in Hero.MainHero.PartyBelongedTo.MemberRoster.GetTroopRoster())
			{
				CharacterObject character = troopRosterElement.Character;
				int number = troopRosterElement.Number;
				float num2 = (float)(character.Tier + 1) * 10f;
				num += num2 * (float)number;
			}
			return num;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0007AFC0 File Offset: 0x000791C0
		private void BullyGoblins()
		{
			GameMenu.SwitchToMenu("goblin_bullying_success");
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0007AFD0 File Offset: 0x000791D0
		private void StartGoblinFight()
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
			foreach (Hero hero in Hero.MainHero.PartyBelongedTo.GetMemberHeroes())
			{
				troopRoster.AddToCounts(hero.CharacterObject, 1, false, 0, 0, true, -1);
			}
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
			bool flag = @object == null;
			if (!flag)
			{
				int num = (int)(15f * MBRandom.RandomFloatRanged(0.7f, 1.4f));
				troopRoster2.AddToCounts(@object, num, false, 0, 0, true, -1);
				Location locationWithId = LocationComplex.Current.GetLocationWithId("tavern");
				this._isMissionStarted = true;
				Mission mission = TorMissionManager.OpenBrawlFightMission(locationWithId, troopRoster, troopRoster2, num, new Action<BrawlMissionResult>(this.OnGoblinFightEnd));
				mission.DoesMissionRequireCivilianEquipment = false;
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0007B0C8 File Offset: 0x000792C8
		private void OnGoblinFightEnd(BrawlMissionResult result)
		{
			this._isMissionStarted = false;
			bool playerVictory = result.PlayerVictory;
			if (playerVictory)
			{
				GameMenu.SwitchToMenu("goblin_fight_victory");
			}
			else
			{
				GameMenu.SwitchToMenu("goblin_fight_defeat");
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0007B104 File Offset: 0x00079304
		private void AddGoblinsToParty(out int goblinsToAdd)
		{
			goblinsToAdd = 0;
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
			bool flag = @object != null;
			if (flag)
			{
				int num = MBRandom.RandomInt(3, 8);
				goblinsToAdd = (int)((float)num * MBRandom.RandomFloatRanged(0.8f, 1.5f));
				Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(@object, goblinsToAdd, false, 0, 0, true, -1);
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0007B16C File Offset: 0x0007936C
		private void SetBullyingSuccess(MenuCallbackArgs args)
		{
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
			int num = MBRandom.RandomInt(5, 12);
			int num2 = (int)((float)num * MBRandom.RandomFloatRanged(0.7f, 1.4f));
			bool flag = @object != null;
			if (flag)
			{
				Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(@object, num2, false, 0, 0, true, -1);
			}
			int num3 = MBRandom.RandomInt(10, 25);
			int num4 = (int)((float)num3 * MBRandom.RandomFloatRanged(0.8f, 1.3f));
			Hero.MainHero.AddCultureSpecificCustomResource((float)num4);
			GameTexts.SetVariable("GOBLINS_RECRUITED", num2);
			GameTexts.SetVariable("TEEF_REWARD", num4);
			GameTexts.SetVariable("CR_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			TextObject textObject = GameTexts.FindText("tor_goblin_bullying_success_desc", null);
			MBTextManager.SetTextVariable("GOBLIN_BULLYING_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0007B24C File Offset: 0x0007944C
		private void SetFightVictory(MenuCallbackArgs args)
		{
			int num;
			this.AddGoblinsToParty(out num);
			int num2 = MBRandom.RandomInt(5, 15);
			int num3 = (int)((float)num2 * MBRandom.RandomFloatRanged(0.7f, 1.2f));
			Hero.MainHero.AddCultureSpecificCustomResource((float)num3);
			GameTexts.SetVariable("GOBLINS_RECRUITED", num);
			GameTexts.SetVariable("TEEF_REWARD", num3);
			GameTexts.SetVariable("CR_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			TextObject textObject = GameTexts.FindText("tor_goblin_fight_victory_desc", null);
			MBTextManager.SetTextVariable("GOBLIN_FIGHT_VICTORY_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0007B2DC File Offset: 0x000794DC
		private void SetFightDefeat(MenuCallbackArgs args)
		{
			int num = MBRandom.RandomInt(15, 30);
			int num2 = (int)((float)num * MBRandom.RandomFloatRanged(0.8f, 1.4f));
			int num3 = MBRandom.RandomInt(5, 15);
			int num4 = (int)((float)num3 * MBRandom.RandomFloatRanged(0.7f, 1.3f));
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num2));
			Clan.PlayerClan.AddRenown((float)(-(float)num4), true);
			string text = "tor_gs_orc_boy";
			CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(text);
			bool flag = @object != null;
			if (flag)
			{
				int troopCount = Hero.MainHero.PartyBelongedTo.MemberRoster.GetTroopCount(@object);
				bool flag2 = troopCount > 0;
				if (flag2)
				{
					int num5 = MBRandom.RandomInt(1, Math.Min(3, troopCount));
					Hero.MainHero.PartyBelongedTo.MemberRoster.AddToCounts(@object, -num5, false, 0, 0, true, -1);
					GameTexts.SetVariable("ORC_BOYS_LEFT", num5);
				}
				else
				{
					GameTexts.SetVariable("ORC_BOYS_LEFT", 0);
				}
			}
			GameTexts.SetVariable("TEEF_LOSS", num2);
			GameTexts.SetVariable("RENOWN_LOSS", num4);
			GameTexts.SetVariable("CR_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			TextObject textObject = GameTexts.FindText("tor_goblin_fight_defeat_desc", null);
			MBTextManager.SetTextVariable("GOBLIN_FIGHT_DEFEAT_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0007B423 File Offset: 0x00079623
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_goblinRecruitmentCooldowns", ref this._goblinRecruitmentCooldowns);
		}

		// Token: 0x040008BB RID: 2235
		private bool _isMissionStarted;

		// Token: 0x040008BC RID: 2236
		private const string _goblinTroopId = "tor_gs_goblin";

		// Token: 0x040008BD RID: 2237
		private const int _basePartyStrengthThreshold = 100;

		// Token: 0x040008BE RID: 2238
		private const int _baseGoblinGroupSize = 15;

		// Token: 0x040008BF RID: 2239
		private float _maximumWaitTime = 1f;

		// Token: 0x040008C0 RID: 2240
		private CampaignTime _startWaitTime;

		// Token: 0x040008C1 RID: 2241
		private float _progress;

		// Token: 0x040008C2 RID: 2242
		private Dictionary<string, CampaignTime> _goblinRecruitmentCooldowns = new Dictionary<string, CampaignTime>();

		// Token: 0x040008C3 RID: 2243
		private int _pendingGoblins = 0;
	}
}
