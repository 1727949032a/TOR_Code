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
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A5 RID: 421
	public class TORAIRecruitmentCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C65 RID: 3173 RVA: 0x000747A8 File Offset: 0x000729A8
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.Initialize));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.AddArtilleryCrewmanToPartyOnEnteringSettlement));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.AddUndeadToPartyOnEnteringSettlement));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.AddDryadsToPartyOnEnteringSettlement));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.AddTrollsToPartyOnEnteringSettlement));
			CampaignEvents.AfterSettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.AddSlayersToPartyOnEnteringSettlement));
			CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, Hero, CharacterObject, int>(this.TORRecruitmentBehavior));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickEvents));
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00074878 File Offset: 0x00072A78
		private void AddArtilleryCrewmanToPartyOnEnteringSettlement(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			int num = 2;
			bool flag = party != null && party.IsLordParty && !party.IsMainParty && !party.IsDisbanding && party.LeaderHero != null && party.LeaderHero.CanPlaceArtillery() && (party.LeaderHero.Culture.StringId == "empire" || party.LeaderHero.Culture.StringId == "sturgia") && !party.Party.IsStarving && party.MapFaction.IsKingdomFaction && party.Party.NumberOfAllMembers + num < party.Party.PartySizeLimit && !party.IsWageLimitExceeded() && (float)party.LeaderHero.Gold > HeroHelper.StartRecruitingMoneyLimit(party.LeaderHero) && (party.LeaderHero == party.LeaderHero.Clan.Leader || (float)party.LeaderHero.Clan.Gold > HeroHelper.StartRecruitingMoneyLimitForClanLeader(party.LeaderHero));
			if (flag)
			{
				CharacterObject characterObject = ((party.LeaderHero.Culture.StringId == "empire") ? this._artilleryCrew : this._dwarfArtilleryCrew);
				this.RecruitArtilleryCrew(party, settlement, characterObject, num);
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x000749D8 File Offset: 0x00072BD8
		private void RecruitArtilleryCrew(MobileParty party, Settlement settlement, CharacterObject artilleryCrew, int recruitmentNumber)
		{
			bool flag = artilleryCrew == null;
			if (!flag)
			{
				int num = (from x in party.MemberRoster.GetTroopRoster()
					where x.Character.GetAttributes().Contains("ArtilleryCrew")
					select x).Sum((TroopRosterElement x) => x.Number);
				bool flag2 = num > 10;
				if (!flag2)
				{
					float num2 = Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(artilleryCrew, party.LeaderHero, false).ResultNumber * (float)recruitmentNumber;
					bool flag3 = (float)party.LeaderHero.Gold > num2;
					if (flag3)
					{
						GiveGoldAction.ApplyBetweenCharacters(party.LeaderHero, null, (int)num2, false);
						party.AddElementToMemberRoster(artilleryCrew, recruitmentNumber, false);
						CampaignEventDispatcher.Instance.OnTroopRecruited(party.LeaderHero, settlement, settlement.Notables.FirstOrDefault<Hero>(), artilleryCrew, recruitmentNumber);
					}
				}
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00074AD0 File Offset: 0x00072CD0
		private void DailyTickEvents(MobileParty party)
		{
			bool flag = party.IsLordParty && !party.IsMainParty && party.LeaderHero != null;
			if (flag)
			{
				Clan clan = party.LeaderHero.Clan;
				bool flag2;
				if (clan != null && clan.Kingdom != null && clan.Kingdom.IsCastleFaction())
				{
					flag2 = !clan.Kingdom.Settlements.AnyQ((Settlement x) => x.IsTown);
				}
				else
				{
					flag2 = false;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					bool flag4 = party.LeaderHero.Culture.StringId == "khuzait" || party.LeaderHero.Culture.StringId == "mousillon";
					if (flag4)
					{
						bool flag5 = party.ActualClan.Kingdom.Settlements.AnyQ((Settlement x) => x.IsTown);
						if (flag5)
						{
							return;
						}
						bool flag6 = party.Party.PartySizeLimit > party.MemberRoster.TotalManCount + 20;
						if (flag6)
						{
							int num = (party.LeaderHero.HasAttribute("BloodDragon") ? 5 : 20);
							party.MemberRoster.AddToCounts(this._skeleton, num, false, 0, 0, true, -1);
							bool flag7 = party.ActualClan.StringId.Contains("necrarch");
							if (flag7)
							{
								party.MemberRoster.AddToCounts(this._wraith, 3, false, 0, 0, true, -1);
								party.Party.MemberRoster.AddXpToTroop(this._skeleton, 100);
								party.Party.MemberRoster.AddXpToTroop(this._wraith, 100);
							}
						}
						return;
					}
					else
					{
						bool flag8 = party.LeaderHero.Culture.StringId == "chaos_culture";
						if (flag8)
						{
							party.MemberRoster.AddToCounts(this._raider, 15, false, 0, 0, true, -1);
						}
					}
				}
				bool flag9 = party.LeaderHero.HasAttribute("SlayerLord") && party.CurrentSettlement != null && party.CurrentSettlement.IsDwarfKarak();
				if (flag9)
				{
					this.ProcessSlayerRecruitment(party);
				}
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00074D1C File Offset: 0x00072F1C
		private void Initialize(CampaignGameStarter obj)
		{
			this._skeleton = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_skeleton");
			this._raider = MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_norscan_raider");
			this._wraith = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_cairn_wraith");
			this._dryad = MBObjectManager.Instance.GetObject<CharacterObject>("tor_we_dryad");
			this._treeman = MBObjectManager.Instance.GetObject<CharacterObject>("tor_we_treeman");
			this._artilleryCrew = MBObjectManager.Instance.GetObject<CharacterObject>("tor_empire_veteran_artillery_crew");
			this._dwarfArtilleryCrew = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_artillery_crew");
			this._troll = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_trolls");
			this._slayer = MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_slayer");
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00074DE8 File Offset: 0x00072FE8
		private void AddDryadsToPartyOnEnteringSettlement(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			bool flag = party == null || settlement == null || leaderHero == null || leaderHero.Culture.StringId != "battania" || (!leaderHero.IsClanLeader && !leaderHero.IsSpellCaster()) || settlement.IsHideout || party.IsMainParty;
			if (!flag)
			{
				bool flag2 = !settlement.StringId.Contains("AL");
				if (!flag2)
				{
					bool flag3 = party.MemberRoster.TotalManCount < party.Party.PartySizeLimit;
					if (flag3)
					{
						bool flag4 = Town.AllTowns.AnyQ(delegate(Town s)
						{
							bool flag11;
							if (s.StringId.Contains("AL"))
							{
								Clan ownerClan = s.OwnerClan;
								string text;
								if (ownerClan == null)
								{
									text = null;
								}
								else
								{
									CultureObject culture = ownerClan.Culture;
									text = ((culture != null) ? culture.StringId : null);
								}
								flag11 = text != "battania";
							}
							else
							{
								flag11 = false;
							}
							return flag11;
						});
						bool flag5;
						if (this._treeman != null)
						{
							int troopCount = party.MemberRoster.GetTroopCount(this._treeman);
							flag5 = troopCount < 2;
						}
						else
						{
							flag5 = false;
						}
						bool flag6 = flag5;
						if (flag6)
						{
							float num = (flag4 ? 0.15f : 0.05f);
							bool flag7 = MBRandom.RandomFloat < num;
							if (flag7)
							{
								party.MemberRoster.AddToCounts(this._treeman, 1, false, 0, 0, true, -1);
								bool flag8 = !flag4;
								if (flag8)
								{
									return;
								}
							}
						}
						bool flag9 = this._dryad == null || party.MemberRoster.GetTroopCount(this._dryad) >= 40;
						if (!flag9)
						{
							bool flag10 = !flag4 && MBRandom.RandomFloat > 0.25f;
							if (!flag10)
							{
								party.MemberRoster.AddToCounts(this._dryad, Math.Min(3, party.Party.PartySizeLimit - party.MemberRoster.TotalManCount), false, 0, 0, true, -1);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00074F94 File Offset: 0x00073194
		private void AddTrollsToPartyOnEnteringSettlement(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			bool flag = party == null || settlement == null || leaderHero == null;
			if (!flag)
			{
				bool flag2 = party.IsMainParty || settlement.IsHideout;
				if (!flag2)
				{
					bool flag3 = leaderHero.Culture.StringId != "aserai";
					if (!flag3)
					{
						CultureObject culture = settlement.Culture;
						bool flag4 = ((culture != null) ? culture.StringId : null) != "aserai";
						if (!flag4)
						{
							bool flag5 = this._troll == null;
							if (!flag5)
							{
								bool flag6 = party.MemberRoster.TotalManCount < party.Party.PartySizeLimit;
								if (flag6)
								{
									int troopCount = party.MemberRoster.GetTroopCount(this._troll);
									bool flag7 = troopCount >= 20;
									if (!flag7)
									{
										bool flag8 = MBRandom.RandomFloat < 0.15f;
										if (flag8)
										{
											party.MemberRoster.AddToCounts(this._troll, 1, false, 0, 0, true, -1);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00075098 File Offset: 0x00073298
		private void AddSlayersToPartyOnEnteringSettlement(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			bool flag = party == null || settlement == null || leaderHero == null;
			if (!flag)
			{
				bool flag2 = party.IsMainParty || settlement.IsHideout;
				if (!flag2)
				{
					bool flag3 = !leaderHero.HasAttribute("SlayerLord");
					if (!flag3)
					{
						bool flag4 = !settlement.IsDwarfKarak();
						if (!flag4)
						{
							bool flag5 = this._slayer == null;
							if (!flag5)
							{
								bool flag6 = party.MemberRoster.TotalManCount < party.Party.PartySizeLimit;
								if (flag6)
								{
									int troopCount = party.MemberRoster.GetTroopCount(this._slayer);
									bool flag7 = troopCount >= 40;
									if (!flag7)
									{
										int num = MBRandom.RandomInt(5, 11);
										int num2 = Math.Min(num, 40 - troopCount);
										int num3 = party.Party.PartySizeLimit - party.MemberRoster.TotalManCount;
										int num4 = Math.Min(num2, num3);
										bool flag8 = num4 > 0;
										if (flag8)
										{
											party.MemberRoster.AddToCounts(this._slayer, num4, false, 0, 0, true, -1);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x000751BC File Offset: 0x000733BC
		private void AddUndeadToPartyOnEnteringSettlement(MobileParty party, Settlement settlement, Hero leaderHero)
		{
			bool flag = party == null || settlement == null || leaderHero == null || !leaderHero.IsNecromancer() || settlement.IsHideout || party.IsMainParty;
			if (!flag)
			{
				bool flag2 = this._skeleton == null;
				if (!flag2)
				{
					bool flag3 = party.MemberRoster.TotalManCount >= party.Party.PartySizeLimit;
					if (!flag3)
					{
						string stringId = leaderHero.StringId;
						bool isVillage = settlement.IsVillage;
						Dictionary<string, CampaignTime> dictionary = (isVillage ? this._lastVillageSkeletonRecruitmentTimeByLeaderId : this._lastTownSkeletonRecruitmentTimeByLeaderId);
						int num = (isVillage ? 4 : 10);
						CampaignTime campaignTime;
						bool flag4 = dictionary.TryGetValue(stringId, out campaignTime) && (double)campaignTime.ElapsedHoursUntilNow < CampaignTime.Hours((float)num).ToHours;
						if (!flag4)
						{
							int num2 = Math.Min(isVillage ? 5 : 20, party.Party.PartySizeLimit - party.MemberRoster.TotalManCount);
							bool flag5 = num2 <= 0;
							if (!flag5)
							{
								party.MemberRoster.AddToCounts(this._skeleton, num2, false, 0, 0, true, -1);
								dictionary[stringId] = CampaignTime.Now;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000752E8 File Offset: 0x000734E8
		private void ProcessSlayerRecruitment(MobileParty party)
		{
			int troopCount = party.MemberRoster.GetTroopCount(this._slayer);
			bool flag = troopCount >= 40;
			if (flag)
			{
				this.ReplaceWeakestTroopsWithSlayers(party);
			}
			else
			{
				int num = MBRandom.RandomInt(3, 6);
				int num2 = Math.Min(num, 40 - troopCount);
				bool flag2 = party.Party.PartySizeLimit > party.MemberRoster.TotalManCount + num2;
				if (flag2)
				{
					party.MemberRoster.AddToCounts(this._slayer, num2, false, 0, 0, true, -1);
				}
				else
				{
					bool flag3 = party.Party.PartySizeLimit > party.MemberRoster.TotalManCount;
					if (flag3)
					{
						int num3 = party.Party.PartySizeLimit - party.MemberRoster.TotalManCount;
						int num4 = Math.Min(num3, num2);
						party.MemberRoster.AddToCounts(this._slayer, num4, false, 0, 0, true, -1);
					}
				}
				this.ReplaceWeakestTroopsWithSlayers(party);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000753D8 File Offset: 0x000735D8
		private void ReplaceWeakestTroopsWithSlayers(MobileParty party)
		{
			List<TroopRosterElement> list = party.MemberRoster.GetTroopRoster().ToList<TroopRosterElement>();
			List<TroopRosterElement> list2 = list.Where((TroopRosterElement element) => !element.Character.IsHero && element.Character.Tier >= 1 && element.Character.Tier <= 3 && element.Character.IsBasicTroop && !element.Character.IsEliteTroop()).ToList<TroopRosterElement>();
			bool flag = list2.Count == 0;
			if (!flag)
			{
				int troopCount = party.MemberRoster.GetTroopCount(this._slayer);
				int num = 0;
				foreach (TroopRosterElement troopRosterElement in list2)
				{
					int num2 = 0;
					for (int i = 0; i < troopRosterElement.Number; i++)
					{
						bool flag2 = troopCount + num >= 40;
						if (flag2)
						{
							break;
						}
						bool flag3 = MBRandom.RandomFloat < 0.25f;
						if (flag3)
						{
							num2++;
						}
					}
					bool flag4 = num2 > 0;
					if (flag4)
					{
						party.AddElementToMemberRoster(troopRosterElement.Character, -num2, false);
						num += num2;
					}
				}
				bool flag5 = num > 0;
				if (flag5)
				{
					party.MemberRoster.AddToCounts(this._slayer, num, false, 0, 0, true, -1);
				}
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00075524 File Offset: 0x00073724
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_lastVillageSkeletonRecruitmentTimeByLeaderId", ref this._lastVillageSkeletonRecruitmentTimeByLeaderId);
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_lastTownSkeletonRecruitmentTimeByLeaderId", ref this._lastTownSkeletonRecruitmentTimeByLeaderId);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0007554C File Offset: 0x0007374C
		private void TORRecruitmentBehavior(Hero recruiter, Settlement settlement, Hero recruitmentSource, CharacterObject troop, int amount)
		{
			bool flag = recruiter == null;
			if (!flag)
			{
				bool flag2 = recruiter == Hero.MainHero;
				if (!flag2)
				{
					TroopRoster memberRoster = recruiter.PartyBelongedTo.MemberRoster;
					memberRoster.ValidateTroopListCache();
					int? num;
					if (recruiter == null)
					{
						num = null;
					}
					else
					{
						MobileParty partyBelongedTo = recruiter.PartyBelongedTo;
						if (partyBelongedTo == null)
						{
							num = null;
						}
						else
						{
							TroopRoster memberRoster2 = partyBelongedTo.MemberRoster;
							num = ((memberRoster2 != null) ? new int?(memberRoster2.GetTroopCount(troop)) : null);
						}
					}
					int? num2 = num;
					bool flag3;
					if (num2 != null)
					{
						int? num3 = num2;
						int num4 = 1;
						flag3 = (num3.GetValueOrDefault() < num4) & (num3 != null);
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (!flag4)
					{
						amount = num2.Value;
						bool flag5 = recruiter.CharacterObject.IsBloodDragon();
						if (flag5)
						{
							bool flag6 = troop.StringId == "tor_vc_vampire_newblood";
							if (flag6)
							{
								return;
							}
							int num5 = 0;
							for (int i = 0; i < amount; i++)
							{
								float randomFloat = MBRandom.RandomFloat;
								bool flag7 = (!troop.IsBasicTroop && randomFloat > 0.25f) || randomFloat > 0.75f;
								if (flag7)
								{
									num5++;
								}
							}
							CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_bd_blooddragon_initiate");
							bool flag8 = num5 > 0 && @object != null;
							if (flag8)
							{
								recruiter.PartyBelongedTo.AddElementToMemberRoster(@object, num5, false);
								recruiter.PartyBelongedTo.AddElementToMemberRoster(troop, -num5, false);
							}
						}
						bool flag9 = recruiter.HasAttribute("Everchosen");
						if (flag9)
						{
							bool flag10 = troop.IsEliteTroop();
							CharacterObject characterObject;
							if (flag10)
							{
								characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_undivided_warrior");
							}
							else
							{
								characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_aspiring_warrior");
							}
							recruiter.PartyBelongedTo.Party.AddMember(troop, -amount, 0);
							recruiter.PartyBelongedTo.Party.AddMember(characterObject, amount, 0);
						}
						bool flag11 = troop.IsEliteTroop() && recruiter.Culture.StringId == "vlandia";
						if (flag11)
						{
							CharacterObject characterObject2 = null;
							bool flag12 = recruiter.HasAttribute("Bergerac");
							if (flag12)
							{
								characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_ror_bergerac_ranger");
							}
							bool flag13 = recruiter.HasAttribute("PeasantKnight");
							if (flag13)
							{
								characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_ror_peasant_squight");
							}
							bool flag14 = characterObject2 != null;
							if (flag14)
							{
								recruiter.PartyBelongedTo.Party.AddMember(characterObject2, amount, 0);
								int troopCount = recruiter.PartyBelongedTo.Party.MemberRoster.GetTroopCount(troop);
								recruiter.PartyBelongedTo.Party.AddMember(troop, MBMath.ClampInt(-amount, -troopCount, 0), 0);
							}
						}
						bool flag15 = recruiter.CharacterObject.IsBrassKeepLord();
						if (flag15)
						{
							recruiter.PartyBelongedTo.Party.AddMember(troop, -amount, 0);
							bool flag16 = troop.IsEliteTroop();
							if (flag16)
							{
								float randomFloat2 = MBRandom.RandomFloat;
								CharacterObject characterObject3 = ((randomFloat2 > 0.5f) ? MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_nurgle_warrior") : MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_pugulist"));
								bool flag17 = characterObject3 != null;
								if (flag17)
								{
									recruiter.PartyBelongedTo.Party.AddMember(characterObject3, amount, 0);
								}
							}
							else
							{
								CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_norscan_raider");
								recruiter.PartyBelongedTo.Party.AddMember(object2, amount, 0);
							}
						}
						bool flag18 = recruiter.IsLord && troop.Culture.StringId == "mousillon" && recruiter.Culture.StringId == "vlandia";
						if (flag18)
						{
							CharacterObject mousillonEquivalent = TORRecruitmentHelpers.GetMousillonEquivalent(troop);
							bool flag19 = mousillonEquivalent != null;
							if (flag19)
							{
								recruiter.PartyBelongedTo.Party.AddMember(mousillonEquivalent, amount, 0);
								recruiter.PartyBelongedTo.Party.AddMember(troop, -amount, 0);
							}
						}
						bool flag20 = recruiter.IsLord && troop.Culture.StringId == "vlandia" && recruiter.Culture.StringId == "mousillon";
						if (flag20)
						{
							CharacterObject bretonnianEquivalent = TORRecruitmentHelpers.GetBretonnianEquivalent(troop);
							bool flag21 = bretonnianEquivalent != null;
							if (flag21)
							{
								recruiter.PartyBelongedTo.Party.AddMember(bretonnianEquivalent, amount, 0);
								recruiter.PartyBelongedTo.Party.AddMember(troop, -amount, 0);
							}
						}
					}
				}
			}
		}

		// Token: 0x04000887 RID: 2183
		private CharacterObject _skeleton;

		// Token: 0x04000888 RID: 2184
		private CharacterObject _dryad;

		// Token: 0x04000889 RID: 2185
		private CharacterObject _treeman;

		// Token: 0x0400088A RID: 2186
		private CharacterObject _raider;

		// Token: 0x0400088B RID: 2187
		private CharacterObject _wraith;

		// Token: 0x0400088C RID: 2188
		private CharacterObject _artilleryCrew;

		// Token: 0x0400088D RID: 2189
		private CharacterObject _dwarfArtilleryCrew;

		// Token: 0x0400088E RID: 2190
		private CharacterObject _troll;

		// Token: 0x0400088F RID: 2191
		private CharacterObject _slayer;

		// Token: 0x04000890 RID: 2192
		private const int UndeadCountVillages = 5;

		// Token: 0x04000891 RID: 2193
		private const int UndeadCountTowns = 20;

		// Token: 0x04000892 RID: 2194
		private const int DryadCount = 3;

		// Token: 0x04000893 RID: 2195
		private const int SkeletonVillageCooldownHours = 4;

		// Token: 0x04000894 RID: 2196
		private const int SkeletonTownCooldownHours = 10;

		// Token: 0x04000895 RID: 2197
		private const int MaxTrollsPerParty = 20;

		// Token: 0x04000896 RID: 2198
		private const int MaxSlayersPerParty = 40;

		// Token: 0x04000897 RID: 2199
		private Dictionary<string, CampaignTime> _lastVillageSkeletonRecruitmentTimeByLeaderId = new Dictionary<string, CampaignTime>();

		// Token: 0x04000898 RID: 2200
		private Dictionary<string, CampaignTime> _lastTownSkeletonRecruitmentTimeByLeaderId = new Dictionary<string, CampaignTime>();
	}
}
