using System;
using TaleWorlds.SaveSystem;

namespace TOR_Core.AbilitySystem.Spells
{
	// Token: 0x020002F8 RID: 760
	public enum SpellCastingLevel
	{
		// Token: 0x04000DE1 RID: 3553
		[SaveableField(0)]
		None,
		// Token: 0x04000DE2 RID: 3554
		[SaveableField(1)]
		Minor,
		// Token: 0x04000DE3 RID: 3555
		[SaveableField(2)]
		Entry,
		// Token: 0x04000DE4 RID: 3556
		[SaveableField(3)]
		Adept,
		// Token: 0x04000DE5 RID: 3557
		[SaveableField(4)]
		Master
	}
}
