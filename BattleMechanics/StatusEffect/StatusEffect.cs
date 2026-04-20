using System;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.StatusEffect
{
	// Token: 0x02000279 RID: 633
	public class StatusEffect : IDisposable, IEquatable<StatusEffect>
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x000BC530 File Offset: 0x000BA730
		public StatusEffectTemplate Template { get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x000BC538 File Offset: 0x000BA738
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x000BC540 File Offset: 0x000BA740
		public int CastId { get; set; } = -1;

		// Token: 0x06001529 RID: 5417 RVA: 0x000BC549 File Offset: 0x000BA749
		public StatusEffect(StatusEffectTemplate template, Agent applierAgent, int castId = -1)
		{
			this.Template = template;
			this.ApplierAgent = applierAgent;
			this.CastId = castId;
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x000BC582 File Offset: 0x000BA782
		public void Dispose()
		{
			this.ApplierAgent = null;
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x000BC58C File Offset: 0x000BA78C
		public bool Equals(StatusEffect other)
		{
			return this.Template.StringID == other.Template.StringID;
		}

		// Token: 0x04000B4D RID: 2893
		public Agent ApplierAgent = null;

		// Token: 0x04000B4E RID: 2894
		public float CurrentDuration = 0f;
	}
}
