using System;
using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using TaleWorlds.Engine.GauntletUI;

namespace TOR_Core.CampaignMechanics.WaaaghMeter
{
	// Token: 0x020001E8 RID: 488
	public class WaaaghMeterMapView : MapView
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x0008E238 File Offset: 0x0008C438
		protected override void CreateLayout()
		{
			base.CreateLayout();
			this._vm = new WaaaghMeterVM();
			GauntletMapBasicView mapView = base.MapScreen.GetMapView<GauntletMapBasicView>();
			base.Layer = mapView.GauntletLayer;
			this._layer = base.Layer as GauntletLayer;
			this._movie = this._layer.LoadMovie("WaaaghMeter", this._vm);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0008E29E File Offset: 0x0008C49E
		protected override void OnMapScreenUpdate(float dt)
		{
			base.OnMapScreenUpdate(dt);
			this._vm.RefreshValues();
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0008E2B8 File Offset: 0x0008C4B8
		protected override void OnFinalize()
		{
			this._vm.OnFinalize();
			this._vm = null;
			this._layer.ReleaseMovie(this._movie);
			this._movie = null;
			this._layer = null;
			base.Layer = null;
			base.OnFinalize();
		}

		// Token: 0x0400097B RID: 2427
		private WaaaghMeterVM _vm;

		// Token: 0x0400097C RID: 2428
		private GauntletLayer _layer;

		// Token: 0x0400097D RID: 2429
		private GauntletMovieIdentifier _movie;
	}
}
