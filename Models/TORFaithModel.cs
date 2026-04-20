using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TOR_Core.CampaignMechanics.Religion;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Items;

namespace TOR_Core.Models
{
	// Token: 0x02000085 RID: 133
	public class TORFaithModel : GameModel
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x0001D4A4 File Offset: 0x0001B6A4
		public int CalculateBlessingDurationForParty(MobileParty party)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(72f, false, null);
			SkillHelper.AddSkillBonusForParty(TORSkillEffects.BlessingDuration, party, ref explainedNumber);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001D4DC File Offset: 0x0001B6DC
		public int CalculateSkillXpForPraying(Hero hero, int blessingDuration = 1)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(10f, false, null);
			bool flag = hero.PartyBelongedTo != null && hero.PartyBelongedTo.HasAnyActiveBlessing();
			if (flag)
			{
				MobilePartyExtendedInfo partyInfo = hero.PartyBelongedTo.GetPartyInfo();
				blessingDuration -= partyInfo.CurrentBlessingRemainingDuration;
			}
			explainedNumber.AddFactor((float)(blessingDuration - 1), null);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001D544 File Offset: 0x0001B744
		public int CalculateDevotionIncreaseForPraying(Hero hero)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(5f, false, null);
			PerkHelper.AddPerkBonusForCharacter(TORPerks.Faith.Devotee, hero.CharacterObject, false, ref explainedNumber, false);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001D584 File Offset: 0x0001B784
		public int CalculateCursedRegionDamagePerHour(MobileParty party)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			PerkHelper.AddPerkBonusForCharacter(TORPerks.Faith.Superstitious, party.LeaderHero.CharacterObject, true, ref explainedNumber, false);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001D5C8 File Offset: 0x0001B7C8
		public void AddBlessingToParty(MobileParty party, string cultID)
		{
			ReligionObject religionObject = ReligionObject.All.FirstOrDefault((ReligionObject x) => x.StringId == cultID);
			bool flag = religionObject == null;
			if (!flag)
			{
				this.AddBlessingToParty(party, religionObject);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001D610 File Offset: 0x0001B810
		public void AddBlessedWaterToMainParty(DevotionLevel level, int durationValue)
		{
			int num = 0;
			MobileParty mainParty = MobileParty.MainParty;
			MobilePartyExtendedInfo partyInfo = mainParty.GetPartyInfo();
			int num2 = durationValue;
			bool flag = partyInfo != null;
			if (flag)
			{
				num2 -= partyInfo.CurrentBlessingRemainingDuration;
			}
			bool flag2 = num2 <= 0;
			if (!flag2)
			{
				float num3 = (float)num2 / (float)(5 * CampaignTime.HoursInDay);
				switch (level)
				{
				case DevotionLevel.None:
					num = 0;
					break;
				case DevotionLevel.Follower:
					num = 1;
					break;
				case DevotionLevel.Devoted:
					num = 2;
					break;
				case DevotionLevel.Fanatic:
					num = 3;
					break;
				}
				ItemObject blessedWater = TorEnchantingIngredients.BlessedWater;
				int num4 = (int)((float)num * num3);
				bool flag3 = num4 > 0;
				if (flag3)
				{
					PartyBase.MainParty.MobileParty.ItemRoster.AddToCounts(blessedWater, num4);
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001D6C4 File Offset: 0x0001B8C4
		public void AddBlessingToParty(MobileParty party, ReligionObject religion)
		{
			bool flag = religion == null;
			if (!flag)
			{
				bool flag2 = party == null || !party.IsActive || !party.IsLordParty || party.LeaderHero == null;
				if (!flag2)
				{
					string stringId = religion.StringId;
					Hero leaderHero = party.LeaderHero;
					int num = this.CalculateBlessingDurationForParty(party);
					bool flag3 = party == MobileParty.MainParty && leaderHero == Hero.MainHero && !Hero.MainHero.IsPrisoner;
					if (flag3)
					{
						this.AddBlessedWaterToMainParty(leaderHero.GetDevotionLevelForReligion(religion), num);
						bool flag4 = stringId == "cult_of_sigmar" && leaderHero.HasCareerChoice("SigmarsProclaimerPassive4");
						if (flag4)
						{
							int num2 = (int)CampaignTime.Now.ToDays;
							bool flag5 = leaderHero.GetLastPrayerTime() <= num2 - 5;
							if (flag5)
							{
								CareerChoiceObject choice = TORCareerChoices.GetChoice("SigmarsProclaimerPassive4");
								bool flag6 = ((choice != null) ? choice.Passive : null) == null;
								if (flag6)
								{
									return;
								}
								foreach (Hero hero in party.GetMemberHeroes())
								{
									int num3 = (int)choice.Passive.EffectMagnitude;
									hero.Heal(num3, false);
								}
							}
						}
						bool flag7 = stringId == "cult_of_ulric" && leaderHero.HasCareerChoice("TeachingsOfTheWinterFatherPassive2");
						if (flag7)
						{
							int num4 = (int)CampaignTime.Now.ToDays;
							bool flag8 = leaderHero.GetLastPrayerTime() <= num4 - 5;
							if (flag8)
							{
								CareerChoiceObject choice2 = TORCareerChoices.GetChoice("TeachingsOfTheWinterFatherPassive2");
								bool flag9 = choice2 == null || choice2.Passive == null;
								if (flag9)
								{
									return;
								}
								Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
							}
						}
						bool flag10 = stringId == "cult_of_lady" && leaderHero.HasCareerChoice("TalesOfGilesPassive3");
						if (flag10)
						{
							TroopRoster memberRoster = party.MemberRoster;
							for (int i = 0; i < memberRoster.Count; i++)
							{
								CharacterObject characterAtIndex = memberRoster.GetCharacterAtIndex(i);
								bool flag11 = !characterAtIndex.IsRegular;
								if (!flag11)
								{
									int elementWoundedNumber = memberRoster.GetElementWoundedNumber(i);
									bool flag12 = elementWoundedNumber > 0;
									if (flag12)
									{
										memberRoster.AddToCountsAtIndex(i, 0, -elementWoundedNumber, 0, true);
									}
								}
							}
						}
					}
					MobilePartyExtendedInfo partyInfo = party.GetPartyInfo();
					int num5 = ((partyInfo != null) ? partyInfo.CurrentBlessingRemainingDuration : 0);
					int num6 = Math.Max(0, num - num5);
					float num7 = ((num > 0) ? ((float)num6 / (float)num) : 1f);
					int num8 = (int)Math.Ceiling((double)(5f * num7));
					bool flag13 = num8 > 0;
					if (flag13)
					{
						leaderHero.AddReligiousInfluence(religion, num8, true);
					}
					leaderHero.AddSkillXp(TORSkills.Faith, (float)this.CalculateSkillXpForPraying(leaderHero, num6));
					ExtendedInfoManager.Instance.AddBlessingToParty(party, stringId, num);
				}
			}
		}
	}
}
