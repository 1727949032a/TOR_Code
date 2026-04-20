using System;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.WaaaghMeter
{
	// Token: 0x020001E6 RID: 486
	public static class WaaaghHelper
	{
		// Token: 0x06000F6A RID: 3946 RVA: 0x0008DF50 File Offset: 0x0008C150
		public static float GetThresholdPercentage(WaaaghLevel level)
		{
			if (!true)
			{
			}
			float num;
			switch (level)
			{
			case WaaaghLevel.InternalFightin:
				num = 0f;
				break;
			case WaaaghLevel.PettySquabblin:
				num = 0.25f;
				break;
			case WaaaghLevel.EreWeGo:
				num = 0.6f;
				break;
			case WaaaghLevel.WAAAGH:
				num = 0.9f;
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

		// Token: 0x06000F6B RID: 3947 RVA: 0x0008DFAC File Offset: 0x0008C1AC
		public static WaaaghLevel GetWaaaghLevelForResource(float level)
		{
			if (!true)
			{
			}
			WaaaghLevel waaaghLevel;
			if (level >= 250f)
			{
				if (level >= 600f)
				{
					if (level >= 900f)
					{
						waaaghLevel = WaaaghLevel.WAAAGH;
					}
					else
					{
						waaaghLevel = WaaaghLevel.EreWeGo;
					}
				}
				else
				{
					waaaghLevel = WaaaghLevel.PettySquabblin;
				}
			}
			else
			{
				waaaghLevel = WaaaghLevel.InternalFightin;
			}
			if (!true)
			{
			}
			return waaaghLevel;
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0008DFF4 File Offset: 0x0008C1F4
		public static float GetResourceMinimumForWaaaghRank(WaaaghLevel level)
		{
			if (!true)
			{
			}
			float num;
			switch (level)
			{
			case WaaaghLevel.InternalFightin:
				num = 0f;
				break;
			case WaaaghLevel.PettySquabblin:
				num = 250f;
				break;
			case WaaaghLevel.EreWeGo:
				num = 600f;
				break;
			case WaaaghLevel.WAAAGH:
				num = 900f;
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

		// Token: 0x06000F6D RID: 3949 RVA: 0x0008E050 File Offset: 0x0008C250
		public static TextObject GetLevelName(WaaaghLevel level)
		{
			if (!true)
			{
			}
			TextObject textObject;
			switch (level)
			{
			case WaaaghLevel.InternalFightin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_name_internal_fightin", "Internal Fightin'", false);
				break;
			case WaaaghLevel.PettySquabblin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_name_petty_squabblin", "Petty Squabblin'", false);
				break;
			case WaaaghLevel.EreWeGo:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_name_ere_we_go", "'Ere We Go!", false);
				break;
			case WaaaghLevel.WAAAGH:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_name_waaagh", "WAAAGH!!!!", false);
				break;
			default:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_name_unknown", "Unknown", false);
				break;
			}
			if (!true)
			{
			}
			return textObject;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0008E0E4 File Offset: 0x0008C2E4
		public static TextObject GetLevelDescription(WaaaghLevel level)
		{
			if (!true)
			{
			}
			TextObject textObject;
			switch (level)
			{
			case WaaaghLevel.InternalFightin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_desc_internal_fightin", "Da Boys uv da mob are demoralized. They 'ave no gits to focus on an' resort to fightin' each other.", false);
				break;
			case WaaaghLevel.PettySquabblin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_desc_petty_squabblin", "Da mob found sum gits to bash but smaller scraps are still occurin' among da tribe. Da Boys will soon start gettin' restless again.", false);
				break;
			case WaaaghLevel.EreWeGo:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_desc_ere_we_go", "Da recent exploits uv your mob 'ave been 'eard in other tribes as well. Greenskins from other tribes start gatherin', an' your Boys are preparin' fer a proppa big scrap.", false);
				break;
			case WaaaghLevel.WAAAGH:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_desc_waaagh", "Now da Boys are proppa eager an' killy! Wez gonna show all dem humies an' stunties an' all da uva gits too! DIS IZ WAAAAGH!!!", false);
				break;
			default:
				textObject = TextObject.GetEmpty();
				break;
			}
			if (!true)
			{
			}
			return textObject;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0008E16C File Offset: 0x0008C36C
		public static TextObject GetLevelEffects(WaaaghLevel level)
		{
			if (!true)
			{
			}
			TextObject textObject;
			switch (level)
			{
			case WaaaghLevel.InternalFightin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_effects_internal_fightin", "Morale: -40{NEWLINE}Damage Dealt: -20%{NEWLINE}Food Consumed: -60%", false);
				break;
			case WaaaghLevel.PettySquabblin:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_effects_petty_squabblin", "Morale: -20{NEWLINE}Damage Dealt: -10%{NEWLINE}Food Consumed: -30%{NEWLINE}Daily Wounded: Smaller chance", false);
				break;
			case WaaaghLevel.EreWeGo:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_effects_ere_we_go", "Damage Dealt: +10%{NEWLINE}Food Consumed: +25%{NEWLINE}Party Size: +60{NEWLINE}Daily Recruitment: Small chance (T1-3)", false);
				break;
			case WaaaghLevel.WAAAGH:
				textObject = TORTextHelper.GetTextObject("tor_waaagh_level_effects_waaagh", "Damage Dealt: +20%{NEWLINE}Food Consumed: +100%{NEWLINE}Party Size: +120{NEWLINE}Daily Recruitment: Big chance (T1-3)", false);
				break;
			default:
				textObject = TextObject.GetEmpty();
				break;
			}
			if (!true)
			{
			}
			return textObject;
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0008E1F4 File Offset: 0x0008C3F4
		public static TextObject GetBarTooltip(float currentValue)
		{
			TextObject textObject = TORTextHelper.GetTextObject("tor_waaagh_bar_tooltip", "Waaagh: {CURRENT} / {MAX}", false);
			textObject.SetTextVariable("CURRENT", (int)currentValue);
			textObject.SetTextVariable("MAX", 1000);
			return textObject;
		}

		// Token: 0x04000971 RID: 2417
		public const float MaxWaaagh = 1000f;

		// Token: 0x04000972 RID: 2418
		public const float InternalFightinThreshold = 0f;

		// Token: 0x04000973 RID: 2419
		public const float PettySquabblinThreshold = 250f;

		// Token: 0x04000974 RID: 2420
		public const float EreWeGoThreshold = 600f;

		// Token: 0x04000975 RID: 2421
		public const float WaaaghThreshold = 900f;
	}
}
