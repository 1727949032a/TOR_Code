using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x0200019F RID: 415
	public static class CampaignEventHelpers
	{
		// Token: 0x06000C29 RID: 3113 RVA: 0x00071CEC File Offset: 0x0006FEEC
		public static float CalculateCombatStrength()
		{
			float num = 0f;
			bool flag = Campaign.Current != null;
			if (flag)
			{
				MapEvent mapEvent = Campaign.Current.MainParty.MapEvent;
				bool flag2 = mapEvent == null;
				if (flag2)
				{
					return 0f;
				}
				float num2;
				float num3;
				mapEvent.GetStrengthsRelativeToParty(mapEvent.PlayerSide, out num2, out num3);
				bool flag3 = num3 > 0f;
				if (flag3)
				{
					num = num2 / num3;
				}
			}
			return num;
		}
	}
}
