using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.CommonAIFunctions
{
	// Token: 0x020002AE RID: 686
	public static class CommonAIStateFunctions
	{
		// Token: 0x060016C1 RID: 5825 RVA: 0x000C9434 File Offset: 0x000C7634
		public unsafe static bool CanAgentMoveFreely(Agent agent)
		{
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
			bool flag;
			if (movementOrder2 != null)
			{
				if (movementOrder2.Value.OrderType != OrderType.Charge && movementOrder2.Value.OrderType != OrderType.ChargeWithTarget)
				{
					if (agent == null)
					{
						flag = false;
					}
					else
					{
						Formation formation2 = agent.Formation;
						bool? flag2;
						if (formation2 == null)
						{
							flag2 = null;
						}
						else
						{
							FormationAI ai = formation2.AI;
							if (ai == null)
							{
								flag2 = null;
							}
							else
							{
								BehaviorComponent activeBehavior = ai.ActiveBehavior;
								flag2 = ((activeBehavior != null) ? new bool?(activeBehavior.GetType().Name.Contains("Skirmish")) : null);
							}
						}
						bool? flag3 = flag2;
						flag = flag3.GetValueOrDefault();
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}
	}
}
