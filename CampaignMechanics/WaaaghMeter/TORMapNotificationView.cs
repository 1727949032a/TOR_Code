using System;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.CampaignMechanics.WaaaghMeter
{
	// Token: 0x020001E9 RID: 489
	[OverrideView(typeof(MapNotificationView))]
	public class TORMapNotificationView : MapNotificationView
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x0008E314 File Offset: 0x0008C514
		protected override void CreateLayout()
		{
			base.CreateLayout();
			this._mapNavigationHandler = base.MapScreen.NavigationHandler;
			this._dataSource = new MapNotificationVM(this._mapNavigationHandler, new Action<CampaignVec2>(base.MapScreen.FastMoveCameraToPosition));
			this._dataSource.ReceiveNewNotification += this.OnReceiveNewNotification;
			this._dataSource.SetRemoveInputKey(HotKeyManager.GetCategory("MapNotificationHotKeyCategory").GetHotKey("RemoveNotification"));
			base.Layer = new GauntletLayer("MapNotification", 100, false);
			this._layerAsGauntletLayer = base.Layer as GauntletLayer;
			base.Layer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("MapNotificationHotKeyCategory"));
			base.Layer.InputRestrictions.SetInputRestrictions(false, InputUsageMask.All);
			Hero mainHero = Hero.MainHero;
			string text;
			if (mainHero == null)
			{
				text = null;
			}
			else
			{
				CultureObject culture = mainHero.Culture;
				text = ((culture != null) ? culture.StringId : null);
			}
			string text2 = ((text == "aserai") ? "TORGreenskinMapNotificationUI" : "MapNotificationUI");
			this._movie = this._layerAsGauntletLayer.LoadMovie(text2, this._dataSource);
			base.MapScreen.AddLayer(base.Layer);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0008E449 File Offset: 0x0008C649
		public override void RegisterMapNotificationType(Type data, Type item)
		{
			this._dataSource.RegisterMapNotificationType(data, item);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0008E45A File Offset: 0x0008C65A
		public override void ResetNotifications()
		{
			base.ResetNotifications();
			MapNotificationVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.RemoveAllNotifications();
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0008E476 File Offset: 0x0008C676
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			this._dataSource.OnFrameTick(dt);
			this.HandleInput();
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0008E495 File Offset: 0x0008C695
		protected override void OnMenuModeTick(float dt)
		{
			base.OnMenuModeTick(dt);
			this._dataSource.OnMenuModeTick(dt);
			this.HandleInput();
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0008E4B4 File Offset: 0x0008C6B4
		protected override void OnMapConversationStart()
		{
			base.OnMapConversationStart();
			bool flag = this._layerAsGauntletLayer != null;
			if (flag)
			{
				ScreenManager.SetSuspendLayer(this._layerAsGauntletLayer, true);
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x0008E4E8 File Offset: 0x0008C6E8
		protected override void OnMapConversationOver()
		{
			base.OnMapConversationOver();
			bool flag = this._layerAsGauntletLayer != null;
			if (flag)
			{
				ScreenManager.SetSuspendLayer(this._layerAsGauntletLayer, false);
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x0008E519 File Offset: 0x0008C719
		protected override void OnFinalize()
		{
			base.OnFinalize();
			MapNotificationVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.OnFinalize();
			}
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0008E538 File Offset: 0x0008C738
		private void OnReceiveNewNotification(MapNotificationItemBaseVM newNotification)
		{
			bool flag = !string.IsNullOrEmpty(newNotification.SoundId);
			if (flag)
			{
				SoundEvent.PlaySound2D(newNotification.SoundId);
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0008E568 File Offset: 0x0008C768
		private void HandleInput()
		{
			bool flag = !this._isHoveringOnNotification && this._dataSource.FocusedNotificationItem != null;
			if (flag)
			{
				this._isHoveringOnNotification = true;
				base.Layer.IsFocusLayer = true;
				ScreenManager.TrySetFocus(base.Layer);
			}
			else
			{
				bool flag2 = this._isHoveringOnNotification && this._dataSource.FocusedNotificationItem == null;
				if (flag2)
				{
					this._isHoveringOnNotification = false;
					base.Layer.IsFocusLayer = false;
					ScreenManager.TryLoseFocus(base.Layer);
				}
			}
			bool flag3 = this._isHoveringOnNotification && this._dataSource.FocusedNotificationItem != null && base.Layer.Input.IsHotKeyReleased("RemoveNotification") && !this._dataSource.FocusedNotificationItem.ForceInspection;
			if (flag3)
			{
				SoundEvent.PlaySound2D("event:/ui/default");
				this._dataSource.FocusedNotificationItem.ExecuteRemove();
			}
		}

		// Token: 0x0400097E RID: 2430
		private const string DefaultSound = "event:/ui/default";

		// Token: 0x0400097F RID: 2431
		private const string VanillaMovieName = "MapNotificationUI";

		// Token: 0x04000980 RID: 2432
		private const string GreenskinMovieName = "TORGreenskinMapNotificationUI";

		// Token: 0x04000981 RID: 2433
		private MapNotificationVM _dataSource;

		// Token: 0x04000982 RID: 2434
		private GauntletMovieIdentifier _movie;

		// Token: 0x04000983 RID: 2435
		private INavigationHandler _mapNavigationHandler;

		// Token: 0x04000984 RID: 2436
		private GauntletLayer _layerAsGauntletLayer;

		// Token: 0x04000985 RID: 2437
		private bool _isHoveringOnNotification;
	}
}
