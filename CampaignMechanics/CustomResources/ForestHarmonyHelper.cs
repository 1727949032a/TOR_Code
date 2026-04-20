using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001F0 RID: 496
	public class ForestHarmonyHelper
	{
		// Token: 0x06000FE1 RID: 4065 RVA: 0x000915F8 File Offset: 0x0008F7F8
		public static ForestHarmonyLevel GetForestHarmonyLevelForResource(float level)
		{
			ForestHarmonyLevel forestHarmonyLevel = ForestHarmonyLevel.Unbound;
			if (level >= (float)ForestHarmonyHelper.MinimumBound)
			{
				if (level <= (float)ForestHarmonyHelper.MinimumBound || level >= (float)ForestHarmonyHelper.MinimumHarmony)
				{
					if (level > (float)ForestHarmonyHelper.MinimumHarmony)
					{
						forestHarmonyLevel = ForestHarmonyLevel.Harmony;
					}
				}
				else
				{
					forestHarmonyLevel = ForestHarmonyLevel.Bound;
				}
			}
			else
			{
				forestHarmonyLevel = ForestHarmonyLevel.Unbound;
			}
			return forestHarmonyLevel;
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0009164C File Offset: 0x0008F84C
		public static bool HasForestBindingLevel(Hero hero, ForestHarmonyLevel harmonyLevel)
		{
			return harmonyLevel == hero.GetForestHarmonyLevel();
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00091668 File Offset: 0x0008F868
		private static List<TooltipProperty> GetForestSymbolText(string ForestSymbol)
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			TextObject textObject;
			bool flag = GameTexts.TryGetText("tor_treesymbol_title", out textObject, ForestSymbol);
			TextObject textObject2;
			bool flag2 = GameTexts.TryGetText("tor_treesymbol_description", out textObject2, ForestSymbol);
			bool flag3 = flag && flag2;
			if (flag3)
			{
				list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
				list.Add(new TooltipProperty("Current active symbol: ", new Func<string>(textObject.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("", new Func<string>(textObject2.ToString), 0, false, TooltipProperty.TooltipPropertyFlags.MultiLine));
			}
			return list;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0009170C File Offset: 0x0008F90C
		public static List<TooltipProperty> GetForestHarmonyInfo()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			float customResourceValue = Hero.MainHero.GetCustomResourceValue("ForestBinding");
			ForestHarmonyLevel forestHarmonyLevel = Hero.MainHero.GetForestHarmonyLevel();
			bool flag = Hero.MainHero.HasAttribute("WEKithbandSymbol");
			if (flag)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEKithbandSymbol"));
			}
			bool flag2 = Hero.MainHero.HasAttribute("WEWardancerSymbol");
			if (flag2)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEWardancerSymbol"));
			}
			bool flag3 = Hero.MainHero.HasAttribute("WETreekinSymbol");
			if (flag3)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WETreekinSymbol"));
			}
			bool flag4 = Hero.MainHero.HasAttribute("WEOrionSymbol");
			if (flag4)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEOrionSymbol"));
			}
			bool flag5 = Hero.MainHero.HasAttribute("WEArielSymbol");
			if (flag5)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEArielSymbol"));
			}
			bool flag6 = Hero.MainHero.HasAttribute("WEDurthuSymbol");
			if (flag6)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEDurthuSymbol"));
			}
			bool flag7 = Hero.MainHero.HasAttribute("WEWandererSymbol");
			if (flag7)
			{
				list.AddRange(ForestHarmonyHelper.GetForestSymbolText("WEWandererSymbol"));
			}
			string text = forestHarmonyLevel.ToString();
			string text2 = "Forest Harmony: " + text;
			list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			list.Add(new TooltipProperty(text2, "", 0, false, TooltipProperty.TooltipPropertyFlags.RundownResult));
			bool flag8 = !Hero.MainHero.HasAttribute("WEWandererSymbol");
			if (flag8)
			{
				switch (forestHarmonyLevel)
				{
				case ForestHarmonyLevel.Unbound:
					list.Add(new TooltipProperty("Maximum health reduced: ", ForestHarmonyHelper.HealthDebuffUnBound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					list.Add(new TooltipProperty("Health regeneration reduced: ", ForestHarmonyHelper.HealthRegDebuffUnBound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					list.Add(new TooltipProperty("Winds regeneration reduced: ", ForestHarmonyHelper.WindsDebuffUnbound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					break;
				case ForestHarmonyLevel.Bound:
					list.Add(new TooltipProperty("Maximum health reduced: ", ForestHarmonyHelper.HealthDebuffBound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					list.Add(new TooltipProperty("Health regeneration reduced: ", ForestHarmonyHelper.HealthDebuffBound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					list.Add(new TooltipProperty("Winds regeneration reduced: ", ForestHarmonyHelper.WindsDebuffBound.ToString("0%"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					break;
				case ForestHarmonyLevel.Harmony:
					list.Add(new TooltipProperty("You are one with the forest", "", 0, false, TooltipProperty.TooltipPropertyFlags.None));
					break;
				}
			}
			list.Add(new TooltipProperty("", " ", 0, false, TooltipProperty.TooltipPropertyFlags.Cost));
			bool flag9 = forestHarmonyLevel != ForestHarmonyLevel.Harmony;
			if (flag9)
			{
				list.Add(new TooltipProperty("Next Rank: ", (forestHarmonyLevel + 1).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty("Required Forest Harmony: ", (ForestHarmonyHelper.GetResourceMinimumForForestBindingRank(forestHarmonyLevel + 1) - customResourceValue).ToString("0"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			list.Add(new TooltipProperty("", "", 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			return list;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00091A90 File Offset: 0x0008FC90
		public static float GetResourceMinimumForForestBindingRank(ForestHarmonyLevel level)
		{
			float num;
			if (level != ForestHarmonyLevel.Bound)
			{
				if (level != ForestHarmonyLevel.Harmony)
				{
					num = 0f;
				}
				else
				{
					num = (float)ForestHarmonyHelper.MinimumHarmony;
				}
			}
			else
			{
				num = (float)ForestHarmonyHelper.MinimumBound;
			}
			return num;
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00091ACC File Offset: 0x0008FCCC
		public static TextObject TreeSymbolText(string attributeId)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(attributeId);
			if (num <= 633074439U)
			{
				if (num != 56441429U)
				{
					if (num != 304281015U)
					{
						if (num == 633074439U)
						{
							if (attributeId == "WEWandererSymbol")
							{
								return GameTexts.FindText("tor_treesymbol_title", "WEWandererSymbol");
							}
						}
					}
					else if (attributeId == "WEDurthuSymbol")
					{
						return GameTexts.FindText("tor_treesymbol_title", "WEDurthuSymbol");
					}
				}
				else if (attributeId == "WETreekinSymbol")
				{
					return GameTexts.FindText("tor_treesymbol_title", "WETreekinSymbol");
				}
			}
			else if (num <= 1380395102U)
			{
				if (num != 927962672U)
				{
					if (num == 1380395102U)
					{
						if (attributeId == "WEOrionSymbol")
						{
							return GameTexts.FindText("tor_treesymbol_title", "WEOrionSymbol");
						}
					}
				}
				else if (attributeId == "WEArielSymbol")
				{
					return GameTexts.FindText("tor_treesymbol_title", "WEArielSymbol");
				}
			}
			else if (num != 4044922842U)
			{
				if (num == 4271506926U)
				{
					if (attributeId == "WEWardancerSymbol")
					{
						return GameTexts.FindText("tor_treesymbol_title", "WEWardancerSymbol");
					}
				}
			}
			else if (attributeId == "WEKithbandSymbol")
			{
				return GameTexts.FindText("tor_treesymbol_title", "WEKithbandSymbol");
			}
			return new TextObject("Failed to find symbol's associated text : " + attributeId, null);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00091C60 File Offset: 0x0008FE60
		public static float HarmonySymbolPenalty()
		{
			bool flag = Hero.MainHero.HasAttribute("WEWardancerSymbol") || Hero.MainHero.HasAttribute("WEKithbandSymbol");
			float num;
			if (flag)
			{
				num = 0.25f;
			}
			else
			{
				bool flag2 = Hero.MainHero.HasAttribute("WEWandererSymbol");
				if (flag2)
				{
					num = 0.5f;
				}
				else
				{
					num = 0f;
				}
			}
			return num;
		}

		// Token: 0x040009AD RID: 2477
		private static readonly int MinimumBound = 750;

		// Token: 0x040009AE RID: 2478
		private static readonly int MinimumHarmony = 1500;

		// Token: 0x040009AF RID: 2479
		public static readonly float HealthDebuffUnBound = -0.35f;

		// Token: 0x040009B0 RID: 2480
		public static readonly float HealthDebuffBound = -0.15f;

		// Token: 0x040009B1 RID: 2481
		public static readonly float HealthRegDebuffUnBound = -0.25f;

		// Token: 0x040009B2 RID: 2482
		public static readonly float HealthRegDebuffBound = -0.12f;

		// Token: 0x040009B3 RID: 2483
		public static readonly float WindsDebuffUnbound = -0.5f;

		// Token: 0x040009B4 RID: 2484
		public static readonly float WindsDebuffBound = -0.25f;
	}
}
