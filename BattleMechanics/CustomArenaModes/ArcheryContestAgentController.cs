using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.CustomArenaModes
{
	// Token: 0x02000290 RID: 656
	public class ArcheryContestAgentController : AgentController
	{
		// Token: 0x060015E2 RID: 5602 RVA: 0x000C1F0C File Offset: 0x000C010C
		public void OnTick()
		{
			bool flag = !base.Owner.IsAIControlled;
			if (!flag)
			{
				this.UpdateTarget();
			}
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x000C1F36 File Offset: 0x000C0136
		public void SetTargets(List<DestructableComponent> targetList)
		{
			this._targetList = targetList;
			this._target = null;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x000C1F48 File Offset: 0x000C0148
		private void UpdateTarget()
		{
			bool flag = this._target == null || this._target.IsDestroyed;
			if (flag)
			{
				this.SelectNewTarget();
			}
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x000C1F7C File Offset: 0x000C017C
		private void SelectNewTarget()
		{
			bool isPlayerControlled = base.Owner.IsPlayerControlled;
			if (!isPlayerControlled)
			{
				List<KeyValuePair<float, DestructableComponent>> list = new List<KeyValuePair<float, DestructableComponent>>();
				foreach (DestructableComponent destructableComponent in this._targetList)
				{
					float score = this.GetScore(destructableComponent);
					bool flag = score > 0f;
					if (flag)
					{
						list.Add(new KeyValuePair<float, DestructableComponent>(score, destructableComponent));
					}
				}
				bool flag2 = list.Count == 0;
				if (flag2)
				{
					this._target = null;
					base.Owner.DisableScriptedCombatMovement();
					WorldPosition worldPosition = base.Owner.GetWorldPosition();
					base.Owner.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
				}
				else
				{
					List<KeyValuePair<float, DestructableComponent>> list2 = list.OrderByDescending(delegate(KeyValuePair<float, DestructableComponent> x)
					{
						KeyValuePair<float, DestructableComponent> keyValuePair = x;
						return keyValuePair.Key;
					}).ToList<KeyValuePair<float, DestructableComponent>>();
					this._target = list2.MaxBy((KeyValuePair<float, DestructableComponent> x) => x.Key).Value;
				}
				bool flag3 = this._target != null;
				if (flag3)
				{
					base.Owner.SetScriptedTargetEntity(this._target.GameEntity, Agent.AISpecialCombatModeFlags.IgnoreAmmoLimitForRangeCalculation, false);
				}
			}
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x000C20E4 File Offset: 0x000C02E4
		private float GetScore(DestructableComponent target)
		{
			bool flag = !target.IsDestroyed;
			float num;
			if (flag)
			{
				num = 1f / base.Owner.Position.DistanceSquared(target.GameEntity.GlobalPosition);
			}
			else
			{
				num = 0f;
			}
			return num;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000C2134 File Offset: 0x000C0334
		public void OnTargetHit(Agent agent, DestructableComponent target)
		{
			bool flag = agent == base.Owner || target == this._target;
			if (flag)
			{
				this.SelectNewTarget();
			}
		}

		// Token: 0x04000BCA RID: 3018
		private List<DestructableComponent> _targetList;

		// Token: 0x04000BCB RID: 3019
		private DestructableComponent _target;
	}
}
