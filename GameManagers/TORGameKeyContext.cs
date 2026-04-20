using System;
using TaleWorlds.InputSystem;

namespace TOR_Core.GameManagers
{
	// Token: 0x02000124 RID: 292
	public class TORGameKeyContext : GameKeyContext
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x0003B140 File Offset: 0x00039340
		public TORGameKeyContext()
			: base("TORGameKeyContext", 120, GameKeyContext.GameKeyContextType.Default)
		{
			base.RegisterGameKey(new GameKey(111, "QuickCastSelectionMenu", "TORGameKeyContext", InputKey.Q, "TORGameKeyContext"), true);
			base.RegisterGameKey(new GameKey(112, "QuickCast", "TORGameKeyContext", InputKey.MiddleMouseButton, "TORGameKeyContext"), true);
			base.RegisterGameKey(new GameKey(113, "CareerAbilityCast", "TORGameKeyContext", InputKey.RightShift, "TORGameKeyContext"), true);
		}

		// Token: 0x0400030A RID: 778
		public const int QuickCastSelectionMenu = 111;

		// Token: 0x0400030B RID: 779
		public const int QuickCast = 112;

		// Token: 0x0400030C RID: 780
		public const int CareerAbilityCast = 113;
	}
}
