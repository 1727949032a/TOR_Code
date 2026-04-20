using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000274 RID: 628
	public class HearthAndHome : ITriggeredScript
	{
		// Token: 0x06001518 RID: 5400 RVA: 0x000BBF9C File Offset: 0x000BA19C
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = Agent.Main == triggeredByAgent;
			if (flag3)
			{
				flag = Hero.MainHero.HasAttribute("ForHearthAndHomeKeystone");
				bool flag4 = triggeredByAgent.HasAttribute("WisdomThungni");
				if (flag4)
				{
					flag2 = true;
				}
			}
			bool flag5 = !flag2 && !flag;
			if (!flag5)
			{
				foreach (Agent agent in triggeredAgents)
				{
					bool flag6 = flag;
					if (flag6)
					{
						agent.ApplyStatusEffect("hearth_and_home_buff_ranged_dmg", triggeredByAgent, duration, true, false, false, -1);
					}
					bool flag7 = flag2;
					if (flag7)
					{
						agent.ApplyStatusEffect("hearth_and_home_buff_speed_empowered", triggeredByAgent, duration, true, false, false, -1);
					}
				}
			}
		}
	}
}
