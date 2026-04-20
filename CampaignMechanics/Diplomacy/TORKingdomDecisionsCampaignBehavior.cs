using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.Core;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics.Diplomacy
{
	// Token: 0x020001B4 RID: 436
	public class TORKingdomDecisionsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CF6 RID: 3318 RVA: 0x00079758 File Offset: 0x00077958
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.DailyTick));
			CampaignEvents.MakePeace.AddNonSerializedListener(this, new Action<IFaction, IFaction, MakePeaceAction.MakePeaceDetail>(this.OnPeaceMade));
			CampaignEvents.WarDeclared.AddNonSerializedListener(this, new Action<IFaction, IFaction, DeclareWarAction.DeclareWarDetail>(this.OnWarDeclared));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.KingdomCreation));
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00079810 File Offset: 0x00077A10
		private void KingdomCreation(Kingdom kingdom)
		{
			CampaignTime campaignTime;
			bool flag = !this._lastDecisionTime.TryGetValue(kingdom.StringId, out campaignTime);
			if (flag)
			{
				this._lastDecisionTime.Add(kingdom.StringId, CampaignTime.Now);
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00079851 File Offset: 0x00077A51
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			Kingdom.All.ForEach(delegate(Kingdom k)
			{
				this._lastDecisionTime[k.StringId] = CampaignTime.Now;
			});
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0007986C File Offset: 0x00077A6C
		private void DailyTickClan(Clan clan)
		{
			bool flag = clan == null || clan.IsEliminated || clan.Kingdom == null;
			if (!flag)
			{
				bool flag2 = this._lastDecisionTime.Keys.ContainsQ(clan.Kingdom.StringId);
				if (flag2)
				{
					bool flag3 = this._lastDecisionTime[clan.Kingdom.StringId].ElapsedDaysUntilNow < 10f + MBRandom.RandomFloatRanged(0f, 10f);
					if (flag3)
					{
						return;
					}
				}
				bool flag4 = !this.IsEligibleForDecisionMaking(clan);
				if (!flag4)
				{
					Kingdom kingdom = clan.Kingdom;
					Clan playerClan = Clan.PlayerClan;
					bool flag5 = kingdom != ((playerClan != null) ? playerClan.Kingdom : null) && this.ShouldConsiderAgreementsToday(clan.Kingdom);
					if (flag5)
					{
						bool flag6 = MBRandom.RandomFloat < 0.5f;
						if (flag6)
						{
							this.ConsiderTradeAgreements(clan);
						}
						else
						{
							this.ConsiderAlliances(clan);
						}
					}
					Campaign campaign = Campaign.Current;
					object obj;
					if (campaign == null)
					{
						obj = null;
					}
					else
					{
						GameModels models = campaign.Models;
						obj = ((models != null) ? models.DiplomacyModel : null);
					}
					TORDiplomacyModel tordiplomacyModel = obj as TORDiplomacyModel;
					bool flag7 = tordiplomacyModel == null;
					if (!flag7)
					{
						Kingdom kingdom2 = clan.Kingdom;
						bool flag8 = !kingdom2.UnresolvedDecisions.AnyQ((KingdomDecision x) => x is MakePeaceKingdomDecision) && this.ConsiderEmergencyPeace(kingdom2);
						if (flag8)
						{
							Kingdom kingdom3 = tordiplomacyModel.GetPeaceDeclarationTargetCandidate(kingdom2, true);
							bool flag9;
							if (kingdom3 != null)
							{
								flag9 = !kingdom3.UnresolvedDecisions.AnyQ((KingdomDecision x) => x is MakePeaceKingdomDecision);
							}
							else
							{
								flag9 = false;
							}
							bool flag10 = flag9;
							if (flag10)
							{
								MakePeaceKingdomDecision makePeaceKingdomDecision = new MakePeaceKingdomDecision(clan, kingdom3, MBRandom.RandomInt(1000, 3000), 0, true, false);
								this._kingdomDecisionsList.Add(makePeaceKingdomDecision);
								clan.Kingdom.AddDecision(makePeaceKingdomDecision, true);
								this._lastDecisionTime[kingdom2.StringId] = CampaignTime.Now;
							}
						}
						else
						{
							bool flag11 = this._lastDecisionTime[clan.Kingdom.StringId].ElapsedDaysUntilNow < 10f;
							if (flag11)
							{
								return;
							}
							KingdomDecision kingdomDecision = null;
							bool flag12;
							if (clan.Influence > (float)tordiplomacyModel.GetInfluenceCostOfProposingPeace(clan) + this._influenceReserveToKeep)
							{
								flag12 = !kingdom2.UnresolvedDecisions.AnyQ((KingdomDecision x) => x is MakePeaceKingdomDecision);
							}
							else
							{
								flag12 = false;
							}
							bool flag13 = flag12;
							if (flag13)
							{
								Kingdom kingdom3 = tordiplomacyModel.GetPeaceDeclarationTargetCandidate(kingdom2, false);
								bool flag14 = kingdom3 != null;
								if (flag14)
								{
									kingdomDecision = new MakePeaceKingdomDecision(clan, kingdom3, 0, 0, true, false);
								}
							}
							bool flag15;
							if (kingdomDecision == null && clan.Influence > (float)tordiplomacyModel.GetInfluenceCostOfProposingWar(clan) + this._influenceReserveToKeep)
							{
								flag15 = !kingdom2.UnresolvedDecisions.AnyQ((KingdomDecision x) => x is DeclareWarDecision);
							}
							else
							{
								flag15 = false;
							}
							bool flag16 = flag15;
							if (flag16)
							{
								Kingdom warDeclarationTargetCandidate = tordiplomacyModel.GetWarDeclarationTargetCandidate(kingdom2);
								bool flag17 = warDeclarationTargetCandidate != null;
								if (flag17)
								{
									kingdomDecision = new DeclareWarDecision(clan, warDeclarationTargetCandidate);
								}
							}
							bool flag18 = kingdomDecision != null;
							if (flag18)
							{
								this._kingdomDecisionsList.Add(kingdomDecision);
								clan.Kingdom.AddDecision(kingdomDecision, false);
								this._lastDecisionTime[kingdom2.StringId] = CampaignTime.Now;
							}
						}
						this.UpdateKingdomDecisions(clan.Kingdom);
					}
				}
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00079BEC File Offset: 0x00077DEC
		private bool ConsiderEmergencyPeace(Kingdom kingdom)
		{
			return kingdom.GetTotalEnemyAllianceStrength() > kingdom.GetAllianceTotalStrength() * this._outnumberRatioForEmergencyPeace;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00079C1C File Offset: 0x00077E1C
		private bool IsEligibleForDecisionMaking(Clan clan)
		{
			return CampaignTime.Now.ToDays > 5.0 && !clan.IsEliminated && !clan.IsBanditFaction && clan != Clan.PlayerClan && clan.CurrentTotalStrength > 0f && clan.Kingdom != null && clan.Influence > 0f && !clan.IsMinorFaction && !clan.IsUnderMercenaryService;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00079C94 File Offset: 0x00077E94
		private void HourlyTick()
		{
			bool flag = Clan.PlayerClan.Kingdom != null;
			if (flag)
			{
				this.UpdateKingdomDecisions(Clan.PlayerClan.Kingdom);
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00079CC8 File Offset: 0x00077EC8
		private void DailyTick()
		{
			bool flag = this._kingdomDecisionsList != null;
			if (flag)
			{
				int count = this._kingdomDecisionsList.Count;
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					bool flag2 = this._kingdomDecisionsList[i - num].TriggerTime.ElapsedDaysUntilNow > 15f;
					if (flag2)
					{
						this._kingdomDecisionsList.RemoveAt(i - num);
						num++;
					}
				}
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00079D45 File Offset: 0x00077F45
		private void OnPeaceMade(IFaction side1Faction, IFaction side2Faction, MakePeaceAction.MakePeaceDetail detail)
		{
			this.HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00079D51 File Offset: 0x00077F51
		private void OnWarDeclared(IFaction side1Faction, IFaction side2Faction, DeclareWarAction.DeclareWarDetail detail)
		{
			this.HandleDiplomaticChangeBetweenFactions(side1Faction, side2Faction);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00079D60 File Offset: 0x00077F60
		private void HandleDiplomaticChangeBetweenFactions(IFaction side1Faction, IFaction side2Faction)
		{
			bool flag = side1Faction.IsKingdomFaction && side2Faction.IsKingdomFaction;
			if (flag)
			{
				this.UpdateKingdomDecisions((Kingdom)side1Faction);
				this.UpdateKingdomDecisions((Kingdom)side2Faction);
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00079DA0 File Offset: 0x00077FA0
		public void UpdateKingdomDecisions(Kingdom kingdom)
		{
			List<KingdomDecision> list = new List<KingdomDecision>();
			List<KingdomDecision> list2 = new List<KingdomDecision>();
			foreach (KingdomDecision kingdomDecision in kingdom.UnresolvedDecisions)
			{
				bool flag = kingdomDecision.ShouldBeCancelled();
				if (flag)
				{
					list.Add(kingdomDecision);
				}
				else
				{
					bool isPast = kingdomDecision.TriggerTime.IsPast;
					if (isPast)
					{
						list2.Add(kingdomDecision);
					}
				}
			}
			foreach (KingdomDecision kingdomDecision2 in list)
			{
				bool flag2 = !kingdomDecision2.DetermineChooser().Leader.IsHumanPlayerCharacter;
				bool flag3;
				if (flag2)
				{
					flag3 = kingdomDecision2.DetermineSupporters().Any((Supporter x) => x.IsPlayer);
				}
				else
				{
					flag3 = true;
				}
				kingdom.RemoveDecision(kingdomDecision2);
				CampaignEventDispatcher.Instance.OnKingdomDecisionCancelled(kingdomDecision2, flag3);
			}
			foreach (KingdomDecision kingdomDecision3 in list2)
			{
				bool flag4 = kingdom == Clan.PlayerClan.Kingdom && !Clan.PlayerClan.IsUnderMercenaryService;
				if (flag4)
				{
					new KingdomElection(kingdomDecision3).StartElection();
				}
				else
				{
					new KingdomElection(kingdomDecision3).StartElectionWithoutPlayer();
				}
				this._lastDecisionTime[kingdom.StringId] = CampaignTime.Now;
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00079F70 File Offset: 0x00078170
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<KingdomDecision>>("_kingdomDecisionsList", ref this._kingdomDecisionsList);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00079F88 File Offset: 0x00078188
		public static void UpdateWarPeaceForAlliance(IFaction kingdom)
		{
			IEnumerable<Kingdom> enumerable = Kingdom.All.Where((Kingdom k) => !k.IsEliminated);
			List<Kingdom> list = kingdom.GetAlliedKingdoms().ToList<Kingdom>();
			using (List<Kingdom>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Kingdom ally = enumerator.Current;
					IEnumerable<Kingdom> enumerable2 = enumerable;
					Func<Kingdom, bool> func;
					Func<Kingdom, bool> <>9__1;
					if ((func = <>9__1) == null)
					{
						func = (<>9__1 = (Kingdom k) => k != kingdom && k != ally);
					}
					foreach (Kingdom kingdom2 in enumerable2.Where(func))
					{
						bool flag = kingdom.GetStanceWith(kingdom2).IsAtWar != ally.GetStanceWith(kingdom2).IsAtWar;
						if (flag)
						{
							bool flag2 = kingdom.IsAtWarWith(kingdom2);
							if (flag2)
							{
								ally.SetAllyTriggered(true);
								DeclareWarAction.ApplyByKingdomDecision(ally, kingdom2);
							}
							else
							{
								ally.SetAllyTriggered(true);
								MakePeaceAction.ApplyByKingdomDecision(ally, kingdom2, 0, 0);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0007A14C File Offset: 0x0007834C
		private void ConsiderTradeAgreements(Clan consideringClan)
		{
			Campaign campaign = Campaign.Current;
			object obj;
			if (campaign == null)
			{
				obj = null;
			}
			else
			{
				GameModels models = campaign.Models;
				obj = ((models != null) ? models.TradeAgreementModel : null);
			}
			TORTradeAgreementModel tortradeAgreementModel = obj as TORTradeAgreementModel;
			bool flag = tortradeAgreementModel == null;
			if (!flag)
			{
				Kingdom kingdom = consideringClan.Kingdom;
				List<Kingdom> potentialTradePartners = tortradeAgreementModel.GetPotentialTradePartners(kingdom, 3);
				bool flag2 = !potentialTradePartners.Any<Kingdom>();
				if (!flag2)
				{
					foreach (Kingdom kingdom2 in potentialTradePartners)
					{
						TextObject textObject;
						float scoreOfStartingTradeAgreement = tortradeAgreementModel.GetScoreOfStartingTradeAgreement(kingdom, kingdom2, consideringClan, out textObject, false);
						bool flag3 = MBRandom.RandomFloat * 100f < scoreOfStartingTradeAgreement;
						if (flag3)
						{
							kingdom.AddDecision(new TradeAgreementDecision(consideringClan, kingdom2), true);
							this._lastDecisionTime[kingdom.StringId] = CampaignTime.Now;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0007A23C File Offset: 0x0007843C
		private void ConsiderAlliances(Clan consideringClan)
		{
			Campaign campaign = Campaign.Current;
			object obj;
			if (campaign == null)
			{
				obj = null;
			}
			else
			{
				GameModels models = campaign.Models;
				obj = ((models != null) ? models.AllianceModel : null);
			}
			TORAllianceModel torallianceModel = obj as TORAllianceModel;
			bool flag = torallianceModel == null;
			if (!flag)
			{
				Kingdom kingdom = consideringClan.Kingdom;
				List<Kingdom> potentialAlliancePartners = torallianceModel.GetPotentialAlliancePartners(kingdom, 3);
				bool flag2 = !potentialAlliancePartners.Any<Kingdom>();
				if (!flag2)
				{
					List<ValueTuple<Kingdom, float>> list = new List<ValueTuple<Kingdom, float>>();
					foreach (Kingdom kingdom2 in potentialAlliancePartners)
					{
						TextObject textObject;
						float resultNumber = torallianceModel.GetScoreOfStartingAlliance(kingdom, kingdom2, kingdom.RulingClan, out textObject, false).ResultNumber;
						list.Add(new ValueTuple<Kingdom, float>(kingdom2, (float)((int)resultNumber)));
					}
					Kingdom item = list.MaxBy(([TupleElementNames(new string[] { "kingdom", "value" })] ValueTuple<Kingdom, float> value) => value.Item2).Item1;
					float item2 = list.MaxBy(([TupleElementNames(new string[] { "kingdom", "value" })] ValueTuple<Kingdom, float> value) => value.Item2).Item2;
					bool flag3 = item2 > 50f && MBRandom.RandomFloat * 1000f < item2;
					if (flag3)
					{
						kingdom.AddDecision(new StartAllianceDecision(kingdom.RulingClan, item), true);
						this._lastDecisionTime[kingdom.StringId] = CampaignTime.Now;
					}
				}
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0007A3BC File Offset: 0x000785BC
		private bool ShouldConsiderAgreementsToday(Kingdom kingdom)
		{
			bool flag = MBRandom.RandomFloat < 0.15f;
			return !flag;
		}

		// Token: 0x040008B4 RID: 2228
		private List<KingdomDecision> _kingdomDecisionsList = new List<KingdomDecision>();

		// Token: 0x040008B5 RID: 2229
		private const float MinDaysBetweenDecisions = 10f;

		// Token: 0x040008B6 RID: 2230
		private const float VariationDaysBetweenDecisions = 10f;

		// Token: 0x040008B7 RID: 2231
		private const float AgreementConsiderationChance = 0.15f;

		// Token: 0x040008B8 RID: 2232
		private Dictionary<string, CampaignTime> _lastDecisionTime = new Dictionary<string, CampaignTime>();

		// Token: 0x040008B9 RID: 2233
		private float _influenceReserveToKeep = 300f;

		// Token: 0x040008BA RID: 2234
		private float _outnumberRatioForEmergencyPeace = 5f;
	}
}
