using System;
using System.Linq;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior
{
	// Token: 0x020002A8 RID: 680
	public class TORBehaviorProtectArtillery : BehaviorComponent
	{
		// Token: 0x060016A3 RID: 5795 RVA: 0x000C8CA6 File Offset: 0x000C6EA6
		public TORBehaviorProtectArtillery(Formation formation)
			: base(formation)
		{
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000C8CB4 File Offset: 0x000C6EB4
		public override void TickOccasionally()
		{
			Formation formation = this.FindArtilleryFormation();
			bool flag = formation == null;
			if (!flag)
			{
				FormationQuerySystem cachedClosestEnemyFormation = formation.CachedClosestEnemyFormation;
				Formation formation2 = ((cachedClosestEnemyFormation != null) ? cachedClosestEnemyFormation.Formation : null);
				bool flag2 = formation2 != null && formation2.CachedAveragePosition.Distance(formation.CachedAveragePosition) < 30f;
				if (flag2)
				{
					base.CurrentOrder = MovementOrder.MovementOrderChargeToTarget(formation2);
					base.Formation.SetMovementOrder(base.CurrentOrder);
				}
				Agent medianAgent = formation.GetMedianAgent(false, true, formation.GetAveragePositionOfUnits(true, true));
				bool flag3 = medianAgent != null;
				if (flag3)
				{
					base.CurrentOrder = MovementOrder.MovementOrderFollow(medianAgent);
					base.Formation.SetMovementOrder(base.CurrentOrder);
				}
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000C8D70 File Offset: 0x000C6F70
		private Formation FindArtilleryFormation()
		{
			return base.Formation.Team.GetFormationsIncludingSpecial().ToList<Formation>().Find((Formation formation) => formation.Index == 11);
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000C8DBB File Offset: 0x000C6FBB
		protected override float GetAiWeight()
		{
			return (base.Formation.Index == 12 && this.FindArtilleryFormation() != null) ? 100f : 0f;
		}
	}
}
