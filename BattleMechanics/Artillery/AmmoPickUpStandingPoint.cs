using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029C RID: 668
	public class AmmoPickUpStandingPoint : StandingPointWithWeaponRequirement
	{
		// Token: 0x0600163A RID: 5690 RVA: 0x000C450C File Offset: 0x000C270C
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !agent.HasAttribute("ArtilleryCrew") || base.IsDisabledForAgent(agent);
		}
	}
}
