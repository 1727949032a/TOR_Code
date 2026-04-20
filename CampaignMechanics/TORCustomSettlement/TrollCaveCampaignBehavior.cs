using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.SaveSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BC RID: 444
	public class TrollCaveCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x0007E498 File Offset: 0x0007C698
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.EnforceWarWithTrolls));
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, new Action(this.OnDailyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0007E4F0 File Offset: 0x0007C6F0
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			bool flag = !mapEvent.IsPlayerMapEvent;
			if (!flag)
			{
				foreach (MapEventParty mapEventParty in mapEvent.DefenderSide.Parties)
				{
					PartyBase party = mapEventParty.Party;
					object obj;
					if (party == null)
					{
						obj = null;
					}
					else
					{
						MobileParty mobileParty = party.MobileParty;
						obj = ((mobileParty != null) ? mobileParty.PartyComponent : null);
					}
					TrollCaveDefenderPartyComponent trollCaveDefenderPartyComponent = obj as TrollCaveDefenderPartyComponent;
					bool flag2 = trollCaveDefenderPartyComponent != null;
					if (flag2)
					{
						Settlement homeSettlement = trollCaveDefenderPartyComponent.HomeSettlement;
						bool flag3 = mapEvent.WinningSide == mapEvent.PlayerSide;
						bool flag4 = flag3 && homeSettlement != null;
						if (flag4)
						{
							this.SetCaveCleared(homeSettlement);
						}
						PartyBase party2 = mapEventParty.Party;
						TrollCaveDefenderPartyComponent.DestroyDefenderParty((party2 != null) ? party2.MobileParty : null);
						break;
					}
				}
			}
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0007E5DC File Offset: 0x0007C7DC
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<string, CampaignTime>>("_caveClearedTime", ref this._caveClearedTime);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0007E5F4 File Offset: 0x0007C7F4
		private void OnDailyTick()
		{
			foreach (string text in this._caveClearedTime.Keys.ToList<string>())
			{
				CampaignTime campaignTime = this._caveClearedTime[text];
				bool flag = CampaignTime.Now.ToDays - campaignTime.ToDays < 28.0;
				if (!flag)
				{
					Settlement settlement = Settlement.Find(text);
					TrollCaveComponent trollCaveComponent = (TrollCaveComponent)settlement.SettlementComponent;
					trollCaveComponent.IsActive = true;
					this._caveClearedTime.Remove(text);
				}
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0007E6B0 File Offset: 0x0007C8B0
		public void SetCaveCleared(Settlement settlement)
		{
			TrollCaveComponent trollCaveComponent = settlement.SettlementComponent as TrollCaveComponent;
			bool flag = trollCaveComponent != null;
			if (flag)
			{
				trollCaveComponent.IsActive = false;
				this._caveClearedTime[settlement.StringId] = CampaignTime.Now;
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0007E6F4 File Offset: 0x0007C8F4
		public bool IsCaveOnCooldown(Settlement settlement)
		{
			bool flag = settlement == null;
			return !flag && this._caveClearedTime.ContainsKey(settlement.StringId);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0007E724 File Offset: 0x0007C924
		public int GetCooldownDaysRemaining(Settlement settlement)
		{
			CampaignTime campaignTime;
			bool flag = this._caveClearedTime.TryGetValue(settlement.StringId, out campaignTime);
			int num2;
			if (flag)
			{
				int num = (int)(CampaignTime.Now.ToDays - campaignTime.ToDays);
				num2 = 28 - num;
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0007E770 File Offset: 0x0007C970
		private void EnforceWarWithTrolls(CampaignGameStarter starter)
		{
			Clan clan = Clan.FindFirst((Clan x) => x.StringId == "troll_clan_1");
			bool flag = clan == null;
			if (!flag)
			{
				List<Kingdom> list = Kingdom.All.ToList<Kingdom>();
				List<Clan> list2 = Clan.NonBanditFactions.Where((Clan x) => x.StringId != "troll_clan_1").ToList<Clan>();
				foreach (Kingdom kingdom in list)
				{
					bool flag2 = !clan.IsAtWarWith(kingdom);
					if (flag2)
					{
						FactionManager.DeclareWar(clan, kingdom);
					}
				}
				foreach (Clan clan2 in list2)
				{
					bool flag3 = !clan.IsAtWarWith(clan2);
					if (flag3)
					{
						FactionManager.DeclareWar(clan, clan2);
					}
				}
			}
		}

		// Token: 0x040008DC RID: 2268
		private const string TrollClanId = "troll_clan_1";

		// Token: 0x040008DD RID: 2269
		private const int CooldownDays = 28;

		// Token: 0x040008DE RID: 2270
		[SaveableField(0)]
		private Dictionary<string, CampaignTime> _caveClearedTime = new Dictionary<string, CampaignTime>();
	}
}
