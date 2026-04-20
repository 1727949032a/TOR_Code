using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.PostBattleLoot;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.ServeAsAHireling
{
	// Token: 0x020001CE RID: 462
	public class ServeAsAHirelingCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x000862CC File Offset: 0x000844CC
		private bool _hirelingEnlistingLordIsAttacking
		{
			get
			{
				Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
				bool flag;
				if (hirelingEnlistingLord == null)
				{
					flag = false;
				}
				else
				{
					MobileParty partyBelongedTo = hirelingEnlistingLord.PartyBelongedTo;
					BattleSideEnum? battleSideEnum;
					if (partyBelongedTo == null)
					{
						battleSideEnum = null;
					}
					else
					{
						MapEventSide mapEventSide = partyBelongedTo.MapEventSide;
						battleSideEnum = ((mapEventSide != null) ? new BattleSideEnum?(mapEventSide.MissionSide) : null);
					}
					BattleSideEnum? battleSideEnum2 = battleSideEnum;
					flag = battleSideEnum2.GetValueOrDefault() == BattleSideEnum.Attacker;
				}
				return flag;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00086324 File Offset: 0x00084524
		public static bool IsStartingBattle
		{
			get
			{
				Campaign campaign = Campaign.Current;
				bool? flag;
				if (campaign == null)
				{
					flag = null;
				}
				else
				{
					ServeAsAHirelingCampaignBehavior campaignBehavior = campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
					flag = ((campaignBehavior != null) ? new bool?(campaignBehavior._startBattle) : null);
				}
				bool? flag2 = flag;
				return flag2.GetValueOrDefault();
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0008636C File Offset: 0x0008456C
		public static bool InPostBattleTransition
		{
			get
			{
				Campaign campaign = Campaign.Current;
				bool? flag;
				if (campaign == null)
				{
					flag = null;
				}
				else
				{
					ServeAsAHirelingCampaignBehavior campaignBehavior = campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
					flag = ((campaignBehavior != null) ? new bool?(campaignBehavior._inPostBattleTransition) : null);
				}
				bool? flag2 = flag;
				return flag2.GetValueOrDefault();
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000863B3 File Offset: 0x000845B3
		public float DurationInDays
		{
			get
			{
				return this._durationInDays;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x000863BB File Offset: 0x000845BB
		public int ManuallyFoughtBattles
		{
			get
			{
				return this._manuallyFoughtBattles;
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000863C3 File Offset: 0x000845C3
		internal static void MarkHirelingWaitMenuShown()
		{
			Campaign.Current.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>()._hirelingWaitMenuShown = true;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000863D8 File Offset: 0x000845D8
		public bool IsEnlisted()
		{
			return this._hirelingEnlisted;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000863F0 File Offset: 0x000845F0
		public Hero EnlistingLord
		{
			get
			{
				return this._hirelingEnlistingLord;
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000863F8 File Offset: 0x000845F8
		internal static bool ShouldSuppressHirelingBattleInfluence(Hero hero, float value)
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			return serveAsAHirelingCampaignBehavior != null && serveAsAHirelingCampaignBehavior._hirelingEnlisted && !serveAsAHirelingCampaignBehavior._hirelingLordIsFightingWithoutPlayer && ((hero != null) ? hero.Clan : null) == Clan.PlayerClan && value > 0f;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00086450 File Offset: 0x00084650
		private bool HasTrackedWinningFieldHirelingBattle()
		{
			MapEvent joinedHirelingCleanupBattle = this._joinedHirelingCleanupBattle;
			return this._hirelingEnlisted && !this._hirelingLordIsFightingWithoutPlayer && joinedHirelingCleanupBattle != null && joinedHirelingCleanupBattle.IsPlayerMapEvent && !joinedHirelingCleanupBattle.IsSiegeAssault && joinedHirelingCleanupBattle.HasWinner && joinedHirelingCleanupBattle.PlayerSide == joinedHirelingCleanupBattle.WinningSide;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000864A8 File Offset: 0x000846A8
		private bool HasTrackedCapturePhaseHirelingVictory()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			MapEvent joinedHirelingCleanupBattle = this._joinedHirelingCleanupBattle;
			return this._hirelingEnlisted && !this._hirelingLordIsFightingWithoutPlayer && joinedHirelingCleanupBattle != null && !joinedHirelingCleanupBattle.IsSiegeAssault && joinedHirelingCleanupBattle.HasWinner && playerEncounter != null && PlayerEncounter.EncounterSettlement == null && playerEncounter.EncounterState == PlayerEncounterState.CaptureHeroes && battle == joinedHirelingCleanupBattle;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0008650C File Offset: 0x0008470C
		private static bool FinalizeTrackedHirelingVictory(ServeAsAHirelingCampaignBehavior behavior)
		{
			ServeAsAHirelingCampaignBehavior.ClearCurrentHirelingLoot();
			bool flag = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null;
			if (flag)
			{
				PlayerEncounter.Finish(false);
			}
			MobileParty mainParty = MobileParty.MainParty;
			bool flag2 = mainParty != null;
			if (flag2)
			{
				mainParty.MapEventSide = null;
				mainParty.BesiegerCamp = null;
				mainParty.CurrentSettlement = null;
			}
			behavior._startBattle = false;
			behavior._inPostBattleTransition = false;
			behavior._joinedHirelingCleanupBattle = null;
			behavior._deadJoinedEncounterCleanupTicks = 0;
			behavior._hirelingWaitMenuShown = false;
			GameMenu.ActivateGameMenu("hireling_menu");
			behavior._hirelingWaitMenuShown = true;
			behavior.SetActivities();
			MenuContext currentMenuContext = Campaign.Current.CurrentMenuContext;
			if (currentMenuContext != null)
			{
				currentMenuContext.Refresh();
			}
			return true;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000865C0 File Offset: 0x000847C0
		internal static bool TryFinalizeTrackedHirelingVictory()
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			bool flag = serveAsAHirelingCampaignBehavior == null || !serveAsAHirelingCampaignBehavior.HasTrackedWinningFieldHirelingBattle();
			return !flag && ServeAsAHirelingCampaignBehavior.FinalizeTrackedHirelingVictory(serveAsAHirelingCampaignBehavior);
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00086604 File Offset: 0x00084804
		internal static bool TryFinalizeTrackedHirelingVictoryFromCaptureHeroes()
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			bool flag = serveAsAHirelingCampaignBehavior == null || !serveAsAHirelingCampaignBehavior.HasTrackedCapturePhaseHirelingVictory();
			return !flag && ServeAsAHirelingCampaignBehavior.FinalizeTrackedHirelingVictory(serveAsAHirelingCampaignBehavior);
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00086648 File Offset: 0x00084848
		internal static bool ShouldSuppressHirelingInfluenceGain(Clan clan, float influenceChange)
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			return serveAsAHirelingCampaignBehavior != null && serveAsAHirelingCampaignBehavior._hirelingEnlisted && clan == Clan.PlayerClan && influenceChange > 0f;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0008668C File Offset: 0x0008488C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.Initialize));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.EnlistingLordPartyEntersSettlement));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyLeavesSettlement));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.ControlPlayerLoot));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.MenuOpened));
			CampaignEvents.GameMenuOptionSelectedEvent.AddNonSerializedListener(this, new Action<GameMenu, GameMenuOption>(this.ContinueTimeAfterLeftSettlementWhileEnlisted));
			CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, new Action(this.WeeklyRenownGain));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.SkillGain));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.LeaveKingdomEvent));
			CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, RaidEventComponent>(this.OnRaidCompleted));
			CampaignEvents.OnQuarterDailyPartyTick.AddNonSerializedListener(this, new Action<MobileParty>(this.IgnoreHirelingPartyRefresh));
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000867D4 File Offset: 0x000849D4
		private void IgnoreHirelingPartyRefresh(MobileParty mobileParty)
		{
			bool flag = MobileParty.MainParty == mobileParty && this._hirelingEnlisted;
			if (flag)
			{
				MobileParty.MainParty.IgnoreForHours(8f);
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0008680C File Offset: 0x00084A0C
		private void OnRaidCompleted(BattleSideEnum side, RaidEventComponent component)
		{
			bool flag = !this._hirelingEnlisted || !component.IsPlayerMapEvent;
			if (!flag)
			{
				this._hirelingWaitMenuShown = false;
				bool flag2 = this.HasPendingNativeHirelingEncounterCleanup();
				if (!flag2)
				{
					MobileParty mainParty = MobileParty.MainParty;
					Settlement currentSettlement = mainParty.CurrentSettlement;
					Settlement encounterSettlement = PlayerEncounter.EncounterSettlement;
					bool flag3 = currentSettlement == null && encounterSettlement == null;
					if (!flag3)
					{
						while (Campaign.Current.CurrentMenuContext != null)
						{
							GameMenu.ExitToLast();
						}
						bool flag4 = currentSettlement != null;
						if (flag4)
						{
							bool flag5 = encounterSettlement != null;
							if (flag5)
							{
								PlayerEncounter.LeaveSettlement();
							}
							else
							{
								LeaveSettlementAction.ApplyForParty(mainParty);
								PartyBase.MainParty.SetVisualAsDirty();
							}
						}
						bool flag6 = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null && PlayerEncounter.Current.EncounterState == PlayerEncounterState.End;
						if (flag6)
						{
							PlayerEncounter.Finish(false);
						}
						bool flag7 = PlayerEncounter.LocationEncounter != null;
						if (flag7)
						{
							PlayerEncounter.LocationEncounter = null;
						}
						GameMenu.ActivateGameMenu("hireling_menu");
					}
				}
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00086910 File Offset: 0x00084B10
		private void LeaveKingdomEvent(Clan clan, Kingdom kingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail arg4, bool arg5)
		{
			bool flag = clan == Clan.PlayerClan && this.IsEnlisted();
			if (flag)
			{
				this.LeaveLordPartyAction();
			}
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0008693C File Offset: 0x00084B3C
		private void SkillGain()
		{
			bool hirelingEnlisted = this._hirelingEnlisted;
			if (hirelingEnlisted)
			{
				bool flag = this._currentTrainedSkill == null;
				if (flag)
				{
					List<SkillObject> hirelingActivities = this._activities.GetHirelingActivities(Hero.MainHero.GetCareer());
					bool flag2 = hirelingActivities.Count > 0;
					if (flag2)
					{
						bool flag3 = this._currentActivityIndex < 0 || this._currentActivityIndex >= hirelingActivities.Count;
						if (flag3)
						{
							this._currentActivityIndex = 0;
						}
						this._currentTrainedSkill = hirelingActivities[this._currentActivityIndex];
					}
				}
				bool flag4 = this._currentTrainedSkill != null && Hero.MainHero.IsHealthFull();
				if (flag4)
				{
					Hero.MainHero.AddSkillXp(this._currentTrainedSkill, 25f);
				}
			}
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00086A00 File Offset: 0x00084C00
		private void WeeklyRenownGain()
		{
			bool flag = Hero.MainHero.IsEnlisted();
			if (flag)
			{
				int num = 5;
				int tier = Hero.MainHero.Clan.Tier;
				num += tier;
				Hero.MainHero.Clan.AddRenown((float)num, true);
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00086A48 File Offset: 0x00084C48
		private void ContinueTimeAfterLeftSettlementWhileEnlisted(GameMenu menu, GameMenuOption option)
		{
			bool flag = this._hirelingEnlisted && option.IdString == "town_leave";
			if (flag)
			{
				GameMenu.ActivateGameMenu("hireling_menu");
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.StoppableFastForward;
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00086A90 File Offset: 0x00084C90
		private float GetEnlistingLordEventStrengthRatio(MobileParty lordParty)
		{
			BattleSideEnum side = lordParty.Party.Side;
			float num;
			float num2;
			lordParty.MapEvent.GetStrengthsRelativeToParty(side, out num, out num2);
			bool flag = num2 > 0f;
			float num3;
			if (flag)
			{
				num3 = num / num2;
			}
			else
			{
				num3 = 1f;
			}
			return num3;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00086ADC File Offset: 0x00084CDC
		private bool IsHirelingSettlementEncounterSafe(Settlement settlement)
		{
			return settlement != null && !this._inPostBattleTransition && settlement.SiegeEvent == null && settlement.Party.MapEvent == null;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00086B14 File Offset: 0x00084D14
		private void EnsureHirelingSettlementEncounter(Settlement settlement)
		{
			bool flag = settlement == null;
			if (!flag)
			{
				bool flag2 = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement != settlement;
				if (flag2)
				{
					this._inPostBattleTransition = false;
					PlayerEncounter.Finish(false);
				}
				bool flag3 = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == settlement && PlayerEncounter.LocationEncounter == null;
				if (flag3)
				{
					PlayerEncounter.EnterSettlement();
				}
				else
				{
					EnterSettlementAction.ApplyForParty(MobileParty.MainParty, settlement);
					bool flag4 = PlayerEncounter.Current == null || PlayerEncounter.EncounterSettlement != settlement;
					if (flag4)
					{
						EncounterManager.StartSettlementEncounter(MobileParty.MainParty, settlement);
					}
				}
			}
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00086BB4 File Offset: 0x00084DB4
		private MobileParty GetCurrentHirelingBattleParty()
		{
			ServeAsAHirelingCampaignBehavior.<>c__DisplayClass53_0 CS$<>8__locals1 = new ServeAsAHirelingCampaignBehavior.<>c__DisplayClass53_0();
			ServeAsAHirelingCampaignBehavior.<>c__DisplayClass53_0 CS$<>8__locals2 = CS$<>8__locals1;
			Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
			CS$<>8__locals2.lordParty = ((hirelingEnlistingLord != null) ? hirelingEnlistingLord.PartyBelongedTo : null);
			bool flag = CS$<>8__locals1.lordParty == null;
			MobileParty mobileParty;
			if (flag)
			{
				mobileParty = null;
			}
			else
			{
				bool flag2 = CS$<>8__locals1.lordParty.MapEvent != null;
				if (flag2)
				{
					MapEventSide mapEventSide = CS$<>8__locals1.lordParty.MapEventSide;
					BattleSideEnum? battleSideEnum = ((mapEventSide != null) ? new BattleSideEnum?(mapEventSide.MissionSide) : null);
					bool flag3 = ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(CS$<>8__locals1.lordParty.MapEvent, battleSideEnum);
					if (flag3)
					{
						mobileParty = CS$<>8__locals1.lordParty;
					}
					else
					{
						mobileParty = null;
					}
				}
				else
				{
					Army army = CS$<>8__locals1.lordParty.Army;
					MobileParty mobileParty2;
					if (army == null)
					{
						mobileParty2 = null;
					}
					else
					{
						Hero armyOwner = army.ArmyOwner;
						mobileParty2 = ((armyOwner != null) ? armyOwner.PartyBelongedTo : null);
					}
					MobileParty mobileParty3 = mobileParty2;
					bool flag4 = ((mobileParty3 != null) ? mobileParty3.MapEvent : null) == null || !mobileParty3.MapEvent.IsSiegeAssault;
					if (flag4)
					{
						mobileParty = null;
					}
					else
					{
						bool flag5 = CS$<>8__locals1.lordParty.BesiegerCamp != null && CS$<>8__locals1.lordParty.BesiegerCamp == mobileParty3.BesiegerCamp;
						bool flag6 = CS$<>8__locals1.lordParty.CurrentSettlement != null && CS$<>8__locals1.lordParty.CurrentSettlement == mobileParty3.CurrentSettlement && CS$<>8__locals1.lordParty.CurrentSettlement == mobileParty3.MapEvent.MapEventSettlement;
						bool flag7;
						if ((flag5 || flag6) && mobileParty3.MapEvent.InvolvedParties.Any((PartyBase x) => x == CS$<>8__locals1.lordParty.Party))
						{
							MapEvent mapEvent = mobileParty3.MapEvent;
							MapEventSide mapEventSide2 = mobileParty3.MapEventSide;
							flag7 = ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(mapEvent, (mapEventSide2 != null) ? new BattleSideEnum?(mapEventSide2.MissionSide) : null);
						}
						else
						{
							flag7 = false;
						}
						bool flag8 = flag7;
						if (flag8)
						{
							mobileParty = mobileParty3;
						}
						else
						{
							mobileParty = null;
						}
					}
				}
			}
			return mobileParty;
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00086D78 File Offset: 0x00084F78
		private bool HasExternalRaidInterrupter(MapEvent mapEvent)
		{
			IEnumerable<PartyBase> defaultSettlementDefenders = mapEvent.MapEventSettlement.GetInvolvedPartiesForEventType(mapEvent.EventType);
			return mapEvent.DefenderSide.Parties.Any((MapEventParty defenderParty) => !defaultSettlementDefenders.Contains(defenderParty.Party));
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00086DC4 File Offset: 0x00084FC4
		internal static bool IsJoinableHirelingMapEvent(MapEvent mapEvent, BattleSideEnum? alliedSide)
		{
			bool flag = mapEvent == null || alliedSide == null || mapEvent.HasWinner;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				MapEventSide mapEventSide = mapEvent.GetMapEventSide(alliedSide.Value);
				MapEventSide mapEventSide2 = ((mapEventSide != null) ? mapEventSide.OtherSide : null);
				bool flag3 = mapEventSide == null || ((mapEventSide2 != null) ? mapEventSide2.LeaderParty : null) == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = mapEventSide.Parties.Any((MapEventParty x) => x.Party.NumberOfHealthyMembers > 0);
					bool flag5 = mapEventSide2.Parties.Any((MapEventParty x) => x.Party.NumberOfHealthyMembers > 0);
					bool flag6 = !flag4 || !flag5;
					flag2 = !flag6 && (mapEvent.HasTroopsOnBothSides() || mapEvent.IsSiegeAssault);
				}
			}
			return flag2;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00086EB8 File Offset: 0x000850B8
		internal static bool IsOngoingHirelingMapEvent(MapEvent mapEvent)
		{
			return mapEvent != null && !mapEvent.HasWinner;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00086EDC File Offset: 0x000850DC
		private bool HasJoinableHirelingBattle()
		{
			Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
			MobileParty mobileParty = ((hirelingEnlistingLord != null) ? hirelingEnlistingLord.PartyBelongedTo : null);
			MobileParty partyBelongedTo = Hero.MainHero.PartyBelongedTo;
			MapEvent mapEvent = ((partyBelongedTo != null) ? partyBelongedTo.MapEvent : null);
			MobileParty partyBelongedTo2 = Hero.MainHero.PartyBelongedTo;
			BattleSideEnum? battleSideEnum;
			if (partyBelongedTo2 == null)
			{
				battleSideEnum = null;
			}
			else
			{
				MapEventSide mapEventSide = partyBelongedTo2.MapEventSide;
				battleSideEnum = ((mapEventSide != null) ? new BattleSideEnum?(mapEventSide.MissionSide) : null);
			}
			BattleSideEnum? battleSideEnum2 = battleSideEnum;
			BattleSideEnum? battleSideEnum3;
			if (mobileParty == null)
			{
				battleSideEnum3 = null;
			}
			else
			{
				MapEventSide mapEventSide2 = mobileParty.MapEventSide;
				battleSideEnum3 = ((mapEventSide2 != null) ? new BattleSideEnum?(mapEventSide2.MissionSide) : null);
			}
			BattleSideEnum? battleSideEnum4 = battleSideEnum3;
			return ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(mapEvent, battleSideEnum2) || ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent((mobileParty != null) ? mobileParty.MapEvent : null, battleSideEnum4);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00086FA4 File Offset: 0x000851A4
		private bool HasPendingNativeHirelingEncounterCleanup()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			return this._inPostBattleTransition && playerEncounter != null && PlayerEncounter.EncounterSettlement == null && (playerEncounter.EncounterState == PlayerEncounterState.End || (battle != null && battle.HasWinner));
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00086FF0 File Offset: 0x000851F0
		internal static bool HasPendingNativeEncounterCleanup()
		{
			Campaign campaign = Campaign.Current;
			bool? flag;
			if (campaign == null)
			{
				flag = null;
			}
			else
			{
				ServeAsAHirelingCampaignBehavior campaignBehavior = campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
				flag = ((campaignBehavior != null) ? new bool?(campaignBehavior.HasPendingNativeHirelingEncounterCleanup()) : null);
			}
			bool? flag2 = flag;
			return flag2.GetValueOrDefault();
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0008703C File Offset: 0x0008523C
		private bool HasActiveNativeHirelingJoinedBattleEncounter()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			return playerEncounter != null && playerEncounter.IsJoinedBattle && battle != null && !battle.HasWinner && PlayerEncounter.EncounterSettlement == null && playerEncounter.EncounterState != PlayerEncounterState.End;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00087088 File Offset: 0x00085288
		private bool HasAnyNativeFieldEncounter()
		{
			return PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null;
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000870AC File Offset: 0x000852AC
		private bool HasDeadNativeFieldEncounter()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			return playerEncounter != null && PlayerEncounter.EncounterSettlement == null && (playerEncounter.EncounterState == PlayerEncounterState.End || (battle != null && battle.HasWinner));
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000870F0 File Offset: 0x000852F0
		private bool HasTrackedDeadHirelingResultEncounter()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			return this._joinedHirelingCleanupBattle != null && playerEncounter != null && PlayerEncounter.EncounterSettlement == null && battle == this._joinedHirelingCleanupBattle && !battle.IsSiegeAssault && battle.HasWinner && battle.PlayerSide == battle.WinningSide && playerEncounter.EncounterState == PlayerEncounterState.End;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00087154 File Offset: 0x00085354
		internal static bool ShouldSuppressTrackedHirelingBattleLoot(MapEvent mapEvent)
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			return serveAsAHirelingCampaignBehavior != null && serveAsAHirelingCampaignBehavior._hirelingEnlisted && !serveAsAHirelingCampaignBehavior._hirelingLordIsFightingWithoutPlayer && serveAsAHirelingCampaignBehavior._joinedHirelingCleanupBattle != null && mapEvent == serveAsAHirelingCampaignBehavior._joinedHirelingCleanupBattle && mapEvent.IsPlayerMapEvent && !mapEvent.IsSiegeAssault;
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000871B0 File Offset: 0x000853B0
		internal static bool CleanupTrackedDeadHirelingResultEncounter()
		{
			Campaign campaign = Campaign.Current;
			ServeAsAHirelingCampaignBehavior serveAsAHirelingCampaignBehavior = ((campaign != null) ? campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>() : null);
			bool flag = serveAsAHirelingCampaignBehavior == null || !serveAsAHirelingCampaignBehavior.HasTrackedDeadHirelingResultEncounter();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				PlayerEncounter playerEncounter = PlayerEncounter.Current;
				if (playerEncounter != null)
				{
					ItemRoster rosterToReceiveLootItems = playerEncounter.RosterToReceiveLootItems;
					if (rosterToReceiveLootItems != null)
					{
						rosterToReceiveLootItems.Clear();
					}
				}
				PendingLootedTroopManager.ResetAllPendingState();
				PlayerEncounter.Finish(false);
				MobileParty mainParty = MobileParty.MainParty;
				bool flag3 = mainParty != null;
				if (flag3)
				{
					mainParty.MapEventSide = null;
					mainParty.BesiegerCamp = null;
					mainParty.CurrentSettlement = null;
				}
				serveAsAHirelingCampaignBehavior._joinedHirelingCleanupBattle = null;
				serveAsAHirelingCampaignBehavior._deadJoinedEncounterCleanupTicks = 0;
				serveAsAHirelingCampaignBehavior._hirelingWaitMenuShown = false;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00087258 File Offset: 0x00085458
		internal static bool HasActiveNativeJoinedBattleEncounter()
		{
			Campaign campaign = Campaign.Current;
			bool? flag;
			if (campaign == null)
			{
				flag = null;
			}
			else
			{
				ServeAsAHirelingCampaignBehavior campaignBehavior = campaign.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
				flag = ((campaignBehavior != null) ? new bool?(campaignBehavior.HasActiveNativeHirelingJoinedBattleEncounter()) : null);
			}
			bool? flag2 = flag;
			return flag2.GetValueOrDefault();
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000872A4 File Offset: 0x000854A4
		private bool IsCurrentHirelingBattleJoinable(MobileParty battleParty)
		{
			return ((battleParty != null) ? battleParty.MapEventSide : null) != null && ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(battleParty.MapEvent, new BattleSideEnum?(battleParty.MapEventSide.MissionSide));
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000872E4 File Offset: 0x000854E4
		private void MenuOpened(MenuCallbackArgs obj)
		{
			string stringId = obj.MenuContext.GameMenu.StringId;
			bool flag = this.IsEnlisted() && stringId == "encounter" && !this._startBattle;
			if (flag)
			{
				bool flag2 = this.HasTrackedDeadHirelingResultEncounter();
				if (flag2)
				{
					PlayerEncounter playerEncounter = PlayerEncounter.Current;
					if (playerEncounter != null)
					{
						ItemRoster rosterToReceiveLootItems = playerEncounter.RosterToReceiveLootItems;
						if (rosterToReceiveLootItems != null)
						{
							rosterToReceiveLootItems.Clear();
						}
					}
					PendingLootedTroopManager.ResetAllPendingState();
					PlayerEncounter.Finish(false);
					MobileParty mainParty = MobileParty.MainParty;
					mainParty.MapEventSide = null;
					mainParty.BesiegerCamp = null;
					mainParty.CurrentSettlement = null;
					this._joinedHirelingCleanupBattle = null;
					this._deadJoinedEncounterCleanupTicks = 0;
					this._hirelingWaitMenuShown = false;
					GameMenu.SwitchToMenu("hireling_menu");
					this._hirelingWaitMenuShown = true;
				}
				else
				{
					bool flag3 = this.HasAnyNativeFieldEncounter();
					if (!flag3)
					{
						GameMenu.SwitchToMenu("hireling_menu");
						this._hirelingWaitMenuShown = true;
					}
				}
			}
			else
			{
				bool flag4 = this._startBattle && stringId == "join_encounter" && !this._debugSkipBattles;
				if (flag4)
				{
					PlayerEncounter.JoinBattle(this.GetCurrentHirelingBattleParty().MapEventSide.MissionSide);
					MapEvent mapEvent;
					if ((mapEvent = PlayerEncounter.Battle) == null)
					{
						MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
						mapEvent = ((currentHirelingBattleParty != null) ? currentHirelingBattleParty.MapEvent : null);
					}
					this._joinedHirelingCleanupBattle = mapEvent;
					this._deadJoinedEncounterCleanupTicks = 0;
					GameMenu.SwitchToMenu("encounter");
				}
				else
				{
					bool flag5 = this._startBattle && stringId == "encounter" && !this._debugSkipBattles;
					if (flag5)
					{
						bool siegeBattleMissionStarted = this._siegeBattleMissionStarted;
						if (siegeBattleMissionStarted)
						{
							MobileParty currentHirelingBattleParty2 = this.GetCurrentHirelingBattleParty();
							PlayerEncounter.JoinBattle(currentHirelingBattleParty2.MapEventSide.MissionSide);
							this._joinedHirelingCleanupBattle = PlayerEncounter.Battle ?? currentHirelingBattleParty2.MapEvent;
							this._deadJoinedEncounterCleanupTicks = 0;
							this._siegeBattleMissionStarted = false;
						}
						this._startBattle = false;
						MapEvent mapEvent2 = PlayerEncounter.Battle ?? Hero.MainHero.PartyBelongedTo.MapEvent;
						bool flag6 = mapEvent2 != null;
						if (flag6)
						{
							this._joinedHirelingCleanupBattle = mapEvent2;
							this._deadJoinedEncounterCleanupTicks = 0;
						}
						bool flag7 = Hero.MainHero.PartyBelongedTo.MapEvent != null;
						if (flag7)
						{
							MenuHelper.EncounterAttackConsequence(obj);
						}
						else
						{
							this._startBattle = true;
						}
					}
					bool flag8 = this._debugSkipBattles && this._hirelingEnlistingLordIsAttacking;
					if (flag8)
					{
						this._startBattle = false;
					}
				}
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0008754C File Offset: 0x0008574C
		private void LeaveEnlistingParty(string menuToReturn, bool desertion = false)
		{
			bool flag = !desertion;
			if (flag)
			{
				desertion = this._durationInDays < 25f;
			}
			bool desertion2 = desertion;
			if (desertion2)
			{
				TextObject textObject = TORTextHelper.GetTextObject("tor_hireling_desert_warning_text", "This will harm your relations with the entire faction.", false);
				GameTexts.SetVariable("HIRELING_DESERT_TEXT", textObject);
			}
			else
			{
				GameTexts.SetVariable("HIRELING_DESERT_TEXT", "");
			}
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_hireling_abandon_party_title", "Abandon Party", false);
			TextObject textObject3 = TORTextHelper.GetTextObject("tor_hireling_abandon_party_text", "Are you sure you want to abandon the party? {HIRELING_DESERT_TEXT}", false);
			TextObject textObject4 = TORTextHelper.GetTextObject("tor_hireling_yes_text", "Yes", false);
			TextObject textObject5 = TORTextHelper.GetTextObject("tor_hireling_no_text", "No", false);
			InformationManager.ShowInquiry(new InquiryData(textObject2.ToString(), textObject3.ToString(), true, true, textObject4.ToString(), textObject5.ToString(), delegate
			{
				bool desertion3 = desertion;
				if (desertion3)
				{
					ChangeCrimeRatingAction.Apply(this._hirelingEnlistingLord.MapFaction, 55f, true);
					foreach (Clan clan in this._hirelingEnlistingLord.Clan.Kingdom.Clans)
					{
						bool flag2 = !clan.IsUnderMercenaryService;
						if (flag2)
						{
							ChangeRelationAction.ApplyPlayerRelation(clan.Leader, -10, true, true);
						}
					}
				}
				GameMenu.ExitToLast();
				this.LeaveLordPartyAction();
			}, delegate
			{
				GameMenu.ActivateGameMenu(menuToReturn);
			}, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0008766C File Offset: 0x0008586C
		private void InitializeDialogs(CampaignGameStarter campaignGameStarter)
		{
			TextObject textObject = new TextObject("{HIRELING_QUIT_TEXT}", null);
			TextObject textObject2 = new TextObject("{HIRELING_EXPLAIN_TEXT}", null);
			TextObject textObject3 = new TextObject("{HIRELING_DECISION_TEXT}", null);
			campaignGameStarter.AddPlayerLine("convincelord", "lord_talk_speak_diplomacy_2", "payedsword_quit_sure", TORTextHelper.GetText("tor_hireling_quit_service_text", "I would like to quit my service.", false), new ConversationSentence.OnConditionDelegate(this.QuitCondition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("payedsword_quit_sure", "payedsword_quit_sure", "payedsword_quit_choice", TORTextHelper.GetText("tor_hireling_are_you_sure_text", "Are you sure?", false), null, null, 100, null);
			campaignGameStarter.AddPlayerLine("payedsword_quit_choice", "payedsword_quit_choice", "payedsword_quit", TORTextHelper.GetText("tor_hireling_yes_leave_text", "Yes i want to leave", false), null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("payedsword_quit_choice", "payedsword_quit_choice", "lord_pretalk", TORTextHelper.GetText("tor_hireling_think_about_it_text", "I have to think about this.", false), null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("payedsword_quit", "payedsword_quit", "end", textObject.Value, null, new ConversationSentence.OnConsequenceDelegate(this.LeaveLordPartyAction), 100, null);
			campaignGameStarter.AddPlayerLine("convincelord", "lord_talk_speak_diplomacy_2", "payedsword_explain", TORTextHelper.GetText("tor_hireling_offer_sword_text", "I am hereby offering my sword.", false), () => this.SanityCheck() && !this.IsEnlisted() && ServeAsAHirelingHelpers.HirelingServiceConditions(), null, 100, null, null);
			campaignGameStarter.AddDialogLine("payedsword_explain", "payedsword_explain", "hireling_decide_player", textObject2.Value, null, null, 200, null);
			string text = "hireling_decide_player";
			string text2 = "hireling_decide_player";
			string text3 = "hireling_prompt";
			string text4 = TORTextHelper.GetText("tor_hireling_accept_text", "I accept my Lord.", false);
			ConversationSentence.OnConditionDelegate onConditionDelegate;
			if ((onConditionDelegate = ServeAsAHirelingCampaignBehavior.<>O.<0>__HirelingServiceConditions) == null)
			{
				onConditionDelegate = (ServeAsAHirelingCampaignBehavior.<>O.<0>__HirelingServiceConditions = new ConversationSentence.OnConditionDelegate(ServeAsAHirelingHelpers.HirelingServiceConditions));
			}
			campaignGameStarter.AddPlayerLine(text, text2, text3, text4, onConditionDelegate, delegate
			{
				this.DisplayPrompt(new Action(this.EnlistPlayer));
			}, 100, null, null);
			campaignGameStarter.AddPlayerLine("hireling_decide_player", "hireling_decide_player", "lord_pretalk", TORTextHelper.GetText("tor_hireling_think_about_it_text", "I have to think about this.", false), null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("hireling_prompt", "hireling_prompt", "hireling_decision", TORTextHelper.GetText("tor_hireling_ellipsis_text", "...", false), null, null, 100, null);
			campaignGameStarter.AddPlayerLine("hireling_decision", "hireling_decision", "lord_pretalk", TORTextHelper.GetText("tor_hireling_think_about_it_text", "I have to think about this.", false), () => this._enlistInquiryDeclined, null, 100, null, null);
			campaignGameStarter.AddDialogLine("hireling_decision", "hireling_decision", "end", textObject3.Value, null, null, 100, null);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000878E0 File Offset: 0x00085AE0
		private bool SanityCheck()
		{
			Hero oneToOneConversationHero = Campaign.Current.ConversationManager.OneToOneConversationHero;
			return Clan.PlayerClan.MapFaction == Clan.PlayerClan && MobileParty.MainParty.Army == null && oneToOneConversationHero.IsPartyLeader;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00087928 File Offset: 0x00085B28
		private bool QuitCondition()
		{
			bool flag = Campaign.Current.ConversationManager.OneToOneConversationHero != this._hirelingEnlistingLord;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				string stringId = Campaign.Current.ConversationManager.OneToOneConversationCharacter.Culture.StringId;
				TextObject textObject;
				bool flag3 = GameTexts.TryGetText("tor_hirelinglordquit", out textObject, stringId);
				if (flag3)
				{
					GameTexts.SetVariable("HIRELING_QUIT_TEXT", textObject.Value);
				}
				else
				{
					TextObject textObject2;
					bool flag4 = GameTexts.TryGetText("tor_hirelinglordquit", out textObject2, null);
					if (flag4)
					{
						GameTexts.SetVariable("HIRELING_QUIT_TEXT", textObject2.Value);
					}
				}
				flag2 = this.IsEnlisted() && this._durationInDays > 25f;
			}
			return flag2;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000879E4 File Offset: 0x00085BE4
		private void DisplayPrompt(Action enlistPlayer)
		{
			TextObject textObject = GameTexts.FindText("tor_hireling", "prompttitle");
			TextObject textObject2 = GameTexts.FindText("tor_hireling", "prompttext");
			this._enlistInquiryDeclined = false;
			InquiryData inquiryData = new InquiryData(textObject.ToString(), textObject2.ToString(), true, true, TORTextHelper.GetText("tor_inquiry_accept_text", "Accept", false), TORTextHelper.GetText("tor_inquiry_decline_text", "Decline", false), enlistPlayer, delegate
			{
				this._enlistInquiryDeclined = true;
			}, "", 0f, null, null, null);
			InformationManager.ShowInquiry(inquiryData, false, false);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00087A70 File Offset: 0x00085C70
		private void SetupHirelingMenu(CampaignGameStarter campaignGameStarter)
		{
			TextObject textObject = new TextObject("{ENLISTING_TEXT}", null);
			campaignGameStarter.AddGameMenuOption("town", "town_back_to_hireling", TORTextHelper.GetText("tor_hireling_back_text", "Back", false), delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Leave;
				return this.IsEnlisted();
			}, delegate(MenuCallbackArgs args)
			{
				GameMenu.SwitchToMenu("hireling_menu");
			}, true, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("hireling_menu", textObject.Value, new OnInitDelegate(this.party_wait_talk_to_other_members_on_init), new OnConditionDelegate(this.wait_on_condition), null, new OnTickDelegate(this.wait_on_tick), GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);
			TextObject textObject2 = TORTextHelper.GetTextObject("tor_hireling_enter_settlement_text", "Enter the settlement", false);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "enter_town", textObject2.ToString(), delegate(MenuCallbackArgs args)
			{
				bool flag = !this.IsEnlisted();
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					args.optionLeaveType = GameMenuOption.LeaveType.Continue;
					Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
					object obj;
					if (hirelingEnlistingLord == null)
					{
						obj = null;
					}
					else
					{
						MobileParty partyBelongedTo = hirelingEnlistingLord.PartyBelongedTo;
						obj = ((partyBelongedTo != null) ? partyBelongedTo.CurrentSettlement : null);
					}
					flag2 = obj != null;
				}
				return flag2;
			}, delegate(MenuCallbackArgs args)
			{
				Settlement currentSettlement = this._hirelingEnlistingLord.PartyBelongedTo.CurrentSettlement;
				bool flag3 = currentSettlement.SiegeEvent != null;
				if (!flag3)
				{
					this.EnsureHirelingSettlementEncounter(currentSettlement);
					bool isTown = currentSettlement.IsTown;
					if (isTown)
					{
						GameMenu.SwitchToMenu("town");
					}
					else
					{
						bool isVillage = currentSettlement.IsVillage;
						if (isVillage)
						{
							GameMenu.SwitchToMenu("village");
						}
						else
						{
							bool isCastle = currentSettlement.IsCastle;
							if (isCastle)
							{
								GameMenu.SwitchToMenu("castle");
							}
						}
					}
				}
			}, true, -1, false, null);
			TextObject textObject3 = new TextObject("{PAUSE_ONOFF_TEXT}", null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "pause_time_option", textObject3.Value, null, new GameMenuOption.OnConsequenceDelegate(this.PauseModeToggle), false, -1, false, null);
			TextObject textObject4 = GameTexts.FindText("tor_hireling", "pausetime");
			textObject4.SetTextVariable("PAUSE_ONOFF", "off");
			GameTexts.SetVariable("PAUSE_ONOFF_TEXT", textObject4);
			TextObject textObject5 = GameTexts.FindText("tor_hireling", "talktolord");
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity0_option", textObject5.Value, null, delegate(MenuCallbackArgs args)
			{
				this.StartDialog();
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "empty", "", delegate(MenuCallbackArgs args)
			{
				args.IsEnabled = false;
				return true;
			}, null, false, -1, false, null);
			TextObject textObject6 = new TextObject("{HIRELINGACTIVITYTEXT0}", null);
			TextObject textObject7 = new TextObject("{HIRELINGACTIVITYTEXT1}", null);
			TextObject textObject8 = new TextObject("{HIRELINGACTIVITYTEXT2}", null);
			TextObject textObject9 = new TextObject("{HIRELINGACTIVITYTEXT3}", null);
			TextObject textObject10 = new TextObject("{HIRELINGACTIVITYTEXT4}", null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity0_option", textObject6.Value, (MenuCallbackArgs args) => this.HoverActiviy(0, args), delegate(MenuCallbackArgs args)
			{
				this.ToggleActivity(0, args);
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity1_option", textObject7.Value, (MenuCallbackArgs args) => this.HoverActiviy(1, args), delegate(MenuCallbackArgs args)
			{
				this.ToggleActivity(1, args);
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity2_option", textObject8.Value, (MenuCallbackArgs args) => this.HoverActiviy(2, args), delegate(MenuCallbackArgs args)
			{
				this.ToggleActivity(2, args);
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity3_option", textObject9.Value, (MenuCallbackArgs args) => this.HoverActiviy(3, args), delegate(MenuCallbackArgs args)
			{
				this.ToggleActivity(3, args);
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "activity4_option", textObject10.Value, (MenuCallbackArgs args) => this.HoverActiviy(4, args), delegate(MenuCallbackArgs args)
			{
				this.ToggleActivity(4, args);
			}, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "empty", "", delegate(MenuCallbackArgs args)
			{
				args.IsEnabled = false;
				return true;
			}, null, false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_menu", "party_wait_leave", TORTextHelper.GetText("tor_hireling_desert_text", "Desert", false), delegate(MenuCallbackArgs args)
			{
				TextObject textObject11 = TORTextHelper.GetTextObject("tor_hireling_desert_warning", "This will damage your reputation with the {FACTION}. Serve for {MINIMUMSERVEDAYS} days, and speak to your enlisting Lord to avoid consequences.", false);
				string text = ((this._hirelingEnlistingLord != null) ? this._hirelingEnlistingLord.MapFaction.Name.ToString() : "DATA CORRUPTION ERROR");
				textObject11.SetTextVariable("FACTION", text);
				textObject11.SetTextVariable("MINIMUMSERVEDAYS", 25f, 2);
				args.Tooltip = textObject11;
				args.optionLeaveType = GameMenuOption.LeaveType.Escape;
				return true;
			}, delegate(MenuCallbackArgs args)
			{
				this.LeaveEnlistingParty("hireling_menu", false);
			}, true, -1, false, null);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00087DF0 File Offset: 0x00085FF0
		private void StartDialog()
		{
			ConversationCharacterData conversationCharacterData = new ConversationCharacterData(this._hirelingEnlistingLord.CharacterObject, this._hirelingEnlistingLord.PartyBelongedTo.Party, false, false, false, false, false, false);
			ConversationCharacterData conversationCharacterData2 = new ConversationCharacterData(Hero.MainHero.CharacterObject, Hero.MainHero.PartyBelongedTo.Party, false, false, false, false, false, false);
			Campaign.Current.CurrentConversationContext = ConversationContext.Default;
			Campaign.Current.ConversationManager.OpenMapConversation(conversationCharacterData2, conversationCharacterData);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00087E6C File Offset: 0x0008606C
		private void SetActivities()
		{
			CareerObject career = Hero.MainHero.GetCareer();
			for (int i = 0; i < 5; i++)
			{
				TextObject textObject;
				bool flag = GameTexts.TryGetText("tor_hirelingactivity" + i.ToString(), out textObject, career.StringId);
				if (flag)
				{
					bool flag2 = this._currentActivityIndex == i;
					if (flag2)
					{
						textObject = new TextObject("[" + textObject.Value + "]", null);
					}
					GameTexts.SetVariable("HIRELINGACTIVITYTEXT" + i.ToString(), textObject);
				}
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00087F04 File Offset: 0x00086104
		private bool HoverActiviy(int i, MenuCallbackArgs args)
		{
			CareerObject career = Hero.MainHero.GetCareer();
			List<SkillObject> hirelingActivities = this._activities.GetHirelingActivities(career);
			args.Tooltip = hirelingActivities[i].Name;
			return true;
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00087F44 File Offset: 0x00086144
		private void ToggleActivity(int i, MenuCallbackArgs args)
		{
			CareerObject career = Hero.MainHero.GetCareer();
			this._currentActivityIndex = i;
			this.SetActivities();
			List<SkillObject> hirelingActivities = this._activities.GetHirelingActivities(career);
			args.Tooltip = hirelingActivities[i].Name;
			this._currentTrainedSkill = hirelingActivities[i];
			args.MenuContext.Refresh();
			MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
			bool flag = this.IsCurrentHirelingBattleJoinable(currentHirelingBattleParty);
			if (flag)
			{
				GameMenu.ActivateGameMenu("hireling_battle_menu");
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00087FC2 File Offset: 0x000861C2
		private void Initialize(CampaignGameStarter campaignGameStarter)
		{
			this._activities = new ServeAsAHirelingActivities();
			this.InitializeDialogs(campaignGameStarter);
			this.SetupHirelingMenu(campaignGameStarter);
			this.SetupBattleMenu(campaignGameStarter);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00087FE8 File Offset: 0x000861E8
		private void SetupBattleMenu(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("hireling_battle_menu", "{BATTLE_INFO}", new OnInitDelegate(this.hireling_battle_menu_on_init), GameMenu.MenuOverlayType.Encounter, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("hireling_battle_menu", "hireling_join_battle", TORTextHelper.GetText("tor_hireling_join_battle_text", "Join battle", false), new GameMenuOption.OnConditionDelegate(this.hireling_battle_menu_join_battle_on_condition), delegate
			{
				while (Campaign.Current.CurrentMenuContext != null)
				{
					GameMenu.ExitToLast();
				}
				MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
				bool flag = currentHirelingBattleParty != null;
				if (flag)
				{
					MapEvent mapEvent = currentHirelingBattleParty.MapEvent;
					bool flag2 = currentHirelingBattleParty == null;
					if (flag2)
					{
						TORCommon.Log("hireling_join_battle consequence : eventAlliedLeaderParty is null", LogLevel.Error);
					}
					PartyBase leaderParty = currentHirelingBattleParty.MapEventSide.OtherSide.LeaderParty;
					bool flag3 = leaderParty == null;
					if (flag3)
					{
						TORCommon.Log("hireling_join_battle consequence : enemyLeaderBase is null", LogLevel.Error);
					}
					MobileParty mainParty = MobileParty.MainParty;
					bool isSiegeAssault = mapEvent.IsSiegeAssault;
					if (isSiegeAssault)
					{
						mainParty.MapEventSide = currentHirelingBattleParty.MapEventSide;
						mainParty.BesiegerCamp = currentHirelingBattleParty.BesiegerCamp;
						mainParty.CurrentSettlement = currentHirelingBattleParty.CurrentSettlement;
						Game game = Game.Current;
						game.AfterTick = (Action<float>)Delegate.Remove(game.AfterTick, new Action<float>(this.InitializeSiegeBattle));
						this._siegeBattleMissionStarted = true;
						this._startBattle = true;
					}
					else
					{
						mainParty.MapEventSide = null;
						mainParty.BesiegerCamp = null;
						mainParty.CurrentSettlement = null;
						this._startBattle = true;
						EncounterManager.StartPartyEncounter(PartyBase.MainParty, leaderParty);
					}
					this._hirelingLordIsFightingWithoutPlayer = false;
				}
			}, false, 4, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_battle_menu", "hireling_avoid_combat", TORTextHelper.GetText("tor_hireling_avoid_combat_text", "Avoid Combat", false), new GameMenuOption.OnConditionDelegate(this.hireling_battle_menu_avoid_combat_on_condition), delegate(MenuCallbackArgs args)
			{
				this._hirelingLordIsFightingWithoutPlayer = true;
				this._startBattle = false;
				this._joinedHirelingCleanupBattle = null;
				this._deadJoinedEncounterCleanupTicks = 0;
				MobileParty mainParty2 = MobileParty.MainParty;
				mainParty2.MapEventSide = null;
				mainParty2.BesiegerCamp = null;
				mainParty2.CurrentSettlement = null;
				args.MenuContext.GameMenu.StartWait();
			}, false, 4, false, null);
			campaignGameStarter.AddGameMenuOption("hireling_battle_menu", "hireling_flee", TORTextHelper.GetText("tor_hireling_flee_text", "Flee", false), new GameMenuOption.OnConditionDelegate(this.hireling_battle_menu_desert_on_condition), delegate
			{
				this.LeaveEnlistingParty("hireling_battle_menu", true);
			}, false, 4, false, null);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x000880D0 File Offset: 0x000862D0
		private void PauseModeToggle(MenuCallbackArgs args)
		{
			this._pauseModeToggle = !this._pauseModeToggle;
			string text = TORTextHelper.GetText("tor_toggle_off_text", "Off", false);
			bool pauseModeToggle = this._pauseModeToggle;
			if (pauseModeToggle)
			{
				text = TORTextHelper.GetText("tor_toggle_on_text", "On", false);
			}
			TextObject textObject = GameTexts.FindText("tor_hireling", "pausetime");
			textObject.SetTextVariable("PAUSE_ONOFF", text);
			GameTexts.SetVariable("PAUSE_ONOFF_TEXT", textObject);
			args.Text = textObject;
			args.MenuContext.Refresh();
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00088158 File Offset: 0x00086358
		public void LeaveLordPartyAction()
		{
			this._startBattle = false;
			this._siegeBattleMissionStarted = false;
			this._inPostBattleTransition = false;
			this._hirelingLordIsFightingWithoutPlayer = false;
			this._hirelingWaitMenuShown = false;
			this._joinedHirelingCleanupBattle = null;
			this._deadJoinedEncounterCleanupTicks = 0;
			Game game = Game.Current;
			game.AfterTick = (Action<float>)Delegate.Remove(game.AfterTick, new Action<float>(this.InitializeSiegeBattle));
			this._hirelingEnlisted = false;
			this._hirelingEnlistingLord = null;
			Hero.MainHero.RemoveAttribute("enlisted");
			this._hirelingWaitMenuShown = false;
			ServeAsAHirelingCampaignBehavior.ClearCurrentHirelingLoot();
			PlayerEncounter.Finish(true);
			bool flag = Settlement.CurrentSettlement != null;
			if (flag)
			{
				bool flag2 = PlayerEncounter.EncounterSettlement != null;
				if (flag2)
				{
					PlayerEncounter.LeaveSettlement();
				}
				bool flag3 = MobileParty.MainParty.CurrentSettlement != null;
				if (flag3)
				{
					LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
				}
			}
			this.UndoDiplomacy();
			this.ShowPlayerParty();
			this._durationInDays = 0f;
			this._manuallyFoughtBattles = 0;
			this._currentTrainedSkill = null;
			this._currentActivityIndex = 0;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0008825C File Offset: 0x0008645C
		private void InitializeSiegeBattle(float tick)
		{
			bool flag = !this._hirelingEnlisted;
			if (!flag)
			{
				bool flag2 = !this._siegeBattleMissionStarted;
				if (!flag2)
				{
					bool flag3 = MobileParty.MainParty == null;
					if (!flag3)
					{
						MapEvent mapEvent = MobileParty.MainParty.MapEvent;
						bool flag4 = mapEvent == null || mapEvent.StringId == null;
						if (!flag4)
						{
							StartBattleAction.Apply(PartyBase.MainParty, mapEvent.DefenderSide.LeaderParty);
							this._siegeBattleMissionStarted = false;
							Game game = Game.Current;
							game.AfterTick = (Action<float>)Delegate.Remove(game.AfterTick, new Action<float>(this.InitializeSiegeBattle));
						}
					}
				}
			}
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00088300 File Offset: 0x00086500
		private bool hireling_battle_menu_join_battle_on_condition(MenuCallbackArgs args)
		{
			return !Hero.MainHero.IsWounded && this.IsCurrentHirelingBattleJoinable(this.GetCurrentHirelingBattleParty());
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00088330 File Offset: 0x00086530
		private bool hireling_battle_menu_desert_on_condition(MenuCallbackArgs args)
		{
			return this._hirelingEnlistingLord.CurrentSettlement == null;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00088350 File Offset: 0x00086550
		private bool hireling_battle_menu_avoid_combat_on_condition(MenuCallbackArgs args)
		{
			bool flag = this._hirelingEnlistingLord == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
				bool flag3 = ((currentHirelingBattleParty != null) ? currentHirelingBattleParty.MapEvent : null) == null || !this.IsCurrentHirelingBattleJoinable(currentHirelingBattleParty);
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool isWounded = Hero.MainHero.IsWounded;
					if (isWounded)
					{
						flag2 = true;
					}
					else
					{
						float enlistingLordEventStrengthRatio = this.GetEnlistingLordEventStrengthRatio(currentHirelingBattleParty);
						bool flag4 = enlistingLordEventStrengthRatio > 3f;
						flag2 = flag4;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x000883CC File Offset: 0x000865CC
		private bool wait_on_condition(MenuCallbackArgs args)
		{
			return true;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000883E0 File Offset: 0x000865E0
		private void wait_on_tick(MenuCallbackArgs args, CampaignTime time)
		{
			bool flag;
			if (this._hirelingEnlisted)
			{
				Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
				flag = ((hirelingEnlistingLord != null) ? hirelingEnlistingLord.PartyBelongedTo : null) == null;
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (flag2)
			{
				while (Campaign.Current.CurrentMenuContext != null)
				{
					GameMenu.ExitToLast();
				}
			}
			else
			{
				MenuContext menuContext = args.MenuContext;
				bool flag3 = ((menuContext != null) ? menuContext.GameMenu : null) == null;
				if (!flag3)
				{
					TextObject text = args.MenuContext.GameMenu.GetText();
					TextObject textObject = GameTexts.FindText("tor_hireling", "maintext");
					textObject.SetTextVariable("ENLISTING_LORD", this._hirelingEnlistingLord.Name);
					string text2 = string.Format("{0:0.0}", this._durationInDays);
					textObject.SetTextVariable("ENLISTING_DURATION", text2);
					textObject.SetTextVariable("HIRELING_BATTLE_COUNT", this._manuallyFoughtBattles);
					string text3 = "";
					bool flag4 = this._hirelingEnlistingLord.PartyBelongedTo.Army != null;
					if (flag4)
					{
						text3 += "{newLine}";
						TextObject textObject2 = TORTextHelper.GetTextObject("tor_hireling_serving_in_army_text", "Serving in {ARMY_NAME}", false);
						textObject2.SetTextVariable("ARMY_NAME", this._hirelingEnlistingLord.PartyBelongedTo.Army.Name);
						text3 += textObject2.ToString();
					}
					MobileParty partyBelongedTo = this._hirelingEnlistingLord.PartyBelongedTo;
					BesiegerCamp besiegerCamp = partyBelongedTo.BesiegerCamp;
					SiegeEvent siegeEvent;
					if ((siegeEvent = ((besiegerCamp != null) ? besiegerCamp.SiegeEvent : null)) == null)
					{
						Army army = partyBelongedTo.Army;
						if (army == null)
						{
							siegeEvent = null;
						}
						else
						{
							Hero armyOwner = army.ArmyOwner;
							if (armyOwner == null)
							{
								siegeEvent = null;
							}
							else
							{
								MobileParty partyBelongedTo2 = armyOwner.PartyBelongedTo;
								if (partyBelongedTo2 == null)
								{
									siegeEvent = null;
								}
								else
								{
									BesiegerCamp besiegerCamp2 = partyBelongedTo2.BesiegerCamp;
									siegeEvent = ((besiegerCamp2 != null) ? besiegerCamp2.SiegeEvent : null);
								}
							}
						}
					}
					SiegeEvent siegeEvent2 = siegeEvent;
					bool flag5 = siegeEvent2 != null;
					if (flag5)
					{
						text3 += "{newLine}";
						TextObject textObject3 = TORTextHelper.GetTextObject("tor_hireling_besieging_text", "Besieging {SETTLEMENT_NAME}", false);
						textObject3.SetTextVariable("SETTLEMENT_NAME", siegeEvent2.BesiegedSettlement.Name);
						text3 += textObject3.ToString();
						BesiegerCamp besiegerCamp3 = siegeEvent2.BesiegerCamp;
						SiegeEvent.SiegeEnginesContainer siegeEnginesContainer = ((besiegerCamp3 != null) ? besiegerCamp3.SiegeEngines : null);
						bool flag6 = siegeEnginesContainer != null;
						if (flag6)
						{
							SiegeEvent.SiegeEngineConstructionProgress siegePreparations = siegeEnginesContainer.SiegePreparations;
							bool flag7 = siegePreparations != null && !siegePreparations.IsConstructed;
							if (flag7)
							{
								text3 += "{newLine}";
								int num = (int)(siegePreparations.Progress * 100f);
								TextObject textObject4 = TORTextHelper.GetTextObject("tor_hireling_siege_preparations_text", "Siege preparations: {PROGRESS}%", false);
								textObject4.SetTextVariable("PROGRESS", num);
								text3 += textObject4.ToString();
							}
							else
							{
								int num2 = siegeEnginesContainer.DeployedSiegeEngines.Count((SiegeEvent.SiegeEngineConstructionProgress e) => e.IsConstructed);
								bool flag8 = num2 > 0;
								if (flag8)
								{
									text3 += "{newLine}";
									TextObject textObject5 = TORTextHelper.GetTextObject("tor_hireling_siege_engines_text", "Siege engines ready: {COUNT}", false);
									textObject5.SetTextVariable("COUNT", num2);
									text3 += textObject5.ToString();
								}
							}
						}
					}
					MapEvent mapEvent = partyBelongedTo.MapEvent;
					bool flag9 = mapEvent != null && (mapEvent.IsRaid || mapEvent.IsForcingSupplies || mapEvent.IsForcingVolunteers);
					if (flag9)
					{
						text3 += "{newLine}";
						Settlement mapEventSettlement = mapEvent.MapEventSettlement;
						bool flag10 = mapEventSettlement != null;
						if (flag10)
						{
							TextObject textObject6 = TORTextHelper.GetTextObject("tor_hireling_raiding_text", "Raiding {VILLAGE_NAME}", false);
							textObject6.SetTextVariable("VILLAGE_NAME", mapEventSettlement.Name);
							text3 += textObject6.ToString();
						}
					}
					textObject.SetTextVariable("ENLISTING_ARMY", text3);
					TextObject textObject7 = textObject;
					text.SetTextVariable("ENLISTING_TEXT", textObject7);
					args.MenuContext.SetBackgroundMeshName(this._hirelingEnlistingLord.MapFaction.Culture.EncounterBackgroundMesh);
				}
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000887D0 File Offset: 0x000869D0
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_enlisted", ref this._hirelingEnlisted);
			dataStore.SyncData<Hero>("_enlistingLord", ref this._hirelingEnlistingLord);
			dataStore.SyncData<float>("_entryServiceTimeStamp", ref this._entryServiceTimeStamp);
			dataStore.SyncData<int>("_manuallyFoughtBattles", ref this._manuallyFoughtBattles);
			dataStore.SyncData<float>("_durationInDays", ref this._durationInDays);
			dataStore.SyncData<int>("_currentActivityIndex", ref this._currentActivityIndex);
			dataStore.SyncData<bool>("_inPostBattleTransition", ref this._inPostBattleTransition);
			dataStore.SyncData<MapEvent>("_joinedHirelingCleanupBattle", ref this._joinedHirelingCleanupBattle);
			dataStore.SyncData<int>("_deadJoinedEncounterCleanupTicks", ref this._deadJoinedEncounterCleanupTicks);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00088880 File Offset: 0x00086A80
		private void party_wait_talk_to_other_members_on_init(MenuCallbackArgs args)
		{
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00088884 File Offset: 0x00086A84
		private void hireling_battle_menu_on_init(MenuCallbackArgs args)
		{
			MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
			bool flag = ((currentHirelingBattleParty != null) ? currentHirelingBattleParty.MapEvent : null) == null;
			if (flag)
			{
				MBTextManager.SetTextVariable("BATTLE_INFO", TORTextHelper.GetTextObject("tor_hireling_battle_fallback", "Your Lord engages in a battle.", false), false);
			}
			else
			{
				MapEvent mapEvent = currentHirelingBattleParty.MapEvent;
				MapEventSide mapEventSide = currentHirelingBattleParty.MapEventSide;
				MapEventSide mapEventSide2 = ((mapEventSide != null) ? mapEventSide.OtherSide : null);
				TextObject textObject = TORTextHelper.GetTextObject("tor_hireling_battle_type_battle", "Battle", false);
				bool isSiegeAssault = mapEvent.IsSiegeAssault;
				if (isSiegeAssault)
				{
					textObject = ((mapEventSide != null && mapEventSide.MissionSide == BattleSideEnum.Defender) ? TORTextHelper.GetTextObject("tor_hireling_battle_type_siege_defense", "Siege Defense", false) : TORTextHelper.GetTextObject("tor_hireling_battle_type_siege_assault", "Siege Assault", false));
				}
				string text;
				if (mapEventSide2 == null)
				{
					text = null;
				}
				else
				{
					PartyBase leaderParty = mapEventSide2.LeaderParty;
					if (leaderParty == null)
					{
						text = null;
					}
					else
					{
						Hero leaderHero = leaderParty.LeaderHero;
						if (leaderHero == null)
						{
							text = null;
						}
						else
						{
							TextObject name = leaderHero.Name;
							text = ((name != null) ? name.ToString() : null);
						}
					}
				}
				string text2;
				if ((text2 = text) == null)
				{
					string text3;
					if (mapEventSide2 == null)
					{
						text3 = null;
					}
					else
					{
						PartyBase leaderParty2 = mapEventSide2.LeaderParty;
						if (leaderParty2 == null)
						{
							text3 = null;
						}
						else
						{
							TextObject name2 = leaderParty2.Name;
							text3 = ((name2 != null) ? name2.ToString() : null);
						}
					}
					text2 = text3 ?? "Unknown";
				}
				string text4 = text2;
				int num = ((mapEventSide != null) ? mapEventSide.RecalculateMemberCountOfSide() : 0);
				int num2 = ((mapEventSide2 != null) ? mapEventSide2.RecalculateMemberCountOfSide() : 0);
				bool flag2 = num2 == 0;
				TextObject textObject2;
				if (flag2)
				{
					textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_certain_victory", "Certain Victory", false);
				}
				else
				{
					float num3 = (float)num / (float)num2;
					bool flag3 = num3 >= 2f;
					if (flag3)
					{
						textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_overwhelming_advantage", "Overwhelming Advantage", false);
					}
					else
					{
						bool flag4 = num3 >= 1.5f;
						if (flag4)
						{
							textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_strong_advantage", "Strong Advantage", false);
						}
						else
						{
							bool flag5 = num3 >= 1.1f;
							if (flag5)
							{
								textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_slight_advantage", "Slight Advantage", false);
							}
							else
							{
								bool flag6 = num3 >= 0.9f;
								if (flag6)
								{
									textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_even", "Even Odds", false);
								}
								else
								{
									bool flag7 = num3 >= 0.66f;
									if (flag7)
									{
										textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_slight_disadvantage", "Slight Disadvantage", false);
									}
									else
									{
										bool flag8 = num3 >= 0.5f;
										if (flag8)
										{
											textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_strong_disadvantage", "Strong Disadvantage", false);
										}
										else
										{
											textObject2 = TORTextHelper.GetTextObject("tor_hireling_odds_overwhelming_disadvantage", "Overwhelming Disadvantage", false);
										}
									}
								}
							}
						}
					}
				}
				TextObject textObject3 = TORTextHelper.GetTextObject("tor_hireling_battle_enemy", "Enemy: {ENEMY_LEADER}", false);
				textObject3.SetTextVariable("ENEMY_LEADER", text4);
				TextObject textObject4 = TORTextHelper.GetTextObject("tor_hireling_battle_odds", "Odds: {ODDS}", false);
				textObject4.SetTextVariable("ODDS", textObject2);
				string text5 = string.Format("{0}\n{1}\n{2}", textObject, textObject3, textObject4);
				MBTextManager.SetTextVariable("BATTLE_INFO", text5, false);
			}
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00088B54 File Offset: 0x00086D54
		private void ControlPlayerLoot(MapEvent mapEvent)
		{
			bool flag = !this.IsEnlisted();
			if (!flag)
			{
				bool flag2 = mapEvent.PlayerSide == mapEvent.WinningSide && !this._hirelingLordIsFightingWithoutPlayer;
				if (flag2)
				{
					this._manuallyFoughtBattles++;
				}
				PlayerEncounter playerEncounter = PlayerEncounter.Current;
				if (playerEncounter != null)
				{
					ItemRoster rosterToReceiveLootItems = playerEncounter.RosterToReceiveLootItems;
					if (rosterToReceiveLootItems != null)
					{
						rosterToReceiveLootItems.Clear();
					}
				}
				PendingLootedTroopManager.ResetAllPendingState();
				this._hirelingWaitMenuShown = false;
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00088BCC File Offset: 0x00086DCC
		internal static void ClearCurrentHirelingLoot()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			bool flag = playerEncounter != null;
			if (flag)
			{
				playerEncounter.RosterToReceiveLootItems.Clear();
				playerEncounter.RosterToReceiveLootMembers.Clear();
				playerEncounter.RosterToReceiveLootPrisoners.Clear();
			}
			PendingLootedTroopManager.ResetAllPendingState();
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00088C14 File Offset: 0x00086E14
		private void OnPartyLeavesSettlement(MobileParty mobileParty, Settlement settlement)
		{
			bool flag = !this._hirelingEnlisted || this._hirelingEnlistingLord == null;
			if (!flag)
			{
				bool flag2 = this._hirelingEnlistingLord.PartyBelongedTo == mobileParty;
				bool flag3 = MobileParty.MainParty == mobileParty && mobileParty.CurrentSettlement == null;
				bool flag4 = !flag2 && !flag3;
				if (!flag4)
				{
					while (Campaign.Current.CurrentMenuContext != null)
					{
						GameMenu.ExitToLast();
					}
					bool flag5 = flag2;
					if (flag5)
					{
						bool flag6 = MobileParty.MainParty.CurrentSettlement != null;
						if (flag6)
						{
							LeaveSettlementAction.ApplyForParty(MobileParty.MainParty);
						}
						PartyBase.MainParty.SetVisualAsDirty();
						this._hirelingWaitMenuShown = false;
						GameMenu.ActivateGameMenu("hireling_menu");
					}
					else
					{
						bool flag7 = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null && PlayerEncounter.Current.EncounterState == PlayerEncounterState.End;
						if (flag7)
						{
							PlayerEncounter.Finish(false);
						}
						bool flag8 = PlayerEncounter.LocationEncounter != null;
						if (flag8)
						{
							PlayerEncounter.LocationEncounter = null;
						}
						PartyBase.MainParty.SetVisualAsDirty();
						this._hirelingWaitMenuShown = false;
						GameMenu.ActivateGameMenu("hireling_menu");
					}
				}
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00088D34 File Offset: 0x00086F34
		private void EnlistingLordPartyEntersSettlement(MobileParty mobileParty, Settlement settlement, Hero partyHero)
		{
			bool flag = !this._hirelingEnlisted || this._hirelingEnlistingLord == null;
			if (!flag)
			{
				bool flag2 = this._hirelingEnlistingLord.PartyBelongedTo != mobileParty;
				if (!flag2)
				{
					bool flag3 = !settlement.IsTown;
					if (flag3)
					{
						this._hirelingWaitMenuShown = false;
						GameMenu.ActivateGameMenu("hireling_menu");
						this._hirelingWaitMenuShown = true;
					}
					else
					{
						bool flag4 = MobileParty.MainParty.CurrentSettlement == settlement && PlayerEncounter.EncounterSettlement == settlement;
						if (!flag4)
						{
							bool flag5 = this._hirelingEnlistingLord != null && this._hirelingEnlistingLord.PartyBelongedTo == mobileParty;
							if (flag5)
							{
								bool flag6 = !this.IsHirelingSettlementEncounterSafe(settlement);
								if (flag6)
								{
									GameMenu.SwitchToMenu("hireling_menu");
									bool pauseModeToggle = this._pauseModeToggle;
									if (pauseModeToggle)
									{
										Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
									}
								}
								else
								{
									this.EnsureHirelingSettlementEncounter(settlement);
									this._inPostBattleTransition = false;
									GameMenu.SwitchToMenu("hireling_menu");
									bool pauseModeToggle2 = this._pauseModeToggle;
									if (pauseModeToggle2)
									{
										Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00088E54 File Offset: 0x00087054
		private void MapEventEnded(MapEvent mapEvent)
		{
			bool flag = this._hirelingEnlistingLord == null || !this.IsEnlisted();
			if (!flag)
			{
				bool flag2 = this.GetEnlistingLordIsInMapEvent(mapEvent) || mapEvent.IsPlayerMapEvent;
				if (flag2)
				{
					bool flag3 = this._hirelingEnlistingLord.PartyBelongedTo == null;
					if (!flag3)
					{
						this._inPostBattleTransition = true;
						PlayerEncounter playerEncounter = PlayerEncounter.Current;
						if (playerEncounter != null)
						{
							ItemRoster rosterToReceiveLootItems = playerEncounter.RosterToReceiveLootItems;
							if (rosterToReceiveLootItems != null)
							{
								rosterToReceiveLootItems.Clear();
							}
						}
						PendingLootedTroopManager.ResetAllPendingState();
						this._hirelingLordIsFightingWithoutPlayer = false;
						bool flag4 = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null && PlayerEncounter.Battle == mapEvent;
						bool flag5 = flag4 && !PlayerEncounter.Current.IsJoinedBattle;
						if (flag5)
						{
							PlayerEncounter.Finish(false);
							this._hirelingWaitMenuShown = false;
						}
						else
						{
							bool isPlayerMapEvent = mapEvent.IsPlayerMapEvent;
							if (isPlayerMapEvent)
							{
								this._hirelingWaitMenuShown = false;
							}
							else
							{
								GameMenu.ActivateGameMenu("hireling_menu");
								this._hirelingWaitMenuShown = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00088F50 File Offset: 0x00087150
		private bool TryCleanupDeadJoinedHirelingEncounter()
		{
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			MapEvent battle = PlayerEncounter.Battle;
			MenuContext currentMenuContext = Campaign.Current.CurrentMenuContext;
			string text;
			if (currentMenuContext == null)
			{
				text = null;
			}
			else
			{
				GameMenu gameMenu = currentMenuContext.GameMenu;
				text = ((gameMenu != null) ? gameMenu.StringId : null);
			}
			string text2 = text;
			Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
			MobileParty mobileParty = ((hirelingEnlistingLord != null) ? hirelingEnlistingLord.PartyBelongedTo : null);
			bool flag = !this._startBattle && playerEncounter != null && PlayerEncounter.EncounterSettlement == null && (this._joinedHirelingCleanupBattle != null || this._inPostBattleTransition);
			bool flag2 = !flag;
			bool flag4;
			if (flag2)
			{
				bool flag3 = playerEncounter == null;
				if (flag3)
				{
					this._joinedHirelingCleanupBattle = null;
				}
				this._deadJoinedEncounterCleanupTicks = 0;
				flag4 = false;
			}
			else
			{
				bool flag5 = battle != null && this._joinedHirelingCleanupBattle != null && battle == this._joinedHirelingCleanupBattle && playerEncounter.EncounterState != PlayerEncounterState.End && !battle.HasWinner;
				bool flag6 = flag5;
				if (flag6)
				{
					this._deadJoinedEncounterCleanupTicks = 0;
					flag4 = false;
				}
				else
				{
					bool flag7;
					if (((mobileParty != null) ? mobileParty.MapEvent : null) != null)
					{
						MapEvent mapEvent = mobileParty.MapEvent;
						MapEventSide mapEventSide = mobileParty.MapEventSide;
						flag7 = !ServeAsAHirelingCampaignBehavior.IsJoinableHirelingMapEvent(mapEvent, (mapEventSide != null) ? new BattleSideEnum?(mapEventSide.MissionSide) : null);
					}
					else
					{
						flag7 = false;
					}
					bool flag8 = flag7;
					bool flag9 = this.HasDeadNativeFieldEncounter() || flag8;
					bool flag10 = !flag9;
					if (flag10)
					{
						this._deadJoinedEncounterCleanupTicks = 0;
						flag4 = false;
					}
					else
					{
						bool flag11 = text2 != "hireling_menu" && text2 != "encounter";
						if (flag11)
						{
							this._deadJoinedEncounterCleanupTicks = 0;
							flag4 = false;
						}
						else
						{
							this._deadJoinedEncounterCleanupTicks++;
							bool flag12 = this._deadJoinedEncounterCleanupTicks < 120;
							if (flag12)
							{
								flag4 = false;
							}
							else
							{
								TORCommon.Log("hireling dead native encounter cleanup. report this to developers", LogLevel.Warn);
								InformationManager.DisplayMessage(new InformationMessage("hireling dead native encounter cleanup. report this to developers"));
								PlayerEncounter.Finish(false);
								this._hirelingWaitMenuShown = false;
								this._joinedHirelingCleanupBattle = null;
								this._deadJoinedEncounterCleanupTicks = 0;
								flag4 = true;
							}
						}
					}
				}
			}
			return flag4;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00089138 File Offset: 0x00087338
		private void OnTick(float dt)
		{
			bool flag;
			if (this._hirelingEnlisted)
			{
				Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
				flag = ((hirelingEnlistingLord != null) ? hirelingEnlistingLord.PartyBelongedTo : null) != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				MobileParty mainParty = MobileParty.MainParty;
				bool flag3 = PlayerEncounter.Current == null && !this.HasPendingNativeHirelingEncounterCleanup() && !this.HasJoinableHirelingBattle() && (mainParty.MapEventSide != null || mainParty.BesiegerCamp != null);
				bool flag4 = (this._inPostBattleTransition || flag3) && !this.HasPendingNativeHirelingEncounterCleanup() && !this.HasJoinableHirelingBattle() && PlayerEncounter.Current == null;
				if (flag4)
				{
					mainParty.MapEventSide = null;
					mainParty.BesiegerCamp = null;
					mainParty.CurrentSettlement = null;
					this._inPostBattleTransition = false;
				}
				CampaignTimeModel campaignTimeModel = Campaign.Current.Models.CampaignTimeModel;
				this._durationInDays = campaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow - this._entryServiceTimeStamp;
				MenuContext currentMenuContext = Campaign.Current.CurrentMenuContext;
				bool flag5 = currentMenuContext == null && this.HasTrackedDeadHirelingResultEncounter();
				if (flag5)
				{
					ServeAsAHirelingCampaignBehavior.CleanupTrackedDeadHirelingResultEncounter();
					GameMenu.ActivateGameMenu("hireling_menu");
					this._hirelingWaitMenuShown = true;
					this.SetActivities();
					MenuContext currentMenuContext2 = Campaign.Current.CurrentMenuContext;
					if (currentMenuContext2 != null)
					{
						currentMenuContext2.Refresh();
					}
				}
				else
				{
					string text;
					if (currentMenuContext == null)
					{
						text = null;
					}
					else
					{
						GameMenu gameMenu = currentMenuContext.GameMenu;
						text = ((gameMenu != null) ? gameMenu.StringId : null);
					}
					bool flag6 = text == "hireling_menu";
					if (flag6)
					{
						GameMenu gameMenu2 = Campaign.Current.GameMenuManager.GetGameMenu("hireling_menu");
						gameMenu2.RunOnTick(currentMenuContext, dt);
					}
					bool flag7 = this.TryCleanupDeadJoinedHirelingEncounter();
					if (!flag7)
					{
						bool flag8 = this.HasAnyNativeFieldEncounter() || this.HasPendingNativeHirelingEncounterCleanup();
						bool flag9 = !this._hirelingWaitMenuShown && !flag8;
						if (flag9)
						{
							GameMenu.ActivateGameMenu("hireling_menu");
							this._hirelingWaitMenuShown = true;
							this.SetActivities();
							Campaign.Current.CurrentMenuContext.Refresh();
						}
						this.HidePlayerParty();
						PartyBase.MainParty.MobileParty.Position = this._hirelingEnlistingLord.PartyBelongedTo.Position;
						MobileParty currentHirelingBattleParty = this.GetCurrentHirelingBattleParty();
						bool flag10 = !this.HasAnyNativeFieldEncounter() && ((currentHirelingBattleParty != null) ? currentHirelingBattleParty.MapEvent : null) != null;
						if (flag10)
						{
							MapEvent mapEvent = currentHirelingBattleParty.MapEvent;
							bool flag11 = this.IsCurrentHirelingBattleJoinable(currentHirelingBattleParty);
							bool flag12 = !flag11;
							if (flag12)
							{
								string text2;
								if (currentMenuContext == null)
								{
									text2 = null;
								}
								else
								{
									GameMenu gameMenu3 = currentMenuContext.GameMenu;
									text2 = ((gameMenu3 != null) ? gameMenu3.StringId : null);
								}
								bool flag13 = text2 == "hireling_battle_menu";
								if (flag13)
								{
									GameMenu.ActivateGameMenu("hireling_menu");
									this._hirelingWaitMenuShown = true;
								}
							}
							else
							{
								bool flag14 = mapEvent.IsRaid || mapEvent.IsForcingSupplies || mapEvent.IsForcingVolunteers;
								if (flag14)
								{
									bool flag15 = mapEvent.AttackerSide.Parties.Any((MapEventParty x) => x.Party == this._hirelingEnlistingLord.PartyBelongedTo.Party);
									bool flag16 = flag15 && !this.HasExternalRaidInterrupter(mapEvent);
									if (flag16)
									{
										return;
									}
								}
								bool flag17 = !this._hirelingLordIsFightingWithoutPlayer;
								if (flag17)
								{
									GameMenu.ActivateGameMenu("hireling_battle_menu");
								}
							}
						}
					}
				}
			}
			else
			{
				bool flag18;
				if (this._hirelingEnlisted)
				{
					Hero hirelingEnlistingLord2 = this._hirelingEnlistingLord;
					flag18 = ((hirelingEnlistingLord2 != null) ? hirelingEnlistingLord2.PartyBelongedTo : null) == null;
				}
				else
				{
					flag18 = false;
				}
				bool flag19 = flag18;
				if (flag19)
				{
					this.LeaveLordPartyAction();
				}
			}
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0008948C File Offset: 0x0008768C
		private void UndoDiplomacy()
		{
			ChangeKingdomAction.ApplyByLeaveKingdomAsMercenary(Hero.MainHero.Clan, false);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x000894A0 File Offset: 0x000876A0
		private void EnlistPlayer()
		{
			this._hirelingEnlistingLord = CharacterObject.OneToOneConversationCharacter.HeroObject;
			this.HidePlayerParty();
			this.DisbandParty();
			MobileParty.MainParty.IgnoreForHours(8f);
			Hero.MainHero.AddAttribute("enlisted");
			ChangeKingdomAction.ApplyByJoinFactionAsMercenary(Hero.MainHero.Clan, this._hirelingEnlistingLord.Clan.Kingdom, default(CampaignTime), 25, false);
			MBTextManager.SetTextVariable("ENLISTINGLORDNAME", this._hirelingEnlistingLord.EncyclopediaLinkWithName, false);
			while (Campaign.Current.CurrentMenuContext != null)
			{
				GameMenu.ExitToLast();
			}
			bool flag = PlayerEncounter.Current != null && PlayerEncounter.EncounterSettlement == null;
			if (flag)
			{
				PlayerEncounter.Finish(false);
			}
			PendingLootedTroopManager.ResetAllPendingState();
			this._hirelingEnlisted = true;
			bool flag2 = Clan.PlayerClan.Influence != 0f;
			if (flag2)
			{
				ChangeClanInfluenceAction.Apply(Clan.PlayerClan, -Clan.PlayerClan.Influence);
			}
			this._currentTrainedSkill = null;
			this._currentActivityIndex = 0;
			this.SetActivities();
			CampaignTimeModel campaignTimeModel = Campaign.Current.Models.CampaignTimeModel;
			this._entryServiceTimeStamp = campaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow;
			GameMenu.ActivateGameMenu("hireling_menu");
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x000895E8 File Offset: 0x000877E8
		private void ShowPlayerParty()
		{
			PartyBase.MainParty.MobileParty.IsVisible = true;
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000895FC File Offset: 0x000877FC
		private void HidePlayerParty()
		{
			PartyBase.MainParty.MobileParty.IsVisible = false;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00089610 File Offset: 0x00087810
		private void DisbandParty()
		{
			bool flag = MobileParty.MainParty.MemberRoster.TotalManCount <= 1;
			if (!flag)
			{
				List<TroopRosterElement> list = new List<TroopRosterElement>();
				foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
				{
					bool flag2 = troopRosterElement.Character != Hero.MainHero.CharacterObject && troopRosterElement.Character.HeroObject == null;
					if (flag2)
					{
						list.Add(troopRosterElement);
					}
				}
				bool flag3 = list.Count == 0;
				if (!flag3)
				{
					foreach (TroopRosterElement troopRosterElement2 in list)
					{
						MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement2.Character, -1 * troopRosterElement2.Number, false, 0, 0, true, -1);
						this.EnlistingLord.PartyBelongedTo.MemberRoster.AddToCounts(troopRosterElement2.Character, troopRosterElement2.Number, false, 0, 0, true, -1);
					}
				}
			}
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0008975C File Offset: 0x0008795C
		private bool GetEnlistingLordIsInMapEvent(MapEvent mapEvent)
		{
			bool flag = mapEvent == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Hero hirelingEnlistingLord = this._hirelingEnlistingLord;
				PartyBase partyBase;
				if (hirelingEnlistingLord == null)
				{
					partyBase = null;
				}
				else
				{
					MobileParty partyBelongedTo = hirelingEnlistingLord.PartyBelongedTo;
					partyBase = ((partyBelongedTo != null) ? partyBelongedTo.Party : null);
				}
				PartyBase partyBase2 = partyBase;
				bool flag3 = partyBase2 == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					foreach (PartyBase partyBase3 in mapEvent.InvolvedParties)
					{
						bool flag4 = partyBase3 == partyBase2;
						if (flag4)
						{
							return true;
						}
					}
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x04000917 RID: 2327
		private ServeAsAHirelingActivities _activities;

		// Token: 0x04000918 RID: 2328
		private const float MinimumServeDays = 25f;

		// Token: 0x04000919 RID: 2329
		private const float RatioPartyAgainstEnemyStrength = 3f;

		// Token: 0x0400091A RID: 2330
		private float _durationInDays;

		// Token: 0x0400091B RID: 2331
		private bool _hirelingEnlisted;

		// Token: 0x0400091C RID: 2332
		private Hero _hirelingEnlistingLord;

		// Token: 0x0400091D RID: 2333
		private bool _hirelingLordIsFightingWithoutPlayer;

		// Token: 0x0400091E RID: 2334
		private readonly bool _debugSkipBattles = false;

		// Token: 0x0400091F RID: 2335
		private bool _pauseModeToggle;

		// Token: 0x04000920 RID: 2336
		private int _manuallyFoughtBattles;

		// Token: 0x04000921 RID: 2337
		private bool _startBattle;

		// Token: 0x04000922 RID: 2338
		private bool _siegeBattleMissionStarted;

		// Token: 0x04000923 RID: 2339
		private bool _inPostBattleTransition;

		// Token: 0x04000924 RID: 2340
		private bool _hirelingWaitMenuShown;

		// Token: 0x04000925 RID: 2341
		private int _deadJoinedEncounterCleanupTicks;

		// Token: 0x04000926 RID: 2342
		private MapEvent _joinedHirelingCleanupBattle;

		// Token: 0x04000927 RID: 2343
		private const int STRICT_JOINED_CLEANUP_DELAY_TICKS = 120;

		// Token: 0x04000928 RID: 2344
		private const int FALLBACK_JOINED_CLEANUP_DELAY_TICKS = 360;

		// Token: 0x04000929 RID: 2345
		private float _entryServiceTimeStamp;

		// Token: 0x0400092A RID: 2346
		private SkillObject _currentTrainedSkill;

		// Token: 0x0400092B RID: 2347
		private int _currentActivityIndex;

		// Token: 0x0400092C RID: 2348
		private bool _enlistInquiryDeclined;

		// Token: 0x020004B8 RID: 1208
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040014DE RID: 5342
			public static ConversationSentence.OnConditionDelegate <0>__HirelingServiceConditions;
		}
	}
}
