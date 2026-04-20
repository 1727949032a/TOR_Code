using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.TwoDimension;
using TOR_Core.AbilitySystem;
using TOR_Core.Extensions;
using TOR_Core.Extensions.ExtendedInfoSystem;
using TOR_Core.Utilities;

namespace TOR_Core.CharacterDevelopment.CareerSystem
{
	// Token: 0x0200013D RID: 317
	public class CareerObjectVM : ViewModel
	{
		// Token: 0x06000848 RID: 2120 RVA: 0x00044D44 File Offset: 0x00042F44
		public CareerObjectVM(CareerObject career)
		{
			this._career = career;
			this._name = GameTexts.FindText("tor_career_title", this._career.StringId).ToString();
			this._spriteName = "CareerSystem\\Illustrations\\" + career.StringId;
			AbilityTemplate abilityTemplate = this._career.GetAbilityTemplate();
			this._abilitySpriteName = ((abilityTemplate != null) ? abilityTemplate.SpriteName : null);
			AbilityTemplate abilityTemplate2 = this._career.GetAbilityTemplate();
			this._abilityName = new TextObject((abilityTemplate2 != null) ? abilityTemplate2.Name : null, null).ToString();
			this._abilityDescription = new MBBindingList<CareerAbilityEffectVM>();
			this._career.GetAbilityEffectLines().ForEach(delegate(TextObject x)
			{
				this._abilityDescription.Add(new CareerAbilityEffectVM(x));
			});
			this._description = this._career.Description.ToString();
			this._choiceGroups1 = new MBBindingList<CareerChoiceGroupObjectVM>();
			this._choiceGroups2 = new MBBindingList<CareerChoiceGroupObjectVM>();
			this._choiceGroups3 = new MBBindingList<CareerChoiceGroupObjectVM>();
			foreach (CareerChoiceGroupObject careerChoiceGroupObject in this._career.ChoiceGroups)
			{
				switch (careerChoiceGroupObject.Tier)
				{
				case 1:
				{
					this._choiceGroups1.Add(new CareerChoiceGroupObjectVM(careerChoiceGroupObject, new Action(this.RefreshValues)));
					bool flag = string.IsNullOrEmpty(this._choiceGroup1Condition);
					if (flag)
					{
						this._choiceGroup1Condition = careerChoiceGroupObject.GetConditionText(Hero.MainHero);
					}
					bool flag2 = string.IsNullOrEmpty(this._choiceGroup1Unlock);
					if (flag2)
					{
						this._choiceGroup1Unlock = careerChoiceGroupObject.GetUnlockText(Hero.MainHero);
					}
					break;
				}
				case 2:
				{
					this._choiceGroups2.Add(new CareerChoiceGroupObjectVM(careerChoiceGroupObject, new Action(this.RefreshValues)));
					bool flag3 = string.IsNullOrEmpty(this._choiceGroup2Condition);
					if (flag3)
					{
						this._choiceGroup2Condition = careerChoiceGroupObject.GetConditionText(Hero.MainHero);
					}
					bool flag4 = string.IsNullOrEmpty(this._choiceGroup2Unlock);
					if (flag4)
					{
						this._choiceGroup2Unlock = careerChoiceGroupObject.GetUnlockText(Hero.MainHero);
					}
					break;
				}
				case 3:
				{
					this._choiceGroups3.Add(new CareerChoiceGroupObjectVM(careerChoiceGroupObject, new Action(this.RefreshValues)));
					bool flag5 = string.IsNullOrEmpty(this._choiceGroup3Condition);
					if (flag5)
					{
						this._choiceGroup3Condition = careerChoiceGroupObject.GetConditionText(Hero.MainHero);
					}
					bool flag6 = string.IsNullOrEmpty(this._choiceGroup3Unlock);
					if (flag6)
					{
						this._choiceGroup3Unlock = careerChoiceGroupObject.GetUnlockText(Hero.MainHero);
					}
					break;
				}
				}
			}
			this.CareerAbilityTitle = GameTexts.FindText("str_career_screen", "ability_title").ToString();
			this._choiceGroup1Name = GameTexts.FindText("tor_career_rank1_name", this._career.StringId).ToString();
			this._choiceGroup2Name = GameTexts.FindText("tor_career_rank2_name", this._career.StringId).ToString();
			this._choiceGroup3Name = GameTexts.FindText("tor_career_rank3_name", this._career.StringId).ToString();
			this._tier1Active = !this._career.ChoiceGroups.Where((CareerChoiceGroupObject x) => x.Tier == 1).All((CareerChoiceGroupObject x) => x.IsActiveForHero(Hero.MainHero));
			this._tier2Active = !this._career.ChoiceGroups.Where((CareerChoiceGroupObject x) => x.Tier == 2).All((CareerChoiceGroupObject x) => x.IsActiveForHero(Hero.MainHero));
			this._tier3Active = !this._career.ChoiceGroups.Where((CareerChoiceGroupObject x) => x.Tier == 3).All((CareerChoiceGroupObject x) => x.IsActiveForHero(Hero.MainHero));
			this.RefreshValues();
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00045180 File Offset: 0x00043380
		public override void RefreshValues()
		{
			HeroExtendedInfo extendedInfo = Hero.MainHero.GetExtendedInfo();
			bool flag = extendedInfo != null;
			if (flag)
			{
				int num = extendedInfo.CareerChoices.Count - 1;
				float num2 = Mathf.Min((float)TORConfig.MaximumNumberOfCareerPerkPoints, (float)Hero.MainHero.Level);
				GameTexts.SetVariable("FREE_CAREERPOINTS", (num2 - (float)num).ToString());
				string text = GameTexts.FindText("str_career_screen", "free_points").ToString();
				this.FreeCareerPoints = text;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00045200 File Offset: 0x00043400
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00045218 File Offset: 0x00043418
		[DataSourceProperty]
		public string CareerAbilityTitle
		{
			get
			{
				return this._careerAbilityTitle;
			}
			set
			{
				bool flag = value != this._careerAbilityTitle;
				if (flag)
				{
					this._careerAbilityTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "CareerAbilityTitle");
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x0004524C File Offset: 0x0004344C
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00045264 File Offset: 0x00043464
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

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00045298 File Offset: 0x00043498
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x000452B0 File Offset: 0x000434B0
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x000452E4 File Offset: 0x000434E4
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x000452FC File Offset: 0x000434FC
		[DataSourceProperty]
		public string SpriteName
		{
			get
			{
				return this._spriteName;
			}
			set
			{
				bool flag = value != this._spriteName;
				if (flag)
				{
					this._spriteName = value;
					base.OnPropertyChangedWithValue<string>(value, "SpriteName");
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00045330 File Offset: 0x00043530
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00045348 File Offset: 0x00043548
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0004537C File Offset: 0x0004357C
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00045394 File Offset: 0x00043594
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

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x000453C8 File Offset: 0x000435C8
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x000453E0 File Offset: 0x000435E0
		[DataSourceProperty]
		public MBBindingList<CareerAbilityEffectVM> AbilityEffects
		{
			get
			{
				return this._abilityDescription;
			}
			set
			{
				bool flag = value != this._abilityDescription;
				if (flag)
				{
					this._abilityDescription = value;
					base.OnPropertyChangedWithValue<MBBindingList<CareerAbilityEffectVM>>(value, "AbilityEffects");
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00045414 File Offset: 0x00043614
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x0004542C File Offset: 0x0004362C
		[DataSourceProperty]
		public MBBindingList<CareerChoiceGroupObjectVM> ChoiceGroupsTier1
		{
			get
			{
				return this._choiceGroups1;
			}
			set
			{
				bool flag = value != this._choiceGroups1;
				if (flag)
				{
					this._choiceGroups1 = value;
					base.OnPropertyChangedWithValue<MBBindingList<CareerChoiceGroupObjectVM>>(value, "ChoiceGroupsTier1");
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00045460 File Offset: 0x00043660
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00045478 File Offset: 0x00043678
		[DataSourceProperty]
		public MBBindingList<CareerChoiceGroupObjectVM> ChoiceGroupsTier2
		{
			get
			{
				return this._choiceGroups2;
			}
			set
			{
				bool flag = value != this._choiceGroups2;
				if (flag)
				{
					this._choiceGroups2 = value;
					base.OnPropertyChangedWithValue<MBBindingList<CareerChoiceGroupObjectVM>>(value, "ChoiceGroupsTier2");
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x000454AC File Offset: 0x000436AC
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x000454C4 File Offset: 0x000436C4
		[DataSourceProperty]
		public MBBindingList<CareerChoiceGroupObjectVM> ChoiceGroupsTier3
		{
			get
			{
				return this._choiceGroups3;
			}
			set
			{
				bool flag = value != this._choiceGroups3;
				if (flag)
				{
					this._choiceGroups3 = value;
					base.OnPropertyChangedWithValue<MBBindingList<CareerChoiceGroupObjectVM>>(value, "ChoiceGroupsTier3");
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000454F8 File Offset: 0x000436F8
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00045510 File Offset: 0x00043710
		[DataSourceProperty]
		public string ChoiceGroup1Name
		{
			get
			{
				return this._choiceGroup1Name;
			}
			set
			{
				bool flag = value != this._choiceGroup1Name;
				if (flag)
				{
					this._choiceGroup1Name = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup1Name");
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00045544 File Offset: 0x00043744
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x0004555C File Offset: 0x0004375C
		[DataSourceProperty]
		public string ChoiceGroup2Name
		{
			get
			{
				return this._choiceGroup2Name;
			}
			set
			{
				bool flag = value != this._choiceGroup2Name;
				if (flag)
				{
					this._choiceGroup2Name = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup2Name");
				}
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00045590 File Offset: 0x00043790
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x000455A8 File Offset: 0x000437A8
		[DataSourceProperty]
		public string ChoiceGroup3Name
		{
			get
			{
				return this._choiceGroup3Name;
			}
			set
			{
				bool flag = value != this._choiceGroup3Name;
				if (flag)
				{
					this._choiceGroup3Name = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup3Name");
				}
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x000455DC File Offset: 0x000437DC
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x000455F4 File Offset: 0x000437F4
		[DataSourceProperty]
		public string ChoiceGroup1Condition
		{
			get
			{
				return this._choiceGroup1Condition;
			}
			set
			{
				bool flag = value != this._choiceGroup1Condition;
				if (flag)
				{
					this._choiceGroup1Condition = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup1Condition");
				}
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00045628 File Offset: 0x00043828
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00045640 File Offset: 0x00043840
		[DataSourceProperty]
		public string ChoiceGroup2Condition
		{
			get
			{
				return this._choiceGroup2Condition;
			}
			set
			{
				bool flag = value != this._choiceGroup2Condition;
				if (flag)
				{
					this._choiceGroup2Condition = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup2Condition");
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00045674 File Offset: 0x00043874
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x0004568C File Offset: 0x0004388C
		[DataSourceProperty]
		public string ChoiceGroup3Condition
		{
			get
			{
				return this._choiceGroup3Condition;
			}
			set
			{
				bool flag = value != this._choiceGroup3Condition;
				if (flag)
				{
					this._choiceGroup3Condition = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup3Condition");
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x000456C0 File Offset: 0x000438C0
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x000456D8 File Offset: 0x000438D8
		[DataSourceProperty]
		public string ChoiceGroup1Unlock
		{
			get
			{
				return this._choiceGroup1Unlock;
			}
			set
			{
				bool flag = value != this._choiceGroup1Unlock;
				if (flag)
				{
					this._choiceGroup1Unlock = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup1Unlock");
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0004570C File Offset: 0x0004390C
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x00045724 File Offset: 0x00043924
		[DataSourceProperty]
		public string ChoiceGroup2Unlock
		{
			get
			{
				return this._choiceGroup2Unlock;
			}
			set
			{
				bool flag = value != this._choiceGroup2Unlock;
				if (flag)
				{
					this._choiceGroup2Unlock = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup2Unlock");
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00045758 File Offset: 0x00043958
		// (set) Token: 0x0600086F RID: 2159 RVA: 0x00045770 File Offset: 0x00043970
		[DataSourceProperty]
		public string ChoiceGroup3Unlock
		{
			get
			{
				return this._choiceGroup3Unlock;
			}
			set
			{
				bool flag = value != this._choiceGroup3Unlock;
				if (flag)
				{
					this._choiceGroup3Unlock = value;
					base.OnPropertyChangedWithValue<string>(value, "ChoiceGroup3Unlock");
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x000457A4 File Offset: 0x000439A4
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x000457BC File Offset: 0x000439BC
		[DataSourceProperty]
		public string FreeCareerPoints
		{
			get
			{
				return this._freeCareerPoints;
			}
			set
			{
				bool flag = value != this._freeCareerPoints;
				if (flag)
				{
					this._freeCareerPoints = value;
					base.OnPropertyChangedWithValue<string>(value, "FreeCareerPoints");
				}
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x000457F0 File Offset: 0x000439F0
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x00045808 File Offset: 0x00043A08
		[DataSourceProperty]
		public bool Tier1Active
		{
			get
			{
				return this._tier1Active;
			}
			set
			{
				bool flag = value != this._tier1Active;
				if (flag)
				{
					this._tier1Active = value;
					base.OnPropertyChangedWithValue(value, "Tier1Active");
				}
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0004583C File Offset: 0x00043A3C
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x00045854 File Offset: 0x00043A54
		[DataSourceProperty]
		public bool Tier2Active
		{
			get
			{
				return this._tier2Active;
			}
			set
			{
				bool flag = value != this._tier2Active;
				if (flag)
				{
					this._tier2Active = value;
					base.OnPropertyChangedWithValue(value, "Tier2Active");
				}
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x00045888 File Offset: 0x00043A88
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x000458A0 File Offset: 0x00043AA0
		[DataSourceProperty]
		public bool Tier3Active
		{
			get
			{
				return this._tier3Active;
			}
			set
			{
				bool flag = value != this._tier3Active;
				if (flag)
				{
					this._tier3Active = value;
					base.OnPropertyChangedWithValue(value, "Tier3Active");
				}
			}
		}

		// Token: 0x0400045C RID: 1116
		private string _name;

		// Token: 0x0400045D RID: 1117
		private string _spriteName;

		// Token: 0x0400045E RID: 1118
		private string _abilitySpriteName;

		// Token: 0x0400045F RID: 1119
		private string _abilityName;

		// Token: 0x04000460 RID: 1120
		private MBBindingList<CareerAbilityEffectVM> _abilityDescription;

		// Token: 0x04000461 RID: 1121
		private string _description;

		// Token: 0x04000462 RID: 1122
		private CareerObject _career;

		// Token: 0x04000463 RID: 1123
		private MBBindingList<CareerChoiceGroupObjectVM> _choiceGroups1;

		// Token: 0x04000464 RID: 1124
		private MBBindingList<CareerChoiceGroupObjectVM> _choiceGroups2;

		// Token: 0x04000465 RID: 1125
		private MBBindingList<CareerChoiceGroupObjectVM> _choiceGroups3;

		// Token: 0x04000466 RID: 1126
		private string _choiceGroup1Name;

		// Token: 0x04000467 RID: 1127
		private string _choiceGroup2Name;

		// Token: 0x04000468 RID: 1128
		private string _choiceGroup3Name;

		// Token: 0x04000469 RID: 1129
		private string _choiceGroup1Condition;

		// Token: 0x0400046A RID: 1130
		private string _choiceGroup2Condition;

		// Token: 0x0400046B RID: 1131
		private string _choiceGroup3Condition;

		// Token: 0x0400046C RID: 1132
		private string _choiceGroup1Unlock;

		// Token: 0x0400046D RID: 1133
		private string _choiceGroup2Unlock;

		// Token: 0x0400046E RID: 1134
		private string _choiceGroup3Unlock;

		// Token: 0x0400046F RID: 1135
		private string _freeCareerPoints;

		// Token: 0x04000470 RID: 1136
		private bool _tier1Active;

		// Token: 0x04000471 RID: 1137
		private bool _tier2Active;

		// Token: 0x04000472 RID: 1138
		private bool _tier3Active;

		// Token: 0x04000473 RID: 1139
		private string _careerAbilityTitle;
	}
}
