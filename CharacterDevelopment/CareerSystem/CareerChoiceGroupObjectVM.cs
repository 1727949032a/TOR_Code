using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x02000135 RID: 309
	public class CareerChoiceGroupObjectVM : ViewModel
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x00042750 File Offset: 0x00040950
		public CareerChoiceGroupObjectVM(CareerChoiceGroupObject choiceGroup, Action choiceChangedAction)
		{
			this._choiceGroup = choiceGroup;
			this._groupName = this._choiceGroup.Name.ToString();
			this._choiceChangedAction = choiceChangedAction;
			this._isActive = this._choiceGroup.IsActiveForHero(Hero.MainHero);
			this._areButtonsVisible = true;
			this._choices = new MBBindingList<CareerChoiceObjectVM>();
			choiceGroup.Choices.ForEach(delegate(CareerChoiceObject x)
			{
				this._choices.Add(new CareerChoiceObjectVM(x));
			});
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000427CC File Offset: 0x000409CC
		private void ExecuteClickIncrease()
		{
			for (int i = 0; i < this._choices.Count; i++)
			{
				bool flag = !this._choices[i].IsTaken;
				if (flag)
				{
					this._choices[i].SelectChoice();
					break;
				}
			}
			bool flag2 = this._choiceChangedAction != null;
			if (flag2)
			{
				this._choiceChangedAction();
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00042840 File Offset: 0x00040A40
		private void ExecuteClickDecrease()
		{
			for (int i = this._choices.Count - 1; i >= 0; i--)
			{
				bool isTaken = this._choices[i].IsTaken;
				if (isTaken)
				{
					this._choices[i].DeSelectChoice();
					break;
				}
			}
			bool flag = this._choiceChangedAction != null;
			if (flag)
			{
				this._choiceChangedAction();
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000428B3 File Offset: 0x00040AB3
		private void ExecuteBeginHover()
		{
			this.ButtonsVisible = false;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000428BD File Offset: 0x00040ABD
		private void ExecuteEndHover()
		{
			this.ButtonsVisible = true;
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x000428C8 File Offset: 0x00040AC8
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x000428E0 File Offset: 0x00040AE0
		[DataSourceProperty]
		public string GroupName
		{
			get
			{
				return this._groupName;
			}
			set
			{
				bool flag = value != this._groupName;
				if (flag)
				{
					this._groupName = value;
					base.OnPropertyChangedWithValue<string>(value, "GroupName");
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00042914 File Offset: 0x00040B14
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0004292C File Offset: 0x00040B2C
		[DataSourceProperty]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				bool flag = value != this._isActive;
				if (flag)
				{
					this._isActive = value;
					base.OnPropertyChangedWithValue(value, "IsActive");
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00042960 File Offset: 0x00040B60
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x00042978 File Offset: 0x00040B78
		[DataSourceProperty]
		public MBBindingList<CareerChoiceObjectVM> Choices
		{
			get
			{
				return this._choices;
			}
			set
			{
				bool flag = value != this._choices;
				if (flag)
				{
					this._choices = value;
					base.OnPropertyChangedWithValue<MBBindingList<CareerChoiceObjectVM>>(value, "Choices");
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x000429AC File Offset: 0x00040BAC
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x000429C4 File Offset: 0x00040BC4
		[DataSourceProperty]
		public bool ButtonsVisible
		{
			get
			{
				return this._areButtonsVisible;
			}
			set
			{
				bool flag = value != this._areButtonsVisible;
				if (flag)
				{
					this._areButtonsVisible = value;
					base.OnPropertyChangedWithValue(value, "ButtonsVisible");
				}
			}
		}

		// Token: 0x0400040C RID: 1036
		private CareerChoiceGroupObject _choiceGroup;

		// Token: 0x0400040D RID: 1037
		private MBBindingList<CareerChoiceObjectVM> _choices;

		// Token: 0x0400040E RID: 1038
		private string _groupName;

		// Token: 0x0400040F RID: 1039
		private bool _isActive;

		// Token: 0x04000410 RID: 1040
		private bool _areButtonsVisible;

		// Token: 0x04000411 RID: 1041
		private Action _choiceChangedAction;
	}
}
