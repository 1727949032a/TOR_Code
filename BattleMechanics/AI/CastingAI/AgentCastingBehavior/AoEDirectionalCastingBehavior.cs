using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C2 RID: 706
	public class AoEDirectionalCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x06001751 RID: 5969 RVA: 0x000CC1D3 File Offset: 0x000CA3D3
		public AoEDirectionalCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.35f;
			base.TacticalBehavior = new DirectionalAoETacticalBehavior(agent, agent.GetComponent<WizardAIComponent>(), this);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000CC200 File Offset: 0x000CA400
		public override void Execute()
		{
			DirectionalAoETacticalBehavior directionalAoETacticalBehavior = (DirectionalAoETacticalBehavior)base.TacticalBehavior;
			Vec3? vec = ((directionalAoETacticalBehavior != null) ? new Vec3?(directionalAoETacticalBehavior.CastingPosition) : null);
			bool flag = vec != null && this.Agent.Position.AsVec2.Distance(vec.Value.AsVec2) > 6f;
			if (!flag)
			{
				base.Execute();
			}
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000CC280 File Offset: 0x000CA480
		protected override float CalculateUtility(Target target)
		{
			bool flag = !CommonAIStateFunctions.CanAgentMoveFreely(this.Agent) || this.Agent.GetAbility(this.AbilityIndex).IsOnCooldown();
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
