using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement.CustomSettlementMenus
{
	// Token: 0x020001C7 RID: 455
	public class CursedSiteMenuLogic : TORBaseSettlementMenuLogic
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0007F96B File Offset: 0x0007DB6B
		public CursedSiteMenuLogic(CampaignGameStarter starter)
			: base(starter)
		{
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0007F987 File Offset: 0x0007DB87
		protected override void AddSettlementMenu(CampaignGameStarter campaignGameStarter)
		{
			this.AddCursedSiteMenus(campaignGameStarter);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0007F994 File Offset: 0x0007DB94
		private void AddCursedSiteMenus(CampaignGameStarter starter)
		{
			MBTextManager.SetTextVariable("DARKENERGYICON", CustomResourceManager.GetResourceObject("DarkEnergy").GetCustomResourceIconAsText(false), false);
			starter.AddGameMenu("cursedsite_menu", "{LOCATION_DESCRIPTION}", new OnInitDelegate(this.CursedSiteMenuInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("cursedsite_menu", "purify", "{PURIFY_TEXT}", new GameMenuOption.OnConditionDelegate(this.PurifyCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu_purifying");
			}, false, -1, false, null);
			starter.AddGameMenuOption("cursedsite_menu", "ghosts", TORTextHelper.GetText("tor_custom_settlement_menu_cursed_site_ghost", "Tap into the congealed essence of Dark Magic and bind some wraiths to your will.", false), new GameMenuOption.OnConditionDelegate(this.GhostsCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu_ghosts");
			}, false, -1, false, null);
			starter.AddGameMenuOption("cursedsite_menu", "ghosts", TORTextHelper.GetText("tor_custom_settlement_menu_cursed_site_empower", "Empower your undead minions using Dark Energy (100{DARKENERGYICON}).", false), new GameMenuOption.OnConditionDelegate(this.EmpoweringUndeadCondition), delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu_empower_minions");
			}, false, -1, false, null);
			starter.AddGameMenuOption("cursedsite_menu", "leave", TORTextHelper.GetText("tor_custom_settlement_menu_leave", "Leave...", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Finish(true);
			}, true, -1, false, null);
			starter.AddWaitGameMenu("cursedsite_menu_purifying", TORTextHelper.GetText("tor_custom_settlement_cursed_site_purify_progress", "Performing purification ritual...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				this.numberOfTroopsFromInteraction = 0;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.PurificationConsequence), new OnTickDelegate(this.PurifyingTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddWaitGameMenu("cursedsite_menu_ghosts", TORTextHelper.GetText("tor_custom_settlement_cursed_site_ghosts_progress", "Performing binding ritual...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				this.numberOfTroopsFromInteraction = 0;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.GhostConsequence), new OnTickDelegate(this.BindingTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddWaitGameMenu("cursedsite_menu_empower_minions", TORTextHelper.GetText("tor_custom_settlement_cursed_site_empower_progress", "Empowering your minions...", false), delegate(MenuCallbackArgs args)
			{
				this._startWaitTime = CampaignTime.Now;
				PlayerEncounter.Current.IsPlayerWaiting = true;
				args.MenuContext.GameMenu.StartWait();
			}, null, new OnConsequenceDelegate(this.EmporingConsequence), new OnTickDelegate(this.EmpowerUndeadMinionsTick), GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.None, 4f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("purification_result", "{PURIFICATION_RESULT} {NEWLINE} {WOUNDED_RESULT}", new OnInitDelegate(this.PurificationResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("ghost_result", "{GHOST_RESULT}", new OnInitDelegate(this.GhostResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("empowering_result", "{EMPOWERING_RESULT} \n{EMPOWERING_LIST}", new OnInitDelegate(this.EmpoweringResultInit), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("purification_result", "return_to_root", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu");
			}, true, -1, false, null);
			starter.AddGameMenuOption("ghost_result", "return_to_root", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu");
			}, true, -1, false, null);
			starter.AddGameMenuOption("empowering_result", "return_to_root", TORTextHelper.GetText("tor_custom_settlement_menu_continue", "Continue", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Continue;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("cursedsite_menu");
			}, true, -1, false, null);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0007FD90 File Offset: 0x0007DF90
		private void CursedSiteMenuInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			CursedSiteComponent cursedSiteComponent = currentSettlement.SettlementComponent as CursedSiteComponent;
			TextObject textObject = TORTextHelper.GetTextObject("tor_customsettlement_intro", currentSettlement.StringId, "A cursed site.", true);
			bool isActive = cursedSiteComponent.IsActive;
			if (isActive)
			{
				MBTextManager.SetTextVariable("LOCATION_DESCRIPTION", textObject, false);
			}
			else
			{
				MBTextManager.SetTextVariable("CURSEDSITE_WARDHOURS", cursedSiteComponent.WardHours);
				TextObject textObject2 = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_ward", "Currently there are wards in place holding back the malevolent energies of the curse. The wards will hold for {CURSEDSITE_WARDHOURS} hours more", false);
				string text = "LOCATION_DESCRIPTION";
				string text2 = textObject.ToString();
				string text3 = "{NEWLINE} {NEWLINE}";
				TextObject textObject3 = textObject2;
				MBTextManager.SetTextVariable(text, new TextObject(text2 + text3 + ((textObject3 != null) ? textObject3.ToString() : null), null), false);
			}
			args.MenuContext.SetBackgroundMeshName(cursedSiteComponent.BackgroundMeshName);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0007FE4C File Offset: 0x0007E04C
		private bool PurifyCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			ReligionObject dominantReligion = Hero.MainHero.GetDominantReligion();
			bool flag = Hero.MainHero.IsVampire() || Hero.MainHero.IsNecromancer() || Hero.MainHero.HasCareer(TORCareers.BlackGrailKnight);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				CursedSiteComponent cursedSiteComponent = currentSettlement.SettlementComponent as CursedSiteComponent;
				bool flag3 = cursedSiteComponent != null && dominantReligion != null && cursedSiteComponent.Religion.HostileReligions.Contains(dominantReligion);
				if (flag3)
				{
					TextObject textObject = TORTextHelper.GetTextObject("tor_religion_name_of_god", dominantReligion.StringId, "your god", true);
					MBTextManager.SetTextVariable("GOD_NAME", textObject, false);
					args.optionLeaveType = GameMenuOption.LeaveType.ShowMercy;
					MBTextManager.SetTextVariable("PURIFY_TEXT", TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_purify_text", "Perform a ritual of warding in the name of {GOD_NAME}.", false), false);
					bool flag4 = MobileParty.MainParty.MemberRoster.TotalHealthyCount < 10;
					if (flag4)
					{
						args.IsEnabled = false;
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_purify_fail", "You need at least 10 healthy party members to perform the ritual.", false);
					}
					flag2 = cursedSiteComponent.IsActive;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0007FF68 File Offset: 0x0007E168
		private bool GhostsCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			CursedSiteComponent cursedSiteComponent = currentSettlement.SettlementComponent as CursedSiteComponent;
			args.optionLeaveType = GameMenuOption.LeaveType.ForceToGiveTroops;
			bool flag = Hero.MainHero.Culture.StringId != "mousillon" && Hero.MainHero.Culture.StringId != "khuzait";
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = !Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsNecromancer()) && !Hero.MainHero.IsVampire();
				if (flag3)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_not_necromancer", "You are not a practitioner of necromancy.", false);
					args.IsEnabled = false;
				}
				else
				{
					int num = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount;
					bool flag4 = num <= 0;
					if (flag4)
					{
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_not_enough_free_slots", "You do not have enough space in your party.", false);
						args.IsEnabled = false;
					}
					int num2 = Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().LastGhostRecruitmentTime(Hero.MainHero);
					bool flag5 = num2 >= (int)CampaignTime.Now.ToDays;
					if (flag5)
					{
						args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_binding_cooldown", "You can only perform this action once a day.", false);
						args.IsEnabled = false;
					}
				}
				flag2 = cursedSiteComponent.IsActive;
			}
			return flag2;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000800EC File Offset: 0x0007E2EC
		private bool EmpoweringUndeadCondition(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			CursedSiteComponent cursedSiteComponent = currentSettlement.SettlementComponent as CursedSiteComponent;
			bool flag = !Hero.MainHero.PartyBelongedTo.GetMemberHeroes().Any((Hero x) => x.IsNecromancer()) && !Hero.MainHero.IsVampire();
			if (flag)
			{
				args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_not_necromancer", "You are not a practitioner of necromancy.", false);
				args.IsEnabled = false;
			}
			else
			{
				bool flag2 = !Hero.MainHero.PartyBelongedTo.MemberRoster.ToFlattenedRoster().Any((FlattenedTroopRosterElement x) => x.Troop.IsUndead());
				if (flag2)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_no_undead", "There are no undead in your party.", false);
					args.IsEnabled = false;
				}
				bool flag3 = Hero.MainHero.GetCustomResourceValue("DarkEnergy") < 100f;
				if (flag3)
				{
					args.Tooltip = TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_not_enough_dark_energy", "You do not have enough Dark Energy ({DARKENERGYICON}).", false);
					args.IsEnabled = false;
				}
			}
			return cursedSiteComponent.IsActive;
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00080220 File Offset: 0x0007E420
		private void PurificationConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("purification_result");
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0008026C File Offset: 0x0007E46C
		private void GhostConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("ghost_result");
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000802B8 File Offset: 0x0007E4B8
		private void EmporingConsequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Current.IsPlayerWaiting = false;
			args.MenuContext.GameMenu.EndWait();
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(0f);
			GameMenu.SwitchToMenu("empowering_result");
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00080304 File Offset: 0x0007E504
		private void PurifyingTick(MenuCallbackArgs args, CampaignTime dt)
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
					bool flag3 = (float)MobileParty.MainParty.MemberRoster.TotalHealthyCount > (float)MobileParty.MainParty.MemberRoster.TotalManCount * 0.25f;
					if (flag3)
					{
						MobileParty.MainParty.MemberRoster.WoundNumberOfNonHeroTroopsRandomly((int)Math.Ceiling((double)((float)MobileParty.MainParty.MemberRoster.TotalHealthyCount * 0.05f)));
					}
					this.numberOfTroopsFromInteraction += (int)Math.Ceiling((double)((float)MobileParty.MainParty.MemberRoster.TotalHealthyCount * 0.05f));
				}
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000803FC File Offset: 0x0007E5FC
		private void BindingTick(MenuCallbackArgs args, CampaignTime dt)
		{
			float progress = args.MenuContext.GameMenu.Progress;
			int num = (int)this._startWaitTime.ElapsedHoursUntilNow;
			bool flag = num > 0;
			if (flag)
			{
				args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)num * 0.1f);
				bool flag2 = args.MenuContext.GameMenu.Progress != progress;
				if (flag2)
				{
					foreach (Hero hero in MobileParty.MainParty.GetMemberHeroes())
					{
						ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == "cult_of_nagash");
						bool flag3 = religionObject != null;
						if (flag3)
						{
							hero.AddReligiousInfluence(religionObject, 1, false);
						}
					}
					int num2 = MobileParty.MainParty.Party.PartySizeLimit - MobileParty.MainParty.MemberRoster.TotalManCount;
					bool flag4 = num2 < 1;
					if (!flag4)
					{
						CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_spirit_host");
						bool flag5 = @object == null;
						if (!flag5)
						{
							float num3 = 0f;
							IEnumerable<Hero> enumerable = from x in Hero.MainHero.PartyBelongedTo.GetMemberHeroes()
								where x.IsNecromancer()
								select x;
							foreach (Hero hero2 in enumerable)
							{
								bool flag6 = hero2 == Hero.MainHero && hero2.HasCareer(TORCareers.BloodKnight);
								if (!flag6)
								{
									bool flag7 = (float)hero2.GetSkillValue(TORSkills.Spellcraft) > num3;
									if (flag7)
									{
										num3 = (float)hero2.GetSkillValue(TORSkills.Spellcraft);
									}
								}
							}
							float num4 = (num3 + 1f) / 200f;
							bool flag8 = MBRandom.RandomFloat < num4;
							if (flag8)
							{
								int num5 = 1;
								MobileParty.MainParty.MemberRoster.AddToCounts(@object, num5, false, 0, 0, true, -1);
								CampaignEventDispatcher.Instance.OnTroopRecruited(Hero.MainHero, Settlement.CurrentSettlement, null, @object, num5);
								this.numberOfTroopsFromInteraction += num5;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00080670 File Offset: 0x0007E870
		private void EmpowerUndeadMinionsTick(MenuCallbackArgs args, CampaignTime dt)
		{
			int num = 250;
			float progress = args.MenuContext.GameMenu.Progress;
			int num2 = (int)this._startWaitTime.ElapsedHoursUntilNow;
			bool flag = num2 > 0;
			if (flag)
			{
				args.MenuContext.GameMenu.SetProgressOfWaitingInMenu((float)num2 * 0.25f);
				bool flag2 = args.MenuContext.GameMenu.Progress != progress;
				if (flag2)
				{
					MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
					for (int i = 0; i < Hero.MainHero.PartyBelongedTo.MemberRoster.Count; i++)
					{
						CharacterObject characterAtIndex = partyBelongedTo.MemberRoster.GetCharacterAtIndex(i);
						bool flag3 = !characterAtIndex.IsUndead();
						if (!flag3)
						{
							bool isHero = characterAtIndex.IsHero;
							if (!isHero)
							{
								int num3 = Hero.MainHero.PartyBelongedTo.Party.MemberRoster.GetElementCopyAtIndex(i).Xp;
								PartyTroopUpgradeModel partyTroopUpgradeModel = Campaign.Current.Models.PartyTroopUpgradeModel;
								bool flag4 = partyTroopUpgradeModel.IsTroopUpgradeable(Hero.MainHero.PartyBelongedTo.Party, characterAtIndex);
								if (flag4)
								{
									int xpCostForUpgrade = Campaign.Current.Models.PartyTroopUpgradeModel.GetXpCostForUpgrade(Hero.MainHero.PartyBelongedTo.Party, characterAtIndex, characterAtIndex.UpgradeTargets[0]);
									num3 %= xpCostForUpgrade;
									bool flag5 = num3 + num >= xpCostForUpgrade && num3 != 0;
									if (flag5)
									{
										this._empoweredUndead++;
										bool flag6 = this._leveledUpUndead.ContainsKey(characterAtIndex.Name.ToString());
										if (flag6)
										{
											Dictionary<string, int> leveledUpUndead = this._leveledUpUndead;
											string text = characterAtIndex.Name.ToString();
											int num4 = leveledUpUndead[text];
											leveledUpUndead[text] = num4 + 1;
										}
										else
										{
											this._leveledUpUndead.Add(characterAtIndex.Name.ToString(), 1);
										}
									}
									Hero.MainHero.PartyBelongedTo.MemberRoster.AddXpToTroop(characterAtIndex, 250);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00080898 File Offset: 0x0007EA98
		private void PurificationResultInit(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			CursedSiteComponent cursedSiteComponent = currentSettlement.SettlementComponent as CursedSiteComponent;
			int num = 72;
			MBTextManager.SetTextVariable("PURIFICATION_DURATION", num);
			MBTextManager.SetTextVariable("PURIFICATION_RESULT", TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_purify_success", "Your party succeeds in placing seals and wards around the area dampening the effects of the curse. You estimate the wards will hold for {PURIFICATION_DURATION} hours.", false), false);
			bool flag = this.numberOfTroopsFromInteraction > 0;
			if (flag)
			{
				MBTextManager.SetTextVariable("PURIFICATION_WOUNDED_RESULT_NUMBER", this.numberOfTroopsFromInteraction);
				MBTextManager.SetTextVariable("WOUNDED_RESULT", TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_purify_wounded_result", "Staying in the cursed area while performing the ritual has taken a toll on your men. {PURIFICATION_WOUNDED_RESULT_NUMBER} of your party members have become wounded.", false), false);
			}
			Hero.MainHero.AddReligiousInfluence(Hero.MainHero.GetDominantReligion(), 5, true);
			Hero.MainHero.AddSkillXp(TORSkills.Faith, 300f);
			cursedSiteComponent.IsActive = false;
			cursedSiteComponent.WardHours = num;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0008095C File Offset: 0x0007EB5C
		private void GhostResultInit(MenuCallbackArgs args)
		{
			bool flag = this.numberOfTroopsFromInteraction > 0;
			if (flag)
			{
				MBTextManager.SetTextVariable("GHOST_RESULT_NUMBER", this.numberOfTroopsFromInteraction);
				MBTextManager.SetTextVariable("GHOST_RESULT", TORTextHelper.GetTextObject("tor_custom_settlement_cursed_site_ghosts_result", "You successfully bind {GHOST_RESULT_NUMBER} spirits to your command.", false), false);
				Campaign.Current.GetCampaignBehavior<TORCustomSettlementCampaignBehavior>().SetLastGhostRecruitmentTime(Hero.MainHero, (int)CampaignTime.Now.ToDays);
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000809CC File Offset: 0x0007EBCC
		private void EmpoweringResultInit(MenuCallbackArgs args)
		{
			bool flag = this._empoweredUndead > 0;
			if (flag)
			{
				MBTextManager.SetTextVariable("UNDEAD_UPGRADES", this._empoweredUndead);
				MBTextManager.SetTextVariable("EMPOWERING_RESULT", "{UNDEAD_UPGRADES} of your minions grew stronger.", false);
				string text = "";
				foreach (KeyValuePair<string, int> keyValuePair in this._leveledUpUndead)
				{
					text = string.Concat(new string[]
					{
						text,
						keyValuePair.Key,
						" - ",
						keyValuePair.Value.ToString(),
						"\n"
					});
				}
				MBTextManager.SetTextVariable("EMPOWERING_LIST", text, false);
				this._empoweredUndead = 0;
				this._leveledUpUndead.Clear();
			}
			Hero.MainHero.AddCustomResource("DarkEnergy", -100f);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00080ACC File Offset: 0x0007ECCC
		public static bool CanPartyRecruitGhosts(MobileParty party)
		{
			return party.IsLordParty && !party.IsEngaging && party.IsActive && party.Army == null && !party.IsDisbanding && !party.IsCurrentlyUsedByAQuest && party.CurrentSettlement == null && party.MapEvent == null && !party.Ai.IsDisabled && party.LeaderHero != null && (party.LeaderHero.IsNecromancer() || party.LeaderHero.IsVampire()) && party.PartySizeRatio < 0.8f;
		}

		// Token: 0x040008E9 RID: 2281
		public static int MinimumDaysBetweenRaisingGhosts = 3;

		// Token: 0x040008EA RID: 2282
		private const int _empoweringUndeadCost = 100;

		// Token: 0x040008EB RID: 2283
		private int _empoweredUndead = 0;

		// Token: 0x040008EC RID: 2284
		private Dictionary<string, int> _leveledUpUndead = new Dictionary<string, int>();
	}
}
