using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001AB RID: 427
	public class GreenskinAICampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C9A RID: 3226 RVA: 0x0007746C File Offset: 0x0007566C
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnHourlyTickSettlement));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x000774DA File Offset: 0x000756DA
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this._greenskinTroops = CharacterObject.All.WhereQ(delegate(CharacterObject x)
			{
				CultureObject culture = x.Culture;
				return ((culture != null) ? culture.StringId : null) == "aserai" && x.Tier >= 1 && x.Tier <= 3 && x.Occupation == Occupation.Soldier && !x.IsHero && (x.IsGoblin() || x.IsOrc());
			}).ToList<CharacterObject>();
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00077514 File Offset: 0x00075714
		private void OnHourlyTickSettlement(Settlement settlement)
		{
			bool flag = settlement.Owner == null;
			if (!flag)
			{
				bool flag2 = !settlement.IsFortification;
				if (!flag2)
				{
					Clan ownerClan = settlement.OwnerClan;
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
					bool flag3 = text != "aserai";
					if (!flag3)
					{
						bool flag4 = !this.IsTribeInDefensiveWaaagh(settlement.Owner.Clan.Kingdom);
						if (!flag4)
						{
							this.ProcessGreenskinFoodInjection(settlement);
						}
					}
				}
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00077598 File Offset: 0x00075798
		private void ProcessGreenskinFoodInjection(Settlement settlement)
		{
			foreach (MobileParty mobileParty in settlement.Parties)
			{
				bool flag = settlement.MapFaction == mobileParty.MapFaction;
				if (flag)
				{
					int numberOfAllMembers = mobileParty.Party.NumberOfAllMembers;
					float num = (float)numberOfAllMembers * 0.5f;
					bool flag2 = (float)mobileParty.ItemRoster.TotalFood < num;
					if (flag2)
					{
						mobileParty.ItemRoster.AddToCounts(DefaultItems.Meat, 50);
					}
				}
			}
			bool flag3 = settlement.ItemRoster.TotalFood < 300;
			if (flag3)
			{
				settlement.ItemRoster.AddToCounts(DefaultItems.Meat, 75);
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0007766C File Offset: 0x0007586C
		private void OnDailyTick()
		{
			foreach (MobileParty mobileParty in MobileParty.AllLordParties)
			{
				bool isMainParty = mobileParty.IsMainParty;
				if (!isMainParty)
				{
					PartyBase party = mobileParty.Party;
					string text;
					if (party == null)
					{
						text = null;
					}
					else
					{
						CultureObject culture = party.Culture;
						text = ((culture != null) ? culture.StringId : null);
					}
					bool flag = text != "aserai";
					if (!flag)
					{
						bool flag2 = !this.IsTribeInDefensiveWaaagh(mobileParty.ActualClan.Kingdom);
						if (!flag2)
						{
							this.ProcessOccupationBonus(mobileParty);
							this.ProcessDefensiveWaaagh(mobileParty);
						}
					}
				}
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00077724 File Offset: 0x00075924
		private bool IsTribeInDefensiveWaaagh(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				int num = kingdom.Fiefs.Count((Town s) => s.IsCastle);
				int num2 = kingdom.Fiefs.Count((Town s) => s.IsTown);
				flag2 = num < 2 || num2 < 1;
			}
			return flag2;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000777A4 File Offset: 0x000759A4
		private void ProcessOccupationBonus(MobileParty mobileParty)
		{
			bool flag = mobileParty.CurrentSettlement == null;
			if (!flag)
			{
				Clan ownerClan = mobileParty.CurrentSettlement.OwnerClan;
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
				bool flag2 = text != "aserai";
				if (!flag2)
				{
					float resultNumber = Campaign.Current.Models.PartySizeLimitModel.GetPartyMemberSizeLimit(mobileParty.Party, false).ResultNumber;
					int totalManCount = mobileParty.MemberRoster.TotalManCount;
					int num = (int)resultNumber - totalManCount;
					bool flag3 = num <= 0;
					if (!flag3)
					{
						int num2 = MBRandom.RandomInt(1, 4);
						num2 = Math.Min(num2, num);
						CharacterObject randomGreenskinRecruit = this.GetRandomGreenskinRecruit();
						bool flag4 = randomGreenskinRecruit != null;
						if (flag4)
						{
							mobileParty.MemberRoster.AddToCounts(randomGreenskinRecruit, num2, false, 0, 0, true, -1);
						}
					}
				}
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0007787C File Offset: 0x00075A7C
		private void ProcessDefensiveWaaagh(MobileParty mobileParty)
		{
			bool flag = !mobileParty.IsLordParty;
			if (!flag)
			{
				bool flag2 = mobileParty.LeaderHero == null;
				if (!flag2)
				{
					Clan clan = mobileParty.LeaderHero.Clan;
					bool flag3 = clan == null;
					if (!flag3)
					{
						float resultNumber = Campaign.Current.Models.PartySizeLimitModel.GetPartyMemberSizeLimit(mobileParty.Party, false).ResultNumber;
						int totalManCount = mobileParty.MemberRoster.TotalManCount;
						int num = (int)resultNumber - totalManCount;
						bool flag4 = num <= 0;
						if (!flag4)
						{
							bool flag5 = clan.StringId.Contains("black_pit") || clan.StringId.Contains("reavaz");
							int num2 = MBRandom.RandomInt(3, 7);
							num2 = Math.Min(num2, num);
							for (int i = 0; i < num2; i++)
							{
								CharacterObject characterObject = (flag5 ? this.GetRandomGoblinRecruit() : this.GetRandomGreenskinRecruit());
								bool flag6 = characterObject != null;
								if (flag6)
								{
									mobileParty.MemberRoster.AddToCounts(characterObject, 1, false, 0, 0, true, -1);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000779A0 File Offset: 0x00075BA0
		private CharacterObject GetRandomGreenskinRecruit()
		{
			bool flag = this._greenskinTroops == null || this._greenskinTroops.Count == 0;
			if (flag)
			{
				this._greenskinTroops = CharacterObject.All.WhereQ(delegate(CharacterObject x)
				{
					CultureObject culture = x.Culture;
					return ((culture != null) ? culture.StringId : null) == "aserai" && x.Tier >= 1 && x.Tier <= 3 && x.Occupation == Occupation.Soldier && !x.IsHero && (x.IsGoblin() || x.IsOrc());
				}).ToList<CharacterObject>();
			}
			bool flag2 = this._greenskinTroops.Count == 0;
			CharacterObject characterObject;
			if (flag2)
			{
				characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin");
			}
			else
			{
				characterObject = this._greenskinTroops.GetRandomElement<CharacterObject>();
			}
			return characterObject;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00077A38 File Offset: 0x00075C38
		private CharacterObject GetRandomGoblinRecruit()
		{
			bool flag = MBRandom.RandomFloat < 0.5f;
			CharacterObject characterObject;
			if (flag)
			{
				characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin_archer");
			}
			else
			{
				characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_goblin_stikka");
			}
			return characterObject;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00077A80 File Offset: 0x00075C80
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			bool flag = mapEvent.DefeatedSide == BattleSideEnum.None;
			if (!flag)
			{
				bool flag2 = mapEvent.IsPlayerMapEvent && !Hero.MainHero.IsEnlisted();
				if (!flag2)
				{
					MBReadOnlyList<MapEventParty> mbreadOnlyList = mapEvent.PartiesOnSide(mapEvent.WinningSide);
					foreach (MapEventParty mapEventParty in mbreadOnlyList)
					{
						object obj;
						if (mapEventParty == null)
						{
							obj = null;
						}
						else
						{
							MobileParty mobileParty = mapEventParty.Party.MobileParty;
							obj = ((mobileParty != null) ? mobileParty.LeaderHero : null);
						}
						bool flag3 = obj == null;
						if (!flag3)
						{
							CultureObject culture = mapEventParty.Party.MobileParty.LeaderHero.Culture;
							bool flag4 = ((culture != null) ? culture.StringId : null) != "aserai";
							if (!flag4)
							{
								MobileParty mobileParty2 = mapEventParty.Party.MobileParty;
								bool flag5 = mobileParty2 == MobileParty.MainParty;
								if (!flag5)
								{
									TORBattleRewardModel torbattleRewardModel = (TORBattleRewardModel)Campaign.Current.Models.BattleRewardModel;
									bool flag6 = torbattleRewardModel != null;
									if (flag6)
									{
										int num = torbattleRewardModel.CalculateMeatFromBattle(mapEvent);
										bool flag7 = num > 0;
										if (flag7)
										{
											mobileParty2.ItemRoster.AddToCounts(DefaultItems.Meat, num);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00077BE4 File Offset: 0x00075DE4
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0400089F RID: 2207
		private const int MIN_CASTLES_FOR_STABILITY = 2;

		// Token: 0x040008A0 RID: 2208
		private const int MIN_TOWNS_FOR_STABILITY = 1;

		// Token: 0x040008A1 RID: 2209
		private const int OCCUPATION_BONUS_MIN_TROOPS = 1;

		// Token: 0x040008A2 RID: 2210
		private const int OCCUPATION_BONUS_MAX_TROOPS = 3;

		// Token: 0x040008A3 RID: 2211
		private const int DEFENSIVE_WAAAGH_MIN_TROOPS = 3;

		// Token: 0x040008A4 RID: 2212
		private const int DEFENSIVE_WAAAGH_MAX_TROOPS = 6;

		// Token: 0x040008A5 RID: 2213
		private const int GARRISON_FOOD_THRESHOLD_DAYS = 0;

		// Token: 0x040008A6 RID: 2214
		private const int SETTLEMENT_FOOD_THRESHOLD = 300;

		// Token: 0x040008A7 RID: 2215
		private const int GARRISON_FOOD_INJECTION = 50;

		// Token: 0x040008A8 RID: 2216
		private const int SETTLEMENT_FOOD_INJECTION = 75;

		// Token: 0x040008A9 RID: 2217
		private List<CharacterObject> _greenskinTroops;
	}
}
