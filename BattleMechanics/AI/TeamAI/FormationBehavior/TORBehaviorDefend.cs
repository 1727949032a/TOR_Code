using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior
{
	// Token: 0x020002A7 RID: 679
	public class TORBehaviorDefend : BehaviorDefend
	{
		// Token: 0x060016A1 RID: 5793 RVA: 0x000C8AE7 File Offset: 0x000C6CE7
		public TORBehaviorDefend(Formation formation)
			: base(formation)
		{
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000C8AF4 File Offset: 0x000C6CF4
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			bool flag = (double)base.Formation.CachedAveragePosition.DistanceSquared(base.CurrentOrder.GetPosition(base.Formation)) < 100.0;
			if (flag)
			{
				bool hasShield = base.Formation.QuerySystem.HasShield;
				if (hasShield)
				{
					base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
				}
				else
				{
					FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
					bool flag2 = ((cachedClosestEnemyFormation != null) ? cachedClosestEnemyFormation.Formation : null) != null && (double)base.Formation.CachedAveragePosition.DistanceSquared(base.Formation.CachedClosestEnemyFormation.Formation.CachedAveragePosition) > 100.0 && (double)base.Formation.QuerySystem.UnderRangedAttackRatio > 0.200000002980232 - ((base.Formation.ArrangementOrder.OrderEnum == ArrangementOrder.ArrangementOrderEnum.Loose) ? 0.100000001490116 : 0.0);
					if (flag2)
					{
						base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
					}
				}
				bool flag3 = this.TacticalDefendPosition == null;
				if (!flag3)
				{
					bool flag4 = this.TacticalDefendPosition.TacticalPositionType == TacticalPosition.TacticalPositionTypeEnum.ChokePoint;
					if (flag4)
					{
						base.Formation.SetFormOrder(FormOrder.FormOrderCustom(this.TacticalDefendPosition.Width), true);
					}
				}
			}
			else
			{
				base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
				base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
				base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			}
		}
	}
}
