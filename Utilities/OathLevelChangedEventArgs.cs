using System;

namespace TOR_Core.Utilities
{
	// Token: 0x02000034 RID: 52
	public class OathLevelChangedEventArgs : EventArgs
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000426F File Offset: 0x0000246F
		public OathLevelChangedEventArgs(int newValue, string guild)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004286 File Offset: 0x00002486
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000428E File Offset: 0x0000248E
		public int NewValue { get; private set; } = newValue;

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00004297 File Offset: 0x00002497
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000429F File Offset: 0x0000249F
		public string Guild { get; private set; } = guild;
	}
}
