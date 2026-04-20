using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.Components
{
	// Token: 0x020002BB RID: 699
	public class WizardAIComponent : HumanAIComponent
	{
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x000CB49C File Offset: 0x000C969C
		public List<IAgentBehavior> AvailableCastingBehaviors
		{
			get
			{
				List<IAgentBehavior> list;
				if ((list = this._availableCastingBehaviors) == null)
				{
					list = (this._availableCastingBehaviors = new List<IAgentBehavior>(AgentCastingBehaviorConfiguration.PrepareCastingBehaviors(this.Agent)));
				}
				return list;
			}
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x000CB4CC File Offset: 0x000C96CC
		public WizardAIComponent(Agent agent)
			: base(agent)
		{
			List<HumanAIComponent> list = agent.Components.OfType<HumanAIComponent>().ToList<HumanAIComponent>();
			foreach (HumanAIComponent humanAIComponent in list)
			{
				agent.RemoveComponent(humanAIComponent);
			}
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000CB550 File Offset: 0x000C9750
		public override void OnTick(float dt)
		{
			bool isPaused = this.Agent.IsPaused;
			if (!isPaused)
			{
				this._dtSinceLastOccasional += dt;
				bool flag = this._dtSinceLastOccasional >= WizardAIComponent.EvalInterval;
				if (flag)
				{
					this.TickOccasionally();
				}
				Agent agent = this.Agent;
				bool flag2;
				if (agent == null)
				{
					flag2 = true;
				}
				else
				{
					Formation formation = agent.Formation;
					flag2 = ((formation != null) ? new OrderType?(formation.FiringOrder.OrderType) : null).GetValueOrDefault() != OrderType.HoldFire;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					AbstractAgentCastingBehavior currentCastingBehavior = this.CurrentCastingBehavior;
					if (currentCastingBehavior != null)
					{
						AbstractAgentTacticalBehavior tacticalBehavior = currentCastingBehavior.TacticalBehavior;
						if (tacticalBehavior != null)
						{
							tacticalBehavior.Execute();
						}
					}
					AbstractAgentCastingBehavior currentCastingBehavior2 = this.CurrentCastingBehavior;
					if (currentCastingBehavior2 != null)
					{
						currentCastingBehavior2.Execute();
					}
				}
				else
				{
					AbstractAgentCastingBehavior currentCastingBehavior3 = this.CurrentCastingBehavior;
					if (currentCastingBehavior3 != null)
					{
						currentCastingBehavior3.Terminate();
					}
					AbstractAgentCastingBehavior currentCastingBehavior4 = this.CurrentCastingBehavior;
					if (currentCastingBehavior4 != null)
					{
						AbstractAgentTacticalBehavior tacticalBehavior2 = currentCastingBehavior4.TacticalBehavior;
						if (tacticalBehavior2 != null)
						{
							tacticalBehavior2.Terminate();
						}
					}
				}
			}
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000CB649 File Offset: 0x000C9849
		private void TickOccasionally()
		{
			this._dtSinceLastOccasional = 0f;
			this.CurrentCastingBehavior = this.DetermineBehavior(this.AvailableCastingBehaviors, this.CurrentCastingBehavior);
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000CB670 File Offset: 0x000C9870
		private AbstractAgentCastingBehavior DetermineBehavior(List<IAgentBehavior> availableCastingBehaviors, AbstractAgentCastingBehavior current)
		{
			BehaviorOption behaviorOption = DecisionManager.EvaluateCastingBehaviors(availableCastingBehaviors);
			bool flag = behaviorOption.Behavior != current;
			if (flag)
			{
				if (current != null)
				{
					current.Terminate();
				}
				if (current != null)
				{
					AbstractAgentTacticalBehavior tacticalBehavior = current.TacticalBehavior;
					if (tacticalBehavior != null)
					{
						tacticalBehavior.Terminate();
					}
				}
			}
			AbstractAgentCastingBehavior abstractAgentCastingBehavior = behaviorOption.Behavior as AbstractAgentCastingBehavior;
			bool flag2 = abstractAgentCastingBehavior != null;
			if (flag2)
			{
				abstractAgentCastingBehavior.CurrentTarget = behaviorOption.Target;
			}
			return abstractAgentCastingBehavior;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000CB6E4 File Offset: 0x000C98E4
		public void UpdateArtilleryTargetPosition(Target chosenPosition)
		{
			List<IAgentBehavior> list = this.AvailableCastingBehaviors.FindAll((IAgentBehavior behavior) => behavior.GetType() == typeof(ArtilleryPlacementCastingBehavior));
			list.ForEach(delegate(IAgentBehavior behavior)
			{
				behavior.SetCurrentTarget(chosenPosition);
			});
		}

		// Token: 0x04000C7F RID: 3199
		private static readonly Random Rand = new Random();

		// Token: 0x04000C80 RID: 3200
		private static readonly float EvalInterval = 3f;

		// Token: 0x04000C81 RID: 3201
		private float _dtSinceLastOccasional = (float)WizardAIComponent.Rand.NextDouble() * WizardAIComponent.EvalInterval;

		// Token: 0x04000C82 RID: 3202
		public AbstractAgentCastingBehavior CurrentCastingBehavior;

		// Token: 0x04000C83 RID: 3203
		private List<IAgentBehavior> _availableCastingBehaviors;
	}
}
