using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.Artillery
{
	// Token: 0x0200029B RID: 667
	public class TrebuchetStandingPoint : StandingPoint
	{
		// Token: 0x06001638 RID: 5688 RVA: 0x000C44DC File Offset: 0x000C26DC
		public override bool IsDisabledForAgent(Agent agent)
		{
			return agent.IsPlayerControlled || base.IsDisabledForAgent(agent);
		}
	}
}
