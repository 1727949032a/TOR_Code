using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C8 RID: 712
	public class SelectSingleTargetCastingBehavior : AoETargetedCastingBehavior
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x000CC92C File Offset: 0x000CAB2C
		public SelectSingleTargetCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.1f;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000CC944 File Offset: 0x000CAB44
		protected override Target UpdateTarget(Target target)
		{
			AbilityTargetType abilityTargetType = this.AbilityTemplate.AbilityTargetType;
			AbilityTargetType abilityTargetType2 = abilityTargetType;
			if (abilityTargetType2 != AbilityTargetType.Self)
			{
				target = base.UpdateTarget(target);
			}
			else
			{
				target.Agent = this.Agent;
			}
			return target;
		}
	}
}
