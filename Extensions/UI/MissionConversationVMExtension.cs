using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Conversation;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;
using TOR_Core.CampaignMechanics.CustomResources;

namespace TOR_Core.Extensions.UI
{
	// Token: 0x02000199 RID: 409
	[ViewModelExtension(typeof(MissionConversationVM), "Refresh")]
	public class MissionConversationVMExtension : BaseViewModelExtension
	{
		// Token: 0x06000BEE RID: 3054 RVA: 0x00070F88 File Offset: 0x0006F188
		public MissionConversationVMExtension(ViewModel vm)
			: base(vm)
		{
			this.RefreshValues();
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00070F9C File Offset: 0x0006F19C
		public override void RefreshValues()
		{
			CustomResource cultureSpecificCustomResource = Hero.MainHero.GetCultureSpecificCustomResource();
			this.CustomResourceValue = ((int)Hero.MainHero.GetCultureSpecificCustomResourceValue()).ToString();
			this.CustomResourceSprite = UIResourceManager.SpriteData.GetSprite(cultureSpecificCustomResource.LargeIconName);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00070FE6 File Offset: 0x0006F1E6
		public void OnConversationContinued()
		{
			this.RefreshValues();
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00070FF0 File Offset: 0x0006F1F0
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x00071008 File Offset: 0x0006F208
		[DataSourceProperty]
		public Sprite CustomResourceSprite
		{
			get
			{
				return this._customResourceSprite;
			}
			set
			{
				bool flag = value != this._customResourceSprite;
				if (flag)
				{
					this._customResourceSprite = value;
					this._vm.OnPropertyChangedWithValue<Sprite>(value, "CustomResourceSprite");
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00071044 File Offset: 0x0006F244
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0007105C File Offset: 0x0006F25C
		[DataSourceProperty]
		public string CustomResourceValue
		{
			get
			{
				return this._customResourceValue;
			}
			set
			{
				bool flag = value != this._customResourceValue;
				if (flag)
				{
					this._customResourceValue = value;
					this._vm.OnPropertyChangedWithValue<string>(value, "CustomResourceValue");
				}
			}
		}

		// Token: 0x0400085A RID: 2138
		private string _customResourceValue;

		// Token: 0x0400085B RID: 2139
		private Sprite _customResourceSprite;
	}
}
