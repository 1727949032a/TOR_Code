using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C5 RID: 709
	public class MissileCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x000CC688 File Offset: 0x000CA888
		public MissileCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.1f;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x000CC6A0 File Offset: 0x000CA8A0
		protected override Target UpdateTarget(Target target)
		{
			Formation formation = this.CurrentTarget.Formation;
			bool flag = formation.CountOfUnitsWithoutDetachedOnes < 1;
			Target target2;
			if (flag)
			{
				target2 = target;
			}
			else
			{
				bool flag2 = formation.CountOfUnitsWithoutDetachedOnes > 10;
				if (flag2)
				{
					Agent randomAgent = CommonAIFunctions.GetRandomAgent(formation);
					bool flag3 = randomAgent != null;
					if (flag3)
					{
						target.Agent = randomAgent;
						Vec3 vec = randomAgent.Position;
						vec += base.ComputeSpellAngleVelocityCorrection(randomAgent.Position, randomAgent.Velocity);
						target.SelectedWorldPosition = vec;
					}
				}
				else
				{
					Agent agent = ((formation != null) ? formation.GetMedianAgent(true, false, formation.GetAveragePositionOfUnits(true, false)) : null);
					bool flag4 = agent != null;
					if (flag4)
					{
						target.Agent = agent;
					}
				}
				target2 = target;
			}
			return target2;
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000CC760 File Offset: 0x000CA960
		protected override bool HaveLineOfSightToTarget(Target target)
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
				positionPrioritizeCalculated.z += 0.75f;
				Vec3 vec = this.Agent.Position;
				float num = vec.Distance(positionPrioritizeCalculated);
				bool flag3 = num < this.AbilityTemplate.MinDistance || num > this.AbilityTemplate.MaxDistance;
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					Vec3 vec2 = this.Agent.Position + new Vec3(0f, 0f, this.Agent.GetEyeGlobalHeight(), -1f);
					Agent agent;
					float num3;
					using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
					{
						float num2;
						agent = Mission.Current.RayCastForClosestAgent(vec2, positionPrioritizeCalculated, this.Agent.Index, 0.25f, out num2);
						WeakGameEntity weakGameEntity;
						Mission.Current.Scene.RayCastForClosestEntityOrTerrain(vec2, positionPrioritizeCalculated, out num3, out vec, out weakGameEntity, 0.25f, BodyFlags.CommonFocusRayCastExcludeFlags);
					}
					vec = this.Agent.GetChestGlobalPosition();
					bool flag4;
					if (vec.Distance(positionPrioritizeCalculated) > 1f && (float.IsNaN(num3) || num3 > 1f))
					{
						if (agent != null && !agent.IsEnemyOf(this.Agent))
						{
							vec = agent.GetChestGlobalPosition();
							if (vec.Distance(positionPrioritizeCalculated) >= 4f)
							{
								goto IL_017F;
							}
						}
						flag4 = float.IsNaN(num3) || Math.Abs(num3 - positionPrioritizeCalculated.Distance(vec2)) < 0.3f;
						goto IL_0180;
					}
					IL_017F:
					flag4 = false;
					IL_0180:
					flag2 = flag4;
				}
			}
			return flag2;
		}
	}
}
