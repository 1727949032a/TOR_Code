using System;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior
{
	// Token: 0x020002BF RID: 703
	public class KeepSafeAgentTacticalBehavior : AbstractAgentTacticalBehavior
	{
		// Token: 0x06001735 RID: 5941 RVA: 0x000CBB1E File Offset: 0x000C9D1E
		public KeepSafeAgentTacticalBehavior(Agent agent, HumanAIComponent aiComponent)
			: base(agent, aiComponent)
		{
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000CBB2C File Offset: 0x000C9D2C
		public override void Tick()
		{
			Formation formation = this.Agent.Formation;
			BehaviorComponent behaviorComponent;
			if (formation == null)
			{
				behaviorComponent = null;
			}
			else
			{
				FormationAI ai = formation.AI;
				behaviorComponent = ((ai != null) ? ai.ActiveBehavior : null);
			}
			BehaviorComponent behaviorComponent2 = behaviorComponent;
			bool flag = this.Agent.Team.GeneralAgent == this.Agent && this.Agent.Team.HasTeamAi && behaviorComponent2 != null && behaviorComponent2.GetType() == typeof(BehaviorCharge);
			if (flag)
			{
				this.Agent.Formation.AI.SetBehaviorWeight<BehaviorCharge>(0f);
			}
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x000CBBC4 File Offset: 0x000C9DC4
		public override void Terminate()
		{
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x000CBBC8 File Offset: 0x000C9DC8
		public override void ApplyBehaviorParams()
		{
			OrderType? movementOrderType = base.GetMovementOrderType();
			bool flag = movementOrderType != null && (movementOrderType.GetValueOrDefault() == OrderType.Charge || movementOrderType.GetValueOrDefault() == OrderType.ChargeWithTarget);
			if (!flag)
			{
				this.AIComponent.SetBehaviorValueSet(HumanAIComponent.BehaviorValueSet.DefaultDetached);
			}
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x000CBC17 File Offset: 0x000C9E17
		public override void SetCurrentTarget(Target target)
		{
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x000CBC1C File Offset: 0x000C9E1C
		protected bool ShouldAgentSkirmish()
		{
			Agent agent = this.Agent;
			FormationQuerySystem formationQuerySystem;
			if (agent == null)
			{
				formationQuerySystem = null;
			}
			else
			{
				Formation formation = agent.Formation;
				formationQuerySystem = ((formation != null) ? formation.QuerySystem : null);
			}
			FormationQuerySystem formationQuerySystem2 = formationQuerySystem;
			float? num = ((formationQuerySystem2 != null) ? new float?(formationQuerySystem2.LocalAllyPower) : null);
			float? num2 = num;
			float num3 = (float)20;
			bool flag;
			if (!((num2.GetValueOrDefault() < num3) & (num2 != null)))
			{
				num2 = num;
				float? num4 = ((formationQuerySystem2 != null) ? new float?(formationQuerySystem2.LocalEnemyPower / (float)2) : null);
				flag = (num2.GetValueOrDefault() < num4.GetValueOrDefault()) & ((num2 != null) & (num4 != null));
			}
			else
			{
				flag = true;
			}
			return flag;
		}
	}
}
