using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C3 RID: 707
	public class AoETargetedCastingBehavior : MissileCastingBehavior
	{
		// Token: 0x06001754 RID: 5972 RVA: 0x000CC2CB File Offset: 0x000CA4CB
		public AoETargetedCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000CC2D8 File Offset: 0x000CA4D8
		protected override bool HaveLineOfSightToTarget(Target target)
		{
			AbilityEffectType abilityEffectType = this.AbilityTemplate.AbilityEffectType;
			AbilityEffectType abilityEffectType2 = abilityEffectType;
			bool flag;
			if (abilityEffectType2 - AbilityEffectType.Vortex > 3 && abilityEffectType2 != AbilityEffectType.Bombardment)
			{
				flag = base.HaveLineOfSightToTarget(target);
			}
			else
			{
				Vec3 positionPrioritizeCalculated = target.GetPositionPrioritizeCalculated();
				bool flag2 = positionPrioritizeCalculated == Vec3.Invalid;
				if (flag2)
				{
					flag = false;
				}
				else
				{
					float num = this.Agent.Position.Distance(positionPrioritizeCalculated);
					flag = num >= this.AbilityTemplate.MinDistance && num <= this.AbilityTemplate.MaxDistance;
				}
			}
			return flag;
		}
	}
}
