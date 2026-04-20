using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TOR_Core.BattleMechanics.DamageSystem;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.SpellCasting
{
	// Token: 0x020002ED RID: 749
	public class SpellCastSession
	{
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x000D5A02 File Offset: 0x000D3C02
		public int CastID { get; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x000D5A0A File Offset: 0x000D3C0A
		public Agent Caster { get; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001931 RID: 6449 RVA: 0x000D5A12 File Offset: 0x000D3C12
		public Hero CasterHero { get; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x000D5A1A File Offset: 0x000D3C1A
		public AbilityTemplate AbilityTemplate { get; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x000D5A22 File Offset: 0x000D3C22
		// (set) Token: 0x06001934 RID: 6452 RVA: 0x000D5A2A File Offset: 0x000D3C2A
		public DamageType PrimaryDamageType { get; private set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x000D5A33 File Offset: 0x000D3C33
		// (set) Token: 0x06001936 RID: 6454 RVA: 0x000D5A3B File Offset: 0x000D3C3B
		public int TotalDamageDealt { get; private set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x000D5A44 File Offset: 0x000D3C44
		// (set) Token: 0x06001938 RID: 6456 RVA: 0x000D5A4C File Offset: 0x000D3C4C
		public int TotalDamageAbsorbed { get; private set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x000D5A55 File Offset: 0x000D3C55
		// (set) Token: 0x0600193A RID: 6458 RVA: 0x000D5A5D File Offset: 0x000D3C5D
		public int TotalFriendlyFireDamage { get; private set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x000D5A66 File Offset: 0x000D3C66
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x000D5A6E File Offset: 0x000D3C6E
		public int TotalHealingDone { get; private set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x000D5A77 File Offset: 0x000D3C77
		// (set) Token: 0x0600193E RID: 6462 RVA: 0x000D5A7F File Offset: 0x000D3C7F
		public int TickCount { get; private set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x000D5A88 File Offset: 0x000D3C88
		public int AgentsDamagedCount
		{
			get
			{
				return this._agentsDamaged.Count;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x000D5A95 File Offset: 0x000D3C95
		public int AgentsHealedCount
		{
			get
			{
				return this._agentsHealed.Count;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x000D5AA2 File Offset: 0x000D3CA2
		public int AgentsKilledCount
		{
			get
			{
				return this._agentsKilled.Count;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x000D5AAF File Offset: 0x000D3CAF
		public int AgentsFriendlyFiredCount
		{
			get
			{
				return this._agentsFriendlyFired.Count;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x000D5ABC File Offset: 0x000D3CBC
		public int AgentsFriendlyKilledCount
		{
			get
			{
				return this._agentsFriendlyKilled.Count;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x000D5AC9 File Offset: 0x000D3CC9
		public int AgentsAffectedByStatusEffectsCount
		{
			get
			{
				return this._agentsAffectedByStatusEffects.Count;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x000D5AD6 File Offset: 0x000D3CD6
		// (set) Token: 0x06001946 RID: 6470 RVA: 0x000D5ADE File Offset: 0x000D3CDE
		public int StatusEffectsApplied { get; private set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x000D5AE7 File Offset: 0x000D3CE7
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x000D5AEF File Offset: 0x000D3CEF
		public float EarliestCollectTime { get; private set; }

		// Token: 0x06001949 RID: 6473 RVA: 0x000D5AF8 File Offset: 0x000D3CF8
		public SpellCastSession(int castId, Agent caster, AbilityTemplate abilityTemplate)
		{
			this.CastID = castId;
			this.Caster = caster;
			this.AbilityTemplate = abilityTemplate;
			this.PrimaryDamageType = DamageType.Physical;
			bool flag = Game.Current.GameType is Campaign && caster != null && caster.IsHero;
			if (flag)
			{
				this.CasterHero = caster.GetHero();
			}
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x000D5BA0 File Offset: 0x000D3DA0
		public void BookDamage(Agent victim, int damageDealt, int damageAbsorbed, DamageType damageType)
		{
			bool flag = victim == null;
			if (!flag)
			{
				bool flag2 = this.Caster != null && victim.Team == this.Caster.Team;
				bool flag3 = flag2;
				if (flag3)
				{
					this._agentsFriendlyFired.Add(victim.Index);
					this.TotalFriendlyFireDamage += damageDealt;
				}
				else
				{
					this._agentsDamaged.Add(victim.Index);
					this.TotalDamageDealt += damageDealt;
				}
				this.TotalDamageAbsorbed += damageAbsorbed;
				this.PrimaryDamageType = damageType;
			}
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x000D5C40 File Offset: 0x000D3E40
		public void BookHealing(Agent target, int healingDone)
		{
			bool flag = target != null;
			if (flag)
			{
				this._agentsHealed.Add(target.Index);
			}
			this.TotalHealingDone += healingDone;
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x000D5C7C File Offset: 0x000D3E7C
		public void BookKill(Agent victim)
		{
			bool flag = victim == null;
			if (!flag)
			{
				bool flag2 = this.Caster != null && victim.Team == this.Caster.Team;
				bool flag3 = flag2;
				if (flag3)
				{
					this._agentsFriendlyKilled.Add(victim.Index);
				}
				else
				{
					this._agentsKilled.Add(victim.Index);
				}
			}
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x000D5CE4 File Offset: 0x000D3EE4
		public void BookStatusEffect(Agent target)
		{
			int statusEffectsApplied = this.StatusEffectsApplied;
			this.StatusEffectsApplied = statusEffectsApplied + 1;
			bool flag = target != null;
			if (flag)
			{
				this._agentsAffectedByStatusEffects.Add(target.Index);
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x000D5D20 File Offset: 0x000D3F20
		public void RecordTick()
		{
			int tickCount = this.TickCount;
			this.TickCount = tickCount + 1;
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x000D5D40 File Offset: 0x000D3F40
		public void ExtendCollectTime(float duration)
		{
			float num = Mission.Current.CurrentTime + duration + 1f;
			bool flag = num > this.EarliestCollectTime;
			if (flag)
			{
				this.EarliestCollectTime = num;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x000D5D78 File Offset: 0x000D3F78
		public bool IsReadyToCollect
		{
			get
			{
				return Mission.Current == null || Mission.Current.CurrentTime >= this.EarliestCollectTime;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x000D5D99 File Offset: 0x000D3F99
		public bool HasData
		{
			get
			{
				return this.TotalDamageDealt > 0 || this.TotalHealingDone > 0 || this.StatusEffectsApplied > 0;
			}
		}

		// Token: 0x04000DA0 RID: 3488
		private readonly HashSet<int> _agentsDamaged = new HashSet<int>();

		// Token: 0x04000DA1 RID: 3489
		private readonly HashSet<int> _agentsHealed = new HashSet<int>();

		// Token: 0x04000DA2 RID: 3490
		private readonly HashSet<int> _agentsKilled = new HashSet<int>();

		// Token: 0x04000DA3 RID: 3491
		private readonly HashSet<int> _agentsAffectedByStatusEffects = new HashSet<int>();

		// Token: 0x04000DA4 RID: 3492
		private readonly HashSet<int> _agentsFriendlyFired = new HashSet<int>();

		// Token: 0x04000DA5 RID: 3493
		private readonly HashSet<int> _agentsFriendlyKilled = new HashSet<int>();
	}
}
