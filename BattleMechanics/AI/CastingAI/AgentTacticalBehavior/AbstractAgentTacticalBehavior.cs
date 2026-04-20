using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior
{
	// Token: 0x020002BC RID: 700
	public abstract class AbstractAgentTacticalBehavior : IAgentBehavior
	{
		// Token: 0x0600171A RID: 5914 RVA: 0x000CB753 File Offset: 0x000C9953
		protected AbstractAgentTacticalBehavior(Agent agent, HumanAIComponent aiComponent)
		{
			this.Agent = agent;
			this.AIComponent = aiComponent;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000CB76C File Offset: 0x000C996C
		protected unsafe OrderType? GetMovementOrderType()
		{
			Agent agent = this.Agent;
			MovementOrder? movementOrder;
			if (agent == null)
			{
				movementOrder = null;
			}
			else
			{
				Formation formation = agent.Formation;
				movementOrder = ((formation != null) ? new MovementOrder?(*formation.GetReadonlyMovementOrderReference()) : null);
			}
			MovementOrder? movementOrder2 = movementOrder;
			return (movementOrder2 != null) ? new OrderType?(movementOrder2.GetValueOrDefault().OrderType) : null;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000CB7E4 File Offset: 0x000C99E4
		public void Execute()
		{
			this.ApplyBehaviorParams();
			this.Tick();
		}

		// Token: 0x0600171D RID: 5917
		public abstract void Tick();

		// Token: 0x0600171E RID: 5918
		public abstract void Terminate();

		// Token: 0x0600171F RID: 5919 RVA: 0x000CB7F5 File Offset: 0x000C99F5
		public float GetLatestScore()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000CB7FD File Offset: 0x000C99FD
		public List<BehaviorOption> CalculateUtility()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001721 RID: 5921
		public abstract void SetCurrentTarget(Target target);

		// Token: 0x06001722 RID: 5922 RVA: 0x000CB808 File Offset: 0x000C9A08
		public bool IsPositional()
		{
			return false;
		}

		// Token: 0x06001723 RID: 5923
		public abstract void ApplyBehaviorParams();

		// Token: 0x04000C84 RID: 3204
		protected HumanAIComponent AIComponent;

		// Token: 0x04000C85 RID: 3205
		protected Agent Agent;
	}
}
