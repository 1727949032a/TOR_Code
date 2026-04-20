using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.CampaignMechanics.RaidingParties;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Models;
using TOR_Core.Utilities;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017E RID: 382
	public static class MobilePartyExtensions
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x0006B52C File Offset: 0x0006972C
		public static bool IsRaidingParty(this MobileParty party)
		{
			return party.PartyComponent is IRaidingParty;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0006B54C File Offset: 0x0006974C
		public static MobilePartyExtendedInfo GetPartyInfo(this MobileParty party)
		{
			return ExtendedInfoManager.Instance.GetPartyInfoFor(party.StringId);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0006B570 File Offset: 0x00069770
		public static void AddBlessingToParty(this MobileParty party, string blessingId)
		{
			TORFaithModel faithModel = Campaign.Current.Models.GetFaithModel();
			if (faithModel != null)
			{
				faithModel.AddBlessingToParty(party, blessingId);
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0006B59C File Offset: 0x0006979C
		public static bool HasAnyActiveBlessing(this MobileParty party)
		{
			MobilePartyExtendedInfo partyInfo = party.GetPartyInfo();
			return partyInfo != null && partyInfo.CurrentBlessingRemainingDuration > 0 && !string.IsNullOrWhiteSpace(partyInfo.CurrentBlessingStringId);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0006B5D4 File Offset: 0x000697D4
		public static bool HasBlessing(this MobileParty party, string id)
		{
			MobilePartyExtendedInfo partyInfo = party.GetPartyInfo();
			return partyInfo != null && partyInfo.CurrentBlessingStringId == id && partyInfo.CurrentBlessingRemainingDuration > 0;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0006B60C File Offset: 0x0006980C
		public static bool IsNearASettlement(this MobileParty party, float threshold = 1.5f)
		{
			return TORCommon.FindSettlementsAroundPosition(party.Position.ToVec2(), threshold, null).Count > 0;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0006B63C File Offset: 0x0006983C
		public static bool IsAffectedByCurse(this MobileParty party)
		{
			bool flag = !party.IsLordParty;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool isMainParty = party.IsMainParty;
				if (isMainParty)
				{
					bool flag3 = party.LeaderHero.IsEnlisted();
					if (flag3)
					{
						return false;
					}
				}
				Hero leaderHero = party.LeaderHero;
				string text;
				if (leaderHero == null)
				{
					text = null;
				}
				else
				{
					CultureObject culture = leaderHero.Culture;
					text = ((culture != null) ? culture.StringId : null);
				}
				bool flag4;
				if (!(text == "mousillon"))
				{
					Hero leaderHero2 = party.LeaderHero;
					string text2;
					if (leaderHero2 == null)
					{
						text2 = null;
					}
					else
					{
						CultureObject culture2 = leaderHero2.Culture;
						text2 = ((culture2 != null) ? culture2.StringId : null);
					}
					flag4 = text2 == "khuzait";
				}
				else
				{
					flag4 = true;
				}
				bool flag5 = flag4;
				if (flag5)
				{
					flag2 = false;
				}
				else
				{
					Settlement settlement = TORCommon.FindNearestSettlement(party, 25f, (Settlement x) => x.SettlementComponent is CursedSiteComponent);
					bool flag6 = settlement == null;
					if (flag6)
					{
						flag2 = false;
					}
					else
					{
						CursedSiteComponent cursedSiteComponent = settlement.SettlementComponent as CursedSiteComponent;
						bool flag7 = cursedSiteComponent == null;
						if (flag7)
						{
							flag2 = false;
						}
						else
						{
							Hero leaderHero3 = party.LeaderHero;
							bool flag8 = ((leaderHero3 != null) ? leaderHero3.GetDominantReligion() : null) == cursedSiteComponent.Religion;
							flag2 = !flag8;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0006B764 File Offset: 0x00069964
		public static List<ItemRosterElement> GetArtilleryItems(this MobileParty party)
		{
			return party.ItemRoster.Where((ItemRosterElement x) => x.EquipmentElement.Item.StringId.Contains("artillery")).ToList<ItemRosterElement>().ToList<ItemRosterElement>();
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0006B7AC File Offset: 0x000699AC
		public static int GetMaxNumberOfArtillery(this MobileParty party)
		{
			bool flag = party == MobileParty.MainParty;
			int num;
			if (flag)
			{
				bool flag2 = party.LeaderHero != null && !Hero.MainHero.IsPrisoner;
				if (flag2)
				{
					List<Hero> memberHeroes = party.GetMemberHeroes();
					Hero hero = memberHeroes.MaxBy((Hero x) => x.GetSkillValue(DefaultSkills.Engineering));
					int skillValue = hero.GetSkillValue(DefaultSkills.Engineering);
					num = (int)Math.Truncate(skillValue / 50m);
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				bool isLordParty = party.IsLordParty;
				if (isLordParty)
				{
					num = 3;
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0006B860 File Offset: 0x00069A60
		public static List<Hero> GetMemberHeroes(this MobileParty party)
		{
			List<Hero> list = new List<Hero>();
			MBList<TroopRosterElement> mblist;
			if (party == null)
			{
				mblist = null;
			}
			else
			{
				TroopRoster memberRoster = party.MemberRoster;
				mblist = ((memberRoster != null) ? memberRoster.GetTroopRoster() : null);
			}
			MBList<TroopRosterElement> mblist2 = mblist;
			bool flag = mblist2 != null;
			if (flag)
			{
				foreach (TroopRosterElement troopRosterElement in mblist2)
				{
					CharacterObject character = troopRosterElement.Character;
					bool flag2 = ((character != null) ? character.HeroObject : null) != null;
					if (flag2)
					{
						list.Add(troopRosterElement.Character.HeroObject);
					}
				}
			}
			return list;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0006B910 File Offset: 0x00069B10
		public static bool HasSpellCasterMember(this MobileParty party)
		{
			return party.GetMemberHeroes().Any((Hero x) => x.IsSpellCaster());
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0006B94C File Offset: 0x00069B4C
		public static List<Hero> GetSpellCasterMemberHeroes(this MobileParty party)
		{
			return (from x in party.GetMemberHeroes()
				where x.IsSpellCaster()
				select x).ToList<Hero>();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0006B990 File Offset: 0x00069B90
		public static int GetHighestSkillValue(this MobileParty party, SkillObject skill)
		{
			int num = 0;
			foreach (Hero hero in party.GetMemberHeroes())
			{
				int skillValue = hero.GetSkillValue(skill);
				bool flag = skillValue > num;
				if (flag)
				{
					num = skillValue;
				}
			}
			return num;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0006BA00 File Offset: 0x00069C00
		public static int GetHighestAttributeValue(this MobileParty party, CharacterAttribute attribute)
		{
			int num = 0;
			foreach (Hero hero in party.GetMemberHeroes())
			{
				int attributeValue = hero.GetAttributeValue(attribute);
				bool flag = attributeValue > num;
				if (flag)
				{
					num = attributeValue;
				}
			}
			return num;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0006BA70 File Offset: 0x00069C70
		public static bool HasVampire(this MobileParty party)
		{
			foreach (Hero hero in party.GetMemberHeroes())
			{
				bool flag = hero.IsVampire();
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0006BAD4 File Offset: 0x00069CD4
		public static bool HasNecromancer(this MobileParty party)
		{
			foreach (Hero hero in party.GetMemberHeroes())
			{
				bool flag = hero.IsNecromancer();
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0006BB38 File Offset: 0x00069D38
		public static bool HasSpellcaster(this MobileParty party)
		{
			foreach (Hero hero in party.GetMemberHeroes())
			{
				bool flag = hero.IsSpellCaster();
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0006BB9C File Offset: 0x00069D9C
		public static bool HasKnownLore(this MobileParty party, string lorename)
		{
			foreach (Hero hero in party.GetMemberHeroes())
			{
				bool flag = hero.HasKnownLore(lorename);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0006BC04 File Offset: 0x00069E04
		public static bool HasAnvilOfDoom(this MobileParty party)
		{
			ItemRoster itemRoster = party.ItemRoster;
			return itemRoster.Any((ItemRosterElement elem) => elem.EquipmentElement.Item.StringId == "tor_dw_anvil_of_doom");
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0006BC4C File Offset: 0x00069E4C
		public static bool InElfForest(this MobileParty party)
		{
			return party.InAthelLoren() || party.InLaurelorn();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0006BC7C File Offset: 0x00069E7C
		public static bool InAthelLoren(this MobileParty party)
		{
			CampaignVec2 position = party.Position;
			Vec2 vec = new Vec2(1209.99f, 916.42f);
			Vec2 vec2 = new Vec2(1207.75f, 796.74f);
			return (double)position.DistanceSquared(vec) < 4384.25 || (double)position.DistanceSquared(vec2) < 5482.29;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0006BCF0 File Offset: 0x00069EF0
		public static bool InLaurelorn(this MobileParty party)
		{
			CampaignVec2 position = party.Position;
			Vec2 vec = new Vec2(1259.6f, 1317.35f);
			return (double)position.DistanceSquared(vec) < 1877.1218;
		}
	}
}
