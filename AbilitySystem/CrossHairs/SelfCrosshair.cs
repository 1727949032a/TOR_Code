using System;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x0200032B RID: 811
	public class SelfCrosshair : AbilityCrosshair
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x000DDBD6 File Offset: 0x000DBDD6
		public SelfCrosshair(AbilityTemplate template)
			: base(template)
		{
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000DDBE8 File Offset: 0x000DBDE8
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x000DDBF1 File Offset: 0x000DBDF1
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x000DDBF9 File Offset: 0x000DBDF9
		public override bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			protected set
			{
				this._isVisible = value;
			}
		}

		// Token: 0x04000E63 RID: 3683
		private bool _isVisible = false;
	}
}
