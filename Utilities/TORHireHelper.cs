using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Utilities
{
	// Token: 0x02000045 RID: 69
	public static class TORHireHelper
	{
		// Token: 0x06000184 RID: 388 RVA: 0x000068A0 File Offset: 0x00004AA0
		public static bool CanPlayerHireBasedOnRace(Hero player, Hero wanderer)
		{
			CultureObject culture = player.Culture;
			string text = ((culture != null) ? culture.StringId : null);
			CultureObject culture2 = wanderer.Culture;
			string text2 = ((culture2 != null) ? culture2.StringId : null);
			bool flag = string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = text == "aserai";
				if (flag3)
				{
					flag2 = text2 == "aserai";
				}
				else
				{
					bool flag4 = text == "sturgia";
					if (flag4)
					{
						flag2 = text2 == "sturgia" || TORHireHelper.IsHumanCulture(text2);
					}
					else
					{
						bool flag5 = TORHireHelper.IsHumanCulture(text);
						if (flag5)
						{
							flag2 = text2 == "sturgia" || text2 == "eonir" || TORHireHelper.IsHumanCulture(text2);
						}
						else
						{
							bool flag6 = TORHireHelper.IsVampireCulture(text);
							if (flag6)
							{
								flag2 = TORHireHelper.IsVampireCulture(text2);
							}
							else
							{
								bool flag7 = text == "battania";
								if (flag7)
								{
									flag2 = text2 == "eonir" || text2 == "battania";
								}
								else
								{
									bool flag8 = text == "eonir";
									if (flag8)
									{
										flag2 = TORHireHelper.IsHumanCulture(text2) || text2 == "eonir" || text2 == "battania";
									}
									else
									{
										bool flag9 = text == "chaos_culture";
										flag2 = flag9 && (TORHireHelper.IsVampireCulture(text2) || TORHireHelper.IsHumanCulture(text2));
									}
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006A24 File Offset: 0x00004C24
		public static bool IsHumanCulture(string cultureId)
		{
			return cultureId == "empire" || cultureId == "vlandia";
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006A54 File Offset: 0x00004C54
		public static bool IsVampireCulture(string cultureId)
		{
			return cultureId == "mousillon" || cultureId == "khuzait";
		}
	}
}
