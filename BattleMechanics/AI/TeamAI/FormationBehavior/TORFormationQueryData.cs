using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior
{
	// Token: 0x020002A4 RID: 676
	public struct TORFormationQueryData
	{
		// Token: 0x04000C49 RID: 3145
		public bool IsFormationFiring;

		// Token: 0x04000C4A RID: 3146
		public bool IsFormationFightingInMelee;

		// Token: 0x04000C4B RID: 3147
		public bool IsFormationBeingChargedByCav;

		// Token: 0x04000C4C RID: 3148
		public bool IsFormationFiredAtBySmallArms;

		// Token: 0x04000C4D RID: 3149
		public bool IsFormationFiredAtByArtillery;

		// Token: 0x04000C4E RID: 3150
		public bool IsFormationDispersed;

		// Token: 0x04000C4F RID: 3151
		public Formation TargetFormation;
	}
}
