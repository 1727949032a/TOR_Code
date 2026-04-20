using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.WaaaghMeter
{
	// Token: 0x020001EA RID: 490
	public class WaaaghMeterVM : ViewModel
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0008E663 File Offset: 0x0008C863
		[DataSourceProperty]
		public float Level0Position
		{
			get
			{
				return this.CalculateIconPosition(WaaaghLevel.InternalFightin);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0008E66C File Offset: 0x0008C86C
		[DataSourceProperty]
		public float Level1Position
		{
			get
			{
				return this.CalculateIconPosition(WaaaghLevel.PettySquabblin);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0008E675 File Offset: 0x0008C875
		[DataSourceProperty]
		public float Level2Position
		{
			get
			{
				return this.CalculateIconPosition(WaaaghLevel.EreWeGo);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0008E67E File Offset: 0x0008C87E
		[DataSourceProperty]
		public float Level3Position
		{
			get
			{
				return this.CalculateIconPosition(WaaaghLevel.WAAAGH);
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0008E688 File Offset: 0x0008C888
		private float CalculateIconPosition(WaaaghLevel level)
		{
			return WaaaghHelper.GetThresholdPercentage(level) * 400f + 49f - 26f;
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0008E6B2 File Offset: 0x0008C8B2
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x0008E6BC File Offset: 0x0008C8BC
		[DataSourceProperty]
		public BasicTooltipViewModel Level0Hint
		{
			get
			{
				return this._level0Hint;
			}
			set
			{
				bool flag = this._level0Hint != value;
				if (flag)
				{
					this._level0Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Level0Hint");
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0008E6F0 File Offset: 0x0008C8F0
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x0008E6F8 File Offset: 0x0008C8F8
		[DataSourceProperty]
		public BasicTooltipViewModel Level1Hint
		{
			get
			{
				return this._level1Hint;
			}
			set
			{
				bool flag = this._level1Hint != value;
				if (flag)
				{
					this._level1Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Level1Hint");
				}
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0008E72C File Offset: 0x0008C92C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x0008E734 File Offset: 0x0008C934
		[DataSourceProperty]
		public BasicTooltipViewModel Level2Hint
		{
			get
			{
				return this._level2Hint;
			}
			set
			{
				bool flag = this._level2Hint != value;
				if (flag)
				{
					this._level2Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Level2Hint");
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x0008E768 File Offset: 0x0008C968
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0008E770 File Offset: 0x0008C970
		[DataSourceProperty]
		public BasicTooltipViewModel Level3Hint
		{
			get
			{
				return this._level3Hint;
			}
			set
			{
				bool flag = this._level3Hint != value;
				if (flag)
				{
					this._level3Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Level3Hint");
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x0008E7A4 File Offset: 0x0008C9A4
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x0008E7AC File Offset: 0x0008C9AC
		[DataSourceProperty]
		public BasicTooltipViewModel BarHint
		{
			get
			{
				return this._barHint;
			}
			set
			{
				bool flag = this._barHint != value;
				if (flag)
				{
					this._barHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "BarHint");
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0008E7E0 File Offset: 0x0008C9E0
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x0008E7E8 File Offset: 0x0008C9E8
		[DataSourceProperty]
		public int WaaaghValue
		{
			get
			{
				return this._waaaghValue;
			}
			set
			{
				bool flag = this._waaaghValue != value;
				if (flag)
				{
					this._waaaghValue = value;
					base.OnPropertyChangedWithValue(value, "WaaaghValue");
					this.UpdateMeterState();
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0008E823 File Offset: 0x0008CA23
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x0008E82C File Offset: 0x0008CA2C
		[DataSourceProperty]
		public int CurrentLevel
		{
			get
			{
				return this._currentLevel;
			}
			set
			{
				bool flag = this._currentLevel != value;
				if (flag)
				{
					this._currentLevel = value;
					base.OnPropertyChangedWithValue(value, "CurrentLevel");
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x0008E860 File Offset: 0x0008CA60
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x0008E868 File Offset: 0x0008CA68
		[DataSourceProperty]
		public float FillPercentage
		{
			get
			{
				return this._fillPercentage;
			}
			set
			{
				bool flag = Math.Abs(this._fillPercentage - value) > 0.001f;
				if (flag)
				{
					this._fillPercentage = value;
					base.OnPropertyChangedWithValue(value, "FillPercentage");
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0008E8A4 File Offset: 0x0008CAA4
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x0008E8AC File Offset: 0x0008CAAC
		[DataSourceProperty]
		public float FillHeight
		{
			get
			{
				return this._fillHeight;
			}
			set
			{
				bool flag = Math.Abs(this._fillHeight - value) > 0.001f;
				if (flag)
				{
					this._fillHeight = value;
					base.OnPropertyChangedWithValue(value, "FillHeight");
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x0008E8E8 File Offset: 0x0008CAE8
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x0008E8F0 File Offset: 0x0008CAF0
		[DataSourceProperty]
		public string StateName
		{
			get
			{
				return this._stateName;
			}
			set
			{
				bool flag = this._stateName != value;
				if (flag)
				{
					this._stateName = value;
					base.OnPropertyChangedWithValue<string>(value, "StateName");
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0008E924 File Offset: 0x0008CB24
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x0008E92C File Offset: 0x0008CB2C
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			private set
			{
				bool flag = this._isVisible != value;
				if (flag)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0008E960 File Offset: 0x0008CB60
		private void UpdateVisibility()
		{
			this.IsVisible = this._isGreenskin;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0008E970 File Offset: 0x0008CB70
		public WaaaghMeterVM()
		{
			this.Level0Hint = new BasicTooltipViewModel(() => this.GetLevelTooltipText(WaaaghLevel.InternalFightin));
			this.Level1Hint = new BasicTooltipViewModel(() => this.GetLevelTooltipText(WaaaghLevel.PettySquabblin));
			this.Level2Hint = new BasicTooltipViewModel(() => this.GetLevelTooltipText(WaaaghLevel.EreWeGo));
			this.Level3Hint = new BasicTooltipViewModel(() => this.GetLevelTooltipText(WaaaghLevel.WAAAGH));
			this.BarHint = new BasicTooltipViewModel(() => this.GetBarTooltipText());
			this.RefreshValues();
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0008EA04 File Offset: 0x0008CC04
		private string GetLevelTooltipText(WaaaghLevel level)
		{
			TextObject levelName = WaaaghHelper.GetLevelName(level);
			TextObject levelDescription = WaaaghHelper.GetLevelDescription(level);
			TextObject levelEffects = WaaaghHelper.GetLevelEffects(level);
			int num = (int)WaaaghHelper.GetResourceMinimumForWaaaghRank(level);
			return string.Format("{0}\nThreshold: {1}\n\n{2}\n\nEffects:\n{3}", new object[] { levelName, num, levelDescription, levelEffects });
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0008EA5C File Offset: 0x0008CC5C
		private string GetBarTooltipText()
		{
			return WaaaghHelper.GetBarTooltip((float)this._waaaghValue).ToString();
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0008EA80 File Offset: 0x0008CC80
		public override void RefreshValues()
		{
			base.RefreshValues();
			bool flag = Hero.MainHero != null && Hero.MainHero.Culture != null;
			if (flag)
			{
				this._isGreenskin = Hero.MainHero.Culture.StringId == "aserai";
				this.UpdateVisibility();
				bool isGreenskin = this._isGreenskin;
				if (isGreenskin)
				{
					this.WaaaghValue = (int)Hero.MainHero.GetCustomResourceValue("Waaagh");
				}
			}
			else
			{
				this._isGreenskin = false;
				this.UpdateVisibility();
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0008EB10 File Offset: 0x0008CD10
		private void UpdateMeterState()
		{
			WaaaghLevel waaaghLevelForResource = WaaaghHelper.GetWaaaghLevelForResource((float)this._waaaghValue);
			this.CurrentLevel = (int)waaaghLevelForResource;
			this.StateName = WaaaghHelper.GetLevelName(waaaghLevelForResource).ToString();
			this.FillPercentage = Math.Min((float)this._waaaghValue / 1000f * 100f, 100f);
			this.FillHeight = this.FillPercentage / 100f * 400f;
		}

		// Token: 0x04000986 RID: 2438
		private const float ContainerHeight = 455f;

		// Token: 0x04000987 RID: 2439
		private const float BarHeight = 400f;

		// Token: 0x04000988 RID: 2440
		private const float BarBottomMargin = 49f;

		// Token: 0x04000989 RID: 2441
		private const float IconSize = 52f;

		// Token: 0x0400098A RID: 2442
		private int _waaaghValue;

		// Token: 0x0400098B RID: 2443
		private int _currentLevel;

		// Token: 0x0400098C RID: 2444
		private float _fillPercentage;

		// Token: 0x0400098D RID: 2445
		private float _fillHeight;

		// Token: 0x0400098E RID: 2446
		private string _stateName;

		// Token: 0x0400098F RID: 2447
		private bool _isVisible;

		// Token: 0x04000990 RID: 2448
		private bool _isGreenskin;

		// Token: 0x04000991 RID: 2449
		private BasicTooltipViewModel _level0Hint;

		// Token: 0x04000992 RID: 2450
		private BasicTooltipViewModel _level1Hint;

		// Token: 0x04000993 RID: 2451
		private BasicTooltipViewModel _level2Hint;

		// Token: 0x04000994 RID: 2452
		private BasicTooltipViewModel _level3Hint;

		// Token: 0x04000995 RID: 2453
		private BasicTooltipViewModel _barHint;
	}
}
