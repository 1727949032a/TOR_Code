using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x0200013A RID: 314
	public class CareerChoiceObjectVM : ViewModel
	{
		// Token: 0x06000801 RID: 2049 RVA: 0x00043064 File Offset: 0x00041264
		public CareerChoiceObjectVM(CareerChoiceObject choice)
		{
			this._choice = choice;
			this._name = this._choice.Name.ToString();
			this._description = this._choice.Description.ToString();
			this._iconSprite = this._choice.IconSprite;
			this.RefreshValues();
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000430C4 File Offset: 0x000412C4
		public override void RefreshValues()
		{
			this.IsTaken = Hero.MainHero.HasCareerChoice(this._choice);
			this.IsFreeToTake = !this._isTaken;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x000430F0 File Offset: 0x000412F0
		public void SelectChoice()
		{
			bool flag = Hero.MainHero.TryAddCareerChoice(this._choice);
			if (flag)
			{
				this.RefreshValues();
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0004311C File Offset: 0x0004131C
		public void DeSelectChoice()
		{
			bool flag = Hero.MainHero.TryRemoveCareerChoice(this._choice);
			if (flag)
			{
				this.RefreshValues();
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00043148 File Offset: 0x00041348
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00043160 File Offset: 0x00041360
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				bool flag = value != this._name;
				if (flag)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00043194 File Offset: 0x00041394
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x000431AC File Offset: 0x000413AC
		[DataSourceProperty]
		public bool IsTaken
		{
			get
			{
				return this._isTaken;
			}
			set
			{
				bool flag = value != this._isTaken;
				if (flag)
				{
					this._isTaken = value;
					base.OnPropertyChangedWithValue(value, "IsTaken");
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x000431E0 File Offset: 0x000413E0
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x000431F8 File Offset: 0x000413F8
		[DataSourceProperty]
		public bool IsFreeToTake
		{
			get
			{
				return this._isFreeToTake;
			}
			set
			{
				bool flag = value != this._isFreeToTake;
				if (flag)
				{
					this._isFreeToTake = value;
					base.OnPropertyChangedWithValue(value, "IsFreeToTake");
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0004322C File Offset: 0x0004142C
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00043244 File Offset: 0x00041444
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				bool flag = value != this._description;
				if (flag)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00043278 File Offset: 0x00041478
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x00043290 File Offset: 0x00041490
		[DataSourceProperty]
		public string IconSprite
		{
			get
			{
				return this._iconSprite;
			}
			set
			{
				bool flag = value != this._iconSprite;
				if (flag)
				{
					this._iconSprite = value;
					base.OnPropertyChangedWithValue<string>(value, "IconSprite");
				}
			}
		}

		// Token: 0x0400044D RID: 1101
		private CareerChoiceObject _choice;

		// Token: 0x0400044E RID: 1102
		private string _description;

		// Token: 0x0400044F RID: 1103
		private string _name;

		// Token: 0x04000450 RID: 1104
		private bool _isTaken;

		// Token: 0x04000451 RID: 1105
		private bool _isFreeToTake;

		// Token: 0x04000452 RID: 1106
		private string _iconSprite;
	}
}
