using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C7 RID: 711
	public class SelectMultiTargetCastingBehavior : AoETargetedCastingBehavior
	{
		// Token: 0x06001761 RID: 5985 RVA: 0x000CC914 File Offset: 0x000CAB14
		public SelectMultiTargetCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.1f;
		}
	}
}
