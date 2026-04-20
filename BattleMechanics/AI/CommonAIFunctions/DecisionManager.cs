using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002B0 RID: 688
	public static class DecisionManager
	{
		// Token: 0x060016C5 RID: 5829 RVA: 0x000C96BC File Offset: 0x000C78BC
		public static BehaviorOption EvaluateCastingBehaviors(List<IAgentBehavior> behaviors)
		{
			return behaviors.SelectMany((IAgentBehavior behavior) => behavior.CalculateUtility()).MaxBy((BehaviorOption option) => option.Target.UtilityValue);
		}
	}
}
