using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TOR_Core.CampaignMechanics.CharacterCreation
{
	// Token: 0x0200023B RID: 571
	public class SpecializationSkillItemVM : ViewModel
	{
		// Token: 0x06001392 RID: 5010 RVA: 0x000B1A50 File Offset: 0x000AFC50
		public SpecializationSkillItemVM(SkillObject skill, int previousStageBonus)
		{
			this._skill = skill;
			this._focusChange = 0;
			this._skillId = skill.StringId;
			this._baseFocus = previousStageBonus;
			this._currentFocus = this._baseFocus;
			this._hasIncreasedInCurrentStage = false;
			this._focusPointGainList = new MBBindingList<FocusIconVM>();
			for (int i = 0; i < 5; i++)
			{
				bool flag = i < this._baseFocus;
				bool flag2 = false;
				this._focusPointGainList.Add(new FocusIconVM(flag, flag2));
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x000B1AD5 File Offset: 0x000AFCD5
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x000B1AE0 File Offset: 0x000AFCE0
		[DataSourceProperty]
		public string SkillId
		{
			get
			{
				return this._skillId;
			}
			set
			{
				bool flag = this._skillId != value;
				if (flag)
				{
					this._skillId = value;
					base.OnPropertyChangedWithValue<string>(value, "SkillId");
				}
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x000B1B14 File Offset: 0x000AFD14
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x000B1B1C File Offset: 0x000AFD1C
		[DataSourceProperty]
		public int CurrentFocus
		{
			get
			{
				return this._currentFocus;
			}
			set
			{
				bool flag = this._currentFocus != value;
				if (flag)
				{
					this._currentFocus = value;
					base.OnPropertyChangedWithValue(value, "CurrentFocus");
					base.OnPropertyChangedWithValue<string>(value.ToString(), "CurrentFocusText");
				}
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x000B1B63 File Offset: 0x000AFD63
		[DataSourceProperty]
		public string CurrentFocusText
		{
			get
			{
				return this._currentFocus.ToString();
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x000B1B70 File Offset: 0x000AFD70
		// (set) Token: 0x06001399 RID: 5017 RVA: 0x000B1B78 File Offset: 0x000AFD78
		[DataSourceProperty]
		public MBBindingList<FocusIconVM> FocusPointGainList
		{
			get
			{
				return this._focusPointGainList;
			}
			set
			{
				bool flag = this._focusPointGainList != value;
				if (flag)
				{
					this._focusPointGainList = value;
					base.OnPropertyChangedWithValue<MBBindingList<FocusIconVM>>(value, "FocusPointGainList");
				}
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x000B1BAC File Offset: 0x000AFDAC
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x000B1BB4 File Offset: 0x000AFDB4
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

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x000B1BE8 File Offset: 0x000AFDE8
		// (set) Token: 0x0600139D RID: 5021 RVA: 0x000B1BF0 File Offset: 0x000AFDF0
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

		// Token: 0x0600139E RID: 5022 RVA: 0x000B1C24 File Offset: 0x000AFE24
		public void SetChange(int amount)
		{
			this._focusChange = amount;
			this._currentFocus = this._baseFocus + amount;
			this.HasIncreasedInCurrentStage = amount > 0;
			this.HasDecreasedInCurrentStage = amount < 0;
			base.OnPropertyChangedWithValue(this._currentFocus, "CurrentFocus");
			int num = 0;
			while (num < this._focusPointGainList.Count && num < 5)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = amount >= 0;
				bool flag4;
				if (flag3)
				{
					flag4 = num < this._baseFocus;
					flag = num >= this._baseFocus && num < this._currentFocus;
				}
				else
				{
					flag4 = num < this._currentFocus;
					flag2 = num >= this._currentFocus && num < this._baseFocus;
				}
				this._focusPointGainList[num].IsOld = flag4;
				this._focusPointGainList[num].IsNew = flag;
				this._focusPointGainList[num].IsRemoved = flag2;
				num++;
			}
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x000B1D2C File Offset: 0x000AFF2C
		public override void OnFinalize()
		{
			base.OnFinalize();
			MBBindingList<FocusIconVM> focusPointGainList = this._focusPointGainList;
			if (focusPointGainList != null)
			{
				focusPointGainList.Clear();
			}
		}

		// Token: 0x04000ADA RID: 2778
		private SkillObject _skill;

		// Token: 0x04000ADB RID: 2779
		private int _focusChange;

		// Token: 0x04000ADC RID: 2780
		private int _currentFocus;

		// Token: 0x04000ADD RID: 2781
		private int _baseFocus;

		// Token: 0x04000ADE RID: 2782
		private string _skillId;

		// Token: 0x04000ADF RID: 2783
		private bool _hasIncreasedInCurrentStage;

		// Token: 0x04000AE0 RID: 2784
		private MBBindingList<FocusIconVM> _focusPointGainList;

		// Token: 0x04000AE1 RID: 2785
		private bool _hasDecreasedInCurrentStage;
	}
}
