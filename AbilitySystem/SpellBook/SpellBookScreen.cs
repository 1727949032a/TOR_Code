using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002F1 RID: 753
	[GameStateScreen(typeof(SpellBookState))]
	public class SpellBookScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x0600197D RID: 6525 RVA: 0x000D6558 File Offset: 0x000D4758
		public SpellBookScreen(SpellBookState state)
		{
			this._state = state;
			this._state.RegisterListener(this);
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000D6578 File Offset: 0x000D4778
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

		// Token: 0x0600197F RID: 6527 RVA: 0x000D65B8 File Offset: 0x000D47B8
		void IGameStateListener.OnActivate()
		{
			base.OnActivate();
			List<Hero> list = MobileParty.MainParty.GetSpellCasterMemberHeroes();
			bool flag = this._state.IsTrainerMode && this._state.TrainerCulture == "sturgia";
			if (flag)
			{
				list = (from x in MobileParty.MainParty.GetMemberHeroes()
					where x.IsSpellCaster() || x.HasAttribute("Runesmith")
					select x).ToList<Hero>();
			}
			bool flag2 = list.Count == 0;
			if (flag2)
			{
				list.Add(Hero.MainHero);
			}
			this._vm = new SpellBookVM(new Action(this.CloseScreen), list, this._state.IsTrainerMode, this._state.TrainerCulture);
			this._gauntletLayer = new GauntletLayer("GauntletLayer", 1, true);
			this._gauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
			this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
			this._gauntletLayer.LoadMovie("SpellBook", this._vm);
			this._gauntletLayer.IsFocusLayer = true;
			base.AddLayer(this._gauntletLayer);
			ScreenManager.TrySetFocus(this._gauntletLayer);
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x000D66FB File Offset: 0x000D48FB
		void IGameStateListener.OnDeactivate()
		{
			base.OnDeactivate();
			base.RemoveLayer(this._gauntletLayer);
			this._gauntletLayer.IsFocusLayer = false;
			ScreenManager.TryLoseFocus(this._gauntletLayer);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x000D672B File Offset: 0x000D492B
		void IGameStateListener.OnFinalize()
		{
			this._gauntletLayer = null;
			this._vm = null;
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x000D673C File Offset: 0x000D493C
		void IGameStateListener.OnInitialize()
		{
			base.OnInitialize();
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x000D6746 File Offset: 0x000D4946
		private void CloseScreen()
		{
			Game.Current.GameStateManager.PopState(0);
		}

		// Token: 0x04000DC5 RID: 3525
		private GauntletLayer _gauntletLayer;

		// Token: 0x04000DC6 RID: 3526
		private SpellBookVM _vm;

		// Token: 0x04000DC7 RID: 3527
		private SpellBookState _state;
	}
}
