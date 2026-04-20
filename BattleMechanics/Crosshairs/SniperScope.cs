using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TOR_Core.AbilitySystem.CrossHairs;
using TOR_Core.Extensions;

namespace TOR_Core.BattleMechanics.Crosshairs
{
	// Token: 0x0200027E RID: 638
	public class SniperScope : ICrosshair
	{
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x000BDE65 File Offset: 0x000BC065
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000BDE70 File Offset: 0x000BC070
		public SniperScope()
		{
			this._scope = GameEntity.Instantiate(Mission.Current.Scene, "3d_sniper_scope_1", false, true, "");
			this._scope.SetVisibilityExcludeParents(false);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000BDED0 File Offset: 0x000BC0D0
		public void Tick()
		{
			GameEntity scope = this._scope;
			MatrixFrame frame = this._screen.CombatCamera.Frame;
			scope.SetGlobalFrame(in frame, true);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x000BDEFE File Offset: 0x000BC0FE
		public void Show()
		{
			this._isVisible = true;
			this._mainAgent.Disappear();
			this._screen.OnMainAgentWeaponChanged();
			this._scope.SetVisibilityExcludeParents(true);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x000BDF2D File Offset: 0x000BC12D
		public void Hide()
		{
			this._isVisible = false;
			this._mainAgent.Appear();
			this._screen.OnMainAgentWeaponChanged();
			this._scope.SetVisibilityExcludeParents(false);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x000BDF5C File Offset: 0x000BC15C
		public void FinalizeCrosshair()
		{
			this._mainAgent = null;
			this._screen = null;
			this._scope.FadeOut(0.5f, true);
		}

		// Token: 0x04000B6B RID: 2923
		private bool _isVisible;

		// Token: 0x04000B6C RID: 2924
		private Agent _mainAgent = Agent.Main;

		// Token: 0x04000B6D RID: 2925
		private GameEntity _scope;

		// Token: 0x04000B6E RID: 2926
		private MissionScreen _screen = ScreenManager.TopScreen as MissionScreen;
	}
}
