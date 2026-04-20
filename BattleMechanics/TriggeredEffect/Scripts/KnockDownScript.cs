using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000271 RID: 625
	public class KnockDownScript : ITriggeredScript
	{
		// Token: 0x0600150E RID: 5390 RVA: 0x000BBCCC File Offset: 0x000B9ECC
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			foreach (Agent agent in triggeredAgents)
			{
				bool flag = agent != null && agent.IsHuman && (agent.State == AgentState.Active || agent.State == AgentState.Routed);
				if (flag)
				{
					agent.FallDown();
				}
			}
		}
	}
}
