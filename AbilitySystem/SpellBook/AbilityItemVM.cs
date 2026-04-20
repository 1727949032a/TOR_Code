using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.AbilitySystem.SpellBook
{
	// Token: 0x020002EE RID: 750
	public abstract class AbilityItemVM : ViewModel
	{
		// Token: 0x06001952 RID: 6482 RVA: 0x000D5DBC File Offset: 0x000D3FBC
		public AbilityItemVM(AbilityTemplate template, Hero hero)
		{
			this._abilityTemplate = template;
			this._hero = hero;
			this.AbilityName = new TextObject(this._abilityTemplate.Name, null).ToString();
			this.AbilitySpriteName = template.SpriteName;
			this.AbilityStatItems = template.GetStats(this._hero, template);
			this.AbilityHint = new BasicTooltipViewModel(new Func<string>(this.GetHintText));
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000D5E38 File Offset: 0x000D4038
		private string GetHintText()
		{
			return new TextObject(this._abilityTemplate.TooltipDescription, null).ToString();
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x000D5E60 File Offset: 0x000D4060
		protected AbilityTemplate Template
		{
			get
			{
				return this._abilityTemplate;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x000D5E68 File Offset: 0x000D4068
		protected Hero Hero
		{
			get
			{
				return this._hero;
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x000D5E70 File Offset: 0x000D4070
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.IsSelected = this.Hero.GetExtendedInfo().IsAbilitySelected(this.Template.StringID);
			this.IsKnown = this.Hero.HasAbility(this.Template.StringID);
			this.IsDisabled = !this.IsKnown;
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x000D5ED4 File Offset: 0x000D40D4
		// (set) Token: 0x06001958 RID: 6488 RVA: 0x000D5EEC File Offset: 0x000D40EC
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				bool flag = value != this._isDisabled;
				if (flag)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x000D5F20 File Offset: 0x000D4120
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x000D5F38 File Offset: 0x000D4138
		[DataSourceProperty]
		public bool IsKnown
		{
			get
			{
				return this._isKnown;
			}
			set
			{
				bool flag = value != this._isKnown;
				if (flag)
				{
					this._isKnown = value;
					base.OnPropertyChangedWithValue(value, "IsKnown");
				}
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x000D5F6C File Offset: 0x000D416C
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x000D5F84 File Offset: 0x000D4184
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				bool flag = value != this._isSelected;
				if (flag)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x000D5FB8 File Offset: 0x000D41B8
		protected virtual void ExecuteSelectAbility()
		{
			this.Hero.GetExtendedInfo().ToggleSelectedAbility(this.Template.StringID);
			this.RefreshValues();
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600195E RID: 6494 RVA: 0x000D5FE0 File Offset: 0x000D41E0
		// (set) Token: 0x0600195F RID: 6495 RVA: 0x000D5FF8 File Offset: 0x000D41F8
		[DataSourceProperty]
		public BasicTooltipViewModel AbilityHint
		{
			get
			{
				return this._abilityHint;
			}
			set
			{
				bool flag = value != this._abilityHint;
				if (flag)
				{
					this._abilityHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "AbilityHint");
				}
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x000D602C File Offset: 0x000D422C
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x000D6044 File Offset: 0x000D4244
		[DataSourceProperty]
		public string DisabledReason
		{
			get
			{
				return this._disabledReason;
			}
			set
			{
				bool flag = value != this._disabledReason;
				if (flag)
				{
					this._disabledReason = value;
					base.OnPropertyChangedWithValue<string>(value, "DisabledReason");
				}
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x000D6078 File Offset: 0x000D4278
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x000D6090 File Offset: 0x000D4290
		[DataSourceProperty]
		public string AbilitySpriteName
		{
			get
			{
				return this._abilitySpriteName;
			}
			set
			{
				bool flag = value != this._abilitySpriteName;
				if (flag)
				{
					this._abilitySpriteName = value;
					base.OnPropertyChangedWithValue<string>(value, "AbilitySpriteName");
				}
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x000D60C4 File Offset: 0x000D42C4
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x000D60DC File Offset: 0x000D42DC
		[DataSourceProperty]
		public MBBindingList<StatItemVM> AbilityStatItems
		{
			get
			{
				return this._statItems;
			}
			set
			{
				bool flag = value != this._statItems;
				if (flag)
				{
					this._statItems = value;
					base.OnPropertyChangedWithValue<MBBindingList<StatItemVM>>(value, "AbilityStatItems");
				}
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x000D6110 File Offset: 0x000D4310
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x000D6128 File Offset: 0x000D4328
		[DataSourceProperty]
		public string AbilityName
		{
			get
			{
				return this._abilityName;
			}
			set
			{
				bool flag = value != this._abilityName;
				if (flag)
				{
					this._abilityName = value;
					base.OnPropertyChangedWithValue<string>(value, "AbilityName");
				}
			}
		}

		// Token: 0x04000DB2 RID: 3506
		private readonly Hero _hero;

		// Token: 0x04000DB3 RID: 3507
		private readonly AbilityTemplate _abilityTemplate;

		// Token: 0x04000DB4 RID: 3508
		private string _abilityName;

		// Token: 0x04000DB5 RID: 3509
		private string _abilitySpriteName;

		// Token: 0x04000DB6 RID: 3510
		private BasicTooltipViewModel _abilityHint;

		// Token: 0x04000DB7 RID: 3511
		private bool _isDisabled;

		// Token: 0x04000DB8 RID: 3512
		private bool _isKnown;

		// Token: 0x04000DB9 RID: 3513
		private bool _isSelected;

		// Token: 0x04000DBA RID: 3514
		private string _disabledReason;

		// Token: 0x04000DBB RID: 3515
		private MBBindingList<StatItemVM> _statItems;
	}
}
