using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C1 RID: 705
	public class AoEAdjacentCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x0600174E RID: 5966 RVA: 0x000CC0FE File Offset: 0x000CA2FE
		public AoEAdjacentCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			base.TacticalBehavior = new AdjacentAoETacticalBehavior(agent, agent.GetComponent<WizardAIComponent>(), this);
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x000CC120 File Offset: 0x000CA320
		public override void Execute()
		{
			AdjacentAoETacticalBehavior adjacentAoETacticalBehavior = (AdjacentAoETacticalBehavior)base.TacticalBehavior;
			Vec3? vec = ((adjacentAoETacticalBehavior != null) ? new Vec3?(adjacentAoETacticalBehavior.CastingPosition) : null);
			bool flag = vec != null && this.Agent.Position.AsVec2.Distance(vec.Value.AsVec2) > 5f;
			if (!flag)
			{
				base.Execute();
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x000CC1A0 File Offset: 0x000CA3A0
		protected override float CalculateUtility(Target target)
		{
			bool flag = !CommonAIStateFunctions.CanAgentMoveFreely(this.Agent);
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = base.CalculateUtility(target);
			}
			return num;
		}
	}
}
