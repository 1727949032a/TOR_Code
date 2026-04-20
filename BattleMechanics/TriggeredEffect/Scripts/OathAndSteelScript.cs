using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;
using TOR_Core.Items;

namespace TOR_Core.BattleMechanics.TriggeredEffect.Scripts
{
	// Token: 0x02000273 RID: 627
	public class OathAndSteelScript : ITriggeredScript
	{
		// Token: 0x06001516 RID: 5398 RVA: 0x000BBEC4 File Offset: 0x000BA0C4
		public void OnTrigger(Vec3 position, Agent triggeredByAgent, IEnumerable<Agent> triggeredAgents, float duration)
		{
			bool flag = Agent.Main == triggeredByAgent;
			if (flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("LegacyOfGrungniKeystone");
				if (flag2)
				{
					ItemTrait itemTrait = ItemTrait.All.FirstOrDefaultQ((ItemTrait x) => x.ItemTraitStringId == "flaming_weapon");
					bool flag3 = itemTrait == null;
					if (!flag3)
					{
						foreach (Agent agent in triggeredAgents)
						{
							ItemTraitAgentComponent component = agent.GetComponent<ItemTraitAgentComponent>();
							bool flag4 = component != null;
							if (flag4)
							{
								component.AddTraitToWieldedWeapon(itemTrait, duration);
							}
						}
					}
				}
			}
		}
	}
}
