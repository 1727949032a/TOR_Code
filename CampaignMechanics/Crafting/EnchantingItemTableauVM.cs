using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021E RID: 542
	public class EnchantingItemTableauVM : ViewModel
	{
		// Token: 0x0600126A RID: 4714 RVA: 0x000A72C4 File Offset: 0x000A54C4
		public void FillFrom(EquipmentElement item)
		{
			this.StringId = ((item.Item != null) ? item.Item.StringId : string.Empty);
			this.BannerCode = Clan.PlayerClan.Banner.Serialize();
			this.ItemModifierId = ((item.ItemModifier != null) ? item.ItemModifier.StringId : string.Empty);
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x000A732E File Offset: 0x000A552E
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x000A7336 File Offset: 0x000A5536
		[DataSourceProperty]
		public string StringId
		{
			get
			{
				return this._stringId;
			}
			set
			{
				this._stringId = value;
				base.OnPropertyChangedWithValue<string>(value, "StringId");
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x000A734D File Offset: 0x000A554D
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x000A7358 File Offset: 0x000A5558
		[DataSourceProperty]
		public string BannerCode
		{
			get
			{
				return this._bannerCode;
			}
			set
			{
				bool flag = this._bannerCode != value;
				if (flag)
				{
					this._bannerCode = value;
					base.OnPropertyChangedWithValue<string>(value, "BannerCode");
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x000A738C File Offset: 0x000A558C
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x000A7394 File Offset: 0x000A5594
		[DataSourceProperty]
		public string ItemModifierId
		{
			get
			{
				return this._itemModifierId;
			}
			set
			{
				bool flag = this._itemModifierId != value;
				if (flag)
				{
					this._itemModifierId = value;
					base.OnPropertyChangedWithValue<string>(value, "ItemModifierId");
				}
			}
		}

		// Token: 0x04000A5E RID: 2654
		private string _stringId = string.Empty;

		// Token: 0x04000A5F RID: 2655
		private string _bannerCode = string.Empty;

		// Token: 0x04000A60 RID: 2656
		private string _itemModifierId = string.Empty;
	}
}
