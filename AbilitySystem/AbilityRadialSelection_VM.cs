using System;
using System.Timers;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002DB RID: 731
	public class AbilityRadialSelection_VM : ViewModel
	{
		// Token: 0x0600186F RID: 6255 RVA: 0x000D3ACC File Offset: 0x000D1CCC
		public AbilityRadialSelection_VM()
		{
			this._timer = new Timer(2000.0);
			this._timer.Interval = 2000.0;
			this._timer.AutoReset = false;
			this._timer.Elapsed += delegate(object s, ElapsedEventArgs e)
			{
				this._timer.Stop();
				this.ErrorMessageVisible = false;
			};
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000D3B3C File Offset: 0x000D1D3C
		public override void RefreshValues()
		{
			bool flag = this._abilityLogic == null;
			if (flag)
			{
				this._abilityLogic = Mission.Current.GetMissionBehavior<AbilityManagerMissionLogic>();
			}
			bool flag2 = this._abilityLogic != null;
			if (flag2)
			{
				this.IsVisible = this._abilityLogic.CurrentState == AbilityModeState.QuickMenuSelection;
				bool isVisible = this.IsVisible;
				if (isVisible)
				{
					bool flag3 = this.CurrentAbility == null;
					if (flag3)
					{
						this.CurrentAbility = new AbilityHUD_VM();
					}
					bool flag4 = this.CurrentAbility != null;
					if (flag4)
					{
						this.CurrentAbility.RefreshValues();
					}
				}
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x000D3BCC File Offset: 0x000D1DCC
		public void FillAbilities(Agent agent)
		{
			this._abilities.Clear();
			AbilityComponent component = agent.GetComponent<AbilityComponent>();
			bool flag = component != null && component.KnownAbilitySystem.Count > 0;
			if (flag)
			{
				foreach (Ability ability in component.KnownAbilitySystem)
				{
					this._abilities.Add(new AbilityRadialSelectionItem_VM(ability, new Action<Ability>(this.OnItemSelected)));
				}
			}
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000D3C68 File Offset: 0x000D1E68
		public void DisplayErrorMessage(string message)
		{
			bool flag = this.ErrorMessageVisible && this._timer.Enabled;
			if (!flag)
			{
				this.ErrorMessageVisible = true;
				this.ErrorMessageText = message;
				this._timer.Start();
			}
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000D3CB0 File Offset: 0x000D1EB0
		private void OnItemSelected(Ability ability)
		{
			Agent.Main.SelectAbility(ability);
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000D3CC0 File Offset: 0x000D1EC0
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x000D3CD8 File Offset: 0x000D1ED8
		[DataSourceProperty]
		public AbilityHUD_VM CurrentAbility
		{
			get
			{
				return this._abilityVM;
			}
			set
			{
				bool flag = value != this._abilityVM;
				if (flag)
				{
					this._abilityVM = value;
					base.OnPropertyChangedWithValue<AbilityHUD_VM>(value, "CurrentAbility");
				}
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x000D3D0C File Offset: 0x000D1F0C
		// (set) Token: 0x06001877 RID: 6263 RVA: 0x000D3D24 File Offset: 0x000D1F24
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				bool flag = value != this._isVisible;
				if (flag)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x000D3D58 File Offset: 0x000D1F58
		// (set) Token: 0x06001879 RID: 6265 RVA: 0x000D3D70 File Offset: 0x000D1F70
		[DataSourceProperty]
		public bool ErrorMessageVisible
		{
			get
			{
				return this._errorMessageVisible;
			}
			set
			{
				bool flag = value != this._errorMessageVisible;
				if (flag)
				{
					this._errorMessageVisible = value;
					base.OnPropertyChangedWithValue(value, "ErrorMessageVisible");
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x000D3DA4 File Offset: 0x000D1FA4
		// (set) Token: 0x0600187B RID: 6267 RVA: 0x000D3DBC File Offset: 0x000D1FBC
		[DataSourceProperty]
		public string ErrorMessageText
		{
			get
			{
				return this._errorMessageText;
			}
			set
			{
				bool flag = value != this._errorMessageText;
				if (flag)
				{
					this._errorMessageText = value;
					base.OnPropertyChangedWithValue<string>(value, "ErrorMessageText");
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x000D3DF0 File Offset: 0x000D1FF0
		// (set) Token: 0x0600187D RID: 6269 RVA: 0x000D3E08 File Offset: 0x000D2008
		[DataSourceProperty]
		public MBBindingList<AbilityRadialSelectionItem_VM> Abilities
		{
			get
			{
				return this._abilities;
			}
			set
			{
				bool flag = value != this._abilities;
				if (flag)
				{
					this._abilities = value;
					base.OnPropertyChangedWithValue<MBBindingList<AbilityRadialSelectionItem_VM>>(value, "Abilities");
				}
			}
		}

		// Token: 0x04000D11 RID: 3345
		private bool _isVisible;

		// Token: 0x04000D12 RID: 3346
		private MBBindingList<AbilityRadialSelectionItem_VM> _abilities = new MBBindingList<AbilityRadialSelectionItem_VM>();

		// Token: 0x04000D13 RID: 3347
		private AbilityManagerMissionLogic _abilityLogic;

		// Token: 0x04000D14 RID: 3348
		private AbilityHUD_VM _abilityVM;

		// Token: 0x04000D15 RID: 3349
		private bool _errorMessageVisible;

		// Token: 0x04000D16 RID: 3350
		private string _errorMessageText;

		// Token: 0x04000D17 RID: 3351
		private Timer _timer;
	}
}
