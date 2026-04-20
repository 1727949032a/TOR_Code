using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001AC RID: 428
	public class TORSpecialSettlementBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000CA7 RID: 3239 RVA: 0x00077BF0 File Offset: 0x00075DF0
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.ExtraFood));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.AfterNewGameStart));
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00077C24 File Offset: 0x00075E24
		public void ExtraFood(Settlement settlement)
		{
			bool flag = settlement.Owner == null;
			if (!flag)
			{
				bool flag2 = !settlement.Owner.Clan.IsCastleFaction();
				if (!flag2)
				{
					bool flag3 = settlement.IsBloodKeep() || settlement.StringId == "castle_BK2";
					if (flag3)
					{
						foreach (MobileParty mobileParty in settlement.Parties)
						{
							bool flag4 = settlement.MapFaction == mobileParty.MapFaction && settlement.Owner.Clan.IsCastleFaction();
							if (flag4)
							{
								bool flag5 = mobileParty.ItemRoster.TotalFood < 5;
								if (flag5)
								{
									mobileParty.ItemRoster.AddToCounts(DefaultItems.Meat, 25);
									mobileParty.ItemRoster.AddToCounts(DefaultItems.Grain, 25);
								}
							}
						}
						bool flag6 = settlement.ItemRoster.TotalFood < 500;
						if (flag6)
						{
							settlement.ItemRoster.AddToCounts(DefaultItems.Meat, 100);
							settlement.ItemRoster.AddToCounts(DefaultItems.Grain, 100);
						}
					}
				}
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00077D74 File Offset: 0x00075F74
		private void AfterNewGameStart(CampaignGameStarter starter, int index)
		{
			bool flag = index != 99;
			if (!flag)
			{
				this.BonusGarrision();
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00077D98 File Offset: 0x00075F98
		private void BonusGarrision()
		{
			Settlement settlement = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.IsBloodKeep());
			bool flag = settlement != null && settlement.Owner.IsVampire();
			if (flag)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>("tor_bd_blooddragon_templar");
				settlement.MilitiaPartyComponent.Party.AddMember(@object, 500, 0);
				settlement.SetGarrisonWagePaymentLimit(800000);
			}
			Settlement settlement2 = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.StringId == "town_MS1");
			bool flag2 = settlement2 != null;
			if (flag2)
			{
				CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_crypt_guard");
				settlement2.MilitiaPartyComponent.Party.AddMember(object2, 500, 0);
			}
			Settlement settlement3 = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.StringId == "castle_BK2");
			bool flag3 = settlement3 != null;
			if (flag3)
			{
				CharacterObject object3 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_chaos_nurgle_warrior");
				settlement3.MilitiaPartyComponent.Party.AddMember(object3, 500, 0);
			}
			Settlement settlement4 = Campaign.Current.Settlements.FirstOrDefault((Settlement x) => x.StringId == "castle_MT1");
			bool flag4 = settlement4 != null;
			if (flag4)
			{
				CharacterObject object4 = MBObjectManager.Instance.GetObject<CharacterObject>("tor_vc_cairn_wraith");
				settlement4.MilitiaPartyComponent.Party.AddMember(object4, 100, 0);
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00077F50 File Offset: 0x00076150
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
