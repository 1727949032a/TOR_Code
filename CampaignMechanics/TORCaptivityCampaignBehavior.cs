using System;
using System.Linq;
using Helpers;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.Utilities;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A6 RID: 422
	public class TORCaptivityCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000C73 RID: 3187 RVA: 0x000759FF File Offset: 0x00073BFF
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnDailyTick));
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00075A1C File Offset: 0x00073C1C
		private void OnDailyTick(Hero hero)
		{
			bool flag;
			if (hero.IsPrisoner && hero.PartyBelongedToAsPrisoner != null && hero != Hero.MainHero && hero.PartyBelongedToAsPrisoner.Owner != null && hero.PartyBelongedToAsPrisoner.Owner.Clan != Clan.PlayerClan)
			{
				CampaignTime captivityStartTime = hero.CaptivityStartTime;
				flag = hero.IsLord;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				CampaignTime now = CampaignTime.Now;
				bool flag3 = (now - hero.CaptivityStartTime).ToDays > (double)this._maximumDaysInCaptivity;
				if (flag3)
				{
					EndCaptivityAction.ApplyByEscape(hero, null, true);
				}
			}
			bool flag4 = !hero.IsPrisoner && hero.IsLord && hero.GovernorOf == null && hero.PartyBelongedTo == null && hero.PartyBelongedToAsPrisoner == null && hero.CanLeadParty() && hero.IsAlive && hero.LastKnownClosestSettlement != null && hero.IsActive && hero.Age > (float)Campaign.Current.Models.AgeModel.HeroComesOfAge;
			if (flag4)
			{
				MobileParty mobileParty;
				bool flag5 = this.TryFindMatchingLordParty(hero, out mobileParty);
				if (flag5)
				{
					bool flag6 = mobileParty.LeaderHero == null;
					if (flag6)
					{
						bool flag7 = mobileParty.MemberRoster.Contains(hero.CharacterObject);
						if (flag7)
						{
							TORCommon.Log("Captivity Behavior : Lord's party contained themself despite not being the leader hero : " + hero.Name.ToString(), LogLevel.Info);
							mobileParty.ChangePartyLeader(hero);
							return;
						}
						TORCommon.Log("Captivity Behavior : Lord's party existed, but the lord wasn't in it : " + hero.Name.ToString(), LogLevel.Info);
						mobileParty.MemberRoster.AddToCounts(hero.CharacterObject, 1, true, 0, 0, true, -1);
						mobileParty.ChangePartyLeader(hero);
						return;
					}
				}
				MobilePartyHelper.SpawnLordParty(hero, hero.LastKnownClosestSettlement);
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00075BE0 File Offset: 0x00073DE0
		private bool TryFindMatchingLordParty(Hero hero, out MobileParty party)
		{
			party = MobileParty.AllLordParties.FirstOrDefault((MobileParty x) => x.StringId == hero.CharacterObject.StringId + "_party_1");
			return party != null;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00075C1C File Offset: 0x00073E1C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000899 RID: 2201
		private readonly float _maximumDaysInCaptivity = 10f;
	}
}
