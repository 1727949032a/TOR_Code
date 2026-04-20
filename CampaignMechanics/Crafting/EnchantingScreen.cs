using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021F RID: 543
	[GameStateScreen(typeof(EnchantingState))]
	public class EnchantingScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x06001272 RID: 4722 RVA: 0x000A73F2 File Offset: 0x000A55F2
		public EnchantingScreen(EnchantingState state)
		{
			this._state = state;
			this._state.RegisterListener(this);
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000A7410 File Offset: 0x000A5610
		public static void Open()
		{
			EnchantingState enchantingState = Game.Current.GameStateManager.CreateState<EnchantingState>();
			Game.Current.GameStateManager.PushState(enchantingState, 0);
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x000A7440 File Offset: 0x000A5640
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

		// Token: 0x06001275 RID: 4725 RVA: 0x000A747E File Offset: 0x000A567E
		private void CloseScreen()
		{
			Game.Current.GameStateManager.PopState(0);
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000A7494 File Offset: 0x000A5694
		void IGameStateListener.OnActivate()
		{
			base.OnActivate();
			SpriteData spriteData = UIResourceManager.SpriteData;
			TwoDimensionEngineResourceContext resourceContext = UIResourceManager.ResourceContext;
			ResourceDepot resourceDepot = UIResourceManager.ResourceDepot;
			this._craftingSpriteCategory = spriteData.SpriteCategories["ui_crafting"];
			this._craftingSpriteCategory.Load(resourceContext, resourceDepot);
			this._vm = new EnchantingVM(new Action(this.CloseScreen));
			this._gauntletLayer = new GauntletLayer("GauntletLayer", 1, true);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this._gauntletLayer.LoadMovie("Enchanting", this._vm);
			this._gauntletLayer.IsFocusLayer = true;
			base.AddLayer(this._gauntletLayer);
			ScreenManager.TrySetFocus(this._gauntletLayer);
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x000A7573 File Offset: 0x000A5773
		void IGameStateListener.OnDeactivate()
		{
			base.OnDeactivate();
			base.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer.IsFocusLayer = false;
			ScreenManager.TryLoseFocus(this._gauntletLayer);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x000A75A3 File Offset: 0x000A57A3
		void IGameStateListener.OnFinalize()
		{
			this._gauntletLayer = null;
			this._vm = null;
			this._craftingSpriteCategory.Unload();
			this._craftingSpriteCategory = null;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x000A75C7 File Offset: 0x000A57C7
		void IGameStateListener.OnInitialize()
		{
			base.OnInitialize();
		}

		// Token: 0x04000A61 RID: 2657
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000A62 RID: 2658
		private EnchantingState _state;

		// Token: 0x04000A63 RID: 2659
		private EnchantingVM _vm;

		// Token: 0x04000A64 RID: 2660
		private SpriteCategory _craftingSpriteCategory;
	}
}
