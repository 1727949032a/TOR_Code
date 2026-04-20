using System;

namespace TOR_Core.AbilitySystem.CrossHairs
{
	// Token: 0x02000325 RID: 805
	public interface ICrosshair
	{
		// Token: 0x06001A7D RID: 6781
		void Show();

		// Token: 0x06001A7E RID: 6782
		void Hide();

		// Token: 0x06001A7F RID: 6783
		void Tick();

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001A80 RID: 6784
		bool IsVisible { get; }
	}
}
