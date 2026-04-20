using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200023A RID: 570
	public class SpecializationAttributeVM : ViewModel
	{
		// Token: 0x06001387 RID: 4999 RVA: 0x000B1880 File Offset: 0x000AFA80
		public SpecializationAttributeVM(CharacterAttribute attribute, int previousStageBonus)
		{
			this._attribute = attribute;
			this._nameText = attribute.Name.ToString() + ":";
			this._change = 0;
			this._baseValue = 2 + previousStageBonus;
			this._currentValue = this._baseValue;
			this._hasIncreasedInCurrentStage = false;
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x000B18DA File Offset: 0x000AFADA
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x000B18E4 File Offset: 0x000AFAE4
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				bool flag = this._nameText != value;
				if (flag)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x000B1918 File Offset: 0x000AFB18
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x000B1920 File Offset: 0x000AFB20
		[DataSourceProperty]
		public int CurrentValue
		{
			get
			{
				return this._currentValue;
			}
			set
			{
				bool flag = this._currentValue != value;
				if (flag)
				{
					this._currentValue = value;
					base.OnPropertyChangedWithValue(value, "CurrentValue");
					base.OnPropertyChangedWithValue<string>(value.ToString(), "CurrentValueText");
				}
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x000B1967 File Offset: 0x000AFB67
		[DataSourceProperty]
		public string CurrentValueText
		{
			get
			{
				return this._currentValue.ToString();
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x000B1974 File Offset: 0x000AFB74
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x000B197C File Offset: 0x000AFB7C
		[DataSourceProperty]
		public bool HasIncreasedInCurrentStage
		{
			get
			{
				return this._hasIncreasedInCurrentStage;
			}
			set
			{
				bool flag = this._hasIncreasedInCurrentStage != value;
				if (flag)
				{
					this._hasIncreasedInCurrentStage = value;
					base.OnPropertyChangedWithValue(value, "HasIncreasedInCurrentStage");
				}
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x000B19B0 File Offset: 0x000AFBB0
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x000B19B8 File Offset: 0x000AFBB8
		[DataSourceProperty]
		public bool HasDecreasedInCurrentStage
		{
			get
			{
				return this._hasDecreasedInCurrentStage;
			}
			set
			{
				bool flag = this._hasDecreasedInCurrentStage != value;
				if (flag)
				{
					this._hasDecreasedInCurrentStage = value;
					base.OnPropertyChangedWithValue(value, "HasDecreasedInCurrentStage");
				}
			}
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x000B19EC File Offset: 0x000AFBEC
		public void SetChange(int amount)
		{
			this._change = amount;
			this._currentValue = this._baseValue + amount;
			this.HasIncreasedInCurrentStage = amount > 0;
			this.HasDecreasedInCurrentStage = amount < 0;
			base.OnPropertyChangedWithValue(this._currentValue, "CurrentValue");
			base.OnPropertyChangedWithValue<string>(this._currentValue.ToString(), "CurrentValueText");
		}

		// Token: 0x04000AD3 RID: 2771
		private CharacterAttribute _attribute;

		// Token: 0x04000AD4 RID: 2772
		private int _change;

		// Token: 0x04000AD5 RID: 2773
		private int _currentValue;

		// Token: 0x04000AD6 RID: 2774
		private int _baseValue;

		// Token: 0x04000AD7 RID: 2775
		private string _nameText;

		// Token: 0x04000AD8 RID: 2776
		private bool _hasIncreasedInCurrentStage;

		// Token: 0x04000AD9 RID: 2777
		private bool _hasDecreasedInCurrentStage;
	}
}
