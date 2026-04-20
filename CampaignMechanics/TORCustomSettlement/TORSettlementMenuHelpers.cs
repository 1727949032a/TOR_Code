using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem.GameMenus;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001C6 RID: 454
	public static class TORSettlementMenuHelpers
	{
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0007F81C File Offset: 0x0007DA1C
		public static void RearrangeTownMenus(GameMenu menu, string entryId, string targetEntryId, bool above = false)
		{
			bool flag = menu == null;
			if (!flag)
			{
				List<GameMenuOption> list = AccessTools.Field(typeof(GameMenu), "_menuItems").GetValue(menu) as List<GameMenuOption>;
				bool flag2 = list == null;
				if (!flag2)
				{
					GameMenuOption gameMenuOption = list.FirstOrDefault((GameMenuOption x) => x.IdString == targetEntryId);
					GameMenuOption gameMenuOption2 = list.FirstOrDefault((GameMenuOption x) => x.IdString == entryId);
					bool flag3 = gameMenuOption != null && gameMenuOption2 != null;
					if (flag3)
					{
						int num = -1;
						int num2 = -1;
						List<GameMenuOption> list2 = new List<GameMenuOption>();
						int i = 0;
						while (i < list.Count)
						{
							GameMenuOption gameMenuOption3 = list[i];
							bool flag4 = gameMenuOption3 == gameMenuOption;
							if (flag4)
							{
								num = i;
								goto IL_00CF;
							}
							bool flag5 = gameMenuOption3 == gameMenuOption2;
							if (!flag5)
							{
								goto IL_00CF;
							}
							num2 = i;
							IL_010B:
							i++;
							continue;
							IL_00CF:
							int num3 = (above ? (-1) : 1);
							bool flag6 = num > -1 && i == num + 1;
							if (flag6)
							{
								list2.Add(list[num2]);
							}
							list2.Add(gameMenuOption3);
							goto IL_010B;
						}
						AccessTools.Field(typeof(GameMenu), "_menuItems").SetValue(menu, list2);
					}
				}
			}
		}
	}
}
