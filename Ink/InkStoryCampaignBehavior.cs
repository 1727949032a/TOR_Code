using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.Ink
{
	// Token: 0x020000ED RID: 237
	public class InkStoryCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00031648 File Offset: 0x0002F848
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00031650 File Offset: 0x0002F850
		public InkStory CurrentStory { get; private set; }

		// Token: 0x06000635 RID: 1589 RVA: 0x00031659 File Offset: 0x0002F859
		public override void RegisterEvents()
		{
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0003165C File Offset: 0x0002F85C
		public void OpenStory(InkStory story)
		{
			bool flag = ScreenManager.TopScreen is MapScreen;
			if (flag)
			{
				this._mapScreen = ScreenManager.TopScreen as MapScreen;
				this._cachedSpeed = Campaign.Current.TimeControlMode;
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
				this._inkView = (InkBookMapView)this._mapScreen.AddMapView<InkBookMapView>(Array.Empty<object>());
				bool flag2 = this._inkView != null;
				if (flag2)
				{
					this._inkView.OpenStory(story);
				}
				this.CurrentStory = story;
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000316E6 File Offset: 0x0002F8E6
		public void CloseStory()
		{
			this.CurrentStory = null;
			this._inkView.CloseStory();
			this._mapScreen.RemoveMapView(this._inkView);
			Campaign.Current.TimeControlMode = this._cachedSpeed;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00031720 File Offset: 0x0002F920
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040002A2 RID: 674
		private InkBookMapView _inkView;

		// Token: 0x040002A3 RID: 675
		private MapScreen _mapScreen;

		// Token: 0x040002A4 RID: 676
		private CampaignTimeControlMode _cachedSpeed = CampaignTimeControlMode.StoppablePlay;
	}
}
