using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000276 RID: 630
	public class WrathAndRuinScript : ITriggeredScript
	{
		// Token: 0x0600151C RID: 5404 RVA: 0x000BC22C File Offset: 0x000BA42C
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = false;
			bool flag2 = Agent.Main == triggeredByAgent;
			if (flag2)
			{
				bool flag3 = triggeredByAgent.HasAttribute("WisdomThungni");
				if (flag3)
				{
					flag = true;
				}
			}
			bool flag4 = !flag;
			if (!flag4)
			{
				foreach (Agent agent in triggeredAgents)
				{
					agent.ApplyStatusEffect("wrath_and_ruin_dot", triggeredByAgent, duration, true, false, false, -1);
					agent.FallDown();
				}
			}
		}
	}
}
