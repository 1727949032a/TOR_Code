using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace TOR_Core.Models
{
	// Token: 0x02000069 RID: 105
	public class TORAlleyModel : DefaultAlleyModel
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00013DA0 File Offset: 0x00011FA0
		private CharacterObject _thug
		{
			get
			{
				MobileParty mainParty = Campaign.Current.MainParty;
				CultureObject cultureObject;
				if (mainParty == null)
				{
					cultureObject = null;
				}
				else
				{
					Settlement currentSettlement = mainParty.CurrentSettlement;
					cultureObject = ((currentSettlement != null) ? currentSettlement.Culture : null);
				}
				CultureObject cultureObject2 = cultureObject;
				bool flag = cultureObject2 != null;
				if (flag)
				{
					bool flag2 = cultureObject2.StringId == "eonir" || cultureObject2.StringId == "battania";
					if (flag2)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_eo_thug");
					}
					bool flag3 = cultureObject2.StringId == "sturgia";
					if (flag3)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_thug");
					}
					bool flag4 = cultureObject2.StringId == "aserai";
					if (flag4)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_thug");
					}
				}
				return MBObjectManager.Instance.GetObject<CharacterObject>("gangster_1");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00013E80 File Offset: 0x00012080
		private CharacterObject _expertThug
		{
			get
			{
				MobileParty mainParty = Campaign.Current.MainParty;
				CultureObject cultureObject;
				if (mainParty == null)
				{
					cultureObject = null;
				}
				else
				{
					Settlement currentSettlement = mainParty.CurrentSettlement;
					cultureObject = ((currentSettlement != null) ? currentSettlement.Culture : null);
				}
				CultureObject cultureObject2 = cultureObject;
				bool flag = cultureObject2 != null;
				if (flag)
				{
					bool flag2 = cultureObject2.StringId == "eonir" || cultureObject2.StringId == "battania";
					if (flag2)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_eo_expert_thug");
					}
					bool flag3 = cultureObject2.StringId == "sturgia";
					if (flag3)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_expert_thug");
					}
					bool flag4 = cultureObject2.StringId == "aserai";
					if (flag4)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_expert_thug");
					}
				}
				return MBObjectManager.Instance.GetObject<CharacterObject>("gangster_2");
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00013F60 File Offset: 0x00012160
		private CharacterObject _masterThug
		{
			get
			{
				MobileParty mainParty = Campaign.Current.MainParty;
				CultureObject cultureObject;
				if (mainParty == null)
				{
					cultureObject = null;
				}
				else
				{
					Settlement currentSettlement = mainParty.CurrentSettlement;
					cultureObject = ((currentSettlement != null) ? currentSettlement.Culture : null);
				}
				CultureObject cultureObject2 = cultureObject;
				bool flag = cultureObject2 != null;
				if (flag)
				{
					bool flag2 = cultureObject2.StringId == "eonir" || cultureObject2.StringId == "battania";
					if (flag2)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_eo_master_thug");
					}
					bool flag3 = cultureObject2.StringId == "sturgia";
					if (flag3)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_dw_master_thug");
					}
					bool flag4 = cultureObject2.StringId == "aserai";
					if (flag4)
					{
						return MBObjectManager.Instance.GetObject<CharacterObject>("tor_gs_master_thug");
					}
				}
				return MBObjectManager.Instance.GetObject<CharacterObject>("gangster_2");
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00014040 File Offset: 0x00012240
		public override TroopRoster GetTroopsOfAIOwnedAlley(Alley alley)
		{
			return this.GetTroopsOfAlleyInternal(alley);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0001405C File Offset: 0x0001225C
		public override TroopRoster GetTroopsOfAlleyForBattleMission(Alley alley)
		{
			TroopRoster troopsOfAlleyInternal = this.GetTroopsOfAlleyInternal(alley);
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			foreach (TroopRosterElement troopRosterElement in troopsOfAlleyInternal.GetTroopRoster())
			{
				troopRoster.AddToCounts(troopRosterElement.Character, troopRosterElement.Number * 2, false, 0, 0, true, -1);
			}
			return troopRoster;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000140DC File Offset: 0x000122DC
		private TroopRoster GetTroopsOfAlleyInternal(Alley alley)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			Hero owner = alley.Owner;
			bool flag = (double)owner.Power <= 100.0;
			if (flag)
			{
				bool flag2 = (double)owner.RandomValue > 0.5;
				if (flag2)
				{
					troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
				}
				else
				{
					troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
					troopRoster.AddToCounts(this._masterThug, 1, false, 0, 0, true, -1);
				}
			}
			else
			{
				bool flag3 = (double)owner.Power <= 200.0;
				if (flag3)
				{
					bool flag4 = (double)owner.RandomValue > 0.5;
					if (flag4)
					{
						troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._expertThug, 1, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
					}
					else
					{
						troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._expertThug, 2, false, 0, 0, true, -1);
						troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
					}
				}
				else
				{
					bool flag5 = (double)owner.Power <= 300.0;
					if (flag5)
					{
						bool flag6 = (double)owner.RandomValue > 0.5;
						if (flag6)
						{
							troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 2, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 2, false, 0, 0, true, -1);
						}
						else
						{
							troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 3, false, 0, 0, true, -1);
						}
					}
					else
					{
						bool flag7 = (double)owner.RandomValue > 0.5;
						if (flag7)
						{
							troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 3, false, 0, 0, true, -1);
						}
						else
						{
							troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._expertThug, 4, false, 0, 0, true, -1);
							troopRoster.AddToCounts(this._masterThug, 4, false, 0, 0, true, -1);
						}
					}
				}
			}
			return troopRoster;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00014370 File Offset: 0x00012570
		public override TroopRoster GetTroopsToRecruitFromAlleyDependingOnAlleyRandom(Alley alley, float random)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			bool flag = (double)random >= 0.5;
			TroopRoster troopRoster2;
			if (flag)
			{
				troopRoster2 = troopRoster;
			}
			else
			{
				Clan clan = alley.Settlement.Owner.Clan;
				bool flag2 = (double)random > 0.30000001192092896;
				if (flag2)
				{
					troopRoster.AddToCounts(this._thug, 1, false, 0, 0, true, -1);
					troopRoster.AddToCounts(clan.BasicTroop, 1, false, 0, 0, true, -1);
				}
				else
				{
					bool flag3 = (double)random > 0.15000000596046448;
					if (flag3)
					{
						troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
						troopRoster.AddToCounts(clan.BasicTroop, 1, false, 0, 0, true, -1);
						troopRoster.AddToCounts(clan.BasicTroop.UpgradeTargets[0], 1, false, 0, 0, true, -1);
					}
					else
					{
						bool flag4 = (double)random > 0.05000000074505806;
						if (flag4)
						{
							troopRoster.AddToCounts(this._thug, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(clan.BasicTroop, 2, false, 0, 0, true, -1);
							troopRoster.AddToCounts(clan.BasicTroop.UpgradeTargets[0], 1, false, 0, 0, true, -1);
						}
						else
						{
							troopRoster.AddToCounts(this._thug, 2, false, 0, 0, true, -1);
							troopRoster.AddToCounts(clan.BasicTroop, 3, false, 0, 0, true, -1);
							troopRoster.AddToCounts(clan.BasicTroop.UpgradeTargets[0], 3, false, 0, 0, true, -1);
						}
					}
				}
				troopRoster2 = troopRoster;
			}
			return troopRoster2;
		}
	}
}
