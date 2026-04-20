using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior;
using TOR_Core.BattleMechanics.AI.CastingAI.Components;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C0 RID: 704
	public abstract class AbstractAgentCastingBehavior : IAgentBehavior
	{
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x000CBCC7 File Offset: 0x000C9EC7
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x000CBCCF File Offset: 0x000C9ECF
		public List<BehaviorOption> LatestScores { get; private set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x000CBCD8 File Offset: 0x000C9ED8
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x000CBCE0 File Offset: 0x000C9EE0
		public AbstractAgentTacticalBehavior TacticalBehavior { get; protected set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x000CBCEC File Offset: 0x000C9EEC
		public WizardAIComponent Component
		{
			get
			{
				WizardAIComponent wizardAIComponent;
				if ((wizardAIComponent = this._component) == null)
				{
					wizardAIComponent = (this._component = this.Agent.GetComponent<WizardAIComponent>());
				}
				return wizardAIComponent;
			}
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x000CBD18 File Offset: 0x000C9F18
		protected AbstractAgentCastingBehavior(Agent agent, AbilityTemplate abilityTemplate, int abilityIndex)
		{
			this.Agent = agent;
			this.AbilityIndex = abilityIndex;
			bool flag = abilityTemplate != null;
			if (flag)
			{
				this._abilityRange = (int)(abilityTemplate.BaseMovementSpeed * abilityTemplate.Duration) - 1;
			}
			this.AbilityTemplate = abilityTemplate;
			this._axisList = AgentCastingBehaviorConfiguration.UtilityByType[base.GetType()](this);
			this.TacticalBehavior = new KeepSafeAgentTacticalBehavior(this.Agent, this.Agent.GetComponent<WizardAIComponent>());
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x000CBDB4 File Offset: 0x000C9FB4
		public virtual void Execute()
		{
			bool flag = this.Agent.GetAbility(this.AbilityIndex).IsOnCooldown();
			if (!flag)
			{
				MissionAgentSpawnLogic missionBehavior = Mission.Current.GetMissionBehavior<MissionAgentSpawnLogic>();
				bool flag2 = missionBehavior != null;
				if (flag2)
				{
					bool value = (Traverse.Create(missionBehavior).Field("_spawningReinforcements").GetValue() as bool?).Value;
					bool flag3 = value;
					if (flag3)
					{
						return;
					}
				}
				this.CurrentTarget = this.UpdateTarget(this.CurrentTarget);
				bool flag4 = this.HaveLineOfSightToTarget(this.CurrentTarget);
				if (flag4)
				{
					this.Agent.SelectAbility(this.AbilityIndex);
					this.CastSpellAtCurrentTarget();
				}
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x000CBE68 File Offset: 0x000CA068
		public virtual void Terminate()
		{
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x000CBE6C File Offset: 0x000CA06C
		protected virtual Target UpdateTarget(Target target)
		{
			return target;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x000CBE80 File Offset: 0x000CA080
		protected virtual bool HaveLineOfSightToTarget(Target target)
		{
			return this.IsTargetWithinAbilityRange(target);
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x000CBE9C File Offset: 0x000CA09C
		protected bool IsTargetWithinAbilityRange(Target target)
		{
			Vec3 positionPrioritizeCalculated = target.GetPositionPrioritizeCalculated();
			bool flag = positionPrioritizeCalculated == Vec3.Invalid;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				float num = this.Agent.Position.Distance(positionPrioritizeCalculated);
				flag2 = num <= this.AbilityTemplate.MaxDistance;
			}
			return flag2;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x000CBEF0 File Offset: 0x000CA0F0
		protected virtual void CastSpellAtCurrentTarget()
		{
			TextObject textObject;
			this.Agent.TryCastCurrentAbility(out textObject);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x000CBF0C File Offset: 0x000CA10C
		protected Vec3 ComputeSpellAngleVelocityCorrection(Vec3 targetPosition, Vec3 targetVelocity)
		{
			AbilityEffectType abilityEffectType = this.AbilityTemplate.AbilityEffectType;
			AbilityEffectType abilityEffectType2 = abilityEffectType;
			float num;
			if (abilityEffectType2 - AbilityEffectType.Vortex > 3 && abilityEffectType2 != AbilityEffectType.Bombardment)
			{
				num = ((this.AbilityTemplate.BaseMovementSpeed != 0f) ? (targetPosition.Distance(this.Agent.Position) / this.AbilityTemplate.BaseMovementSpeed) : this.AbilityTemplate.CastTime);
			}
			else
			{
				num = this.AbilityTemplate.CastTime;
			}
			return targetVelocity * num;
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x000CBF94 File Offset: 0x000CA194
		public Mat3 CalculateSpellRotation(Vec3 targetPosition, Vec3 originaPosition)
		{
			Vec3 vec = targetPosition - originaPosition;
			return Mat3.CreateMat3WithForward(in vec);
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x000CBFB8 File Offset: 0x000CA1B8
		public virtual List<BehaviorOption> CalculateUtility()
		{
			this.LatestScores = (from target in AgentCastingBehaviorConfiguration.FindTargets(this.Agent, this.AbilityTemplate).Select(delegate(Target target)
				{
					target.UtilityValue = this.CalculateUtility(target);
					return target;
				})
				select new BehaviorOption
				{
					Target = target,
					Behavior = this,
					UtilityValue = target.UtilityValue
				}).ToList<BehaviorOption>();
			return this.LatestScores;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x000CC010 File Offset: 0x000CA210
		protected virtual float CalculateUtility(Target target)
		{
			Ability ability = this.Agent.GetAbility(this.AbilityIndex);
			TextObject textObject;
			bool flag = ability.IsOnCooldown() || !ability.CanCast(this.Agent, out textObject) || (target.Formation == null && target.TacticalPosition == null);
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = ((this.Component.CurrentCastingBehavior == this && target.Formation == this.CurrentTarget.Formation) ? this.Hysteresis : 0f);
				num = this._axisList.GeometricMean(target) + num2;
			}
			return num;
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x000CC0B0 File Offset: 0x000CA2B0
		public void SetCurrentTarget(Target target)
		{
			this.CurrentTarget = target;
		}

		// Token: 0x04000C8A RID: 3210
		private WizardAIComponent _component;

		// Token: 0x04000C8B RID: 3211
		public Agent Agent;

		// Token: 0x04000C8C RID: 3212
		protected float Hysteresis = 0.2f;

		// Token: 0x04000C8D RID: 3213
		private readonly int _abilityRange;

		// Token: 0x04000C8E RID: 3214
		public readonly AbilityTemplate AbilityTemplate;

		// Token: 0x04000C8F RID: 3215
		protected readonly int AbilityIndex;

		// Token: 0x04000C90 RID: 3216
		private readonly List<Axis> _axisList;

		// Token: 0x04000C91 RID: 3217
		public Target CurrentTarget = new Target();
	}
}
