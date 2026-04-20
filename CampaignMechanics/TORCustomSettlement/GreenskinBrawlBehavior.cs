using System;
using System.Collections.Generic;
using System.Text;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Missions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001B7 RID: 439
	public class GreenskinBrawlBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D2F RID: 3375 RVA: 0x0007B52C File Offset: 0x0007972C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionStart));
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.AfterSessionLaunched));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnBattleEnded));
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0007B584 File Offset: 0x00079784
		private void OnBattleEnded(MapEvent mapevent)
		{
			bool flag = this._isMissionStarted && mapevent.WinningSide == mapevent.PlayerSide;
			if (flag)
			{
				this._isMissionStarted = false;
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0007B5B8 File Offset: 0x000797B8
		private void AfterSessionLaunched(CampaignGameStarter obj)
		{
			GameMenu gameMenu = Campaign.Current.GameMenuManager.GetGameMenu("town");
			TORSettlementMenuHelpers.RearrangeTownMenus(gameMenu, "town_greenskin_brawl", "recruit_volunteers", false);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0007B5ED File Offset: 0x000797ED
		private void OnSessionStart(CampaignGameStarter starter)
		{
			this.AddTownMenuButton(starter);
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0007B5F8 File Offset: 0x000797F8
		private void AddTownMenuButton(CampaignGameStarter starter)
		{
			CultureObject culture = Hero.MainHero.Culture;
			starter.AddGameMenuOption("town", "town_greenskin_brawl", GameTexts.FindText("tor_greenskin_brawl_start", null).ToString(), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
				bool flag = this.CanStartBrawl();
				TextObject textObject;
				bool flag2 = this.ShouldBeDisabled(flag, out textObject);
				bool flag3 = Hero.MainHero.IsEnlisted();
				bool flag4 = flag && flag3;
				bool flag5;
				if (flag4)
				{
					TextObject textObject2 = GameTexts.FindText("tor_greenskin_brawl_disabled_hireling", null);
					flag5 = MenuHelper.SetOptionProperties(args, false, true, textObject2);
				}
				else
				{
					bool flag6 = flag2;
					if (flag6)
					{
						flag = false;
					}
					flag5 = MenuHelper.SetOptionProperties(args, flag, flag2, textObject ?? TextObject.GetEmpty());
				}
				return flag5;
			}, delegate(MenuCallbackArgs args)
			{
				this.StartBrawl();
			}, false, 7, false, null);
			this.AddBrawlResultMenus(starter);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0007B658 File Offset: 0x00079858
		private bool ShouldBeDisabled(bool canBrawl, out TextObject disableReason)
		{
			disableReason = null;
			bool flag = Hero.MainHero.Culture.StringId != "aserai";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				if (canBrawl)
				{
					string stringId = Settlement.CurrentSettlement.StringId;
					bool flag3 = this._brawlCooldowns.ContainsKey(stringId);
					if (flag3)
					{
						CampaignTime campaignTime = this._brawlCooldowns[stringId];
						CampaignTime campaignTime2 = CampaignTime.Weeks(1f);
						float elapsedHoursUntilNow = campaignTime.ElapsedHoursUntilNow;
						bool flag4 = (double)elapsedHoursUntilNow < campaignTime2.ToHours;
						if (flag4)
						{
							double num = campaignTime2.ToHours - (double)elapsedHoursUntilNow;
							int num2 = (int)Math.Ceiling(num / 24.0);
							TextObject textObject = GameTexts.FindText("tor_greenskin_brawl_disabled", null);
							textObject.SetTextVariable("COOLDOWN_DAYS", num2);
							disableReason = textObject;
							return true;
						}
					}
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0007B738 File Offset: 0x00079938
		private void AddBrawlResultMenus(CampaignGameStarter starter)
		{
			TextObject textObject = GameTexts.FindText("tor_greenskin_brawl_intro", null);
			starter.AddGameMenu("brawl_victory", "{BRAWL_WIN_DESCRIPTION}", new OnInitDelegate(this.CalculateWinResult), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("brawl_victory", "brawl_victory_accept", GameTexts.FindText("tor_greenskin_brawl_victory_accept", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, false, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, false, -1, false, null);
			starter.AddGameMenu("brawl_defeat", "{BRAWL_DEFEAT_DESCRIPTION}", new OnInitDelegate(this.SetDefeat), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("brawl_defeat", "brawl_defeat_accept", GameTexts.FindText("tor_greenskin_brawl_defeat_accept", null).ToString(), (MenuCallbackArgs args) => MenuHelper.SetOptionProperties(args, true, true, TextObject.GetEmpty()), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("town");
			}, false, -1, false, null);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0007B858 File Offset: 0x00079A58
		private bool CanStartBrawl()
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
					bool flag4;
					if (Settlement.CurrentSettlement.IsTown)
					{
						Town town = Settlement.CurrentSettlement.Town;
						if (town == null)
						{
							flag4 = false;
						}
						else
						{
							MobileParty garrisonParty = town.GarrisonParty;
							int? num;
							if (garrisonParty == null)
							{
								num = null;
							}
							else
							{
								TroopRoster memberRoster = garrisonParty.MemberRoster;
								num = ((memberRoster != null) ? new int?(memberRoster.TotalManCount) : null);
							}
							int? num2 = num;
							int num3 = 0;
							flag4 = (num2.GetValueOrDefault() <= num3) & (num2 != null);
						}
					}
					else
					{
						flag4 = true;
					}
					bool flag5 = flag4;
					flag2 = !flag5;
				}
			}
			return flag2;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0007B938 File Offset: 0x00079B38
		private void StartBrawl()
		{
			string stringId = Settlement.CurrentSettlement.StringId;
			this._brawlCooldowns[stringId] = CampaignTime.Now;
			this._lastTroopRoster = null;
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			int num = 0;
			foreach (Hero hero in Hero.MainHero.PartyBelongedTo.GetMemberHeroes())
			{
				troopRoster.AddToCounts(hero.CharacterObject, 1, false, 0, 0, true, -1);
				num += 5;
			}
			TroopRoster memberRoster = Settlement.CurrentSettlement.MilitiaPartyComponent.MobileParty.MemberRoster;
			TroopRoster troopRoster2 = TroopRoster.CreateDummyTroopRoster();
			int num2 = num;
			foreach (TroopRosterElement troopRosterElement in memberRoster.GetTroopRoster())
			{
				bool flag = num2 <= 0;
				if (flag)
				{
					break;
				}
				int tier = troopRosterElement.Character.Tier;
				if (!true)
				{
				}
				bool flag2;
				if (tier <= 6)
				{
					flag2 = tier < 4 || MBRandom.RandomFloat < 0.6f;
				}
				else
				{
					flag2 = MBRandom.RandomFloat < 0.3f;
				}
				if (!true)
				{
				}
				bool flag3 = flag2;
				bool flag4 = !flag3;
				if (!flag4)
				{
					int num3 = Math.Min(troopRosterElement.Number, num2);
					troopRoster2.AddToCounts(troopRosterElement.Character, num3, false, 0, 0, true, -1);
					num2 -= num3;
				}
			}
			Location locationWithId = LocationComplex.Current.GetLocationWithId("tavern");
			TroopRoster troopRoster3 = troopRoster;
			TroopRoster troopRoster4 = troopRoster2;
			this._lastTroopRoster = troopRoster4;
			this._isMissionStarted = true;
			Mission mission = TorMissionManager.OpenBrawlFightMission(locationWithId, troopRoster3, troopRoster4, num, new Action<BrawlMissionResult>(this.OnBrawlMissionEnd));
			mission.DoesMissionRequireCivilianEquipment = false;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0007BB20 File Offset: 0x00079D20
		private void OnBrawlMissionEnd(BrawlMissionResult result)
		{
			this._isMissionStarted = false;
			this._lastBrawlResult = result;
			bool playerVictory = result.PlayerVictory;
			bool flag = playerVictory;
			if (flag)
			{
				TORCampaignEvents.Instance.OnBrawlWon(Hero.MainHero);
				GameMenu.SwitchToMenu("brawl_victory");
			}
			else
			{
				GameMenu.SwitchToMenu("brawl_defeat");
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0007BB74 File Offset: 0x00079D74
		private void CalculateWinResult(MenuCallbackArgs args)
		{
			TextObject textObject = GameTexts.FindText("tor_greenskin_brawl_victory_desc", null);
			float num = 0f;
			List<string> list = new List<string>();
			int totalManCount = this._lastTroopRoster.TotalManCount;
			foreach (KeyValuePair<Hero, int> keyValuePair in this._lastBrawlResult.Scores)
			{
				Hero key = keyValuePair.Key;
				List<string> list2 = list;
				TextObject name = key.Name;
				list2.Add(((name != null) ? name.ToString() : null) + " " + keyValuePair.Value.ToString());
				bool flag = keyValuePair.Key == Hero.MainHero;
				if (flag)
				{
					num += (float)keyValuePair.Value;
					num += 10f;
				}
				bool flag2 = keyValuePair.Key != Hero.MainHero;
				if (flag2)
				{
					num += (float)(keyValuePair.Value / 2);
					num += 5f;
				}
			}
			bool flag3 = totalManCount > 50;
			if (flag3)
			{
				num += (float)totalManCount;
			}
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			int num2 = Hero.MainHero.PartyBelongedTo.Party.PartySizeLimit - Hero.MainHero.PartyBelongedTo.MemberRoster.TotalManCount;
			int num3 = Math.Min(Math.Min(totalManCount, 20), num2);
			for (int i = 0; i < num3; i++)
			{
				bool flag4 = MBRandom.RandomFloat < 0.05f;
				if (flag4)
				{
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_black_orc");
					troopRoster.AddToCounts(@object, 1, false, 0, 0, true, -1);
				}
				else
				{
					bool flag5 = MBRandom.RandomFloat < 0.25f;
					if (flag5)
					{
						CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_orc_boy");
						troopRoster.AddToCounts(object2, 1, false, 0, 0, true, -1);
					}
					else
					{
						CharacterObject object3 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
						troopRoster.AddToCounts(object3, 1, false, 0, 0, true, -1);
					}
				}
			}
			int num4 = MBRandom.RandomInt(50 * (int)num, 150 * (int)num);
			int num5 = (int)num / 3;
			int num6 = (int)num;
			string customResourceIconAsText = Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false);
			TextObject textObject2 = GameTexts.FindText("tor_greenskin_brawl_victory_reward", null);
			GameTexts.SetVariable("GOLD_REWARD", num4);
			GameTexts.SetVariable("RENOWN_REWARD", num5);
			GameTexts.SetVariable("TEEF_REWARD", num6);
			GameTexts.SetVariable("CR_ICON", customResourceIconAsText);
			Hero.MainHero.ChangeHeroGold(num4);
			Clan.PlayerClan.AddRenown((float)num5, true);
			Hero.MainHero.AddCultureSpecificCustomResource((float)num6);
			bool flag6 = troopRoster.Count > 0;
			if (flag6)
			{
				TextObject textObject3 = GameTexts.FindText("tor_greenskin_brawl_victory_troops", null);
				List<string> list3 = new List<string>();
				foreach (TroopRosterElement troopRosterElement in troopRoster.GetTroopRoster())
				{
					List<string> list4 = list3;
					string text = "\n";
					TextObject name2 = troopRosterElement.Character.Name;
					list4.Add(text + ((name2 != null) ? name2.ToString() : null) + " " + troopRosterElement.Number.ToString());
					Hero.MainHero.PartyBelongedTo.MemberRoster.Add(troopRosterElement);
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text2 in list3)
				{
					stringBuilder.Append(text2);
				}
				GameTexts.SetVariable("POUCHED_TROOPS", stringBuilder.ToString());
				GameTexts.SetVariable("TROOP_REWARD", textObject3);
			}
			else
			{
				bool flag7 = num2 <= 0;
				if (flag7)
				{
					TextObject textObject4 = GameTexts.FindText("tor_greenskin_brawl_no_space", null);
					GameTexts.SetVariable("TROOP_REWARD", textObject4);
				}
				else
				{
					GameTexts.SetVariable("TROOP_REWARD", TextObject.GetEmpty());
				}
			}
			GameTexts.SetVariable("BRAWL_RESULT", textObject2);
			MBTextManager.SetTextVariable("BRAWL_WIN_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0007BFB0 File Offset: 0x0007A1B0
		private void SetDefeat(MenuCallbackArgs args)
		{
			int totalManCount = this._lastTroopRoster.TotalManCount;
			int num = MBRandom.RandomInt(25 * totalManCount, 100 * totalManCount);
			int num2 = totalManCount;
			Hero.MainHero.ChangeHeroGold(-num);
			Hero.MainHero.AddCultureSpecificCustomResource((float)(-(float)num2));
			GameTexts.SetVariable("TEEF_LOSS", num2);
			GameTexts.SetVariable("GOLD_LOSS", num);
			GameTexts.SetVariable("CR_ICON", Hero.MainHero.GetCultureSpecificCustomResource().GetCustomResourceIconAsText(false));
			TextObject textObject = GameTexts.FindText("tor_greenskin_brawl_defeat_desc", null);
			MBTextManager.SetTextVariable("BRAWL_DEFEAT_DESCRIPTION", textObject, false);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0007C041 File Offset: 0x0007A241
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_brawlCooldowns", ref this._brawlCooldowns);
		}

		// Token: 0x040008C4 RID: 2244
		private bool _isMissionStarted;

		// Token: 0x040008C5 RID: 2245
		private BrawlMissionResult _lastBrawlResult;

		// Token: 0x040008C6 RID: 2246
		private const string _goblinTroopId = "tor_gs_goblin";

		// Token: 0x040008C7 RID: 2247
		private const string _orcTroopId = "tor_gs_orc_boy";

		// Token: 0x040008C8 RID: 2248
		private const string _blackOrcTroopId = "tor_gs_black_orc";

		// Token: 0x040008C9 RID: 2249
		private TroopRoster _lastTroopRoster;

		// Token: 0x040008CA RID: 2250
		private Dictionary<string, CampaignTime> _brawlCooldowns = new Dictionary<string, CampaignTime>();
	}
}
