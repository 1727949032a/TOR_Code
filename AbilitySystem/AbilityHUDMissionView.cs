using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D5 RID: 725
	[DefaultView]
	internal class AbilityHUDMissionView : MissionView
	{
		// Token: 0x0600180C RID: 6156 RVA: 0x000D0DE8 File Offset: 0x000CEFE8
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			Mission.Current.OnMainAgentChanged += this.CheckMainAgent;
			this._abilityHUD_VM = new AbilityHUD_VM();
			this._abilityLayer = new GauntletLayer("GauntletLayer", 100, false);
			this._abilityLayer.LoadMovie("AbilityHUD", this._abilityHUD_VM);
			base.MissionScreen.AddLayer(this._abilityLayer);
			this._careerAbilityHUD_VM = new CareerAbilityHUD_VM();
			this._careerAbilityLayer = new GauntletLayer("GauntletLayer", 99, false);
			this._careerAbilityLayer.LoadMovie("SpecialMoveHUD", this._careerAbilityHUD_VM);
			base.MissionScreen.AddLayer(this._careerAbilityLayer);
			this._abilityRadialSelection_VM = new AbilityRadialSelection_VM();
			this._radialMenuLayer = new GauntletLayer("GauntletLayer", 98, false);
			this._radialMenuLayer.LoadMovie("AbilityRadialSelection", this._abilityRadialSelection_VM);
			base.MissionScreen.AddLayer(this._radialMenuLayer);
			this._isInitialized = true;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000D0EF0 File Offset: 0x000CF0F0
		private void CheckMainAgent(Agent oldAgent)
		{
			bool flag = Agent.Main != null;
			if (flag)
			{
				AbilityComponent component = Agent.Main.GetComponent<AbilityComponent>();
				bool flag2 = component != null;
				if (flag2)
				{
					this._countOfAbilities = component.KnownAbilitySystem.Count;
					CareerAbility careerAbility = component.CareerAbility;
					bool flag3 = careerAbility != null;
					if (flag3)
					{
						this._careerAbilityHUD_VM.CareerAbility = careerAbility;
						this._hasCareerAbility = true;
					}
					bool flag4 = this._abilityRadialSelection_VM != null;
					if (flag4)
					{
						this._abilityRadialSelection_VM.FillAbilities(Agent.Main);
					}
				}
			}
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000D0F7C File Offset: 0x000CF17C
		public void DisplayErrorMessage(string message)
		{
			bool flag = this._abilityRadialSelection_VM != null;
			if (flag)
			{
				this._abilityRadialSelection_VM.DisplayErrorMessage(message);
			}
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x000D0FA4 File Offset: 0x000CF1A4
		public override void OnMissionTick(float dt)
		{
			bool isInitialized = this._isInitialized;
			if (isInitialized)
			{
				bool flag = Agent.Main != null && Agent.Main.State == AgentState.Active && (Mission.Current.Mode == MissionMode.Battle || Mission.Current.Mode == MissionMode.Stealth) && base.MissionScreen.CustomCamera == null && !base.MissionScreen.IsViewingCharacter() && !base.MissionScreen.IsPhotoModeEnabled && !ScreenManager.GetMouseVisibility();
				bool flag2 = flag;
				if (flag2)
				{
					bool flag3 = this._countOfAbilities > 0;
					if (flag3)
					{
						this._abilityHUD_VM.RefreshValues();
						this._abilityRadialSelection_VM.RefreshValues();
					}
					bool hasCareerAbility = this._hasCareerAbility;
					if (hasCareerAbility)
					{
						this._careerAbilityHUD_VM.RefreshValues();
					}
				}
				else
				{
					this._abilityHUD_VM.IsVisible = false;
					this._careerAbilityHUD_VM.IsVisible = false;
					this._abilityRadialSelection_VM.IsVisible = false;
				}
			}
		}

		// Token: 0x04000CD1 RID: 3281
		private int _countOfAbilities;

		// Token: 0x04000CD2 RID: 3282
		private bool _hasCareerAbility;

		// Token: 0x04000CD3 RID: 3283
		private bool _isInitialized;

		// Token: 0x04000CD4 RID: 3284
		private AbilityHUD_VM _abilityHUD_VM;

		// Token: 0x04000CD5 RID: 3285
		private CareerAbilityHUD_VM _careerAbilityHUD_VM;

		// Token: 0x04000CD6 RID: 3286
		private AbilityRadialSelection_VM _abilityRadialSelection_VM;

		// Token: 0x04000CD7 RID: 3287
		private GauntletLayer _abilityLayer;

		// Token: 0x04000CD8 RID: 3288
		private GauntletLayer _careerAbilityLayer;

		// Token: 0x04000CD9 RID: 3289
		private GauntletLayer _radialMenuLayer;
	}
}
