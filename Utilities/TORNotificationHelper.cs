using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TOR_Core.Extensions;
using TOR_Core.Models;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004E RID: 78
	public static class TORNotificationHelper
	{
		// Token: 0x060001AD RID: 429 RVA: 0x00008570 File Offset: 0x00006770
		public static bool IsPartyRelevantToPlayer(PartyBase partyBase)
		{
			bool flag = partyBase != null && PartyBase.MainParty != null;
			if (flag)
			{
				float num = partyBase.Position.Distance(PartyBase.MainParty.Position);
				bool flag2 = num <= 75f;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000085C8 File Offset: 0x000067C8
		public static bool IsHeroRelevantToPlayer(Hero hero)
		{
			bool flag = hero == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = hero == Hero.MainHero;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = hero.Clan == Clan.PlayerClan;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						Clan clan = hero.Clan;
						bool flag5 = ((clan != null) ? clan.Kingdom : null) != null;
						if (flag5)
						{
							Kingdom kingdom = hero.Clan.Kingdom;
							Clan playerClan = Clan.PlayerClan;
							bool flag6 = kingdom == ((playerClan != null) ? playerClan.Kingdom : null);
							if (flag6)
							{
								return true;
							}
							bool flag7 = TORNotificationHelper.IsKingdomRelevantToPlayer(hero.Clan.Kingdom);
							if (flag7)
							{
								return true;
							}
						}
						bool flag8 = hero.PartyBelongedTo != null;
						if (flag8)
						{
							bool flag9 = TORNotificationHelper.IsPartyRelevantToPlayer(hero.PartyBelongedTo.Party);
							if (flag9)
							{
								return true;
							}
						}
						flag2 = false;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000086A0 File Offset: 0x000068A0
		public static bool IsKingdomRelevantToPlayer(Kingdom kingdom)
		{
			bool flag = kingdom == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Clan playerClan = Clan.PlayerClan;
				Kingdom kingdom2 = ((playerClan != null) ? playerClan.Kingdom : null);
				bool flag3 = kingdom2 == null;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = kingdom == kingdom2;
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						float kingdomDistance = DiplomacyHelpers.GetKingdomDistance(kingdom, kingdom2);
						bool flag5 = kingdomDistance <= 75f;
						if (flag5)
						{
							flag2 = true;
						}
						else
						{
							bool flag6 = kingdom2.IsAtWarWith(kingdom);
							if (flag6)
							{
								flag2 = true;
							}
							else
							{
								bool flag7 = kingdom2.IsAllyWith(kingdom);
								if (flag7)
								{
									flag2 = true;
								}
								else
								{
									bool flag8 = kingdom2.HasTradeAgreementWith(kingdom);
									flag2 = flag8;
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008740 File Offset: 0x00006940
		public static bool AreKingdomsRelevantToPlayer(params Kingdom[] kingdoms)
		{
			Func<Kingdom, bool> func;
			if ((func = TORNotificationHelper.<>O.<0>__IsKingdomRelevantToPlayer) == null)
			{
				func = (TORNotificationHelper.<>O.<0>__IsKingdomRelevantToPlayer = new Func<Kingdom, bool>(TORNotificationHelper.IsKingdomRelevantToPlayer));
			}
			return kingdoms.Any(func);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00008774 File Offset: 0x00006974
		public static bool IsFactionRelevantToPlayer(IFaction faction)
		{
			bool flag = faction == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = faction == Clan.PlayerClan;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					Clan playerClan = Clan.PlayerClan;
					bool flag4 = faction == ((playerClan != null) ? playerClan.Kingdom : null);
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						Kingdom kingdom = faction as Kingdom;
						bool flag5 = kingdom != null;
						if (flag5)
						{
							flag2 = TORNotificationHelper.IsKingdomRelevantToPlayer(kingdom);
						}
						else
						{
							Clan clan = faction as Clan;
							bool flag6 = clan != null;
							flag2 = flag6 && clan.Kingdom != null && TORNotificationHelper.IsKingdomRelevantToPlayer(clan.Kingdom);
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x04000096 RID: 150
		private const float MaxRelevantDistance = 75f;

		// Token: 0x02000344 RID: 836
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000EF2 RID: 3826
			public static Func<Kingdom, bool> <0>__IsKingdomRelevantToPlayer;
		}
	}
}
