using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.AbilitySystem.Spells.Prayers;
using TOR_Core.Extensions;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x02000140 RID: 320
	public class CareerScreenVM : ViewModel
	{
		// Token: 0x06000882 RID: 2178 RVA: 0x00045ADC File Offset: 0x00043CDC
		public CareerScreenVM(Action closeAction)
		{
			this._closeAction = closeAction;
			this._currentCareerVM = new CareerObjectVM(Hero.MainHero.GetCareer());
			this.HasBattlePrayers = CareerHelper.IsPriestCareer(Hero.MainHero.GetCareer());
			this.CareerScreenTitle = GameTexts.FindText("str_career_screen", "title").ToString();
			this.DoneLbl = GameTexts.FindText("str_done", null).ToString();
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00045B55 File Offset: 0x00043D55
		private void ExecuteClose()
		{
			this._closeAction();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00045B64 File Offset: 0x00043D64
		private void OpenBattlePrayers()
		{
			BattlePrayerBookState battlePrayerBookState = Game.Current.GameStateManager.CreateState<BattlePrayerBookState>();
			Game.Current.GameStateManager.PushState(battlePrayerBookState, 0);
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00045B94 File Offset: 0x00043D94
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x00045BAC File Offset: 0x00043DAC
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				bool flag = value != this._doneLbl;
				if (flag)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00045BE0 File Offset: 0x00043DE0
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00045BF8 File Offset: 0x00043DF8
		[DataSourceProperty]
		public string CareerScreenTitle
		{
			get
			{
				return this._careerScreenTitle;
			}
			set
			{
				bool flag = value != this._careerScreenTitle;
				if (flag)
				{
					this._careerScreenTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "CareerScreenTitle");
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00045C2C File Offset: 0x00043E2C
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00045C44 File Offset: 0x00043E44
		[DataSourceProperty]
		public CareerObjectVM CurrentCareer
		{
			get
			{
				return this._currentCareerVM;
			}
			set
			{
				bool flag = value != this._currentCareerVM;
				if (flag)
				{
					this._currentCareerVM = value;
					base.OnPropertyChangedWithValue<CareerObjectVM>(value, "CurrentCareer");
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00045C78 File Offset: 0x00043E78
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x00045C90 File Offset: 0x00043E90
		[DataSourceProperty]
		public bool HasBattlePrayers
		{
			get
			{
				return this._hasBattlePrayers;
			}
			set
			{
				bool flag = value != this._hasBattlePrayers;
				if (flag)
				{
					this._hasBattlePrayers = value;
					base.OnPropertyChangedWithValue(value, "HasBattlePrayers");
				}
			}
		}

		// Token: 0x04000479 RID: 1145
		private Action _closeAction;

		// Token: 0x0400047A RID: 1146
		private CareerObjectVM _currentCareerVM;

		// Token: 0x0400047B RID: 1147
		private string _careerScreenTitle;

		// Token: 0x0400047C RID: 1148
		private string _doneLbl;

		// Token: 0x0400047D RID: 1149
		private bool _hasBattlePrayers;
	}
}
