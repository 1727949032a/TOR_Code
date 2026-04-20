using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.Utilities
{
	// Token: 0x0200002C RID: 44
	internal static class CrushThroughDecisionTrace
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x000036A4 File Offset: 0x000018A4
		public static bool ShouldTrace(Agent attackerAgent, Agent defenderAgent)
		{
			return false;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000036BC File Offset: 0x000018BC
		public static void Trace(Agent attackerAgent, Agent defenderAgent, string tag, string details, bool forceHud = false)
		{
			bool flag = !CrushThroughDecisionTrace.ShouldTrace(attackerAgent, defenderAgent);
			if (!flag)
			{
				int tickCount = Environment.TickCount;
				string text = "[CTB] " + tag + " | " + details;
			}
		}

		// Token: 0x04000036 RID: 54
		private const bool ENABLED = false;

		// Token: 0x04000037 RID: 55
		private const bool WRITE_TO_HUD = false;

		// Token: 0x04000038 RID: 56
		private const bool WRITE_TO_LOG = false;

		// Token: 0x04000039 RID: 57
		private const bool ONLY_WHEN_PLAYER_INVOLVED = true;

		// Token: 0x0400003A RID: 58
		private const int HUD_THROTTLE_MS = 250;

		// Token: 0x0400003B RID: 59
		private const int LOG_THROTTLE_MS = 0;

		// Token: 0x0400003C RID: 60
		private static int _lastHudTick;

		// Token: 0x0400003D RID: 61
		private static int _lastLogTick;
	}
}
