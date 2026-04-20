using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Items;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x0200026B RID: 619
	public class ApplyHolyItemTraitScript : ITriggeredScript
	{
		// Token: 0x06001503 RID: 5379 RVA: 0x000BB910 File Offset: 0x000B9B10
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = triggeredAgents.Count<Agent>() > 0;
			if (flag)
			{
				ItemTrait itemTrait = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "holy_weapon_30");
				bool flag2 = itemTrait == null;
				if (!flag2)
				{
					foreach (Agent agent in triggeredAgents)
					{
						ItemTraitAgentComponent itemTraitAgentComponent = ((agent != null) ? agent.GetComponent<ItemTraitAgentComponent>() : null);
						bool flag3 = itemTraitAgentComponent != null;
						if (flag3)
						{
							itemTraitAgentComponent.AddTraitToWieldedWeapon(itemTrait, duration);
						}
					}
				}
			}
		}
	}
}
