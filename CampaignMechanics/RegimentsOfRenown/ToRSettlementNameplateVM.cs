using System;
using SandBox.ViewModelCollection.Nameplate;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TOR_Core.CampaignMechanics.TORCustomSettlement;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.RegimentsOfRenown
{
	// Token: 0x020001DD RID: 477
	public class ToRSettlementNameplateVM : SettlementNameplateVM
	{
		// Token: 0x06000F19 RID: 3865 RVA: 0x0008BF8A File Offset: 0x0008A18A
		public ToRSettlementNameplateVM(Settlement settlement, GameEntity entity, Camera mapCamera, Action<CampaignVec2> fastMoveCameraToPosition)
			: base(settlement, entity, mapCamera, fastMoveCameraToPosition)
		{
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0008BFB8 File Offset: 0x0008A1B8
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0008BFD0 File Offset: 0x0008A1D0
		[DataSourceProperty]
		public bool IsRoRSettlement
		{
			get
			{
				return this._isRoRSettlement;
			}
			set
			{
				bool flag = value != this._isRoRSettlement;
				if (flag)
				{
					this._isRoRSettlement = value;
					base.OnPropertyChangedWithValue(value, "IsRoRSettlement");
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0008C004 File Offset: 0x0008A204
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x0008C01C File Offset: 0x0008A21C
		[DataSourceProperty]
		public bool IsShrine
		{
			get
			{
				return this._isShrine;
			}
			set
			{
				bool flag = value != this._isShrine;
				if (flag)
				{
					this._isShrine = value;
					base.OnPropertyChangedWithValue(value, "IsShrine");
				}
			}
		}

		// Token: 0x04000957 RID: 2391
		private bool _isRoRSettlement = settlement.IsRoRSettlement();

		// Token: 0x04000958 RID: 2392
		private bool _isShrine = settlement.SettlementComponent is ShrineComponent;
	}
}
