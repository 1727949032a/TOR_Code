using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001EB RID: 491
	public static class ChivalryHelper
	{
		// Token: 0x06000FA6 RID: 4006 RVA: 0x0008EBB0 File Offset: 0x0008CDB0
		public static ChivalryLevel GetChivalryLevelForResource(float level)
		{
			ChivalryLevel chivalryLevel;
			if (level < 2000f)
			{
				if (level < 1500f)
				{
					if (level < 1000f)
					{
						if (level < 750f)
						{
							if (level < 500f)
							{
								if (level < 250f)
								{
									chivalryLevel = ChivalryLevel.Unknightly;
								}
								else
								{
									chivalryLevel = ChivalryLevel.Uninspiring;
								}
							}
							else
							{
								chivalryLevel = ChivalryLevel.Sincere;
							}
						}
						else
						{
							chivalryLevel = ChivalryLevel.Noteworthy;
						}
					}
					else
					{
						chivalryLevel = ChivalryLevel.PureHearted;
					}
				}
				else
				{
					chivalryLevel = ChivalryLevel.Honourable;
				}
			}
			else
			{
				chivalryLevel = ChivalryLevel.Chivalrous;
			}
			return chivalryLevel;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0008EC20 File Offset: 0x0008CE20
		public static TextObject GetChivalryRankText(ChivalryLevel chivalry)
		{
			TextObject textObject;
			switch (chivalry)
			{
			case ChivalryLevel.Unknightly:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.Uninspiring:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.Sincere:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.Noteworthy:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.PureHearted:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.Honourable:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			case ChivalryLevel.Chivalrous:
				textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_tier", chivalry.ToString());
				break;
			default:
				textObject = new TextObject("Failed to find rank's associated text : " + chivalry.ToString(), null);
				break;
			}
			return textObject;
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0008ED3C File Offset: 0x0008CF3C
		public static float GetResourceMinimumForChivalryRank(ChivalryLevel level)
		{
			if (!true)
			{
			}
			float num;
			switch (level)
			{
			case ChivalryLevel.Unknightly:
				num = 0f;
				break;
			case ChivalryLevel.Uninspiring:
				num = 250f;
				break;
			case ChivalryLevel.Sincere:
				num = 500f;
				break;
			case ChivalryLevel.Noteworthy:
				num = 750f;
				break;
			case ChivalryLevel.PureHearted:
				num = 1000f;
				break;
			case ChivalryLevel.Honourable:
				num = 1500f;
				break;
			case ChivalryLevel.Chivalrous:
				num = 2000f;
				break;
			default:
				num = 0f;
				break;
			}
			if (!true)
			{
			}
			return num;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0008EDBC File Offset: 0x0008CFBC
		public static bool HasChivalryLevel(Hero hero, ChivalryLevel chivalryLevel)
		{
			return chivalryLevel == hero.GetChivalryLevel();
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		public static List<TooltipProperty> GetChivalryInfo()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			float customResourceValue = Hero.MainHero.GetCustomResourceValue("Chivalry");
			TextObject textObject = GameTexts.FindText("tor_custom_resource_bre_chivalry_rankText", null);
			ChivalryLevel chivalryLevelForResource = ChivalryHelper.GetChivalryLevelForResource(customResourceValue);
			list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			list.Add(new TooltipProperty(new Func<string>(textObject.ToString), new Func<string>(ChivalryHelper.GetChivalryRankText(chivalryLevelForResource).ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			switch (chivalryLevelForResource)
			{
			case ChivalryLevel.Unknightly:
				list.Add(new TooltipProperty("Knightly wages: ", "+75%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Morale: ", "-75%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.Uninspiring:
				list.Add(new TooltipProperty("Knightly wages: ", "+50%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Morale: ", "-50%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.Sincere:
				list.Add(new TooltipProperty("Knightly wages: ", "+25%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Morale: ", "-20%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.Noteworthy:
				list.Add(new TooltipProperty("Knightly wages: ", "+10%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.PureHearted:
				list.Add(new TooltipProperty("Morale: ", "+10%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.Honourable:
				list.Add(new TooltipProperty("Morale", "+20%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Knightly wages", "-10%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Gain extra  Chivalry everyday", "5", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			case ChivalryLevel.Chivalrous:
				list.Add(new TooltipProperty("Morale", "+20%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Knightly wages", "-20%", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Gain extra  Chivalry everyday", "15", 0, false, TooltipProperty.TooltipPropertyFlags.None));
				break;
			}
			list.Add(new TooltipProperty("", " ", 0, false, TooltipProperty.TooltipPropertyFlags.Cost));
			bool flag = chivalryLevelForResource != ChivalryLevel.Chivalrous;
			if (flag)
			{
				ChivalryLevel chivalryLevel = chivalryLevelForResource + 1;
				list.Add(new TooltipProperty("Next Rank: ", ChivalryHelper.GetChivalryRankText(chivalryLevel).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Required Chivalry: ", (ChivalryHelper.GetResourceMinimumForChivalryRank(chivalryLevel) - customResourceValue).ToString("0"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			return list;
		}
	}
}
