using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.AbilitySystem.Spells.Prayers
{
	// Token: 0x020002FB RID: 763
	[GameStateScreen(typeof(BattlePrayerBookState))]
	public class BattlePrayerScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x060019BC RID: 6588 RVA: 0x000D7B4A File Offset: 0x000D5D4A
		public BattlePrayerScreen(BattlePrayerBookState state)
		{
			this._state = state;
			this._state.RegisterListener(this);
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000D7B68 File Offset: 0x000D5D68
		protected override void OnFrameTick(float dt)
		{
			LoadingWindow.DisableGlobalLoadingWindow();
			base.OnFrameTick(dt);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x000D7B7C File Offset: 0x000D5D7C
		void IGameStateListener.OnActivate()
		{
			base.OnActivate();
			this._vm = new BattlePrayersVM(new Action(this.CloseScreen));
			this._gauntletLayer = new GauntletLayer("GauntletLayer", 1, true);
			this._gauntletLayer.LoadMovie("BattlePrayerBook", this._vm);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this._gauntletLayer.IsFocusLayer = true;
			base.AddLayer(this._gauntletLayer);
			ScreenManager.TrySetFocus(this._gauntletLayer);
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x000D7C25 File Offset: 0x000D5E25
		void IGameStateListener.OnDeactivate()
		{
			base.OnDeactivate();
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000D7C2F File Offset: 0x000D5E2F
		void IGameStateListener.OnInitialize()
		{
			base.OnInitialize();
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x000D7C39 File Offset: 0x000D5E39
		void IGameStateListener.OnFinalize()
		{
			base.OnFinalize();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x000D7C43 File Offset: 0x000D5E43
		private void CloseScreen()
		{
			Game.Current.GameStateManager.PopState(0);
		}

		// Token: 0x04000DEC RID: 3564
		private readonly BattlePrayerBookState _state;

		// Token: 0x04000DED RID: 3565
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000DEE RID: 3566
		private BattlePrayersVM _vm;
	}
}
