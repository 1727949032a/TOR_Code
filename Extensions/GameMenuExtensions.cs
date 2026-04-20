using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem.GameMenus;

namespace TOR_Core.Extensions
{
	// Token: 0x02000178 RID: 376
	public static class GameMenuExtensions
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x00068024 File Offset: 0x00066224
		public static void RemoveGameMenuOption(this GameMenu gameMenu, string optionId)
		{
			List<GameMenuOption> list = AccessTools.Field(typeof(GameMenu), "_menuItems").GetValue(gameMenu) as List<GameMenuOption>;
			GameMenuOption gameMenuOption = list.FirstOrDefault((GameMenuOption x) => x.IdString == optionId);
			bool flag = gameMenuOption != null;
			if (flag)
			{
				list.Remove(gameMenuOption);
			}
			AccessTools.Field(typeof(GameMenu), "_menuItems").SetValue(gameMenu, list);
		}
	}
}
