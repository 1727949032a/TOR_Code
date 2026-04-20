using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Ink;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001CA RID: 458
	public class ShrineMenuLogic : TORBaseSettlementMenuLogic
	{
		// Token: 0x06000E1D RID: 3613 RVA: 0x0008344B File Offset: 0x0008164B
		protected override void AddSettlementMenu(CampaignGameStarter campaignGameStarter)
		{
			this.AddShrineMenus(campaignGameStarter);
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00083458 File Offset: 0x00081658
		public void AddShrineMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("shrine_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.ShrineMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("shrine_menu", "pray", "{PRAY_TEXT}", new GameMenuOption.OnConditionDelegate(this.PrayCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("shrine_menu_praying");
			}, false, -1, false, null);
			starter.AddGameMenuOption("shrine_menu", "defile", "{DEFILE_TEXT}", new GameMenuOption.OnConditionDelegate(this.DefileCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("shrine_menu_defiling");
			}, false, -1, false, null);
			starter.AddGameMenuOption("shrine_menu", "loot", "{LOOT_TEXT}", new GameMenuOption.OnConditionDelegate(this.LootCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("shrine_menu_looting");
			}, false, -1, false, null);
			starter.AddGameMenuOption("shrine_menu", "donate", TORTextHelper.GetText("tor_custom_settlement_shrine_offering_label", "Give items as an offering", false), new GameMenuOption.OnConditionDelegate(this.DonationCondition), delegate(MenuCallbackArgs args)
			{
				InventoryScreenHelper.OpenScreenAsInventory(null);
			}, false, -1, false, null);
			starter.AddGameMenuOption("shrine_menu", "leave", TORTextHelper.GetText("tor_custom_settlement_menu_leave", "Leave...", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			starter.AddWaitGameMenu("shrine_menu_praying", TORTextHelper.GetText("tor_shrine_praying_progress", "Praying...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				this.numberOfTroopsFromInteraction = 0;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.PrayConsequence), new OnTickDelegate(this.PrayingTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 6f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("shrine_menu_pray_result", "{PRAY_RESULT} {NEWLINE} {FOLLOWERS_RESULT}", new OnInitDelegate(this.PrayResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("shrine_menu_pray_result", "return_to_root", TORTextHelper.GetText("tor_shrine_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				TORFaithModel faithModel = Campaign.Current.Models.GetFaithModel();
				Settlement currentSettlement = Settlement.CurrentSettlement;
				ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
				faithModel.AddBlessingToParty(MobileParty.MainParty, shrineComponent.Religion.StringId);
				TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
				campaignBehavior.SetLastPrayerTime(Hero.MainHero, (int)CampaignTime.Now.ToDays);
				TORCampaignEvents.Instance.OnShrinePrayer(Hero.MainHero, shrineComponent.Religion, currentSettlement);
				bool flag = Hero.MainHero.GetDominantReligion() != null && Hero.MainHero.GetPerkValue(TORPerks.Faith.Miracle) && Hero.MainHero.GetDominantReligion() == shrineComponent.Religion;
				if (flag)
				{
					ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
					bool flag2 = dominantReligion.ReligiousArtifacts.Count > 0;
					if (flag2)
					{
						InkStoryManager.OpenStory("Miracle", null);
					}
				}
				GameMenu.SwitchToMenu("shrine_menu");
			}, true, -1, false, null);
			starter.AddWaitGameMenu("shrine_menu_defiling", TORTextHelper.GetText("tor_shrine_defiling_progress", "Defiling the shrine...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.DefileConsequence), new OnTickDelegate(this.DefilingTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("shrine_menu_defile_result", TORTextHelper.GetText("tor_shrine_defile_result", "{DEFILE_RESULT_TEXT}", false), new OnInitDelegate(this.DefileResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("shrine_menu_defile_result", "return_to_root", TORTextHelper.GetText("tor_shrine_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				this.DefileResultConsequence();
				GameMenu.SwitchToMenu("shrine_menu");
			}, true, -1, false, null);
			starter.AddWaitGameMenu("shrine_menu_looting", TORTextHelper.GetText("tor_shrine_looting_progress", "Looting the shrine...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.LootConsequence), new OnTickDelegate(this.LootingTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("shrine_menu_loot_result", "{LOOT_RESULT_TEXT}", new OnInitDelegate(this.LootResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("shrine_menu_loot_result", "return_to_root", TORTextHelper.GetText("tor_shrine_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				this.LootResultConsequence();
				GameMenu.SwitchToMenu("shrine_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00083854 File Offset: 0x00081A54
		private bool DefileCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				args.optionLeaveType = GameMenuOption.LeaveType.ForceToGiveTroops;
				GameTexts.SetVariable("DEFILE_TEXT", TORTextHelper.GetText("tor_shrine_defile_option", "Defile the Shrine for Dark Energy. Followers of {GOD_NAME} will remember this.", false));
				bool flag3 = Hero.MainHero.IsVampire() || Hero.MainHero.IsNecromancer() || Hero.MainHero.HasCareer(TORCareers.BlackGrailKnight);
				if (flag3)
				{
					int num = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().LastDefileTime(Hero.MainHero);
					bool flag4 = num >= (int)CampaignTime.Now.ToDays - 5;
					if (flag4)
					{
						GameTexts.SetVariable("DEFILE_COOLDOWN_DAYS", 5.ToString());
						args.Tooltip = TORTextHelper.GetTextObject("tor_shrine_defiling_cooldown", "You can only perform this action every {DEFILE_COOLDOWN_DAYS} days.", false);
						args.IsEnabled = false;
					}
					flag2 = shrineComponent.IsActive;
				}
				else
				{
					bool flag5 = Hero.MainHero.Culture.StringId == "mousillon" || Hero.MainHero.Culture.StringId == "khuzait";
					if (flag5)
					{
						bool flag6 = Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsVampire() || x.IsNecromancer());
						if (flag6)
						{
							int num2 = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().LastDefileTime(Hero.MainHero);
							bool flag7 = num2 >= (int)CampaignTime.Now.ToDays - 5;
							if (flag7)
							{
								GameTexts.SetVariable("DEFILE_COOLDOWN_DAYS", 5);
								args.Tooltip = TORTextHelper.GetTextObject("tor_shrine_defiling_cooldown", "You can only perform this action every {DEFILE_COOLDOWN_DAYS} days.", false);
								args.IsEnabled = false;
							}
							return shrineComponent.IsActive;
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00083A38 File Offset: 0x00081C38
		private bool LootCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				args.optionLeaveType = GameMenuOption.LeaveType.ForceToGiveTroops;
				MBTextManager.SetTextVariable("LOOT_TEXT", TORTextHelper.GetText("tor_shrine_loot_option", "Loot the Shrine for resources. Followers of {GOD_NAME} will remember this.", false), false);
				bool flag3 = Hero.MainHero.Culture.StringId == "aserai";
				if (flag3)
				{
					bool flag4 = shrineComponent.Religion.Culture.StringId == "aserai";
					if (flag4)
					{
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_greenskin_own", "You can't loot your own shrine, ya git!", false);
						args.IsEnabled = false;
						flag2 = true;
					}
					else
					{
						int num = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().LastDefileTime(Hero.MainHero);
						bool flag5 = num >= (int)CampaignTime.Now.ToDays - 5;
						if (flag5)
						{
							GameTexts.SetVariable("DEFILE_COOLDOWN_DAYS", 5.ToString());
							args.Tooltip = TORTextHelper.GetTextObject("tor_shrine_defiling_cooldown", "You can only perform this action every {DEFILE_COOLDOWN_DAYS} days.", false);
							args.IsEnabled = false;
						}
						flag2 = shrineComponent.IsActive;
					}
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00083B68 File Offset: 0x00081D68
		private void ShrineMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				TextObject textObject = (shrineComponent.IsActive ? TORTextHelper.GetTextObject("tor_customsettlement_intro", currentSettlement.StringId, "A shrine.", true) : TORTextHelper.GetTextObject("tor_customsettlement_disabled", currentSettlement.StringId, "This shrine is currently inactive.", true));
				bool flag2 = shrineComponent.Religion != null;
				if (flag2)
				{
					MBTextManager.SetTextVariable("RELIGION_LINK", shrineComponent.Religion.EncyclopediaLinkWithName, false);
				}
				MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject, false);
				TextObject textObject2 = TORTextHelper.GetTextObject("tor_religion_name_of_god", shrineComponent.Religion.StringId, "the god", true);
				MBTextManager.SetTextVariable("GOD_NAME", textObject2, false);
				args.MenuContext.SetBackgroundMeshName(shrineComponent.BackgroundMeshName);
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00083C40 File Offset: 0x00081E40
		private bool PrayCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				args.optionLeaveType = GameMenuOption.LeaveType.ShowMercy;
				TextObject textObject = TORTextHelper.GetTextObject("tor_religion_name_of_god", shrineComponent.Religion.StringId, "the god", true);
				MBTextManager.SetTextVariable("GOD_NAME", textObject, false);
				MBTextManager.SetTextVariable("PRAY_TEXT", TORTextHelper.GetTextObject("tor_custom_settlement_shrine_pray_text", "Pray to receive the blessing of {GOD_NAME}", false), false);
				bool flag3 = Hero.MainHero.IsVampire() || Hero.MainHero.IsNecromancer() || Hero.MainHero.HasCareer(TORCareers.BlackGrailKnight);
				if (flag3)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_undead_no_pray", "The undead do not commune with the gods.", false);
					args.IsEnabled = false;
					flag2 = true;
				}
				else
				{
					bool flag4 = !ShrineMenuLogic.IsCultureCompatibleWithShrine(Hero.MainHero, shrineComponent.Religion);
					if (flag4)
					{
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_wrong_culture", "This shrine is not meant for your kind.", false);
						args.IsEnabled = false;
						flag2 = true;
					}
					else
					{
						bool flag5 = CareerHelper.IsPriestCareer(Hero.MainHero.GetCareer()) && CareerHelper.GetGodCareerIsDevotedTo(Hero.MainHero.GetCareer()) != shrineComponent.Religion.StringId;
						if (flag5)
						{
							string careerGod = CareerHelper.GetGodCareerIsDevotedTo(Hero.MainHero.GetCareer());
							ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == careerGod);
							MBTextManager.SetTextVariable("CAREERGOD_NAME", religionObject.DeityName, false);
							args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_blessing_already_active", "You devoted your live to {CAREERGOD_NAME}. You can't pray here.", false);
							args.IsEnabled = false;
						}
						flag2 = shrineComponent.IsActive && shrineComponent.Religion != null;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00083E10 File Offset: 0x00082010
		private bool DonationCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Trade;
				bool flag3 = Hero.MainHero.IsVampire() || Hero.MainHero.IsNecromancer() || Hero.MainHero.HasCareer(TORCareers.BlackGrailKnight);
				if (flag3)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_vampire_no_donate", "The undead do not make offerings to the gods.", false);
					args.IsEnabled = false;
					flag2 = true;
				}
				else
				{
					ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
					bool flag4 = dominantReligion != null && (dominantReligion.Pantheon == Pantheon.Undead || dominantReligion.Pantheon == Pantheon.Chaos || dominantReligion.Pantheon == Pantheon.Greenskin);
					if (flag4)
					{
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_no_donate_affinity", "You do not honor the gods through offerings.", false);
						args.IsEnabled = false;
						flag2 = true;
					}
					else
					{
						bool flag5 = !ShrineMenuLogic.IsCultureCompatibleWithShrine(Hero.MainHero, shrineComponent.Religion);
						if (flag5)
						{
							args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_wrong_culture_donate", "You cannot make offerings at a shrine not meant for your kind.", false);
							args.IsEnabled = false;
							flag2 = true;
						}
						else
						{
							bool flag6 = CareerHelper.IsPriestCareer(Hero.MainHero.GetCareer()) && CareerHelper.GetGodCareerIsDevotedTo(Hero.MainHero.GetCareer()) != shrineComponent.Religion.StringId;
							if (flag6)
							{
								string careerGod = CareerHelper.GetGodCareerIsDevotedTo(Hero.MainHero.GetCareer());
								ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == careerGod);
								MBTextManager.SetTextVariable("CAREERGOD_NAME", religionObject.DeityName, false);
								args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_shrine_blessing_already_active", "You devoted your live to {CAREERGOD_NAME}. You can't donate here.", false);
								args.IsEnabled = false;
								flag2 = true;
							}
							else
							{
								bool flag7 = !Hero.MainHero.GetPerkValue(TORPerks.Faith.Offering);
								if (flag7)
								{
									args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_donation_perk_info", "You need the Offering perk in the Faith skill line to perform this action.", false);
									args.IsEnabled = false;
								}
								flag2 = shrineComponent.IsActive && shrineComponent.Religion != null;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00084034 File Offset: 0x00082234
		private void DefileResultInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				GameTexts.SetVariable("DEFILE_RESULT_TEXT", TORTextHelper.GetText("tor_shrine_defile_result", "You successfully gathered {DEFILE_AMOUNT} Dark Energy {DARKENERGYICON}. Tales of your desecration reach the ears of {GOD_NAME}'s followers.", false));
			}
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0008407C File Offset: 0x0008227C
		private void DefileConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("shrine_menu_defile_result");
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000840C8 File Offset: 0x000822C8
		private void LootResultInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				GameTexts.SetVariable("LOOT_RESULT_TEXT", TORTextHelper.GetText("tor_shrine_loot_result", "{LOOT_RESULT}. Tales of your butchering reach the ears of {GOD_NAME}'s followers.", false));
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00084110 File Offset: 0x00082310
		private void LootConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				TORCampaignEvents.Instance.OnShrineLooted(Hero.MainHero, shrineComponent.Religion, currentSettlement);
				GameMenu.SwitchToMenu("shrine_menu_loot_result");
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00084194 File Offset: 0x00082394
		private void PrayConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			bool flag = this.numberOfTroopsFromInteraction > 0;
			if (flag)
			{
				Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().SetLastPrayerTroopRewardTime(Hero.MainHero, (int)CampaignTime.Now.ToDays);
			}
			GameMenu.SwitchToMenu("shrine_menu_pray_result");
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00084214 File Offset: 0x00082414
		private void DefilingTick(MenuCallbackArgs args, CampaignTime dt)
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
					int num2 = 125;
					bool flag3 = Hero.MainHero.HasCareerChoice("UnhallowedSoulPassive2");
					if (flag3)
					{
						num2 = (int)((float)num2 * 1.5f);
					}
					Hero.MainHero.AddCustomResource("DarkEnergy", (float)num2);
					bool flag4 = args.MenuContext.GameMenu.Progress >= 1f;
					if (flag4)
					{
						float num3 = 500f;
						bool flag5 = Hero.MainHero.HasCareerChoice("UnhallowedSoulPassive2");
						if (flag5)
						{
							num3 *= 1.5f;
						}
						MBTextManager.SetTextVariable("DEFILE_AMOUNT", num3, 0);
					}
				}
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00084318 File Offset: 0x00082518
		private void LootingTick(MenuCallbackArgs args, CampaignTime dt)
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
					Hero.MainHero.ChangeHeroGold(100);
					MobileParty.MainParty.ItemRoster.AddToCounts(DefaultItems.Meat, 10);
					Hero.MainHero.AddCustomResource("Teef", 25f);
					bool flag3 = args.MenuContext.GameMenu.Progress >= 1f;
					if (flag3)
					{
						int num2 = 400;
						int num3 = 40;
						int num4 = 100;
						TextObject textObject = TORTextHelper.GetTextObject("tor_shrine_loot_result_detail", "You successfully looted {TOTAL_GOLD} gold, {TOTAL_FOOD} meat, and {TOTAL_TEEF} Teef", false);
						textObject.SetTextVariable("TOTAL_GOLD", num2);
						textObject.SetTextVariable("TOTAL_FOOD", num3);
						textObject.SetTextVariable("TOTAL_TEEF", num4);
						GameTexts.SetVariable("LOOT_RESULT", textObject);
					}
				}
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00084440 File Offset: 0x00082640
		private void PrayingTick(MenuCallbackArgs args, CampaignTime dt)
		{
			float progress = args.MenuContext.GameMenu.Progress;
			int num = (int)this._startWaitTime.ElapsedHoursUntilNow;
			bool flag = num <= 0;
			if (!flag)
			{
				args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)num * 0.25f);
				float progress2 = args.MenuContext.GameMenu.Progress;
				bool flag2 = progress2 == progress;
				if (!flag2)
				{
					Settlement currentSettlement = Settlement.CurrentSettlement;
					ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
					bool flag3 = shrineComponent == null;
					if (!flag3)
					{
						ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
						bool flag4 = dominantReligion != shrineComponent.Religion;
						if (!flag4)
						{
							TORCustomSettlementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>();
							int num2 = campaignBehavior.LastPrayerTroopRewardTime(Hero.MainHero);
							bool flag5 = num2 >= 0 && (int)CampaignTime.Now.ToDays - num2 < 5;
							if (!flag5)
							{
								DevotionLevel devotionLevelForReligion = Hero.MainHero.GetDevotionLevelForReligion(dominantReligion);
								bool flag6 = devotionLevelForReligion < DevotionLevel.Devoted;
								if (!flag6)
								{
									CharacterObject characterObject = shrineComponent.Religion.ReligiousTroops.FirstOrDefault((CharacterObject x) => x.IsBasicTroop && x.Occupation == Occupation.Soldier);
									bool flag7 = characterObject == null;
									if (!flag7)
									{
										int num3 = (int)(progress / 0.25f);
										int num4 = (int)(progress2 / 0.25f);
										int num5 = num4 - num3;
										bool flag8 = num5 < 1;
										if (flag8)
										{
											num5 = 1;
										}
										for (int i = 0; i < num5; i++)
										{
											int num6 = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount;
											bool flag9 = num6 < 1;
											if (flag9)
											{
												break;
											}
											int num7 = MBRandom.RandomInt(1, 4);
											bool flag10 = Hero.MainHero.HasCareerChoice("AxeOfGrimnirPassive4");
											if (flag10)
											{
												num7 *= 2;
											}
											bool flag11 = num6 < num7;
											if (flag11)
											{
												num7 = num6;
											}
											MobileParty.MainParty.MemberRoster.AddToCounts(characterObject, num7, false, 0, 0, true, -1);
											CampaignEventDispatcher.Instance.OnTroopRecruited(Hero.MainHero, currentSettlement, null, characterObject, num7);
											this.numberOfTroopsFromInteraction += num7;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00084694 File Offset: 0x00082894
		private void DefileResultConsequence()
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				ReligionObject religion = shrineComponent.Religion;
				bool flag2 = Hero.MainHero.HasCareerChoice("UnhallowedSoulPassive2");
				bool flag3 = flag2;
				if (flag3)
				{
					int num = 15;
					bool flag4 = MBRandom.RandomInt(0, 100) < num;
					if (flag4)
					{
						CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_cairn_wraith");
						bool flag5 = @object != null;
						if (flag5)
						{
							int num2 = MBRandom.RandomInt(1, 3);
							MobileParty.MainParty.MemberRoster.AddToCounts(@object, num2, false, 0, 0, true, -1);
							TextObject textObject = TORTextHelper.GetTextObject("tor_shrine_defile_wraith_summon", "The dark energies have drawn {WRAITH_COUNT} wraith(s) to your service.", false);
							textObject.SetTextVariable("WRAITH_COUNT", num2);
							MBInformationManager.AddQuickInformation(textObject, 0, null, null, "");
						}
					}
				}
				foreach (Hero hero in Campaign.Current.AliveHeroes)
				{
					bool isNotable = hero.IsNotable;
					if (!isNotable)
					{
						ReligionObject dominantReligion = hero.GetDominantReligion();
						bool flag6 = dominantReligion == null;
						if (!flag6)
						{
							bool flag7 = dominantReligion.HostileReligions.Contains(religion);
							if (!flag7)
							{
								float relationWithPlayer = hero.GetRelationWithPlayer();
								bool flag8 = dominantReligion == religion;
								if (flag8)
								{
									switch (hero.GetDevotionLevelForReligion(religion))
									{
									case DevotionLevel.Follower:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 20);
										break;
									case DevotionLevel.Devoted:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 30);
										break;
									case DevotionLevel.Fanatic:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 100);
										break;
									}
								}
								else
								{
									bool flag9 = religion.Pantheon == dominantReligion.Pantheon;
									if (flag9)
									{
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 10);
									}
								}
							}
						}
					}
				}
				Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().SetLastDefileTime(Hero.MainHero, (int)CampaignTime.Now.ToDays);
			}
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000848E4 File Offset: 0x00082AE4
		private void LootResultConsequence()
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			bool flag = shrineComponent == null;
			if (!flag)
			{
				ReligionObject religion = shrineComponent.Religion;
				bool flag2 = Hero.MainHero.HasCareerChoice("BonesAnFirepitzPassive4");
				if (flag2)
				{
					Hero.MainHero.AddSkillXp(TORSkills.Spellcraft, 200f);
				}
				bool flag3 = Hero.MainHero.HasCareerChoice("GiftzFromDaGreatGreenPassive1");
				if (flag3)
				{
					Hero.MainHero.AddSkillXp(TORSkills.Faith, 200f);
				}
				bool flag4 = Hero.MainHero.HasCareerChoice("VisionsUvDaOrcaynePassive3");
				if (flag4)
				{
					Hero.MainHero.AddCustomResource("WindsOfMagic", 10f);
				}
				foreach (Hero hero in Campaign.Current.AliveHeroes)
				{
					bool isNotable = hero.IsNotable;
					if (!isNotable)
					{
						ReligionObject dominantReligion = hero.GetDominantReligion();
						bool flag5 = dominantReligion == null;
						if (!flag5)
						{
							bool flag6 = dominantReligion.HostileReligions.Contains(religion);
							if (!flag6)
							{
								float relationWithPlayer = hero.GetRelationWithPlayer();
								bool flag7 = dominantReligion == religion;
								if (flag7)
								{
									switch (hero.GetDevotionLevelForReligion(religion))
									{
									case DevotionLevel.Follower:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 20);
										break;
									case DevotionLevel.Devoted:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 30);
										break;
									case DevotionLevel.Fanatic:
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 100);
										break;
									}
								}
								else
								{
									bool flag8 = religion.Pantheon == dominantReligion.Pantheon;
									if (flag8)
									{
										hero.SetPersonalRelation(Hero.MainHero, (int)relationWithPlayer - 10);
									}
								}
							}
						}
					}
				}
				Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().SetLastDefileTime(Hero.MainHero, (int)CampaignTime.Now.ToDays);
			}
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00084B10 File Offset: 0x00082D10
		private static bool IsCultureCompatibleWithShrine(Hero hero, ReligionObject religion)
		{
			bool flag = hero == null || religion == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CultureObject culture = hero.Culture;
				flag2 = ReligionObjectHelper.GetPantheon((culture != null) ? culture.StringId : null) == religion.Pantheon;
			}
			return flag2;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00084B54 File Offset: 0x00082D54
		public static bool CanPartyGoToShrine(MobileParty party)
		{
			bool flag = party.LeaderHero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = party.LeaderHero.IsVampire() || party.LeaderHero.IsNecromancer() || party.LeaderHero.HasCareer(TORCareers.BlackGrailKnight);
				flag2 = !flag3 && (party.IsLordParty && !party.IsEngaging && party.IsActive && !party.IsDisbanding && !party.IsCurrentlyUsedByAQuest && party.CurrentSettlement == null && party.MapEvent == null && !party.Ai.IsDisabled && party.Army == null) && !party.HasAnyActiveBlessing();
			}
			return flag2;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00084C0C File Offset: 0x00082E0C
		private void PrayResultInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ShrineComponent shrineComponent = currentSettlement.SettlementComponent as ShrineComponent;
			TextObject textObject = TORTextHelper.GetTextObject("tor_religion_name_of_god", shrineComponent.Religion.StringId, "the god", true);
			MBTextManager.SetTextVariable("GOD_NAME", textObject, false);
			MBTextManager.SetTextVariable("PRAY_RESULT", TORTextHelper.GetTextObject("tor_custom_settlement_shrine_pray_result", "You received the blessing of {GOD_NAME}.", false), false);
			MBTextManager.SetTextVariable("FOLLOWERS_RESULT", string.Empty, false);
			MBTextManager.SetTextVariable("FOLLOWER_RESULT_NUMBER", string.Empty, false);
			MBTextManager.SetTextVariable("FOLLOWER_RESULT_TROOP", string.Empty, false);
			bool flag = this.numberOfTroopsFromInteraction > 0;
			if (flag)
			{
				CharacterObject characterObject = shrineComponent.Religion.ReligiousTroops.FirstOrDefault((CharacterObject x) => x.IsBasicTroop && x.Occupation == Occupation.Soldier);
				MBTextManager.SetTextVariable("FOLLOWER_RESULT_NUMBER", this.numberOfTroopsFromInteraction.ToString(), false);
				MBTextManager.SetTextVariable("FOLLOWER_RESULT_TROOP", characterObject.EncyclopediaLinkWithName, false);
				MBTextManager.SetTextVariable("FOLLOWERS_RESULT", TORTextHelper.GetTextObject("tor_custom_settlement_shrine_follower_result", "Witnessing your prayers have inspired {FOLLOWER_RESULT_NUMBER} {FOLLOWER_RESULT_TROOP} to join your party.", false), false);
				this.numberOfTroopsFromInteraction = 0;
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00084D34 File Offset: 0x00082F34
		public ShrineMenuLogic(CampaignGameStarter campaignGameStarter)
			: base(campaignGameStarter)
		{
		}

		// Token: 0x04000905 RID: 2309
		private const int DefilingCooldownInDays = 5;

		// Token: 0x04000906 RID: 2310
		private const int DefilingDarkEnergyPerTick = 125;

		// Token: 0x04000907 RID: 2311
		private const int PrayerTroopRewardCooldownInDays = 5;

		// Token: 0x04000908 RID: 2312
		private TextObject LootResultText = new TextObject("", null);
	}
}
