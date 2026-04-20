using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x0200013E RID: 318
	[GameStateScreen(typeof(CareerScreenGameState))]
	public class CareerScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x000458E8 File Offset: 0x00043AE8
		public CareerScreen(CareerScreenGameState state)
		{
			this._state = state;
			this._state.RegisterListener(this);
			SpriteData spriteData = UIResourceManager.SpriteData;
			TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
			ResourceDepot resourceDepot = UIResourceManager.ResourceDepot;
			this._inventoryCategory = spriteData.SpriteCategories["ui_inventory"];
			this._clanCategory = spriteData.SpriteCategories["ui_clan"];
			this._inventoryCategory.Load(resourceContext, resourceDepot);
			this._clanCategory.Load(resourceContext, resourceDepot);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0004596C File Offset: 0x00043B6C
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			LoadingWindow.DisableGlobalLoadingWindow();
			bool flag = this._gauntletLayer.Input.IsHotKeyReleased("Exit");
			if (flag)
			{
				this.CloseScreen();
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000459AC File Offset: 0x00043BAC
		void IGameStateListener.OnActivate()
		{
			base.OnActivate();
			this._vm = new CareerScreenVM(new Action(this.CloseScreen));
			this._gauntletLayer = new GauntletLayer("GauntletLayer", 1, true);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this._gauntletLayer.LoadMovie("CareerScreen", this._vm);
			this._gauntletLayer.IsFocusLayer = true;
			base.AddLayer(this._gauntletLayer);
			ScreenManager.TrySetFocus(this._gauntletLayer);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00045A55 File Offset: 0x00043C55
		void IGameStateListener.OnDeactivate()
		{
			base.OnDeactivate();
			base.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer.IsFocusLayer = false;
			ScreenManager.TryLoseFocus(this._gauntletLayer);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00045A85 File Offset: 0x00043C85
		void IGameStateListener.OnFinalize()
		{
			this._inventoryCategory.Unload();
			this._clanCategory.Unload();
			this._gauntletLayer = null;
			this._vm = null;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00045AAE File Offset: 0x00043CAE
		void IGameStateListener.OnInitialize()
		{
			base.OnInitialize();
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00045AB8 File Offset: 0x00043CB8
		private void CloseScreen()
		{
			Game.Current.GameStateManager.PopState(0);
		}

		// Token: 0x04000474 RID: 1140
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000475 RID: 1141
		private CareerScreenVM _vm;

		// Token: 0x04000476 RID: 1142
		private CareerScreenGameState _state;

		// Token: 0x04000477 RID: 1143
		private SpriteCategory _inventoryCategory;

		// Token: 0x04000478 RID: 1144
		private SpriteCategory _clanCategory;
	}
}
