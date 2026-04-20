using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Items;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000262 RID: 610
	public class ApplyLesserFlamingItemTraitScript : ITriggeredScript
	{
		// Token: 0x060014F1 RID: 5361 RVA: 0x000BB22C File Offset: 0x000B942C
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = triggeredAgents.Count<Agent>() > 0;
			if (flag)
			{
				ItemTrait itemTrait = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "lesser_flaming_weapon");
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
