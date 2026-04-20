using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TOR_Core.CampaignMechanics.Menagery;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001F2 RID: 498
	public class OathGoldHelper
	{
		// Token: 0x06000FEA RID: 4074 RVA: 0x00091D2C File Offset: 0x0008FF2C
		public static List<TooltipProperty> GetOathGoldInfo()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			OathGoldBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<OathGoldBehavior>();
			bool flag = campaignBehavior == null;
			List<TooltipProperty> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				double lastVisitAtTown = campaignBehavior.LastVisitAtTown;
				int expeditionMaximum = campaignBehavior.ExpeditionMaximum;
				int currentExpeditions = campaignBehavior.CurrentExpeditions;
				OathRespectLevel oathGoldForGuildRespect = OathGoldHelper.GetOathGoldForGuildRespect(campaignBehavior.EngineerGuildReputation);
				OathRespectLevel oathGoldForGuildRespect2 = OathGoldHelper.GetOathGoldForGuildRespect(campaignBehavior.WarriorsGuildReputation);
				OathRespectLevel oathGoldForGuildRespect3 = OathGoldHelper.GetOathGoldForGuildRespect(campaignBehavior.RuneSmithReputation);
				OathRespectLevel oathGoldForGuildRespect4 = OathGoldHelper.GetOathGoldForGuildRespect(campaignBehavior.GemcuttersAndMinersReputation);
				OathRespectLevel oathGoldForGuildRespect5 = OathGoldHelper.GetOathGoldForGuildRespect(campaignBehavior.BrewersGuildReputation);
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				string text = ((int)lastVisitAtTown).ToString() + " days";
				bool flag2 = lastVisitAtTown / (double)CampaignTime.DaysInWeek > 2.0;
				if (flag2)
				{
					text = ">2 weeks ago";
				}
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_oathgold", "time_since_visit", "Time since last benefits provided", false), text, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{ENGINEERS_GUILD_ICON} " + TORTextHelper.GetText("tor_dw_engineer_benefit", "title", "Engineers", false), null).ToString(), new Func<string>(oathGoldForGuildRespect.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_engineer_benefit", "description", "Access to ranged weapons and artillery, reduce gunmen and Irondrake upgrade costs.", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num = 0;
				bool flag3 = Hero.MainHero.HasAttribute("DwarfEngineersIII");
				if (flag3)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_engineer_benefit", "arsenal", "Entire arsenal", false), " ", 0, true, TooltipProperty.TooltipPropertyFlags.None));
					num = 25;
				}
				else
				{
					bool flag4 = Hero.MainHero.HasAttribute("DwarfEngineersII");
					if (flag4)
					{
						list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_engineer_benefit", "artillery", "Guns and artillery", false), " ", 0, true, TooltipProperty.TooltipPropertyFlags.None));
						num = 15;
					}
					else
					{
						bool flag5 = Hero.MainHero.HasAttribute("DwarfEngineersI");
						if (flag5)
						{
							list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_engineer_benefit", "guns", "Guns", false), " ", 0, true, TooltipProperty.TooltipPropertyFlags.None));
						}
					}
				}
				bool flag6 = num > 0;
				if (flag6)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_engineer_benefit", "upkeep_reduction", "Upkeep reduction for gun troops", false), "-" + num.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{RUNESMITHS_GUILD_ICON} " + TORTextHelper.GetText("tor_dw_runesmith_benefit", "title", "Runesmiths.", false), null).ToString(), new Func<string>(oathGoldForGuildRespect3.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_runesmith_benefit", "description", "Access to melee weapons and Runecraft, reduce Ironbreaker upgrade costs.", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num2 = 0;
				bool flag7 = Hero.MainHero.HasAttribute("RuneSmithIII");
				if (flag7)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_runesmith_benefit", "anvil", "Artefact", false), " ", 0, true, TooltipProperty.TooltipPropertyFlags.None));
					num2 = 20;
				}
				else
				{
					bool flag8 = Hero.MainHero.HasAttribute("RuneSmithII");
					if (flag8)
					{
						list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_runesmith_benefit", "equipment2", "Weapons and armors", false), " ", 0, false, TooltipProperty.TooltipPropertyFlags.None));
						num2 = 10;
					}
					else
					{
						bool flag9 = Hero.MainHero.HasAttribute("RuneSmithI");
						if (flag9)
						{
							list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_runesmith_benefit", "equipment1", "Weapons", false), " ", 0, true, TooltipProperty.TooltipPropertyFlags.None));
						}
					}
				}
				bool flag10 = num2 > 0;
				if (flag10)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_runesmith_benefit", "upgradecost", "Ironbreaker upgrade cost reduction.", false), "-" + num2.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{MINERS_GUILD_ICON} " + TORTextHelper.GetText("tor_dw_miners_benefit", "title", "Mining and Expeditions Guild", false), null).ToString(), new Func<string>(oathGoldForGuildRespect4.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_miners_benefit", "description", "Receive raw materials, increase mining production, launch expeditions.", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num3 = 0;
				bool flag11 = Hero.MainHero.HasAttribute("DwarfMinersIII");
				if (flag11)
				{
					num3 = 25;
				}
				else
				{
					bool flag12 = Hero.MainHero.HasAttribute("DwarfMinersII");
					if (flag12)
					{
						num3 = 10;
					}
					else
					{
						bool flag13 = Hero.MainHero.HasAttribute("DwarfMinersI");
						if (flag13)
						{
						}
					}
				}
				bool flag14 = expeditionMaximum > 0;
				if (flag14)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_miners_benefit", "expeditions", "Expeditions ", false), currentExpeditions.ToString() + "/" + expeditionMaximum.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag15 = num3 > 0;
				if (flag15)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_miners_benefit", "mine_productivity", "Global productivity of mines", false), "+" + num3.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{BREWERS_GUILD_ICON} " + TORTextHelper.GetText("tor_dw_brewers_benefit", "title", "Brewers", false), null).ToString(), new Func<string>(oathGoldForGuildRespect5.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_brewers_benefit", "description", "Receive supplies, increase food production and spotting range near Dwarf holds, boost Rangers.", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				string text2 = "";
				bool flag16 = Hero.MainHero.HasAttribute("DwarfBrewersIII");
				if (flag16)
				{
					text2 = "Medium";
					num6 = 30;
					num5 = 50;
					num4 = 2;
				}
				else
				{
					bool flag17 = Hero.MainHero.HasAttribute("DwarfBrewersII");
					if (flag17)
					{
						text2 = "Medium";
						num6 = 20;
						num5 = 25;
						num4 = 1;
					}
					else
					{
						bool flag18 = Hero.MainHero.HasAttribute("DwarfBrewersI");
						if (flag18)
						{
							text2 = "Small";
							num6 = 10;
							num5 = 10;
						}
					}
				}
				bool flag19 = text2.Length > 0;
				if (flag19)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_brewers_benefit", "supplies", "Biweekly supplies", false), text2, 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag20 = num5 > 0;
				if (flag20)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_brewers_benefit", "foodbonus", "Food Production in Dwarf Karak", false), "+" + num5.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag21 = num4 > 0;
				if (flag21)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_brewers_benefit", "loyalty", "Global Karak Loyality", false), "+" + num4.ToString(), 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag22 = num6 > 0;
				if (flag22)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_brewers_benefit", "sightbonus", "Extra sight close to Dwarf settlements", false), "+" + num6.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{WARRIORS_GUILD_ICON} " + TORTextHelper.GetText("tor_dw_oathgold_warrior_benefit", "title", "Warriors", false), null).ToString(), new Func<string>(oathGoldForGuildRespect2.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_oathgold_warrior_benefit", "description", "Reduce upgrade costs of melee troops, increase Oathgold gains, boost militias.", false), "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num7 = 0;
				float num8 = 0f;
				int num9 = 0;
				bool flag23 = Hero.MainHero.HasAttribute("DwarfWarriorIII");
				if (flag23)
				{
					num7 = 30;
					num8 = 3f;
					num9 = 4;
				}
				else
				{
					bool flag24 = Hero.MainHero.HasAttribute("DwarfWarriorII");
					if (flag24)
					{
						num7 = 20;
						num8 = 2f;
						num9 = 2;
					}
					else
					{
						bool flag25 = Hero.MainHero.HasAttribute("DwarfWarriorI");
						if (flag25)
						{
							num7 = 10;
							num8 = 1.5f;
						}
					}
				}
				bool flag26 = num7 > 0;
				if (flag26)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_oathgold_warriorguild_benefit", "upgradecost", "Upgrade cost reduction for Slayers, Warriors and Longbeard", false), "+" + num7.ToString() + "%", 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag27 = num8 > 0f;
				if (flag27)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_oathgold_warriorguild_benefit", "oathgoldgain", "Battle and tournament Oathgold gain", false), "+" + num8.ToString(), 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				bool flag28 = num9 > 0;
				if (flag28)
				{
					list.Add(new TooltipProperty(TORTextHelper.GetText("tor_dw_oathgold_warriorguild_benefit", "militiabonus", "Additional Militia", false), "+" + num9.ToString(), 0, true, TooltipProperty.TooltipPropertyFlags.None));
				}
				list.Add(new TooltipProperty("", " ", 0, false, TooltipProperty.TooltipPropertyFlags.Cost));
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000927C0 File Offset: 0x000909C0
		public static OathRespectLevel GetOathGoldForGuildRespect(int respect)
		{
			if (!true)
			{
			}
			OathRespectLevel oathRespectLevel;
			if (respect >= 1000)
			{
				if (respect < 2000)
				{
					oathRespectLevel = OathRespectLevel.Reliable;
				}
				else
				{
					oathRespectLevel = OathRespectLevel.Respected;
				}
			}
			else if (respect < 500)
			{
				oathRespectLevel = OathRespectLevel.Unknown;
			}
			else
			{
				oathRespectLevel = OathRespectLevel.Trustworthy;
			}
			if (!true)
			{
			}
			return oathRespectLevel;
		}
	}
}
