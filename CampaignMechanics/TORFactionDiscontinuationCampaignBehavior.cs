using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A7 RID: 423
	public class TORFactionDiscontinuationCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C78 RID: 3192 RVA: 0x00075C34 File Offset: 0x00073E34
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.OnSettlementOwnerChanged));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00075C8C File Offset: 0x00073E8C
		public void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = this._independentClans.ContainsKey(newOwner.Clan.StringId);
			if (flag)
			{
				this._independentClans.Remove(newOwner.Clan.StringId);
			}
			bool flag2 = this.CanClanBeDiscontinued(oldOwner.Clan);
			if (flag2)
			{
				this.AddIndependentClan(oldOwner.Clan);
			}
			Kingdom kingdom = oldOwner.Clan.Kingdom;
			bool flag3 = kingdom != null && this.CanKingdomBeDiscontinued(kingdom);
			if (flag3)
			{
				this.DiscontinueKingdom(kingdom);
			}
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00075D18 File Offset: 0x00073F18
		public void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification = true)
		{
			bool flag = newKingdom == null;
			if (flag)
			{
				bool flag2 = this.CanClanBeDiscontinued(clan);
				if (flag2)
				{
					this.AddIndependentClan(clan);
				}
			}
			else
			{
				bool flag3 = this._independentClans.ContainsKey(clan.StringId);
				if (flag3)
				{
					this._independentClans.Remove(clan.StringId);
				}
			}
			bool flag4 = clan == Clan.PlayerClan && oldKingdom != null && this.CanKingdomBeDiscontinued(oldKingdom);
			if (flag4)
			{
				this.DiscontinueKingdom(oldKingdom);
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00075D94 File Offset: 0x00073F94
		private void DailyTickClan(Clan clan)
		{
			bool flag = this._independentClans.ContainsKey(clan.StringId);
			if (flag)
			{
				bool flag2 = !clan.Heroes.WhereQ((Hero x) => x.IsLord).Any<Hero>();
				if (flag2)
				{
					this.DiscontinueClan(clan);
				}
				else
				{
					bool flag3 = MBRandom.RandomFloat > 0.7f;
					if (flag3)
					{
						IEnumerable<Kingdom> candidateKingdomsForJoiningClan = this.GetCandidateKingdomsForJoiningClan(clan);
						bool flag4 = candidateKingdomsForJoiningClan != null && candidateKingdomsForJoiningClan.Count<Kingdom>() > 0;
						if (flag4)
						{
							Kingdom kingdom = candidateKingdomsForJoiningClan.MinBy((Kingdom x) => x.CurrentTotalStrength);
							bool flag5 = kingdom != null;
							if (flag5)
							{
								ChangeKingdomAction.ApplyByJoinToKingdom(clan, kingdom, default(CampaignTime), true);
								return;
							}
						}
					}
					bool flag6 = this._independentClans[clan.StringId] < CampaignTime.Now.ToWeeks;
					if (flag6)
					{
						this.DiscontinueClan(clan);
					}
				}
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00075EAC File Offset: 0x000740AC
		private IEnumerable<Kingdom> GetCandidateKingdomsForJoiningClan(Clan clan)
		{
			CultureObject culture = clan.Culture;
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "eonir", "battania" },
				{ "battania", "eonir" },
				{ "mousillon", "khuzait" },
				{ "khuzait", "mousillon" }
			};
			string pairedCulture;
			bool flag = dictionary.TryGetValue(culture.StringId, out pairedCulture);
			IEnumerable<Kingdom> enumerable;
			if (flag)
			{
				enumerable = Kingdom.All.WhereQ((Kingdom x) => !x.IsEliminated && (x.Culture == clan.Culture || x.Culture.StringId == pairedCulture));
			}
			else
			{
				enumerable = Kingdom.All.WhereQ((Kingdom x) => !x.IsEliminated && x.Culture == clan.Culture);
			}
			return enumerable;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00075F6C File Offset: 0x0007416C
		private bool CanKingdomBeDiscontinued(Kingdom kingdom)
		{
			bool flag = !kingdom.IsEliminated && kingdom != Clan.PlayerClan.Kingdom && kingdom.Settlements.IsEmpty<Settlement>();
			bool flag2 = flag;
			if (flag2)
			{
				CampaignEventDispatcher.Instance.CanKingdomBeDiscontinued(kingdom, ref flag);
			}
			return flag;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00075FB8 File Offset: 0x000741B8
		private void DiscontinueKingdom(Kingdom kingdom)
		{
			foreach (Clan clan in new List<Clan>(kingdom.Clans))
			{
				this.FinalizeMapEvents(clan);
				ChangeKingdomAction.ApplyByLeaveByKingdomDestruction(clan, true);
			}
			kingdom.RulingClan = null;
			DestroyKingdomAction.Apply(kingdom);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00076030 File Offset: 0x00074230
		private void FinalizeMapEvents(Clan clan)
		{
			foreach (WarPartyComponent warPartyComponent in clan.WarPartyComponents.ToList<WarPartyComponent>())
			{
				object obj;
				if (warPartyComponent == null)
				{
					obj = null;
				}
				else
				{
					MobileParty mobileParty = warPartyComponent.MobileParty;
					obj = ((mobileParty != null) ? mobileParty.MapEvent : null);
				}
				bool flag = obj != null;
				if (flag)
				{
					warPartyComponent.MobileParty.MapEvent.FinalizeEvent();
				}
				object obj2;
				if (warPartyComponent == null)
				{
					obj2 = null;
				}
				else
				{
					MobileParty mobileParty2 = warPartyComponent.MobileParty;
					obj2 = ((mobileParty2 != null) ? mobileParty2.SiegeEvent : null);
				}
				bool flag2 = obj2 != null;
				if (flag2)
				{
					warPartyComponent.MobileParty.SiegeEvent.FinalizeSiegeEvent();
				}
			}
			foreach (Settlement settlement in clan.Settlements.ToList<Settlement>())
			{
				object obj3;
				if (settlement == null)
				{
					obj3 = null;
				}
				else
				{
					PartyBase party = settlement.Party;
					obj3 = ((party != null) ? party.MapEvent : null);
				}
				bool flag3 = obj3 != null;
				if (flag3)
				{
					settlement.Party.MapEvent.FinalizeEvent();
				}
				object obj4;
				if (settlement == null)
				{
					obj4 = null;
				}
				else
				{
					PartyBase party2 = settlement.Party;
					obj4 = ((party2 != null) ? party2.SiegeEvent : null);
				}
				bool flag4 = obj4 != null;
				if (flag4)
				{
					settlement.Party.SiegeEvent.FinalizeSiegeEvent();
				}
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x000761A4 File Offset: 0x000743A4
		private bool CanClanBeDiscontinued(Clan clan)
		{
			return clan.Kingdom == null && !clan.IsRebelClan && !clan.IsBanditFaction && !clan.IsMinorFaction && clan != Clan.PlayerClan && clan.Settlements.IsEmpty<Settlement>();
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x000761EC File Offset: 0x000743EC
		private void DiscontinueClan(Clan clan)
		{
			DestroyClanAction.Apply(clan);
			this._independentClans.Remove(clan.StringId);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00076208 File Offset: 0x00074408
		private void AddIndependentClan(Clan clan)
		{
			bool flag = !this._independentClans.ContainsKey(clan.StringId);
			if (flag)
			{
				this._independentClans.Add(clan.StringId, CampaignTime.WeeksFromNow(4f).ToWeeks);
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00076254 File Offset: 0x00074454
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, double>>("_independentClans", ref this._independentClans);
		}

		// Token: 0x0400089A RID: 2202
		private const float SurvivalDurationForIndependentClanInWeeks = 4f;

		// Token: 0x0400089B RID: 2203
		private Dictionary<string, double> _independentClans = new Dictionary<string, double>();
	}
}
