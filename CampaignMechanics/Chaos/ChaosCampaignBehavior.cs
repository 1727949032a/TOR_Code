using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics.Chaos
{
	// Token: 0x0200023D RID: 573
	public class ChaosCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013A7 RID: 5031 RVA: 0x000B1E1C File Offset: 0x000B001C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.EnforceWarWithChaos));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameStarted));
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x000B1E74 File Offset: 0x000B0074
		private void OnNewGameStarted(CampaignGameStarter starter)
		{
			this._lastUprisingTime = CampaignTime.Now.ToDays;
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x000B1E98 File Offset: 0x000B0098
		private void DailyTick()
		{
			bool flag = CampaignTime.Now.ToDays > this._lastUprisingTime + 126.0 && !this._hasTriggered;
			if (flag)
			{
				IEnumerable<Kingdom> enumerable = Kingdom.All.WhereQ(delegate(Kingdom x)
				{
					bool flag4;
					if (x.Culture.StringId == "empire" || x.Culture.StringId == "vlandia")
					{
						flag4 = x.Fiefs.WhereQ((Town f) => f.IsTown).AnyQ<Town>();
					}
					else
					{
						flag4 = false;
					}
					return flag4;
				});
				bool flag2 = !enumerable.AnyQ<Kingdom>();
				if (!flag2)
				{
					Kingdom kingdom = enumerable.MaxBy((Kingdom x) => x.CurrentTotalStrength);
					IEnumerable<Town> enumerable2 = kingdom.Fiefs.WhereQ((Town x) => x.IsTown && !x.IsUnderSiege && !x.OwnerClan.IsRebelClan && x.Settlement.Party.MapEvent == null);
					bool flag3 = enumerable2.Any<Town>();
					if (flag3)
					{
						Town town = enumerable2.MinBy((Town x) => x.Loyalty);
						this.StartChaosUprisingEvent(town.Settlement);
						this._hasTriggered = true;
						this._lastUprisingTime = CampaignTime.Now.ToDays;
					}
				}
			}
			else
			{
				this._hasTriggered = false;
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000B1FD4 File Offset: 0x000B01D4
		private void StartChaosUprisingEvent(Settlement settlement)
		{
			this.CreateChaosPartyAndClan(settlement);
			this.ApplyChaosConsequencesToSettlement(settlement);
			settlement.Town.FoodStocks = (float)settlement.Town.FoodStocksUpperLimit();
			settlement.Militia = 300f;
			TORCampaignEvents.Instance.OnChaosUprisingStarted(settlement);
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000B2024 File Offset: 0x000B0224
		private void ApplyChaosConsequencesToSettlement(Settlement settlement)
		{
			settlement.Town.GarrisonParty.MemberRoster.Clear();
			settlement.Militia = 0f;
			bool flag = settlement.MilitiaPartyComponent != null;
			if (flag)
			{
				DestroyPartyAction.Apply(null, settlement.MilitiaPartyComponent.MobileParty);
			}
			settlement.Town.GarrisonParty.MemberRoster.AddToCounts(settlement.OwnerClan.Culture.BasicTroop, 100, false, 0, 0, true, -1);
			settlement.Town.GarrisonParty.MemberRoster.AddToCounts((settlement.OwnerClan.Culture.BasicTroop.UpgradeTargets.Length != 0) ? settlement.OwnerClan.Culture.BasicTroop.UpgradeTargets.GetRandomElement<CharacterObject>() : settlement.OwnerClan.Culture.BasicTroop, 150, false, 0, 0, true, -1);
			settlement.Town.Loyalty = 100f;
			settlement.Town.InRebelliousState = false;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000B2124 File Offset: 0x000B0324
		private void CreateChaosPartyAndClan(Settlement settlement)
		{
			CultureObject @object = MBObjectManager.Instance.GetObject<CultureObject>("chaos_culture");
			bool flag = @object == null;
			if (!flag)
			{
				Clan clan = Clan.All.FirstOrDefault((Clan x) => x.StringId == "chaos_clan_1");
				bool flag2 = clan == null;
				if (!flag2)
				{
					clan.IsNoble = true;
					clan.AddRenown((float)MBRandom.RandomInt(200, 300), false);
					bool flag3 = clan.AliveLords.WhereQ((Hero x) => x.IsAlive).Count<Hero>() < 10;
					if (flag3)
					{
						MBReadOnlyList<CharacterObject> lordTemplates = @object.LordTemplates;
						for (int i = 0; i < 4; i++)
						{
							bool flag4 = clan.AliveLords.WhereQ((Hero x) => x.IsAlive).Count<Hero>() + 1 < 10;
							if (flag4)
							{
								this.CreateChaosHero(lordTemplates.GetRandomElement<CharacterObject>(), settlement, @object, clan);
							}
						}
					}
					foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents)
					{
						MobileParty mobileParty = warPartyComponent.MobileParty;
						bool flag5 = mobileParty != null && mobileParty.Army == null && mobileParty.AttachedTo == null && mobileParty.CurrentSettlement == null && mobileParty.BesiegedSettlement == null && warPartyComponent.Party.MapEvent == null && mobileParty.LeaderHero != null && warPartyComponent.Party.IsValid && mobileParty.IsActive;
						if (flag5)
						{
							CampaignVec2 campaignVec = NavigationHelper.FindReachablePointAroundPosition(settlement.GatePosition, mobileParty.NavigationCapability, 8f, 1f, false);
							mobileParty.Position = campaignVec;
							warPartyComponent.Party.SetVisualAsDirty();
						}
					}
					ChangeOwnerOfSettlementAction.ApplyByRebellion(clan.Leader, settlement);
					Hero randomElementInefficiently = clan.AliveLords.WhereQ((Hero x) => x.IsAlive && x.GovernorOf == null && x != clan.Leader).GetRandomElementInefficiently<Hero>();
					bool flag6 = randomElementInefficiently != null;
					if (flag6)
					{
						MobileParty partyBelongedTo = randomElementInefficiently.PartyBelongedTo;
						ChangeGovernorAction.Apply(settlement.Town, randomElementInefficiently);
						bool flag7 = partyBelongedTo != null && randomElementInefficiently.PartyBelongedTo != partyBelongedTo;
						bool flag8 = flag7 && partyBelongedTo.IsActive && partyBelongedTo.MapEvent == null;
						bool flag9 = flag8;
						if (flag9)
						{
							DestroyPartyAction.ApplyForDisbanding(partyBelongedTo, settlement);
						}
					}
					clan.Leader.ChangeHeroGold(100000);
					Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom x) => x.Name == clan.Name);
					bool flag10 = kingdom == null;
					if (flag10)
					{
						Campaign.Current.KingdomManager.CreateKingdom(clan.Name, clan.InformalName, @object, clan, null, null, null, null);
					}
					else
					{
						bool isEliminated = kingdom.IsEliminated;
						if (isEliminated)
						{
							kingdom.ReactivateKingdom();
							ChangeKingdomAction.ApplyByJoinToKingdom(clan, kingdom, default(CampaignTime), true);
							kingdom.RulingClan = clan;
						}
					}
					this.EnforceWarWithChaos(null);
				}
			}
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000B24B4 File Offset: 0x000B06B4
		private void CreateChaosHero(CharacterObject characterObject, Settlement settlement, CultureObject culture, Clan clan)
		{
			Hero hero = HeroCreator.CreateSpecialHero(characterObject, settlement, null, null, MBRandom.RandomInt(25, 40));
			hero.Clan = clan;
			MobileParty mobileParty = MobilePartyHelper.SpawnLordParty(hero, settlement);
			mobileParty.MemberRoster.AddToCounts(culture.BasicTroop, 50, false, 0, 0, true, -1);
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x000B2500 File Offset: 0x000B0700
		private void EnforceWarWithChaos(CampaignGameStarter starter)
		{
			List<Clan> list = Clan.NonBanditFactions.Where((Clan x) => x.Culture.StringId == "chaos_culture").ToList<Clan>();
			List<Clan> list2 = Clan.NonBanditFactions.Where((Clan x) => x.Culture.StringId != "chaos_culture").ToList<Clan>();
			List<Kingdom> list3 = Kingdom.All.Where((Kingdom x) => x.Culture.StringId == "chaos_culture").ToList<Kingdom>();
			List<Kingdom> list4 = Kingdom.All.Where((Kingdom x) => x.Culture.StringId != "chaos_culture").ToList<Kingdom>();
			foreach (Kingdom kingdom in list4)
			{
				foreach (Kingdom kingdom2 in list3)
				{
					bool flag = !kingdom2.IsAtWarWith(kingdom);
					if (flag)
					{
						FactionManager.DeclareWar(kingdom2, kingdom);
					}
				}
			}
			foreach (Kingdom kingdom3 in list4)
			{
				foreach (Clan clan in list)
				{
					bool flag2 = !clan.IsAtWarWith(kingdom3);
					if (flag2)
					{
						FactionManager.DeclareWar(clan, kingdom3);
					}
				}
			}
			foreach (Clan clan2 in list2)
			{
				foreach (Clan clan3 in list)
				{
					bool flag3 = !clan3.IsAtWarWith(clan2);
					if (flag3)
					{
						FactionManager.DeclareWar(clan3, clan2);
					}
				}
			}
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000B2790 File Offset: 0x000B0990
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<double>("_lastUprisingTime", ref this._lastUprisingTime);
		}

		// Token: 0x04000AE5 RID: 2789
		[SaveableField(0)]
		private double _lastUprisingTime = 0.0;

		// Token: 0x04000AE6 RID: 2790
		private const int _minimumElapsedDaysBetweenUprisings = 126;

		// Token: 0x04000AE7 RID: 2791
		private bool _hasTriggered = false;

		// Token: 0x04000AE8 RID: 2792
		private const int _maxNumberOfChaosLords = 10;

		// Token: 0x04000AE9 RID: 2793
		private const int _numberOfChaosLordsToSpawnPerUprising = 4;
	}
}
