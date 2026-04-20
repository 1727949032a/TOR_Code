using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.AI.TeamAI.FormationBehavior
{
	// Token: 0x020002A6 RID: 678
	public abstract class TORBehaviorBase : BehaviorComponent
	{
		// Token: 0x06001693 RID: 5779 RVA: 0x000C880C File Offset: 0x000C6A0C
		protected TORBehaviorBase(Formation formation, float coherence, BehaviorType behaviorType)
			: base(formation)
		{
			base.BehaviorCoherence = coherence;
			this.CalculateCurrentOrder();
			this.BehaviorType = behaviorType;
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x000C8870 File Offset: 0x000C6A70
		protected sealed override void CalculateCurrentOrder()
		{
			this.CalculateFormationQueryData();
			this.CalculateMovementOrder();
			this.CalculateFacingOrder();
			this.CalculateArrangementOrder();
			this.CalculateFiringOrder();
			this.CalculateFormOrder();
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x000C88A0 File Offset: 0x000C6AA0
		private void CalculateFormationQueryData()
		{
			this.FormationQueryData.IsFormationFightingInMelee = base.Formation.IsFightingInMelee(0.3f);
			this.FormationQueryData.IsFormationBeingChargedByCav = base.Formation.IsFormationBeingChargedByCavalry(30f, 2f);
			this.FormationQueryData.IsFormationDispersed = base.Formation.IsFormationDispersed(out this.ReformPosition, this.GetModifierForDispersedness());
			Formation targetFormation = base.Formation.TargetFormation;
			bool flag = targetFormation != null && targetFormation.CountOfUnits > 0;
			if (flag)
			{
				this.FormationQueryData.TargetFormation = base.Formation.TargetFormation;
			}
			else
			{
				FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
				bool flag2;
				if (cachedClosestEnemyFormation == null)
				{
					flag2 = false;
				}
				else
				{
					Formation formation = cachedClosestEnemyFormation.Formation;
					int? num = ((formation != null) ? new int?(formation.CountOfUnits) : null);
					int num2 = 0;
					flag2 = (num.GetValueOrDefault() > num2) & (num != null);
				}
				bool flag3 = flag2;
				if (flag3)
				{
					this.FormationQueryData.TargetFormation = base.Formation.CachedClosestEnemyFormation.Formation;
				}
				else
				{
					FormationQuerySystem medianTargetFormation = base.Formation.Team.QuerySystem.MedianTargetFormation;
					this.FormationQueryData.TargetFormation = ((medianTargetFormation != null) ? medianTargetFormation.Formation : null);
				}
			}
		}

		// Token: 0x06001696 RID: 5782
		protected abstract void CalculateMovementOrder();

		// Token: 0x06001697 RID: 5783
		protected abstract void CalculateFacingOrder();

		// Token: 0x06001698 RID: 5784
		protected abstract void CalculateArrangementOrder();

		// Token: 0x06001699 RID: 5785
		protected abstract void CalculateFiringOrder();

		// Token: 0x0600169A RID: 5786
		protected abstract void CalculateFormOrder();

		// Token: 0x0600169B RID: 5787 RVA: 0x000C89D7 File Offset: 0x000C6BD7
		protected sealed override void OnBehaviorActivatedAux()
		{
			this.SetOrders();
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x000C89E0 File Offset: 0x000C6BE0
		public sealed override void TickOccasionally()
		{
			this.SetOrders();
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000C89EC File Offset: 0x000C6BEC
		private void SetOrders()
		{
			bool flag = base.Formation.AI.ActiveBehavior == this;
			if (flag)
			{
				this.CalculateCurrentOrder();
				base.Formation.SetMovementOrder(base.CurrentOrder);
				base.Formation.SetFacingOrder(this.CurrentFacingOrder);
				base.Formation.SetArrangementOrder(this.CurrentArrangementOrder);
				base.Formation.SetFiringOrder(this.CurrentFiringOrder);
				base.Formation.SetFormOrder(this.CurrentFormOrder, true);
				this.OnAfterOrdersSet();
			}
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000C8A7C File Offset: 0x000C6C7C
		protected virtual void OnAfterOrdersSet()
		{
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000C8A80 File Offset: 0x000C6C80
		protected override float GetAiWeight()
		{
			bool flag = this.BehaviorType == BehaviorType.CombatBehavior && this.FormationQueryData.TargetFormation == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000C8ABC File Offset: 0x000C6CBC
		protected virtual float GetModifierForDispersedness()
		{
			FormationClass physicalClass = base.Formation.PhysicalClass;
			FormationClass formationClass = physicalClass;
			if (formationClass > FormationClass.HorseArcher)
			{
			}
			return 1f;
		}

		// Token: 0x04000C53 RID: 3155
		protected ArrangementOrder CurrentArrangementOrder = ArrangementOrder.ArrangementOrderLine;

		// Token: 0x04000C54 RID: 3156
		protected FiringOrder CurrentFiringOrder = FiringOrder.FiringOrderFireAtWill;

		// Token: 0x04000C55 RID: 3157
		protected FormOrder CurrentFormOrder = FormOrder.FormOrderWide;

		// Token: 0x04000C56 RID: 3158
		protected TORFormationQueryData FormationQueryData = default(TORFormationQueryData);

		// Token: 0x04000C57 RID: 3159
		protected WorldPosition ReformPosition = WorldPosition.Invalid;

		// Token: 0x04000C58 RID: 3160
		protected readonly BehaviorType BehaviorType;
	}
}
