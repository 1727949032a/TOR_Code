using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029A RID: 666
	public class ArtilleryStandingPoint : StandingPoint
	{
		// Token: 0x06001636 RID: 5686 RVA: 0x000C44A8 File Offset: 0x000C26A8
		public override bool IsDisabledForAgent(Agent agent)
		{
			return !agent.HasAttribute("ArtilleryCrew") || base.IsDisabledForAgent(agent);
		}
	}
}
