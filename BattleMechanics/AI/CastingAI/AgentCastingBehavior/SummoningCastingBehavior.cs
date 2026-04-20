using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C9 RID: 713
	public class SummoningCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x06001764 RID: 5988 RVA: 0x000CC986 File Offset: 0x000CAB86
		public SummoningCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.1f;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x000CC9A0 File Offset: 0x000CABA0
		protected override Target UpdateTarget(Target target)
		{
			target.SelectedWorldPosition = this.Agent.Position + this.Agent.LookDirection * 2f;
			return target;
		}
	}
}
