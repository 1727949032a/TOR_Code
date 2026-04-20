using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;

namespace TOR_Core.AbilitySystem.Crosshairs
{
	// Token: 0x02000328 RID: 808
	public class MissileCrosshair : AbilityCrosshair
	{
		// Token: 0x06001A93 RID: 6803 RVA: 0x000DD728 File Offset: 0x000DB928
		public MissileCrosshair(AbilityTemplate template)
			: base(template)
		{
			this._vm = new ProjectileCrosshair_VM();
			this._layer = new GauntletLayer("GauntletLayer", 100, false);
			this._movie = this._layer.LoadMovie("ProjectileCrosshair", this._vm);
			this._missionScreen.AddLayer(this._layer);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000DD78C File Offset: 0x000DB98C
		public override void Tick()
		{
			bool cameraIsFirstPerson = this._mission.CameraIsFirstPerson;
			if (cameraIsFirstPerson)
			{
				this._movie.Movie.RootWidget.MarginBottom = 0f;
			}
			else
			{
				bool flag = this._missionScreen.InputManager.IsGameKeyDown(24);
				if (flag)
				{
					this._movie.Movie.RootWidget.MarginBottom = 200f;
				}
				else
				{
					this._movie.Movie.RootWidget.MarginBottom = 100f;
				}
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000DD81C File Offset: 0x000DBA1C
		public override void Show()
		{
			this.IsVisible = true;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x000DD827 File Offset: 0x000DBA27
		public override void Hide()
		{
			this.IsVisible = false;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000DD832 File Offset: 0x000DBA32
		public override void Dispose()
		{
			base.Dispose();
			this.OnFinalize();
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000DD843 File Offset: 0x000DBA43
		// (set) Token: 0x06001A99 RID: 6809 RVA: 0x000DD850 File Offset: 0x000DBA50
		public override bool IsVisible
		{
			get
			{
				return this._vm.IsVisible;
			}
			protected set
			{
				this._vm.IsVisible = value;
			}
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000DD860 File Offset: 0x000DBA60
		private void OnFinalize()
		{
			bool flag = this._mission.Mode != MissionMode.Conversation && this._mission.Mode != MissionMode.CutScene;
			if (flag)
			{
				this._missionScreen.RemoveLayer(this._layer);
			}
			this._vm = null;
			GauntletLayer layer = this._layer;
			if (layer != null)
			{
				layer.ReleaseMovie(this._movie);
			}
			this._movie = null;
			this._layer = null;
		}

		// Token: 0x04000E5A RID: 3674
		private GauntletMovieIdentifier _movie;

		// Token: 0x04000E5B RID: 3675
		private GauntletLayer _layer;

		// Token: 0x04000E5C RID: 3676
		private ProjectileCrosshair_VM _vm;
	}
}
