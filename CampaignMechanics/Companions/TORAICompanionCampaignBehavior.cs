using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Companions
{
	// Token: 0x02000244 RID: 580
	public class TORAICompanionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013F3 RID: 5107 RVA: 0x000B4CA4 File Offset: 0x000B2EA4
		public override void RegisterEvents()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyCreated));
			CampaignEvents.OnPartyDisbandedEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyDisbanded));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnPartyDestroyed));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreated));
			CampaignEvents.CanHeroBecomePrisonerEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHeroBecomePrisoner));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.<RegisterEvents>g__OnMapEventEnded|1_0));
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000B4D74 File Offset: 0x000B2F74
		private void CanHeroBecomePrisoner(Hero hero, ref bool result)
		{
			bool flag = hero.IsAICompanion();
			if (flag)
			{
				result = false;
			}
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x000B4D90 File Offset: 0x000B2F90
		private void OnNewGameCreated(CampaignGameStarter starter, int index)
		{
			bool flag = index == 99;
			if (flag)
			{
				foreach (MobileParty mobileParty in MobileParty.AllLordParties)
				{
					this.OnPartyCreated(mobileParty);
				}
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x000B4DF4 File Offset: 0x000B2FF4
		private void OnPartyDestroyed(MobileParty party, PartyBase destroyer)
		{
			this.HandleRemoveParty(party);
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x000B4DFE File Offset: 0x000B2FFE
		private void OnPartyDisbanded(MobileParty party, Settlement settlement)
		{
			this.HandleRemoveParty(party);
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x000B4E08 File Offset: 0x000B3008
		private void HandleRemoveParty(MobileParty party)
		{
			bool flag = party.GetMemberHeroes().Any((Hero x) => x.IsAICompanion());
			if (flag)
			{
				foreach (Hero hero in from x in party.GetMemberHeroes()
					where x.IsAICompanion()
					select x)
				{
					bool flag2 = party.MemberRoster.Contains(hero.CharacterObject);
					if (flag2)
					{
						party.MemberRoster.AddToCounts(hero.CharacterObject, -1, false, 0, 0, true, -1);
					}
					this.MoveHeroToHomeTown(hero);
				}
			}
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x000B4EE0 File Offset: 0x000B30E0
		private void MoveHeroToHomeTown(Hero hero)
		{
			Hero hero2 = hero;
			Town town;
			if (hero2 == null)
			{
				town = null;
			}
			else
			{
				Clan clan = hero2.Clan;
				if (clan == null)
				{
					town = null;
				}
				else
				{
					Hero leader = clan.Leader;
					if (leader == null)
					{
						town = null;
					}
					else
					{
						Settlement homeSettlement = leader.HomeSettlement;
						town = ((homeSettlement != null) ? homeSettlement.Town : null);
					}
				}
			}
			Town town2 = town;
			bool flag = town2 == null;
			if (flag)
			{
				town2 = Town.AllTowns.GetRandomElementWithPredicate((Town x) => x.Settlement.Culture == hero.Culture);
			}
			bool flag2 = town2 == null;
			if (flag2)
			{
				town2 = Town.AllTowns.GetRandomElementInefficiently<Town>();
			}
			TeleportHeroAction.ApplyImmediateTeleportToSettlement(hero, town2.Settlement);
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x000B4F78 File Offset: 0x000B3178
		private void OnPartyCreated(MobileParty party)
		{
			bool flag = party != null && party.LeaderHero != null && party.LeaderHero.Clan != null && party.LeaderHero.Clan.Leader != null && party.LeaderHero.Clan.Leader == party.LeaderHero;
			if (flag)
			{
				IEnumerable<Hero> enumerable = party.LeaderHero.Clan.Heroes.Where((Hero x) => x.IsAICompanion());
				foreach (Hero hero in enumerable)
				{
					bool flag2 = !party.GetMemberHeroes().Contains(hero);
					if (flag2)
					{
						AddHeroToPartyAction.Apply(hero, party, true);
					}
				}
			}
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x000B505C File Offset: 0x000B325C
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			bool flag = !settlement.IsFortification || party != MobileParty.MainParty;
			if (!flag)
			{
				LocationComplex locationComplex = settlement.LocationComplex;
				Location location = ((locationComplex != null) ? locationComplex.GetLocationWithId("lordshall") : null);
				bool flag2 = location == null;
				if (!flag2)
				{
					List<Hero> list = new List<Hero>();
					foreach (MobileParty mobileParty in settlement.Parties)
					{
						foreach (Hero hero2 in from x in mobileParty.GetMemberHeroes()
							where x.IsAICompanion()
							select x)
						{
							list.Add(hero2);
						}
					}
					foreach (Hero hero3 in settlement.HeroesWithoutParty.Where((Hero x) => x.IsAICompanion()))
					{
						list.Add(hero3);
					}
					foreach (Hero hero4 in list)
					{
						TORAICompanionCampaignBehavior.AddLocationCharacterToLocation(hero4, location);
					}
				}
			}
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x000B5218 File Offset: 0x000B3418
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			bool flag = !settlement.IsTown;
			if (!flag)
			{
				bool flag2;
				if (party != null)
				{
					flag2 = party.GetMemberHeroes().Any((Hero x) => x.IsAICompanion());
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					foreach (Hero hero in from x in party.GetMemberHeroes()
						where x.IsAICompanion()
						select x)
					{
						settlement.LocationComplex.RemoveCharacterIfExists(hero);
					}
				}
			}
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x000B52DC File Offset: 0x000B34DC
		private static void AddLocationCharacterToLocation(Hero hero, Location location)
		{
			LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(hero.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(Game.Current.DefaultMonster), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "npc_common", true, LocationCharacter.CharacterRelations.Neutral, null, true, false, null, false, false, true, null, false);
			location.AddCharacter(locationCharacter);
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x000B5348 File Offset: 0x000B3548
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x000B5354 File Offset: 0x000B3554
		[CompilerGenerated]
		private void <RegisterEvents>g__OnMapEventEnded|1_0(MapEvent mapEvent)
		{
			BattleSideEnum defeatedSide = mapEvent.DefeatedSide;
			IEnumerable<PartyBase> involvedParties = mapEvent.InvolvedParties;
			foreach (PartyBase partyBase in involvedParties.Where((PartyBase party) => party.IsMobile && party.MobileParty.IsLordParty))
			{
				bool flag = partyBase.MobileParty.Party.NumberOfAllMembers <= partyBase.MobileParty.GetMemberHeroes().Count;
				if (flag)
				{
					this.HandleRemoveParty(partyBase.MobileParty);
				}
			}
		}

		// Token: 0x04000AF5 RID: 2805
		private const string Keep = "lordshall";
	}
}
