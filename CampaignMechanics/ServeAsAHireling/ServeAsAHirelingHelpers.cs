using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.CharacterDevelopment;
using TOR_Core.CharacterDevelopment.CareerSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.ServeAsAHireling
{
	// Token: 0x020001CF RID: 463
	public static class ServeAsAHirelingHelpers
	{
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00089BF4 File Offset: 0x00087DF4
		public static void AddHirelingCustomResourceBenefits(Hero hero, ref ExplainedNumber number)
		{
			bool flag = hero != Hero.MainHero;
			if (!flag)
			{
				ServeAsAHirelingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
				bool flag2 = campaignBehavior == null;
				if (!flag2)
				{
					float durationInDays = campaignBehavior.DurationInDays;
					int manuallyFoughtBattles = campaignBehavior.ManuallyFoughtBattles;
					ExplainedNumber explainedNumber = default(ExplainedNumber);
					string stringId = hero.Culture.StringId;
					bool flag3 = stringId == "vlandia";
					if (flag3)
					{
						explainedNumber.Add(10f, null, null);
						explainedNumber.AddFactor(0.05f * (float)manuallyFoughtBattles, null);
						explainedNumber.AddFactor(-0.5f + durationInDays / 40f, null);
						number.Add(explainedNumber.ResultNumber, GameTexts.FindText("tor_custom_resource_bre_hireling", null), null);
					}
					else
					{
						bool flag4 = (stringId == "khuzait" || stringId == "mousillon") && (hero.IsNecromancer() || (hero.PartyBelongedTo != null && hero.PartyBelongedTo.HasNecromancer()));
						if (flag4)
						{
							number.Add(10f, GameTexts.FindText("tor_custom_resource_vc_mo_hireling", null), null);
						}
						else
						{
							bool flag5 = stringId == "eonir";
							if (flag5)
							{
								explainedNumber.Add(5f, null, null);
								explainedNumber.AddFactor(0.05f * (float)manuallyFoughtBattles, null);
								number.Add(explainedNumber.ResultNumber, GameTexts.FindText("tor_custom_resource_eo_hireling", null), null);
							}
							else
							{
								bool flag6 = stringId == "empire";
								if (flag6)
								{
									explainedNumber.Add(5f, null, null);
									explainedNumber.AddFactor(0.05f * (float)manuallyFoughtBattles, null);
									number.Add(explainedNumber.ResultNumber, GameTexts.FindText("tor_custom_resource_emp_hireling", null), null);
								}
								else
								{
									number.AddFactor(campaignBehavior.DurationInDays / 10f, null);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00089DD4 File Offset: 0x00087FD4
		public static void AddHirelingWage(Hero hero, ref ExplainedNumber number)
		{
			ServeAsAHirelingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<ServeAsAHirelingCampaignBehavior>();
			bool flag = campaignBehavior == null;
			if (!flag)
			{
				bool flag2 = hero.PartyBelongedTo == null;
				if (!flag2)
				{
					float durationInDays = campaignBehavior.DurationInDays;
					int manuallyFoughtBattles = campaignBehavior.ManuallyFoughtBattles;
					ExplainedNumber explainedNumber = new ExplainedNumber((float)(25 * hero.Level), false, null);
					string stringId = hero.Culture.StringId;
					bool flag3 = stringId == "empire" || stringId == "khuzait" || stringId == "eonir" || stringId == "sturgia";
					if (flag3)
					{
						explainedNumber.AddFactor(0.1f * (float)manuallyFoughtBattles, null);
						explainedNumber.AddFactor(-0.5f + durationInDays / 20f, null);
						bool flag4 = stringId == "khuzait";
						if (flag4)
						{
							explainedNumber.AddFactor(0.2f, null);
						}
					}
					bool flag5 = stringId == "vlandia";
					if (flag5)
					{
						explainedNumber.AddFactor(0.1f * (float)manuallyFoughtBattles, null);
						int num = (int)(ChivalryLevel.Noteworthy - hero.GetChivalryLevel());
						explainedNumber.AddFactor(-0.1f * (float)num, null);
					}
					explainedNumber.LimitMax(1000f, null);
					int num2 = hero.PartyBelongedTo.GetMemberHeroes().Count - 1;
					explainedNumber.AddFactor((float)num2, null);
					number.Add(explainedNumber.ResultNumber, GameTexts.FindText("tor_hireling_wage", null), null);
				}
			}
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00089F54 File Offset: 0x00088154
		public static bool HirelingServiceConditions()
		{
			Hero oneToOneConversationHero = Campaign.Current.ConversationManager.OneToOneConversationHero;
			TextObject textObject;
			bool flag = GameTexts.TryGetText("tor_hirelinglordexplain", out textObject, oneToOneConversationHero.Culture.StringId);
			if (flag)
			{
				GameTexts.SetVariable("HIRELING_EXPLAIN_TEXT", textObject);
			}
			else
			{
				TextObject textObject2 = GameTexts.FindText("tor_hirelinglordexplain", "default");
				GameTexts.SetVariable("HIRELING_EXPLAIN_TEXT", textObject2);
			}
			TextObject textObject3;
			bool flag2 = GameTexts.TryGetText("tor_hirelinglordresult", out textObject3, oneToOneConversationHero.Culture.StringId);
			if (flag2)
			{
				GameTexts.SetVariable("HIRELING_DECISION_TEXT", textObject3);
			}
			else
			{
				TextObject textObject4 = GameTexts.FindText("tor_hirelinglordresult", "default");
				GameTexts.SetVariable("HIRELING_DECISION_TEXT", textObject4);
			}
			bool isUnderMercenaryService = oneToOneConversationHero.Clan.IsUnderMercenaryService;
			bool flag3;
			if (isUnderMercenaryService)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = oneToOneConversationHero.Culture.StringId == Hero.MainHero.Culture.StringId;
				if (flag4)
				{
					flag3 = true;
				}
				else
				{
					bool flag5 = oneToOneConversationHero.Culture.StringId == "empire";
					if (flag5)
					{
						CareerObject career = Hero.MainHero.GetCareer();
						bool flag6 = Hero.MainHero.HasAttribute("Necromancer") || career == TORCareers.BlackGrailKnight;
						flag3 = !flag6;
					}
					else
					{
						bool flag7 = oneToOneConversationHero.Culture.StringId == "khuzait";
						if (flag7)
						{
							CareerObject career2 = Hero.MainHero.GetCareer();
							bool flag8 = career2 == TORCareers.GrailKnight || career2 == TORCareers.GrailDamsel;
							if (flag8)
							{
								flag3 = false;
							}
							else
							{
								bool flag9 = career2 == TORCareers.WitchHunter || career2 == TORCareers.WarriorPriest || career2 == TORCareers.WarriorPriestUlric || career2 == TORCareers.ImperialMagister;
								flag3 = !flag9;
							}
						}
						else
						{
							bool flag10 = oneToOneConversationHero.Culture.StringId == "vlandia";
							if (flag10)
							{
								bool flag11 = Hero.MainHero.Culture.StringId != "vlandia";
								flag3 = !flag11;
							}
							else
							{
								bool flag12 = oneToOneConversationHero.Culture.StringId == "mousillon";
								if (flag12)
								{
									bool flag13 = Hero.MainHero.Culture.StringId != "vlandia" || oneToOneConversationHero.GetRelation(Hero.MainHero) > 15;
									flag3 = flag13;
								}
								else
								{
									flag3 = false;
								}
							}
						}
					}
				}
			}
			return flag3;
		}
	}
}
