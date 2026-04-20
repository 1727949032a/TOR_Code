using System;

namespace TOR_Core.Extensions.ExtendedInfoSystem
{
	// Token: 0x0200018B RID: 395
	[Flags]
	public enum AttackTypeMask
	{
		// Token: 0x04000813 RID: 2067
		Ranged = 1,
		// Token: 0x04000814 RID: 2068
		Melee = 2,
		// Token: 0x04000815 RID: 2069
		Spell = 4,
		// Token: 0x04000816 RID: 2070
		All = 7
	}
}
