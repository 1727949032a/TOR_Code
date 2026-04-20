using System;
using SandBox.View.Map;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.Ink
{
	// Token: 0x020000EE RID: 238
	public class InkBookMapView : MapView
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x00031734 File Offset: 0x0002F934
		protected override void CreateLayout()
		{
			base.CreateLayout();
			this._vm = new InkStoryVM();
			base.Layer = new GauntletLayer("GaunltletLayer", 4399, false)
			{
				IsFocusLayer = true
			};
			this._layer = base.Layer as GauntletLayer;
			this._movie = this._layer.LoadMovie("InkStory", this._vm);
			base.Layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			base.MapScreen.AddLayer(base.Layer);
			ScreenManager.TrySetFocus(base.Layer);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000317D1 File Offset: 0x0002F9D1
		protected override void OnMapScreenUpdate(float dt)
		{
			base.OnMapScreenUpdate(dt);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000317DC File Offset: 0x0002F9DC
		public void OpenStory(InkStory story)
		{
			this._vm.SetStory(story);
			this._vm.IsVisible = true;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000317F9 File Offset: 0x0002F9F9
		public void CloseStory()
		{
			this._vm.IsVisible = false;
			this._vm.ClearStory();
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00031818 File Offset: 0x0002FA18
		protected override void OnFinalize()
		{
			base.Layer.InputRestrictions.ResetInputRestrictions();
			base.MapScreen.RemoveLayer(base.Layer);
			ScreenManager.TryLoseFocus(base.Layer);
			this._vm.OnFinalize();
			this._vm = null;
			this._layer.ReleaseMovie(this._movie);
			this._movie = null;
			this._layer = null;
			base.Layer = null;
			base.OnFinalize();
		}

		// Token: 0x040002A6 RID: 678
		private InkStoryVM _vm;

		// Token: 0x040002A7 RID: 679
		private GauntletLayer _layer;

		// Token: 0x040002A8 RID: 680
		private GauntletMovieIdentifier _movie;
	}
}
