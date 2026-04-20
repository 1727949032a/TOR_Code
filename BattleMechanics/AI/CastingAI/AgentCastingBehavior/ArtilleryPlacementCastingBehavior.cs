using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.AbilitySystem;
using TOR_Core.BattleMechanics.AI.CastingAI.AgentTacticalBehavior;
using TOR_Core.BattleMechanics.AI.CommonAIFunctions;
using TOR_Core.BattleMechanics.Artillery;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.CastingAI.AgentCastingBehavior
{
	// Token: 0x020002C4 RID: 708
	public class ArtilleryPlacementCastingBehavior : AbstractAgentCastingBehavior
	{
		// Token: 0x06001756 RID: 5974 RVA: 0x000CC36B File Offset: 0x000CA56B
		public ArtilleryPlacementCastingBehavior(Agent agent, AbilityTemplate template, int abilityIndex)
			: base(agent, template, abilityIndex)
		{
			this.Hysteresis = 0.1f;
			base.TacticalBehavior = new AdjacentAoETacticalBehavior(agent, base.Component, this);
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000CC398 File Offset: 0x000CA598
		public override void Execute()
		{
			bool flag = this.CurrentTarget.TacticalPosition == null;
			if (!flag)
			{
				AdjacentAoETacticalBehavior adjacentAoETacticalBehavior = (AdjacentAoETacticalBehavior)base.TacticalBehavior;
				Vec3? vec = ((adjacentAoETacticalBehavior != null) ? new Vec3?(adjacentAoETacticalBehavior.CastingPosition) : null);
				bool flag2 = vec != null && this.Agent.Position.AsVec2.Distance(vec.Value.AsVec2) > 10f;
				if (!flag2)
				{
					base.Execute();
				}
			}
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000CC42C File Offset: 0x000CA62C
		protected override Target UpdateTarget(Target target)
		{
			float num = Math.Max(target.TacticalPosition.Width, 35f);
			Vec3 vec = target.TacticalPosition.Position.GetGroundVec3MT() - this.Agent.Team.QuerySystem.AverageEnemyPosition.ToVec3(0f);
			vec /= vec.Length;
			target.SelectedWorldPosition = target.TacticalPosition.Position.GetGroundVec3MT() + vec.AsVec2.RightVec().ToVec3(0f) * (float)(ArtilleryPlacementCastingBehavior._random.NextDouble() * (double)num - (double)(num / 2f));
			return target;
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000CC4F8 File Offset: 0x000CA6F8
		protected override bool HaveLineOfSightToTarget(Target target)
		{
			IEnumerable<WeakGameEntity> activeEntitiesWithScriptComponentOfType = Mission.Current.GetActiveEntitiesWithScriptComponentOfType<BaseFieldSiegeWeapon>();
			return !activeEntitiesWithScriptComponentOfType.Any((WeakGameEntity entity) => entity.GlobalPosition.Distance(target.SelectedWorldPosition) < 5f);
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x000CC538 File Offset: 0x000CA738
		public override List<BehaviorOption> CalculateUtility()
		{
			List<BehaviorOption> list = new List<BehaviorOption>();
			bool flag = this.CurrentTarget.TacticalPosition == null;
			List<BehaviorOption> list2;
			if (flag)
			{
				this.CurrentTarget.UtilityValue = 0f;
				list2 = list;
			}
			else
			{
				Formation formation2 = this.Agent.Team.GetFormationsIncludingSpecial().ToList<Formation>().Find((Formation formation) => formation.Index == 11);
				Vec3 groundVec3MT = this.CurrentTarget.TacticalPosition.Position.GetGroundVec3MT();
				this.CurrentTarget.UtilityValue = ((Mission.Current.GetArtillerySlotsLeftForTeam(this.Agent.Team) > 0 && ((ItemBoundAbility)this.Agent.GetAbility(this.AbilityIndex)).GetRemainingCharges() > 0 && (this.Agent.Position.Distance(groundVec3MT) < 25f || (formation2 != null && formation2.CurrentPosition.Distance(groundVec3MT.AsVec2) < 20f))) ? 1f : 0f);
				list.Add(new BehaviorOption
				{
					Target = this.CurrentTarget,
					Behavior = this
				});
				list2 = list;
			}
			return list2;
		}

		// Token: 0x04000C94 RID: 3220
		private static Random _random = new Random();
	}
}
