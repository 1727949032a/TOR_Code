using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Assimilation
{
	// Token: 0x02000242 RID: 578
	public class AssimilationCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060013DC RID: 5084 RVA: 0x000B3BD8 File Offset: 0x000B1DD8
		public static CultureObject GetOriginalCultureForSettlement(Settlement settlement)
		{
			bool flag = Campaign.Current == null || Campaign.Current.GetCampaignBehavior<AssimilationCampaignBehavior>() == null;
			CultureObject cultureObject;
			if (flag)
			{
				cultureObject = settlement.Culture;
			}
			else
			{
				AssimilationCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<AssimilationCampaignBehavior>();
				bool flag2 = campaignBehavior._originalSettlementCulturePairs.ContainsKey(settlement);
				if (flag2)
				{
					cultureObject = campaignBehavior._originalSettlementCulturePairs[settlement];
				}
				else
				{
					cultureObject = settlement.Culture;
				}
			}
			return cultureObject;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x000B3C40 File Offset: 0x000B1E40
		public override void RegisterEvents()
		{
			CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, new Action<Settlement, bool, Hero, Hero, Hero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail>(this.SettlementOwnerChanged));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameStart));
			CampaignEvents.OnBeforeSaveEvent.AddNonSerializedListener(this, new Action(this.BeforeSave));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.OnTroopRecruited));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.OnLootDistributedToPartyEvent.AddNonSerializedListener(this, new Action<PartyBase, PartyBase, ItemRoster>(this.OnDistributeLootToParty));
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x000B3D10 File Offset: 0x000B1F10
		private void OnDistributeLootToParty(PartyBase winnerParty, PartyBase defeatedParty, ItemRoster roster)
		{
			foreach (TroopRosterElement troopRosterElement in winnerParty.MemberRoster.GetTroopRoster().ToList<TroopRosterElement>())
			{
				this.SwapTroopsIfNeeded(winnerParty.LeaderHero, winnerParty.MemberRoster, troopRosterElement.Character, troopRosterElement.Number);
			}
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x000B3D8C File Offset: 0x000B1F8C
		private void DailyTickSettlement(Settlement settlement)
		{
			bool flag;
			if (settlement == null)
			{
				flag = null != null;
			}
			else
			{
				Town town = settlement.Town;
				if (town == null)
				{
					flag = null != null;
				}
				else
				{
					MobileParty garrisonParty = town.GarrisonParty;
					flag = ((garrisonParty != null) ? garrisonParty.MemberRoster : null) != null;
				}
			}
			bool flag2 = !flag || ((settlement != null) ? settlement.Owner : null) == null;
			if (!flag2)
			{
				bool flag3 = settlement.IsUnderSiege || settlement.InRebelliousState;
				if (!flag3)
				{
					bool flag4 = settlement.OwnerClan.Equals(Clan.PlayerClan);
					if (!flag4)
					{
						foreach (TroopRosterElement troopRosterElement in settlement.Town.GarrisonParty.MemberRoster.GetTroopRoster().ToList<TroopRosterElement>())
						{
							Hero owner = settlement.Owner;
							MobileParty garrisonParty2 = settlement.Town.GarrisonParty;
							this.SwapTroopsIfNeeded(owner, (garrisonParty2 != null) ? garrisonParty2.MemberRoster : null, troopRosterElement.Character, troopRosterElement.Number);
						}
					}
				}
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000B3E98 File Offset: 0x000B2098
		private void DailyTickParty(MobileParty party)
		{
			bool flag = !party.IsCaravan;
			if (!flag)
			{
				this.EnsureMercenaryTroopCacheInitialized();
				Settlement homeSettlement = party.HomeSettlement;
				CultureObject cultureObject;
				if ((cultureObject = ((homeSettlement != null) ? homeSettlement.Culture : null)) == null)
				{
					Clan actualClan = party.ActualClan;
					if ((cultureObject = ((actualClan != null) ? actualClan.Culture : null)) == null && (cultureObject = party.Party.Culture) == null)
					{
						Hero leaderHero = party.LeaderHero;
						cultureObject = ((leaderHero != null) ? leaderHero.Culture : null);
					}
				}
				CultureObject cultureObject2 = cultureObject;
				bool flag2 = cultureObject2 == null;
				if (!flag2)
				{
					foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster().ToList<TroopRosterElement>())
					{
						CharacterObject character = troopRosterElement.Character;
						bool isHero = character.IsHero;
						if (!isHero)
						{
							bool flag3 = !character.StringId.StartsWith("tor_");
							if (!flag3)
							{
								bool flag4 = character.Culture == cultureObject2;
								if (!flag4)
								{
									bool flag5 = character.Occupation != Occupation.Mercenary && character.Occupation != Occupation.CaravanGuard;
									if (!flag5)
									{
										CharacterObject characterObject = this.FindMercenaryEquivalent(cultureObject2, character);
										bool flag6 = characterObject == null;
										if (!flag6)
										{
											int number = troopRosterElement.Number;
											party.MemberRoster.RemoveTroop(character, number, default(UniqueTroopDescriptor), 0);
											party.MemberRoster.AddToCounts(characterObject, number, false, 0, 0, true, -1);
										}
									}
								}
							}
						}
					}
					party.MemberRoster.RemoveZeroCounts();
				}
			}
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x000B403C File Offset: 0x000B223C
		private void EnsureMercenaryTroopCacheInitialized()
		{
			bool isMercenaryTroopCacheInitialized = this._isMercenaryTroopCacheInitialized;
			if (!isMercenaryTroopCacheInitialized)
			{
				foreach (CharacterObject characterObject in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>())
				{
					bool isHero = characterObject.IsHero;
					if (!isHero)
					{
						bool flag = characterObject.Culture == null;
						if (!flag)
						{
							bool flag2 = characterObject.Occupation != Occupation.Mercenary && characterObject.Occupation != Occupation.CaravanGuard;
							if (!flag2)
							{
								bool flag3 = !characterObject.StringId.StartsWith("tor_");
								if (!flag3)
								{
									List<CharacterObject> list;
									bool flag4 = !this._mercenaryTroopsByCulture.TryGetValue(characterObject.Culture.StringId, out list);
									if (flag4)
									{
										list = new List<CharacterObject>();
										this._mercenaryTroopsByCulture.Add(characterObject.Culture.StringId, list);
									}
									list.Add(characterObject);
								}
							}
						}
					}
				}
				this._isMercenaryTroopCacheInitialized = true;
			}
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x000B4158 File Offset: 0x000B2358
		private CharacterObject FindMercenaryEquivalent(CultureObject targetCulture, CharacterObject sourceTroop)
		{
			List<CharacterObject> list;
			bool flag = !this._mercenaryTroopsByCulture.TryGetValue(targetCulture.StringId, out list);
			CharacterObject characterObject;
			if (flag)
			{
				characterObject = null;
			}
			else
			{
				FormationClass desiredFallbackClass = sourceTroop.DefaultFormationClass.FallbackClass();
				List<CharacterObject> list2 = list.Where((CharacterObject x) => x.Occupation == sourceTroop.Occupation).ToList<CharacterObject>();
				List<CharacterObject> list3 = ((list2.Count > 0) ? list2 : list);
				List<CharacterObject> list4 = list3.Where((CharacterObject x) => x.DefaultFormationClass.FallbackClass() == desiredFallbackClass && x.Tier == sourceTroop.Tier).ToList<CharacterObject>();
				bool flag2 = list4.Count > 0;
				if (flag2)
				{
					characterObject = list4[MBRandom.RandomInt(list4.Count)];
				}
				else
				{
					List<CharacterObject> list5 = list3.Where((CharacterObject x) => x.DefaultFormationClass.FallbackClass() == desiredFallbackClass).ToList<CharacterObject>();
					bool flag3 = list5.Count > 0;
					if (flag3)
					{
						characterObject = list5[MBRandom.RandomInt(list5.Count)];
					}
					else
					{
						List<CharacterObject> list6 = list3.Where((CharacterObject x) => x.Tier == sourceTroop.Tier).ToList<CharacterObject>();
						bool flag4 = list6.Count > 0;
						if (flag4)
						{
							characterObject = list6[MBRandom.RandomInt(list6.Count)];
						}
						else
						{
							characterObject = ((list3.Count > 0) ? list3[MBRandom.RandomInt(list3.Count)] : null);
						}
					}
				}
			}
			return characterObject;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x000B42BC File Offset: 0x000B24BC
		private void OnTroopRecruited(Hero recruiter, Settlement settlement, Hero recruitmentSource, CharacterObject troop, int count)
		{
			TroopRoster troopRoster;
			if (recruiter == null)
			{
				troopRoster = null;
			}
			else
			{
				MobileParty partyBelongedTo = recruiter.PartyBelongedTo;
				troopRoster = ((partyBelongedTo != null) ? partyBelongedTo.MemberRoster : null);
			}
			this.SwapTroopsIfNeeded(recruiter, troopRoster, troop, count);
			MobileParty mobileParty = ((recruiter != null) ? recruiter.PartyBelongedTo : null);
			bool flag = mobileParty != null && mobileParty.IsCaravan;
			if (flag)
			{
				this.DailyTickParty(mobileParty);
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x000B4318 File Offset: 0x000B2518
		private void OnNewGameStart(CampaignGameStarter starter, int index)
		{
			bool flag = index == 0;
			if (flag)
			{
				foreach (Settlement settlement in Settlement.All)
				{
					this._settlementCulturePairs.Add(settlement, settlement.Culture);
					this._originalSettlementCulturePairs.Add(settlement, settlement.Culture);
				}
			}
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x000B4398 File Offset: 0x000B2598
		private void BeforeSave()
		{
			foreach (Settlement settlement in Settlement.All)
			{
				bool flag = this._settlementCulturePairs.ContainsKey(settlement);
				if (flag)
				{
					this._settlementCulturePairs[settlement] = settlement.Culture;
				}
				else
				{
					this._settlementCulturePairs.Add(settlement, settlement.Culture);
				}
			}
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x000B4424 File Offset: 0x000B2624
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			foreach (Settlement settlement in this._settlementCulturePairs.Keys)
			{
				CultureObject cultureObject = this._settlementCulturePairs[settlement];
				bool flag = settlement.Culture != cultureObject;
				if (flag)
				{
					settlement.Culture = cultureObject;
					foreach (Hero hero in settlement.Notables)
					{
						bool flag2 = hero.Culture != settlement.Culture;
						if (flag2)
						{
							hero.Culture = settlement.Culture;
						}
					}
				}
			}
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x000B450C File Offset: 0x000B270C
		private void SwapTroopsIfNeeded(Hero owner, TroopRoster roster, CharacterObject troop, int count)
		{
			bool flag = troop.Culture == ((owner != null) ? owner.Culture : null);
			if (!flag)
			{
				bool flag2 = owner == null;
				if (!flag2)
				{
					bool flag3 = (troop.Culture.StringId == "khuzait" || troop.Culture.StringId == "mousillon") && (owner.Culture.StringId == "khuzait" || owner.Culture.StringId == "mousillon");
					if (!flag3)
					{
						bool flag4;
						if (owner.Clan != null && owner != Hero.MainHero)
						{
							MobileParty partyBelongedTo = owner.PartyBelongedTo;
							if (((partyBelongedTo != null) ? partyBelongedTo.Party : null) != null && roster != null)
							{
								flag4 = troop.IsHero;
								goto IL_00D1;
							}
						}
						flag4 = true;
						IL_00D1:
						bool flag5 = flag4;
						if (!flag5)
						{
							roster.ValidateTroopListCache();
							int troopCount = roster.GetTroopCount(troop);
							bool flag6 = troopCount < 1;
							if (!flag6)
							{
								count = troopCount;
								bool flag7 = owner.Clan.DefaultPartyTemplate == null;
								if (!flag7)
								{
									List<CharacterObject> list = new List<CharacterObject>();
									foreach (PartyTemplateStack partyTemplateStack in owner.Clan.DefaultPartyTemplate.Stacks)
									{
										List<CharacterObject> list2 = new List<CharacterObject>();
										list2.AddRange(list);
										list2.AddRange(CharacterHelper.GetTroopTree(partyTemplateStack.Character, -1f, float.MaxValue));
										list = list2;
									}
									FormationClass troopClass = troop.DefaultFormationClass.FallbackClass();
									List<CharacterObject> list3 = list.Where((CharacterObject c) => c.DefaultFormationClass.FallbackClass() == troopClass).ToList<CharacterObject>();
									CharacterObject characterObject = this.DetermineReplacement(list3, troop.Tier, this.IsEliteTroop(troop));
									if (characterObject == null)
									{
										characterObject = this.DetermineReplacement(list, troop.Tier, this.IsEliteTroop(troop));
									}
									if (characterObject == null)
									{
										characterObject = this.DetermineReplacement(list3, troop.Tier, !this.IsEliteTroop(troop));
									}
									if (characterObject == null)
									{
										characterObject = this.DetermineReplacement(list, troop.Tier, !this.IsEliteTroop(troop));
									}
									bool flag8 = characterObject != null;
									if (flag8)
									{
										roster.RemoveTroop(troop, count, default(UniqueTroopDescriptor), 0);
										roster.AddToCounts(characterObject, count, false, 0, 0, true, -1);
										roster.RemoveZeroCounts();
										bool flag9 = characterObject.Tier != troop.Tier || this.IsEliteTroop(characterObject) != this.IsEliteTroop(troop);
										if (flag9)
										{
											int num = (int)Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(troop, owner, false).ResultNumber;
											int num2 = (int)Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(characterObject, owner, false).ResultNumber;
											GiveGoldAction.ApplyBetweenCharacters(null, owner, (num - num2) * count, false);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x000B4808 File Offset: 0x000B2A08
		private CharacterObject DetermineReplacement(List<CharacterObject> templateCharacters, int troopTier, bool useElite)
		{
			CharacterObject characterObject = templateCharacters.Where((CharacterObject t) => t.Tier == troopTier && this.IsEliteTroop(t) == useElite).TakeRandom(1).FirstOrDefault<CharacterObject>();
			if (characterObject == null)
			{
				characterObject = templateCharacters.Where((CharacterObject t) => t.Tier == troopTier).TakeRandom(1).FirstOrDefault<CharacterObject>();
			}
			if (characterObject == null)
			{
				characterObject = templateCharacters.TakeRandom(1).FirstOrDefault<CharacterObject>();
			}
			return characterObject;
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x000B4888 File Offset: 0x000B2A88
		private bool IsEliteTroop(CharacterObject unit)
		{
			IEnumerable<CharacterObject> troopTree = CharacterHelper.GetTroopTree(unit.Culture.EliteBasicTroop, -1f, float.MaxValue);
			return troopTree.Contains(unit);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x000B48BC File Offset: 0x000B2ABC
		private void SettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero oldOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
		{
			bool flag = this.IsSpecialSettlement(settlement);
			if (!flag)
			{
				bool flag2 = newOwner.MapFaction != null && oldOwner.MapFaction != null;
				if (flag2)
				{
					bool flag3 = newOwner.MapFaction.Culture != settlement.Culture;
					if (flag3)
					{
						settlement.Culture = newOwner.MapFaction.Culture;
						foreach (Hero hero in settlement.Notables)
						{
							bool flag4 = hero.Culture != settlement.Culture;
							if (flag4)
							{
								hero.Culture = settlement.Culture;
							}
						}
						bool flag5 = settlement.BoundVillages != null && settlement.BoundVillages.Count > 0;
						if (flag5)
						{
							foreach (Village village in settlement.BoundVillages)
							{
								village.Settlement.Culture = settlement.Culture;
								foreach (Hero hero2 in village.Settlement.Notables)
								{
									bool flag6 = hero2.Culture != settlement.Culture;
									if (flag6)
									{
										hero2.Culture = settlement.Culture;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x000B4A78 File Offset: 0x000B2C78
		private bool IsSpecialSettlement(Settlement settlement)
		{
			return settlement.StringId == "castle_BK1";
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000B4A9A File Offset: 0x000B2C9A
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Settlement, CultureObject>>("_settlementCulturePairs", ref this._settlementCulturePairs);
			dataStore.SyncData<Dictionary<Settlement, CultureObject>>("_originalSettlementCulturePairs", ref this._originalSettlementCulturePairs);
		}

		// Token: 0x04000AF0 RID: 2800
		private Dictionary<Settlement, CultureObject> _settlementCulturePairs = new Dictionary<Settlement, CultureObject>();

		// Token: 0x04000AF1 RID: 2801
		private Dictionary<Settlement, CultureObject> _originalSettlementCulturePairs = new Dictionary<Settlement, CultureObject>();

		// Token: 0x04000AF2 RID: 2802
		private readonly Dictionary<string, List<CharacterObject>> _mercenaryTroopsByCulture = new Dictionary<string, List<CharacterObject>>();

		// Token: 0x04000AF3 RID: 2803
		private bool _isMercenaryTroopCacheInitialized;
	}
}
