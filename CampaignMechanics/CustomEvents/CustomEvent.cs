using System;

namespace TOR_Core.CampaignMechanics.CustomEvents
{
	// Token: 0x020001FA RID: 506
	public class CustomEvent
	{
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0009DB11 File Offset: 0x0009BD11
		// (set) Token: 0x0600110E RID: 4366 RVA: 0x0009DB19 File Offset: 0x0009BD19
		public string StringId { get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0009DB22 File Offset: 0x0009BD22
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x0009DB2A File Offset: 0x0009BD2A
		public CustomEventFrequency Frequency { get; private set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0009DB33 File Offset: 0x0009BD33
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x0009DB3B File Offset: 0x0009BD3B
		public int Cooldown { get; private set; }

		// Token: 0x06001113 RID: 4371 RVA: 0x0009DB44 File Offset: 0x0009BD44
		public CustomEvent(string stringId, CustomEventFrequency frequency, int cooldown, Func<bool> condition, Action consequence)
		{
			this.StringId = stringId;
			this.Frequency = frequency;
			this.Cooldown = cooldown;
			this._condition = condition;
			this._consequence = consequence;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0009DB78 File Offset: 0x0009BD78
		public bool DoesConditionHold()
		{
			bool flag = this._condition != null;
			return flag && this._condition();
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0009DBA8 File Offset: 0x0009BDA8
		public void Trigger()
		{
			bool flag = this._consequence != null;
			if (flag)
			{
				this._consequence();
			}
		}

		// Token: 0x04000A07 RID: 2567
		private Func<bool> _condition;

		// Token: 0x04000A08 RID: 2568
		private Action _consequence;
	}
}
