using System;
using System.Collections.Generic;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002B1 RID: 689
	public interface IAgentBehavior
	{
		// Token: 0x060016C6 RID: 5830
		void Execute();

		// Token: 0x060016C7 RID: 5831
		void Terminate();

		// Token: 0x060016C8 RID: 5832
		List<BehaviorOption> CalculateUtility();

		// Token: 0x060016C9 RID: 5833
		void SetCurrentTarget(Target target);
	}
}
