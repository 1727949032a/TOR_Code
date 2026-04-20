using System;
using TaleWorlds.CampaignSystem;

namespace TOR_Core.Extensions
{
	// Token: 0x02000173 RID: 371
	public static class ClanExtensions
	{
		// Token: 0x06000A56 RID: 2646 RVA: 0x000679F8 File Offset: 0x00065BF8
		public static bool IsCastleFaction(this Clan clan)
		{
			return clan.StringId.Contains("necrachs") || clan.StringId.Contains("brasskeep") || clan.StringId.Contains("blooddragons") || clan.StringId.Contains("reavaz") || clan.StringId.Contains("black_pit");
		}
	}
}
