using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x0200026F RID: 623
	public class SpiritLeech : ITriggeredScript
	{
		// Token: 0x0600150B RID: 5387 RVA: 0x000BBC20 File Offset: 0x000B9E20
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			List<Agent> list = triggeredAgents.ToList<Agent>();
			bool flag = list.Count <= 0;
			if (!flag)
			{
				Agent agent = list[0];
				Agent agent2;
				if ((agent2 = list.FirstOrDefaultQ((Agent x) => x.IsHero)) == null)
				{
					agent2 = list.MaxBy((Agent x) => x.Character.Level);
				}
				agent = agent2;
				int battleTier = agent.Character.GetBattleTier();
				triggeredByAgent.ApplyStatusEffect("spirit_leech_heal", triggeredByAgent, (float)battleTier * duration, true, false, false, -1);
			}
		}
	}
}
