using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TOR_Core.Extensions;

namespace TOR_Core.Models
{
	// Token: 0x02000089 RID: 137
	public class TORMobilePartyFoodConsumptionModel : DefaultMobilePartyFoodConsumptionModel
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x0001DC38 File Offset: 0x0001BE38
		public override ExplainedNumber CalculateDailyBaseFoodConsumptionf(MobileParty party, bool includeDescription = false)
		{
			int num = party.Party.NumberOfAllMembers;
			num = Math.Max(1, num);
			return new ExplainedNumber(-(float)num / (float)base.NumberOfMenOnMapToEatOneFood, includeDescription, null);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001DC70 File Offset: 0x0001BE70
		public override ExplainedNumber CalculateDailyFoodConsumptionf(MobileParty party, ExplainedNumber consumption)
		{
			bool flag = !Campaign.Current.Models.MobilePartyFoodConsumptionModel.DoesPartyConsumeFood(party);
			ExplainedNumber explainedNumber;
			if (flag)
			{
				explainedNumber = consumption;
			}
			else
			{
				base.CalculateDailyFoodConsumptionf(party, consumption);
				bool flag2 = party.Party.Culture.StringId == "khuzait" || party.Party.Culture.StringId == "mousillon";
				if (flag2)
				{
					int numberOfAllMembers = party.Party.NumberOfAllMembers;
					int num = party.Party.MemberRoster.Sum((TroopRosterElement item) => item.Character.IsUndead() ? item.Number : 0);
					double num2 = (double)num / (double)numberOfAllMembers;
					float num3 = (float)(-(float)(num2 * (double)consumption.ResultNumber));
					consumption.Add(num3, TORTextHelper.GetTextObject("tor_undead_food_saving_text", "Saving from undead troops", false), null);
				}
				bool flag3 = party != MobileParty.MainParty;
				if (flag3)
				{
					explainedNumber = consumption;
				}
				else
				{
					bool flag4 = Hero.MainHero == party.LeaderHero;
					if (flag4)
					{
						this.AddCareerSpecificFoodPerks(ref consumption, party);
					}
					bool flag5 = party.IsMainParty && party.Party.Culture.StringId == "aserai";
					if (flag5)
					{
						int num4 = party.Party.MemberRoster.Sum((TroopRosterElement item) => item.Number);
						bool flag6 = num4 > 0;
						if (flag6)
						{
							int num5 = party.Party.MemberRoster.Sum((TroopRosterElement item) => (item.Character.IsOrc() && item.Character.IsEliteTroop()) ? item.Number : 0);
							int num6 = party.Party.MemberRoster.Sum((TroopRosterElement item) => (item.Character.IsOrc() && !item.Character.IsEliteTroop()) ? item.Number : 0);
							int num7 = party.Party.MemberRoster.Sum((TroopRosterElement item) => item.Character.IsTroll() ? item.Number : 0);
							float num8 = consumption.ResultNumber / (float)num4;
							float num9 = (float)num6 * num8 * 0.5f;
							float num10 = (float)num5 * num8 * 2f;
							float num11 = (float)num7 * num8 * 7f;
							float num12 = num9 + num10 + num11;
							bool flag7 = num12 != 0f;
							if (flag7)
							{
								consumption.Add(num12, TORTextHelper.GetTextObject("tor_greenskin_appetite", "Greenskin appetite", false), null);
							}
						}
					}
					bool flag8 = party.LeaderHero == Hero.MainHero && Hero.MainHero.Culture.StringId == "aserai";
					if (flag8)
					{
						bool flag9 = Hero.MainHero.HasAttribute("Waaagh0");
						if (flag9)
						{
							consumption.AddFactor(-0.6f, TORTextHelper.GetTextObject("tor_greenskin_internal_fightin_text", "Internal Fightin'", false));
						}
						else
						{
							bool flag10 = Hero.MainHero.HasAttribute("Waaagh1");
							if (flag10)
							{
								consumption.AddFactor(-0.3f, TORTextHelper.GetTextObject("tor_greenskin_petty_squabblin_text", "Petty Squabblin'", false));
							}
							else
							{
								bool flag11 = Hero.MainHero.HasAttribute("Waaagh2");
								if (flag11)
								{
									consumption.AddFactor(0.25f, TORTextHelper.GetTextObject("tor_greenskin_ere_we_go_text", "'Ere We Go!", false));
								}
								else
								{
									bool flag12 = Hero.MainHero.HasAttribute("Waaagh3");
									if (flag12)
									{
										consumption.AddFactor(1f, TORTextHelper.GetTextObject("tor_greenskin_waaagh_text", "WAAAGH!!!!", false));
									}
								}
							}
						}
					}
					consumption.LimitMax(-0.01f, null);
					explainedNumber = consumption;
				}
			}
			return explainedNumber;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001E024 File Offset: 0x0001C224
		private void AddCareerSpecificFoodPerks(ref ExplainedNumber values, MobileParty party)
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001E028 File Offset: 0x0001C228
		public override bool DoesPartyConsumeFood(MobileParty mobileParty)
		{
			bool flag = base.DoesPartyConsumeFood(mobileParty);
			bool flag2 = mobileParty.IsRaidingParty();
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				IFaction mapFaction = mobileParty.Party.MapFaction;
				bool flag4 = ((mapFaction != null) ? mapFaction.Culture.StringId : null) == "chaos_culture";
				if (flag4)
				{
					flag3 = false;
				}
				else
				{
					IFaction mapFaction2 = mobileParty.Party.MapFaction;
					bool flag5 = ((mapFaction2 != null) ? mapFaction2.Culture.StringId : null) == "aserai" && (mobileParty.Party.MapFaction.StringId == "black_pit" || mobileParty.Party.MapFaction.StringId == "reavaz");
					if (flag5)
					{
						flag3 = false;
					}
					else
					{
						bool isCurrentlyUsedByAQuest = mobileParty.IsCurrentlyUsedByAQuest;
						if (isCurrentlyUsedByAQuest)
						{
							flag3 = false;
						}
						else
						{
							bool flag6 = MobileParty.MainParty == mobileParty && Hero.MainHero.IsEnlisted();
							flag3 = !flag6 && flag;
						}
					}
				}
			}
			return flag3;
		}
	}
}
